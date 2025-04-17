var id_cliente = 0

$(document).ready(function () {
    checkPageAccess("banco_mmendoza")
    getClientesBancoMmendoza()
});

function openNuevoDepositoModal(record) {
    id_cliente = record
    $("#myModalNuevoDepositoModal").modal("toggle")
};

function openNuevoRetiroModal(record) {
    id_cliente = record
    $("#myModalNuevoRetiroModal").modal("toggle")
}

function nuevoDeposito() {
    var monto = $("#tbx_deposito_monto").val()
    var metodo_pago = $("#ddl_metodo_pago").val()
    var referencia = $("#tbx_referencia").val()

    if (monto === "" || metodo_pago === "-" || isNaN(monto)) {
        $("#divMsgPago").html(showErrorLabel("El monto y metodo de pago son obligatorios"))
    } else {
        $("#divMsgPago").empty()
        var postData = new FormData();
        postData.append("method", "nuevoDeposito");
        postData.append("monto", monto);
        postData.append("metodo_pago", metodo_pago);
        postData.append("referencia", referencia);
        postData.append("id_cliente", id_cliente);
        postData.append("userName", userName);
        postData.append("token", token);

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/banco_controller.aspx",
            beforeSend: function () {
                showLoading();
                $("#btn_nuevoDeposito").attr({ disabled: "disabled" });
            },
            success: function (data) {
                showToaster(data, "Transacción exitosa", "success", "center")
                $("#tbx_deposito_monto").val('')
                $("#ddl_metodo_pago").val('-')
                $("#tbx_referencia").val('')
                $('#myModalNuevoDepositoModal').modal('hide');
                getClientesBancoMmendoza()
            },
            complete: function () {
                hideLoading();
                $("#btn_nuevoDeposito").removeAttr("disabled");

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

function nuevoRetiro() {
    var monto = $("#tbx_retiro_monto").val()
    var referencia = $("#tbx_retiro_referencia").val()

    if (monto === "" || isNaN(monto)) {
        $("#divMsgRetiro").html(showErrorLabel("El monto de retiro es obligatorio"))
    } else {
        $("#divMsgRetiro").empty()
        var postData = new FormData();
        postData.append("method", "nuevoRetiro");
        postData.append("monto", monto);
        postData.append("id_cliente", id_cliente); 
        postData.append("referencia", referencia);
        postData.append("userName", userName);
        postData.append("token", token);

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/banco_controller.aspx",
            beforeSend: function () {
                showLoading();
                $("#btn_nuevoRetiro").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Registro de retiro guardado con exito", "Transacción exitosa", "success", "center")
                    $("#tbx_retiro_monto").val('')
                    $('#myModalNuevoRetiroModal').modal('hide');
                    getClientesBancoMmendoza()
                } else {
                    $("#divMsgRetiro").html(showErrorLabel(data))
                }
                
            },
            complete: function () {
                hideLoading();
                $("#btn_nuevoRetiro").removeAttr("disabled");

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

function getMovimientosCliente(id_cliente) {
    $("#myModalMovimientosModal").modal("toggle")
    $("#divMovimientos").html("");

    var postData = new FormData();
    postData.append("method", "getMovimientosCliente")
    postData.append("id_cliente", id_cliente)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/banco_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {

            $("#divMovimientos").html(data);

            $('#tabla_divMovimientos_banco_mmendoza').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
                , order: [[0, 'desc']]
            });
            $('.buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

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

function crearClienteBancoMmendoza() {
    var name = $("#tbx_name").val()
    var user_name = $("#tbx_username").val()
    var password = $("#tbx_password").val()
    var password2 = $("#tbx_password2").val()
    var monto = $("#tbx_monto").val()

    if (name === '' || user_name === '' || password === '' || password2 === '' || monto === '' || isNaN(monto)) {
        $("#divMsg").html(showErrorLabel("Todos los campos son obligatorios y el monto es numerico o '0'"))
    } else if (password != password2) {
        $("#divMsg").html(showErrorLabel("Las contraseñas no coinciden entre si"))
    } else {
        $("#divMsg").html("")

        var postData = new FormData();
        postData.append("method", "crearClienteBancoMmendoza")
        postData.append("name", name)
        postData.append("user_name", user_name)
        postData.append("password", password)
        postData.append("monto", monto)
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/banco_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Cliente creado con exito", "Transacción exitosa", "success", "center")
                    cleanFieldsModal()
                    $("#myModalNuevoCliente").modal("hide");
                    $("#divClientesActivos").html(data);
                    getClientesBancoMmendoza()
                } else {
                    $("#divMsg").html(showErrorLabel(data))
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

}

function cleanFieldsModal() {
    $("#tbx_name").val('')
    $("#tbx_username").val('')
    $("#tbx_password").val('')
    $("#tbx_password2").val('')
    $("#tbx_monto").val('')
}

function getClientesBancoMmendoza() {
    var postData = new FormData();
    postData.append("method", "getClientesBancoMmendoza")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/banco_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            
            $("#divClientesActivos").html(data);

            $('#tabla_clientes_banco_mmendoza').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
                
            });
            $('.buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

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

function eliminarClienteBancoMmendoza(id_cliente, saldo) {
    var mySaldo = parseFloat(saldo)
    if (mySaldo === parseFloat(0)) {
        swal({
        title: "Desactivar cliente",
        text: "¿Esta seguro de desactivar este cliente?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Desactivarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarClienteBancoMmendoza")
            postData.append("id_cliente", id_cliente)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/banco_controller.aspx",
                success: function (data) {
                    showToaster("Cliente desactivado del sistema", "Transacción exitosa", "success", "center")
                    getClientesBancoMmendoza()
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
    } else {
        showToaster('Solo se pueden borrar clientes con cuenta en $0.00', 'Error', 'error', 'center')
    
    }
    

}

