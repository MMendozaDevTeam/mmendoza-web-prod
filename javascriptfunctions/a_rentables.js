var id_record = 0;
var id_periodo = 0;

$(document).ready(function () {
    checkPageAccess("rentables")
    cargarListaDeRentablesActivos()
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        //format: 'dd/mm/yyyy',
        todayHighlight: true,
        weekStart: 1
    });
});

function cargarListaDeRentablesActivos() {

    var postData = new FormData();
    postData.append("method", "cargarListaDeRentablesActivos")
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
            $("#divRentablesActivos").html(data);  
            $('#tabla_rentables').DataTable({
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

function eliminarRentable(id_product) {
    swal({
        title: "Desactivar producto",
        text: "¿Esta seguro de desactivar este producto y sus posibles rentas pendientes?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Desactivarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarRentable")
            postData.append("id_product", id_product)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/alquiler_controller.aspx",
                success: function (data) {
                    showToaster("Producto desactivado del sistema", "Transacción exitosa", "success", "center")
                    cargarListaDeRentablesActivos()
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

function agregarPagoModal(myRecord, myRecord2) {
    id_record = myRecord
    id_periodo = myRecord2
    $('#myModalNuevoPagoModal').modal('show');    
}

function openNuevoEgresoModal(myRecord) {
    id_record = myRecord

    $("#tbx_concepto").val("")
    $("#txb_fecha").val("")
    $("#tbx_monto").val("")
    $("#tbx_comentario").val("")

    $('#myModalNuevoEgresoModal').modal('show');
}

function nuevoEgreso() {

    var concepto = $("#tbx_concepto").val()
    var fecha = $("#txb_fecha").val()
    var monto = $("#tbx_monto").val()
    var comentario = $("#tbx_comentario").val()


    if (concepto === "" || fecha === "" || monto === "")  {
        $("#divMsgEgreso").html(showErrorLabel("Verifique los campos que son obligatorios"))
    
    } else {
        $("#divMsgEgreso").empty()
        var postData = new FormData();
        postData.append("method", "rentables_agregar_egreso")
        postData.append("concepto", concepto);
        postData.append("fecha", fecha);
        postData.append("monto", monto);
        postData.append("comentario", comentario); 
        postData.append("id_record", id_record);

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
                $("#btn_nuevoEgreso").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                     $("#tbx_concepto").val("")
                    $("#txb_fecha").val("")
                    $("#tbx_monto").val("")
                    $("#tbx_comentario").val("")
                    $('#myModalNuevoEgresoModal').modal('hide');
                } else {
                    $("#divMsgEgreso").html(data)
                }

            },
            complete: function () {
                hideLoading();
                $("#btn_nuevoEgreso").removeAttr("disabled");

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

function nuevoPagoDeRentable() {
    var fecha_inicio = $("#txb_fecha_inicio").val()
    var monto_pago = $("#tbx_monto_pago").val()
    var metodo_pago = $("#ddl_metodo_pago").val()
    var referencia = $("#tbx_referencia_pago").val()
    var notas = $("#tbx_notas_pago").val()

    if (monto_pago === "" || metodo_pago === "-" || fecha_inicio === "") {
        $("#divMsgPago").html(showErrorLabel("Verifique los campos que son obligatorios"))
    } else {
        $("#divMsgPago").empty()
        var postData = new FormData();
        postData.append("method", "nuevoPagoDeRentable");
        postData.append("id_product", id_record);
        postData.append("id_periodo", id_periodo);
        postData.append("monto_pago", monto_pago);
        postData.append("metodo_pago", metodo_pago);
        postData.append("referencia", referencia);
        postData.append("notas", notas);
        postData.append("fecha_inicio", fecha_inicio);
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
                    showToaster(data, "Transacción exitosa", "success", "center")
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