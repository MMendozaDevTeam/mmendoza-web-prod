<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_clientes_pagos.aspx.vb" Inherits="a_clientes_pagos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Pagos</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12 col-xs-12">
            <div class="white-box">
                <ul class="nav nav-tabs tabs customtab">
                    <li class="tab active">
                        <a href="#cliente" data-toggle="tab"><span class="visible-xs"><i class="fa fa-user"></i></span><span class="hidden-xs">Cliente</span> </a>
                    </li>
                    <li class="tab">
                        <a href="#pendientes" data-toggle="tab"><span class="visible-xs"><i class="fa fa-time"></i></span><span class="hidden-xs">Pendientes</span> </a>
                    </li>
                    <li class="tab">
                        <a href="#historial" data-toggle="tab"><span class="visible-xs"><i class="fa fa-archive"></i></span><span class="hidden-xs">Historial</span> </a>
                    </li>
                </ul>
                <div class="tab-content">
                    <div class="tab-pane active" id="cliente">
                        <div class="row">
                            <div class="col-md-2 col-xs-6 b-r">
                                <strong>Nombre</strong>
                                <br>
                                <p class="text-muted" id="lbl_nombre"></p>
                            </div>
                            <div class="col-md-2 col-xs-6 b-r">
                                <strong>RFC</strong>
                                <br>
                                <p class="text-muted" id="lbl_rfc"></p>
                            </div>
                            <div class="col-md-3 col-xs-6 b-r">
                                <strong>Correo electrónico 1</strong>
                                <br>
                                <p class="text-muted" id="lbl_email1"></p>
                            </div>
                            <div class="col-md-3 col-xs-6 b-r">
                                <strong>Correo electrónico 2</strong>
                                <br>
                                <p class="text-muted" id="lbl_email2"></p>
                            </div>
                            <div class="col-md-2 col-xs-6 b-r">
                                <strong>Correo electrónico 3</strong>
                                <br>
                                <p class="text-muted" id="lbl_email3"></p>
                            </div>
                        </div>
                    </div>
                    <div class="tab-pane" id="pendientes">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="white-box">
                                    <div class="row">
                                        <div class="col-md-12 col-xs-12">
                                            <h3 class="box-title">Pagos pendientes</h3>
                                            <div id="divPendientes"></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="tab-pane" id="historial">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="white-box">
                                    <div class="row">
                                        <div class="col-md-12 col-xs-12">
                                            <h3 class="box-title">Historial de pagos realizados</h3>
                                            <div id="divHistorial"></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /.row -->



    <!--slimscroll JavaScript -->
    <script src="js/jquery.slimscroll.js"></script>
    <!--Wave Effects -->
    <script src="js/waves.js"></script>
    
    <script src="javascriptfunctions/a_clientes_pagos.js?ver=03.02.2022"></script>

</asp:Content>

