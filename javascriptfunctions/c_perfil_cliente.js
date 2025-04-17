$(document).ready(function () {
    var img = localStorage.getItem('img');
    if (img != "null") {
        document.getElementById("foto_usuario").src = img;
    }
});

function guardar_foto() {

    $("#divMsg").empty()

    var errMsg = "";
    $("#divMsg").html();

    var Archivo1Upload = $("#file_foto_usuario").get(0)
    var Archivo1 = Archivo1Upload.files;

    if (Archivo1.length == 0) {

    } else {

        if (Archivo1.length > 0) {
            var fileName = Archivo1[0].name
            if (!validateFile(fileName)) {
                errMsg += " Archivo inválido"
            }
        }
    }

    if (errMsg === "") {

        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "perfilImagen")
        postData.append("userName", userName)

        if (Archivo1.length > 0) {
            postData.append(Archivo1[0].name, Archivo1[0]);
        }


        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            success: function (data) {

                document.getElementById("foto_usuario").src = data;
                localStorage.setItem('img', data);
                document.getElementById("img1").src = data;
                document.getElementById("img2").src = data;
                document.getElementById("img3").src = data;

            }
        });
    }
    else {
        $("#divMsg").html(showErrorLabel(errMsg))
    }
}

function validateFile(file) {
    //var allowedExtensions = /(\.pdf)$/i;
    var allowedExtensions = /(\.jpg|\.jpeg|\.png|\.bmp)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}

function actualizarEmpleado() {
    var password = $("#tbx_password").val()
    var password2 = $("#tbx_password2").val()


    if ( password === "" || password2 === "" ) {
        $("#divMsg").html(showErrorLabel("Ingrese su nueva contraseña y confirmación"))
    } else if ( password != password2 ) {
        $("#divMsg").html(showErrorLabel("Las contraseñas son diferntes"))
    } else {
        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "actualizarContrasenaCliente")
        postData.append("userName", userName)
        postData.append("password", password);

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            
            success: function (data) {
                if (data === "ok") {

                    $("#tbx_password").val('');
                    $("#tbx_password2").val('');
                    showToaster("Contraseña actualizada", "Transacción exitosa", "success", "center")
                   
                } else {
                    $("#divMsg").html(data)
                }
            }
        });
    }

}


