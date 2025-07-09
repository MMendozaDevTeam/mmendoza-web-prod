const { fetchBASE64pdf } = require('./pantera');
const { processClient } = require('./cuadros');
const {
    initGoogleDriveClient,
    uploadToGoogleDrive,
    createGoogleDriveFolder,
    getFolderIdByName,
    folderExists,
    deleteFolderById
} = require('./gdrive');
const sql = require('mssql');
// const mysql = require('mysql2/promise'); // Removed mysql
const { config } = require('./config');
const cron = require('node-cron');
const pdfParse = require('pdf-parse');
const { uploadData } = require('./upload');

// Replace hardcoded configs with imported config
const sqlConfig = config.sqlServer;
// const mysqlConfig = config.mysql; // Removed mysqlConfig

function getPreviousMonthName(locale = 'es-ES') {
    const today = new Date();
    const dayOfMonth = today.getDate();
    const targetDate = new Date(); // Start with today's date

    if (dayOfMonth < 20) {
        // If before the 20th, use the previous month
        targetDate.setMonth(targetDate.getMonth() - 1);
    }
    // Otherwise, use the current month (targetDate is already set to today)

    const monthName = targetDate.toLocaleString(locale, { month: 'long' });
    return monthName.charAt(0).toUpperCase() + monthName.slice(1);
}

function getPreviousMonthYear() {
    const today = new Date();
    const dayOfMonth = today.getDate();
    const targetDate = new Date(); // Start with today's date

    if (dayOfMonth < 20) {
        // If before the 20th, set date to previous month to get correct year
        targetDate.setMonth(targetDate.getMonth() - 1);
    }
    // Otherwise, use the current year (targetDate is already set to today)

    return targetDate.getFullYear();
}

async function main() {
    try {
        await initGoogleDriveClient();

        // Define root folder ID as a constant
        const ROOT_FOLDER_ID = "1pv8MY2AT3ro6n6RUuP2nWe59EIIEBm1A";
        // Recreate folders after deletion
        const folderIDs = await Promise.all([
            getOrCreateFolder("Cuadros", ROOT_FOLDER_ID),
            getOrCreateFolder("Constancia de situacion fiscal", ROOT_FOLDER_ID),
            getOrCreateFolder("Opinion de cumplimiento", ROOT_FOLDER_ID)
        ]);
        const [cuadrosFolderID, csfFolderID, ocFolderID] = folderIDs;

        const year = getPreviousMonthYear();
        const yearFolderID = await getOrCreateFolder(year, cuadrosFolderID);

        const month = getPreviousMonthName();
        const monthFolderID = await getOrCreateFolder(month, yearFolderID);

        // Fetch client data sequentially to avoid concurrent pool creation/destruction
        console.log("Fetching clients for Cuadros...");
        const cuadrosClients = await getActiveClients();
        console.log(`Fetched ${cuadrosClients ? cuadrosClients.length : 0} clients for Cuadros.`);

        console.log("Fetching clients for PDFs...");
        const pdfClients = await getActiveCIECClients();
        console.log(`Fetched ${pdfClients ? pdfClients.length : 0} clients for PDFs.`);

        // Use Promise.all to run tasks concurrently with pre-fetched data
        await Promise.all([
            processCuadros(monthFolderID, cuadrosClients), // Pass fetched clients
            processAllPDFs(csfFolderID, ocFolderID, pdfClients) // Pass fetched clients
        ]);

        console.log("All processing completed successfully");
    } catch (error) {
        console.error("Error in main process:", error);
    }
}

function startScheduler() {
    console.log('Scheduler started. Will run main() at 2:00 AM every day.');
    // Schedule the task to run at 2 AM (02:00) every day
    cron.schedule('0 2 * * *', () => {
        console.log(`Running scheduled task at ${new Date().toLocaleString()}`);
        main().catch(console.error);
    });
}

async function processAllPDFs(csfFolderID, ocFolderID, clients) { // Added clients parameter
    const ocEndpoint = config.endpoints.opinionCumplimiento;
    const csfEndpoint = config.endpoints.constanciaSituacion;

    try {
        // const clients = await getActiveCIECClients(); // Clients are now passed as a parameter
        if (!clients || clients.length === 0) {
            console.log("No clients to process for PDFs.");
            return;
        }
        console.log(`Processing ${clients.length} clients for PDFs.`);

        // Run PDF processing in parallel
        await Promise.all([
            processPDF(clients, ocEndpoint, ocFolderID, "OPINION"),
            processPDF(clients, csfEndpoint, csfFolderID, "CONSTANCIA")
        ]);
    } catch (error) {
        console.error("Error processing PDFs:", error);
    }
}

async function getOrCreateFolder(folderName, parentID) {
    try {
        // Check if the folder already exists
        if (await folderExists(folderName, parentID)) {
            // If it exists, get its ID
            console.log(`Folder "${folderName}" already exists. Getting ID.`);
            const folder = await getFolderIdByName(folderName, parentID);
            return folder.id;
        } else {
            // If it doesn't exist, create it
            console.log(`Creating new folder: ${folderName}`);
            const newFolder = await createGoogleDriveFolder(folderName, parentID);
            return newFolder.id;
        }
    } catch (error) {
        console.error(`Error creating/getting folder ${folderName}:`, error);
        throw error;
    }
}

async function processCuadros(monthFolderID, clients) { // Added clients parameter
    // let clients = []; // Clients are now passed as a parameter
    try {
        // clients = await getActiveClients(); // Clients are now passed as a parameter
        if (!clients || clients.length === 0) {
            console.log("No clients to process for Cuadros.");
            return 0;
        }
        console.log(`Processing ${clients.length} clients for cuadros`);

        // Process clients in batches to avoid overwhelming the server
        const batchSize = 10;
        for (let i = 0; i < clients.length; i += batchSize) {
            const batch = clients.slice(i, i + batchSize);
            await Promise.all(batch.map(client => processClientCuadro(client, monthFolderID)));
        }
    } catch (error) {
        console.error("Error processing cuadros:", error);
    }
    return clients.length;
}

async function processClientCuadro(client, monthFolderID) {
    try {
        const result = await processClient(client);

        if (!result) {
            console.error(`No data returned for client: ${client.rfc}`);
            return false;
        }

        const buffer = Buffer.from(result, 'base64');
        const fileName = `${client.name}.xlsx`;
        await uploadToGoogleDrive(buffer, fileName, monthFolderID,
            'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
        console.log(`File uploaded to Google Drive: ${fileName}`);
        return true;
    } catch (error) {
        console.error(`Error processing client ${client.rfc}:`, error);
        return false;
    }
}

async function processPDF(clients, endpoint, folderID, type) {
    console.log(`Processing ${clients.length} clients for ${type} PDFs`);

    // Process clients in batches to avoid overwhelming the server
    const batchSize = 10;
    let successCount = 0;

    for (let i = 0; i < clients.length; i += batchSize) {
        const batch = clients.slice(i, i + batchSize);
        const results = await Promise.allSettled(
            batch.map(client => processClientPDF(client, endpoint, folderID, type))
        );

        successCount += results.filter(r => r.status === 'fulfilled' && r.value).length;
    }

    console.log(`Successfully processed ${successCount}/${clients.length} ${type} PDFs`);
    return successCount;
}

async function processClientPDF(client, endpoint, folderID, type) {
    try {
        console.log(`Processing ${type} for client: ${client.rfc}`);
        console.log(`Client data: ${JSON.stringify(client)}`);
        let base64Data = await fetchBASE64pdf(client, endpoint); // Changed to let
        if (!base64Data) {
            console.error(`No PDF data returned for client: ${client.rfc}`);
            return false;
        }

        // Ensure the base64Data string includes the prefix
        const prefix = 'data:application/pdf;base64,';
        if (typeof base64Data === 'string' && !base64Data.startsWith(prefix)) {
            console.warn(`Adding missing prefix to base64 data for client: ${client.rfc}`);
            base64Data = prefix + base64Data;
        } else if (typeof base64Data !== 'string') {
            console.error(`Invalid data type returned for base64 PDF for client ${client.rfc}: ${typeof base64Data}`);
            return false; // Handle non-string data
        }

        // Remove the prefix to get the raw base64 data for buffer creation
        const cleanBase64Data = base64Data.replace(prefix, '');
        // Create buffer from the raw base64 data
        const pdfBuffer = Buffer.from(cleanBase64Data, 'base64');
        // let fileName = `${client.rfc}_${type}.pdf`;
        let fileName = `${client.rfc}`;
        let rfc;
        if (type === "CONSTANCIA") {
            rfc = await parsePdf(cleanBase64Data);
            if (!rfc) {
                rfc = await parsePdf(base64Data);
            }
            // fileName = `${rfc}_${type}.pdf`;
            fileName = `${rfc}`;
            console.log(`Parsed file name: ${fileName}`);
        }
        console.log(`File name: ${fileName}`);
        // Upload to both destinations in parallel using the buffer containing only base64 data
        await Promise.all([
            uploadData(type, fileName + ".pdf", pdfBuffer), // Pass buffer
            uploadToGoogleDrive(pdfBuffer, fileName + "_" + type + ".pdf", folderID, 'application/pdf') // Pass buffer
        ]);
        return true;
    } catch (error) {
        console.error(`Error processing ${type} PDF for client ${client.rfc}:`, error);
        // Log the specific error causing the catch block
        console.error(error);
        return false;
    }
}

async function getActiveClients() {
    let pool;
    try {
        pool = new sql.ConnectionPool(sqlConfig);
        await pool.connect();
        const result = await pool.request()
            .query("SELECT c.id, c.rfc, c.name FROM tb_clientes c WHERE c.active=1 ORDER BY c.rfc"); // Corrected SQL query
        return result.recordset;
    } catch (err) {
        console.error('SQL Server error in getActiveClients:', err); // Added more specific error logging
        throw err;
    } finally {
        if (pool) {
            try {
                await pool.close();
            } catch (closeErr) {
                console.error('SQL Server error closing pool in getActiveClients:', closeErr);
            }
        }
    }
}

async function getActiveCIECClients() {
    let pool;
    try {
        pool = new sql.ConnectionPool(sqlConfig);
        await pool.connect();
        // Assuming tb_clientes has rfc, ciec and an active status column
        const result = await pool.request()
            .query("SELECT rfc, ciec FROM tb_clientes WHERE ciec IS NOT NULL AND rfc IS NOT NULL AND active=1 ORDER BY rfc");
        return result.recordset;
    } catch (err) {
        console.error('SQL Server error fetching CIEC clients:', err);
        throw err;
    } finally {
        if (pool) {
            try {
                await pool.close();
            } catch (closeErr) {
                console.error('SQL Server error closing pool in getActiveCIECClients:', closeErr);
            }
        }
    }
}

// Execute scheduler if this file is run directly
if (require.main === module) {
    startScheduler();

    // Optionally, run main immediately for testing
    main().catch(console.error);
}

// Add this function at the end of the file before the module.exports
async function deleteFolderContents(folderId) {
    if (!folderId) return;

    try {
        console.log(`Deleting contents of folder ID: ${folderId}`);
        await deleteFolderById(folderId, true); // true means keep the folder but delete contents
        console.log(`Successfully deleted contents of folder ID: ${folderId}`);
    } catch (error) {
        console.error(`Error deleting folder contents for ID ${folderId}:`, error);
        throw error;
    }
}

async function parsePdf(base64Pdf, fileName = 'pdf') {
    try {
        const dataBuffer = Buffer.from(base64Pdf, 'base64');
        // Limit parsing to the first page
        const data = await pdfParse(dataBuffer, { max: 1 });

        return data.text.split('\n')[4];
    } catch (error) {
        console.error(`Error parsing ${fileName}:`, error);
    }
}

// Export functions for testing or external use
module.exports = {
    getActiveClients,
    getActiveCIECClients, // Changed from getActiveClientsMySQL
    processPDF,
    processCuadros,
    getPreviousMonthName,
    getPreviousMonthYear,
    main,
    startScheduler,
    deleteFolderContents
};


