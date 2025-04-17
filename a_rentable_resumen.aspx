<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_rentable_resumen.aspx.vb" Inherits="a_rentable_resumen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- wysihtml5 CSS -->
    <link rel="stylesheet" href="plugins/bower_components/html5-editor/bootstrap-wysihtml5.css" />
    <!-- Menu CSS -->
    <link href="plugins/bower_components/sidebar-nav/dist/sidebar-nav.min.css" rel="stylesheet">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Detalles de producto</h4>
        </div>
    </div>
    <!-- .row -->
    <div class="row">

        <div class="col-md-12 col-xs-12">
            <div class="white-box">

                <div class="row">
                    <div class="col-md-4 col-xs-6 b-r">
                        <strong>Nombre</strong>
                        <br>
                        <p class="text-muted" id="lbl_nombre"></p>
                    </div>
                    <div class="col-md-4 col-xs-6 b-r">
                        <strong>Descripción</strong>
                        <br>
                        <p class="text-muted" id="lbl_descripcion"></p>
                    </div>
                    <div class="col-md-4 col-xs-6 b-r">
                        <strong>Clasificación</strong>
                        <br>
                        <p class="text-muted" id="lbl_clasificacion"></p>
                    </div>
                </div>
                <!-- .row -->

                <br />
                <hr />
                <br />

                <!-- .row -->
                <div class="row">
                    <div class="col-lg-3 col-sm-6 col-xs-12">
                        <div class="white-box" id="divtotalingreso" >
                            <a href="#" class="box-title" onclick="getRentableIngresos()">Ingresos</a>
                            <div class="text-right">
                                <%--<span class="text-muted">Ingresos</span>--%>
                                <h1><%--<sup><i class="ti-arrow-up text-success"></i></sup>--%><span id="totalIngreso"></span></h1>
                            </div>
                            <%--<span class="text-success">20%</span>
                            <div class="progress m-b-0">
                                <div class="progress-bar progress-bar-success" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100" style="width: 20%;"><span class="sr-only">20% Complete</span> </div>
                            </div>--%>
                        </div>
                    </div>
                    <div class="col-lg-3 col-sm-6 col-xs-12">
                        <div class="white-box" id="divtotalegreso">
                            <a href="#" class="box-title" onclick="getRentableEgresos()">Egresos</a>
                            <div class="text-right">
                                <%--<span class="text-muted">Egresos</span>--%>
                                <h1><%--<sup><i class="ti-arrow-down text-danger"></i></sup>--%><span id="totalEgreso"></span></h1>
                            </div>
                            <%--<span class="text-danger">30%</span>
                            <div class="progress m-b-0">
                                <div class="progress-bar progress-bar-danger" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100" style="width: 30%;"><span class="sr-only">230% Complete</span> </div>
                            </div>--%>
                        </div>
                    </div>
                    <div class="col-lg-3 col-sm-6 col-xs-12">
                        <div class="white-box"  id="divtotalporcobrar">
                            <a href="#" class="box-title" onclick="getRentableRentasPorCobrar()">Pendientes por cobrar</a>
                            <div class="text-right">
                                <%--<span class="text-muted">Monthly Income</span>--%>
                                <h1><%--<sup><i class="ti-arrow-up text-info"></i></sup>--%><span id="totalPorCobrar"></span></h1>
                            </div>
                            <%--<span class="text-info">60%</span>
                            <div class="progress m-b-0">
                                <div class="progress-bar progress-bar-info" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100" style="width: 60%;"><span class="sr-only">20% Complete</span> </div>
                            </div>--%>
                        </div>
                    </div>
                    <div class="col-lg-3 col-sm-6 col-xs-12">
                        <div class="white-box"  id="divtotalvencido">
                            <a href="#" class="box-title" onclick="getRentableRentasPendientes()">Pendientes vencidos</a>
                            <div class="text-right">
                                <%--<span class="text-muted">Yearly Income</span>--%>
                                <h1><%--<sup><i class="ti-arrow-up text-inverse"></i></sup>--%><span id="totalVencido"></span></h1>
                            </div>
                            <%--<span class="text-inverse">80%</span>
                            <div class="progress m-b-0">
                                <div class="progress-bar progress-bar-inverse" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100" style="width: 80%;"><span class="sr-only">230% Complete</span> </div>
                            </div>--%>
                        </div>
                    </div>
                </div>
                <!-- /.row -->

                <br />
                <hr />
                <br />

                <div class="row">
                    <div class="col-md-12">
                        <div class="white-box">
                            <div class="row">
                                <div class="col-md-12 col-xs-12">
                                    <div id="divRentasPendientes"></div>
                                    <div id="divIngresos"></div>
                                    <div id="divEgresos"></div>
                                    <div id="divRentas"></div>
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



    <div class="modal inmodal fade" id="myModalNuevoEgresoModal" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Nuevo egreso</h4>
                </div>
                <div class="modal-body">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Concepto</label>
                            <div class="col-lg-8">
                                <input type="text" id="tbx_concepto" class="form-control" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Fecha:</label>
                            <div class="col-lg-8">
                                <input type="text" class="form-control datepicker" placeholder="mm/dd/yyyy" id="txb_fecha">
                                <span class="input-group-addon"><i class="icon-calender"></i></span>
                            </div>

                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Monto</label>
                            <div class="col-lg-8">
                                <input type="number" id="tbx_monto" class="form-control" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-4 control-label">Comentario:</label>
                            <div class="col-lg-8">
                                <input type="text" id="tbx_comentario" class="form-control" />
                            </div>
                        </div>
                    </div>
                    <div id="divMsgEgreso"></div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" id="btn_nuevoEgreso" onclick="nuevoEgreso()" class="btn btn-success"><i class="fa fa-save"></i> Guardar</button>
                </div>
            </div>
        </div>
    </div>

    <script src="javascriptfunctions/a_rentable_resumen.js?ver=03.02.2022"></script>

    <!--slimscroll JavaScript -->
    <script src="js/jquery.slimscroll.js"></script>
    <!--Wave Effects -->
    <script src="js/waves.js"></script>
    <script src="plugins/bower_components/html5-editor/wysihtml5-0.3.0.js"></script>
    <script src="plugins/bower_components/html5-editor/bootstrap-wysihtml5.js"></script>


    <!-- wysuhtml5 Plugin JavaScript -->
    <script src="plugins/bower_components/tinymce/tinymce.min.js"></script>

    
</asp:Content>

