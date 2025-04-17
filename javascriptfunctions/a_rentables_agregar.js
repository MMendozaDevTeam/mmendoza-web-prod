$(document).ready(function () {
    checkPageAccess("rentables")
});

function crearRentable() {
    var nombre = $("#tbx_name").val()
    var descripcion = $("#tbx_descripcion").val()
    var clasificacion = $("#ddl_clasificacion").val()
    
    if (nombre === "" || descripcion === "" || clasificacion === "-") {
        $("#divMsg").html(showErrorLabel("Todos los campos que son obligatorios"))
    } else {
        $("#divMsg").empty()
        var postData = new FormData();
        postData.append("method", "crearRentable")
        postData.append("nombre", nombre);
        postData.append("descripcion", descripcion);
        postData.append("clasificacion", clasificacion)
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
                $("#btn_crearRentable").attr({ disabled: "disabled" });
            },
            success: function (data) {
                if (data === "ok") {
                    location.href = 'a_rentables.aspx';
                } else {
                    $("#divMsg").html(data)
                }
            },
            complete: function () {
                hideLoading();
                $("#btn_crearRentable").removeAttr("disabled");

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