var id_cliente = 0

$(document).ready(function () {
    checkPageAccess("cobranza")
    id_cliente = obtenerValorParametro('id');
    getClienteGeralInfo()  
    cargarPagosPendientesCliente()
    cargarHistorialDePagosCliente()
});

function cargarPagosPendientesCliente() {
    var postData = new FormData();
    postData.append("method", "cargarPagosPendientesCliente")
    postData.append("id_cliente", id_cliente)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/pagos_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            $("#divPendientes").html(data);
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

function cargarHistorialDePagosCliente() {
    var postData = new FormData();
    postData.append("method", "cargarHistorialDePagosCliente")
    postData.append("id_cliente", id_cliente)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/pagos_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            $("#divHistorial").html(data);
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

function getClienteGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getClienteGeralInfo")
    postData.append("id_user", id_cliente)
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

            $("#lbl_nombre").html(datos[0].name);
            $("#lbl_rfc").html(datos[0].rfc);
            $("#lbl_email1").html(datos[0].email1);
            $("#lbl_email2").html(datos[0].email2);
            $("#lbl_email3").html(datos[0].email3);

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

function eliminarPago(id_record, id_cobro) {
    swal({
        title: "Borrar registro",
        text: "¿Esta seguro de borrar este pago?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo borrarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarPago")
            postData.append("id_record", id_record)
            postData.append("id_cobro", id_cobro)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/pagos_controller.aspx",
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Pago borrado del sistema", "Transacción exitosa", "success", "center")
                        cargarPagosPendientesCliente()
                        cargarHistorialDePagosCliente()
                    } else {
                        showToaster(data, 'Error', 'error', 'full')
                    }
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
