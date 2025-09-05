var id_user = 0

$(document).ready(function () {

    cargarselectXML()

});

function cargarselectXML() {

    var postData = new FormData();
    postData.append("method", "cargarselectXML_cliente")
    postData.append("userName", userName)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        success: function (data) {

            $("#divselectActivos").html(data);

            if (data != "<div class='alert alert-danger'>No existen registros en este momento</div>") {
                cargarReporteXML()
            }

        }
    });
}

function cargarReporteXML() {

    var periodo = document.getElementById("selectXML").value;

    var postData = new FormData();
    postData.append("method", "cargarReporteXML_cliente")
    postData.append("userName", userName)
    postData.append("periodo", periodo)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        success: function (data) {
            $("#divXMLActivos").html(data);

            $('#tabla_XML').DataTable({
                dom: 'Bfrtip',
                buttons: [
                    'copy', 'csv', 'excel', 'pdf', 'print'
                ]
            });
            $('.buttons-copy, .buttons-csv, .buttons-print, .buttons-pdf, .buttons-excel').addClass('btn btn-primary m-r-10');

            //var ingreso = document.getElementById('Ingreso').value;           
            //var egreso = document.getElementById('Egreso').value;

            //var input_e_iva = document.getElementById('input_e_iva').value;
            //var input_e_retISR = document.getElementById('input_e_retISR').value;
            //var input_e_retIVA = document.getElementById('input_e_retIVA').value;
            //var input_e_Subtotal = document.getElementById('input_e_Subtotal').value;

            //var input_i_iva = document.getElementById('input_i_iva').value;
            //var input_i_retISR = document.getElementById('input_i_retISR').value;
            //var input_i_retIVA = document.getElementById('input_i_retIVA').value;
            //var input_i_Subtotal = document.getElementById('input_i_Subtotal').value;



            // ...
            var ingreso = parseFloat(document.getElementById('Ingreso').value) || 0;
            console.log(ingreso);
            var egreso = parseFloat(document.getElementById('Egreso').value) || 0;
            console.log(egreso);

            var input_e_iva = parseFloat(document.getElementById('input_e_iva').value) || 0;
            var input_e_retISR = parseFloat(document.getElementById('input_e_retISR').value) || 0;
            var input_e_retIVA = parseFloat(document.getElementById('input_e_retIVA').value) || 0;
            var input_e_Subtotal = parseFloat(document.getElementById('input_e_Subtotal').value) || 0;

            var input_i_iva = parseFloat(document.getElementById('input_i_iva').value) || 0;
            var input_i_retISR = parseFloat(document.getElementById('input_i_retISR').value) || 0;
            var input_i_retIVA = parseFloat(document.getElementById('input_i_retIVA').value) || 0;
            var input_i_Subtotal = parseFloat(document.getElementById('input_i_Subtotal').value) || 0;
            // ...


            //document.getElementById('tbx_ingreso').value = document.getElementById('Ingreso_bancario').value;


            $("#morris-donut-chart").html('');
            $("#morris-donut-chart-iva").html('');
            $("#morris-donut-chart-ret-iva").html('');
            $("#morris-donut-chart-ret-isr").html('');
            $("#morris-donut-chart-subtotal").html('');

            // Morris donut chart
            Morris.Donut({
                element: 'morris-donut-chart',
                data: [{
                    label: "Ingreso",
                    value: ingreso,
                }, {
                    label: "Egreso",
                    value: egreso,
                }],
                resize: true,
                colors: ['#58FA58', '#f33155']
            });

            // Morris donut chart IVA
            Morris.Donut({
                element: 'morris-donut-chart-iva',
                data: [{
                    label: "IVA",
                    value: input_i_iva,
                }, {
                    label: "IVA",
                    value: input_e_iva,
                }],
                resize: true,
                colors: ['#58FA58', '#f33155']
            });

            // Morris donut chart retención ISR
            Morris.Donut({
                element: 'morris-donut-chart-ret-isr',
                data: [{
                    label: "Retención ISR",
                    value: input_i_retISR,
                }, {
                    label: "Retención ISR",
                    value: input_e_retISR,
                }],
                resize: true,
                colors: ['#58FA58', '#f33155']
            });

            // Morris donut chart retención IVA
            Morris.Donut({
                element: 'morris-donut-chart-ret-iva',
                data: [{
                    label: "Retención IVA",
                    value: input_i_retIVA,
                }, {
                    label: "Retención IVA",
                    value: input_e_retIVA,
                }],
                resize: true,
                colors: ['#58FA58', '#f33155']
            });

            // Morris donut chart subtotal
            Morris.Donut({
                element: 'morris-donut-chart-subtotal',
                data: [{
                    label: "Subtotal ingreso",
                    value: input_i_Subtotal,
                }, {
                    label: "Subtotal egreso",
                    value: input_e_Subtotal,
                }],
                resize: true,
                colors: ['#58FA58', '#f33155']
            });

        }
    });
}


function ingreso() {

    var periodo = document.getElementById("selectXML").value;
    var ingreso = document.getElementById('tbx_ingreso').value;

    var postData = new FormData();
    postData.append("method", "cargarReporteXMLIngreso_cliente")
    postData.append("periodo", periodo)
    postData.append("ingreso", ingreso)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        cache: false,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",

        success: function (data) {
            showToaster('El ingreso fue guardado correctamente', '', 'success', 'full')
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