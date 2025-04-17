<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="false" CodeFile="c_pagos_pendientes_test.aspx.vb" Inherits="c_pagos_pendientes_test" %>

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
                                <script
                                    async
                                    src="https://js.stripe.com/v3/buy-button.js">
                                </script>
                                <stripe-buy-button
                                buy-button-id="buy_btn_1O1dQZAzvPEbT6Fp6ZyqB5ek"
                                publishable-key="pk_test_51O0qqmAzvPEbT6FpL1eADquSH4HAEatwvfeoTdi4hMsIoUJhR7eTlTBaw2cKTBICNuRw5u3GqvyL4q6Ze45yoAnW00cjDgzEb3"
                                >
                                </stripe-buy-button>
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
    
    <script src="javascriptfunctions/c_pagos_pendientes_test.js?ver=03.02.2022"></script>


</asp:Content>

