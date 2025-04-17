<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageClientes.master" AutoEventWireup="true" CodeFile="c_archivos.aspx.cs" Inherits="c_archivos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- wysihtml5 CSS -->
    <link rel="stylesheet" href="plugins/bower_components/html5-editor/bootstrap-wysihtml5.css" />
    <!-- Menu CSS -->
    <link href="plugins/bower_components/sidebar-nav/dist/sidebar-nav.min.css" rel="stylesheet">
    <link rel="stylesheet" href="plugins/bower_components/html5-editor/bootstrap-wysihtml5.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- .row -->
    <div class="row">

        <div class="col-md-12 col-xs-12">
            <div class="white-box">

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

                <!-- .row -->
                <div class="row">
                    <div class="col-md-12">
                        <div class="white-box">
                            <div class="row">
                                <div class="col-md-12 col-xs-12">
                                    <h3 class="box-title">Resumen de archivos</h3>
                                    <div id="divArchivos" class=""></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!--/.row -->

            </div>
        </div>
    </div>
    <!-- /.row -->



    <!--slimscroll JavaScript -->
    <script src="js/jquery.slimscroll.js"></script>
    <!--Wave Effects -->
    <script src="js/waves.js"></script>
    <script src="plugins/bower_components/html5-editor/wysihtml5-0.3.0.js"></script>
    <script src="plugins/bower_components/html5-editor/bootstrap-wysihtml5.js"></script>
    <script src="plugins/bower_components/dropzone-master/dist/dropzone.js"></script>
    
    <!-- wysuhtml5 Plugin JavaScript -->
    <script src="plugins/bower_components/tinymce/tinymce.min.js"></script>
    <script src="javascriptfunctions/c_archivos.js?ver=03.02.2022"></script>


</asp:Content>

