<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_usuarios.aspx.cs" Inherits="a_usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="plugins/bower_components/datatables/media/css/dataTables.bootstrap.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">ADMINISTRAR USUARIOS</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel" style="padding: 20px;">
                <div id="divEmpleadosActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>
    <!-- /row -->

    <script src="javascriptfunctions/a_usuarios.js?ver=03.02.2022"></script>


</asp:Content>

