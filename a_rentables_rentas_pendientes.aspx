<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_rentables_rentas_pendientes.aspx.cs" Inherits="a_clientes_agregar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="plugins/bower_components/datatables/media/css/dataTables.bootstrap.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">RENTAS CON PAGOS PENDIENTES</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <div class="pull-right">
                    <button type="button" data-toggle="modal" data-target="#generarRentasPendientesModal" class="btn btn-danger">Generar rentas pendientes</button>
                </div>
                <hr />
                <div id="divRentasPagosPendientes" class="table-responsive">
                </div>
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="myModalNuevoPagoModal" tabindex="-1" role="dialog"  aria-hidden="true">
            <div class="modal-dialog modal-md">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                        <h4 class="modal-title">Nuevo pago</h4>                    
                    </div>
                    <div class="modal-body">
                        <div class="form-horizontal">
                            <div class="form-group">
                                <label class="col-lg-4 control-label">Monto</label>
                                <div class="col-lg-8">
                                    <input type="number" id="tbx_monto" class="form-control" />
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-4 control-label">Forma de pago</label>
                                <div class="col-lg-8">
                                    <select id="ddl_metodo_pago" class="form-control">
                                        <option value="-">Seleccione...</option>
                                        <option value="Efectivo">Efectivo</option>
                                        <option value="Transferencia">Transferencia</option>
                                        <option value="Cheque">Cheque</option>
                                        <option value="Tarjeta Credito/Debito">Tarjeta Credito/Debito</option>
                                    </select>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-4 control-label"># de Referencia</label>
                                <div class="col-lg-8">
                                    <input type="text" id="tbx_referencia" class="form-control" />
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-4 control-label">Notas</label>
                                <div class="col-lg-8">
                                    <textarea id="tbx_notas" rows="4" class="form-control"></textarea>
                                </div>
                            </div>                            
                        </div>
                        <div id="divMsgPago"></div>
                    </div>
                    <div class="modal-footer">                            
                        <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                        <button type="button" id="btn_nuevoPago" onclick="nuevoPagoDeRenta()" class="btn btn-success"><i class="fa fa-save"></i> Guardar</button>
                    </div>
                </div>
            </div>
        </div>

    <div class="modal inmodal fade" id="myModalPagosDeRentaModal" tabindex="-1" role="dialog"  aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Pagos</h4>                    
                </div>
                <div class="modal-body">
                    <div id="divPagosDeRenta" class="table-responsive"></div>
                </div>
                <div class="modal-footer">                            
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="myModalDatosRentaModal" tabindex="-1" role="dialog"  aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Registro de renta</h4>                    
                </div>
                <div class="modal-body">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-md-4 control-label">Monto de renta</label>
                            <div class="col-md-8">
                                <input id="tbx_editar_monto_renta" type="number" class="form-control">
                            </div>
                        </div>                         
                    </div>
                    <div id="divMsgEditarRenta"></div>
                </div>
                <div class="modal-footer">                            
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cerrar</button>
                    <button type="button" id="btn_editarRenta" onclick="editarRenta()" class="btn btn-primary"><i class="fa fa-save"></i> Guardar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="generarRentasPendientesModal" tabindex="-1" role="dialog"  aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Generador de rentas pendientes</h4>                    
                </div>
                <div class="modal-body">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-md-5 control-label">Seleccione la fecha deseada:</label>
                            <div class="col-md-6">
                                <input id="tbx_fecha_rentas" type="text" class="form-control datepicker">
                            </div>
                        </div>                         
                    </div>
                </div>
                <div class="modal-footer">                            
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cerrar</button>
                    <button type="button" onclick="generarRentasPendientes()" class="btn btn-primary"><i class="fa fa-cog"></i> Generar</button>
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_rentables_rentas_pendientes.js?ver=03.02.2022"></script>
</asp:Content>


