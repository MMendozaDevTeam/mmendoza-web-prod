var id_user = 0

$(document).ready(function () {
    checkPageAccess("clientes")
    id_user = obtenerValorParametro('id');
    getClienteGeralInfo()
});

function getClienteGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getClienteGeralInfo")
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
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#tbx_email1").attr('autocomplete', 'disabled');
            $("#tbx_email2").attr('autocomplete', 'disabled');
            $("#tbx_email3").attr('autocomplete', 'disabled');

            $("#tbx_name").val(datos[0].name);
            $("#tbx_rfc").val(datos[0].rfc);
            $("#tbx_ciec").val(datos[0].ciec);
            $("#tbx_fiel").val(datos[0].fiel);
            $("#tbx_email1").val(datos[0].email1);
            $("#tbx_email2").val(datos[0].email2);
            $("#tbx_email3").val(datos[0].email3);
            $("#tbx_whatsapp").val(datos[0].whatsapp_alias);
            $("#tbx_telefono").val(datos[0].telefono);

            var clasificacion = datos[0].clasificacion;
            if (clasificacion === 'Cliente') {
                var x = document.getElementById("rfcObligatorio");
                x.style.display = "block";
                tbx_rfc.disabled = true;
                radio1.checked = true;
                radio2.checked = false;

                var pass = document.getElementById("btn_actualizarCliente_contrasena");
                pass.style.display = "block";
            }
            else {
                var x = document.getElementById("rfcObligatorio");
                x.style.display = "none";
                tbx_rfc.disabled = false;
                radio1.checked = false;
                radio2.checked = true;

                var pass = document.getElementById("btn_actualizarCliente_contrasena");
                pass.style.display = "none";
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
}

function actualizarCliente(password) {
    var nombre = $("#tbx_name").val()
    var rfc = $("#tbx_rfc").val()
    var email1 = $("#tbx_email1").val()
    var email2 = $("#tbx_email2").val()
    var email3 = $("#tbx_email3").val()
    var ciec = $("#tbx_ciec").val()
    var fiel = $("#tbx_fiel").val()
    var keyFile = $("#file_key")[0].files[0];
    var cerFile = $("#file_cer")[0].files[0];
    var whatsAppAlias = $("#tbx_whatsapp").val()
    var wwtelefono = $("#tbx_telefono").val()
    var clasificacion;
    if (document.getElementById('radio1').checked) {
        clasificacion = 'Cliente';
    }
    else {
        clasificacion = 'Prospecto';
    }


    if (clasificacion === 'Cliente') {

        if ((nombre === "" || rfc === "" || email1 === "")) {
            $("#divMsg").html(showErrorLabel("Verifique los campos que son obligatorios"))
        }
        if (!(isRFC(rfc))) {
            $("#divMsg").html(showErrorLabel("RFC incorrecto"))
        }

    } else if (clasificacion === 'Prospecto') {

        if ((nombre === "" || email1 === "")) {
            $("#divMsg").html(showErrorLabel("Para un prospecto verifique el campo de NOMBRE y al menos ingresar un CORREO ELECTRÓNICO"))
        }

    }

    if (!(isEmail(email1))) {
        $("#divMsg").html(showErrorLabel("Correo electrónico (Opción 1) en formato incorrecto"))
    }

    if (!(isEmail(email2)) && email2 != "") {
        $("#divMsg").html(showErrorLabel("Correo electrónico (Opción 2) en formato incorrecto"))
    }

    if (!(isEmail(email3)) && email3 != "") {
        $("#divMsg").html(showErrorLabel("Correo electrónico (Opción 3) en formato incorrecto"))
    }

    if ($("#divMsg").html() === "") {
        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "actualizarCliente")
        postData.append("nombre", nombre);
        postData.append("rfc", rfc);
        postData.append("email1", email1);
        postData.append("email2", email2);
        postData.append("email3", email3);
        postData.append("ciec", ciec);
        postData.append("fiel", fiel);
        postData.append("whatsAppAlias", whatsAppAlias);
        postData.append("wwtelefono", wwtelefono);
        postData.append("userName", userName)
        postData.append("token", token)
        postData.append("clasificacion", clasificacion)
        postData.append("id_user", id_user)
        postData.append("password", password)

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
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
                $("#btn_actualizarCliente").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Cliente actualizado - Fiel no Actualizada", "Transacción exitosa", "success", "center")
                }
                else if (data === "okok") {
                    showToaster("Cliente actualizado - Fiel Actualizada", "Transacción exitosa", "success", "center")
                }
                else {
                    $("#divMsg").html(data)
                }
            },
            complete: function () {
                hideLoading();
                $("#btn_actualizarCliente").removeAttr("disabled");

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


        var postData = new FormData();
        postData.append("method", "getClienteGeralInfo")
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
                var datos = JSON.parse(data);
                datos = datos.Table;

                $("#tbx_rfc").val(datos[0].rfc);

                if (datos[0].rfc != '') {
                    var x = document.getElementById("rfcObligatorio");
                    x.style.display = "block";
                    tbx_rfc.disabled = true;
                    radio1.checked = true;
                    radio2.checked = false;

                    var pass = document.getElementById("btn_actualizarCliente_contrasena");
                    pass.style.display = "block";
                }
                else {
                    var x = document.getElementById("rfcObligatorio");
                    x.style.display = "block";
                    tbx_rfc.disabled = false;
                    radio1.checked = true;
                    radio2.checked = false;

                    var pass = document.getElementById("btn_actualizarCliente_contrasena");
                    pass.style.display = "block";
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
    }
}

function prospecto() {
    if (document.getElementById('radio2').checked) {
        var x = document.getElementById("rfcObligatorio");
        x.style.display = "none";
        tbx_rfc.disabled = false;

        var pass = document.getElementById("btn_actualizarCliente_contrasena");
        pass.style.display = "none";
    }
}