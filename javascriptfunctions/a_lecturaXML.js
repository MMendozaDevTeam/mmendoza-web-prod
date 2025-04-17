$(document).ready(function () {
    checkPageAccess("xml")
});

function leerXML() {

    $("#divMsg").empty()
    $("#divMsg_ADenegado").empty()
    
    var errMsg = "";
    $("#divMsg").html();
    $("#divMsg_ADenegado").html();

    var Archivo1Upload = $("#Archivo1").get(0)
    var Archivo1 = Archivo1Upload.files;

    var totalArchivos = 0;
    var totalArchivosNombres = "";


    if (Archivo1.length == 0) {

    } else {

        if (Archivo1.length > 0) {

            for (x = 0; x < Archivo1.length; x++) {


                var allowedExtensions = /(\.xml)$/i;

                if (!allowedExtensions.exec(Archivo1[x].name)) {
                    errMsg = "Archivos inválido"
                    totalArchivosNombres += Archivo1[x].name + "<br/>"
                }
                else {
                    totalArchivos = +1;
                }

            }

        }

        if ( totalArchivos > 0) {

            if (errMsg != "") {
                $("#divMsg").html(showErrorLabel("Los archivos que no tengan la extensión XML se descartarán. <br/>Los archivos que se descartarán son los siguientes: <br/>" + totalArchivosNombres ))
                //showToaster("Los archivos que no tengan la extensión XML se descartarán.", "Transacción en proceso", "success", "center")
            }

            
            var postData = new FormData();
            postData.append("method", "subirArchivoXML")
            postData.append("userName", userName)
            postData.append("token", token)
          

            if (Archivo1.length > 0) {
                for (var i = 0; i < Archivo1.length; i++)
                    postData.append(Archivo1[i].name, Archivo1[i]);;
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
                    $("#leer_xml").attr({ disabled: "disabled" });
                },
                success: function (data) {

                    if (data != 'ok') {

                        $("#divMsg_ADenegado").html(showErrorLabel("Los archivos XML que se descartaron son los siguientes: <br/>" + data))
                        
                    }

                    document.getElementById("Archivo1").value = "";
                    showToaster("", "Transacción exitosa", "success", "center")


                },
                complete: function () {

                    hideLoading();
                    $("#leer_xml").removeAttr("disabled");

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
            //showToaster('Archivos inválidos, el sistema solo lee archivos con extensión XML', 'Error', 'error', 'full')
            $("#divMsg").html(showErrorLabel(errMsg))
        }
    }

    function validateFile(file) {
        //var allowedExtensions = /(\.pdf)$/i;
        var allowedExtensions = /(\.xml)$/i;
        if (!allowedExtensions.exec(file)) {
            return false;
        } else {
            return true;
        }
    }


    function maximo(campo, limite) {
        if (campo.value.length >= limite) {
            campo.value = campo.value.substring(0, limite);
        }
    }
}


