<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="landing_Default" %>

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
    <link rel="stylesheet" href="css/tooplate-style.css?ver=22032022" />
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

                    <%--<div class="col-md-4 col-sm-5">
                        <!--<p>Bienvenido a Consultores y Asesores MMendoza</p>-->
                    </div>--%>

                    <div class="col-md-12 col-sm-12 text-align-right">
                        <span class="phone-icon"><i class="fa fa-phone"></i>(656) 590 8992</span>
                        <span class="phone-icon"><i class="fa fa-phone"></i>(656) 477 0486</span>
                        <span class="date-icon"><i class="fa fa-calendar-plus-o"></i>Lunes a Viernes de 9 am a 6 pm</span>
                        <span class="email-icon"><i class="fa fa-envelope-o"></i><a href="#">consultores.mmendoza@gmail.com</a></span>
                    </div>

                </div>
            </div>
        </header>


        <!-- MENU -->
        <section class="navbar navbar-default navbar-static-top" role="navigation">
            <div class="container" >

                <div class="navbar-header">
                    <button class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse">
                        <span class="icon icon-bar"></span>
                        <span class="icon icon-bar"></span>
                        <span class="icon icon-bar"></span>
                    </button>

                    <!-- lOGO TEXT HERE -->
                    <!--<a href="index.html" class="navbar-brand">
                    </a>-->
                    
                </div>

                <!-- MENU LINKS -->
                <div class="collapse navbar-collapse">
                    <ul class="nav navbar-nav navbar-right">
                        <li><a href="#about" class="smoothScroll">Inicio</a></li>
                        <li><a href="#news" class="smoothScroll">Notificaciones</a></li>
                        <li><a href="#appointment" class="smoothScroll">Contacto</a></li>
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
                            <div style="height:100px;"></div>
                            <%--<img class="wow fadeInUp" src="../plugins/images/encabezado1.jpg"  style="max-width:90%;"/>--%>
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

                        <div class="col-md-12 col-sm-12">
                            <!-- SECTION TITLE -->
                            <div class="section-title wow fadeInUp" data-wow-delay="0.1s">
                                <h2>Últimas notificaciones</h2>
                            </div>
                        </div>
                        <div class="col-md-12 col-sm-12">
                            <div class="section-title wow fadeInUp text-center" data-wow-delay="0.1s">
                                <img class="img-responsive" style="margin-right:auto;margin-left:auto" src="images/facturacion_4.0.png" />                                
                            </div>
                        </div>
                        <div class="col-md-12 col-sm-12">
                            <!-- SECTION TITLE -->
                            <div class="section-title wow fadeInUp" data-wow-delay="0.1s">
                                <img class="img-responsive" style="margin-right:auto;margin-left:auto" src="../img/img_sat_outsourcing.JPG" />
                            </div>
                        </div>
                         <div class="col-md-12 col-sm-12" style="margin-top: 15px; margin-bottom:15px;">
                            <a href="notificaciones.aspx" class="form-control" id="cf-submit1" name="submit">Ver más notificaciones</a>
                        </div>

                        <div id="notificaciones">
                        </div>

                        <div class="col-md-12 col-sm-12" style="margin-top: 15px;">
                            <a href="notificaciones.aspx" class="form-control" id="cf-submit2" name="submit">Ver más notificaciones</a>
                        </div>

                    </div>
                </div>
            </section>

            <!-- MAKE AN APPOINTMENT -->
            <section id="appointment" data-stellar-background-ratio="3">
                <div class="container">
                    <div class="row">

                        <div class="col-md-6 col-sm-6">
                            <img src="images/appointment-image.jpg" class="img-responsive" alt="" />
                        </div>

                        <div class="col-md-6 col-sm-6">
                            <!-- CONTACT FORM HERE -->
                            <div id="appointment-form" role="form" method="post" action="#">

                                <!-- SECTION TITLE -->
                                <div class="section-title wow fadeInUp" data-wow-delay="0.4s">
                                    <h2>Contáctanos</h2>
                                </div>

                                <div class="wow fadeInUp" data-wow-delay="0.8s">
                                    <div class="col-md-6 col-sm-6">
                                        <label for="name">Nombre</label>
                                        <input type="text" class="form-control" id="name" name="name" placeholder="Ingresa tu nombre completo" />
                                    </div>

                                    <div class="col-md-6 col-sm-6">
                                        <label for="email">Correo electrónico</label>
                                        <input type="email" class="form-control" id="email" name="email" placeholder="Correo electrónico" />
                                    </div>

                                    <div class="col-md-12 col-sm-12">
                                        <label for="telephone">Celular</label>
                                        <input type="tel" class="form-control" id="phone" name="phone" placeholder="Celular" />
                                        <label for="Message">Comentarios</label>
                                        <textarea class="form-control" rows="5" id="message" name="message" placeholder="Comentarios"></textarea>
                                        <div id="divMsg"></div>
                                        <button type="button" onclick="contactar()" class="btn btn-info btn-lg btn-block text-uppercase waves-effect waves-light">Contactar</button>
                                    </div>
                                </div>
                            </div>
                        </div>

                         <div class="col-md-12 col-sm-12">
                            <br />
                            <br />
                            <br />
                            <a target="_blank" href="https://wa.me/526565908992" style="display: table; font-family: sans-serif; text-decoration: none; margin: 1em auto; color: #fff; font-size: 0.9em; padding: 1em 2em 1em 3.5em; border-radius: 2em; font-weight: bold; background: #25d366 url('https://tochat.be/click-to-chat-directory/css/whatsapp.svg') no-repeat 1.5em center; background-size: 1.6em;">Contacto con WhatsApp</a>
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

        <script src="../javascriptfunctions/contactar.js?ver=03.02.2022"></script>
    </div>

</body>
</html>
