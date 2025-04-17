<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_usuarios_agregar.aspx.cs" Inherits="a_usuarios_agregar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Agregar un nuevo usuario</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">
        <div class="col-sm-12">
            <div class="white-box">
                <p class="text-muted m-b-30 font-13">Favor de ingresar la siguiente información </p>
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
                            <input type="email" id="tbx_email" class="form-control">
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
                            <input id="tbx_usuario" type="text" class="form-control">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Contraseña</label>
                        <div class="col-md-12">
                            <input id="tbx_password" type="password" class="form-control">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Confirme contraseña</label>
                        <div class="col-md-12">
                            <input id="tbx_password2" type="password" class="form-control">
                        </div>
                    </div>
                    <div id="divMsg"></div>
                    <button id="btn_crearEmpleado" type="button" onclick="crearEmpleado()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Guardar información</button>
                    <%--<button type="submit" class="btn btn-inverse waves-effect waves-light">Cancelar</button>--%>

                    <div style="clear: both; height: 15px;"></div>

                </div>
            </div>
        </div>
    </div>
    <!-- /.row -->

    <script src="javascriptfunctions/a_usuarios_agregar.js?ver=03.02.2022"></script>
</asp:Content>
