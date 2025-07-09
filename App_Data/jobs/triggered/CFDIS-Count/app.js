const axios = require('axios');
const sql = require('mssql');

// SQL Server Configuration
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

// Function to fetch data from API
async function fetchDataFromAPI(rfc) {
    try {
        const currentDate = new Date();
        const initDate = `${currentDate.getFullYear()}-01-01`;
        const lastDate = currentDate.toISOString().split('T')[0]; // Format: YYYY-MM-DD

        const url = "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha";

        // Using axios to make a POST request with form data
        const response = await axios.post(url, {
            apikey: "6831c74f-6209-40b8-94f6-dbbe07f06f16",
            fechaIni: initDate,
            fechaFin: lastDate,
            rfc: rfc
        }, {
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            // Transform request data to form-urlencoded format
            transformRequest: [(data) => {
                return Object.entries(data)
                    .map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(value)}`)
                    .join('&');
            }]
        });
        return response.data.totalRegistros;
    } catch (error) {
        console.error('Error fetching data from API:', error.message);
        throw error;
    }
}

// Function to update data in SQL Server
async function updateSQLServer(rfc, data) {
    try {
        await sql.connect(sqlConfig);
        const request = new sql.Request();
        const query = `UPDATE tb_clientes 
                     SET cfdiscount = @cfdiscount 
                     WHERE rfc = @rfc`; // Updated to use UPDATE syntax

        request.input('cfdiscount', sql.Int, data);
        request.input('rfc', sql.VarChar, rfc); // Add RFC as a parameter
        // Add more inputs as needed

        await request.query(query);
        console.log('Record updated in SQL Server');
    } catch (error) {
        console.error('SQL Server Error:', error.message);
        throw error;
    } finally {
        // Close the connection
        sql.close();
    }
}

// Function to get all RFCs from the database
async function getAllRFCs() {
    try {
        const pool = await sql.connect(sqlConfig);
        const result = await pool.request()
            .query('SELECT rfc FROM tb_clientes WHERE active = 1');

        return result.recordset.map(record => record.rfc);
    } catch (error) {
        console.error('Error getting RFCs from database:', error.message);
        throw error;
    } finally {
        sql.close();
    }
}

// Helper function to add delay between API calls
function delay(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

async function fetchAndInsertData(rfc) {
    try {
        console.log(`[${new Date().toISOString()}] Fetching data from API for RFC: ${rfc}`);
        const data = await fetchDataFromAPI(rfc);

        console.log(`[${new Date().toISOString()}] Updating data in SQL Server for RFC: ${rfc}`);
        await updateSQLServer(rfc, data);

        console.log(`[${new Date().toISOString()}] Process completed successfully for RFC: ${rfc}`);
        return true;
    } catch (error) {
        console.error(`[${new Date().toISOString()}] Error processing RFC ${rfc}:`, error.message);
        return false;
    }
}

// Main execution function to process all RFCs
async function processAllRFCs() {
    try {
        console.log(`[${new Date().toISOString()}] Retrieving all RFCs from database...`);
        const rfcs = await getAllRFCs();
        console.log(`[${new Date().toISOString()}] Found ${rfcs.length} RFCs to process`);

        let successCount = 0;
        let failureCount = 0;

        for (const rfc of rfcs) {
            const success = await fetchAndInsertData(rfc);
            if (success) {
                successCount++;
            } else {
                failureCount++;
            }
            // Add a small delay to prevent overwhelming the API
            await delay(1000);
        }

        console.log(`[${new Date().toISOString()}] All RFCs processed. Success: ${successCount}, Failures: ${failureCount}`);
    } catch (error) {
        console.error(`[${new Date().toISOString()}] Fatal error in processing RFCs:`, error.message);
    }
}

// Execute the process once when the script runs
processAllRFCs();