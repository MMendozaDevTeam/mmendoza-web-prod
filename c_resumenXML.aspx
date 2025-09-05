<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="false" CodeFile="c_resumenXML.aspx.vb" Inherits="c_resumenXML" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<!-- morris CSS -->
    <link href="plugins/bower_components/morrisjs/morris.css" rel="stylesheet">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <div class="panel-heading">RESUMEN DE INGRESOS Y EGRESOS</div>

                <p>Periodo</p>
                <div id="divselectActivos" ></div>

                
                <div class="row">
                    <div class="col-md-4"><div id="morris-donut-chart-iva" style="height: 150px; padding-top: 15px;"></div></div>
                    <div class="col-md-4"><div id="morris-donut-chart-ret-iva" style="height: 150px; padding-top: 15px;"></div></div>
                    <div class="col-md-4"><div id="morris-donut-chart-ret-isr" style="height: 150px; padding-top: 15px;"></div></div>
                </div>

                 <div class="row">
                    <div class="col-md-4"><div id="morris-donut-chart-subtotal" style="height: 150px; padding-top: 15px;"></div></div>
                    <div class="col-md-4"><div id="morris-donut-chart" style="height: 150px; padding-top: 15px;"></div></div>
                    <div class="col-md-4">

                        <%--<div class="form-group">
                        <label class="col-md-12">Ingreso</label>
                        <div class="col-md-12">
                            <input id="tbx_ingreso" type="number" class="form-control" value="" onchange="ingreso()">
                        </div>
                    </div>--%>

                    </div>
                </div>

                <div style="width:100%; height:50px;"></div>


                <div id="divXMLActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>
    <!-- /row -->

    <!--Morris JavaScript -->
    <script src="plugins/bower_components/raphael/raphael-min.js"></script>
    <script src="plugins/bower_components/morrisjs/morris.js"></script>


    <script src="javascriptfunctions/c_resumenXML.js?ver=03.24.2022"></script>

</asp:Content>

