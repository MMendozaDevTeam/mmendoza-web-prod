var id_user = 0
var origPerfil = ''

$(document).ready(function () {
    checkPageAccess("usuarios")
    id_user = obtenerValorParametro('id');

    getEmpleadoGeralInfo()
    getEmpleadoPageAcceses()
    getEmpleadoFunctionAcceses()
});

function getEmpleadoGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getEmpleadoGeralInfo")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#tbx_email").attr('autocomplete', 'disabled'); 
            $("#tbx_password").attr('autocomplete', 'disabled');

            $("#tbx_nombre").val(datos[0].name);
            $("#tbx_apellido_p").val(datos[0].flastname);
            $("#tbx_apellido_m").val(datos[0].slastname);
            $("#tbx_usuario").val(datos[0].username);
            $("#tbx_puesto").val(datos[0].puesto);
            $("#ddl_perfil").val(datos[0].perfil);
            origPerfil = datos[0].perfil
            $("#tbx_email").val('');
            $("#tbx_email").val(datos[0].email);

            $("#tbx_password").val('');
            $("#tbx_password").val('');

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

function getEmpleadoPageAcceses() {
    var postData = new FormData();
    postData.append("method", "getEmpleadoPageAcceses")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divTablaDePaginas").html(data)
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

function getEmpleadoFunctionAcceses() {
    var postData = new FormData();
    postData.append("method", "getEmpleadoFunctionAcceses")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divTablaDeFunciones").html(data)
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

function eliminarAccesoAPagina(id_record) {
    swal({
        title: "Eliminar acceso a página",
        text: "¿Esta seguro de eliminar este acceso?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Eliminarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar",
        closeOnConfirm: true,
        closeOnCancel: true
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarAccesoAPagina")
            postData.append("id_user", id_user)
            postData.append("id_record", id_record)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                success: function (data) {
                    showToaster("Acceso eliminado exitosamente", "Transacción exitosa", "success", "center")
                    getEmpleadoPageAcceses()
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

function eliminarAccesoAFuncion(id_record) {
    swal({
        title: "Eliminar acceso a función",
        text: "¿Esta seguro de eliminar este acceso?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Eliminarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar",
        closeOnConfirm: true,
        closeOnCancel: true
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarAccesoAFuncion")
            postData.append("id_user", id_user)
            postData.append("id_record", id_record)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                success: function (data) {
                    showToaster("Acceso eliminado exitosamente", "Transacción exitosa", "success", "center")
                    getEmpleadoFunctionAcceses()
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

function cargarEmpleadoNoAccessPages() {
    var postData = new FormData();
    postData.append("method", "cargarEmpleadoNoAccessPages")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",

        success: function (data) {
            $('#divPaginas').empty();
            $('#divPaginas').append(data);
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

function cargarEmpleadoNoAccessFunctions() {
    var postData = new FormData();
    postData.append("method", "cargarEmpleadoNoAccessFunctions")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",

        success: function (data) {
            $('#divFunciones').empty();
            $('#divFunciones').append(data);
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

function addPageAccessToEmpleado() {
    var myPage = $("#ddl_page").val()

    if (myPage === "-") {
        $("#divMsgAddPageAccess").html(showErrorLabel("Seleccione una página"))
    } else {

        var postData = new FormData();
        postData.append("method", "addPageAccessToEmpleado")
        postData.append("id_user", id_user)
        postData.append("myPage", myPage)
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                //showLoading();
                $("#btn_addPageAccess").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    $('#myModalAccesoPagina').modal('hide');
                    showToaster("Acceso a página agregado con éxito", "Transacción exitosa", "success", "center")
                    getEmpleadoPageAcceses()
                } else {
                    $("#divMsgAddPageAccess").html(data)
                }

            },
            complete: function () {
                //hideLoading();
                $("#btn_addPageAccess").removeAttr("disabled");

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

function addFunctionAccessToEmpleado() {
    var userFunction = $("#ddl_function").val()

    if (userFunction === "-") {
        $("#divMsgAddFunctionAccess").html(showErrorLabel("Seleccione una función"))
    } else {

        var postData = new FormData();
        postData.append("method", "addFunctionAccessToEmpleado")
        postData.append("id_user", id_user)
        postData.append("userFunction", userFunction)
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                //showLoading();
                $("#btn_addFunctionAccess").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    $('#myModalAccesoFuncion').modal('hide');
                    showToaster("Acceso a función agregado con éxito", "Transacción exitosa", "success", "center")
                    getEmpleadoFunctionAcceses()
                } else {
                    $("#divMsgAddFunctionAccess").html(data)
                }

            },
            complete: function () {
                //hideLoading();
                $("#btn_addFunctionAccess").removeAttr("disabled");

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

function actualizarEmpleado() {
    var nombre = $("#tbx_nombre").val()
    var apellido_p = $("#tbx_apellido_p").val()
    var apellido_m = $("#tbx_apellido_m").val()
    var email = $("#tbx_email").val()
    var puesto = $("#tbx_puesto").val()
    var perfil = $("#ddl_perfil").val()
    var usuario = $("#tbx_usuario").val()
    var password = $("#tbx_password").val()
    var password2 = $("#tbx_password2").val()


    if (nombre === "" || apellido_p === "" || usuario === "" || email === "" || perfil === "-") {
        $("#divMsg").html(showErrorLabel("Verifique los campos que son obligatorios"))
    } else if (!(isEmail(email))) {
        $("#divMsg").html(showErrorLabel("Correo electrónico en formato incorrecto"))
    } else {
        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "actualizarEmpleado")
        postData.append("nombre", nombre);
        postData.append("apellido_p", apellido_p);
        postData.append("apellido_m", apellido_m);
        postData.append("email", email);
        postData.append("puesto", puesto);
        postData.append("perfil", perfil);
        postData.append("usuario", usuario);
        postData.append("userName", userName)
        postData.append("token", token)

        $.ajax({
            type: "POST",
            data: postData,
            cache: false,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                //showLoading();
                $("#btn_actualizarEmpleado").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    showToaster("Empleado actualizado", "Transacción exitosa", "success", "center")
                } else {
                    $("#divMsg").html(data)
                }
            },
            complete: function () {
                //hideLoading();
                $("#btn_actualizarEmpleado").removeAttr("disabled");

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

        if (origPerfil != perfil) {
            var postData = new FormData();
            postData.append("method", "actualizarPerfilEmpleado")
            postData.append("perfil", perfil);
            postData.append("usuario", usuario);
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                cache: false,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                success: function (data) {
                    getEmpleadoPageAcceses()
                    getEmpleadoFunctionAcceses()
                },
                complete: function () {
                    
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

    if (password != "") {
        if (password != password2) {
            $("#divMsg").html(showErrorLabel("Las contraseñas no coinciden"))
        } else {
            $("#divMsg").empty()
            var postData = new FormData();
            postData.append("method", "actualizarPassword")
            postData.append("usuario", usuario);
            postData.append("password", password);
            postData.append("userName", userName)
            postData.append("token", token)
            postData.append("email", email);

            $.ajax({
                type: "POST",
                data: postData,
                cache: false,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Contraseña actualizada", "Transacción exitosa", "success", "center")
                    } else {
                        $("#divMsg").html(data)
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
    }

}

function isEmail(email) {
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    return regex.test(email);
}



