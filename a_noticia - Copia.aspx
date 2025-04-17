<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_noticia - Copia.aspx.vb" Inherits="a_noticia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <!-- wysihtml5 CSS -->
    <link rel="stylesheet" href="plugins/bower_components/html5-editor/bootstrap-wysihtml5.css" />
    <!-- Dropzone css -->
    <link href="plugins/bower_components/dropzone-master/dist/dropzone.css" rel="stylesheet" type="text/css" />
    <!-- Menu CSS -->
    <link href="plugins/bower_components/sidebar-nav/dist/sidebar-nav.min.css" rel="stylesheet">
    <link rel="stylesheet" href="plugins/bower_components/html5-editor/bootstrap-wysihtml5.css" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- row -->
    <div class="row">
        <!-- Left sidebar -->
        <div class="col-md-12">
            <div class="white-box">
                <div class="row">
                    <div class="col-lg-12 col-md-9 col-sm-8 col-xs-12 mail_listing">
                        <h3 class="box-title">Agregar nueva noticia</h3>
                        <div class="form-group">
                            <input class="form-control" placeholder="Título:" id="titulo">
                        </div>
                        <div class="form-group">
                            <input class="form-control" placeholder="Descripción corta:" id="descripcion">
                        </div>
                        <div class="form-group">
                            <label class="col-sm-12">Imagen principal:</label>
                            <div class="col-sm-12">
                                <img src="img/imagen_icon.png" id="imagen_principal_img" style="max-width:250px;"/>
                                <input type="file" id="imagen_principal" class="form-control" />
                            </div>
                        </div>

                        <div style="clear: both; height: 20px;"></div>

                        <div class="form-group">
                            <label class="control-label">Formato</label>
                            <div class="radio-list">
                                <label class="radio-inline p-0">
                                    <div class="radio radio-info">
                                        <input type="radio" name="radio" id="radio1" value="Opcion1" checked="checked" onchange="panelOpcion()">
                                        <label for="radio1">Opción 1</label>
                                        <img src="img/OPCION1.png" style="width: 150px;" />
                                    </div>
                                </label>
                                <label class="radio-inline">
                                    <div class="radio radio-info">
                                        <input type="radio" name="radio" id="radio2" value="Opcion2" onchange="panelOpcion()">
                                        <label for="radio2">Opción 2</label>
                                        <img src="img/OPCION2.png" style="width: 150px;" />
                                    </div>
                                </label>
                            </div>
                        </div>


                        <div class="form-group" id="panel_opcion1">

                            <table class="col-sm-12">
                                <tr>
                                    <td colspan="2" style="padding: 10px;">
                                        <div class="form-group">
                                            <label class="col-md-12">Primer párrafo</label>
                                            <div class="col-md-12">
                                                <textarea class="form-control" rows="5" id="parrafo1"></textarea>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding: 10px;">

                                        <img src="img/imagen_icon.png" id="imagen_opcion1_1_img" style="max-width:250px;"/>
                                        <input type="file" id="imagen_opcion1_1" class="form-control" /></td>
                                    <td style="padding: 10px;">
                                        <div class="form-group">
                                            <label class="col-md-12">Segundo párrafo</label>
                                            <div class="col-md-12">
                                                <textarea class="form-control" rows="5" id="parrafo2"></textarea>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding: 10px;">
                                        <div class="form-group">
                                            <label class="col-md-12">Tercer párrafo</label>
                                            <div class="col-md-12">
                                                <textarea class="form-control" rows="5" id="parrafo3"> </textarea>
                                            </div>
                                        </div>
                                    </td>
                                    <td style="margin: 10px; padding: 10px;">

                                        <img src="img/imagen_icon.png" id="imagen_opcion1_2_img" style="max-width:250px;"/>
                                        <input type="file" id="imagen_opcion1_2" class="form-control" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="padding: 10px;">
                                        <div class="form-group">
                                            <label class="col-md-12">Cuarto párrafo</label>
                                            <div class="col-md-12">
                                                <textarea class="form-control" rows="5" id="parrafo4"></textarea>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>

                        </div>

                        <div class="form-group" id="panel_opcion2">

                            <table class="col-sm-12">
                                <tr>
                                    <td style="padding: 10px;">
                                        <div class="form-group">
                                            <label class="col-md-12">Primer párrafo</label>
                                            <div class="col-md-12">
                                                <textarea class="form-control" rows="5" id="parrafo5"></textarea>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding: 10px;">

                                        <img src="img/imagen_icon.png" id="imagen_opcion2_1_img" style="max-width:250px;"/>
                                        <input type="file" id="imagen_opcion2_1" class="form-control" /></td>
                                </tr>
                                <tr>
                                    <td style="padding: 10px;">
                                        <div class="form-group">
                                            <label class="col-md-12">Segundo párrafo</label>
                                            <div class="col-md-12">
                                                <textarea class="form-control" rows="5" id="parrafo6"></textarea>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>

                        </div>

                        <div style="clear: both;"></div>

                        <%--<div class="form-group">
                            <h4><i class="ti-link"></i>Adjuntar archivos de referencia</h4>
                            <div action="#" class="dropzone">
                                <div class="fallback">
                                    <input name="file" type="file" multiple />
                                </div>
                            </div>
                        </div>--%>

                        <div style="clear: both;"></div>

                        <div class="form-group">
                            <h3 class="box-title m-b-0">Accion a tomar</h3>

                            <div class="checkbox checkbox-primary">
                                <input id="checkbox1" type="checkbox" checked>
                                <label for="checkbox1">Publicar en sitio web </label>
                            </div>
                            <div class="checkbox checkbox-success">
                                <input id="checkbox2" type="checkbox">
                                <label for="checkbox2">Enviar a clientes </label>
                            </div>
                            <div class="checkbox checkbox-info">
                                <input id="checkbox3" type="checkbox">
                                <label for="checkbox3">Enviar a prospectos </label>
                            </div>

                        </div>

                        <hr>
                        <div id="divMsg"></div>
                        <button type="submit" class="btn btn-primary" id="crear_noticia" onclick="crearNoticia()"><%--<i class="fas fa-envelope"></i>--%>Publicar</button>
                        <button class="btn btn-default"><i class="fa fa-times"></i>Cancelar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /.row -->

    <!-- Dropzone Plugin JavaScript -->
    <script src="plugins/bower_components/dropzone-master/dist/dropzone.js"></script>
    <!--slimscroll JavaScript -->
    <script src="js/jquery.slimscroll.js"></script>
    <!--Wave Effects -->
    <script src="js/waves.js"></script>
    <script src="plugins/bower_components/html5-editor/wysihtml5-0.3.0.js"></script>
    <script src="plugins/bower_components/html5-editor/bootstrap-wysihtml5.js"></script>
    <script src="plugins/bower_components/dropzone-master/dist/dropzone.js"></script>

    <script src="javascriptfunctions/a_noticia.js?ver=03.02.2022" type="text/javascript"></script>

</asp:Content>

