$(document).ready(function () {
    checkPageAccess("noticias")
    //panelOpcion();
});

function crearNoticia() {

    $("#divMsg").empty()

    var titulo = $("#titulo").val();
    var descripcion = $("#descripcion").val();

    var parrafo1 = encodeURIComponent($("#summernote").summernote('code'));

    var paginaweb;
    var cliente;
    var prospecto;

    if (document.getElementById('checkbox1').checked) { paginaweb = "1"; } else { paginaweb = "0"; }
    if (document.getElementById('checkbox2').checked) { cliente = "1"; } else { cliente = "0"; }
    if (document.getElementById('checkbox3').checked) { prospecto = "1"; } else { prospecto = "0"; }

    var errMsg = "";
    $("#divMsg").html();

    var Archivo1Upload = $("#Archivo1").get(0)
    var Archivo1 = Archivo1Upload.files;
    var Archivo2Upload = $("#Archivo2").get(0)
    var Archivo2 = Archivo2Upload.files;

    var Archivo3Upload = $("#Archivo3").get(0)
    var Archivo3 = Archivo3Upload.files;

    if (paginaweb === "0" && cliente === "0" && prospecto === "0") {
        errMsg += " Favor de seleccionar una acción a tomar"
    }

    if (Archivo3.length > 0) {
        var fileName = Archivo3[0].name
        if (!validateFileimagen(fileName)) {
            errMsg += " La imagen de portada debe ser formato jpg, png o jpeg"
        }
    }

    if (Archivo1.length == 0 && Archivo2.length == 0) {

    } else {

        if (Archivo1.length > 0) {
            var fileName = Archivo1[0].name
            if (!validateFile(fileName)) {
                errMsg += " Archivo inválido"
            }
        }
        if (Archivo2.length > 0) {
            var fileName = Archivo2[0].name
            if (!validateFile(fileName)) {
                errMsg += " Archivo inválido"
            }
        }
    }

    if (titulo === "" || descripcion === "") {
        errMsg += " Verifique los campos que son obligatorios"
    }


    if (errMsg === "") {

        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "crearNoticia")
        postData.append("titulo", titulo);
        postData.append("descripcion", descripcion);
        postData.append("parrafo1", parrafo1);
        postData.append("paginaweb", paginaweb)
        postData.append("cliente", cliente)
        postData.append("prospecto", prospecto)

        if (Archivo1.length > 0) {
            postData.append(Archivo1[0].name, Archivo1[0]);
        }
        if (Archivo2.length > 0) {
            postData.append(Archivo2[0].name, Archivo2[0]);
        }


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
                showLoading();
                $("#crear_noticia").attr({ disabled: "disabled" });
            },
            success: function (data) {

                if (Archivo3.length > 0) {


                    $("#divMsg").empty()
                    var postData = new FormData();
                    postData.append("method", "crearNoticiaportada")
                    postData.append("id_record", data);
                    postData.append(Archivo3[0].name, Archivo3[0]);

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
                            location.href = 'a_noticias.aspx';
                        }

                    });

                }
                else {
                    location.href = 'a_noticias.aspx';
                }



            },
            complete: function () {

                hideLoading();
                $("#crear_noticia").removeAttr("disabled");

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
    else {
        $("#divMsg").html(showErrorLabel(errMsg))
    }
}

function validateFile(file) {
    //var allowedExtensions = /(\.pdf)$/i;
    var allowedExtensions = /(\.jpg|\.jpeg|\.pdf|\.xml|\.xlsx|\.xls|\.doc|\.docx|\.png|\.bmp)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}

function validateFileimagen(file) {
    //var allowedExtensions = /(\.pdf)$/i;
    var allowedExtensions = /(\.jpg|\.jpeg|\.png)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}

function isEmail(email) {
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    return regex.test(email);
}

function maximo(campo, limite) {
    if (campo.value.length >= limite) {
        campo.value = campo.value.substring(0, limite);
    }
}



