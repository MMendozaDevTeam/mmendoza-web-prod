var id_user = 0

$(document).ready(function () {
    checkPageAccess("cuentas_banco")
    id_user = obtenerValorParametro('id');
    getClienteGeralInfo()    
});

function getClienteGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getClienteGeralInfo")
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
            showLoading();
        },
        success: function (data) {
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#spn_cliente_name").html(datos[0].name);
            //getClienteBankLinks(datos[0].rfc)
            getClienteCuentas(datos[0].rfc)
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

function getClienteCuentas(rfc) {
    var postData = new FormData();
    postData.append("method", "getClienteCuentas")
    postData.append("rfc", rfc)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/cuentas_controller.aspx",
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

function getClienteBankLinks(rfc) {
    var postData = new FormData();
    postData.append("method", "getClienteBankLinks")
    postData.append("rfc", rfc)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/cuentas_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            var data = JSON.parse(data).Table;
            //console.log(data)
            $.each(data, function (key, value) {
                //console.log(value.id_link)
                getCuentasLink(value.id_link)
            });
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

    $.ajax({
        type: "GET",
        async: false,
        url: "/controllers/WebService.asmx/getCuentasClienteLink" + uri,

        success: function (data) {
            var data = JSON.parse(data)
            console.log(data)

            var html_table = ""
            html_table += "<h1>" + data[0].institution.name + " - " + data[0].institution.type + "</h1>"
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

function cargarMovsCuenta(id_link, id_cuenta) {
    var uri = "?link=" + id_link
    uri += "&cuenta=" + id_cuenta
    uri += "&userName=" + userName
    
    $.ajax({
        type: "GET",
        async: true,
        url: "/controllers/WebService.asmx/getMovsCuentaClienteLink" + uri,
        beforeSend: function () {
            showLoading();
        },
        complete: function () {
            hideLoading();
        },
        error: function (data) {
            hideLoading();
            if (data.status === 401) {
                logout();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        },
        success: function (data) {
            //hideLoading();
            
            if (data.status === 500) {
                showToaster('Se ha producido un error en la conexcion con su banco', 'Error en servicio BELVO', 'error', 'center')
            } else {
                var data = JSON.parse(data)
                
                var html_table = ""
                html_table += "<table id='tbl_movs' class='table table-striped table-bordered table-hover'><thead>"
                html_table += "<tr>"
                html_table += "<th>Fecha</th>"
                html_table += "<th>Tipo</th>"
                html_table += "<th>Descripcion</th>"
                //html_table += "<th>Negocio</th>"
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
                    //html_table += "<td>" + value.merchant.merchant_name + "</td>"
                    html_table += "<td>" + value.status + "</td>"
                    html_table += "<td>" + value.currency + "</td>"
                    html_table += "<td>" + value.amount + "</td>"
                    html_table += "<td>" + value.balance + "</td>"
                    html_table += "</tr>"
                });
                html_table += "</tbody></table>"
                $("#divMovimientosCuenta").html(html_table);
                $('#tbl_movs').DataTable({
                    dom: 'Bfrtip',
                    buttons: [
                        'excel', 'pdf'
                    ]
                });
                $('.buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

                $('#myModalMovimientos').modal('show');
            }
            
        }
    });
}
