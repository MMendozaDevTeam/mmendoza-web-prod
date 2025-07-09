const sql = require('mssql');
const axios = require('axios');
const FormData = require('form-data');


// SQL Server configuration
const sqlConfig = {
    user: 'mmendoza-server-admin',
    password: 'P@to0102',
    server: 'mmendoza-server.database.windows.net',
    database: 'mmendoza-database',
    options: {
        trustServerCertificate: true,
        encrypt: true, // for Azure
        connectTimeout: 30000, // 30 seconds
        requestTimeout: 30000, // 30 seconds
        pool: {
            max: 10,
            min: 0,
            idleTimeoutMillis: 30000
        }
    }
};

// Token cache variables
let cachedToken = null;
let tokenTimestamp = null;
const TOKEN_EXPIRATION_MS = 60 * 60 * 1000; // 50 minutes in milliseconds

// Check if cached token is still valid
function isCachedTokenValid() {
    if (!cachedToken || !tokenTimestamp) return false;
    const now = new Date().getTime();
    return (now - tokenTimestamp) < TOKEN_EXPIRATION_MS;
}

async function getToken() {
    try {
        // Return cached token if valid
        if (isCachedTokenValid()) {
            console.log('Using cached token');
            return cachedToken;
        }

        console.log('Fetching new token from database');
        await sql.connect(sqlConfig);
        const result = await sql.query(`SELECT
	TOP 1 et.token
FROM
	tb_empleados_tokens et
INNER JOIN tb_empleados e ON
	e.id = et.id_employee
WHERE
	e.username = 'hectorjosees'
ORDER BY
	et.login_date DESC;`);

        // Update cache
        cachedToken = result.recordset[0].token;
        tokenTimestamp = new Date().getTime();

        return cachedToken;
    } catch (err) {
        console.error('SQL error:', err);
        throw err;
    } finally {
        await sql.close();
    }
}

async function uploadData(tipoArchivos, filename, buffer) {
    let userName = 'hectorjosees'; // Example value
    let token = await getToken(); // Example value
    var postData = new FormData();
    postData.append("method", "subirArchivos");
    postData.append("tipoArchivos", tipoArchivos);
    postData.append("userName", userName);
    postData.append("token", token);

    try {
        if (buffer) {
            postData.append('file', buffer, filename);
            console.log(`Appending PDF from base64 string as ${filename}`);
        } else {
            console.error(`Error: Failed to fetch base64 PDF for ${filename} or base64 string was empty.`);
            // Optionally, handle this error, e.g., by not sending the request
        }
    } catch (apiError) {
        console.error(`Error fetching or processing base64 PDF: ${apiError.message}`);
        // Handle API or base64 processing error
    }
    // --- End Add PDF file ---

    // Replace '/api/upload' with your actual API endpoint
    const url = "https://www.consultoresyasesoresmmendoza.com/controllers/configuracion_controller.aspx";

    console.log("Sending data to:", url);

    try {
        const response = await axios.post(url, postData, {
            headers: {
                ...postData.getHeaders() // Important for multipart/form-data
            }
        });
        console.log("Upload successful:", response.data);
        return response.data;
    } catch (error) {
        if (error.response) {
            // The request was made and the server responded with a status code
            // that falls out of the range of 2xx
            console.error("Error data:", error.response.data);
            console.error("Error status:", error.response.status);
            console.error("Error headers:", error.response.headers);
        } else if (error.request) {
            // The request was made but no response was received
            console.error("Error request:", error.request);
        } else {
            // Something happened in setting up the request that triggered an Error
            console.error('Error message:', error.message);
        }
        console.error("Error config:", error.config);
        throw error; // Re-throw the error if you want calling code to handle it
    }
}

module.exports = {
    uploadData
};