<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_usuario.aspx.vb" Inherits="a_usuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">ACTUALIZAR USUARIO</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel" style="padding: 20px;">
                
                <div class="row">
                    
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-horizontal">
                                    <div class="form-group">
                                        <label class="col-md-12">Nombre(s)<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <input id="tbx_nombre" type="text" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Apellido paterno<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <input id="tbx_apellido_p" type="text" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Apellido materno<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <input id="tbx_apellido_m" type="text" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12" for="example-email">Correo electrónico <span class="help">e.g. "example@gmail.com"</span></label>
                                        <div class="col-md-12">
                                            <input type="email" id="tbx_email" class="form-control" >
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Puesto<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <input type="text" id="tbx_puesto" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-12">Perfil</label>
                                        <div class="col-sm-12">
                                            <select id="ddl_perfil" class="form-control">
                                                <option value="-">Seleccione...</option>
                                                <option value="Administrador">Administrador</option>
                                                <option value="Archivo">Archivo</option>
                                                <option value="Cobranza">Cobranza</option>
                                                <option value="Editor">Editor</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Nombre de usuario<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <input id="tbx_usuario" type="text" class="form-control" disabled>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Nueva contraseña</label>
                                        <div class="col-md-12">
                                            <input id="tbx_password" type="password" class="form-control" >
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Confirme nueva contraseña</label>
                                        <div class="col-md-12">
                                            <input id="tbx_password2" type="password" class="form-control" >
                                        </div>
                                    </div>
                                    <div id="divMsg"></div>
                                    <button id="btn_actualizarEmpleado" type="button" onclick="actualizarEmpleado()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Salvar cambios</button>
                                    <%--<button type="submit" class="btn btn-inverse waves-effect waves-light">Cancelar</button>--%>


                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                               
            </div>

            <div class="panel" style="padding: 20px;">
                <div class="panel-heading">Acceso a páginas
                    <a href="#" class="pull-right btn btn-sm btn-success" onclick="cargarEmpleadoNoAccessPages()" data-toggle="modal" data-target="#myModalAccesoPagina">Agregar acceso a página</a>
                </div> 
                
                <div class="row">
                    <div id="divTablaDePaginas" class="table-responsive">

                    </div>
                </div>
                               
            </div>

            <div class="panel" style="padding: 20px;">
                <div class="panel-heading">Acceso a funciones
                    <a href="#" class="pull-right btn btn-sm btn-success" onclick="cargarEmpleadoNoAccessFunctions()" data-toggle="modal" data-target="#myModalAccesoFuncion">Agregar acceso a funcionalidad</a>
                </div> 
                
                <div class="row">
                    <div id="divTablaDeFunciones" class="table-responsive">

                    </div>
                    
                </div>
                               
            </div>
        </div>
    </div>
    
    
    <div class="modal inmodal fade" id="myModalAccesoPagina" tabindex="-1" role="dialog"  aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Nuevo acceso a página</h4>                    
                </div>
                <div class="modal-body">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-md-2 control-label">Página</label>
                            <div id="divPaginas" class="col-md-10">
                                
                            </div>
                        </div>
                        
                    </div>
                    <div id="divMsgAddPageAccess"></div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" id="btn_addPageAccess" onclick="addPageAccessToEmpleado()" class="btn btn-primary"><i class="fa fa-save"></i> Guardar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal inmodal fade" id="myModalAccesoFuncion" tabindex="-1" role="dialog"  aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Nuevo acceso a funcion</h4>                    
                </div>
                <div class="modal-body">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-md-2 control-label">Funcion</label>
                            <div id="divFunciones" class="col-md-10">
                                
                            </div>
                        </div>
                        
                    </div>
                    <div id="divMsgAddFunctionAccess"></div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" id="btn_addFunctionAccess" onclick="addFunctionAccessToEmpleado()" class="btn btn-primary"><i class="fa fa-save"></i> Guardar</button>
                </div>
            </div>
        </div>
    </div>
    

    <script src="javascriptfunctions/a_usuario.js?ver=03.02.2022"></script>

</asp:Content>

