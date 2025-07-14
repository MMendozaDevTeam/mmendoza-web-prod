var id_user = 0

let USDollar = new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD',
});

$(document).ready(function () {

    checkPageAccess("xml")
    id_user = obtenerValorParametro('id');
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        format: 'yyyy-mm-dd',
        todayHighlight: true,
        weekStart: 1
    });
    //cargarselectXML()
});

function generarDiot() {
    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()


    if (fecha_desde === "" || fecha_hasta === "") {
        $("#divXMLActivos").html("<div class='alert alert-danger'>Ingrese las fechas</div>");
    } else if (fecha_desde.substring(0, 4) != fecha_hasta.substring(0, 4)) {
        $("#divXMLActivos").html("<div class='alert alert-danger'>Las fechas deben de ser del mimo año</div>");
    } else {
        var postData = new FormData();
        postData.append("method", "getClientDataByIDK")
        postData.append("id_user", id_user)
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function (data) {
                //console.log(data)
                var myObj = JSON.parse(data)
                //console.log(obj.Table)
                var rfc = myObj.Table[0].rfc
                //console.log(rfc)
                var myParm = {};
                myParm.fechaIni = fecha_desde
                myParm.fechaFin = fecha_hasta
                myParm.rfc = rfc
                $.ajax({
                    url: "https://api.mmendoza.duckdns.org/diot",
                    type: "POST",
                    contentType: "application/json",
                    data: JSON.stringify(myParm),
                    success: function (response, status, xhr) {
                        const contentDisposition = xhr.getResponseHeader("Content-Disposition");
                        const fileName =
                            contentDisposition &&
                                contentDisposition.match(/filename="(.+)"/)
                                ? contentDisposition.match(/filename="(.+)"/)[1]
                                : myParm.rfc + "_DIOT.txt";
                        const blob = new Blob([response]);
                        const link = document.createElement("a");
                        link.href = URL.createObjectURL(blob);
                        link.download = fileName;
                        link.click();
                    },
                    error: function (xhr, status, error) {
                        console.error("Error:", error);
                        alert("Failed to send data or download the file.");
                    },
                    xhrFields: {
                        responseType: "blob", // Expect the response as a Blob
                    },
                });
            },
            complete: function () {
                hideLoading();
            },
            error: function (data) {
                if (data.status === 401) {
                    logout();
                }
                if (data.status === 403) {
                    showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                }
            }
        });
    }

}


function generaPagos() {
    $.ajax({
        url: 'https://api.mmendoza.duckdns.org/rfc/pagos',
        type: 'GET',
        data: { id: 123 }, // Optional data to send with the request
        dataType: 'json',
        success: function (response) {
            console.log(response);
        },
        error: function (xhr, status, error) {
            console.error('Request failed: ', error);
        }
    });
}

function generarComplementos() {
   
    $("#cfdisCount").html('');

    $("#myLink").css('display', 'none')
    $("#myLink").attr('href', '');
   
    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()

    if (fecha_desde === "" || fecha_hasta === "") {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Ingrese las fechas</div>");
    } else if (fecha_desde.substring(0, 4) != fecha_hasta.substring(0, 4)) {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Las fechas deben de ser del mimo año</div>");
    } else {
        var postData = new FormData();
        postData.append("method", "getClientDataByIDK")
        postData.append("id_user", id_user)
        postData.append("userName", userName)
        postData.append("token", token)

        // Obtiene cliente, luego realiza solicitud de comprobantes tipo "P"
        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function(data) {
                //console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                var myParm = {};
                myParm.apikey = myObj.Table[0].myKey;
                myParm.fechaIni = fecha_desde;
                myParm.fechaFin = fecha_hasta;
                myParm.rfc = rfc;
                myParm.tipoDeComprobante = "P";

                $.ajax({
                    type: "POST",
                    url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
                    cache: false,
                    data: myParm,
                    async: false,
                    success: function (data) {
                        if (data.codigo === 200) {
                            var myUUIDs = data.data;
                            if (myUUIDs.length > 0) {
                                var myTable = [];

                                for (var i = 0; i < myUUIDs.length; i++) {
                                    var clasificacion = myUUIDs[i].rfcEmisor === rfc ? "Ingreso" : "Gasto";
                                    var TipodeComprobante = "Pago";
                                    var TotalImpuestosTrasladados = 0;
                                    var TotalImpuestosRetenidos = 0;
                                    var iva8 = 0;
                                    var iva16 = 0;
                                    var retIVA = 0;
                                    var retISR = 0;
                                    var descuento = 0;
                                    var RegimenFiscal = "";
                                    var RegimenFiscalReceptor = "";
                                    var Moneda = "";
                                    var UsoCFDI = "";
                                    var fechaPago = "";
                                    var subtotal = 0;
                                    var total = 0;
                                    var formaPago = "";

                                    if (myUUIDs[i].xml !== "Pendiente" && myUUIDs[i].xml !== "No disponible") {
                                        var myDecodedString = atob(myUUIDs[i].xml);
                                        myDecodedString = myDecodedString.replace(/AÃ±o/g, 'Anio');

                                        // Ensure XML starts with '<'
                                        while (myDecodedString.charAt(0) !== '<' && myDecodedString.length > 0) {
                                            myDecodedString = myDecodedString.substring(1);
                                        }

                                        var xmlDoc = new DOMParser().parseFromString(myDecodedString, "text/xml");
                                        var obj = xmlToJson(xmlDoc);

                                        console.log(obj);

                                        // Regimen Fiscal Emisor
                                        if (obj["cfdi:Comprobante"]["cfdi:Emisor"]?.["@attributes"]?.RegimenFiscal) {
                                            RegimenFiscal = obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"].RegimenFiscal;
                                        }

                                        // Regimen Fiscal Receptor and UsoCFDI
                                        if (obj["cfdi:Comprobante"]["cfdi:Receptor"]?.["@attributes"]) {
                                            RegimenFiscalReceptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor || "";
                                            UsoCFDI = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI || "";
                                        }

                                        // Moneda (from pago20:Pago for payment CFDI)
                                        Moneda = obj["cfdi:Comprobante"]["cfdi:Complemento"]?.["pago20:Pagos"]?.["pago20:Pago"]?.["@attributes"]?.MonedaP ||
                                            obj["cfdi:Comprobante"]["@attributes"].Moneda || "XXX";

                                        // Descuento
                                        descuento = obj["cfdi:Comprobante"]["@attributes"].Descuento || "0";

                                        // Payment-specific fields (pago20:Pagos)
                                        //if (obj["cfdi:Comprobante"]["cfdi:Complemento"]?.["pago20:Pagos"]) {
                                        //    var totales = obj["cfdi:Comprobante"]["cfdi:Complemento"]["pago20:Pagos"]["pago20:Totales"]?.["@attributes"];
                                        //    var pago = obj["cfdi:Comprobante"]["cfdi:Complemento"]["pago20:Pagos"]["pago20:Pago"]?.["@attributes"];

                                        //    if (totales) {
                                        //        iva8 = parseFloat(totales.TotalTrasladosImpuestoIVA8) || 0;
                                        //        iva16 = parseFloat(totales.TotalTrasladosImpuestoIVA16) || 0;
                                        //        TotalImpuestosTrasladados = (parseFloat(totales.TotalTrasladosImpuestoIVA8) || 0) +
                                        //            (parseFloat(totales.TotalTrasladosImpuestoIVA16) || 0);
                                        //        subtotal = (parseFloat(totales.TotalTrasladosBaseIVA8) || 0) +
                                        //            (parseFloat(totales.TotalTrasladosBaseIVA16) || 0) +
                                        //            (parseFloat(totales.TotalTrasladosBaseIVA0) || 0);
                                        //        total = parseFloat(totales.MontoTotalPagos) || 0;
                                        //    }
                                        //    if (pago) {
                                        //        fechaPago = pago.FechaPago || "";
                                        //        formaPago = pago.FormaDePagoP || "";
                                        //    }
                                        //}

                                        if (obj["cfdi:Comprobante"]["cfdi:Complemento"]?.["pago20:Pagos"]) {
                                            var totales = obj["cfdi:Comprobante"]["cfdi:Complemento"]["pago20:Pagos"]["pago20:Totales"]?.["@attributes"];
                                            var pago = obj["cfdi:Comprobante"]["cfdi:Complemento"]["pago20:Pagos"]["pago20:Pago"]?.["@attributes"];
                                            var impuestosP = obj["cfdi:Comprobante"]["cfdi:Complemento"]["pago20:Pagos"]["pago20:Pago"]?.["pago20:ImpuestosP"]?.["pago20:RetencionesP"]?.["pago20:RetencionP"];

                                            if (totales) {
                                                iva8 = parseFloat(totales.TotalTrasladosImpuestoIVA8) || 0;
                                                iva16 = parseFloat(totales.TotalTrasladosImpuestoIVA16) || 0;
                                                TotalImpuestosTrasladados = (parseFloat(totales.TotalTrasladosImpuestoIVA8) || 0) +
                                                    (parseFloat(totales.TotalTrasladosImpuestoIVA16) || 0);
                                                subtotal = (parseFloat(totales.TotalTrasladosBaseIVA8) || 0) +
                                                    (parseFloat(totales.TotalTrasladosBaseIVA16) || 0) +
                                                    (parseFloat(totales.TotalTrasladosBaseIVA0) || 0);
                                                total = parseFloat(totales.MontoTotalPagos) || 0;
                                            }
                                            if (pago) {
                                                fechaPago = pago.FechaPago || "";
                                                formaPago = pago.FormaDePagoP || "";
                                            }
                                            if (impuestosP) {
                                                impuestosP = Array.isArray(impuestosP) ? impuestosP : [impuestosP];
                                                impuestosP.forEach(retencion => {
                                                    if (retencion["@attributes"].ImpuestoP === "001") {
                                                        retISR += parseFloat(retencion["@attributes"].ImporteP) || 0;
                                                    } else if (retencion["@attributes"].ImpuestoP === "002") {
                                                        retIVA += parseFloat(retencion["@attributes"].ImporteP) || 0;
                                                    }
                                                });
                                                TotalImpuestosRetenidos = retISR + retIVA;
                                            }
                                        }

                                        var myRow = [
                                            myUUIDs[i].uuid,
                                            myUUIDs[i].fechaEmision,
                                            myUUIDs[i].rfcEmisor,
                                            RegimenFiscal,
                                            myUUIDs[i].rfcReceptor,
                                            RegimenFiscalReceptor,
                                            iva8.toString(),
                                            iva16.toString(),
                                            TotalImpuestosTrasladados.toString(),
                                            retISR.toString(),
                                            retIVA.toString(),
                                            TotalImpuestosRetenidos.toString(),
                                            subtotal.toString(),
                                            total.toString(),
                                            Moneda,
                                            clasificacion,
                                            descuento.toString(),
                                            TipodeComprobante,
                                            formaPago,
                                            myUUIDs[i].metodoPago || "",
                                            UsoCFDI,
                                            fechaPago
                                        ];
                                        myTable.push(myRow);
                                    }
                                }

                                console.log("Parsed myTable:", myTable);

                                $("#cfdisCount").html("CFDIS: " + data.totalRegistros);
                                $("#cfdisCount").css('display', 'flex');

                                // Solicitud Generar excel
                                var postData = new FormData();
                                postData.append("method", "generarComplementos");
                                postData.append("id_user", id_user);
                                postData.append("facturasData", JSON.stringify(myTable));
                                postData.append("userName", userName);
                                postData.append("token", token);

                                $.ajax({
                                    type: "POST",
                                    data: postData,
                                    cache: false,
                                    processData: false,
                                    contentType: false,
                                    url: "/controllers/configuracion_controller.aspx",
                                    success: function (data) {
                                        $("#myLink").css('display', 'block');
                                        $("#myLink").attr('download', rfc + '.xlsx');
                                        $("#myLink").attr('textContent', 'Bajar Archivo');
                                        $("#myLink").attr('href', 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + data);
                                    },
                                    error: function (data) {
                                        if (data.status === 401) {
                                            logout();
                                        }
                                        if (data.status === 403) {
                                            showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full');
                                        }
                                    }
                                });
                            } else {
                                alert("No se encontraron registros de la fecha seleccionada");
                            }
                        } else {
                            alert("Error: " + data.mensaje + ", póngase en contacto con administrador del sistema");
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        console.error("Error fetching CFDI data:", textStatus, errorThrown);
                    }
                });
            }
                //function (data) {
                //console.log(data)
                //var myObj = JSON.parse(data)
                //var rfc = myObj.Table[0].rfc


                //var myParm = {};
                //myParm.apikey = myObj.Table[0].myKey;
                //myParm.fechaIni = fecha_desde
                //myParm.fechaFin = fecha_hasta
                //myParm.rfc = rfc
                //myParm.tipoDeComprobante = "P"
                ////myParm.estatus = "vigente"
                ////myParm.layout = "default"

                //$.ajax({
                //    type: "POST",
                //    url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
                //    cache: false,
                //    data: myParm,
                //    async: false,
                //    success: function (data) {
                //        //console.log("Response API:",data)
                //        if (data.codigo === 200) {
                //            //console.log(data)
                //            var myDecodedString
                //            myUUIDs = data.data



                //            if (myUUIDs.length > 0) {
                //                var myTable = [];

                //                for (var i = 0; i < myUUIDs.length; i++) {
                //                    var clasificacion = ""
                //                    var TipodeComprobante = "Pago"
                //                    var TotalImpuestosTrasladados = 0
                //                    var TotalImpuestosRetenidos = 0
                //                    var iva8 = 0
                //                    var iva16 = 0
                //                    var retIVA = 0
                //                    var retISR = 0
                //                    var descuento = 0
                //                    var RegimenFiscal = ""
                //                    var RegimenFiscalReceptor = ""
                //                    var Moneda = ""
                //                    var UsoCFDI = ""
                //                    var fechaPago = ""

                //                    if (myUUIDs[i].xml != "Pendiente" && myUUIDs[i].xml != "No disponible") {
                                        
                //                        myDecodedString = atob(data.data[i].xml)

                //                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                //                        //console.log("primera letra",myDecodedString)
                //                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                //                        //console.log("segunda letra",myDecodedString)
                //                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                //                        // console.log("tercera letra", myDecodedString)
                //                        myDecodedString = myDecodedString.replace('AÃ±o', 'Anio')
                //                        //myDecodedString = myDecodedString.substring(3)
                //                        //console.log("sin 3 digitos",myDecodedString)
                //                        //console.log(xml2json(decodedStringAtoB.substring(3),""))
                //                        var xmlDoc = new DOMParser().parseFromString(myDecodedString, "text/xml")
                //                        //console.log(xmlDoc)
                //                        ////console.log(xmlDoc.getElementsByTagName("cfdi:Conceptos"))


                //                        var jsonString = JSON.stringify(xmlToJson(xmlDoc))
                //                        //console.log(jsonString)
                //                        var obj = JSON.parse(jsonString)
                //                        //console.log(obj)
                //                        //console.log(obj["cfdi:Comprobante"]["cfdi:Complemento"]["tfd:TimbreFiscalDigital"]["@attributes"].UUID)

                //                        //Regimen Fiscal Emisor
                //                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Emisor"]) != "undefined") {
                //                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"]) != "undefined") {
                //                                RegimenFiscal = obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"].RegimenFiscal
                //                            }
                //                        }

                //                        //Regimen Fiscal Receptor y Uso CFDI
                //                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Receptor"]) != "undefined") {
                //                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor) != "undefined") {
                //                                RegimenFiscalReceptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor
                //                            }
                //                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI) != "undefined") {
                //                                UsoCFDI = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI
                //                            }
                //                        }

                //                        //Moneda
                //                        if (typeof (obj["cfdi:Comprobante"]["@attributes"].Moneda) != "undefined") {
                //                            Moneda = obj["cfdi:Comprobante"]["@attributes"].Moneda
                //                        }

                //                        //Descuento (Consultar en el cfdi relacionado)
                //                        if (typeof (obj["cfdi:Comprobante"]["@attributes"].Descuento) != "undefined") {
                //                            descuento = obj["cfdi:Comprobante"]["@attributes"].Descuento
                //                        }

                //                        //Impuestos (Modificar )
                //                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]) != "undefined") {
                //                            if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"]) != "undefined") {
                //                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosTrasladados) != "undefined") {
                //                                    TotalImpuestosTrasladados = TotalImpuestosTrasladados + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosTrasladados)

                //                                    if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]) != "undefined") {
                //                                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]) != "undefined") {
                //                                            var traslados = []
                //                                            traslados = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]

                //                                            if (traslados.length > 0) {
                //                                                for (var n = 0; n < traslados.length; n++) {
                //                                                    if (traslados[n]["@attributes"].TasaOCuota === "0.080000") {
                //                                                        iva8 = iva8 + parseFloat(traslados[n]["@attributes"].Importe)
                //                                                    } else if (traslados[n]["@attributes"].TasaOCuota === "0.160000") {
                //                                                        iva16 = iva16 + parseFloat(traslados[n]["@attributes"].Importe)
                //                                                    }
                //                                                }
                //                                            } else {
                //                                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota) != "undefined") {
                //                                                    if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.080000" || obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.08") {
                //                                                        iva8 = iva8 + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].Importe)
                //                                                    } else if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.160000" || obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].TasaOCuota === "0.16") {
                //                                                        iva16 = iva16 + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"].Importe)
                //                                                    }
                //                                                }
                //                                            }
                //                                        }
                //                                    }
                //                                }

                //                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosRetenidos) != "undefined") {
                //                                    TotalImpuestosRetenidos = TotalImpuestosRetenidos + parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosRetenidos)

                //                                    if (parseFloat(TotalImpuestosRetenidos) > 0) {
                //                                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]) != "undefined") {
                //                                            var retensiones = []
                //                                            retensiones = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]
                //                                            if (retensiones.length > 0) {

                //                                                for (var m = 0; m < retensiones.length; m++) {
                //                                                    if (retensiones[m]["@attributes"].Impuesto === "001") {
                //                                                        retISR = retISR + parseFloat(retensiones[m]["@attributes"].Importe)
                //                                                    } else if (retensiones[m]["@attributes"].Impuesto === "002") {
                //                                                        retIVA = retIVA + parseFloat(retensiones[m]["@attributes"].Importe)
                //                                                    }
                //                                                }
                //                                            } else {
                //                                                if (typeof (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Importe) != "undefined") {
                //                                                    if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Impuesto === "001") {
                //                                                        retISR = parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Importe)
                //                                                    } else if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Impuesto === "002") {
                //                                                        retIVA = parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]["cfdi:Retencion"]["@attributes"].Importe)
                //                                                    }
                //                                                }
                //                                            }


                //                                        }
                //                                    }
                //                                }
                //                            }
                //                        }

                //                        //Clasificacion (Ingreso/Gasto)
                //                        if (myUUIDs[i].rfcEmisor === rfc) {
                //                            clasificacion = "Ingreso"
                //                        } else {
                //                            clasificacion = "Gasto"
                //                        }

                //                        //Campos por cada factura
                //                        var myRow = [
                //                            myUUIDs[i].uuid,
                //                            myUUIDs[i].fechaEmision,
                //                            myUUIDs[i].rfcEmisor,
                //                            RegimenFiscal,
                //                            myUUIDs[i].rfcReceptor,
                //                            RegimenFiscalReceptor,
                //                            iva8, //Parsear
                //                            iva16,  //Parsear
                //                            TotalImpuestosTrasladados, //Parsear
                //                            retISR, //Parsear
                //                            retIVA, //Parsear
                //                            TotalImpuestosRetenidos, //Parsear
                //                            myUUIDs[i].subtotal, //Parsear
                //                            myUUIDs[i].total, //Parsear
                //                            Moneda,
                //                            clasificacion,
                //                            descuento,
                //                            TipodeComprobante,
                //                            myUUIDs[i].formaPago, //Parsear
                //                            myUUIDs[i].metodoPago,
                //                            UsoCFDI,
                //                            fechaPago //Parsear
                //                        ]
                //                        myTable.push(myRow)
                //                    }
                //                }

                //                console.log(myTable)

                //                $("#cfdisCount").html("CFDIS: " + data.totalRegistros)
                //                $("#cfdisCount").css('display', 'flex')
                                
                //                //Solicitud Generar excel 
                //                var postData = new FormData();
                //                postData.append("method", "generarComplementos")
                //                postData.append("id_user", id_user)
                //                postData.append("facturasData", JSON.stringify(myTable))
                //                postData.append("userName", userName)
                //                postData.append("token", token)

                //                $.ajax({
                //                    type: "POST",
                //                    data: postData,
                //                    cache: false,
                //                    processData: false,
                //                    contentType: false,
                //                    url: "/controllers/configuracion_controller.aspx",

                //                    success: function (data) {

                //                        $("#myLink").css('display', 'block')
                //                        $("#myLink").attr('download', rfc + '.xlsx')
                //                        $("#myLink").attr('textContent', 'Bajar Archivo')
                //                        $("#myLink").css('display', 'block')
                //                        $("#myLink").attr('href', 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + data);
                //                        //saveAsXlsxFile(data)
                //                        //$("#myLink")
                //                        //showToaster('El ingreso fue guardado correctamente', '', 'success', 'full')
                //                    },

                //                    error: function (data) {
                //                        if (data.status === 401) {
                //                            logout();
                //                        }
                //                        if (data.status === 403) {
                //                            showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                //                        } 
                //                    }
                //                });


                //            } else {
                //                alert("No se encontraron registros de la fecha seleccionada")
                //            }

                //        } else {
                //            alert("Error: " + data.mensaje + ", pongase en contacto con administrador del sistema")
                //        }
                //    },
                //    error: function (jqXHR, textStatus, errorThrown) {

                //    }
                //});
                //}
            ,
            complete: function () {
                hideLoading();
            },
            error: function (data) {
                if (data.status === 401) {
                    logout();
                }
                if (data.status === 403) {
                    showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                }
            }
        });
    }

}

function generarEgresos() {

    $("#cfdisCount").html('');

    $("#myLink").css('display', 'none')
    $("#myLink").attr('href', '');

    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()

    if (fecha_desde === "" || fecha_hasta === "") {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Ingrese las fechas</div>");
    } else if (fecha_desde.substring(0, 4) != fecha_hasta.substring(0, 4)) {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Las fechas deben de ser del mimo año</div>");
    } else {
        var postData = new FormData();
        postData.append("method", "getClientDataByIDK")
        postData.append("id_user", id_user)
        postData.append("userName", userName)
        postData.append("token", token)

        // Obtiene cliente, luego realiza solicitud de comprobantes tipo "E"
        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function (data) {
                console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                var myParm = {};
                myParm.apikey = myObj.Table[0].myKey;
                myParm.fechaIni = fecha_desde;
                myParm.fechaFin = fecha_hasta;
                myParm.rfc = rfc;
                myParm.tipoDeComprobante = "E";

                $.ajax({
                    type: "POST",
                    url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
                    cache: false,
                    data: myParm,
                    async: false,
                    success: function (data) {
                        if (data.codigo === 200) {
                            var myUUIDs = data.data;
                            if (myUUIDs.length > 0) {
                                var myTable = [];

                                for (var i = 0; i < myUUIDs.length; i++) {
                                    var clasificacion = myUUIDs[i].rfcEmisor === rfc ? "Ingreso" : "Gasto";
                                    var TipodeComprobante = "Egreso";
                                    var TotalImpuestosTrasladados = 0;
                                    var TotalImpuestosRetenidos = 0;
                                    var iva8 = 0;
                                    var iva16 = 0;
                                    var retIVA = 0;
                                    var retISR = 0;
                                    var descuento = 0;
                                    var RegimenFiscal = "";
                                    var RegimenFiscalReceptor = "";
                                    var Moneda = "";
                                    var UsoCFDI = "";
                                    var fechaPago = "";
                                    var subtotal = 0;
                                    var total = 0;
                                    var formaPago = "";

                                    if (myUUIDs[i].xml !== "Pendiente" && myUUIDs[i].xml !== "No disponible") {
                                        var myDecodedString = atob(myUUIDs[i].xml);
                                        myDecodedString = myDecodedString.replace(/AÃ±o/g, 'Anio');

                                        // Ensure XML starts with '<'
                                        while (myDecodedString.charAt(0) !== '<' && myDecodedString.length > 0) {
                                            myDecodedString = myDecodedString.substring(1);
                                        }

                                        var xmlDoc = new DOMParser().parseFromString(myDecodedString, "text/xml");
                                        var obj = xmlToJson(xmlDoc);

                                        console.log(obj);

                                        // Regimen Fiscal Emisor
                                        if (obj["cfdi:Comprobante"]["cfdi:Emisor"]?.["@attributes"]?.RegimenFiscal) {
                                            RegimenFiscal = obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"].RegimenFiscal;
                                        }

                                        // Regimen Fiscal Receptor and UsoCFDI
                                        if (obj["cfdi:Comprobante"]["cfdi:Receptor"]?.["@attributes"]) {
                                            RegimenFiscalReceptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor || "";
                                            UsoCFDI = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI || "";
                                        }

                                        // Moneda
                                        Moneda = obj["cfdi:Comprobante"]["@attributes"].Moneda || "XXX";

                                        // Descuento
                                        descuento = obj["cfdi:Comprobante"]["@attributes"].Descuento || "0";

                                        //Subtotal y Total
                                        subtotal = obj["cfdi:Comprobante"]["@attributes"].SubTotal || "0";
                                        total = obj["cfdi:Comprobante"]["@attributes"].Total || "0"; 

                                        //IVA
                                        var iva = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]["cfdi:Traslado"]["@attributes"];
                                        if (iva != null || iva != undefined) {
                                            if (iva.TasaOCuota.toString() == "0.160000") {
                                                iva16 = iva.Importe;
                                            } else {
                                                iva8 = iva.Importe
                                            }
                                        }

                                        //Pago
                                        formaPago = obj["cfdi:Comprobante"]["@attributes"].FormaPago;

                                        //Total Impuestos Traslados 
                                        TotalImpuestosTrasladados = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosTrasladados;

                                        var myRow = [
                                            myUUIDs[i].uuid,
                                            myUUIDs[i].fechaEmision,
                                            myUUIDs[i].rfcEmisor,
                                            RegimenFiscal,
                                            myUUIDs[i].rfcReceptor,
                                            RegimenFiscalReceptor,
                                            iva8.toString(),
                                            iva16.toString(),
                                            TotalImpuestosTrasladados.toString(),
                                            retISR.toString(),  //Revisar ejemplo
                                            retIVA.toString(),  //Revisar ejemplo
                                            TotalImpuestosRetenidos.toString(),  //Revisar ejemplo
                                            subtotal.toString(),
                                            total.toString(),
                                            Moneda,
                                            clasificacion,
                                            descuento.toString(), //Remover
                                            TipodeComprobante,
                                            formaPago,
                                            myUUIDs[i].metodoPago || "",
                                            UsoCFDI,  
                                            fechaPago  //Remover
                                        ];
                                        myTable.push(myRow);
                                    }
                                }

                                console.log("Parsed myTable:", myTable);

                                $("#cfdisCount").html("CFDIS: " + data.totalRegistros);
                                $("#cfdisCount").css('display', 'flex');

                                // Solicitud Generar excel
                                var postData = new FormData();
                                postData.append("method", "generarEgresos");
                                postData.append("id_user", id_user);
                                postData.append("facturasData", JSON.stringify(myTable));
                                postData.append("userName", userName);
                                postData.append("token", token);

                                $.ajax({
                                    type: "POST",
                                    data: postData,
                                    cache: false,
                                    processData: false,
                                    contentType: false,
                                    url: "/controllers/configuracion_controller.aspx",
                                    success: function (data) {
                                        $("#myLink").css('display', 'block');
                                        $("#myLink").attr('download', rfc + '.xlsx');
                                        $("#myLink").attr('textContent', 'Bajar Archivo');
                                        $("#myLink").attr('href', 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + data);
                                    },
                                    error: function (data) {
                                        if (data.status === 401) {
                                            logout();
                                        }
                                        if (data.status === 403) {
                                            showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full');
                                        }
                                    }
                                });
                            } else {
                                alert("No se encontraron registros de la fecha seleccionada");
                            }
                        } else {
                            alert("Error: " + data.mensaje + ", póngase en contacto con administrador del sistema");
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        console.error("Error fetching CFDI data:", textStatus, errorThrown);
                    }
                });
            },
            complete: function () {
                hideLoading();
            },
            error: function (data) {
                if (data.status === 401) {
                    logout();
                }
                if (data.status === 403) {
                    showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                }
            }
        });
    }

}


function generarCuadros() {
    $("#morris-donut-chart").html('');
    $("#morris-donut-chart-iva8").html('');
    $("#morris-donut-chart-iva16").html('');
    $("#morris-donut-chart-ret-iva").html('');
    $("#morris-donut-chart-ret-isr").html('');    
    $("#cfdisCount").html('');

    $("#myLink").css('display', 'none')
    $("#myLink").attr('href', '');
    var isChecked_PUE = $("#pue").is(':checked');
    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()

    if (fecha_desde === "" || fecha_hasta === "") {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Ingrese las fechas</div>");
    } else if (fecha_desde.substring(0, 4) != fecha_hasta.substring(0, 4)) {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Las fechas deben de ser del mimo año</div>");
    }else {
        var postData = new FormData();
        postData.append("method", "getClientDataByIDK")
        postData.append("id_user", id_user)
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function (data) {
                console.log(data)
                var myObj = JSON.parse(data)
                //console.log(obj.Table)
                var rfc = myObj.Table[0].rfc
                //console.log(rfc)

                var myParm = {};
                myParm.apikey = myObj.Table[0].myKey;
                myParm.fechaIni = fecha_desde
                myParm.fechaFin = fecha_hasta
                myParm.rfc = rfc
                //myParm.tipoDeComprobante = "I"
                myParm.estatus = "vigente"
                //myParm.layout = "default"

                $.ajax({
                    type: "POST",
                    url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
                    cache: false,
                    data: myParm,
                    async: false,
                    success: function (data) {
                        console.log(data)
                        if (data.codigo === 200) {
                            //console.log(data)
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

                                    //iva 8 - 57738B1D-9938-4155-AB40-BF21DFAC9B0F
                                    //iva 16 - 62C783E2-D7CB-4EFC-BB91-DA0623DA4142
                                    // retencion ISR
                                    // retencion IVA

                                    // Clasificacion
                                    // Descuento

                                    //console.log(data.data)
                                    //console.log(myUUIDs[i])
                                    //console.log(myUUIDs[i].uuid)
                                    //console.log("BASE 64 ", myUUIDs[i].xml)

                                    if (myUUIDs[i].xml != "Pendiente" && myUUIDs[i].xml != "No disponible") {
                                        if (isChecked_PUE) {
                                            if (myUUIDs[i].metodoPago != "PUE") {
                                                continue;
                                            }
                                        }
                                        
                                        myDecodedString = atob(data.data[i].xml)

                                        //myDecodedString = Base64.decode(myUUIDs[i].xml)
                                        //console.log("de codificada", myDecodedString)

                                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                                        //console.log("primera letra",myDecodedString)
                                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                                        //console.log("segunda letra",myDecodedString)
                                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                                        // console.log("tercera letra", myDecodedString)
                                        myDecodedString = myDecodedString.replace('AÃ±o', 'Anio')
                                        //myDecodedString = myDecodedString.substring(3)
                                        //console.log("sin 3 digitos",myDecodedString)
                                        //console.log(xml2json(decodedStringAtoB.substring(3),""))
                                        var xmlDoc = new DOMParser().parseFromString(myDecodedString, "text/xml")
                                        //console.log(xmlDoc)
                                        ////console.log(xmlDoc.getElementsByTagName("cfdi:Conceptos"))


                                        var jsonString = JSON.stringify(xmlToJson(xmlDoc))
                                        //console.log(jsonString)
                                        var obj = JSON.parse(jsonString)
                                        //console.log(obj)
                                        //console.log(obj["cfdi:Comprobante"]["cfdi:Complemento"]["tfd:TimbreFiscalDigital"]["@attributes"].UUID)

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
                                        } else if (myUUIDs[i].rfcReceptor === rfc && myUUIDs[i].tipoDeComprobante === "E") {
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
                                        } else if (myUUIDs[i].tipoDeComprobante === "T") {
                                            TipodeComprobante = "Traslado"
                                        }

                                        //var myRow = {}
                                        //myRow.UUID = myUUIDs[i].uuid
                                        //myRow.Fecha = myUUIDs[i].fechaEmision
                                        //myRow.Emisor = myUUIDs[i].rfcEmisor
                                        //myRow.regimenEmisor = obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"].RegimenFiscal
                                        //myRow.Receptor = myUUIDs[i].rfcReceptor
                                        //myRow.regimenReceptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor
                                        //myRow.IVA_8 = iva8
                                        //myRow.IVA_16 = iva16
                                        //myRow.TotalTrasladados = TotalImpuestosTrasladados
                                        //myRow.RetencionISR = retISR
                                        //myRow.RetencionIVA = retIVA
                                        //myRow.TotalRetenidos = TotalImpuestosRetenidos
                                        //myRow.SubTotal = myUUIDs[i].subtotal
                                        //myRow.Total = myUUIDs[i].total
                                        //myRow.Moneda = obj["cfdi:Comprobante"]["@attributes"].Moneda
                                        //myRow.Clasificación = clasificacion
                                        //myRow.Descuento = descuento
                                        //myRow.TipodeComprobante = TipodeComprobante
                                        //myRow.formaPago = myUUIDs[i].formaPago
                                        //myRow.metodoPago = myUUIDs[i].metodoPago
                                        //myRow.usoCFDI = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI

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
                                        //console.log("iva", myUUIDs[i].iva)
                                        myTable.push(myRow)
                                    }
                                    //console.log("total traslados", TotalImpuestosTrasladados )
                                    //console.log("total retenidos", TotalImpuestosRetenidos )
                                    //console.log("retencion IVA",retIVA)
                                    //console.log("retencion ISR", retISR) 
                                    //console.log("iva8",iva8)
                                    //console.log("iva16",iva16)

                                    //// Emisor Regimen
                                    //console.log("RegimenFiscal",obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"].RegimenFiscal)

                                    //// Receptor Regimen y Uso
                                    //console.log("RegimenFiscalReceptor",obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].RegimenFiscalReceptor)
                                    //console.log("UsoCFDI", obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"].UsoCFDI)
                                }

                                //console.log(myTable)

                                $("#divCuadroResumen").empty()

                                var tb = "<table id='tabla_XML' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"
                                tb += "<thead>"
                                tb += "<tr>"
                                tb += "<th>Tipo</th>"
                                tb += "<th>SubTotal</th>"
                                tb += "<th>IVA 8%</th>"
                                tb += "<th>IVA 16%</th>"
                                tb += "<th>Total Trasladados</th>"
                                tb += "<th>Retencion ISR</th>"
                                tb += "<th>Retencion IVA</th>"
                                tb += "<th>Total Retenidos</th>"
                                tb += "<th>Descuento</th>"
                                tb += "<th>Total</th>"
                                tb += "</tr>"
                                tb += "</thead>"
                                tb += "<tbody>"
                                tb += "<tr>"
                                tb += "<td>INGRESOS</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_subtotalResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_iva8Resumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_iva16Resumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_TotalImpuestosTrasladadosResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_retISRResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_retIVAResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_TotalImpuestosRetenidosResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_descuentoResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(Ingreso_totalResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "</tr>"
                                tb += "<tr>"
                                tb += "<td>GASTOS</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_subtotalResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_iva8Resumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_iva16Resumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_TotalImpuestosTrasladadosResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_retISRResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_retIVAResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_TotalImpuestosRetenidosResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_descuentoResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "<td>" + USDollar.format((Math.round(gasto_totalResumen * 100) / 100).toFixed(2)).toString() + "</td>"
                                tb += "</tr>"
                                tb += "</tbody>"
                                tb += "</table>"

                                $("#divCuadroResumen").html(tb)

                                $('#tabla_XML').DataTable()

                                    //(Math.round(Ingreso_subtotalResumen * 100) / 100).toFixed(2)

                                $("#cfdisCount").html("CFDIS: " + data.totalRegistros)
                                $("#cfdisCount").css('display', 'flex')
                                //$("#cfdisCount").css('align-items', 'center')
                                // Morris donut chart
                                Morris.Donut({
                                    element: 'morris-donut-chart',
                                    data: [{
                                        label: "Ingreso",
                                        value: (Math.round(Ingreso_totalResumen * 100) / 100).toFixed(2),
                                    }, {
                                        label: "Egreso",
                                        value: (Math.round(gasto_totalResumen * 100) / 100).toFixed(2) ,
                                    }],
                                    resize: true,
                                    colors: ['#58FA58', '#f33155']
                                });

                                // Morris donut chart IVA
                                Morris.Donut({
                                    element: 'morris-donut-chart-iva8',
                                    data: [{
                                        label: "IVA 8",
                                        value: (Math.round(Ingreso_iva8Resumen * 100) / 100).toFixed(2),
                                    }, {
                                        label: "IVA 8",
                                        value: (Math.round(gasto_iva8Resumen * 100) / 100).toFixed(2),
                                    }],
                                    resize: true,
                                    colors: ['#58FA58', '#f33155']
                                });

                                Morris.Donut({
                                    element: 'morris-donut-chart-iva16',
                                    data: [{
                                        label: "IVA 16",
                                        value: (Math.round(Ingreso_iva16Resumen * 100) / 100).toFixed(2),
                                    }, {
                                        label: "IVA 16",
                                        value: (Math.round(gasto_iva16Resumen * 100) / 100).toFixed(2),
                                    }],
                                    resize: true,
                                    colors: ['#58FA58', '#f33155']
                                });

                                // Morris donut chart retención ISR
                                Morris.Donut({
                                    element: 'morris-donut-chart-ret-isr',
                                    data: [{
                                        label: "Retención ISR",
                                        value: (Math.round(Ingreso_retISRResumen * 100) / 100).toFixed(2),
                                    }, {
                                        label: "Retención ISR",
                                        value: (Math.round(gasto_retISRResumen * 100) / 100).toFixed(2),
                                    }],
                                    resize: true,
                                    colors: ['#58FA58', '#f33155']
                                });

                                // Morris donut chart retención IVA
                                Morris.Donut({
                                    element: 'morris-donut-chart-ret-iva',
                                    data: [{
                                        label: "Retención IVA",
                                        value: (Math.round(Ingreso_retIVAResumen * 100) / 100).toFixed(2),
                                    }, {
                                        label: "Retención IVA",
                                        value: (Math.round(gasto_retIVAResumen * 100) / 100).toFixed(2),
                                    }],
                                    resize: true,
                                    colors: ['#58FA58', '#f33155']
                                });

                                var postData = new FormData();
                                postData.append("method", "generarCuadros")
                                postData.append("id_user", id_user)
                                postData.append("facturasData", JSON.stringify(myTable))
                                postData.append("userName", userName)
                                postData.append("token", token)

                                $.ajax({
                                    type: "POST",
                                    data: postData,
                                    cache: false,
                                    processData: false,
                                    contentType: false,
                                    url: "/controllers/configuracion_controller.aspx",

                                    success: function (data) {

                                        $("#myLink").css('display', 'block')
                                        $("#myLink").attr('download', rfc+'.xlsx')
                                        $("#myLink").attr('textContent', 'Bajar Archivo')
                                        $("#myLink").css('display', 'block')
                                        $("#myLink").attr('href', 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + data);
                                        //saveAsXlsxFile(data)
                                        //$("#myLink")
                                        //showToaster('El ingreso fue guardado correctamente', '', 'success', 'full')
                                    },

                                    error: function (data) {
                                        if (data.status === 401) {
                                            logout();
                                        }
                                        if (data.status === 403) {
                                            showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                                        }
                                    }
                                });


                            } else {
                                alert("No se encontraron registros de la fecha seleccionada")
                            }

                        } else {
                            alert("Error: " + data.mensaje + ", pongase en contacto con administrador del sistema")
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {

                    }
                });
            },
            complete: function () {
                hideLoading();
            },
            error: function (data) {
                if (data.status === 401) {
                    logout();
                }
                if (data.status === 403) {
                    showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                }
            }
        });
    }

}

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

function ingreso() {

    var periodo = document.getElementById("selectXML").value;
    var ingreso = document.getElementById('tbx_ingreso').value;

    var postData = new FormData();
    postData.append("method", "cargarReporteXMLIngreso")
    postData.append("id_user", id_user)
    postData.append("periodo", periodo)
    postData.append("ingreso", ingreso)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        cache: false,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",

        success: function (data) {
            showToaster('El ingreso fue guardado correctamente', '', 'success', 'full')
        },

        error: function (data) {
            if (data.status === 401) {
                logout();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });

}



