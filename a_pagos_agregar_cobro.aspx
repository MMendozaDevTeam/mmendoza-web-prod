<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_pagos_agregar_cobro.aspx.cs" Inherits="a_clientes_agregar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Nuevo cobro</h4>
        </div>
    </div>
  <!-- .row -->
    <div class="row">
        <div class="col-sm-12">
            <div class="white-box">
                <p class="text-muted m-b-30 font-13">Favor de ingresar la siguiente información </p>
                <div class="form-horizontal">

                    <div class="form-group">
                        <label class="col-md-12">Cliente<span class="help"> </span><span style="color:red;">*</span></label>
                        <div class="col-md-12">
                            <input type="text" id="tbx_cliente" class="form-control">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Mes de cobro<span class="help"> </span> <span style="color:red;">*</span></label>
                        <div class="col-md-12">
                            <select id="ddl_mes_cobro" class="form-control">
                                <option value="-">Seleccione...</option>
                            </select>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Monto $<span style="color:red;">*</span></label>
                        <div class="col-md-12">
                            <input type="number" id="tbx_monto" class="form-control">
                        </div>
                    </div>
                    <div id="divPagosAfavor">
                    </div>
                    <div class="form-group">
                        <label class="col-sm-12">Factura PDF:</label>
                        <div class="col-sm-12">
                            <input type="file" id="facturaPDF" class="form-control" />
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-sm-12">Factura XML:</label>
                        <div class="col-sm-12">
                            <input type="file" id="facturaXML" class="form-control" />
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">Notas</label>
                        <div class="col-md-12">
                            <textarea id="tbx_notas" rows="5" class="form-control"></textarea>
                        </div>
                    </div>
                    
                    <div id="divMsg"></div>
                    <button id="btn_nuevoCobro" type="button" onclick="nuevoCobro()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Salvar Cobro</button>
                    <div style="clear:both;"></div>

                </div>
            </div>
        </div>
    </div>
    <!-- /.row -->
    <script src="javascriptfunctions/a_pagos_agregar_cobro.js?ver=03.02.2022"></script>
</asp:Content>


