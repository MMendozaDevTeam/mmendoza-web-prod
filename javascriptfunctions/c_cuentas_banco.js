$(document).ready(function () {
    //getClienteBankLinks()  
    getCuentasDeCliente()
});

function getCuentasDeCliente() {
    var postData = new FormData();
    postData.append("method", "getCuentasDeCliente")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/clientes_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            $("#div_cuentas").append(data)
        },
        complete: function () {
            hideLoading();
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

function getClienteBankLinks() {
    var postData = new FormData();
    postData.append("method", "getClienteBankLinks")
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/clientes_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            if (data === "no") {
                $("#div_cuentas").html(showErrorLabel("Usted no tiene cuentas activas, para agregar una cuenta de click en el boton Vincular Cuenta"));
            } else {
                var data = JSON.parse(data).Table;
                console.log(data)
                var html_tables = ""
                $.each(data, function (key, value) {
                    //console.log(value.id_link)
                    getCuentasLink(value.id_link)
                });              

            }
        },
        complete: function () {
            hideLoading();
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

function getCuentasLink(id_link) {
    var uri = "?link=" + id_link
    uri += "&userName=" + userName
    uri += "&token=" + token

    $.ajax({
        type: "GET",
        async: false,
        url: "/controllers/WebService.asmx/getCuentas" + uri,
        
        success: function (data) {
            console.log(data)
            var data = JSON.parse(data)
            console.log(data)
            var html_table = ""
            html_table += "<h1>" + data[0].institution.name + " - " + data[0].institution.type + ""
            html_table += "&nbsp;&nbsp;&nbsp;&nbsp;<button type='button' class='btn btn-danger pull-right' onclick='deleteLink(&apos;" + id_link + "&apos;)'>Borrar</button></h1>"
            html_table += "<table class='table table-striped table-bordered table-hover'><thead>"
            html_table += "<tr>"
            html_table += "<th>Tipo</th>"
            html_table += "<th>Nombre</th>"
            html_table += "<th>Numero</th>"
            html_table += "<th>Moneda</th>"
            html_table += "<th>Categoria</th>"
            html_table += "<th>Balance</th>"
            html_table += "<th>Movimientos</th>"
            html_table += "</tr>"
            html_table += "</thead><tbody>"
            $.each(data, function (key, value) {
                html_table += "<tr>"
                html_table += "<td>" + value.type + "</td>"
                html_table += "<td>" + value.name + "</td>"
                html_table += "<td>" + value.number + "</td>"
                html_table += "<td>" + value.currency + "</td>"
                html_table += "<td>" + value.category + "</td>"
                html_table += "<td>" + value.balance.current + "</td>" 
                html_table += "<td><button type='button' onclick='cargarMovsCuenta(&apos;" + id_link + "&apos;,&apos;" + value.id + "&apos;)' class='btn btn-info btn-rounded'>Ver movimientos</button></td>" 
                html_table += "</tr>"
            });
            html_table += "</tbody></table><hr />"
            $("#div_cuentas").append(html_table)
        }
    });
}

function saveCuentas(id_link, institution) {
    var uri = "?link=" + id_link
    uri += "&institution=" + institution
    uri += "&userName=" + userName
    uri += "&token=" + token

    $.ajax({
        type: "GET",
        async: false,
        url: "/controllers/WebService.asmx/saveCuentas" + uri,

        success: function (data) {
            getCuentasDeCliente()
        }
    });
}

function deleteLink(id_link) {
    alert(id_link)
}

function cargarMovsCuenta(id_link,id_cuenta) {
    var uri = "?link=" + id_link
    uri += "&cuenta=" + id_cuenta
    uri += "&userName=" + userName
    uri += "&token=" + token

    $.ajax({
        type: "GET",
        async: false,
        url: "/controllers/WebService.asmx/getMovsCuenta" + uri,

        success: function (data) {
            console.log(data)
            var data = JSON.parse(data)
            console.log(data)
            var html_table = ""
            html_table += "<table class='table table-striped table-bordered table-hover'><thead>"
            html_table += "<tr>"
            html_table += "<th>Fecha</th>"
            html_table += "<th>Tipo</th>"
            html_table += "<th>Descripcion</th>"
            html_table += "<th>Negocio</th>"
            html_table += "<th>Status</th>"
            html_table += "<th>Moneda</th>"
            html_table += "<th>Monto</th>"
            html_table += "<th>Balance</th>"
            html_table += "</tr>"
            html_table += "</thead><tbody>"
            $.each(data, function (key, value) {
                html_table += "<tr>"
                html_table += "<td>" + value.value_date + "</td>"
                html_table += "<td>" + value.type + "</td>"
                html_table += "<td>" + value.description + "</td>"
                html_table += "<td>" + value.merchant.name + "</td>"
                html_table += "<td>" + value.status + "</td>"
                html_table += "<td>" + value.currency + "</td>"
                html_table += "<td>" + value.amount + "</td>"
                html_table += "<td>" + value.balance + "</td>"
                html_table += "</tr>"
            });
            html_table += "</tbody></table>"
            $("#divMovimientosCuenta").html(html_table);
            $('#myModalMovimientos').modal('show');
        }
    });
}

function abrilWidget() {
    const approved_c = 'MERM880329JF7,CAM170515GT5,SRG200220GH0,ENJ200416BV5,AABG910910HL9'
    if (approved_c.includes(userName)) {
        getAccessToken().then(openBelvoWidget) // Once the access token is retrieved, the widget is started.
    } else {
        showToaster('Pronto estara disponible esta opcion para su usuario', 'Error de acceso', 'error', 'full')
    }    
}

function successCallbackFunction(link, institution) {
    //console.log(link)
    //console.log(institution)

    var postData = new FormData();
    postData.append("method", "saveClienteLink")
    postData.append("link", link)
    postData.append("institution", institution)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        //async: false,
        url: "/controllers/clientes_controller.aspx",
        success: function (data) {
            if (data === "ok") {
                showToaster("Su cuenta se agrego con exito!", 'Muy bien!', 'success', 'center')
                $("#div_cuentas").html("")
                //getClienteBankLinks()
                saveCuentas(link, institution)
            } else {
                showToaster(data, 'Error', 'error', 'center')
            }            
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

function onExitCallbackFunction(data) {
    // Do something with the exit data.
    console.log(data)
}

function onEventCallbackFunction(data) {
    // Do something with the event data.
    console.log(data)
}

// Function to call your server-side to generate the access_token and retrieve the your access token
function getAccessToken() {
    // Make sure to change /get-access-token to point to your server-side.
    return fetch('/controllers/WebService.asmx/getToken', { method: 'GET' })
        .then(response => response.json())
        .then((data) => data.access)
        .catch(error => console.error('Error:', error))    
}
//getAccessToken()
function openBelvoWidget(accessToken) {
    belvoSDK.createWidget(accessToken, {

        // Add your startup configuration here.
        locale: 'es',
        country_codes: ['MX'],
        external_id: userName,
        callback: (link, institution) => successCallbackFunction(link, institution),
        onEvent: (data) => this.onEventCallbackFunction(data),
        onExit: (data) => this.onExitCallbackFunction(data),

    }).build();
}



