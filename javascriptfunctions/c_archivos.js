
$(document).ready(function () {
    getClienteGeralInfo()
    getArchivos()
});

function getClienteGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getClienteGeralInfo")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/clientes_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#lbl_nombre").html(datos[0].name);
            $("#lbl_rfc").html(datos[0].rfc);
            $("#lbl_email1").html(datos[0].email1);
            $("#lbl_email2").html(datos[0].email2);
            $("#lbl_email3").html(datos[0].email3);

        },
        complete: function () {
            //hideLoading();
        },
        error: function (data) {
            if (data.status === 401) {
                logoutCliente();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });
}

function getArchivos() {
    var postData = new FormData();
    postData.append("method", "getArchivos")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/clientes_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divArchivos").html(data);
        },
        complete: function () {
            //hideLoading();
        },
        error: function (data) {
            if (data.status === 401) {
                logoutCliente();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });    
}

function bajarArchivo(id_record) {
    var URI = "/controllers/clientes_controller.aspx?"
    URI += "method=bajarArchivo"
    URI += "&id_record=" + id_record
    URI += "&userName=" + userName
    URI += "&token=" + token

    var iframe = document.createElement("iframe");
    iframe.src = encodeURI(URI);
    document.body.appendChild(iframe);
    return false;
}
