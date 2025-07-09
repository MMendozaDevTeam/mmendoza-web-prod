const axios = require('axios');

async function fetchBASE64pdf(client, endpoint) {
    console.log(client);
    // Check for client object and presence of rfc/RFC and ciec/CIEC
    if (!client || (!client.rfc && !client.RFC) || (!client.ciec && !client.CIEC)) {
        // Include the actual client object in the error for better debugging
        throw new Error(`Invalid client data - missing RFC or CIEC. Received: ${JSON.stringify(client)}`);
    }

    // Determine RFC and CIEC, preferring lowercase if available
    const rfc = client.rfc || client.RFC;
    const ciec = client.ciec || client.CIEC;

    try {

        const response = await axios.post(endpoint, {
            RFC: rfc, // Use determined rfc
            CIEC: ciec // Use determined ciec
        }, {
            headers: {
                'Content-Type': 'application/json'
            }
        });

        // Validate response
        if (!response.data || !response.data.PDF_Base64) {
            // Use determined rfc in error message
            throw new Error(`Invalid response format for client ${rfc}`);
        }

        // Return with proper data URL prefix
        return "data:application/pdf;base64," + response.data.PDF_Base64;
    } catch (error) {

        // Extract the most useful error information
        const errorDetail = error.response ?
            `Status: ${error.response.status}, Message: ${JSON.stringify(error.response.data)}` :
            error.message;

        // Throw error with client information (using determined rfc)
        throw new Error(`Failed for client ${rfc}: ${errorDetail}`);
    }
}

module.exports = {
    fetchBASE64pdf
};