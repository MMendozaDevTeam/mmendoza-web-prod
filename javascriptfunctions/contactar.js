$(document).ready(function () {
    cargarListaDeNotas()
});

function cargarListaDeNotas() {

    var postData = new FormData();
    postData.append("method", "cargarListaDeNoticiasDefault")

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        success: function (data) {

            $("#notificaciones").html(data);

            if (data === "") {
                $("#news").html("");
            }
        }
    });

}

function contactar() {
    $("#divMsgRFC").html("");
    var nombre = $("#name").val()
    var email = $("#email").val()
    var telefono = $("#phone").val()
    var comentario = $("#message").val()

    if (email === "" ) {
        $("#divMsg").html("<div class='alert alert-danger'>Ingrese su información</div >")
    } else {

        var postData = new FormData();
        postData.append("method", "contacto")
        postData.append("nombre", nombre)
        postData.append("email", email)
        postData.append("telefono", telefono)
        postData.append("comentario", comentario)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            success: function (data) {
                $("#divMsg").html("<div class='alert alert-success'>Su información fue enviada.</div >")

                $("#name").val('');
                $("#email").val('');
                $("#phone").val('');
                $("#message").val('');
            },
            error: function (data) {
            }
        });
    }
}