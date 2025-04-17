var id_record = 0

$(document).ready(function () {
    checkPageAccess("cobranza")
    cargarRentasConPagosPendientes() 
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        //format: 'dd/mm/yyyy',
        todayHighlight: true,
        weekStart: 1
    });

    $(".datepicker").datepicker("setDate", new Date());
});

function generarRentasPendientes() {
    var fecha_rentas = $("#tbx_fecha_rentas").val()
    var postData = new FormData();
    postData.append("method", "generarRentasPendientes")
    postData.append("fecha_rentas", fecha_rentas)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/alquiler_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            showToaster("Rentas pendientes generadas con exito", "Transacción exitosa", "success", "center")
            cargarRentasConPagosPendientes()
            $('#generarRentasPendientesModal').modal('hide');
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

function cargarRentasConPagosPendientes() {

    var postData = new FormData();
    postData.append("method", "cargarRentasConPagosPendientes")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/alquiler_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            $("#divRentasPagosPendientes").html(data);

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

function openNuevoPagoDeRentaModal(myRecord) {
    id_record = myRecord
    $('#myModalNuevoPagoModal').modal('show');
}

function nuevoPagoDeRenta() {
    var monto_pago = $("#tbx_monto").val()
    var metodo_pago = $("#ddl_metodo_pago").val()
    var referencia = $("#tbx_referencia").val()
    var notas = $("#tbx_notas").val()
    
    if (monto_pago === "" || metodo_pago === "-") {
        $("#divMsgPago").html(showErrorLabel("Verifique los campos que son obligatorios"))
    } else {
        $("#divMsgPago").empty()
        var postData = new FormData();
        postData.append("method", "nuevoPagoDeRenta");
        postData.append("id_record", id_record);
        postData.append("monto_pago", monto_pago);
        postData.append("metodo_pago", metodo_pago);
        postData.append("referencia", referencia);
        postData.append("notas", notas);
        postData.append("userName", userName);
        postData.append("token", token);

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/alquiler_controller.aspx",
            beforeSend: function () {
                showLoading();
                $("#btn_nuevoPago").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Pago guardado con exito", "Transacción exitosa", "success", "center")
                    cargarRentasConPagosPendientes()
                    $("#tbx_monto").val('')
                    $("#tbx_notas").val('')
                    $("#ddl_metodo_pago").val('-')
                    $("#tbx_referencia").val('')
                    $('#myModalNuevoPagoModal').modal('hide');
                } else {
                    $("#divMsgPago").html(data)
                }           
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

function cargarPagosDeRenta(myRecord) {
    id_record = myRecord

    var postData = new FormData();
    postData.append("method", "cargarPagosDeRenta")
    postData.append("id_record", id_record)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/alquiler_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divPagosDeRenta").html(data);
            $('#myModalPagosDeRentaModal').modal('show');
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

function eliminarRenta(id_record) {
    swal({
        title: "Borrar registro",
        text: "¿Esta seguro de borrar este registro de renta?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo borrarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarRenta")
            postData.append("id_record", id_record)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/alquiler_controller.aspx",
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Requerimiento de pago borrado del sistema", "Transacción exitosa", "success", "center")
                        cargarRentasConPagosPendientes()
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

function eliminarPagoDeRenta(id_pago, id_renta) {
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
            postData.append("method", "eliminarPagoDeRenta")
            postData.append("id_pago", id_pago)
            postData.append("id_record", id_renta)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/alquiler_controller.aspx",
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Pago borrado del sistema", "Transacción exitosa", "success", "center")
                        $("#divPagosDeRenta").html('');
                        $('#myModalPagosDeRentaModal').modal('hide');
                        cargarRentasConPagosPendientes()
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

function cargarDatosDeRenta(myRecord) {
    id_record = myRecord

    var postData = new FormData();
    postData.append("method", "cargarDatosDeRenta")
    postData.append("id_record", id_record)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/alquiler_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            var datos = JSON.parse(data);
            datos = datos.Table;
            $("#tbx_editar_monto_renta").val(datos[0].monto_original);
            $('#myModalDatosRentaModal').modal('show');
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

function editarRenta() {
    $("#divMsgEditarRenta").html("")
    var monto_renta = $("#tbx_editar_monto_renta").val()
    
    if (monto_renta === "") {
        $("#divMsgEditarRenta").html(showErrorLabel("Todos los campos son obligatorios"))
    } else {
        var postData = new FormData();
        postData.append("method", "editarRenta")
        postData.append("id_record", id_record)
        postData.append("monto_renta", monto_renta)
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/alquiler_controller.aspx",
            beforeSend: function () {
                showLoading(); 
                $("#btn_editarRenta").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Registro actualizado", "Transacción exitosa", "success", "center")
                    $("#tbx_editar_monto_renta").val('')
                    $("#divMsgEditarRenta").html("")
                    $("#myModalDatosRentaModal").modal("hide")
                    cargarRentasConPagosPendientes()
                } else {
                    $("#divMsgEditarRenta").html(data)
                }
            },
            complete: function () {
                hideLoading();
                $("#btn_editarRenta").removeAttr("disabled");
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