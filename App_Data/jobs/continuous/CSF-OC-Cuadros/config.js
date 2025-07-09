/**
 * Configuration file for the application
 * Contains database credentials, API endpoints, and other settings
 * In production, consider using environment variables or a secure vault
 */
exports.config = {
    sqlServer: {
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
    },
    mysql: {
        host: 'mmendoza.local',
        user: 'contabilidad',
        password: 'C@nt@B1l1d@D',
        database: 'mmendoza',
        waitForConnections: true,
        connectionLimit: 10,
        queueLimit: 0
    },
    endpoints: {
        opinionCumplimiento: 'http://18.216.221.20:5000/get_pdf',//'http://127.0.0.1:8005/oc',
        constanciaSituacion: 'http://18.216.221.20:5001/get_second_pdf'//'http://127.0.0.1:8005/csf'
    },
    googleDrive: {
        rootFolderId: '1pv8MY2AT3ro6n6RUuP2nWe59EIIEBm1A'
    },
    processing: {
        batchSize: {
            cuadros: 5,
            pdfs: 3
        }
    }
};
