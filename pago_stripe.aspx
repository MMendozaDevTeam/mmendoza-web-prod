<%@ Page Language="VB" AutoEventWireup="false" CodeFile="pago_stripe.aspx.vb" Inherits="pago_stripe" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <!-- Bootstrap Core CSS -->
    <script src="js/jquery-3.1.1.min.js"></script>
    <%--<script src="js/custom.min.js"></script>
    <script src="bootstrap/dist/js/bootstrap.min.js"></script>--%>
    <%--<script src="https://js.stripe.com/v3/"></script>--%>
    
    <%--
    <link href="bootstrap/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="css/style.css" rel="stylesheet">
    <link href="css/colors/default.css" id="theme" rel="stylesheet">
    --%>
    
</head>
<body>
    <form id="paymentForm" runat="server">
        <div class="row">
        <div class="col-sm-6">
            <div class="white-box">
                <h3 class="box-title m-b-0">Formulario de pago</h3>
                <p class="text-muted m-b-30 font-13">Favor de ingresar la siguiente información </p>
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-md-12">Nombre en tarjeta<span class="help"> </span><span style="color: red;">*</span></label>
                        <div class="col-md-12">
                            <input id="tbx_name" type="text" runat="server" class="form-control" value="" />
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="col-md-12">RFC<span class="help"> </span><span style="color: red;" id="rfcObligatorio">*</span></label>
                        <div class="col-md-12">
                            <input id="tbx_rfc" type="text" class="form-control" value="" />
                        </div>
                    </div>
                    <div id="card-element"></div>

                    <div id="divMsg"></div>
                    <asp:Button ID="Button1" runat="server" CssClass="pull-right btn btn-success waves-effect waves-light m-r-10" Text="Pagar" />
                    <%--<button id="btn_crearCliente" type="submit" class="pull-right btn btn-success waves-effect waves-light m-r-10">Pagar</button>--%>
                    
                    <div style="clear: both;"></div>

                </div>
                <div id="demo"></div>
            </div>
        </div>
    </div>
        <%--<span>PaymentID <%= clientSecret %></span>--%>

        <h1>Purchase your new kit</h1>
          <!-- Paste your embed code script here. -->
          <script
            async
            src="https://js.stripe.com/v3/buy-button.js">
          </script>
          <stripe-buy-button
            buy-button-id="buy_btn_1O1dQZAzvPEbT6Fp6ZyqB5ek"
            publishable-key="pk_test_51O0qqmAzvPEbT6FpL1eADquSH4HAEatwvfeoTdi4hMsIoUJhR7eTlTBaw2cKTBICNuRw5u3GqvyL4q6Ze45yoAnW00cjDgzEb3"
          >
          </stripe-buy-button>
        


    </form>
    <script>
        
        
        
    </script>
</body>
</html>
