<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="false" CodeFile="c_pagos_pendientes.aspx.vb" Inherits="c_pagos_pendientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <div class="row">
        <div class="col-md-12">
            <div class="white-box">
                <div class="row">
                    <div class="col-md-12">
                        <div class="white-box">
                            <div class="row">
                                <div class="col-md-12 col-xs-12">
                                    <h3 class="box-title">Pagos pendientes</h3>
                                    <div id="divPendientes" class=""></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--slimscroll JavaScript -->
    <script src="js/jquery.slimscroll.js"></script>
    <!--Wave Effects -->
    
    <script src="javascriptfunctions/c_pagos_pendientes.js?ver=03.02.2022"></script>


</asp:Content>

