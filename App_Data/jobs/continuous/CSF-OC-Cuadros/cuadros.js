const axios = require('axios');
const FormData = require('form-data'); // Add FormData dependency
const { JSDOM } = require('jsdom'); // Add JSDOM for XML parsing
const sql = require('mssql'); // Add SQL Server dependency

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

// Function to convert XML to JSON
function xmlToJson(xml) {

    // Create the return object
    var obj = {};

    if (xml.nodeType == 1) { // element
        // do attributes
        if (xml.attributes.length > 0) {
            obj["@attributes"] = {};
            for (var j = 0; j < xml.attributes.length; j++) {
                var attribute = xml.attributes.item(j);
                obj["@attributes"][attribute.nodeName] = attribute.nodeValue;
            }
        }
    } else if (xml.nodeType == 3) { // text
        obj = xml.nodeValue;
    }

    // do children
    if (xml.hasChildNodes()) {
        for (var i = 0; i < xml.childNodes.length; i++) {
            var item = xml.childNodes.item(i);
            var nodeName = item.nodeName;
            if (typeof (obj[nodeName]) == "undefined") {
                obj[nodeName] = xmlToJson(item);
            } else {
                if (typeof (obj[nodeName].push) == "undefined") {
                    var old = obj[nodeName];
                    obj[nodeName] = [];
                    obj[nodeName].push(old);
                }
                obj[nodeName].push(xmlToJson(item));
            }
        }
    }
    return obj;
};

// Function to process a single client
async function processClient(client) {
    console.log(`Processing client: ${client.rfc}`);

    const rfc = client.rfc;
    const id_user = client.id;

    // Determine the date range based on the current day
    const today = new Date();
    const currentDayOfMonth = today.getDate();
    let startDate, endDate;

    if (currentDayOfMonth >= 20) {
        // Use current month
        const firstDayCurrentMonth = new Date(today.getFullYear(), today.getMonth(), 1);
        const lastDayCurrentMonth = new Date(today.getFullYear(), today.getMonth() + 1, 0);
        startDate = firstDayCurrentMonth.toISOString().split('T')[0]; // Format as YYYY-MM-DD
        endDate = lastDayCurrentMonth.toISOString().split('T')[0]; // Format as YYYY-MM-DD
        console.log(`Using current month range: ${startDate} to ${endDate}`);
    } else {
        // Use previous month
        const firstDayLastMonthDate = new Date(today.getFullYear(), today.getMonth() - 1, 1);
        const lastDayLastMonthDate = new Date(today.getFullYear(), today.getMonth(), 0);
        startDate = firstDayLastMonthDate.toISOString().split('T')[0]; // Format as YYYY-MM-DD
        endDate = lastDayLastMonthDate.toISOString().split('T')[0]; // Format as YYYY-MM-DD
        console.log(`Using previous month range: ${startDate} to ${endDate}`);
    }

    var myParm = new FormData();
    myParm.append("apikey", "6831c74f-6209-40b8-94f6-dbbe07f06f16");
    myParm.append("fechaIni", startDate); // Use calculated start date
    myParm.append("fechaFin", endDate);   // Use calculated end date
    myParm.append("rfc", rfc);
    myParm.append("estatus", "vigente");
    try {
        const response = await axios({
            method: 'post',
            url: 'https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha',
            data: myParm,
            headers: {
                ...myParm.getHeaders()
            },
        });

        const data = response.data;
        if (data.codigo === 200) {
            var myDecodedString
            myUUIDs = data.data

            if (myUUIDs.length > 0) {
                var myTable = [];

                var Ingreso_subtotalResumen = 0
                var Ingreso_iva8Resumen = 0
                var Ingreso_iva16Resumen = 0
                var Ingreso_TotalImpuestosTrasladadosResumen = 0
                var Ingreso_retISRResumen = 0
                var Ingreso_retIVAResumen = 0
                var Ingreso_TotalImpuestosRetenidosResumen = 0
                var Ingreso_descuentoResumen = 0
                var Ingreso_totalResumen = 0

                var gasto_subtotalResumen = 0
                var gasto_iva8Resumen = 0
                var gasto_iva16Resumen = 0
                var gasto_TotalImpuestosTrasladadosResumen = 0
                var gasto_retISRResumen = 0
                var gasto_retIVAResumen = 0
                var gasto_TotalImpuestosRetenidosResumen = 0
                var gasto_descuentoResumen = 0
                var gasto_totalResumen = 0

                for (var i = 0; i < myUUIDs.length; i++) {
                    var clasificacion = "N/A"
                    var TipodeComprobante = "OTRO"
                    var TotalImpuestosTrasladados = 0
                    var TotalImpuestosRetenidos = 0
                    var iva8 = 0
                    var iva16 = 0
                    var retIVA = 0
                    var retISR = 0
                    var descuento = 0
                    var RegimenFiscal = "n/a"
                    var RegimenFiscalReceptor = "n/a"
                    var Moneda = "n/a"
                    var UsoCFDI = "n/a"

                    if (myUUIDs[i].xml != "Pendiente" && myUUIDs[i].xml != "No disponible") {

                        myDecodedString = Buffer.from(data.data[i].xml, 'base64').toString('utf-8');

                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                        myDecodedString = myDecodedString.replace('AÃ±o', 'Anio')

                        // Create a DOM parser using JSDOM
                        const dom = new JSDOM('');
                        const parser = new dom.window.DOMParser();
                        const xmlDoc = parser.parseFromString(myDecodedString, "text/xml");

                        var jsonString = JSON.stringify(xmlToJson(xmlDoc));
                        var obj = JSON.parse(jsonString);

                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Emisor"]) != "undefined") {
                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"]) != "undefined") {
                                RegimenFiscal = obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"].RegimenFiscal
                            }
                        }

                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Receptor"]) != "undefined") {

                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor) != "undefined") {
                                RegimenFiscalReceptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor
                            }

                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI) != "undefined") {
                                UsoCFDI = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI
                            }
                        }

                        if (typeof (obj["cfdi:Comprobante"]["@attributes"].Moneda) != "undefined") {
                            Moneda = obj["cfdi:Comprobante"]["@attributes"].Moneda
                        }

                        if (typeof (obj["cfdi:Comprobante"]["@attributes"].Descuento) != "undefined") {
                            descuento = obj["cfdi:Comprobante"]["@attributes"].Descuento
                        }

                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]) != "undefined") {
                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"]) != "undefined") {
                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosTrasladados) != "undefined") {
                                    TotalImpuestosTrasladados = TotalImpuestosTrasladados + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosTrasladados)

                                    if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]) != "undefined") {
                                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]) != "undefined") {
                                            var traslados = []
                                            traslados = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]

                                            if (traslados.length > 0) {
                                                for (var n = 0; n < traslados.length; n++) {
                                                    if (traslados[n]["@attributes"].TasaOCuota === "0.080000") {
                                                        iva8 = iva8 + parseFloat(traslados[n]["@attributes"].Importe)
                                                    } else if (traslados[n]["@attributes"].TasaOCuota === "0.160000") {
                                                        iva16 = iva16 + parseFloat(traslados[n]["@attributes"].Importe)
                                                    }
                                                }
                                            } else {
                                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota) != "undefined") {
                                                    if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.080000" || obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.08") {
                                                        iva8 = iva8 + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].Importe)
                                                    } else if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.160000" || obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.16") {
                                                        iva16 = iva16 + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].Importe)
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosRetenidos) != "undefined") {
                                    TotalImpuestosRetenidos = TotalImpuestosRetenidos + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosRetenidos)

                                    if (parseFloat(TotalImpuestosRetenidos) > 0) {
                                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]) != "undefined") {
                                            var retensiones = []
                                            retensiones = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]
                                            if (retensiones.length > 0) {

                                                for (var m = 0; m < retensiones.length; m++) {
                                                    if (retensiones[m]["@attributes"].Impuesto === "001") {
                                                        retISR = retISR + parseFloat(retensiones[m]["@attributes"].Importe)
                                                    } else if (retensiones[m]["@attributes"].Impuesto === "002") {
                                                        retIVA = retIVA + parseFloat(retensiones[m]["@attributes"].Importe)
                                                    }
                                                }
                                            } else {
                                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Importe) != "undefined") {
                                                    if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Impuesto === "001") {
                                                        retISR = parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Importe)
                                                    } else if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Impuesto === "002") {
                                                        retIVA = parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Importe)
                                                    }
                                                }
                                            }


                                        }
                                    }
                                }
                            }
                        }

                        if (myUUIDs[i].rfcReceptor === rfc && myUUIDs[i].tipoDeComprobante === "I") {
                            clasificacion = "Egreso"
                        } else if (myUUIDs[i].rfcEmisor === rfc && myUUIDs[i].tipoDeComprobante === "N") {
                            clasificacion = "Egreso"
                        } else if (myUUIDs[i].rfcReceptor === rfc && myUUIDs[i].tipoDeComprobante === "N") {
                            clasificacion = "Ingreso"
                        } else if (myUUIDs[i].rfcEmisor === rfc && myUUIDs[i].tipoDeComprobante != "N") {
                            clasificacion = "Ingreso"
                        } else if (myUUIDs[i].rfcReceptor === rfc && myUUIDs[i].tipoDeComprobante === "P") {
                            clasificacion = "Egreso"
                        } else if (myUUIDs[i].rfcEmisor === rfc && myUUIDs[i].tipoDeComprobante != "E") {
                            clasificacion = "Egreso"
                        } else if (myUUIDs[i].tipoDeComprobante === "I") {
                            clasificacion = "Ingreso"
                        }

                        if (myUUIDs[i].tipoDeComprobante === "I") {
                            TipodeComprobante = "Ingreso"
                        } else if (myUUIDs[i].tipoDeComprobante === "N") {
                            TipodeComprobante = "Nomina"
                        } else if (myUUIDs[i].tipoDeComprobante === "E") {
                            TipodeComprobante = "Egreso"
                        } else if (myUUIDs[i].tipoDeComprobante === "P") {
                            TipodeComprobante = "Pago"
                        }

                        var myRow = [
                            myUUIDs[i].uuid,
                            myUUIDs[i].fechaEmision,
                            myUUIDs[i].rfcEmisor,
                            RegimenFiscal,
                            myUUIDs[i].rfcReceptor,
                            RegimenFiscalReceptor,
                            iva8,
                            iva16,
                            TotalImpuestosTrasladados,
                            retISR,
                            retIVA,
                            TotalImpuestosRetenidos,
                            myUUIDs[i].subtotal,
                            myUUIDs[i].total,
                            Moneda,
                            clasificacion,
                            descuento,
                            TipodeComprobante,
                            myUUIDs[i].formaPago,
                            myUUIDs[i].metodoPago,
                            UsoCFDI
                        ]

                        if (clasificacion === "Ingreso") {

                            Ingreso_subtotalResumen += parseFloat(myUUIDs[i].subtotal)
                            Ingreso_iva8Resumen += parseFloat(iva8)
                            Ingreso_iva16Resumen += parseFloat(iva16)
                            Ingreso_TotalImpuestosTrasladadosResumen += parseFloat(TotalImpuestosTrasladados)
                            Ingreso_retISRResumen += parseFloat(retISR)
                            Ingreso_retIVAResumen += parseFloat(retIVA)
                            Ingreso_TotalImpuestosRetenidosResumen += parseFloat(TotalImpuestosRetenidos)
                            Ingreso_descuentoResumen += parseFloat(descuento)
                            Ingreso_totalResumen += parseFloat(myUUIDs[i].total)

                        } else if (clasificacion === "Egreso") {

                            gasto_subtotalResumen += parseFloat(myUUIDs[i].subtotal)
                            gasto_iva8Resumen += parseFloat(iva8)
                            gasto_iva16Resumen += parseFloat(iva16)
                            gasto_TotalImpuestosTrasladadosResumen += parseFloat(TotalImpuestosTrasladados)
                            gasto_retISRResumen += parseFloat(retISR)
                            gasto_retIVAResumen += parseFloat(retIVA)
                            gasto_TotalImpuestosRetenidosResumen += parseFloat(TotalImpuestosRetenidos)
                            gasto_descuentoResumen += parseFloat(descuento)
                            gasto_totalResumen += parseFloat(myUUIDs[i].total)

                        }
                        myTable.push(myRow)
                    }
                }
                var postData = new FormData();
                postData.append("method", "generarCuadros")
                postData.append("id_user", id_user)
                postData.append("facturasData", JSON.stringify(myTable))
                postData.append("userName", "hectorjosees")
                postData.append("token", await getToken())
                try {
                    const response = await axios({
                        method: 'post',
                        url: 'https://www.consultoresyasesoresmmendoza.com/controllers/configuracion_controller.aspx',
                        data: postData
                    });
                    // console.log(`Response from cuadro generation for client ${rfc}:`, response);
                    return response.data;

                } catch (error) {
                    handleAxiosError(error, rfc);
                }

            } else {
                console.log(`No records found for client ${rfc} in the selected date range`);
            }
        } else {
            console.error(`Error for client ${rfc}: ${data.mensaje}`);
        }
    } catch (error) {
        handleAxiosError(error, rfc);
    }
}

// Helper function to handle axios errors
function handleAxiosError(error, rfc) {
    if (error.response) {
        if (error.response.status === 401) {
            console.error(`Authentication error for client ${rfc}`);
        }
        if (error.response.status === 403) {
            console.error(`Access denied for client ${rfc}`);
        }
    } else {
        console.error(`Error processing client ${rfc}:`, error);
    }
}

module.exports = {
    processClient
};