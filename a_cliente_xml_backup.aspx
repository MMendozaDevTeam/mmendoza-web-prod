<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_cliente_xml.aspx.vb" Inherits="a_cliente_xml" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- morris CSS -->
    <link href="plugins/bower_components/morrisjs/morris.css" rel="stylesheet">
    <style>
        .btn-uniform {
            width: 100%;
            min-height: 45px;
            display: flex;
            align-items: center;
            justify-content: center;
            text-align: center;
            margin-bottom: 0;
        }
        .button-section {
            margin-top: 20px;
            padding: 15px;
            background-color: #f9f9f9;
            border-radius: 5px;
        }
        .buttons-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 15px;
            align-items: start;
        }
        .button-item {
            display: flex;
            align-items: center;
            min-height: 55px;
            margin-bottom: 10px;
        }
        .button-item .btn-uniform {
            flex: 1;
            margin-right: 10px;
        }
        .checkbox-addon {
            flex-shrink: 0;
            white-space: nowrap;
        }
        .left-column, .right-column {
            display: flex;
            flex-direction: column;
        }
        
        /* Estilos para el selector de fechas y toggle unificado */
        .date-toggle-section {
            margin-bottom: 20px;
            padding: 20px;
            background-color: #f8f9fa;
            border-radius: 8px;
            border: 1px solid #e9ecef;
        }
        
        .date-selector {
            background-color: white;
            padding: 15px;
            border-radius: 5px;
            border: 1px solid #dee2e6;
        }
        
        .toggle-section {
            background-color: white;
            padding: 15px;
            border-radius: 5px;
            border: 1px solid #dee2e6;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }
        
        .toggle-switch {
            position: relative;
            display: inline-block;
            width: 60px;
            height: 34px;
        }
        
        .toggle-switch input {
            opacity: 0;
            width: 0;
            height: 0;
        }
        
        .slider {
            position: absolute;
            cursor: pointer;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background-color: #ccc;
            transition: .4s;
            border-radius: 34px;
        }
        
        .slider:before {
            position: absolute;
            content: "";
            height: 26px;
            width: 26px;
            left: 4px;
            bottom: 4px;
            background-color: white;
            transition: .4s;
            border-radius: 50%;
        }
        
        input:checked + .slider {
            background-color: #2196F3;
        }
        
        input:checked + .slider:before {
            transform: translateX(26px);
        }
        
        .toggle-labels {
            display: flex;
            align-items: center;
            gap: 15px;
            justify-content: center;
            margin-bottom: 10px;
        }
        
        .toggle-label {
            font-weight: bold;
            transition: color 0.3s;
            font-size: 14px;
        }
        
        .toggle-label.active {
            color: #2196F3;
        }
        
        .section-title {
            font-weight: bold;
            color: #495057;
            margin-bottom: 15px;
            font-size: 16px;
        }
        
        @media (max-width: 768px) {
            .buttons-grid {
                grid-template-columns: 1fr;
            }
            .date-toggle-section .row {
                margin-left: 0;
                margin-right: 0;
            }
            .date-toggle-section [class*="col-"] {
                padding-left: 5px;
                padding-right: 5px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Resumen de archivos XML</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">                
                
                <!-- Sección unificada: Selector de fechas y Toggle -->
                <div class="date-toggle-section">
                    <div class="row">
                        <!-- Columna izquierda: Selector de fechas -->
                        <div class="col-md-6">
                            <div class="date-selector">
                                <div class="section-title">
                                    <i class="fa fa-calendar"></i> Seleccione Período
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label>Fecha desde:</label>
                                        <input id="tbx_fecha_desde" type="text" class="datepicker form-control" value="" placeholder="Seleccione fecha">
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label>Fecha hasta:</label>
                                        <input id="tbx_fecha_hasta" type="text" class="datepicker form-control" value="" placeholder="Seleccione fecha">
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <!-- Columna derecha: Toggle de fuente de datos -->
                        <div class="col-md-6">
                            <div class="toggle-section">
                                <div class="section-title">
                                    <i class="fa fa-database"></i> Fuente de Datos
                                </div>
                                <div class="toggle-labels">
                                    <span id="labelBaseDatos" class="toggle-label active">Año Actual</span>
                                    <label class="toggle-switch">
                                        <input type="checkbox" id="toggleDataSource">
                                        <span class="slider"></span>
                                    </label>
                                    <span id="labelBoveda" class="toggle-label">2024 y Anterior</span>
                                </div>
                                <small class="text-muted text-center">
                                    <i class="fa fa-info-circle"></i> 
                                    Activa el interruptor para reportes del 2024 y anteriores
                                </small>
                            </div>
                        </div>
                    </div>
                    
                    <!-- Contador de CFDIs (se muestra después de generar reportes) -->
                    <div class="row">
                        <div class="col-md-12">
                            <h2 id="cfdisCount" style="display:none;margin: 15px 0 0 0;text-align: center;color: #28a745;"></h2>
                        </div>
                    </div>
                </div>

                <!-- Sección de botones reorganizada con CSS Grid -->
                <div class="button-section">
                    <div class="buttons-grid">
                        <!-- Columna izquierda -->
                        <div class="left-column">
                            <!-- Primera fila: Generar Cuadros + Checkbox Solo PUE -->
                            <div class="button-item">
                                <button type="button" onclick="ejecutarGenerarCuadros()" class="btn btn-success waves-effect waves-light btn-uniform">
                                    <i class="fa fa-table"></i>&nbsp; Generar Cuadros
                                </button>
                                <div class="checkbox checkbox-success checkbox-addon">
                                    <input id="pue" type="checkbox">
                                    <label for="pue" style="font-weight: normal; margin-left: 5px;"> 
                                        <i class="fa fa-check-square-o"></i>&nbsp; Solo PUE 
                                    </label>
                                </div>
                            </div>
                            
                            <div class="button-item">
                                <button type="button" onclick="ejecutarGenerarComplementos()" class="btn btn-success waves-effect waves-light btn-uniform">
                                    <i class="fa fa-credit-card"></i>&nbsp; Generar Pagos
                                </button>
                            </div>

                             <div class="button-item">
                                 <button type="button" onclick="ejecutarGenerarComplementosDesglose()" class="btn btn-success waves-effect waves-light btn-uniform">
                                     <i class="fa fa-list-alt"></i>&nbsp; Generar Pagos Desglose
                                 </button>
                             </div>
                            
                           
                        </div>
                        
                        <!-- Columna derecha -->
                        <div class="right-column">

                            <%--Butón oculto para mantener alineación--%>
                            <div class="button-item" style="visibility: hidden;">
                                <button type="button" onclick="" class="btn btn-success waves-effect waves-light btn-uniform">
                                    <i class="fa fa-file-excel-o"></i>&nbsp; 
                                </button>
                            </div>

                            <div class="button-item">
                                <button type="button" onclick="ejecutarGenerarDiot()" class="btn btn-success waves-effect waves-light btn-uniform">
                                    <i class="fa fa-file-excel-o"></i>&nbsp; Generar DIOT
                                </button>
                            </div>

                             <div class="button-item">
                                 <button type="button" onclick="ejecutarGenerarEgresos()" class="btn btn-success waves-effect waves-light btn-uniform">
                                     <i class="fa fa-file-text"></i>&nbsp; Generar Notas Crédito
                                 </button>
                             </div>

                            
                            <!-- Espacio para mantener alineación -->
                            <div class="button-item">
                                <!-- Espacio vacío para alineación -->
                            </div>
                        </div>
                    </div>
                </div>

                <a id="myLink" style="display:none" class="btn btn-success waves-effect">De click para bajar el documento</a>

                <div class="row"><p></p></div>
                <div id="divCuadroResumen" class="table-responsive">                    
                </div>

                <div class="row"><p></p></div>
                <div id="contenedorFormulario"></div>                 
            </div>

            <div class="row">
                <div class="col-md-6"><div id="morris-donut-chart-iva8" style="height: 300px; padding-top: 15px;"></div></div>
                <div class="col-md-6"><div id="morris-donut-chart-iva16" style="height: 300px; padding-top: 15px;"></div></div>
            </div>

            <div class="row">
                <div class="col-md-4"><div id="morris-donut-chart-ret-iva" style="height: 300px; padding-top: 15px;"></div></div>
                <div class="col-md-4"><div id="morris-donut-chart-ret-isr" style="height: 300px; padding-top: 15px;"></div></div>   
                <div class="col-md-4"><div id="morris-donut-chart" style="height: 300px; padding-top: 15px;"></div></div>                   
            </div>

        </div>
    </div>
    
    <!-- /row -->

    <!--Morris JavaScript -->
    <script src="plugins/bower_components/raphael/raphael-min.js"></script>
    <script src="plugins/bower_components/morrisjs/morris.js"></script>

    <script src="javascriptfunctions/a_clientes_xml.js?ver=02.19.2025"></script>
    
    <script>        
        // Script para manejar el toggle de fuente de datos
        $(document).ready(function() {
            $('#toggleDataSource').change(function() {
                updateToggleLabels();
            });
            
            // Inicializar labels
            updateToggleLabels();
        });
        
        function updateToggleLabels() {
            var isBovedaSelected = $('#toggleDataSource').is(':checked');
            
            if (isBovedaSelected) {
                $('#labelBaseDatos').removeClass('active');
                $('#labelBoveda').addClass('active');
            } else {
                $('#labelBaseDatos').addClass('active');
                $('#labelBoveda').removeClass('active');
            }
        }
        
        // Funciones wrapper que detectan la fuente de datos seleccionada
        function ejecutarGenerarCuadros() {
            var isBovedaSelected = $('#toggleDataSource').is(':checked');
            if (isBovedaSelected) {
                generarCuadrosBoveda();
            } else {
                generarCuadros();
            }
        }
        
        function ejecutarGenerarComplementos() {
            var isBovedaSelected = $('#toggleDataSource').is(':checked');
            if (isBovedaSelected) {
                generarComplementosBoveda();
            } else {
                generarComplementos();
            }
        }
        
        function ejecutarGenerarComplementosDesglose() {
            var isBovedaSelected = $('#toggleDataSource').is(':checked');
            if (isBovedaSelected) {
                // La función para desglose en Boveda ya existe en el JS
                generarComplementosDesglose();
            } else {
                // Crear función para base de datos si no existe
                if (typeof generarComplementosDesgloseBaseDatos === 'function') {
                    generarComplementosDesgloseBaseDatos();
                } else {
                    showToaster('Función de desglose para base de datos no implementada', 'Información', 'info', 'center');
                }
            }
        }
        
        function ejecutarGenerarDiot() {
            var isBovedaSelected = $('#toggleDataSource').is(':checked');
            if (isBovedaSelected) {
                generarDiotBoveda();
            } else {
                generarDiot();
            }
        }
        
        function ejecutarGenerarEgresos() {
            var isBovedaSelected = $('#toggleDataSource').is(':checked');
            if (isBovedaSelected) {
                // Crear función para Boveda si no existe
                if (typeof generarEgresosBoveda === 'function') {
                    generarEgresosBoveda();
                } else {
                    showToaster('Función de egresos para Bóveda no implementada', 'Información', 'info', 'center');
                }
            } else {
                generarEgresos();
            }
        }

        //Falta egresos y pagos desglose en base datos 
    </script>

</asp:Content>

