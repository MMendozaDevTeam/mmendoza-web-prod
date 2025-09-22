<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_cliente_xml.aspx.vb" Inherits="a_cliente_xml" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <!-- morris CSS -->
    <link href="plugins/bower_components/morrisjs/morris.css" rel="stylesheet">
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
                    <div class="form-group col-md-12 b-r">
                        <button type="button" onclick="generarCuadros()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar cuadros</button>
                        <div class="checkbox checkbox-success checkbox-inline pull-left m-r-10">
                            <input id="pue" type="checkbox">
                            <label for="pue"> Solo PUE </label>
                        </div>
                         <button type="button" onclick="generarDiot()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar Diot</button>    
                        <%--<button type="button" onclick="generaPagos()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar Pagos</button>--%>
                    </div>

                    <%--Generar complemento--%>
                    <div class="form-group col-md-12 b-r">
                        <button type="button" onclick="generarComplementos()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar Pagos</button>
                    </div>

                    <%--Generar complementos desglosados--%>
                    <div class="form-group col-md-12 b-r">
                        <button type="button" onclick="generarComplementosDesglose()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar Pagos Desglose</button>
                    </div>

                     <%--Generar Egreso--%>
                     <div class="form-group col-md-12 b-r">
                         <button type="button" onclick="generarEgresos()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar Notas Credito</button>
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
    </div>
    <!-- /row -->

    <!--Morris JavaScript -->
    <script src="plugins/bower_components/raphael/raphael-min.js"></script>
    <script src="plugins/bower_components/morrisjs/morris.js"></script>


    <script src="javascriptfunctions/a_clientes_xml.js?ver=02.19.2025"></script>

</asp:Content>

