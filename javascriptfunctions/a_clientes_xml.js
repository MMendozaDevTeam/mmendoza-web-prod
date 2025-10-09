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
            success: function (data) {
                //console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                // Solicitud Generar excel
                var postData = new FormData();
                postData.append("method", "generarComplementosBaseDatos");
                postData.append("rfc", rfc);
                postData.append("id_user", id_user);          
                postData.append("userName", userName);
                postData.append("token", token);
                postData.append("inicio", fecha_desde);
                postData.append("fin", fecha_hasta);

                $.ajax({
                    type: "POST",
                    data: postData,
                    cache: false,
                    processData: false,
                    contentType: false,
                    url: "/controllers/configuracion_controller.aspx",
                    success: function (data) {
                        const filename = rfc + '_pagos.xlsx';
                        downloadBase64Excel(data, filename);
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
               
            }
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

function generarComplementosDesglose() {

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
            success: function (data) {
                //console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                // Solicitud Generar excel
                var postData = new FormData();
                postData.append("method", "generarComplementosDesgloseBaseDatos");
                postData.append("rfc", rfc);
                postData.append("id_user", id_user);
                postData.append("userName", userName);
                postData.append("token", token);
                postData.append("inicio", fecha_desde);
                postData.append("fin", fecha_hasta);

                $.ajax({
                    type: "POST",
                    data: postData,
                    cache: false,
                    processData: false,
                    contentType: false,
                    url: "/controllers/configuracion_controller.aspx",
                    success: function (data) {
                        const filename = rfc + '_pagos_desglose.xlsx';
                        downloadBase64Excel(data, filename);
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

            }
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
function generarComplementosBoveda() {
   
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
                                    if (myUUIDs[i].xml !== "Pendiente" && myUUIDs[i].xml !== "No disponible") {
                                        var myDecodedString = atob(myUUIDs[i].xml);
                                        myDecodedString = myDecodedString.replace(/AÃ±o/g, 'Anio');

                                        // Ensure XML starts with '<'
                                        while (myDecodedString.charAt(0) !== '<' && myDecodedString.length > 0) {
                                            myDecodedString = myDecodedString.substring(1);
                                        }

                                        var xmlDoc = new DOMParser().parseFromString(myDecodedString, "text/xml");
                                        var obj = xmlToJson(xmlDoc);

                                        //console.log("CFDI: ",obj);

                                        // --- PAGOS (pago20 vs pago10) ---
                                        var complemento = obj["cfdi:Comprobante"]["cfdi:Complemento"] || {};
                                        // Detecta nodo de pagos (prioriza pago20 si existen ambos por alguna razón)
                                        var pagosNode = complemento["pago20:Pagos"] || complemento["pago10:Pagos"];

                                        // Normaliza prefijos según versión
                                        var isPago20 = Boolean(complemento["pago20:Pagos"]);
                                        var pagoTag = isPago20 ? "pago20:Pago" : "pago10:Pago";
                                        var impuestosPTag = isPago20 ? "pago20:ImpuestosP" : "pago10:ImpuestosP";
                                        var retencionesPTag = isPago20 ? "pago20:RetencionesP" : "pago10:RetencionesP";
                                        var retencionPTag = isPago20 ? "pago20:RetencionP" : "pago10:RetencionP";
                                        var totalesTag = isPago20 ? "pago20:Totales" : null; // En pago10 no existe Totales

                                        var pagosRaw = pagosNode ? pagosNode[pagoTag] : null;
                                        var pagosArray = Array.isArray(pagosRaw) ? pagosRaw : (pagosRaw ? [pagosRaw] : []);

                                        pagosArray.forEach(function (pagoObj) {
                                            var pago = pagoObj["@attributes"] || {};
                                            var fechaPago = pago.FechaPago || "";
                                            var formaPago = pago.FormaDePagoP || "";
                                            var Moneda = pago.MonedaP || (obj["cfdi:Comprobante"]["@attributes"].Moneda || "XXX");
                                            var descuento = obj["cfdi:Comprobante"]["@attributes"].Descuento || "0";

                                            var iva8 = 0, iva16 = 0, retIVA = 0, retISR = 0, TotalImpuestosTrasladados = 0, TotalImpuestosRetenidos = 0, subtotal = 0, total = 0;

                                            if (isPago20) {
                                                var totales = pagosNode[totalesTag]?.["@attributes"];
                                                if (totales) {
                                                    iva8 = parseFloat(totales.TotalTrasladosImpuestoIVA8) || 0;
                                                    iva16 = parseFloat(totales.TotalTrasladosImpuestoIVA16) || 0;
                                                    TotalImpuestosTrasladados = iva8 + iva16;
                                                    subtotal = (parseFloat(totales.TotalTrasladosBaseIVA8) || 0) +
                                                        (parseFloat(totales.TotalTrasladosBaseIVA16) || 0) +
                                                        (parseFloat(totales.TotalTrasladosBaseIVA0) || 0) +
                                                        (parseFloat(totales.TotalTrasladosBaseIVAExento) || 0);
                                                    total = parseFloat(totales.MontoTotalPagos) || 0;
                                                    if (TotalImpuestosTrasladados === 0 &&
                                                        (parseFloat(totales.TotalTrasladosBaseIVAExento) || 0) > 0) {
                                                        subtotal = total;
                                                    }
                                                }
                                            } else {
                                                // pago10: no existe nodo Totales; usamos el Monto de cada pago
                                                total = parseFloat(pago.Monto) || 0;
                                                subtotal = total; // No hay impuestos desglosados en complemento pago10
                                            }

                                            // Retenciones por pago (aplica solo si existieran nodos en pago20; pago10 normalmente no los maneja aquí)
                                            var impuestosP = pagoObj[impuestosPTag]?.[retencionesPTag]?.[retencionPTag];
                                            if (impuestosP) {
                                                impuestosP = Array.isArray(impuestosP) ? impuestosP : [impuestosP];
                                                impuestosP.forEach(retencion => {
                                                    var attrs = retencion["@attributes"] || {};
                                                    if (attrs.ImpuestoP === "001") {
                                                        retISR += parseFloat(attrs.ImporteP) || 0;
                                                    } else if (attrs.ImpuestoP === "002") {
                                                        retIVA += parseFloat(attrs.ImporteP) || 0;
                                                    }
                                                });
                                                TotalImpuestosRetenidos = retISR + retIVA;
                                            }

                                            var RegimenFiscal = obj["cfdi:Comprobante"]["cfdi:Emisor"]?.["@attributes"]?.RegimenFiscal || "";
                                            var RegimenFiscalReceptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]?.["@attributes"]?.RegimenFiscalReceptor || "";
                                            var UsoCFDI = obj["cfdi:Comprobante"]["cfdi:Receptor"]?.["@attributes"]?.UsoCFDI || "";
                                            var clasificacion = myUUIDs[i].rfcEmisor === rfc ? "Ingreso" : "Gasto";
                                            var TipodeComprobante = "Pago";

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
                                        });                                        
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
                                    //success: function (data) {
                                    //    $("#myLink").css('display', 'block');
                                    //    $("#myLink").attr('download', rfc + '_pagos.xlsx');
                                    //    $("#myLink").attr('textContent', 'Bajar Archivo');
                                    //    $("#myLink").attr('href', 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + data);
                                    //},
                                    success: function (data) {
                                        const filename = rfc + '_pagos.xlsx';
                                        downloadBase64Excel(data, filename);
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

function generarComplementosDesgloseBoveda() {

    $("#cfdisCount").html('');

    $("#myLink").css('display', 'none')
    $("#myLink").attr('href', '');

    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()

    if (fecha_desde === "" || fecha_hasta === "") {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Ingrese las fechas</div>");
    } else if (fecha_desde.substring(0, 4) != fecha_hasta.substring(0, 4)) {
        $("#divCuadroResumen").html("<div class='alert alert-danger'>Las fechas deben de ser del mismo año</div>");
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
            success: function (data) {
                //console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                var myParm = {};
                myParm.apikey = myObj.Table[0].myKey;
                myParm.fechaIni = fecha_desde;
                myParm.fechaFin = fecha_hasta;
                myParm.rfc = rfc;
                myParm.tipoDeComprobante = "P";
                myParm.estatus = "Vigente";

                $.ajax({
                    type: "POST",
                    url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
                    cache: false,
                    data: myParm,
                    async: false,
                    success: async function (data) {
                        if (data.codigo === 200) {
                            const myUUIDs = data.data;
                            const myTable = [];

                            if (myUUIDs.length > 0) {
                                for (const doc of myUUIDs) {
                                    if (doc.xml === "Pendiente" || doc.xml === "No disponible") continue;

                                    let xmlString = atob(doc.xml).replace(/AÃ±o/g, 'Anio');
                                    while (xmlString.charAt(0) !== '<' && xmlString.length > 0) {
                                        xmlString = xmlString.substring(1);
                                    }

                                    const xmlDoc = new DOMParser().parseFromString(xmlString, "text/xml");
                                    const obj = xmlToJson(xmlDoc);

                                    const comprobante = obj["cfdi:Comprobante"] || {};
                                    const complemento = comprobante["cfdi:Complemento"] || {};
                                    const emisor = comprobante["cfdi:Emisor"]?.["@attributes"] || {};
                                    const receptor = comprobante["cfdi:Receptor"]?.["@attributes"] || {};

                                    // Detectar versión de complemento de pagos
                                    const pagos20Node = complemento["pago20:Pagos"];
                                    const pagos10Node = complemento["pago10:Pagos"];
                                    const isPago20 = Boolean(pagos20Node);
                                    const pagosNode = pagos20Node || pagos10Node || null;
                                    if (!pagosNode) continue; // No hay complemento de pagos

                                    const pagoTag = isPago20 ? "pago20:Pago" : "pago10:Pago";
                                    const doctoTag = isPago20 ? "pago20:DoctoRelacionado" : "pago10:DoctoRelacionado";
                                    const trasladosPTag = isPago20 ? "pago20:TrasladosP" : null; // no existen en pago10
                                    const trasladoPTag = isPago20 ? "pago20:TrasladoP" : null;
                                    const impuestosPTag = isPago20 ? "pago20:ImpuestosP" : null;
                                    const retencionesPTag = isPago20 ? "pago20:RetencionesP" : null;
                                    const retencionPTag = isPago20 ? "pago20:RetencionP" : null;

                                    const pagosRaw = pagosNode?.[pagoTag];
                                    const pagosArray = Array.isArray(pagosRaw) ? pagosRaw : (pagosRaw ? [pagosRaw] : []);

                                    for (const pago of pagosArray) {
                                        const pagoAttrs = pago?.["@attributes"] || {};

                                        // Documentos relacionados
                                        const doctosRaw = pago?.[doctoTag];
                                        const doctosArray = Array.isArray(doctosRaw) ? doctosRaw : (doctosRaw ? [doctosRaw] : []);

                                        // ===== Impuestos desde el pago (solo pago20) =====
                                        let trasladoIVA16 = {}, trasladoIVA08 = {}, trasladoIVAExento = {}, retencion = {};
                                        let totalRetencionesCalc = 0;
                                        let totalImpuestosTraslados = 0;
                                        if (isPago20) {
                                            const impuestosPago = pago?.[impuestosPTag] || {};
                                            const trasladosPagoRaw = impuestosPago?.[trasladosPTag]?.[trasladoPTag] || [];
                                            const trasladosPagoArray = Array.isArray(trasladosPagoRaw) ? trasladosPagoRaw : [trasladosPagoRaw];

                                            trasladosPagoArray.forEach(t => {
                                                const attr = t?.["@attributes"] || {};
                                                if (!attr.ImpuestoP) return;
                                                const tasa = attr.TasaOCuotaP;
                                                const tipoFactor = attr.TipoFactorP;
                                                if (attr.ImpuestoP === "002") {
                                                    if (tasa === "0.160000") trasladoIVA16 = attr;
                                                    if (tasa === "0.080000") trasladoIVA08 = attr;
                                                    if (tipoFactor === "Exento") trasladoIVAExento = attr;
                                                }
                                            });                                           

                                            //console.log("IMPUESTOS PAGO20 TRASLADO: ", trasladoIVA16, trasladoIVA08, trasladoIVAExento)

                                            totalImpuestosTraslados =
                                                (parseFloat(trasladoIVA16.ImporteP || 0) || 0) +
                                                (parseFloat(trasladoIVA08.ImporteP || 0) || 0);

                                            const retencionPagoRaw = impuestosPago?.[retencionesPTag]?.[retencionPTag];
                                            const retencionesArray = Array.isArray(retencionPagoRaw) ? retencionPagoRaw : (retencionPagoRaw ? [retencionPagoRaw] : []);
                                            retencionesArray.forEach(r => {
                                                const a = r?.["@attributes"] || {};
                                                totalRetencionesCalc += parseFloat(a.ImporteP || 0);
                                                if (!retencion.ImpuestoP) retencion = a; // toma la primera
                                            });
                                        } else {
                                            // Complemento pago10: obtener impuestos del CFDI relacionado
                                        }

                                        // ===== Procesar cada documento relacionado =====
                                        for (const factura of doctosArray) {
                                            const attr = factura?.["@attributes"] || {};

                                            // Obtener CFDI relacionado 
                                            let cfdiRelacionado = null, cfdiJson = {}, compRel = {};
                                            try {                                                
                                                const facturaData = await obtenerFacturaRelacionada(attr.IdDocumento, rfc);
                                                if (facturaData) {
                                                    let decoded = atob(facturaData);
                                                    while (decoded.charAt(0) !== '<' && decoded.length > 0) decoded = decoded.substring(1);
                                                    cfdiRelacionado = new DOMParser().parseFromString(decoded, "text/xml");
                                                    cfdiJson = xmlToJson(cfdiRelacionado);
                                                    compRel = cfdiJson["cfdi:Comprobante"]?.["@attributes"] || {};
                                                }
                                            } catch (err) {
                                                console.error("Error al decodificar factura relacionada:", err);
                                            }

                                            // Si es pago10 y no hay impuestos a nivel pago, intentamos extraer del CFDI relacionado
                                            if (!isPago20) {
                                                try {
                                                    const impuestosCFDI = cfdiJson["cfdi:Comprobante"]?.["cfdi:Impuestos"] || {};
                                                    const trasladosCFDI = impuestosCFDI["cfdi:Traslados"]?.["cfdi:Traslado"];
                                                    const retencionesCFDI = impuestosCFDI["cfdi:Retenciones"]?.["cfdi:Retencion"];

                                                    const trasladosArr = Array.isArray(trasladosCFDI) ? trasladosCFDI : (trasladosCFDI ? [trasladosCFDI] : []);
                                                    const retencionesArr = Array.isArray(retencionesCFDI) ? retencionesCFDI : (retencionesCFDI ? [retencionesCFDI] : []);

                                                    trasladosArr.forEach(tr => {

                                                        //console.log("TRASLADO CFDI RELACIONADO: ", tr);

                                                        const attrT = tr?.["@attributes"] || {};
                                                        if (attrT.Impuesto === "002") { // IVA

                                                            //console.log("TRASLADO IVA: ", attrT);
                                                            if (attrT.TasaOCuota === "0.160000") {
                                                                trasladoIVA16 = {
                                                                    BaseP: attrT.Base,
                                                                    ImpuestoP: attrT.Impuesto,
                                                                    TipoFactorP: attrT.TipoFactor,
                                                                    TasaOCuotaP: attrT.TasaOCuota,
                                                                    ImporteP: attrT.Importe
                                                                };
                                                            }

                                                            if (attrT.TasaOCuota === "0.080000") {
                                                                trasladoIVA08 = {
                                                                    BaseP: attrT.Base,
                                                                    ImpuestoP: attrT.Impuesto,
                                                                    TipoFactorP: attrT.TipoFactor,
                                                                    TasaOCuotaP: attrT.TasaOCuota,
                                                                    ImporteP: attrT.Importe
                                                                };
                                                            }

                                                            if (attrT.TipoFactor === "Exento") {
                                                                trasladoIVAExento = {
                                                                    BaseP: attrT.Base,
                                                                    ImpuestoP: attrT.Impuesto,
                                                                    TipoFactorP: attrT.TipoFactor
                                                                };
                                                            }


                                                        }

                                                        //console.log("IMPUESTOS PAGO10 TRASLADO: ", trasladoIVA16, trasladoIVA08, trasladoIVAExento)
                                                    });

                                                    retencionesArr.forEach(re => {
                                                        const attrR = re?.["@attributes"] || {};
                                                        totalRetencionesCalc += parseFloat(attrR.Importe || 0);
                                                        if (!retencion.ImpuestoP) {
                                                            retencion = {
                                                                ImpuestoP: attrR.Impuesto,
                                                                ImporteP: attrR.Importe
                                                            };
                                                        }
                                                    });                                                    

                                                    totalImpuestosTraslados =                                                        
                                                        (parseFloat(trasladoIVA16.ImporteP || 0) || 0) +
                                                        (parseFloat(trasladoIVA08.ImporteP || 0) || 0);
                                                } catch (e) {
                                                    console.warn("No se pudieron obtener impuestos de CFDI relacionado (pago10):", e);
                                                }
                                            }

                                            const row = [
                                                doc.uuid,                    // UUID del pago
                                                doc.fechaEmision,            // Fecha timbrado pago
                                                emisor.Rfc,
                                                emisor.Nombre || "",
                                                emisor.RegimenFiscal || "",
                                                receptor.Rfc,
                                                receptor.Nombre || "",
                                                receptor.RegimenFiscalReceptor || "",
                                                pagoAttrs.FechaPago || "",
                                                pagoAttrs.FormaDePagoP || "",
                                                pagoAttrs.MonedaP || "",
                                                pagoAttrs.TipoCambioP || "",
                                                pagoAttrs.Monto || "",
                                                pagoAttrs.NumOperacion || "",
                                                pagoAttrs.RfcEmisorCtaOrd || "",
                                                pagoAttrs.NomBancoOrdExt || "",
                                                pagoAttrs.CtaOrdenante || "",
                                                pagoAttrs.RfcEmisorCtaBen || "",
                                                pagoAttrs.CtaBeneficiario || "",
                                                attr.IdDocumento || "",
                                                attr.Serie || "",
                                                attr.Folio || "",
                                                attr.MonedaDR || "",
                                                attr.EquivalenciaDR || "",
                                                attr.NumParcialidad || "",
                                                attr.ImpSaldoAnt || "",
                                                attr.ImpPagado || "",
                                                attr.ImpSaldoInsoluto || "",
                                                attr.ObjetoImpDR || "",
                                                compRel.MetodoPago || "",
                                                compRel.Fecha || "",
                                                compRel.FormaPago || "",
                                                compRel.CondicionesDePago || "",
                                                compRel.SubTotal || "",
                                                compRel.Descuento || "",
                                                compRel.Moneda || "",
                                                compRel.TipoCambio || "",
                                                compRel.Total || "",
                                                "Pago",
                                                compRel.Exportacion || "",
                                                compRel.MetodoPago || "",
                                                // Impuestos (pago20 directo, pago10 desde CFDI relacionado)
                                                totalImpuestosTraslados || 0,
                                                totalRetencionesCalc ? totalRetencionesCalc.toFixed(2) : 0,
                                                trasladoIVA16.BaseP || "",
                                                trasladoIVA16.ImpuestoP || "",
                                                trasladoIVA16.TipoFactorP || "",
                                                trasladoIVA16.TasaOCuotaP || "",
                                                trasladoIVA16.ImporteP || "",
                                                retencion.ImpuestoP || "",
                                                retencion.ImporteP || "",
                                                trasladoIVA08.BaseP || "",
                                                trasladoIVA08.ImpuestoP || "",
                                                trasladoIVA08.TipoFactorP || "",
                                                trasladoIVA08.TasaOCuotaP || "",
                                                trasladoIVA08.ImporteP || "",
                                                trasladoIVAExento.BaseP || "",
                                                trasladoIVAExento.ImpuestoP || "",
                                                trasladoIVAExento.TipoFactorP || ""
                                            ];
                                            myTable.push(row);
                                        }
                                    }
                                }

                                $("#cfdisCount").html("CFDIS: " + data.totalRegistros);
                                $("#cfdisCount").css('display', 'flex');

                                var postData = new FormData();
                                postData.append("method", "generarComplementosDesglose");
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
                                        const filename = rfc + '_pagos_desglose.xlsx';
                                        downloadBase64Excel(data, filename);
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
        //$.ajax({
        //    type: "POST",
        //    data: postData,
        //    processData: false,
        //    contentType: false,
        //    url: "/controllers/configuracion_controller.aspx",
        //    beforeSend: function () {
        //        showLoading();
        //    },
        //    success: function (data) {
        //        //console.log(data);
        //        var myObj = JSON.parse(data);
        //        var rfc = myObj.Table[0].rfc;

        //        var myParm = {};
        //        myParm.apikey = myObj.Table[0].myKey;
        //        myParm.fechaIni = fecha_desde;
        //        myParm.fechaFin = fecha_hasta;
        //        myParm.rfc = rfc;
        //        myParm.tipoDeComprobante = "P";
        //        myParm.estatus = "Vigente";

        //        $.ajax({
        //            type: "POST",
        //            url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
        //            cache: false,
        //            data: myParm,
        //            async: false,
        //            success: async function (data) {
        //                if (data.codigo === 200) {
        //                    const myUUIDs = data.data;
        //                    const myTable = [];

        //                    if (myUUIDs.length > 0) {
        //                        for (const doc of myUUIDs) {
        //                            if (doc.xml === "Pendiente" || doc.xml === "No disponible") continue;

        //                            let xmlString = atob(doc.xml).replace(/AÃ±o/g, 'Anio');
        //                            while (xmlString.charAt(0) !== '<' && xmlString.length > 0) {
        //                                xmlString = xmlString.substring(1);
        //                            }

        //                            const xmlDoc = new DOMParser().parseFromString(xmlString, "text/xml");
        //                            const obj = xmlToJson(xmlDoc);

        //                            const complemento = obj["cfdi:Comprobante"]["cfdi:Complemento"];
        //                            const emisor = obj["cfdi:Comprobante"]["cfdi:Emisor"]["@attributes"];
        //                            const receptor = obj["cfdi:Comprobante"]["cfdi:Receptor"]["@attributes"];

        //                            const pagosRaw = complemento?.["pago20:Pagos"]?.["pago20:Pago"];
        //                            const pagosArray = Array.isArray(pagosRaw) ? pagosRaw : [pagosRaw];

        //                            for (const pago of pagosArray) {
        //                                const doctosRaw = pago?.["pago20:DoctoRelacionado"];
        //                                const doctosArray = Array.isArray(doctosRaw) ? doctosRaw : (doctosRaw ? [doctosRaw] : []);

        //                                // ===== Impuestos desde el pago =====
        //                                const impuestosPago = pago?.["pago20:ImpuestosP"] || {};
        //                                const trasladosPagoRaw = impuestosPago?.["pago20:TrasladosP"]?.["pago20:TrasladoP"] || [];
        //                                const trasladosPagoArray = Array.isArray(trasladosPagoRaw) ? trasladosPagoRaw : [trasladosPagoRaw];

        //                                let trasladoIVA16 = {};
        //                                let trasladoIVA08 = {};
        //                                let trasladoIVAExento = {};

        //                                trasladosPagoArray.forEach(t => {
        //                                    const attr = t["@attributes"] || {};
        //                                    const impuesto = attr.ImpuestoP;
        //                                    const tasa = attr.TasaOCuotaP;
        //                                    const tipoFactor = attr.TipoFactorP;

        //                                    if (impuesto === "002") {
        //                                        if (tasa === "0.160000") trasladoIVA16 = attr;
        //                                        else if (tasa === "0.080000") trasladoIVA08 = attr;
        //                                        else if (tipoFactor === "Exento") trasladoIVAExento = attr;
        //                                    }
        //                                });

        //                                const retencionPagoRaw = impuestosPago?.["pago20:RetencionesP"]?.["pago20:RetencionP"];
        //                                const retencion = Array.isArray(retencionPagoRaw) ? retencionPagoRaw[0]["@attributes"] : (retencionPagoRaw?.["@attributes"] || {});
        //                                //const totalImpuestos = impuestosPago?.["@attributes"] || {};
        //                                const pagoAttrs = pago?.["@attributes"] ?? {};

        //                                let totalRetencionesCalc = 0;
        //                                const retencionesArray = Array.isArray(retencionPagoRaw) ? retencionPagoRaw : (retencionPagoRaw ? [retencionPagoRaw] : []);
        //                                retencionesArray.forEach(r => {
        //                                    totalRetencionesCalc += parseFloat(r["@attributes"]?.ImporteP || 0);
        //                                });


        //                                // ===== Procesar cada documento relacionado =====
        //                                for (const factura of doctosArray) {
        //                                    const attr = factura?.["@attributes"] ?? {};

        //                                    // Consulta del documento relacionado (para los demás datos)
        //                                    const facturaData = await obtenerFacturaRelacionada(attr.IdDocumento, rfc);

        //                                    let cfdiRelacionado = null;
        //                                    try {
        //                                        if (facturaData) {
        //                                            let decoded = atob(facturaData);
        //                                            while (decoded.charAt(0) !== '<' && decoded.length > 0) {
        //                                                decoded = decoded.substring(1);
        //                                            }
        //                                            cfdiRelacionado = new DOMParser().parseFromString(decoded, "text/xml");
        //                                        }
        //                                    } catch (err) {
        //                                        console.error("Error al decodificar facturaData.xml:", err, facturaData);
        //                                    }

        //                                    const cfdiJson = cfdiRelacionado ? xmlToJson(cfdiRelacionado) : {};
        //                                    const compRel = cfdiJson["cfdi:Comprobante"]?.["@attributes"] || {};

        //                                    let totalImpuestosTraslados =
        //                                        (parseFloat(trasladoIVA16.BaseP || 0) || 0) +
        //                                        (parseFloat(trasladoIVA08.BaseP || 0) || 0);

        //                                    console.log(totalImpuestosTraslados);

        //                                    const row = [
        //                                        doc.uuid,
        //                                        doc.fechaEmision,
        //                                        emisor.Rfc,
        //                                        emisor.Nombre || "",
        //                                        emisor.RegimenFiscal || "",
        //                                        receptor.Rfc,
        //                                        receptor.Nombre || "",
        //                                        receptor.RegimenFiscalReceptor || "",
        //                                        pagoAttrs.FechaPago || "",
        //                                        pagoAttrs.FormaDePagoP || "",
        //                                        pagoAttrs.MonedaP || "",
        //                                        pagoAttrs.TipoCambioP || "",
        //                                        pagoAttrs.Monto || "",
        //                                        pagoAttrs.NumOperacion || "",
        //                                        pagoAttrs.RfcEmisorCtaOrd || "",
        //                                        pagoAttrs.NomBancoOrdExt || "",
        //                                        pagoAttrs.CtaOrdenante || "",
        //                                        pagoAttrs.RfcEmisorCtaBen || "",
        //                                        pagoAttrs.CtaBeneficiario || "",
        //                                        attr.IdDocumento || "",
        //                                        attr.Serie || "",
        //                                        attr.Folio || "",
        //                                        attr.MonedaDR || "",
        //                                        attr.EquivalenciaDR || "",
        //                                        attr.NumParcialidad || "",
        //                                        attr.ImpSaldoAnt || "",
        //                                        attr.ImpPagado || "",
        //                                        attr.ImpSaldoInsoluto || "",
        //                                        attr.ObjetoImpDR || "",
        //                                        compRel.MetodoPago || "",
        //                                        compRel.Fecha || "",
        //                                        compRel.FormaPago || "",
        //                                        compRel.CondicionesDePago || "",
        //                                        compRel.SubTotal || "",
        //                                        compRel.Descuento || "",
        //                                        compRel.Moneda || "",
        //                                        compRel.TipoCambio || "",
        //                                        compRel.Total || "",
        //                                        "Pago",
        //                                        compRel.Exportacion || "",
        //                                        compRel.MetodoPago || "",

        //                                        // ===== Impuestos desde el pago =====
        //                                        totalImpuestosTraslados || 0,    
        //                                        totalRetencionesCalc.toFixed(2) || 0,                     

        //                                        trasladoIVA16.BaseP || "",
        //                                        trasladoIVA16.ImpuestoP || "",
        //                                        trasladoIVA16.TipoFactorP || "",
        //                                        trasladoIVA16.TasaOCuotaP || "",
        //                                        trasladoIVA16.ImporteP || "",
        //                                        retencion.ImpuestoP || "",
        //                                        retencion.ImporteP || "",
        //                                        trasladoIVA08.BaseP || "",
        //                                        trasladoIVA08.ImpuestoP || "",
        //                                        trasladoIVA08.TipoFactorP || "",
        //                                        trasladoIVA08.TasaOCuotaP || "",
        //                                        trasladoIVA08.ImporteP || "",
        //                                        trasladoIVAExento.BaseP || "",
        //                                        trasladoIVAExento.ImpuestoP || "",
        //                                        trasladoIVAExento.TipoFactorP || ""
        //                                    ];

        //                                    myTable.push(row);
        //                                }
        //                            }
        //                            //console.log(myTable);
        //                        }

        //                        $("#cfdisCount").html("CFDIS: " + data.totalRegistros);
        //                        $("#cfdisCount").css('display', 'flex');

        //                        var postData = new FormData();
        //                        postData.append("method", "generarComplementosDesglose");
        //                        postData.append("id_user", id_user);
        //                        postData.append("facturasData", JSON.stringify(myTable));
        //                        postData.append("userName", userName);
        //                        postData.append("token", token);

        //                        $.ajax({
        //                            type: "POST",
        //                            data: postData,
        //                            cache: false,
        //                            processData: false,
        //                            contentType: false,
        //                            url: "/controllers/configuracion_controller.aspx",
        //                            success: function (data) {
        //                                const filename = rfc + '_pagos_desglose.xlsx';
        //                                downloadBase64Excel(data, filename);
        //                            },
        //                            error: function (data) {
        //                                if (data.status === 401) {
        //                                    logout();
        //                                }
        //                                if (data.status === 403) {
        //                                    showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full');
        //                                }
        //                            }
        //                        });
        //                    } else {
        //                        alert("No se encontraron registros de la fecha seleccionada");
        //                    }
        //                } else {
        //                    alert("Error: " + data.mensaje + ", póngase en contacto con administrador del sistema");
        //                }
        //            },

        //            error: function (jqXHR, textStatus, errorThrown) {
        //                console.error("Error fetching CFDI data:", textStatus, errorThrown);
        //            }
        //        });
        //    }
        //    ,
        //    complete: function () {
        //        hideLoading();
        //    },
        //    error: function (data) {
        //        if (data.status === 401) {
        //            logout();
        //        }
        //        if (data.status === 403) {
        //            showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
        //        }
        //    }
        //});
    }

}

function obtenerFacturaRelacionada(uuid, rfc) {
    return new Promise((resolve, reject) => {
        const form = new FormData();
        form.append("apikey", "6831c74f-6209-40b8-94f6-dbbe07f06f16");
        form.append("rfc", rfc);
        form.append("uuid", uuid);

        $.ajax({
            url: "https://sistema.bovedafacturalo.com/ws/recuperaCFDI",
            method: "POST",
            processData: false,
            contentType: false,
            mimeType: "multipart/form-data",
            data: form,
            success: function (response) {
                try {
                    const parsed = JSON.parse(response);
                    resolve(parsed.data || null);
                } catch (e) {
                    reject(e);
                }
            },
            error: function (xhr) {
                console.error("Error recuperando CFDI:", xhr);
                resolve(null);
            }
        });
    });
}

function downloadBase64Excel(base64Data, filename) {
    if (typeof base64Data !== 'string' || base64Data.trim() === '') {
        console.error("Base64 data is invalid or empty.");
        return;
    }

    // Log raw data for debugging
    //console.log("Raw base64Data:", base64Data);

    // Remove any non-Base64 content (e.g., error messages)
    const cleanedBase64 = base64Data.replace(/^data:.*?;base64,/, '')
        .replace(/[^A-Za-z0-9+/=]/g, '');

    // Validate Base64 string length (must be multiple of 4)
    if (cleanedBase64.length % 4 !== 0) {
        console.error("Invalid Base64 string length.");
        return;
    }

    let byteCharacters;
    try {
        byteCharacters = atob(cleanedBase64);
    } catch (error) {
        console.error("Failed to decode Base64:", error);
        return;
    }

    const byteArrays = [];
    for (let offset = 0; offset < byteCharacters.length; offset += 512) {
        const slice = byteCharacters.slice(offset, offset + 512);
        const byteNumbers = new Array(slice.length);
        for (let i = 0; i < slice.length; i++) {
            byteNumbers[i] = slice.charCodeAt(i);
        }
        const byteArray = new Uint8Array(byteNumbers);
        byteArrays.push(byteArray);
    }

    const blob = new Blob(byteArrays, {
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    });

    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = filename;
    link.click();
    URL.revokeObjectURL(link.href);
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
                //console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                // Solicitud Generar excel
                var postData = new FormData();
                postData.append("method", "generarEgresosBaseDatos");
                postData.append("rfc", rfc);
                postData.append("id_user", id_user);
                postData.append("userName", userName);
                postData.append("token", token);
                postData.append("inicio", fecha_desde);
                postData.append("fin", fecha_hasta);

                $.ajax({
                    type: "POST",
                    data: postData,
                    cache: false,
                    processData: false,
                    contentType: false,
                    url: "/controllers/configuracion_controller.aspx",
                    success: function (data) {
                        const filename = rfc + '_notasCredito.xlsx';
                        downloadBase64Excel(data, filename);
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

function generarEgresosBoveda() {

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

                                        // Subtotal and Total
                                        subtotal = parseFloat(obj["cfdi:Comprobante"]["@attributes"].SubTotal) || 0;
                                        total = parseFloat(obj["cfdi:Comprobante"]["@attributes"].Total) || 0;

                                        // Forma Pago
                                        formaPago = obj["cfdi:Comprobante"]["@attributes"].FormaPago || "";

                                        // Taxes (Traslados and Retenciones)
                                        if (obj["cfdi:Comprobante"]["cfdi:Impuestos"]?.["@attributes"]) {
                                            TotalImpuestosTrasladados = parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosTrasladados) || 0;
                                            TotalImpuestosRetenidos = parseFloat(obj["cfdi:Comprobante"]["cfdi:Impuestos"]["@attributes"].TotalImpuestosRetenidos) || 0;

                                            // IVA (Traslados)
                                            var traslados = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Traslados"]?.["cfdi:Traslado"];
                                            if (traslados) {
                                                traslados = Array.isArray(traslados) ? traslados : [traslados];
                                                traslados.forEach(traslado => {
                                                    if (traslado["@attributes"].TasaOCuota === "0.080000" || traslado["@attributes"].TasaOCuota === "0.08") {
                                                        iva8 += parseFloat(traslado["@attributes"].Importe) || 0;
                                                    } else if (traslado["@attributes"].TasaOCuota === "0.160000" || traslado["@attributes"].TasaOCuota === "0.16") {
                                                        iva16 += parseFloat(traslado["@attributes"].Importe) || 0;
                                                    }
                                                });
                                            }

                                            // Retenciones
                                            var retenciones = obj["cfdi:Comprobante"]["cfdi:Impuestos"]["cfdi:Retenciones"]?.["cfdi:Retencion"];
                                            if (retenciones) {
                                                retenciones = Array.isArray(retenciones) ? retenciones : [retenciones];
                                                retenciones.forEach(retencion => {
                                                    if (retencion["@attributes"].Impuesto === "001") {
                                                        retISR += parseFloat(retencion["@attributes"].Importe) || 0;
                                                    } else if (retencion["@attributes"].Impuesto === "002") {
                                                        retIVA += parseFloat(retencion["@attributes"].Importe) || 0;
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
                                            descuento.toString(),
                                            TipodeComprobante,
                                            formaPago,
                                            myUUIDs[i].metodoPago || "",
                                            UsoCFDI,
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
                                        const filename = myUUIDs[0].rfcEmisor + '_notasCredito.xlsx';
                                        downloadBase64Excel(data, filename);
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
    } else {
        var postData = new FormData();
        postData.append("method", "getClientDataByIDK")
        postData.append("id_user", id_user)
        postData.append("userName", userName)
        postData.append("token", token)

        //console.log("Post Data 1: ", postData);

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
                var rfc = myObj.Table[0].rfc

                
                // Consulta SQL
                var postData = new FormData();
                postData.append("id_user", id_user)
                postData.append("userName", userName)
                postData.append("token", token)
                postData.append("method", "generarCuadrosBaseDatos")
                postData.append("rfc", rfc)
                postData.append("inicio", fecha_desde)
                postData.append("fin", fecha_hasta)
                postData.append("isChecked_PUE", isChecked_PUE)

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
                        //console.log("Resultado Consulta: ", data)

                        if (data.error) {                            
                            alert(data.error);
                            return;
                        }

                        let result = typeof data === "string" ? JSON.parse(data) : data;                        

                        //----------------------------------------------------------------------------------------------------------------------

                        let excelBase64 = result.excelBase64;
                        let conteo = result.countResult;                                       

                        let Ingreso_subtotalResumen = result.subtotalIngresos;
                        let Ingreso_iva8Resumen = result.iva8Ingresos;
                        let Ingreso_iva16Resumen = result.iva16Ingresos;
                        let Ingreso_TotalImpuestosTrasladadosResumen = result.totTraslIngresos;
                        let Ingreso_retISRResumen = result.retISRIngresos;
                        let Ingreso_retIVAResumen = result.retIVAIngresos;
                        let Ingreso_TotalImpuestosRetenidosResumen = result.totReteIngresos;
                        let Ingreso_descuentoResumen = result.totDescIngresos;
                        let Ingreso_totalResumen = result.totalIngresos;

                        let gasto_subtotalResumen = result.subtotalGastos;
                        let gasto_iva8Resumen = result.iva8Gastos;
                        let gasto_iva16Resumen = result.iva16Gastos;
                        let gasto_TotalImpuestosTrasladadosResumen = result.totTraslGastos;
                        let gasto_retISRResumen = result.retISRGastos;
                        let gasto_retIVAResumen = result.retIVAGastos;
                        let gasto_TotalImpuestosRetenidosResumen = result.totReteGastos;
                        let gasto_descuentoResumen = result.totDescGastos;
                        let gasto_totalResumen = result.totalGastos;

                        $("#divCuadroResumen").empty()

                        let tb = "<table id='tabla_XML' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"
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

                        $("#cfdisCount").html("CFDIS: " + conteo)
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
                                value: (Math.round(gasto_totalResumen * 100) / 100).toFixed(2),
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

                        // -------------------------------------------------------------------

                        if (excelBase64 != null || excelBase64 != undefined || excelBase64.length <= 0) {
                            $("#myLink").css('display', 'block')
                            $("#myLink").attr('download', rfc + '.xlsx')
                            $("#myLink").attr('textContent', 'Bajar Archivo')
                            $("#myLink").css('display', 'block')
                            $("#myLink").attr('href', 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + excelBase64);
                        } else {
                            alert("No se encontraron registros de la fecha seleccionada")
                        }                                              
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

function generarCuadrosBoveda() {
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
    } else {
        var postData = new FormData();
        postData.append("method", "getClientDataByIDK")
        postData.append("id_user", id_user)
        postData.append("userName", userName)
        postData.append("token", token)

        console.log("Post Data 1: ", postData);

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
                var rfc = myObj.Table[0].rfc
               
                // Solicitud a Boveda y Parseo de XML 
                var myParm = {};
                myParm.apikey = myObj.Table[0].myKey;
                myParm.fechaIni = fecha_desde
                myParm.fechaFin = fecha_hasta
                myParm.rfc = rfc
                //myParm.tipoDeComprobante = "I"
                myParm.estatus = "vigente"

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
                                        value: (Math.round(gasto_totalResumen * 100) / 100).toFixed(2),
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
                                        $("#myLink").attr('download', rfc + '.xlsx')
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

function generarDiot() {    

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

        // Obtiene cliente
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
                //console.log(data);
                var myObj = JSON.parse(data);
                var rfc = myObj.Table[0].rfc;

                // Solicitud Generar Diot
                var postData = new FormData();
                postData.append("method", "generarDiot");
                postData.append("rfc", rfc);
                postData.append("id_user", id_user);
                postData.append("userName", userName);
                postData.append("token", token);
                postData.append("inicio", fecha_desde);
                postData.append("fin", fecha_hasta);

                $.ajax({
                    type: "POST",
                    data: postData,
                    cache: false,
                    processData: false,
                    contentType: false,
                    url: "/controllers/configuracion_controller.aspx",
                    success: function (data) {
                        //console.log("Exito: ", data);

                        $("#contenedorFormulario").html(data);
                        
                        if ($.fn.DataTable.isDataTable('#tabla_formulario')) {
                            $('#tabla_formulario').DataTable().destroy();
                        }
                        $('#tabla_formulario').DataTable({
                            responsive: true,
                            paging: false,
                            searching: true,
                            ordering: true,     
                            columnDefs: [
                                { targets: '_all', className: 'editable' }
                            ],
                            drawCallback: function () {
                                // Re-aplicar eventos después de cada redibujado
                                resaltarCeldasEditadas();
                            }
                        });

                        agregarBotonesDescarga();
                        agregarEstilosCeldasEditadas();
                        detectarCambiosTabla();
                        resaltarCeldasEditadas();                                              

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

            }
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
function generarDiotBoveda() {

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
                myParm.apikey = myObj.Table[0].myKey;
                myParm.fechaIni = fecha_desde
                myParm.fechaFin = fecha_hasta
                myParm.rfc = rfc
                myParm.tipoDeComprobante = "I"
                myParm.estatus = "vigente"
                myParm.tipo = "recibidas"

                $.ajax({
                    type: "POST",
                    url: "https://sistema.bovedafacturalo.com/ws/obtenerCFDISPorFecha",
                    cache: false,
                    data: myParm,
                    async: false,
                    success: function (data) {
                        //console.log(data)
                        if (data.codigo === 200) {
                            //console.log(data)
                            var myDecodedString
                            myUUIDs = data.data

                            if (myUUIDs.length > 0) {

                                let myTable = [];
                                //Variables para los casos de IVA 8%, 16%, 0% y Exento
                                let base16 = {};   // 16
                                let iva0PorRfc = {};   // 0
                                let base8 = {}; // 8
                                let exentoRfc = {};    // Exento

                                //Rellena myTable para todos los registros
                                for (var i = 0; i < myUUIDs.length; i++) {

                                    let iva8 = 0
                                    let iva16 = 0
                                    //TODO: Agregar validaciones para incluir Descuento en la DIOT
                                    let descuento = 0

                                    if (myUUIDs[i].xml != "Pendiente" && myUUIDs[i].xml != "No disponible") {

                                        // Decoficacion y parseo del XML
                                        myDecodedString = atob(data.data[i].xml)
                                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)
                                        if (myDecodedString.substring(0, 1) != "<") myDecodedString = myDecodedString.substring(1)

                                        myDecodedString = myDecodedString.replace('AÃ±o', 'Anio')
                                        var xmlDoc = new DOMParser().parseFromString(myDecodedString, "text/xml")
                                        var jsonString = JSON.stringify(xmlToJson(xmlDoc))
                                        var obj = JSON.parse(jsonString)

                                        //console.log(obj);
                                        //if (myUUIDs[i].rfcEmisor === 'GOFM790201273') {
                                        //    console.log(obj);
                                        //}


                                        descuento = obj["cfdi:Comprobante"]["@attributes"]?.Descuento || 0
                                        version = obj["cfdi:Comprobante"]["@attributes"]?.Version || obj["cfdi:Comprobante"]["@attributes"]?.version || 0
                                        //Crea Nodos 
                                        let nodoImpuestos = obj["cfdi:Comprobante"]?.["cfdi:Impuestos"] || null
                                        let nodoTraslados = nodoImpuestos?.["cfdi:Traslados"] || null


                                        //Inicializa objetos si no existen por cada RFC
                                        if (typeof (obj["cfdi:Comprobante"]["cfdi:Complemento"]) !== "undefined") {
                                            const rfcEmisor = myUUIDs[i].rfcEmisor;

                                            if (!base16[rfcEmisor]) base16[rfcEmisor] = 0;
                                            if (!iva0PorRfc[rfcEmisor]) iva0PorRfc[rfcEmisor] = 0;
                                            if (!exentoRfc[rfcEmisor]) exentoRfc[rfcEmisor] = 0;
                                            if (!base8[rfcEmisor]) base8[rfcEmisor] = 0;
                                        }

                                        if (version == '3.3') {
                                        // Extrae bases desde los conceptos (VERSION 3.3 CFDI)
                                            if (obj["cfdi:Comprobante"]["cfdi:Conceptos"] && obj["cfdi:Comprobante"]["cfdi:Conceptos"]["cfdi:Concepto"]) {
                                                let conceptos = obj["cfdi:Comprobante"]["cfdi:Conceptos"]["cfdi:Concepto"];
                                                if (!Array.isArray(conceptos)) conceptos = [conceptos];

                                                const rfcEmisor = myUUIDs[i].rfcEmisor;

                                                conceptos.forEach(concepto => {
                                                    let impuestos = concepto["cfdi:Impuestos"];
                                                    if (impuestos && impuestos["cfdi:Traslados"] && impuestos["cfdi:Traslados"]["cfdi:Traslado"]) {
                                                        let traslados = impuestos["cfdi:Traslados"]["cfdi:Traslado"];
                                                        if (!Array.isArray(traslados)) traslados = [traslados];
                                                       
                                                        traslados.forEach(traslado => {

                                                            

                                                            const attrs = traslado["@attributes"] || {};                                                            
                                                            const importe = parseFloat(attrs.Importe || 0);
                                                            const tasa = attrs.TasaOCuota;
                                                            const tipo = attrs.TipoFactor;
                                                            const base = parseFloat(attrs.Base || 0);
                                                                                                                      
                                                            if (tasa === "0.000000") {                                                                                                                                                                                              
                                                                iva0PorRfc[rfcEmisor] += base;
                                                            }
                                                            if (tasa === "0.080000" || tasa === "0.08") {                                                                                                                                                                                               
                                                                base8[rfcEmisor] += base;
                                                                iva8 += importe;
                                                            }
                                                            if (tasa === "0.160000" || tasa === "0.16") {                                                                                                                                                                                              
                                                                base16[rfcEmisor] += base;
                                                                iva16 += importe;
                                                            }
                                                            if (tipo === "Exento") {                                                                
                                                                exentoRfc[rfcEmisor] += base;
                                                            }
                                                        });
                                                    }
                                                });
                                            }
                                        }

                                        // Impuestos Trasladados (Base e IVA)
                                        if (nodoImpuestos && version == '4.0') {
                                            const rfcEmisor = myUUIDs[i].rfcEmisor;

                                            if (nodoTraslados && nodoTraslados["cfdi:Traslado"]) {
                                                let traslados = nodoTraslados["cfdi:Traslado"];

                                                // Normalizar si es objeto 
                                                if (!Array.isArray(traslados)) {
                                                    traslados = [traslados];
                                                }

                                                traslados.forEach(t => {
                                                    const attrs = t["@attributes"] || {};
                                                    const base = parseFloat(attrs.Base || 0);
                                                    const importe = parseFloat(attrs.Importe || 0);
                                                    const tasa = attrs.TasaOCuota;
                                                    const tipo = attrs.TipoFactor;
                                                                                                                                                           

                                                    // Clasificación por tasa (agrupando base por RFC)                                                    
                                                    if (tasa === "0.000000") {
                                                        iva0PorRfc[rfcEmisor] += base;
                                                    }

                                                    if (tasa === "0.160000" || tasa === "0.16") {
                                                        base16[rfcEmisor] += base;
                                                        iva16 += importe;  // Total IVA 16%
                                                    }

                                                    if (tasa === "0.080000" || tasa === "0.08") {
                                                        base8[rfcEmisor] += base;
                                                        iva8 += importe;   // Total IVA 8%
                                                    }

                                                    if (tipo === "Exento") {
                                                        exentoRfc[rfcEmisor] += base;
                                                    }
                                                });
                                            }
                                        }


                                        var myRow = [
                                            myUUIDs[i].uuid,
                                            myUUIDs[i].fechaEmision,
                                            myUUIDs[i].rfcEmisor,
                                            myUUIDs[i].rfcReceptor,
                                            iva8,
                                            iva16,
                                            myUUIDs[i].subtotal,
                                            myUUIDs[i].total,
                                            descuento,
                                        ]

                                        myTable.push(myRow)
                                    }
                                }

                                //console.log(myTable);

                                if (myTable.length > 0) {

                                    // Agrupar y sumarizar por RFC
                                    let resumenPorRfc = {};

                                    myTable.forEach(row => {
                                        let rfc = row[2] || '';
                                        let iva8 = parseFloat(row[4]) || 0;
                                        let iva16 = parseFloat(row[5]) || 0;
                                        let subtotal = parseFloat(row[6]) || 0;

                                        // Determinar tipo de tercero según el RFC
                                        let tipoTercero = '04'; // Por defecto: Proveedor Nacional

                                        if (rfc === 'XEXX010101000') {
                                            tipoTercero = '05'; // Proveedor Extranjero
                                        } else if (rfc === 'XAXX010101000') {
                                            tipoTercero = '15'; // Proveedor Global
                                        }

                                        //Inicializar si no existe
                                        if (!resumenPorRfc[rfc]) {
                                            resumenPorRfc[rfc] = { iva16: 0, subtotal: 0, iva8: 0, tipoTercero: tipoTercero };
                                        }

                                        //Llenar campos sumarizados
                                        resumenPorRfc[rfc].iva8 += iva8;
                                        resumenPorRfc[rfc].iva16 += iva16;
                                        resumenPorRfc[rfc].subtotal += subtotal;
                                    });

                                    //  Generar el contenido del archivo
                                    let txtContent = '';
                                    let receptorRfc = rfc; // RFC del cliente que se está procesando

                                    Object.keys(resumenPorRfc).forEach(rfc => {                                     
                                        //CAMPOS REDONDEADOS PARA DIOT
                                        let iva16 = Math.round(resumenPorRfc[rfc].iva16);
                                        let iva8 = Math.round(resumenPorRfc[rfc].iva8);
                                        let tipoTercero = resumenPorRfc[rfc].tipoTercero;
                                        let baseIva16 = base16[rfc] ? Math.round(base16[rfc]) : 0;
                                        let baseExentoRFC = exentoRfc[rfc] ? Math.round(exentoRfc[rfc]) : 0;
                                        let baseIva0 = iva0PorRfc[rfc] ? Math.round(iva0PorRfc[rfc]) : 0;
                                        let baseIva8 = base8[rfc] ? Math.round(base8[rfc]) : 0;

                                        //Verificacion iva no exceda la cantidad calculada por el SAT                                               
                                        iva16 = Math.round(baseIva16 * 0.16) < iva16 ? iva16 - 1 : iva16;
                                        iva8 = Math.round(baseIva8 * 0.08) < iva8 ? iva8 - 1 : iva8;

                                        //Determinar Composicion Dominante  (Falta verificacion)
                                        let totalOperaciones = iva16 + iva8 + baseIva0 + baseIva8;
                                        // Validación de composición dominante
                                        let porcentajeExentasYOiva0 = (baseIva0 + baseIva8) / totalOperaciones;
                                        // Mostrar subtotal solo si más del 30% de las operaciones son con IVA acreditable
                                        let mostrarSubtotal = porcentajeExentasYOiva0 < 0.7;    
                      
                                        if (
                                            rfc !== receptorRfc && (iva8 > 0 || iva16 > 0 || baseExentoRFC > 0 || baseIva0 > 0 || baseIva8 || baseIva16)
                                        ) {
                                            if (receptorRfc === 'REGL5807163L6' && fecha_hasta <= '2024-12-31') {
                                                txtContent += `${tipoTercero}|85|${rfc}|||||${baseIva16 > 0 ? baseIva16 : ''}||||${baseIva8 > 0 ? baseIva8 : ''}|||||||${baseExentoRFC > 0 ? baseExentoRFC : ''}|${baseIva0 > 0 ? baseIva0 : ''}|||\n`;
                                            } else {                                        
                                                txtContent += `${tipoTercero}|85|${rfc}|||||${baseIva8 > 0 ? baseIva8 : ''}||||${baseIva16 > 0 ? baseIva16 : ''}||||||${iva8 > 0 ? iva8 : ''}||||${iva16 > 0 ? iva16 : ''}||||||||||||||||||||||||||||${baseExentoRFC > 0 ? baseExentoRFC : ''}|${baseIva0 > 0 ? baseIva0 : ''}|||01\n`;
                                            }                                                                                       
                                        }

                                    });

                                    // Crear el archivo y el enlace de descarga
                                    const blob = new Blob([txtContent], { type: 'text/plain' });
                                    const url = URL.createObjectURL(blob);

                                    $("#myLink").css('display', 'block');
                                    $("#myLink").attr('download', rfc + '_DIOT.txt');
                                    $("#myLink").text('Descargar DIOT TXT');
                                    $("#myLink").attr('href', url);
                                }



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




function leerDatosTablaEditable() {
    var datos = [];
    var headers = [];

    // Obtener headers de la tabla
    $('#tabla_formulario thead tr th').each(function () {
        headers.push($(this).text().trim());
    });

    // Leer cada fila de la tabla incluyendo modificaciones del usuario
    $('#tabla_formulario tbody tr').each(function () {
        var fila = {};
        var filaArray = [];

        $(this).find('td').each(function (index) {
            var celda = $(this);
            var valor = '';

            // Verificar si la celda contiene elementos editables
            var input = celda.find('input[type="text"], input[type="number"]');
            var select = celda.find('select');
            var textarea = celda.find('textarea');
            var checkbox = celda.find('input[type="checkbox"]');

            if (input.length > 0) {
                valor = input.val() || '';
            } else if (select.length > 0) {
                valor = select.val() || '';
            } else if (textarea.length > 0) {
                valor = textarea.val() || '';
            } else if (checkbox.length > 0) {
                valor = checkbox.is(':checked') ? '1' : '0';
            } else {
                // Si no hay elementos editables, tomar el texto de la celda
                valor = celda.text().trim();
            }

            // Guardar tanto en objeto como en array
            if (headers[index]) {
                fila[headers[index]] = valor;
            }
            filaArray.push(valor);
        });

        datos.push({
            objeto: fila,
            array: filaArray
        });
    });

    return {
        headers: headers,
        datos: datos
    };
}

function generarArchivoTxtDiot() {
    var datosTabla = leerDatosTablaEditable();
    var contenidoTxt = '';

    let diotObj = {};     
    
    datosTabla.datos.forEach(function (fila) {
        
        diotObj = {
            rfc: fila.objeto['RFC_Emisor'] || '',
            tipoTercero: fila.objeto['RFC_Emisor'] === 'XEXX010101000' ? '05' : fila.objeto['RFC_Emisor'] === 'XAXX010101000' ? '15' : '04',

            // Campos convertidos a enteros
            base16: convertirAEntero(fila.objeto['Base IVA 16']),
            iva16: convertirAEntero(fila.objeto['IVA 16']),

            base8: convertirAEntero(fila.objeto['Base IVA 8']),
            iva8: convertirAEntero(fila.objeto['IVA 8']),

            base0: convertirAEntero(fila.objeto['Base IVA 0']),
            iva0: convertirAEntero(fila.objeto['IVA 0']),

            baseExento: convertirAEntero(fila.objeto['Base Exento']),
            exento: convertirAEntero(fila.objeto['IVA Exento'])
        };

        // Validación iva no exceda la cantidad calculada por el SAT
        diotObj.iva16 = Math.round(diotObj.base16 * 0.16) < diotObj.iva16 ? diotObj.iva16 - 1 : diotObj.iva16;
        diotObj.iva8 = Math.round(diotObj.base8 * 0.08) < diotObj.iva8 ? diotObj.iva8 - 1 : diotObj.iva8;        

        //console.log(fila.objeto)
        //console.log(diotObj.iva16)

        if (diotObj.iva8 > 0 || diotObj.iva16 > 0 || diotObj.baseExento > 0 || diotObj.base0 > 0 || diotObj.base8 || diotObj.base16) {
            contenidoTxt += `${diotObj.tipoTercero}|85|${diotObj.rfc}|||||${diotObj.base8 > 0 ? diotObj.base8 : ''}||||${diotObj.base16 > 0 ? diotObj.base16 : ''}||||||${diotObj.iva8 > 0 ? diotObj.iva8 : ''}||||${diotObj.iva16 > 0 ? diotObj.iva16 : ''}||||||||||||||||||||||||||||${diotObj.baseExento > 0 ? diotObj.baseExento : ''}|${diotObj.base0 > 0 ? diotObj.base0 : ''}|||01\n`;        
        }
        
    });

    // Crear y descargar archivo
    var blob = new Blob([contenidoTxt], {
        type: 'text/plain;charset=utf-8'
    });

    var link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = 'DIOT_' + new Date().toISOString().slice(0, 10).replace(/-/g, '') + '.txt';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(link.href);
}

function convertirAEntero(valor) {
    // Remover espacios y reemplazar comas por puntos
    const valorLimpio = String(valor).replace(/,/g, '.').trim();

    // Convertir a número y redondear
    const numero = parseFloat(valorLimpio) || 0;
    return Math.round(numero);
}

function agregarBotonesDescarga() {
    var botonesHtml = `
        <div class="row" style='margin-left: 0px'>
            <div class="col-12">
                <div class="btn-group" role="group">
                    <button type="button" id="btnDescargarTxt" class="btn btn-primary">
                        <i class="fas fa-download"></i> Descargar TXT
                    </button>                   
                </div>
            </div>
        </div>
    `;

    $('#contenedorFormulario').prepend(botonesHtml);

    // Event listeners para los botones
    $('#btnDescargarTxt').click(function () {
        generarArchivoTxtDiot();
    });    
}

function detectarCambiosTabla() {
    var datosOriginales = null;

    // Guardar datos originales al cargar
    $('#tabla_formulario').on('init.dt', function () {
        datosOriginales = JSON.stringify(leerDatosTablaEditable());
    });

    // Detectar cambios
    $('#tabla_formulario').on('input change', 'input, select, textarea', function () {
        var datosActuales = JSON.stringify(leerDatosTablaEditable());
        var haycambios = datosOriginales !== datosActuales;

        // Mostrar indicador de cambios
        if (haycambios) {
            $('#btnDescargarTxt').addClass('btn-warning').removeClass('btn-primary');
            $('#btnDescargarTxt').html('<i class="fas fa-exclamation-triangle"></i> Descargar TXT (Modificado)');
        }
    });
}

function resaltarCeldasEditadas() {
    $('#tabla_formulario').on('input change', 'input, select, textarea', function () {
        $(this).closest('td').addClass('celda-editada');
    });
}

function agregarEstilosCeldasEditadas() {
    var estilos = `
        <style>
        .celda-editada {
            background-color: #fff3cd !important;
            border-left: 3px solid #ffc107 !important;
        }
        .btn-group .btn {
            margin-right: 5px;
        }
        </style>
    `;
    $('head').append(estilos);
}