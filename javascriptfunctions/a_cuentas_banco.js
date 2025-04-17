$(document).ready(function () {
    checkPageAccess("cuentas_banco")
    getClientesConCuentasBanco()
});

function getClientesConCuentasBanco() {
    var postData = new FormData();
    postData.append("method", "getClientesConCuentasBanco")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/cuentas_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            $("#div_clentes_cuentas").html(data)
            $('#tabla_clientes').DataTable()
        },
        complete: function () {
            hideLoading();
        },
        error: function (data) {
            if (data.status === 401) {
                logoutCliente();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });
}

