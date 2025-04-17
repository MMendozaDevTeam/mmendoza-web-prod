<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_cuentas_banco.aspx.vb" Inherits="a_cuentas_banco" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Clientes con cuentas bancarias</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <div id="div_clentes_cuentas"></div>                
            </div>
        </div>
    </div>    

    <!-- /row -->
    <script src="javascriptfunctions/a_cuentas_banco.js?ver=08.05.2022"></script>
</asp:Content>

