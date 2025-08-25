var id_user = 0

var dataObj = new Object;
var egreso = new Array;
var inversion = new Array;

$(document).ready(function () {
    checkPageAccess("clientes")
    id_user = obtenerValorParametro('id');

    getClienteGeralInfo();

    tipo = localStorage.getItem('tipo');
    iniciov = localStorage.getItem('inicio').split("-");
    finv = localStorage.getItem('fin').split("-");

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
            console.log("TESTING: ",data);
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#divRFC").html(datos[0].rfc);
            $("#divcliente").html(datos[0].name);

            consulta();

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

function consulta() {

    var fechainicio = $('#fechainicio').val(); //obtenerValorParametro('fechainicio');
    var fechafin = $('#fechafin').val(); //obtenerValorParametro('fechafin');

    if (fechainicio != '' && fechafin != '') {
        if (validate_fechaMayorQue(fechainicio, fechafin)) {
            cargarListaDeClientes();
            mostrar_grafica_detalles();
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
    postData.append("method", "serviciosfinancieros_general")
    postData.append("rfc", $("#divRFC").html())
    postData.append("inicio", fechainicio)
    postData.append("fin", fechafin )
    postData.append("userName", userName)
    postData.append("token", token)
    postData.append("tipo", document.getElementById("tipo").value)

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
                    'copy', 'csv', 'excel', 'pdf', 'print'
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

function detalles(clave, descripcion) {
    var fechainicio = $('#fechainicio').val(); //obtenerValorParametro('fechainicio');
    var fechafin = $('#fechafin').val(); //obtenerValorParametro('fechafin');

    location.href = 'a_serviciosfinancierosdetalles.aspx?id=' + $("#divRFC").html() + '&des=' + descripcion + '&c=' + clave + '&ini=' + fechainicio + '&fin=' + fechafin + '&cl=' + $("#divcliente").html();
}

function egresofuncion(clasificacion,indice,clave) {
    //alert('hola' + clasificacion + '_' + indice + '_' + clave);

    if (clasificacion == '1') {
        clasificacion='administrativo'
    }
    if (clasificacion == '2') {
        clasificacion = 'operativo'
    }
    if (clasificacion == '3') {
        clasificacion = 'Sin clasificar'
    }

    var postData = new FormData();
    postData.append("method", "serviciosfinancieros_clasificacion")
    postData.append("clasificacion", clasificacion);
    postData.append("clave", clave);
    postData.append("id_user", id_user)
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
            showLoading();
        },
        success: function (data) {
            if (data === "ok") {
                $("#tabla_egreso_" + indice).html(clasificacion);
               
                //location.href = 'a_clientes.aspx';
            } else {
                //$("#divMsg").html(data)
            }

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
    postData.append("userName", userName)
    postData.append("token", token)
    postData.append("tipo", document.getElementById("tipo").value)


    $.ajax({
        type: "POST",
        url: "/controllers/configuracion_controller.aspx",
        data: postData,
        processData: false,
        contentType: false,
        beforeSend: function () {
            showLoading();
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
                x.style.display = "block";
               

            }

        },
        complete: function () {
            hideLoading();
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





