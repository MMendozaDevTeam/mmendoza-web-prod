var id_record = 0;


$(document).ready(function () {
    checkPageAccess("rentables")
    id_record = obtenerValorParametro('id');
    getRentableGeralInfo();
    getRentableIngresos();
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        //format: 'dd/mm/yyyy',
        todayHighlight: true,
        weekStart: 1
    });
    //setFechasDDL()
    //getArchivos()
});

function limpiarTablas() {
    $("#divEgresos").html('');
    $("#divRentasPendientes").html('');
    $("#divRentas").html('');
    $("#divIngresos").html('');

    var objeto = document.getElementById("divtotalingreso");
    objeto.style.backgroundColor = "#ffffff";

    objeto = document.getElementById("divtotalegreso");
    objeto.style.backgroundColor = "#ffffff";

    objeto = document.getElementById("divtotalporcobrar");
    objeto.style.backgroundColor = "#ffffff";

    objeto = document.getElementById("divtotalvencido");
    objeto.style.backgroundColor = "#ffffff";

}

function getRentableGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getRentableInfo")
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

            $("#lbl_nombre").html(datos[0].nombre);
            $("#lbl_descripcion").html(datos[0].descripcion);
            $("#lbl_clasificacion").html(datos[0].clasificacion);

            $("#totalIngreso").html(datos[0].ingreso);
            $("#totalEgreso").html(datos[0].egreso);
            $("#totalPorCobrar").html(datos[0].pendiente);
            $("#totalVencido").html(datos[0].vencido);
            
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

function getRentableIngresos() {
    limpiarTablas();
    var objeto = document.getElementById("divtotalingreso");
    objeto.style.backgroundColor = "#DDE6FD";

    var postData = new FormData();
    postData.append("method", "getRentableIngresos")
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
            $("#divIngresos").html(data);

            $('#tabla_rentables_ingresos').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'copy', 'csv', 'excel', 'pdf', 'print'
                ]
            });
            $('.buttons-copy, .buttons-csv, .buttons-print, .buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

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

function getRentableEgresos() {
    limpiarTablas();
    var objeto = document.getElementById("divtotalegreso");
    objeto.style.backgroundColor = "#DDE6FD";

    var postData = new FormData();
    postData.append("method", "getRentableEgresos")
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
            $("#divEgresos").html(data);

            $('#tabla_rentables_egresos').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'copy', 'csv', 'excel', 'pdf', 'print'
                ]
            });
            $('.buttons-copy, .buttons-csv, .buttons-print, .buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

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

function eliminarEgresoRentable(id) {
    swal({
        title: "Borrar archivo",
        text: "¿Esta seguro que desea borrar el registro?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo borrarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "borrarEgresoRentable")
            postData.append("id_record", id)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/alquiler_controller.aspx",
                success: function (data) {
                    showToaster("¡Registro borrado!", "Transacción exitosa", "success", "center")
                    getRentableEgresos()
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

function getRentableRentasPendientes() {
    limpiarTablas();
    var objeto = document.getElementById("divtotalvencido");
    objeto.style.backgroundColor = "#DDE6FD";

    var postData = new FormData();
    postData.append("method", "getRentableRentasPendientes")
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
            showLoading();
        },
        success: function (data) {
            $("#divRentasPendientes").html(data);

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

function getRentableRentasPorCobrar() {
    limpiarTablas();
    var objeto = document.getElementById("divtotalporcobrar");
    objeto.style.backgroundColor = "#DDE6FD";

    var postData = new FormData();
    postData.append("method", "getRentableRentasPorCobrar")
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
            showLoading();
        },
        success: function (data) {
            $("#divRentas").html(data);

            $('#tabla_rentasporcobrar').DataTable({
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

///////////////////////////////////////////////////////////


function openNuevoEgresoModal() {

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


    if (concepto === "" || fecha === "" || monto === "") {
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

                    getRentableEgresos();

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

///////////////////////////////////////////////////////////

function setFechasDDL() {
    var today = new Date();
    today.setDate(1);
    var date = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear()
    var anio = today.getFullYear()
    var mes = parseMonth(today.getMonth() + 1)
    
    $('#ddl_fecha').append($('<option>', {
        value: date,
        text: mes + ' - ' + anio.toString()
    }));
    
    for (var i = 3; i > 0; i--) {
        today.setMonth(today.getMonth() - 1);
        var date = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear()
        var anio = today.getFullYear()
        var mes = parseMonth(today.getMonth() + 1)
        $('#ddl_fecha').append($('<option>', {
            value: date,
            text: mes + ' - ' + anio.toString()
        }));
    }
}


