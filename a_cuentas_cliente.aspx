<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_cuentas_cliente.aspx.vb" Inherits="a_cuentas_cliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">RESUMEN DE CUENTAS BANCARIAS DEL CLIENTE <span id="spn_cliente_name"></span></h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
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
    <script src="javascriptfunctions/a_cuentas_clente_banco.js?ver=08.05.2022"></script>
</asp:Content>

