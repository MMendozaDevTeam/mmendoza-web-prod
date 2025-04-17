<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" CodeFile="a_clientes.aspx.cs" Inherits="a_clientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style>
        .toggle-btn {
            background-color: #41b3f9;
            color: white;
            border: none;
            cursor: pointer;
            padding: 5px 10px;
            border-radius: 50%;
            font-size: 16px;
        }
        .btn-container {
            /*position: absolute;
            top: 100%;
            left: 0;
            background: white;
            box-shadow: 0px 4px 6px rgba(0, 0, 0, 0.1);
            padding: 5px;
            border-radius: 5px;
            z-index: 100;*/
        }
        .btn-container a {
            display: block;
            margin: 2px 0;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">Administrar clientes</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel block1" style="padding: 20px;">
                <button data-toggle="modal" data-target="#myModalCargarArchivos" type='button' class='btn btn-info btn-rounded pull-right' ><i class="fa fa-upload" ></i> Subir Archivos ChatBot</button>
                <hr />
                <div id="divClientesActivos" class="table-responsive">
                </div>
            </div>
        </div>
    </div>
    
    <div class="modal inmodal fade" id="myModalCargarArchivos" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Close</span></button>
                    <h4 class="modal-title">Carga de archivos para Chat WhatsApp</h4>                    
                </div>
                <div class="modal-body">
                    <p class="m-b-30 font-13">Favor de seleccionar los archivos</p>
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-md-12">Tipo de Archivo</label>
                            <div class="col-md-12">
                                <select class="form-control" id="ddl_tipoArchivos">
                                    <option value="-">Seleccione...</option>
                                    <option value="CONSTANCIA">Constancia Situacion Fiscal</option>
                                    <option value="OPINION">Opinion de Cumplimiento</option>
                                    <option value="CUADRO">Cuadro Mensual</option>
                                    <option value="PAGOS">Complementos Mensual</option>
                                </select>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-md-12">Archivos</label>
                            <div class="col-sm-12">
                                <input type="file" multiple id="archivos" class="form-control" />
                                <small>NOTA: Solo archvos de tipo PDF son permitidos: </small>
                            </div>
                        </div>                        
                        <div id="divMsgCargaArchivos">

                        </div>
                        
                        
                    </div>
                </div>
                <div class="modal-footer">    
                    <div id="divLoadingMsg" style="text-align:left; display:none">
                        <img src='/img/logo_draw.gif' style="position:absolute; margin-left:180px; margin-top:-200px; width:200px" />
                    </div>
                    <button type="button" class="btn btn-white" data-dismiss="modal">Cancelar</button>
                    <button type="button" id="btn_subirArchivos" onclick="subirArchivos()" class="btn btn-success">Subir archivos</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /row -->
    <script src="javascriptfunctions/a_clientes.js?ver=03.02.2022"></script>

</asp:Content>