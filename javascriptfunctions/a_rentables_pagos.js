$(document).ready(function () {
    checkPageAccess("rentables")
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        //format: 'dd/mm/yyyy',
        todayHighlight: true,
        weekStart: 1
    });

    populateProductsDDL()    
});

function populateProductsDDL() {
    var postData = new FormData();
    postData.append("method", "populateProductsDDL")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/alquiler_controller.aspx",
        success: function (data) {
            var data = JSON.parse(data).Table;
            $.each(data, function (key, value) {
                $('#ddl_productos').append('<option value="' + value.id + '">' + value.nombre + '</option>');
            });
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


function generarReportePagosRentas() {
    var fecha_desde = $("#tbx_fecha_desde").val()
    var fecha_hasta = $("#tbx_fecha_hasta").val()
    var clasificacion = $("#ddl_clasificacion").val()
    var id_product = $("#ddl_productos").val()

    if (fecha_desde != "" && fecha_hasta === "") {
        $("#divReportePagosRentasTable").html(showErrorLabel("debe ingresar las dos fechas"))
    } else if (fecha_hasta != "" && fecha_desde === "") {
        $("#divReportePagosRentasTable").html(showErrorLabel("debe ingresar las dos fechas"))
    } else {
        var postData = new FormData();
        postData.append("method", "generarReportePagosRentas")
        postData.append("fecha_desde", fecha_desde)
        postData.append("fecha_hasta", fecha_hasta)
        postData.append("clasificacion", clasificacion)
        postData.append("id_product", id_product)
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
                $("#divReportePagosRentasTable").html(data);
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
