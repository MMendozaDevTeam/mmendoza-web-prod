var id_cliente = 0;

$(document).ready(function () {
    checkPageAccess("cobranza")
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        //format: 'dd/mm/yyyy',
        todayHighlight: true,
        weekStart: 1
    });

    $('#tbx_cliente').autocomplete({
        serviceUrl: '/controllers/WebService.asmx/autoCompleteClientes',
        minLength: 2,
        onSelect: function (suggestions) {
            id_cliente = suggestions.data;
            getSaldoAfavor()
        }
    });
});

function generarReportePagosRealizados() {
    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()
    
    if (fecha_desde != "" && fecha_hasta === "") {
        $("#divReportePagosRealizadosTable").html(showErrorLabel("debe ingresar las dos fechas"))
    } else if (fecha_hasta != "" && fecha_desde === "") {
        $("#divReportePagosRealizadosTable").html(showErrorLabel("debe ingresar las dos fechas"))
    } else {
        var postData = new FormData();
        postData.append("method", "generarReportePagosRealizados")
        postData.append("fecha_desde", fecha_desde)
        postData.append("fecha_hasta", fecha_hasta)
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
                $("#divReportePagosRealizadosTable").html(data);
                $('#tabla_pagos').DataTable({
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
}
