const firebase = require('firebase/app');
require('firebase/auth');
const { getStorage, ref, uploadBytes, getDownloadURL } = require('firebase/storage');
const { getAuth, signInWithEmailAndPassword } = require('firebase/auth');
const sql = require('mssql');

// Move configuration to a separate file
// Firebase configuration
const firebaseConfig = {
    apiKey: "AIzaSyAlAaWR6h6SV1JYUSAK14fCVgjG0XxvEak",
    authDomain: "mmendoza-7deb9.firebaseapp.com",
    storageBucket: "mmendoza-7deb9.appspot.com"
};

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

// API configuration
const apiConfig = {
    endpoint: 'http://18.216.221.20:5000/get_pdf',
    email: "mmendoza@itlab.com.mx",
    password: "mmendoza2021",
    timeout: 30000 // 30 seconds
};

// Initialize Firebase
const app = firebase.initializeApp(firebaseConfig);
const storage = getStorage(app);
const firebaseAuth = getAuth(app);

// Create a SQL connection pool for better performance
const sqlPool = new sql.ConnectionPool(sqlConfig);
const poolConnect = sqlPool.connect();

// State with expiration tracking
let authState = {
    user: null,
    expiry: null
};

async function getID(rfc, tipo, url) {
    if (!rfc || !tipo || !url) {
        throw new Error('Missing required parameters for database update');
    }

    try {
        // Ensure pool is connected
        await poolConnect;

        // Use a single transaction for better performance and data integrity
        const transaction = new sql.Transaction(await sqlPool);
        await transaction.begin();

        try {
            const request = new sql.Request(transaction);

            // Get client ID
            const result = await request
                .input('rfc', sql.VarChar, rfc)
                .query('SELECT id FROM dbo.tb_clientes WHERE rfc = @rfc');

            if (!result.recordset || !result.recordset.length === 0) {
                throw new Error(`No client found with RFC: ${rfc}`);
            }

            const id = result.recordset[0].id;

            // Delete existing records
            await request
                .input('id', sql.Int, id)
                .input('tipo', sql.VarChar, tipo)
                .query('DELETE FROM tb_clientes_archivos_para_api WHERE cliente_id = @id AND tipo = @tipo');

            // Insert new record
            await request
                .input('fileName', sql.VarChar, `${rfc}_${tipo}.pdf`)
                .input('url', sql.VarChar, url)
                .query(`
                    INSERT INTO tb_clientes_archivos_para_api 
                    (cliente_id, fileName, google_url, upload_date, active, tipo)
                    VALUES (@id, @fileName, @url, GETDATE(), 1, @tipo)
                `);

            // Commit transaction
            await transaction.commit();
            return id;
        } catch (err) {
            // Rollback on error
            await transaction.rollback();
            throw err;
        }
    } catch (err) {
        console.error('SQL error:', err);
        throw err;
    }
}

// Authentication with token caching
async function authInit() {
    try {
        // Check if we have a valid authentication that hasn't expired
        const now = Date.now();
        if (authState.user && authState.expiry && now < authState.expiry) {
            console.log('Using cached authentication');
            return authState.user;
        }

        console.log('Obtaining new Firebase authentication token');
        const userCredential = await signInWithEmailAndPassword(
            firebaseAuth,
            apiConfig.email,
            apiConfig.password
        );

        // Cache the auth token with an expiry (1 hour is typical for Firebase)
        authState.user = userCredential.user;
        authState.expiry = now + (55 * 60 * 1000); // 55 minutes in milliseconds

        return authState.user;
    } catch (error) {
        console.error("Authentication failed:", error);
        throw error;
    }
}

// Optimize upload functions by combining shared logic
async function uploadBuffer(buffer, clientID, fileName) {
    if (!buffer) throw new Error("Missing file data");
    if (!clientID) throw new Error("Missing client ID");
    if (!fileName) throw new Error("Missing file name");

    try {
        await authInit();

        const sanitizedClientID = encodeURIComponent(clientID);
        const sanitizedFileName = encodeURIComponent(fileName);
        const storagePath = `Archivos Clientes/${sanitizedClientID}/${sanitizedFileName}`;
        const storageRef = ref(storage, storagePath);

        const snapshot = await uploadBytes(storageRef, buffer);
        const downloadUrl = await getDownloadURL(snapshot.ref);

        return {
            fileName,
            downloadUrl,
            size: Buffer.isBuffer(buffer) ? buffer.length : 'unknown'
        };
    } catch (error) {
        console.error(`Upload failed for ${fileName}:`, error);
        throw error;
    }
}

module.exports = {
    getID,
    uploadBuffer,
};