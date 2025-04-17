function loginUser() {
    $("#divMsg").html("");
    var usuario = $("#tbx_usuario").val()
    var password = $("#tbx_password").val()

    if (usuario === "" || password === "") {
        $("#divMsg").html("<div class='alert alert-danger'>Ingrese sus credenciales</div >")
    } else {
        var postData = new FormData();
        postData.append("method", "loginClient")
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

                    var datos = JSON.parse(data);
                    datos = datos.Table;

                    localStorage.setItem('userName', usuario)
                    localStorage.setItem('token', datos[0].token)
                    localStorage.setItem('nombre', datos[0].name)
                    localStorage.setItem('img', datos[0].img)

                    //localStorage.setItem('userName', usuario)
                    //localStorage.setItem('token', data)

                    location.href = 'c_archivos.aspx';
                }
            },
            error: function (data) {
            }
        });
    }



}

function restorePasswordRFC() {
    $("#divMsgRFC").html("");
    var rfc = $("#rfc").val()

    if (rfc === "" ) {
        $("#divMsgRFC").html("<div class='alert alert-danger'>Ingrese su RFC</div >")
    } else {

        var postData = new FormData();
        postData.append("method", "restorePasswordRFC")
        postData.append("rfc", rfc)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            success: function (data) {
                if (data === 'bad') {
                    $("#divMsgRFC").html("<div class='alert alert-danger'>Favor de ingresar un RFC válido</div >")
                } else {
                    $("#divMsgRFC").html("<div class='alert alert-success'>Su contraseña a sido enviada a su correo electrónico <a href='c_login.aspx'>Iniciar sesión</a></div >")
                }
            },
            error: function (data) {
            }
        });
    }
}