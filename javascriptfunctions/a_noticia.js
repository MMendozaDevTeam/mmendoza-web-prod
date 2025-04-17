var id_noticia = 0

$(document).ready(function () {
    //checkPageAccess("clientes")
    id_noticia = obtenerValorParametro('id');
    getNoticiaGeralInfo()
});

function getNoticiaGeralInfo() {

    var postData = new FormData();
    postData.append("method", "getNoticiaGeralInfo")
    postData.append("id", id_noticia)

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

            var titulo = datos[0].titulo;
            var descripcion = datos[0].descripcion;
            var img_principal = datos[0].img_principal;
            var opcion = datos[0].opcion;
            var parrafo1 = datos[0].parrafo1;
            var parrafo2 = datos[0].parrafo2;
            var parrafo3 = datos[0].parrafo3;
            var parrafo4 = datos[0].parrafo4;
            var img_1 = datos[0].img_1;
            var img_2 = datos[0].img_2;
            var publicar_web = datos[0].publicar_web;
            var enviar_cliente = datos[0].enviar_cliente;
            var enviar_prospecto = datos[0].enviar_prospecto;
            var codigoArchivo = datos[0].codigoArchivo;

            $('#menuContainer').load('./Noticias/' + id_noticia + '_' + codigoArchivo + '.html');

            $("#titulo").val(titulo);
            $("#descripcion").val(descripcion);

            if (publicar_web === true) { checkbox1.checked = true; } else { checkbox1.checked = false; }
            if (enviar_cliente === true) { checkbox2.checked = true; } else { checkbox2.checked = false; }
            if (enviar_prospecto === true) { checkbox3.checked = true; } else { checkbox3.checked = false; }


            if (img_1 == null && img_2 == null) {
                $("#archivo_titulo").html('');
            }

            $('#archivo1').empty();
            $('#archivo2').empty();

            if (img_1 != null) {
                $('#archivo1').append("<span><a href='" + img_1 + "'target='_blank'><img src='img/descarga.png' style='width:80px;'/></a></span>");
            }

            if (img_2 != null) {
                $('#archivo2').append("<span><a href='" + img_2 + "'target='_blank'><img src='img/descarga.png' style='width:80px;'/></a></span>");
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

function eliminarNoticia() {

    id_noticia = obtenerValorParametro('id');

    swal({
        title: "Eliminar notificación",
        text: "¿Esta seguro de eliminar la notificación",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo eliminarla",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarNotificacion")
            postData.append("id", id_noticia)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                success: function (data) {
                    showToaster("La notificación fue eliminada", "Transacción exitosa", "success", "center")
                    location.href = 'a_noticias.aspx';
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
    });

}

