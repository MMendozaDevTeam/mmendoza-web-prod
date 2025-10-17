$(document).ready(function () {
    checkPageAccess("clientes")
});

function crearCliente() {

    $("#divMsg").empty();

    var nombre = $("#tbx_name").val()
    var rfc = $("#tbx_rfc").val()
    var email1 = $("#tbx_email1").val()
    var email2 = $("#tbx_email2").val()
    var email3 = $("#tbx_email3").val()
    var ciec = $("#tbx_ciec").val()
    var fiel = $("#tbx_fiel").val()
    var keyFile = $("#file_key")[0].files[0];
    var cerFile = $("#file_cer")[0].files[0];
    var clasificacion;

    if (document.getElementById('radio1').checked) {
        clasificacion = 'Cliente';
    }
    else {
        clasificacion = 'Prospecto';
    }


    if (clasificacion === 'Cliente') {
        if (nombre === "" || rfc === "" || email1 === "" || fiel === "" || !keyFile || !cerFile) {
            $("#divMsg").html(showErrorLabel("Verifique los campos que son obligatorios"));
            return; 
        }
        if (!isRFC(rfc)) {
            $("#divMsg").html(showErrorLabel("RFC incorrecto"));
            return; 
        }
    } else if (clasificacion === 'Prospecto') {
        if (nombre === "" || email1 === "") {
            $("#divMsg").html(showErrorLabel("Para un prospecto verifique el campo de NOMBRE y al menos ingresar un CORREO ELECTRÓNICO"));
            return; 
        }
    }

    if (!(isEmail(email1))) {
        $("#divMsg").html(showErrorLabel("Correo electrónico (Opción 1) en formato incorrecto"))
        return;
    }

    if (!(isEmail(email2)) && email2 != "") {
        $("#divMsg").html(showErrorLabel("Correo electrónico (Opción 2) en formato incorrecto"))
        return;
    }

    if (!(isEmail(email3)) && email3 != "") {
        $("#divMsg").html(showErrorLabel("Correo electrónico (Opción 3) en formato incorrecto"))
        return;
    } 

    if ($("#divMsg").html() === "") {
        
        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "crearCliente")
        postData.append("nombre", nombre);
        postData.append("rfc", rfc);
        postData.append("email1", email1);
        postData.append("email2", email2);
        postData.append("email3", email3);
        postData.append("ciec", ciec);
        postData.append("fiel", fiel);
        postData.append("userName", userName)
        postData.append("token", token)
        postData.append("clasificacion", clasificacion)
        // Append the files if they are selected
        if (keyFile) {
            postData.append("keyFile", keyFile);
        }
        if (cerFile) {
            postData.append("cerFile", cerFile);
        }
        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
                $("#btn_crearCliente").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    location.href = 'a_clientes.aspx';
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
    }
}

function isEmail(email) {
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    return regex.test(email);
}

function isRFC(rfc) {
    var regex = /^([A-ZÑ&]{3,4}) ?(?:- ?)?(\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])) ?(?:- ?)?([A-Z\d]{2})([A\d])$/;
    return regex.test(rfc);
}

function cliente() {
    if (document.getElementById('radio1').checked) {
        var x = document.getElementById("rfcObligatorio");
        x.style.display = "block";
    }
}

function prospecto() {
    if (document.getElementById('radio2').checked) {
        var x = document.getElementById("rfcObligatorio");
        x.style.display = "none";
    }
}

