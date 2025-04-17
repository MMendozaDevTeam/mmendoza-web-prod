<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_lecturaXML.aspx.vb" Inherits="a_lecturaXML" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">XML</h4>
        </div>
    </div>
    <!-- row -->
    <div class="row">
        <!-- Left sidebar -->
        <div class="col-md-12">
            <div class="white-box">
                <div class="row">
                    <div class="col-lg-12 col-md-9 col-sm-8 col-xs-12 mail_listing">
                        <h3 class="box-title">Adjunta los archivos XML</h3>

                        <div style="clear: both;"></div>

                        <%-- <div class="form-group">
                            <div action="#" class="dropzone">
                                <div class="fallback">
                                    <input name="file" type="file" multiple id="Archivo1"/>
                                </div>
                            </div>
                        </div>--%>

                        <div class="form-group">
                            <div class="col-sm-12">
                                <p>La aplicación esta diseñada para leer archivos XML de facturas versión 3.3</p>
                                <input type="file" id="Archivo1" class="form-control" multiple/>
                            </div>
                        </div>

                        <div style="clear: both;"></div>



                        <hr>
                        <div id="divMsg"></div>
                        <div id="divMsg_ADenegado"></div>
                        <a href="#" class="btn btn-primary" id="leer_xml" onclick="leerXML()"><%--<i class="fas fa-envelope"></i>--%>Leer XML</a>
                        <button class="btn btn-default"><i class="fa fa-times"></i>Cancelar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /.row -->


    <script src="javascriptfunctions/a_lecturaXML.js?ver=03.02.2022"></script>

</asp:Content>

