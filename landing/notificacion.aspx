<%@ Page Language="VB" AutoEventWireup="false" CodeFile="notificacion.aspx.vb" Inherits="landing_notificacion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Consultores y Asesores MMendoza</title>
    <link rel="icon" type="image/png" sizes="16x16" href="../plugins/images/favicon.png"/>
    <!--

    Template 2098 Health

    http://www.tooplate.com/view/2098-health

    -->
    <meta charset="UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=Edge" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
    <meta name="author" content="Tooplate" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />

    <link rel="stylesheet" href="css/bootstrap.min.css" />
    <link rel="stylesheet" href="css/font-awesome.min.css" />
    <link rel="stylesheet" href="css/animate.css" />
    <link rel="stylesheet" href="css/owl.carousel.css" />
    <link rel="stylesheet" href="css/owl.theme.default.min.css" />

    <!-- MAIN CSS -->
    <link rel="stylesheet" href="css/tooplate-style.css" />
</head>
<body id="top" data-spy="scroll" data-target=".navbar-collapse" data-offset="50">

    <div>
        <!-- PRE LOADER -->
        <section class="preloader">
            <div class="spinner">

                <span class="spinner-rotate"></span>

            </div>
        </section>


        <!-- HEADER -->
        <header>
            <div class="container">
                <div class="row">

                    <div class="col-md-4 col-sm-5">
                        <!--<p>Bienvenido a Consultores y Asesores MMendoza</p>-->
                    </div>

                    <div class="col-md-8 col-sm-7 text-align-right">
                        <span class="phone-icon"><i class="fa fa-phone"></i>(656) 590 8992</span>
                        <span class="date-icon"><i class="fa fa-calendar-plus-o"></i>Lunes a Viernes de 9 am a 6 pm</span>
                        <span class="email-icon"><i class="fa fa-envelope-o"></i><a href="#">consultores.mmendoza@gmail.com</a></span>
                    </div>

                </div>
            </div>
        </header>


        <!-- MENU -->
        <section class="navbar navbar-default navbar-static-top" role="navigation">
            <div class="container">

                <div class="navbar-header">
                    <button class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse">
                        <span class="icon icon-bar"></span>
                        <span class="icon icon-bar"></span>
                        <span class="icon icon-bar"></span>
                    </button>

                    <!-- lOGO TEXT HERE -->
                    <!--<a href="index.html" class="navbar-brand">
                    </a>-->
                    <img src="../plugins/images/Logo500x192.png"  style="max-height:100px; width:300px"/>

                </div>

                <!-- MENU LINKS -->
                <div class="collapse navbar-collapse">
                    <ul class="nav navbar-nav navbar-right">
                        <%--<li><a href="Default.aspx" class="smoothScroll">Inicio</a></li>--%>
                        <li><a href="index.html" class="smoothScroll">Inicio</a></li>
                        <li><a href="notificaciones.aspx" class="smoothScroll">Notificaciones</a></li>
                        <li class="appointment-btn"><a href="../c_login.aspx">Socios</a></li>
                        <li class="appointment-btn"><a href="../admin.aspx">Admin</a></li>
                    </ul>
                </div>

            </div>
        </section>

        <!-- ABOUT -->
        <section id="about">
            <div class="container">
                <div class="row">

                    <div class="col-md-6 col-sm-6">
                        <div class="about-info">
                            <h2 class="wow fadeInUp" data-wow-delay="0.6s"></h2>
                            <div class="wow fadeInUp" data-wow-delay="0.8s">
                                <!--<p>Misión</p>-->

                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </section>

        <form id="form1" runat="server">

            <!-- NEWS -->
            <section id="news" data-stellar-background-ratio="2.5">
                <div class="container">
                    <div class="row">

                        <div class="form-group">
                            <h2 id="titulo"></h2>
                        </div>
                        <div class="form-group">
                            <p id="descripcion"></p>
                            <p id="fecha"></p>
                        </div>

                        <div id="menuContainer"></div>

                        <h4 id="archivo_titulo">Archivos de referencia</h4>

                        <div id="archivo1">
                        </div>

                        <div id="archivo2">
                        </div>

                    </div>
                </div>
            </section>

        </form>

        <!-- FOOTER -->
        <footer data-stellar-background-ratio="5">
            <div class="container">
                <div class="row">

                    <div class="col-md-12 col-sm-12 border-top">
                        <div class="col-md-4 col-sm-6">
                            <div class="copyright-text">
                                <p>
                                    Copyright &copy; 2021 ITLAB
                                </p>
                            </div>
                        </div>
                        <div class="col-md-6 col-sm-6">
                        </div>
                        <div class="col-md-2 col-sm-2 text-align-center">
                            <div class="angle-up-btn">
                                <a href="#top" class="smoothScroll wow fadeInUp" data-wow-delay="1.2s"><i class="fa fa-angle-up"></i></a>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </footer>

        <!-- SCRIPTS -->
        <script src="js/jquery.js"></script>
        <script src="js/bootstrap.min.js"></script>
        <script src="js/jquery.sticky.js"></script>
        <script src="js/jquery.stellar.min.js"></script>
        <script src="js/wow.min.js"></script>
        <script src="js/smoothscroll.js"></script>
        <script src="js/owl.carousel.min.js"></script>
        <script src="js/custom.js"></script>

        <script src="../javascriptfunctions/notificacion.js?ver=03.02.2022"></script>

    </div>

</body>
</html>
