$(document).ready(function () {
    checkPageAccess("clientes")
    cargarListaDeClientes()
});

function toggleButtons(event, button) {
    event.preventDefault(); 
    let container = button.nextElementSibling;
    container.style.display = (container.style.display === 'none' || container.style.display === '') ? 'block' : 'none';
}

function cargarListaDeClientes() {

    var postData = new FormData();
    postData.append("method", "cargarListaDeClientes")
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
            $("#divClientesActivos").html(data);

            $('#tabla_clientes').DataTable({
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

function eliminarCliente(id_user) {
    swal({
        title: "Desactivar cliente",
        text: "¿Esta seguro de desactivar este cliente y sus accesos?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Desactivarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarCliente")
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
                    if (data === "same") {
                        showToaster('No puede borrar su usuario', 'Peligro', 'warning', 'full')
                    } else {
                        showToaster("Cliente desactivado del sistema", "Transacción exitosa", "success", "center")
                        cargarListaDeClientes()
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

function NewPasswordRFC(id_user) {

    var postData = new FormData();
    postData.append("method", "NewPasswordRFC")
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
            showToaster("", "Transacción exitosa", "success", "center")
        }
    });

}

function subirArchivos() {
    var tipoArchivos = $('#ddl_tipoArchivos').val();
    var fileUpload = $("#archivos").get(0)
    var files = fileUpload.files;

    if (files.length == 0) {
        $("#divMsgCargaArchivos").html(showErrorLabel("Seleccione almenos un archivo"))
    } else if (tipoArchivos === '-') {
        $("#divMsgCargaArchivos").html(showErrorLabel("Seleccione el tipo de archivos"))
    } else {
        var errorMsg = ""
        $("#divMsgCargaArchivos").empty()
        var postData = new FormData();
        postData.append("method", "subirArchivos")
        postData.append("tipoArchivos", tipoArchivos)
        postData.append("userName", userName)
        postData.append("token", token)

        for (x = 0; x < files.length; x++) {
            var filename = files[x].name
            var filesize = ((files[x].size / 1024) / 1024).toFixed(4);

            if (!validateFile(filename)) {
                errorMsg += "No es valida la extencion del archivo: " + filename + "<br />"
            }
            if (filesize > 2) {
                errorMsg += "El archivo: " + filename + " sobrepasa el limite de 2mb<br />"
            }

            postData.append(files[x].name, files[x]);

        }

        if (errorMsg === "") {
            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                beforeSend: function () {
                    $("#divLoadingMsg").show();
                    $("#btn_subirArchivos").attr({ disabled: "disabled" });
                },
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Archivos agregada con éxito", "Transacción exitosa", "success", "center")
                        $("#archivos").val('')
                        $("#ddl_tipoArchivos").val('-')
                        $("#myModalCargarArchivos").modal("hide")
                    } else {
                        $("#divMsgCargaArchivos").html(data)
                    }
                },
                complete: function () {
                    $("#divLoadingMsg").hide();
                    $("#btn_subirArchivos").removeAttr("disabled");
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
        } else {
            $("#divMsgCargaArchivos").html(showErrorLabel(errorMsg))
        }
    }

}

function validateFile(file) {
    //var allowedExtensions = /(\.jpg|\.jpeg|\.pdf|\.xml|\.xlsx|\.xls|\.doc|\.docx|\.png|\.bmp)$/i;
    var allowedExtensions = /(\.pdf)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}