<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_cliente.aspx.vb" Inherits="a_cliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Actualizar Cliente</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">
        <div class="col-sm-12">
            <div class="white-box">
                <p class="text-muted m-b-30 font-13">Favor de ingresar la siguiente información </p>
                <div class="form-horizontal">

                    <div class="form-group">
                        <label class="col-md-12">Nombre<span class="help"> </span><span style="color:red;">*</span></label>
                        <div class="col-md-12">
                            <input id="tbx_name" type="text" class="form-control" value="">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">RFC<span class="help"> </span> <span style="color: red;" id="rfcObligatorio">*</span> </label>
                        <div class="col-md-12">
                            <input id="tbx_rfc" type="text" class="form-control" value="" disabled>
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">CIEC<span class="help"> </span></label>
                        <div class="col-md-12">
                            <input id="tbx_ciec" type="text" class="form-control" placeholder="CIEC" value="">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">FIEL<span class="help"> </span></label>
                        <div class="col-md-12">
                            <input id="tbx_fiel" type="text" class="form-control" placeholder="FIEL" value="">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">Archivo .key<span class="help"> </span></label>
                        <div class="col-md-12">
                            <input id="file_key" type="file" class="form-control" accept=".key">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">Archivo .cer<span class="help"> </span></label>
                        <div class="col-md-12">
                            <input id="file_cer" type="file" class="form-control" accept=".cer">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12" for="example-email">Correo electrónico (Opción 1) <span style="color:red;">*</span> <span class="help">e.g. "example@gmail.com"</span></label>
                        <div class="col-md-12">
                            <input type="email" id="tbx_email1" name="example-email" class="form-control" placeholder="Email" >
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12" for="example-email">Correo electrónico (Opción 2) <span class="help">e.g. "example@gmail.com"</span></label>
                        <div class="col-md-12">
                            <input type="email" id="tbx_email2" name="example-email" class="form-control" placeholder="Email" >
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12" for="example-email">Correo electrónico (Opción 3) <span class="help">e.g. "example@gmail.com"</span></label>
                        <div class="col-md-12">
                            <input type="email" id="tbx_email3" name="example-email" class="form-control" placeholder="Email" >
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">Alias de WhatsApp<span class="help"> </span></label>
                        <div class="col-md-12">
                            <input id="tbx_whatsapp" type="text" class="form-control" value="">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Numero de telefono<span class="help"> </span></label>
                        <div class="col-md-12">
                            <input id="tbx_telefono" type="text" class="form-control" value="">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="control-label">Clasificación</label>
                        <div class="radio-list">
                            <label class="radio-inline p-0">
                                <div class="radio radio-info">
                                    <input type="radio" name="radio" id="radio1" value="Cliente" checked="checked" onchange="cliente()">
                                    <label for="radio1">Cliente</label>
                                </div>
                            </label>
                            <label class="radio-inline">
                                <div class="radio radio-info">
                                    <input type="radio" name="radio" id="radio2" value="Prospecto" onchange="prospecto()">
                                    <label for="radio2">Prospecto</label>
                                </div>
                            </label>
                        </div>
                    </div>

                    <div id="divMsg"></div>
                    <button id="btn_actualizarCliente" type="button" onclick="actualizarCliente('0')" class="pull-right btn btn-success waves-effect waves-light m-r-10">Salvar cambios</button>
                    <button id="btn_actualizarCliente_contrasena" type="button" onclick="actualizarCliente('1')" class="pull-right btn btn-success waves-effect waves-light m-r-10">Salvar cambios y enviar nueva contraseña</button>
                    <%--<button type="submit" class="btn btn-inverse waves-effect waves-light">Cancelar</button>--%>

                    <div style="clear:both;"></div>

                </div>
            </div>
        </div>
    </div>
    <!-- /.row -->

    <script src="javascriptfunctions/a_cliente.js?ver=03.02.2022"></script>

</asp:Content>

