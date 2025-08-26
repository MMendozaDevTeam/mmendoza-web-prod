var id_user = 0

$(document).ready(function () {

    getClienteGeralInfo();

    tipo = localStorage.getItem('tipo');
    //iniciov = localStorage.getItem('inicio').split("-");
    //finv = localStorage.getItem('fin').split("-");

    iniciov = '01-07-2025'
    finv = '31-07-2025'
    iniciov.split("-");
    finv.split("-");

    inicio = iniciov[0] + '-' + iniciov[1] + '-' + iniciov[2];
    fin = finv[0] + '-' + finv[1] + '-' + finv[2];

    //dia mes año

    if (tipo != '') {
        $("#tipo").val(tipo);
        document.getElementById("fechainicio").value = inicio
        document.getElementById("fechafin").value = fin
    }

});

function getClienteGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getClienteGeralInfoCliente")
    postData.append("userName", userName)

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

            $("#divRFC").html(datos[0].rfc);
            $("#divcliente").html(datos[0].name);

            consulta();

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

function consulta() {

    var fechainicio = $('#fechainicio').val(); //obtenerValorParametro('fechainicio');
    var fechafin = $('#fechafin').val(); //obtenerValorParametro('fechafin');

    if (fechainicio != '' && fechafin != '') {
        if (validate_fechaMayorQue(fechainicio, fechafin)) {
            cargarListaDeClientes();
            actualizar_grafica();
        } else {
            alert("error en fecha");
        }
    }
    else {
        alert("seleccione una fecha")
    }

}

function cargarListaDeClientes() {

    var fechainicio = $('#fechainicio').val(); //obtenerValorParametro('fechainicio');
    var fechafin = $('#fechafin').val(); //obtenerValorParametro('fechafin');

    localStorage.setItem('inicio', fechainicio);
    localStorage.setItem('fin', fechafin);
    localStorage.setItem('idCliente', $("#divRFC").html());
    localStorage.setItem('des', $("#divcliente").html());
    localStorage.setItem('tipo', document.getElementById("tipo").value);

    

    var postData = new FormData();
    postData.append("method", "serviciosfinancieros_generalCliente")
    postData.append("rfc", $("#divRFC").html())
    postData.append("inicio", fechainicio)
    postData.append("fin", fechafin )
    postData.append("tipo", document.getElementById("tipo").value)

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
                    'copy', 'csv', 'excel', 'pdf', 'print'
                ],
                order: [[2, "desc"]]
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

//-----------------------------------------------------------------------------------------

function actualizar_grafica() {
    mostrar_grafica_detalles();
}

//Grafica de detalles
function mostrar_grafica_detalles() {

    var fechainicio = $('#fechainicio').val(); //obtenerValorParametro('fechainicio');
    var fechafin = $('#fechafin').val(); //obtenerValorParametro('fechafin');


    var postData = new FormData();
    postData.append("method", "serviciosfinancieros_general_detallesGrafica")
    postData.append("rfc", $("#divRFC").html())
    postData.append("inicio", fechainicio)
    postData.append("fin", fechafin)
    postData.append("tipo", document.getElementById("tipo").value)


    $.ajax({
        type: "POST",
        url: "/controllers/configuracion_controller.aspx",
        data: postData,
        processData: false,
        contentType: false,
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {


            var stringSplit = data.split('<!');
            data = stringSplit[0];
            var text = data;
            obj = JSON.parse(text);
            if (text === '{"Table":[]}') { }
            else {

                dataObj = obj.Table;
                egreso = [];
                inversion = [];

                for (var i = 0; i < dataObj.length; i++) {
                    egreso[i] = dataObj[i].egreso;
                    inversion[i] = dataObj[i].inversion;
                }

                mostrar_grafica(egreso, inversion);

                var x = document.getElementById("botongrafica");
                


            }

        },
        complete: function () {
            //hideLoading();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            //alert(textStatus + errorThrown);
        }
    });



}

function mostrar_grafica(egreso, inversion) {

    Highcharts.chart('divGrafica', {
        chart: {
            type: 'bar'
        },

        title: {
            text: 'Resumen'
        },
        xAxis: {
            title: {
                text: ''
            }
            ,
            categories: egreso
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





