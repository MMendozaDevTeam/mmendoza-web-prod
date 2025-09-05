let id_user = '0'
let fromDate = ''
let toDate = ''
var chartResumen, chartGastos, chartIngresos, chartEmpresasGastos, chartEmpresasIngresos

$(document).ready(function () {
    $('.open-close').on('click', function () {
        setTimeout(function () {
            if (typeof chartResumen !== 'undefined') {
                chartResumen.reflow();
                chartGastos.reflow();
                chartIngresos.reflow();
                chartEmpresasGastos.reflow();
                chartEmpresasIngresos.reflow();
            }
        }, 300); // Ajusta el tiempo según la animación del menú
    });

    checkPageAccess("clientes")
    id_user = obtenerValorParametro('id');
    rfc = getClienteGeralInfo();
    

    var today = new Date().toISOString().split('T')[0];
    $("#tbx_from").attr("max", today);
    $("#tbx_to").attr("max", today);

    toDate = today

    var now = new Date();
    // Se crea un objeto Date con el primer día del mes actual
    var firstDay = new Date(now.getFullYear(), now.getMonth(), 1);
    var firstDayStr = firstDay.toISOString().split('T')[0];
    fromDate = firstDayStr

    //console.log(fromDate)
    //console.log(toDate)
    getDashboardMainData()
});

function refreshData() {
    fromDate = $("#tbx_from").val();
    toDate = $("#tbx_to").val();
    getDashboardMainData()
}

function getDashboardMainData() {
    var postData = new FormData();
    postData.append("method", "getDashboardMainData")
    postData.append("id_user", id_user)
    postData.append("inicio", fromDate)
    postData.append("fin", toDate)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        dataType: 'json',
        url: "/controllers/configuracion_controller.aspx",
        beforeSend: function () {
            showLoading();
        },
        success: function (data) {
            //console.log(data)
            renderHeaders(data.Table)
            renderGraficaResumenFinanciero(data.Table1)
            renderGraficaIngresos(data.Table2)
            renderGraficaGastos(data.Table3)
            rederGraficaEmpresasGastos(data.Table4)
            rederGraficaEmpresasIngresos(data.Table5)
            cargarListaDeClientes();
            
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
function renderHeaders(data) {
    $("#lbl_ingresos_total").html(data[0].totalIngresos)
    $("#lbl_ingresos_facturas").html(data[0].facturasIngresos)
    $("#lbl_egresos_total").html(data[0].totalEgreso)
    $("#lbl_egresos_facturas").html(data[0].facturasEgreso)
    $("#lbl_flujo_total").html(data[0].flujo)
}
function renderGraficaResumenFinanciero(data) {
    var categories = new Array;
    var ingresos = new Array;
    var egresos = new Array;
    var flujo = new Array;

    for (var i = 0; i < data.length; i++) {
        categories.push(data[i].semana)
        ingresos.push({ y: data[i].totalIngresos, currency: '$:val' })
        egresos.push({ y: data[i].totalEgreso, currency: '$:val' })
        flujo.push({ y: data[i].flujo, currency: '$:val' })
    }



    chartResumen = Highcharts.chart('graficaVentas', {
        chart: {
            type: 'line'
        },
        title: {
            text: 'Resumen Financiero - Semanal'
        },
        subtitle: {
            text: 'Ingresos, Egresos y Flujo'
        },
        xAxis: {
            categories: categories,
            crosshair: true
        },
        yAxis: {
            title: {
                text: 'Monto (MXN)'
            }
        },
        tooltip: {
            shared: true,
            valuePrefix: '$'
        },
        plotOptions: {
            line: {
                marker: {
                    enabled: false
                }
            }
        },
        series: [
            {
                name: 'Ingresos',
                data: ingresos,
                color: '#7ace4c',
                dataLabels: {
                    enabled: true, // Enable data labels to show values above the columns
                    formatter: function () {
                        return '$' + Highcharts.numberFormat(this.y, 2); // Customize the data label content (this.y is the value)
                    }
                },
                point: {
                    events: {
                        click: function () {
                            getDataForSalesList('periodo', this.category);
                        }
                    },
                    states: {
                        hover: {
                            cursor: 'pointer' // Change cursor to pointer on hover
                        }
                    }
                }

            }, {
                name: 'Egresos',
                data: egresos,
                color: '#41b3f9',
                dataLabels: {
                    enabled: true, // Enable data labels to show values above the columns
                    formatter: function () {
                        return '$' + Highcharts.numberFormat(this.y, 2);
                    }
                },
                point: {
                    events: {
                        click: function () {
                            getDataForSalesList('periodo', this.category);
                        }
                    },
                    states: {
                        hover: {
                            cursor: 'pointer' // Change cursor to pointer on hover
                        }
                    }
                }
            }, {
                name: 'Flujo',
                data: flujo,
                color: '#4c5667',
                dataLabels: {
                    enabled: true, // Enable data labels to show values above the columns
                    formatter: function () {
                        return '$' + Highcharts.numberFormat(this.y, 2);
                    }
                },
                point: {
                    events: {
                        click: function () {
                            getDataForSalesList('periodo', this.category);
                        }
                    },
                    states: {
                        hover: {
                            cursor: 'pointer' // Change cursor to pointer on hover
                        }
                    }
                }
            }
        ]
    });

}

function renderGraficaGastos(data) {
    var seriesArray = new Array;
    
    for (var i = 0; i < data.length; i++) {
        seriesArray.push({ name: data[i].productServicio, y: data[i].total, currency: '$:val' })
    }    

    chartGastos = Highcharts.chart('graficaGastos', {
        chart: {
            type: 'pie'
        },
        title: {
            text: 'Principales gastos'
        },
        subtitle: {
            text: 'Click en las secciones para ver detalles'
        },
        plotOptions: {
            series: {
                borderWidth: 0,
                dataLabels: {
                    enabled: true,
                    format: '{point.name}:<br/> ${point.y:.1f}'
                }
            }
        },
        tooltip: {
            headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
            pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>${point.y:.2f}</b><br/>'
        },
        series: [
            {
                name: 'Gastos',
                colorByPoint: true,
                data: seriesArray
            }
        ]
    });
}

function renderGraficaIngresos(data) {
    var seriesArray = new Array;

    for (var i = 0; i < data.length; i++) {
        seriesArray.push({ name: data[i].productServicio, y: data[i].total, currency: '$:val' })
    }  

    chartIngresos = Highcharts.chart('graficaIngresos', {
        chart: {
            type: 'pie'
        },
        title: {
            text: 'Principales servicios y productos'
        },
        subtitle: {
            text: 'ClicK en las secciones para ver detalles'
        },
        plotOptions: {
            series: {
                borderWidth: 0,
                dataLabels: {
                    enabled: true,
                    format: '{point.name}:<br/> ${point.y:.1f}'
                }
            }
        },
        tooltip: {
            headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
            pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y}</b><br/>'
        },
        series: [
            {
                name: 'Ingresos',
                colorByPoint: true,
                data: seriesArray
            }
        ]
    });
}

function rederGraficaEmpresasGastos(data) {
    var categories = new Array;
    var ventas = new Array;

    for (var i = 0; i < data.length; i++) {
        categories.push(data[i].RazonSocialEmisor)
        ventas.push({ y: data[i].total, currency: '$:val' })        
    }

    chartEmpresasGastos = Highcharts.chart('graficaEmpresasGastos', {
        chart: {
            type: 'column'
        },
        title: {
            text: 'Gastos por empresa'
        },
        xAxis: {
            categories: categories,
            title: {
                text: 'Empresas'
            }
        },
        yAxis: {
            title: {
                text: 'Monto en MXN'
            }
        },
        legend: {
            enabled: false
        },
        tooltip: {
            pointFormat: '<b>${point.y:.2f}</b>'
        },
        series: [{
            name: 'Total',
            data: ventas,
            colorByPoint: true
        }]
    });

}

function rederGraficaEmpresasIngresos(data) {
    var categories = new Array;
    var ventas = new Array;

    for (var i = 0; i < data.length; i++) {
        categories.push(data[i].RazonSocialReceptor)
        ventas.push({ y: data[i].total, currency: '$:val' })
    }

    chartEmpresasIngresos = Highcharts.chart('graficaEmpresasIngresos', {
        chart: {
            type: 'column'
        },
        title: {
            text: 'Ingresos por empresa'
        },
        xAxis: {
            categories: categories,
            title: {
                text: 'Empresas'
            }
        },
        yAxis: {
            title: {
                text: 'Monto en MXN'
            }
        },
        legend: {
            enabled: false
        },
        tooltip: {
            pointFormat: '<b>${point.y:.2f}</b>'
        },
        series: [{
            name: 'Total',
            data: ventas,
            colorByPoint: true
        }]
    });

}

function cargarListaDeClientes() {

    let tipo = document.getElementById("tipo").value// Selector tipo (ingreso/egreso))
    var fechainicio = $('#tbx_from').val(); 
    var fechafin = $('#tbx_to').val(); 
             
    var postData = new FormData();
    postData.append("method", "serviciosfinancieros_generalCliente")
    postData.append("rfc", rfc)
    postData.append("inicio", fechainicio)
    postData.append("fin", fechafin)    
    postData.append("tipo", tipo)
    postData.append("vista", "admin")
    postData.append("id_user", id_user)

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
                        filename: 'Reporte_Claves'
                    },
                    {
                        extend: 'excel',
                        text: 'Excel',
                        filename: 'Reporte_Claves'
                    },
                    {
                        extend: 'pdf',
                        text: 'PDF',
                        filename: 'Reporte_Claves'
                    },
                    {
                        extend: 'print',
                        text: 'Imprimir'
                    }
                ],
                order: [[2, "desc"]]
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
            //showLoading();
        },
        success: function (data) {            
            var datos = JSON.parse(data);
            datos = datos.Table;
            rfc = datos[0].rfc

            return rfc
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
