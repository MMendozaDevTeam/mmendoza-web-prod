<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_rentables.aspx.cs" Inherits="a_clientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">PRODUCTOS DE ALQUILER</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <div id="divRentablesActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>
    <!-- /row -->

    <div class="modal inmodal fade" id="myModalNuevoEgresoModal" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Nuevo egreso</h4>
                </div>
                <div class="modal-body">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Concepto</label>
                            <div class="col-lg-8">
                                <input type="text" id="tbx_concepto" class="form-control" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Fecha:</label>
                            <div class="col-lg-8">
                                <input type="text" class="form-control datepicker" placeholder="mm/dd/yyyy" id="txb_fecha">
                                <span class="input-group-addon"><i class="icon-calender"></i></span>
                            </div>

                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Monto</label>
                            <div class="col-lg-8">
                                <input type="number" id="tbx_monto" class="form-control" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Comentario:</label>
                            <div class="col-lg-8">
                                <input type="text" id="tbx_comentario" class="form-control" />
                            </div>
                        </div>
                    </div>
                    <div id="divMsgEgreso"></div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" id="btn_nuevoEgreso" onclick="nuevoEgreso()" class="btn btn-success"><i class="fa fa-save"></i> Guardar</button>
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
                            <label class="col-lg-4 control-label">Fecha que corresponde a la renta de este pago:</label>
                            <div class="col-lg-8">
                                <input type="text" class="form-control datepicker" placeholder="mm/dd/yyyy" id="txb_fecha_inicio">
                                <span class="input-group-addon"><i class="icon-calender"></i></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Monto</label>
                            <div class="col-lg-8">
                                <input type="number" id="tbx_monto_pago" class="form-control" />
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
                                <input type="text" id="tbx_referencia_pago" class="form-control" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Notas</label>
                            <div class="col-lg-8">
                                <textarea id="tbx_notas_pago" rows="4" class="form-control"></textarea>
                            </div>
                        </div>                            
                    </div>
                    <div id="divMsgPago"></div>
                </div>
                <div class="modal-footer">                            
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" id="btn_nuevoPago" onclick="nuevoPagoDeRentable()" class="btn btn-success"><i class="fa fa-save"></i> Guardar</button>
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_rentables.js?ver=03.02.2022"></script>
        
</asp:Content>


