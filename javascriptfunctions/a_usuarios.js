$(document).ready(function () {
    checkPageAccess("usuarios")
    cargarListaDeEmpleados()
});

function cargarListaDeEmpleados() {

    var postData = new FormData();
    postData.append("method", "cargarListaDeEmpleados")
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

            $("#divEmpleadosActivos").html(data)

            $('#tabla_empleados').DataTable({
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

function eliminarEmpleado(id_user) {
    swal({
        title: "Desactivar empleado",
        text: "¿Esta seguro de desactivar este empleado y sus accesos?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo Desactivarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "eliminarEmpleado")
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
                        showToaster("Empleado desactivado del sistema", "Transacción exitosa", "success", "center")
                        cargarListaDeEmpleados()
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