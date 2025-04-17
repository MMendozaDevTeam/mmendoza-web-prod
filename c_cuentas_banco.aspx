<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="false" CodeFile="c_cuentas_banco.aspx.vb" Inherits="c_cuentas_banco" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div id="belvo"></div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <div class="panel-heading">RESUMEN DE CUENTAS BANCARIAS
                    <button type="button" onclick="abrilWidget();" class="btn btn-success pull-right"><i class="fa fa-plus"></i> Vincular Cuenta</button>
                </div>
                <hr />
                <div id="div_cuentas"></div>                
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="myModalMovimientos" tabindex="-1" role="dialog"  aria-hidden="true">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                        <h4 class="modal-title">Movimientos</h4>                    
                    </div>
                    <div class="modal-body">
                        <div id="divMovimientosCuenta" class="table-responsive"></div>
                    </div>
                    <div class="modal-footer">                            
                        <button type="button" class="btn btn-white" data-dismiss="modal">Cerrar</button>
                    </div>
                </div>
            </div>
        </div>

    <!-- /row -->
    <script src="https://cdn.belvo.io/belvo-widget-1-stable.js" async></script>
    <script src="javascriptfunctions/c_cuentas_banco.js?ver=08.05.2022"></script>
</asp:Content>

