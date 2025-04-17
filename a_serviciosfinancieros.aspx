<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_serviciosfinancieros.aspx.vb" Inherits="a_serviciosfinancieros" %>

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
            <h4 class="page-title">Servcios financieros</h4>
        </div>
    </div>
    <div class="ibox ">
        <div class="text-center ibox-content">
            
            <span>Seleccione un periodo de tiempo para hacer su consulta </span>
            <div style="clear: both;"></div>
            <br />
            <div class="form-group  row">
                <label class="col-sm-1 col-form-label" style="text-align: right;">RFC:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divcliente"></span>
                </div>
            </div>

            <div class="form-group  row">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Cliente:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <span id="divRFC"></span>
                </div>
            </div>

            <div class="form-group  row">
                <label class="col-sm-1 col-form-label" style="text-align: right;">Clasificación:</label>
                <div class="col-sm-11" style="text-align: left;">
                    <select name="tipo" id="tipo" class="form-control">
                        <option value="ingreso">Ingreso</option>
                        <option value="egreso" selected>Egreso</option>
                    </select>
                </div>
            </div>

            <div class="input-group date">
                <span class="input-group-addon">Periodo de </span>
                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                <input type="date" id="fechainicio" class="form-control">

                <span class="input-group-addon">a</span>
                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                <input type="date" id="fechafin" class="form-control">
            </div>
            <div style="clear: both;"></div>
            <br />
            <a class="btn btn-primary btn-sm" style="width: 250px;" onclick="consulta();"><span class="bold" style="color: white !important;">Consultar</span></a>

        </div>
    </div>

    <div class="row" style="margin-top: 20px;">
        <div class="col-md-12">
            <div style="padding: 15px; margin: 5px;">
                <div id="divGrafica"></div>
                <a class="btn btn-primary btn-sm" style="width: 100%;" onclick="actualizar_grafica();"><span class="bold" style="color: white !important; display: none;" id="botongrafica">Actualizar tabla</span></a>
            </div>
            <div class="panel block1" style="padding: 20px;">
                <div class="panel-heading">Resumen</div>
                <div id="divClientesActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_serviciosfinancieros.js?ver=07072022"></script>

</asp:Content>

