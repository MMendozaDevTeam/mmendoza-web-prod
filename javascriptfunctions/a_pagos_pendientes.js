var id_record = 0
var id_cliente = 0

$(document).ready(function () {
    checkPageAccess("cobranza")
    cargarPagosPendientes()
});

function cargarPagosPendientes() {

    var postData = new FormData();
    postData.append("method", "cargarPagosPendientes")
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
            $("#divPagosPendientes").html(data);
            
            $('#tabla_pagospendientes').DataTable({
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

function openNuevoPagoModal(myRecord,cliente) {
    id_record = myRecord
    id_cliente = cliente
    $('#myModalNuevoPagoModal').modal('show');
}

function cargarPagosDeCobro(myRecord) {
    id_record = myRecord

    var postData = new FormData();
    postData.append("method", "cargarPagosDeCobro")
    postData.append("id_record", id_record)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/pagos_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divPagosPagosDeCobro").html(data);
            $('#myModalPagosModal').modal('show');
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

function nuevoPago() {
    var monto = $("#tbx_monto").val()
    var metodo_pago = $("#ddl_metodo_pago").val()
    var referencia = $("#tbx_referencia").val()

    if (monto === "" || metodo_pago === "-") {
        $("#divMsgPago").html(showErrorLabel("Verifique los campos que son obligatorios"))
    } else {
        $("#divMsgPago").empty()
        var postData = new FormData();
        postData.append("method", "nuevoPago");
        postData.append("monto", monto);
        postData.append("metodo_pago", metodo_pago);
        postData.append("referencia", referencia);
        postData.append("id_record", id_record);
        postData.append("id_cliente", id_cliente);
        postData.append("userName", userName);
        postData.append("token", token);

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/pagos_controller.aspx",
            beforeSend: function () {
                showLoading();
                $("#btn_nuevoPago").attr({ disabled: "disabled" });
            },
            success: function (data) {
                showToaster(data, "Transacción exitosa", "success", "center")
                cargarPagosPendientes()
                $("#tbx_monto").val('')
                $("#ddl_metodo_pago").val('-')
                $("#tbx_referencia").val('')
                $('#myModalNuevoPagoModal').modal('hide');

            },
            complete: function () {
                hideLoading();
                $("#btn_nuevoPago").removeAttr("disabled");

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
}

function eliminarCobro(id_record) {
    swal({
        title: "Borrar registro",
        text: "¿Esta seguro de borrar este requerimiento de pago?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo borrarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarCobro")
            postData.append("id_record", id_record)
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
                        showToaster("Requerimiento de pago borrado del sistema", "Transacción exitosa", "success", "center")
                        cargarPagosPendientes()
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
                        $("#divPagosPagosDeCobro").html('');
                        $('#myModalPagosModal').modal('hide');
                        cargarPagosPendientes()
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