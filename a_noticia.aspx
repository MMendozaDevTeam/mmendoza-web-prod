<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_noticia.aspx.vb" Inherits="a_noticia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Noticias</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">

        <div class="col-sm-12">

            <div class="white-box">
                <h3 class="box-title">Visualizar notificación</h3>

                <div class="form-group">
                    <input class="form-control" placeholder="Título:" id="titulo" disabled>
                </div>
                <div class="form-group">
                    <%--<input class="form-control" placeholder="Descripción corta:" id="descripcion" disabled>--%>
                    <textarea id="descripcion" placeholder="Descripción corta:" class="form-control" rows="5" onkeyup="maximo(this,500);" onkeydown="maximo(this,500);" disabled></textarea>

                </div>

                <div id="menuContainer"></div>

                <h4 id="archivo_titulo">Archivos de referencia</h4>

                <div id="archivo1">
                </div>

                <div id="archivo2">
                </div>


                <%--<div class="form-group">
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
                </div>--%>

                <div style="clear: both; height: 20px;"></div>

                <div class="form-group">
                    <h3 class="box-title m-b-0">Accion a tomar</h3>

                    <div class="checkbox checkbox-primary">
                        <input id="checkbox1" type="checkbox" disabled>
                        <label for="checkbox1">Publicar en sitio web </label>
                    </div>
                    <div class="checkbox checkbox-success">
                        <input id="checkbox2" type="checkbox" disabled>
                        <label for="checkbox2">Enviar a clientes </label>
                    </div>
                    <div class="checkbox checkbox-info">
                        <input id="checkbox3" type="checkbox" disabled>
                        <label for="checkbox3">Enviar a prospectos </label>
                    </div>

                </div>

                <div style="clear: both; height: 20px;"></div>

                <div id="divMsg"></div>
                <button id="eliminar_noticia" type="button" onclick="eliminarNoticia()" class="pull-right btn btn-danger waves-effect waves-light m-r-10">Eliminar notificación</button>
                <div style="clear: both;"></div>

            </div>

        </div>

    </div>
    <!-- /.row -->

    <script src="javascriptfunctions/a_noticia.js?ver=03.02.2022" type="text/javascript"></script>

</asp:Content>

