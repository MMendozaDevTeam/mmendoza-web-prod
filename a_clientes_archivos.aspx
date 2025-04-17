<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_clientes_archivos.aspx.cs" Inherits="a_clientes_archivos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- wysihtml5 CSS -->
    <link rel="stylesheet" href="plugins/bower_components/html5-editor/bootstrap-wysihtml5.css" />
    <!-- Menu CSS -->
    <link href="plugins/bower_components/sidebar-nav/dist/sidebar-nav.min.css" rel="stylesheet">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Archivos</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">

        <div class="col-md-12 col-xs-12">
            <div class="white-box">
                <ul class="nav nav-tabs tabs customtab">
                    <li class="tab active">
                        <a href="#Clientes" data-toggle="tab"><span class="visible-xs"><i class="fa fa-user"></i></span><span class="hidden-xs">Cliente</span> </a>
                    </li>
                    <li class="tab">
                        <a href="#AdjuntarArchivos" data-toggle="tab"><span class="visible-xs"><i class="fa fa-upload"></i></span><span class="hidden-xs">Adjuntar archivos</span> </a>
                    </li>
                    <li class="tab">
                        <a href="#Archivos" data-toggle="tab"><span class="visible-xs"><i class="fa fa-file"></i></span><span class="hidden-xs">Archivos</span> </a>
                    </li>
                </ul>
                <div class="tab-content">
                    <div class="tab-pane active" id="Clientes">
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
                    <div class="tab-pane" id="AdjuntarArchivos">
                        <div class="row">
                            <div class="col-md-12">
                                <label class="col-sm-12 control-label">Mes:</label>
                                <div class="col-sm-12">
                                    <select class="form-control" id="ddl_fecha">
                                        <option value="-">Seleccione...</option>
                                    </select>
                                </div>
                            </div>
                            <div class="col-md-12">

                                <label class="col-sm-12 control-label">Archivo:</label>
                                <div class="col-sm-12">
                                    <input type="file" multiple id="archivos" class="form-control" />
                                    <div id="divMsgNuevoArchivo"></div><br />  
                                    
                                </div>
                            </div>
                            <div class="col-md-12">
                                <button type="button" id="btn_subirArchivo" onclick="subirArchivo()" class="btn btn-primary"><i class="fa fa-save"></i> Guardar Archivo</button>
                                <small>NOTA: Solo los siguietes tipos de archvos son permitidos: <b>Excel,Word,PDF,XML e Imagenes</b></small>
                            </div>                            
                        </div>
                        <!-- /.row -->

                    </div>
                    <div class="tab-pane" id="Archivos">
                        <!-- .row -->
                        <div class="row">
                            <div class="col-md-12">
                                <div class="white-box">
                                    <div class="row">
                                        <div class="col-md-12 col-xs-12">
                                            <h3 class="box-title">Resumen de archivos</h3>
                                            <div id="divArchivos"></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!--/.row -->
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
    <script src="plugins/bower_components/html5-editor/wysihtml5-0.3.0.js"></script>
    <script src="plugins/bower_components/html5-editor/bootstrap-wysihtml5.js"></script>
    
    
    <!-- wysuhtml5 Plugin JavaScript -->
    <script src="plugins/bower_components/tinymce/tinymce.min.js"></script>

    <script src="javascriptfunctions/a_clientes_archivos.js?ver=03.02.2022"></script>

</asp:Content>

