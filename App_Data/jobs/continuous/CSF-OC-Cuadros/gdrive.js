const { google } = require('googleapis');
const fs = require('fs');
const path = require('path');
const os = require('os');
const stream = require('stream'); // Import the stream module

// Google Drive authentication setup
const SCOPES = ['https://www.googleapis.com/auth/drive'];
const SERVICE_ACCOUNT_FILE = path.join(__dirname, 'service-account-key.json');
const sharedDriveId = "0AOnfu_tvGxWQUk9PVA"; // The ID of the shared drive

// Initialize Google Drive client
let driveClient;

// Function to initialize Google Drive client
function initGoogleDriveClient() {
    try {
        const auth = new google.auth.JWT({
            keyFile: SERVICE_ACCOUNT_FILE,
            scopes: SCOPES
        });
        driveClient = google.drive({ version: 'v3', auth });
        console.log('Google Drive authentication successful');
        return true;
    } catch (error) {
        console.error('Error setting up Google Drive authentication:', error);
        return false;
    }
}

// Function to check if a file exists in a specific folder
async function fileExistsInFolder(fileName, folderId) {
    try {
        // Make sure we explicitly exclude trashed files
        const query = `name='${fileName}' and '${folderId}' in parents and trashed=false`;
        console.log(`Checking for file "${fileName}" in folder ID: ${folderId} with query: ${query}`);

        const response = await driveClient.files.list({
            q: query,
            fields: 'files(id, name, trashed)',
            supportsAllDrives: true,
            includeItemsFromAllDrives: true,
            driveId: sharedDriveId,
            corpora: 'drive'
        });

        // Log the number of files found
        console.log(`Found ${response.data.files.length} files matching "${fileName}"`);

        // Additional check to filter out any potentially trashed files
        const nonTrashedFiles = response.data.files.filter(file => !file.trashed);

        return nonTrashedFiles.length > 0 ? nonTrashedFiles[0] : null;
    } catch (error) {
        console.error('Error checking if file exists:', error);
        return null;
    }
}

// Function to upload a file to Google Drive
async function uploadToGoogleDrive(fileBuffer, fileName, folderId = "1pv8MY2AT3ro6n6RUuP2nWe59EIIEBm1A", mimeType) {
    try {
        // Check if a file with the same name already exists
        const existingFile = await fileExistsInFolder(fileName, folderId);

        // Delete the existing file if found
        if (existingFile) {
            console.log(`File with name "${fileName}" already exists. Deleting existing file with ID: ${existingFile.id}`);
            await driveClient.files.delete({
                fileId: existingFile.id,
                supportsAllDrives: true
            });
        }

        // Upload the file to Google Drive with shared drive support
        const fileMetadata = {
            name: fileName,
            parents: [folderId], // Specify the folder ID
            driveId: sharedDriveId // Specify the shared drive ID
        };

        const media = {
            mimeType: mimeType,
            // Create a readable stream directly from the buffer
            body: stream.Readable.from(fileBuffer)
        };

        // When working with shared drives, we need to use these additional parameters
        const response = await driveClient.files.create({
            resource: fileMetadata,
            media: media,
            fields: 'id, webViewLink, name',
            supportsAllDrives: true,
            includeItemsFromAllDrives: true
        });

        // Get a direct download link (this will force a refresh of the webViewLink)
        const fileInfo = await driveClient.files.get({
            fileId: response.data.id,
            fields: 'webContentLink, webViewLink',
            supportsAllDrives: true
        });

        // Create a more user-friendly link that bypasses permissions
        const directLink = `https://drive.google.com/uc?export=download&id=${response.data.id}`;

        console.log(`File uploaded to Google Drive folder - ID: ${response.data.id}`);
        console.log(`Folder ID: ${folderId}`);
        console.log(`View Link: ${fileInfo.data.webViewLink}`);
        console.log(`Direct Download Link: ${directLink}`);

        return {
            id: response.data.id,
            name: response.data.name,
            webViewLink: fileInfo.data.webViewLink,
            downloadLink: directLink
        };
    } catch (error) {
        console.error('Error uploading file to Google Drive:', error);

        // If upload failed, try to save locally as fallback
        try {
            const outputDir = path.join(__dirname, 'output');
            if (!fs.existsSync(outputDir)) {
                fs.mkdirSync(outputDir);
            }
            const localFilePath = path.join(outputDir, fileName);
            // Write the buffer directly
            fs.writeFileSync(localFilePath, fileBuffer);
            console.log(`Fallback: File saved locally at ${localFilePath}`);
            return { id: null, webViewLink: null, localPath: localFilePath };
        } catch (fallbackError) {
            console.error('Error in fallback local save:', fallbackError);
        }

        throw error;
    }
}

// Function to create a folder in Google Drive
async function createGoogleDriveFolder(folderName, parentFolderId = "1pv8MY2AT3ro6n6RUuP2nWe59EIIEBm1A") {
    try {
        // Folder metadata
        const folderMetadata = {
            name: folderName,
            mimeType: 'application/vnd.google-apps.folder',
            parents: [parentFolderId],
            driveId: sharedDriveId
        };

        // Create the folder with shared drive support
        const response = await driveClient.files.create({
            resource: folderMetadata,
            fields: 'id, webViewLink, name',
            supportsAllDrives: true,
            includeItemsFromAllDrives: true
        });

        // Get folder info with webViewLink
        const folderInfo = await driveClient.files.get({
            fileId: response.data.id,
            fields: 'webViewLink',
            supportsAllDrives: true
        });

        console.log(`Folder created in Google Drive - Name: ${folderName}, ID: ${response.data.id}`);
        console.log(`Parent Folder ID: ${parentFolderId}`);
        console.log(`View Link: ${folderInfo.data.webViewLink}`);

        return {
            id: response.data.id,
            name: response.data.name,
            webViewLink: folderInfo.data.webViewLink
        };
    } catch (error) {
        console.error('Error creating folder in Google Drive:', error);
        throw error;
    }
}

// Function to get folder ID by name
async function getFolderIdByName(folderName, parentFolderId = "1pv8MY2AT3ro6n6RUuP2nWe59EIIEBm1A") {
    try {
        // Build the query to search for folders with the given name in the parent folder
        let query = `mimeType='application/vnd.google-apps.folder' and name='${folderName}'`;

        // Add parent folder constraint if provided
        if (parentFolderId) {
            query += ` and '${parentFolderId}' in parents`;
        }

        // Search for the folder
        const response = await driveClient.files.list({
            q: query,
            fields: 'files(id, name, webViewLink)',
            supportsAllDrives: true,
            includeItemsFromAllDrives: true,
            driveId: sharedDriveId,
            corpora: 'drive'
        });

        const folders = response.data.files;

        if (folders && folders.length > 0) {
            console.log(`Found folder: ${folderName}, ID: ${folders[0].id}`);
            return {
                id: folders[0].id,
                name: folders[0].name,
                webViewLink: folders[0].webViewLink
            };
        } else {
            console.log(`No folder found with name: ${folderName}`);
            return null;
        }
    } catch (error) {
        console.error('Error finding folder by name:', error);
        throw error;
    }
}

// Function to check if a folder exists
async function folderExists(folderName, parentFolderId = "1pv8MY2AT3ro6n6RUuP2nWe59EIIEBm1A") {
    try {
        // Build the query to search for folders with the given name in the parent folder, excluding trashed folders
        let query = `mimeType='application/vnd.google-apps.folder' and name='${folderName}' and trashed=false`;

        // Add parent folder constraint if provided
        if (parentFolderId) {
            query += ` and '${parentFolderId}' in parents`;
        }

        // Search for the folder
        const response = await driveClient.files.list({
            q: query,
            fields: 'files(id, trashed)', // Request trashed field for potential debugging/verification
            supportsAllDrives: true,
            includeItemsFromAllDrives: true,
            driveId: sharedDriveId,
            corpora: 'drive'
        });

        const folders = response.data.files;
        // The query already filters for trashed=false, so we just check if any results were returned.
        return folders && folders.length > 0;
    } catch (error) {
        console.error('Error checking if folder exists:', error);
        return false;
    }
}

// Function to delete a folder by ID
async function deleteFolderById(folderId, keepFolder = false) {
    try {
        if (keepFolder) {
            // List all files in the folder
            const response = await driveClient.files.list({
                q: `'${folderId}' in parents`,
                fields: 'files(id)',
                supportsAllDrives: true,
                includeItemsFromAllDrives: true,
                driveId: sharedDriveId,
                corpora: 'drive'
            });

            const files = response.data.files;

            // Delete each file individually
            for (const file of files) {
                await driveClient.files.delete({
                    fileId: file.id,
                    supportsAllDrives: true,
                    includeItemsFromAllDrives: true
                });
            }

            console.log(`All contents of folder with ID ${folderId} successfully deleted`);
        } else {
            // Delete the folder itself
            await driveClient.files.delete({
                fileId: folderId,
                supportsAllDrives: true,
                includeItemsFromAllDrives: true
            });

            console.log(`Folder with ID ${folderId} successfully deleted`);
        }

        return true;
    } catch (error) {
        console.error(`Error ${keepFolder ? 'deleting contents of' : 'deleting'} folder with ID ${folderId}:`, error);
        throw error;
    }
}

module.exports = {
    initGoogleDriveClient,
    uploadToGoogleDrive,
    createGoogleDriveFolder,
    getFolderIdByName,
    folderExists,
    fileExistsInFolder,
    deleteFolderById  // Adding the new function to the exports
};
