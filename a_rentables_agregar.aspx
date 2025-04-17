<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_rentables_agregar.aspx.cs" Inherits="a_clientes_agregar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">NUEVO PRODUCTO DE ALQUILER</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">
        <div class="col-sm-12">
            <div class="white-box">
                <p class="text-muted m-b-30 font-13">Favor de ingresar la siguiente información </p>
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-md-12">Nombre<span class="help"></span><span style="color: red;">*</span></label>
                        <div class="col-md-12">
                            <input id="tbx_name" type="text" class="form-control" value="" placeholder="Nombre unico y sin espacios">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Descripcion<span class="help"> </span><span style="color: red;" id="rfcObligatorio">*</span></label>
                        <div class="col-md-12">
                            <textarea id="tbx_descripcion" class="form-control" rows="4"></textarea>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-12">Clasificacion<span style="color: red;">*</span></label>
                        <div class="col-md-12">
                            <select id="ddl_clasificacion">
                                <option value="-">Seleccione...</option>
                                <option value="AUTOS">AUTOS</option>
                                <option value="FOODTRUCKS">FOODTRUCKS</option>
                            </select>
                        </div>
                    </div>
                    <div id="divMsg"></div>
                    <button id="btn_crearRentable" type="button" onclick="crearRentable()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Guardar producto</button>
                    <div style="clear: both;"></div>
                </div>
                
            </div>
        </div>
    </div>
    <!-- /.row -->

    <script src="javascriptfunctions/a_rentables_agregar.js?ver=03.02.2022"></script>
</asp:Content>


