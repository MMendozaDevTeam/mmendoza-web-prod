$(document).ready(function () {
    checkPageAccess("noticias")
    cargarListaDeNotas()
});

function cargarListaDeNotas() {

    var postData = new FormData();
    postData.append("method", "cargarListaDeNoticias")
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
            $("#divNoticiassActivos").html(data);

            $('#tabla_noticias').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'copy', 'csv', 'excel', 'pdf', 'print'
                ]
            });
            $('.buttons-copy, .buttons-csv, .buttons-print, .buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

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

function eliminarNoticia(id) {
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
            postData.append("id", id)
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
                    cargarListaDeNotas();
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
