function loginUser() {
    $("#divMsg").html("");
    var usuario = $("#tbx_usuario").val()
    var password = $("#tbx_password").val()

    if (usuario === "" || password === "") {
        $("#divMsg").html("<div class='alert alert-danger'>Ingrese sus credenciales</div >")
    } else {
        var postData = new FormData();
        postData.append("method", "loginUser")
        postData.append("usuario", usuario)
        postData.append("password", password)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            success: function (data) {
                if (data === 'bad') {
                    $("#divMsg").html("<div class='alert alert-danger'>Credenciales inválidas</div >")
                } else {
                    localStorage.setItem('userName', usuario)
                    localStorage.setItem('token', data)

                    location.href = 'a_clientes.aspx';
                }
            },
            error: function (data) {
            }
        });
    }    

}

function restorePasswordUsuario() {
    $("#divMsguserName").html("");
    var rfc = $("#userName").val()

    if (rfc === "") {
        $("#divMsguserName").html("<div class='alert alert-danger'>Ingrese su usuario</div >")
    } else {

        var postData = new FormData();
        postData.append("method", "restorePasswordUsuario")
        postData.append("rfc", rfc)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            success: function (data) {
                if (data === 'bad') {
                    $("#divMsguserName").html("<div class='alert alert-danger'>Favor de ingresar un usuario válido</div >")
                } else {
                    $("#divMsguserName").html("<div class='alert alert-success'>Su contraseña a sido enviada a su correo electrónico <a href='admin.aspx'>Iniciar sesión</a></div >")
                }
            },
            error: function (data) {
            }
        });
    }
}