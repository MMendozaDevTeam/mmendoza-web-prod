$(document).ready(function () {
    cargarPagosPendientesCliente()    
});

function cargarPagosPendientesCliente() {
    var postData = new FormData();
    postData.append("method", "cargarPagosPendientesClienteTest")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/clientes_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divPendientes").html(data);
        },
        complete: function () {
            //hideLoading();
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