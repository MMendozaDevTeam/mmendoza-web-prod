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
        
        /* Estilos para el selector de fechas con detección automática */
        .date-section {
            margin-bottom: 20px;
            padding: 20px;
            background-color: #f8f9fa;
            border-radius: 8px;
            border: 1px solid #e9ecef;
        }
        
        .date-selector {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #dee2e6;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        
        .section-title {
            font-weight: bold;
            color: #495057;
            margin-bottom: 20px;
            font-size: 18px;
            text-align: center;
        }              
        
        @media (max-width: 768px) {
            .buttons-grid {
                grid-template-columns: 1fr;
            }
            .date-section .row {
                margin-left: 0;
                margin-right: 0;
            }
            .date-section [class*="col-"] {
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
                
                <!-- Sección de selector de fechas con detección automática -->
                <div class="date-section">
                    <div class="date-selector">
                        <div class="section-title">
                            <i class="fa fa-calendar"></i> Seleccione Periodo de Consulta
                        </div>
                        <div class="row">
                            <div class="form-group col-md-6">
                                <label for="tbx_fecha_desde">
                                    <i class="fa fa-calendar-o"></i> Fecha desde:
                                </label>
                                <input id="tbx_fecha_desde" type="text" class="datepicker form-control" 
                                       value="" placeholder="Seleccione fecha de inicio">
                            </div>
                            <div class="form-group col-md-6">
                                <label for="tbx_fecha_hasta">
                                    <i class="fa fa-calendar-o"></i> Fecha hasta:
                                </label>
                                <input id="tbx_fecha_hasta" type="text" class="datepicker form-control" 
                                       value="" placeholder="Seleccione fecha final">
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
                                     <i class="fa fa-file-text"></i>&nbsp; Generar Notas Credito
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
        
        // Variable para almacenar el año actual
        var currentYear = new Date().getFullYear();
        
        $(document).ready(function() {
            // Configurar eventos de cambio de fecha
            $('#tbx_fecha_desde, #tbx_fecha_hasta').on('changeDate', function(e) {
                detectDataSource();
            });
            
            // También detectar cambios manuales
            $('#tbx_fecha_desde, #tbx_fecha_hasta').on('blur', function() {
                setTimeout(detectDataSource, 100);
            });
        });
        
        // Función para detectar automáticamente la fuente de datos basada en las fechas
        function detectDataSource() {
            var fechaDesde = $('#tbx_fecha_desde').val();
            var fechaHasta = $('#tbx_fecha_hasta').val();           
            
            if (fechaDesde || fechaHasta) {
                var yearDesde = fechaDesde ? parseInt(fechaDesde.substring(0, 4)) : null;
                var yearHasta = fechaHasta ? parseInt(fechaHasta.substring(0, 4)) : null;
                
                // Determinar si es año actual o años anteriores
                var isCurrentYear = false;
                
                if (yearDesde && yearHasta) {
                    isCurrentYear = (yearDesde >= currentYear && yearHasta >= currentYear);
                } else if (yearDesde) {
                    isCurrentYear = (yearDesde >= currentYear);
                } else if (yearHasta) {
                    isCurrentYear = (yearHasta >= currentYear);
                }                               
            }             
        }
        
        // Función para determinar automáticamente la fuente de datos
        function shouldUseBoveda() {
            var fechaDesde = $('#tbx_fecha_desde').val();
            var fechaHasta = $('#tbx_fecha_hasta').val();
            
            if (!fechaDesde && !fechaHasta) {
                return false; // Default a base de datos si no hay fechas
            }
            
            var yearDesde = fechaDesde ? parseInt(fechaDesde.substring(0, 4)) : currentYear;
            var yearHasta = fechaHasta ? parseInt(fechaHasta.substring(0, 4)) : currentYear;
            
            // Si cualquiera de los años es anterior al actual, usar Bóveda
            return (yearDesde < currentYear || yearHasta < currentYear);
        }
        
        // Funciones wrapper que detectan automáticamente la fuente de datos
        function ejecutarGenerarCuadros() {
            var useBoveda = shouldUseBoveda();
            if (useBoveda) {
                generarCuadrosBoveda();
            } else {
                generarCuadros();
            }
        }
        
        function ejecutarGenerarComplementos() {
            var useBoveda = shouldUseBoveda();
            if (useBoveda) {
                generarComplementosBoveda();
            } else {
                generarComplementos();
            }
        }
        
        function ejecutarGenerarComplementosDesglose() {
            var useBoveda = shouldUseBoveda();
            if (useBoveda) {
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
            var useBoveda = shouldUseBoveda();
            if (useBoveda) {
                generarDiotBoveda();
            } else {
                generarDiot();
            }
        }
        
        function ejecutarGenerarEgresos() {
            var useBoveda = shouldUseBoveda();
            if (useBoveda) {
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
    </script>

</asp:Content>