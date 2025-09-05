var id_user = '';
var inicio = '';
var fin = '';
var c = '';
var cl = '';

let id_cliente = '';
let rfc = '';
let datos_cliente = '';
let tipo = '';  

var dataObj = new Object;
var periodo = new Array;
var inversion = new Array;
var RazonSocialEmisor = new Array;
var porcentaje = new Array;

//$(document).ready(function () {
//    console.log("Servicios financieros desglose");
//    //Categoria
//    c = obtenerValorParametro('c');
//    //Id Cliente
//    id_cliente = obtenerValorParametro('id');
//    rfc = getClienteGeralInfo();
//    console.log("RFC: ", rfc);


//    id_user = userName;
//    cl = localStorage.getItem('des');

//    //Pasar estos por la URL tambien
//    inicio = localStorage.getItem('inicio');
//    fin = localStorage.getItem('fin');
//    tipo = localStorage.getItem('tipo');

//    inicio = "01-08-2025";
//    fin = "31-08-2025";
//    tipo = "egreso";
    

    

//    $("#divRFC").html(id_user);
//    $("#divcliente").html(cl);
//    $("#divclave").html(c);
//    $("#divinicio").html(inicio);
//    $("#divfin").html(fin);
//    $("#divClasificacion").html(tipo);


//    //if ($("#divClasificacion").html() == 'egreso') {
//    //    mostrar_grafica_porcentaje();
//    //}

//    consulta();
//    //mostrar_grafica_detalles();
//    //mostrar_grafica_detallesEmisor();

//});

$(document).ready(function () {
    (async () => {
        
        c = obtenerValorParametro('c');
        id_cliente = obtenerValorParametro('id');
        tipo = obtenerValorParametro('tipo');
        inicio = obtenerValorParametro('inicio');
        fin = obtenerValorParametro('fin');

        datos_cliente = await getClienteGeralInfo();

        rfc = datos_cliente[0].rfc;
        nombre_cliente = datos_cliente[0].name;

        id_user = userName;
        cl = localStorage.getItem('des');   

        $("#divRFC").html(nombre_cliente);
        $("#divcliente").html(rfc);
        $("#divclave").html(c);
        $("#divinicio").html(inicio);
        $("#divfin").html(fin);
        $("#divClasificacion").html(tipo);

        consulta();
    })();
});


function consulta() {

    var postData = new FormData();
    postData.append("method", "serviciosfinancieros_detallesTabla")
    postData.append("rfc", rfc)
    postData.append("inicio", inicio)
    postData.append("fin", fin)
    postData.append("clave", c)
    postData.append("tipo", tipo)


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
            $("#divClientesActivos").html(data);

            $('#tabla_resumen').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'copy',
                        text: 'Copiar'
                    },
                    {
                        extend: 'csv',
                        text: 'CSV',
                        filename: 'Reporte_Facturas'
                    },
                    {
                        extend: 'excel',
                        text: 'Excel',
                        filename: 'Reporte_Facturas'
                    },
                    {
                        extend: 'pdf',
                        text: 'PDF',
                        filename: 'Reporte_Facturas'
                    },
                    {
                        extend: 'print',
                        text: 'Imprimir'
                    }
                ],
                order: [[2, "desc"]]
            });
            $('.buttons-copy, .buttons-csv, .buttons-print, .buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

            $("#divclavedescripcion").html($("#hid_descripcion").val());
            $("#divinversion").html('$ ' + $("#hid_inversion").val());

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

//-----------------------------------------------------------------------------------------


//Grafica de detalles
function mostrar_grafica_detalles() {

    var params = {};
    params.method = "serviciosfinancieros_detallesGrafica";
    params.rfc = id_user;
    params.inicio = inicio;
    params.fin = fin;
    params.clave = c;
    params.tipo = tipo;


    $.ajax({
        type: "GET",
        url: "/controllers/configuracion_controller.aspx",
        cache: false,
        data: params,
        async: false,
        success: function (data) {


            var stringSplit = data.split('<!');
            data = stringSplit[0];
            var text = data;
            obj = JSON.parse(text);
            if (text === '{"Table":[]}') { }
            else {

                dataObj = obj.Table;
                periodo = [];
                inversion = [];

                for (var i = 0; i < dataObj.length; i++) {
                    periodo[i] = dataObj[i].periodo;
                    inversion[i] = dataObj[i].inversion;
                }

                mostrar_grafica(periodo, inversion);

            }

        },
        error: function (jqXHR, textStatus, errorThrown) {
            //alert(textStatus + errorThrown);
        }
    });



}

function mostrar_grafica(periodo, inversion) {

    Highcharts.chart('divGrafica', {
        chart: {
            type: 'bar'
        },

        title: {
            text: 'Resumen mensual'
        },
        xAxis: {
            title: {
                text: 'Periodo'
            }
            ,
            categories: periodo
        },
        yAxis: {
            //title: {
            //    text: 'Empleados'
            //}
            //,
            lineColor: 'transparent', gridLineWidth: 0, minorGridLineWidth: 0
        },
        plotOptions: {
            column: {
                pointPadding: 0.2,
                borderWidth: 0
            }
        },
        series: [{
            type: 'column',
            name: 'Inversión',
            dataLabels: {
                enabled: true
            },
            data: inversion
        }]
    });

}

//Grafica de porcentaje
function mostrar_grafica_porcentaje() {

    var params = {};
    params.method = "serviciosfinancieros_GraficaPorcentajeIngreso";
    params.rfc = id_user;
    params.inicio = inicio;
    params.fin = fin;
    params.clave = c;
    params.userName = userName;
    params.token = token;
    params.tipo = tipo;

    $.ajax({
        type: "GET",
        url: "/controllers/configuracion_controller.aspx",
        cache: false,
        data: params,
        async: false,
        success: function (data) {


            var stringSplit = data.split('<!');
            data = stringSplit[0];
            var text = data;
            obj = JSON.parse(text);
            if (text === '{"Table":[]}') { }
            else {

                dataObj = obj.Table;
                periodo = [];
                porcentaje = [];

                for (var i = 0; i < dataObj.length; i++) {
                    periodo[i] = dataObj[i].periodo;
                    porcentaje[i] = dataObj[i].porcentaje;
                }

                mostrar_grafica_Porcentaje(periodo, porcentaje);

            }

        },
        error: function (jqXHR, textStatus, errorThrown) {
            //alert(textStatus + errorThrown);
        }
    });



}

function mostrar_grafica_Porcentaje(periodo, porcentaje) {

    Highcharts.chart('divPorcentaje', {
        chart: {
            type: 'bar'
        },

        title: {
            text: '% de inversión contra ingreso mensual'
        },
        xAxis: {
            title: {
                text: 'Periodo'
            }
            ,
            categories: periodo
        },
        yAxis: {
            //title: {
            //    text: 'Empleados'
            //}
            //,
            lineColor: 'transparent', gridLineWidth: 0, minorGridLineWidth: 0
        },
        plotOptions: {
            column: {
                pointPadding: 0.2,
                borderWidth: 0
            }
        },
        series: [{
            type: 'column',
            name: '%',
            dataLabels: {
                enabled: true
            },
            data: porcentaje
        }]
    });

}


//Grafica de detalles emisor
function mostrar_grafica_detallesEmisor() {

    var params = {};
    params.method = "serviciosfinancieros_detallesGraficaEmisor";
    params.rfc = id_user;
    params.inicio = inicio;
    params.fin = fin;
    params.clave = c;
    params.tipo = tipo;

    $.ajax({
        type: "GET",
        url: "/controllers/configuracion_controller.aspx",
        cache: false,
        data: params,
        async: false,
        success: function (data) {


            var stringSplit = data.split('<!');
            data = stringSplit[0];
            var text = data;
            obj = JSON.parse(text);
            if (text === '{"Table":[]}') { }
            else {

                dataObj = obj.Table;
                RazonSocialEmisor = [];
                inversion = [];

                for (var i = 0; i < dataObj.length; i++) {
                    RazonSocialEmisor[i] = dataObj[i].RazonSocialEmisor;
                    inversion[i] = dataObj[i].inversion;
                }

                mostrar_grafica_emisor(RazonSocialEmisor, inversion);

            }

        },
        error: function (jqXHR, textStatus, errorThrown) {
            //alert(textStatus + errorThrown);
        }
    });



}

function mostrar_grafica_emisor(RazonSocialEmisor, inversion) {

    var tituloGrafica = '';
    var tituloGraficaDato = '';
    if (tipo = 'egreso') {
        tituloGrafica = 'emisor'
        tituloGraficaDato = 'Inversión'
    }
    else {
        tituloGrafica = 'cliente'
        tituloGraficaDato = 'Ingreso'
    }

    Highcharts.chart('divGraficaEmisor', {
        chart: {
            type: 'bar'
        },

        title: {

            text: 'Resumen por ' + tituloGrafica
        },
        xAxis: {
            title: {
                text: 'Razón social'
            }
            ,
            categories: RazonSocialEmisor
        },
        yAxis: {
            //title: {
            //    text: 'Empleados'
            //}
            //,
            lineColor: 'transparent', gridLineWidth: 0, minorGridLineWidth: 0
        },
        plotOptions: {
            column: {
                pointPadding: 0.2,
                borderWidth: 0
            }
        },
        series: [{
            type: 'column',
            name: tituloGraficaDato,
            dataLabels: {
                enabled: true
            },
            data: inversion
        }]
    });

}

//-----------------------------------------------------------------------------------------

function validate_fechaMayorQue(fechaInicial, fechaFinal) {
    valuesStart = fechaInicial.split("-");
    valuesEnd = fechaFinal.split("-");

    // Verificamos que la fecha no sea GETerior a la actual
    var dateStart = new Date(valuesStart[2], valuesStart[0], (valuesStart[1] - 1));
    var dateEnd = new Date(valuesEnd[2], valuesEnd[0], (valuesEnd[1] - 1));
    if (dateStart >= dateEnd) {
        return 0;
        swal("Error", "Favor de ingresar un rango de fechas validas", "error");
    }


    return 1;
}

//-----------------------------------------------------------------------------------------


async function getClienteGeralInfo() {
    return new Promise(function (resolve, reject) {
        var postData = new FormData();
        postData.append("method", "getClienteGeralInfo");
        postData.append("id_user", id_cliente);
        postData.append("userName", userName);
        postData.append("token", token);

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            success: function (data) {
                var datos = JSON.parse(data);
                datos = datos.Table;
                resolve(datos);
                //resolve(datos[0].rfc);
            },
            error: function (data) {
                reject(data);
            }
        });
    });
}
