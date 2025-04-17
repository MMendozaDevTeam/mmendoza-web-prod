<%@ Page Language="VB" AutoEventWireup="false" CodeFile="recoverypassword.aspx.vb" Inherits="recoverypassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="description" content="" />
    <meta name="author" content="" />
    <%--<link rel="icon" type="image/png" sizes="16x16" href="plugins/images/favicon.png"/>--%>
    <title>Consultores y Asesores MMendoza</title>
    <!-- Bootstrap Core CSS -->
    <link href="bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- animation CSS -->
    <link href="css/animate.css" rel="stylesheet" />
    <!-- Custom CSS -->
    <link href="css/style.css" rel="stylesheet" />
    <!-- color CSS -->
    <link href="css/colors/blue.css" id="theme" rel="stylesheet" />
    <!-- HTML5 Shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
    <script src="https://oss.maxcdn.com/libs/html5shiv/3.7.0/html5shiv.js"></script>
    <script src="https://oss.maxcdn.com/libs/respond.js/1.4.2/respond.min.js"></script>
<![endif]-->
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!-- Preloader -->
            <div class="preloader">
                <div class="cssload-speeding-wheel"></div>
            </div>
            <section id="wrapper" class="login-register">
                <div class="login-box login-sidebar">
                    <div class="white-box">

                        <div class="form-horizontal form-material" id="loginform">

                            <a href="#" class="text-center db">
                                <img src="plugins/images/admin-logo-dark.png" alt="Home" /><br />
                                <img src="plugins/images/admin-text-dark.png" alt="Home" /></a>

                            <div class="form-group ">
                                <div class="col-xs-12">
                                    <h3>Restaurar mi contraseña</h3>
                                    <p class="text-muted">Ingrese su usuario para recuperar su contraseña </p>
                                </div>
                            </div>
                            <div class="form-group ">
                                <div class="col-xs-12">
                                    <input class="form-control" type="text" required="" placeholder="Usuario" id="userName" />
                                </div>
                            </div>

                            <div class="form-group text-center m-t-20">
                                <div class="col-xs-12">
                                    <div id="divMsguserName"></div>
                                    <button type="button" onclick="restorePasswordUsuario()" class="btn btn-info btn-lg btn-block text-uppercase waves-effect waves-light">Restaurar</button>
                                    <p class="m-t"><small>Sitio creado por ITLAB &copy; 2020</small> </p>
                                </div>
                            </div>

                        </div>

                    </div>
                </div>
            </section>
            <!-- jQuery -->
            <script src="plugins/bower_components/jquery/dist/jquery.min.js"></script>
            <!-- Bootstrap Core JavaScript -->
            <script src="bootstrap/dist/js/bootstrap.min.js"></script>
            <!-- Menu Plugin JavaScript -->
            <script src="plugins/bower_components/sidebar-nav/dist/sidebar-nav.min.js"></script>

            <!--slimscroll JavaScript -->
            <script src="js/jquery.slimscroll.js"></script>
            <!--Wave Effects -->
            <script src="js/waves.js"></script>
            <!-- Custom Theme JavaScript -->
            <script src="js/custom.min.js"></script>
            <!--Style Switcher -->
            <script src="plugins/bower_components/styleswitcher/jQuery.style.switcher.js"></script>

            <script src="javascriptfunctions/admin.js?ver=03.02.2022"></script>

        </div>
    </form>
</body>
</html>
