<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_serviciosfinancierosdetalles.aspx.vb" Inherits="a_serviciosfinancierosdetalles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" src="js/highcharts/code/highcharts.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/data.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/series-label.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/exporting.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/export-data.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/drilldown.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Detalle de Servicios financieros</h4>
        </div>
    </div>
    <div class="ibox ">
        <div class="text-center ibox-content">
            <div class="form-group  row">
                <label class="col-sm-1 col-form-label" style="text-align: right;">RFC:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divcliente"></span>
                </div>
            </div>

            <div class="form-group  row" style="margin-top:-20px;">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Cliente:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divRFC"></span>
                </div>
            </div>

            <div class="form-group  row" style="margin-top:-20px;">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Clasificación:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divClasificacion"></span>
                </div>
            </div>

            <div class="form-group  row" style="margin-top:-20px;">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Clave:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divclave"></span>
                </div>
            </div>

            <div class="form-group  row" style="margin-top:-20px;">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Descripción:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divclavedescripcion"></span>
                </div>
            </div>

            <div class="form-group  row" style="margin-top:-20px;">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Periodo:</label>
                <div class="col-sm-11" style="text-align: left;">
                    del  &nbsp;&nbsp; <span id="divinicio"></span>&nbsp;&nbsp; al  &nbsp;&nbsp; 
                    <span id="divfin"></span>
                </div>
            </div>

            <div class="form-group  row" style="margin-top:-20px;">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Inversión:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divinversion"></span>
                </div>
            </div>

        </div>
    </div>

    <div class="row" style="margin-top: 20px;">
        <div class="col-md-12">

            <div class="panel block1" style="padding: 20px;">
                <div style="padding: 15px; margin: 5px; ">
                    <div id="divGrafica"></div>
                </div>
                <div style="padding: 15px; margin: 5px; ">
                    <div id="divPorcentaje"></div>
                </div>
                <div style="padding: 15px; margin: 5px; ">
                    <div id="divGraficaEmisor"></div>
                </div>
                <div class="panel-heading"style="padding: 20px;">Resumen</div>
                <div id="divClientesActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_serviciosfinancierosdetalles.js?ver=250620222"></script>
</asp:Content>

