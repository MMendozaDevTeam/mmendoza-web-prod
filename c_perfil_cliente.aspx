<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="false" CodeFile="c_perfil_cliente.aspx.vb" Inherits="c_perfil_cliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <h2>Actualizar información</h2>

    <div class="product-img">
        <img id="foto_usuario" src="img/user.png">
        <div style="clear: both; height: 10px;"></div>
        <div class="fileupload btn btn-info waves-effect waves-light">
            <span><i class="ion-upload m-r-5"></i>Actualizar imagen</span>
            <input type="file" class="upload" onchange="guardar_foto();" id="file_foto_usuario">
        </div>
    </div>

    <br />

    <div class="form-group">
        <label class="col-md-12">Nueva contraseña</label>
        <div class="col-md-12">
            <input id="tbx_password" type="password" class="form-control">
        </div>
    </div>
    <div class="form-group">
        <label class="col-md-12">Confirme nueva contraseña</label>
        <div class="col-md-12">
            <input id="tbx_password2" type="password" class="form-control">
        </div>
    </div>
    <div style="clear:both; margin-top:15px;"></div>
    <br />
    <br />
    <div id="divMsg"></div>
    <button id="btn_actualizarEmpleado" type="button" onclick="actualizarEmpleado()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Actualizar contraseña</button>
    
    <script src="javascriptfunctions/c_perfil_cliente.js?ver=03.02.2022"></script>
</asp:Content>

