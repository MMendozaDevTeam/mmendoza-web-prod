<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_rentables_pagos.aspx.vb" Inherits="a_rentables_pagos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">REPORTE DE PAGOS (PRODUCTOS DE ALQUILER)</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">

        <div class="col-md-12 col-xs-12">
            <div class="white-box">
                <div class="row">
                    <div class="form-group col-md-3 b-r">
                        <label>Fecha desde:</label>
                        <input id="tbx_fecha_desde" type="text" class="datepicker form-control" value="">
                    </div>
                    <div class="form-group col-md-3 b-r">
                        <label>Fecha hasta:</label>
                        <input id="tbx_fecha_hasta" type="text" class="datepicker form-control" value="">
                    </div>
                    <div class="form-group col-md-3 b-r">
                        <label>Clasificacion</label>
                        <select class="form-control" id="ddl_clasificacion">
                            <option value="TODOS">TODOS</option>
                            <option value="AUTOS">AUTOS</option>
                            <option value="FOODTRUCKS">FOODTRUCKS</option>
                        </select>
                        
                    </div>
                    <div class="form-group col-md-3 b-r">
                        <label>Producto:</label>
                        <select class="form-control" id="ddl_productos">
                            <option value="TODOS">TODOS</option>                            
                        </select>
                    </div>
                    <div class="form-group col-md-12 b-r">
                        <button type="button" onclick="generarReportePagosRentas()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar reporte</button>    
                    </div>
                </div>                
            </div>
        </div>
    </div>
    <!-- /.row -->
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 5px;">
                <div id="divReportePagosRentasTable" class="table-responsive">
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_rentables_pagos.js?ver=03.02.2022"></script>

</asp:Content>

