var id_product = 0
var id_periodo = 0
var nombre_orig = ''
var disponible = '1'

$(document).ready(function () {
    checkPageAccess("rentables")
    id_product = obtenerValorParametro('id');
    $('.datepicker').datepicker({
        autoclose: true,
        calendarWeeks: true,
        //format: 'dd/mm/yyyy',
        todayHighlight: true,
        weekStart: 1
    });

    getRentableGeralInfo()
    getInfoArrendamiento()
});

function getRentableGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getRentableGeralInfo")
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
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#tbx_nombre").val(datos[0].nombre);
            nombre_orig = datos[0].nombre
            $("#tbx_descripcion").val(datos[0].descripcion);
            $("#ddl_clasificacion").val(datos[0].clasificacion);            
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

function getInfoArrendamiento() {
    var postData = new FormData();
    postData.append("method", "getInfoArrendamiento")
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
            if (data === "no") {
                $("#tbx_arrendatario").val("");
                $("#tbx_tel_arrendatario").val("");
                $("#tbx_monto_renta").val("");
                $("#ddl_dia_corte").val("-");
                
                id_periodo = 0
                disponible = '1'
                $("#btn_desactivarPeriodoRenta").hide()
                $("#btn_actualizarRegistroRenta").hide()
                $("#btn_addPeriodoRenta").show()
            } else {
                var datos = JSON.parse(data);
                datos = datos.Table;

                id_periodo = datos[0].id
                $("#tbx_arrendatario").val(datos[0].arrendatario);
                $("#tbx_tel_arrendatario").val(datos[0].tel_arrendatario);
                $("#tbx_monto_renta").val(datos[0].monto_renta);
                $("#ddl_dia_corte").val(datos[0].dia_corte);
                $("#tbx_fecha_inicio").val(datos[0].fecha_inicio); 

                disponible = '0'
                $("#btn_desactivarPeriodoRenta").show()
                $("#btn_actualizarRegistroRenta").show()
                $("#btn_addPeriodoRenta").hide()
            }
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

function actualizarRentable() {
    var nombre = $("#tbx_nombre").val()
    var descripcion = $("#tbx_descripcion").val()
    var clasificacion = $("#ddl_clasificacion").val()
    
    if (nombre === "" || descripcion === "" || clasificacion === "-") {
        $("#divMsg").html(showErrorLabel("Todos los campos son obligatorios"))
    } else {
        $("#divMsg").empty()

        var postData = new FormData();
        postData.append("method", "actualizarRentable")
        postData.append("descripcion", descripcion);
        postData.append("clasificacion", clasificacion);
        postData.append("id_product", id_product)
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
                $("#btn_actualizarRentable").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Producto actualizado", "Transacción exitosa", "success", "center")
                } else {
                    $("#divMsg").html(data)
                }
            },
            complete: function () {
                hideLoading();
                $("#btn_actualizarRentable").removeAttr("disabled");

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

        if (nombre != nombre_orig) {
            var postData = new FormData();
            postData.append("method", "actualizarNombreRentable")
            postData.append("nombre", nombre);
            postData.append("id_product", id_product)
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
                    $("#btn_actualizarRentable").attr({ disabled: "disabled" });
                },
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Nombre de producto actualizado", "Transacción exitosa", "success", "center")
                    } else {
                        $("#divMsg").html(data)
                    }
                },
                complete: function () {
                    hideLoading();
                    $("#btn_actualizarRentable").removeAttr("disabled");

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
}

function addPeriodoRenta() {
    $("#divMsgAddPeriodoDeRenta").html("")
    var arrendatario = $("#tbx_arrendatario").val()
    var tel_arrendatario = $("#tbx_tel_arrendatario").val()
    var monto_renta = $("#tbx_monto_renta").val()
    //var fecha_inicio = $("#tbx_fecha_inicio").val()
    var dia_corte = $("#ddl_dia_corte").val()

    if (arrendatario === "" || monto_renta === "" || dia_corte === "-") {
        $("#divMsgAddPeriodoDeRenta").html(showErrorLabel("Todos los campos son obligatorios"))
    } else {
        var postData = new FormData();
        postData.append("method", "addPeriodoRenta")
        postData.append("id_product", id_product)
        postData.append("arrendatario", arrendatario)
        postData.append("tel_arrendatario", tel_arrendatario)
        postData.append("monto_renta", monto_renta)
        //postData.append("fecha_inicio", fecha_inicio)
        postData.append("dia_corte", dia_corte)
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
                $("#btn_addPeriodoRenta").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Periodo de renta agregado", "Transacción exitosa", "success", "center")
                    getInfoArrendamiento()
                } else {
                    $("#divMsgAddPeriodoDeRenta").html(data)
                }
            },
            complete: function () {
                hideLoading();
                $("#btn_addPeriodoRenta").removeAttr("disabled");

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

function eliminarPeriodoRenta() {
    swal({
        title: "Desactivar periodo de renta",
        text: "¿Esta seguro de desactivar el periodo actual?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Desactivarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar",
        closeOnConfirm: true,
        closeOnCancel: true
    }, function (isConfirm) {
        if (isConfirm) {
            var postData = new FormData();
            postData.append("method", "eliminarPeriodoRenta")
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
                    showToaster("Periodo eliminado exitosamente", "Transacción exitosa", "success", "center")
                    getInfoArrendamiento()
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

function cleanInputs() {
    $("#tbx_arrendatario").val("")
    $("#tbx_tel_arrendatario").val("")
    $("#tbx_monto_renta").val("")
    $("#tbx_fecha_inicio").val("")
    $("#tbx_cantidad_pagos").val("")    
}

function actualizarRegistroRenta() {
    var dia_corte = $("#ddl_dia_corte").val()
    var tel_arrendatario = $("#tbx_tel_arrendatario").val()
    var monto_renta = $("#tbx_monto_renta").val()

    if (dia_corte === "-" || monto_renta === "") {
        showToaster("Dia de corte y monto de renta son obligatorios", "Error", "warning", "center")
    } else {
        var postData = new FormData();
        postData.append("method", "actualizarRegistroRenta")
        postData.append("id_product", id_product)
        postData.append("dia_corte", dia_corte)
        postData.append("tel_arrendatario", tel_arrendatario)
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
            },
            success: function (data) {
                showToaster("informacion actualizada", "Transacción exitosa", "success", "center")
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

