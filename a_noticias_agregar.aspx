<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_noticias_agregar.aspx.cs" Inherits="a_noticias_agregar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Crear notificación</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">

        <div class="col-sm-12">

            <div class="white-box">
                
                <div class="form-group">
                    <input class="form-control" placeholder="Título:" id="titulo">
                </div>


                <div class="form-group">
                    <%--<input class="form-control" placeholder="Descripción corta:" id="descripcion">--%>
                    <textarea id="descripcion" placeholder="Descripción corta:" class="form-control" rows="5" onkeyup="maximo(this,500);" onkeydown="maximo(this,500);"></textarea>
                </div>

                <div class="form-group">
                    <label class="col-sm-12">Imagen de portada:</label>
                    <div class="col-sm-12">
                        <input type="file" id="Archivo3" class="form-control" />
                    </div>
                </div>

                <div style="clear:both; height:50px;"></div>

                <div id="summernote">
                </div>

                <div class="form-group">
                    <label class="col-sm-12">Archivo de referencia:</label>
                    <div class="col-sm-12">
                        <input type="file" id="Archivo1" class="form-control" />
                    </div>
                </div>

                <div class="form-group">
                    <label class="col-sm-12">Archivo de referencia:</label>
                    <div class="col-sm-12">
                        <input type="file" id="Archivo2" class="form-control" />
                    </div>
                </div>

                <div style="clear: both; height: 20px;"></div>

                <div class="form-group">
                    <h3 class="box-title m-b-0">Acción a tomar</h3>

                    <div class="checkbox checkbox-primary">
                        <input id="checkbox1" type="checkbox">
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

                <div style="clear: both; height: 20px;"></div>


                <div id="divMsg"></div>
                <button id="crear_noticia" type="button" onclick="crearNoticia()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Enviar notificación</button>
                <div style="clear: both;"></div>
            </div>

        </div>

    </div>
    <!-- /.row -->


    <script>
        $(function () {

            //$('#summernote').summernote({
            //    toolbar: [
            //        // [groupName, [list of button]]
            //        ['style', ['bold', 'italic', 'underline', 'clear']],
            //        ['font', ['strikethrough', 'superscript', 'subscript']],
            //        ['fontsize', ['fontsize']],
            //        ['color', ['color']],
            //        ['para', ['ul', 'ol', 'paragraph']],
            //        ['height', ['height']]
            //    ]
            //});

            $('#summernote').summernote({
                height: 350, // set editor height
                minHeight: null, // set minimum height of editor
                maxHeight: null, // set maximum height of editor
                focus: false // set focus to editable area after initializing summernote
            });

            //FUNCIONA
            //$('#summernote').summernote('editor.insertText', 'hello world');

            //$('.inline-editor').summernote({
            //    airMode: true
            //});
        });
        //window.edit = function () {
        //    $(".click2edit").summernote()
        //}, window.save = function () {
        //    $(".click2edit").summernote('destroy');
        //}
    </script>

    <script src="javascriptfunctions/a_noticias_agregar.js?ver=03.24.2022" type="text/javascript"></script>
</asp:Content>



