<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_pagos.aspx.vb" Inherits="a_pagos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Reporte de Pagos</h4>
        </div>
    </div>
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
                        <label class="col-md-12">Cliente:</label>
                        <div class="col-md-12">
                            <input type="text" id="tbx_cliente" class="form-control">
                        </div>
                    </div>                    
                    <div class="form-group col-md-12 b-r">
                        <button type="button" onclick="generarReportePagosRealizados()" class="pull-left btn btn-success waves-effect waves-light m-r-10">Generar reporte</button>    
                    </div>
                </div>                
            </div>
        </div>
    </div>
    <!-- /.row -->
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 5px;">
                <div id="divReportePagosRealizadosTable" class="table-responsive">
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_pagos.js?ver=03.02.2022"></script>

</asp:Content>

