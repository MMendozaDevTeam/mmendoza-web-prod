var id_cliente = 0;

$(document).ready(function () {
    checkPageAccess("cobranza")
    setFechasDDL()

    $('#tbx_cliente').autocomplete({
        serviceUrl: '/controllers/WebService.asmx/autoCompleteClientes',
        minLength: 2,
        onSelect: function (suggestions) {
            id_cliente = suggestions.data;
            getSaldoAfavor()
        }
    });

});

function getSaldoAfavor() {
    var postData = new FormData();
    postData.append("method", "getSaldoAfavor")
    postData.append("id_cliente", id_cliente)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/pagos_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divPagosAfavor").html(data);
        },
        complete: function () {
            //hideLoading();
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

function setFechasDDL() {
    var today = new Date();
    today.setDate(1);
    var date = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear()
    var anio = today.getFullYear()
    var mes = parseMonth(today.getMonth() + 1)

    $('#ddl_mes_cobro').append($('<option>', {
        value: date,
        text: mes + ' - ' + anio.toString()
    }));

    for (var i = 3; i > 0; i--) {
        today.setMonth(today.getMonth() - 1);
        var date = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear()
        var anio = today.getFullYear()
        var mes = parseMonth(today.getMonth() + 1)
        $('#ddl_mes_cobro').append($('<option>', {
            value: date,
            text: mes + ' - ' + anio.toString()
        }));
    }
}

function nuevoCobro() {
    var monto = $("#tbx_monto").val()
    var fecha_cobro = $("#ddl_mes_cobro").val()
    var notas = $("#tbx_notas").val()
    var pdfUpload = $("#facturaPDF").get(0)
    var facturaPDF = pdfUpload.files;  
    var xmlUpload = $("#facturaXML").get(0)
    var facturaXML = xmlUpload.files;  

    if (monto === "" || fecha_cobro === "-" || id_cliente === 0) {
        $("#divMsg").html(showErrorLabel("Verifique los campos que son obligatorios"))
    } else {
        var errMsg = "";
        if (facturaPDF.length == 0 && facturaXML.length == 0) {

        } else {
            if (facturaPDF.length == 0) {
                errMsg = "Archivo de factura en PDF no seleccionado"
            }
            if (facturaXML.length == 0) {
                errMsg = "Archivo de factura en XML no seleccionado"
            }
            if (facturaPDF.length > 0) {
                var fileName = facturaPDF[0].name
                if (!validatePDFFile(fileName)) {
                    errMsg = "Archivo de factura en PDF inválido"
                }
            }
            if (facturaXML.length > 0) {
                var fileName = facturaXML[0].name
                if (!validateXMLFile(fileName)) {
                    errMsg = "Archivo de factura en XML inválido"
                }
            }
        }

        if (errMsg === "") {
            $("#divMsg").empty()
            var postData = new FormData();
            postData.append("method", "nuevoCobro");
            postData.append("monto", monto);
            postData.append("fecha_cobro", fecha_cobro);
            postData.append("notas", notas);
            postData.append("id_cliente", id_cliente);
            if (facturaPDF.length > 0) {
                postData.append(facturaPDF[0].name, facturaPDF[0]);
            }
            if (facturaXML.length > 0) {
                postData.append(facturaXML[0].name, facturaXML[0]);
            }
            postData.append("userName", userName);
            postData.append("token", token);

            $.ajax({
                type: "POST",
                data: postData,
                cache: false,
                processData: false,
                contentType: false,
                url: "/controllers/pagos_controller.aspx",
                beforeSend: function () {
                    showLoading();
                    $("#btn_crearCliente").attr({ disabled: "disabled" });
                },
                success: function (data) {
                    if (data === "ok") {
                        location.href = 'a_pagos_pendientes.aspx';
                    } else {
                        $("#divMsg").html(data)
                    }

                },
                complete: function () {
                    hideLoading();
                    $("#btn_crearCliente").removeAttr("disabled");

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
            $("#divMsg").html(showErrorLabel(errMsg))
        }        
    }
}

function validatePDFFile(file) {
    var allowedExtensions = /(\.pdf)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}

function validateXMLFile(file) {
    var allowedExtensions = /(\.xml)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}
