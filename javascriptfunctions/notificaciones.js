$(document).ready(function () {
    cargarListaDeNotas()
});

function cargarListaDeNotas() {

    var postData = new FormData();
    postData.append("method", "cargarListaDeNotificaciones")

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        success: function (data) {

            $("#notificaciones").html(data);

            $('#tabla_noticias').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'copy', 'csv', 'excel', 'pdf', 'print'
                ]
            });
            $('.buttons-copy, .buttons-csv, .buttons-print, .buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

        }
    });
}
