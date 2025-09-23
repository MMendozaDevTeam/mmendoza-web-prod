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
        @media (max-width: 768px) {
            .buttons-grid {
                grid-template-columns: 1fr;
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
                <p>Seleccione Periodo</p>
                
                <div class="row">
                    <div class="form-group col-md-3 b-r">
                        <label>Fecha desde:</label>
                        <input id="tbx_fecha_desde" type="text" class="datepicker form-control" value="">
                    </div>
                    <div class="form-group col-md-3 b-r">
                        <label>Fecha hasta:</label>
                        <input id="tbx_fecha_hasta" type="text" class="datepicker form-control" value="">
                    </div>
                    <h2 id="cfdisCount" style="display:none;margin: 0;display: flex;justify-content: center;"></h2>
                </div>

                <!-- Sección de botones reorganizada con CSS Grid -->
                <div class="button-section">
                    <div class="buttons-grid">
                        <!-- Columna izquierda -->
                        <div class="left-column">
                            <!-- Primera fila: Generar Cuadros + Checkbox Solo PUE -->
                            <div class="button-item">
                                <button type="button" onclick="generarCuadros()" class="btn btn-success waves-effect waves-light btn-uniform">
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
                                <button type="button" onclick="generarComplementos()" class="btn btn-success waves-effect waves-light btn-uniform">
                                    <i class="fa fa-credit-card"></i>&nbsp; Generar Pagos
                                </button>
                            </div>

                             <div class="button-item">
                                 <button type="button" onclick="generarComplementosDesglose()" class="btn btn-success waves-effect waves-light btn-uniform">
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
                                <button type="button" onclick="generarDiot()" class="btn btn-success waves-effect waves-light btn-uniform">
                                    <i class="fa fa-file-excel-o"></i>&nbsp; Generar Diot
                                </button>
                            </div>

                             <div class="button-item">
                                 <button type="button" onclick="generarEgresos()" class="btn btn-success waves-effect waves-light btn-uniform">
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

</asp:Content>

