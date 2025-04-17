$(document).ready(function () {
    checkPageAccess("usuarios")
});

function crearEmpleado() {
    var nombre = $("#tbx_nombre").val()
    var apellido_p = $("#tbx_apellido_p").val()
    var apellido_m = $("#tbx_apellido_m").val()
    var email = $("#tbx_email").val()
    var puesto = $("#tbx_puesto").val()
    var perfil = $("#ddl_perfil").val()
    var usuario = $("#tbx_usuario").val()
    var password = $("#tbx_password").val()
    var password2 = $("#tbx_password2").val()
    
    
    if (nombre === "" || apellido_p === "" || usuario === "" || password === "" || email === "" || perfil === "-") {
        $("#divMsg").html(showErrorLabel("Verifique los campos que son obligatorios"))
    } else if (!(isEmail(email))) {
        $("#divMsg").html(showErrorLabel("Correo electrónico en formato incorrecto"))
    }
    else if (password != password2) {
        $("#divMsg").html(showErrorLabel("Las contraseñas no coinciden"))

    } else {
        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "crearEmpleado")
        postData.append("nombre", nombre);
        postData.append("apellido_p", apellido_p);
        postData.append("apellido_m", apellido_m);
        postData.append("email", email);
        postData.append("puesto", puesto);
        postData.append("perfil", perfil);
        postData.append("usuario", usuario);
        postData.append("password", password);
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                //showLoading();
                $("#btn_crearEmpleado").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    location.href = 'a_usuarios.aspx';
                } else {
                    $("#divMsg").html(data)
                }

            },
            complete: function () {
                //hideLoading();
                $("#btn_crearEmpleado").removeAttr("disabled");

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
