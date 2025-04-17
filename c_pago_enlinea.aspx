<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="false" CodeFile="c_pago_enlinea.aspx.vb" Inherits="c_pago_enlinea" %>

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
                                    <h3 class="box-title">Pago en linea</h3>
                                    <hr />
                                    <h2>Concepto de pago: <b>Honorarios</b></h2>
                                    <h2>Total de pago: <b>$1000</b></h2>
                                    <%--<div id="pagando-button-container"></div>  --%>   
                                    <asp:Button ID="Button1" runat="server" Text="Button" />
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
    
    <script src="javascriptfunctions/c_pago_enlinea.js?ver=03.02.2022"></script>



</asp:Content>

