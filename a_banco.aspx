<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_banco.aspx.vb" Inherits="a_banco" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Clientes</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <div class="panel-heading">
                    <div class="pull-right">
                        <button type='button' class='btn btn-success btn-rounded' data-toggle="modal" data-target="#myModalNuevoCliente">Nuevo Cliente</button>
                    </div>
                </div>
                <div id="divClientesActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="myModalNuevoCliente" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Nuevo cliente</h4>                    
                </div>
                <div class="modal-body">
                    <p class="m-b-30 font-13">Favor de ingresar la siguiente información </p>
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-md-12">Nombre Cliente</label>
                            <div class="col-md-12">
                                <input id="tbx_name" type="text" class="form-control" placeholder="Juan Perez Garcia">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-md-12">Usuario</label>
                            <div class="col-md-12">
                                <input id="tbx_username" type="text" class="form-control" placeholder="juan.perez">
                                <small>Sin espacios y 50 caracteres maximo</small>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-md-12">Contraseña</label>
                            <div class="col-md-12">
                                <input id="tbx_password" type="password" class="form-control">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-md-12">Verificar contraseña</label>
                            <div class="col-md-12">
                                <input id="tbx_password2" type="password" class="form-control">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-md-12">Saldo inicial</label>
                            <div class="col-md-12">
                                <input id="tbx_monto" type="number" class="form-control">
                            </div>
                        </div>                       

                        <div id="divMsg"></div>
                        
                    </div>
                </div>
                <div class="modal-footer">                            
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" onclick="crearClienteBancoMmendoza()" class="btn btn-success"><i class="fa fa-save"></i> Salvar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="myModalNuevoDepositoModal" tabindex="-1" role="dialog"  aria-hidden="true">
            <div class="modal-dialog modal-md">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                        <h4 class="modal-title">Nuevo Depósito</h4>                    
                    </div>
                    <div class="modal-body">
                        <div class="form-horizontal">
                            <div class="form-group">
                                <label class="col-lg-4 control-label">Monto</label>
                                <div class="col-lg-8">
                                    <input type="number" id="tbx_deposito_monto" class="form-control" />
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
                        </div>
                        <div id="divMsgPago"></div>
                    </div>
                    <div class="modal-footer">                            
                        <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                        <button type="button" id="btn_nuevoDeposito" onclick="nuevoDeposito()" class="btn btn-success"><i class="fa fa-save"></i> Guardar</button>
                    </div>
                </div>
            </div>
        </div>

    <div class="modal inmodal fade" id="myModalNuevoRetiroModal" tabindex="-1" role="dialog"  aria-hidden="true">
            <div class="modal-dialog modal-md">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                        <h4 class="modal-title">Nuevo Retiro</h4>                    
                    </div>
                    <div class="modal-body">
                        <div class="form-horizontal">
                            <div class="form-group">
                                <label class="col-lg-4 control-label">Monto</label>
                                <div class="col-lg-8">
                                    <input type="number" id="tbx_retiro_monto" class="form-control" />
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-4 control-label"># de Referencia</label>
                                <div class="col-lg-8">
                                    <input type="text" id="tbx_retiro_referencia" class="form-control" />
                                </div>
                            </div>
                        </div>
                        <div id="divMsgRetiro"></div>
                    </div>
                    <div class="modal-footer">                            
                        <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                        <button type="button" id="btn_nuevoRetiro" onclick="nuevoRetiro()" class="btn btn-success"><i class="fa fa-save"></i> Guardar</button>
                    </div>
                </div>
            </div>
        </div>

    <div class="modal inmodal fade" id="myModalMovimientosModal" tabindex="-1" role="dialog"  aria-hidden="true">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                        <h4 class="modal-title">Movimientos</h4>                    
                    </div>
                    <div class="modal-body">
                        <div id="divMovimientos" class="table-responsive"></div>
                    </div>
                    <div class="modal-footer">                            
                        <button type="button" class="btn btn-white" data-dismiss="modal">Cerrar</button>
                    </div>
                </div>
            </div>
        </div>

    <!-- /row -->
    <script src="javascriptfunctions/a_banco.js?ver=03.02.2022"></script>
</asp:Content>

