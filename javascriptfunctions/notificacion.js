var id_noticia = 0

$(document).ready(function () {
    //checkPageAccess("clientes")
    id_noticia = obtenerValorParametro('id');
    getNoticiaGeralInfo()
});

function getNoticiaGeralInfo() {

    var postData = new FormData();
    postData.append("method", "consultar_notificacion")
    postData.append("id", id_noticia)


    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        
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
            var Creacion = datos[0].Creacion;
            

            $('#menuContainer').load('../Noticias/' + id_noticia + '_' + codigoArchivo + '.html');

            $("#titulo").html(titulo);
            $("#descripcion").html(descripcion);
            $("#fecha").html(Creacion);

            if ( img_1 == null &&  img_2 == null) {
                $("#archivo_titulo").html('');
            }

            $('#archivo1').empty();
            $('#archivo2').empty();

            if (img_1 != null) {
                $('#archivo1').append("<span><a href='" + img_1 + "'target='_blank'><img src='images/descarga.png' style='width:80px;'/></a></span>");
            }
           
            if (img_2 != null) {
                $('#archivo2').append("<span><a href='" + img_2 + "'target='_blank'><img src='images/descarga.png' style='width:80px;'/></a></span>");
            }

        }

    });
}

function obtenerValorParametro(sParametroNombre) {
    var sPaginaURL = window.location.search.substring(1);
    var sURLVariables = sPaginaURL.split('&');
    for (var i = 0; i < sURLVariables.length; i++) {
        var sParametro = sURLVariables[i].split('=');
        if (sParametro[0] === sParametroNombre) {
            return sParametro[1];
        }
    }
    return null;
}

