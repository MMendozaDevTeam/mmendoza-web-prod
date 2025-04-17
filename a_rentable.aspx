<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_rentable.aspx.vb" Inherits="a_rentable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title">
        <div class="col-lg-3 col-md-4 col-sm-4 col-xs-12">
            <h4 class="page-title">ACTUALIZAR PRODUCTO DE ALQUILER</h4>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="panel" style="padding: 20px;">
                <div class="panel-heading">ACTUALIZAR PRODUCTO DE ALQUILER</div> 
                
                <div class="row">
                    
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-horizontal">
                                    <div class="form-group">
                                        <label class="col-md-12">Nombre<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <input id="tbx_nombre" type="text" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Descripcion<span class="help"> </span></label>
                                        <div class="col-md-12">
                                            <textarea id="tbx_descripcion" class="form-control" rows="4"></textarea>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-12">Clasificacion</label>
                                        <div class="col-sm-12">
                                            <select id="ddl_clasificacion" class="form-control">
                                                <option value="-">Seleccione...</option>
                                                <option value="AUTOS">AUTOS</option>
                                                <option value="FOODTRUCKS">FOODTRUCKS</option>                                                
                                            </select>
                                        </div>
                                    </div>
                                    <div id="divMsg"></div>
                                    <button id="btn_actualizarRentable" type="button" onclick="actualizarRentable()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Salvar cambios</button>
                                    
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                               
            </div>

            <div class="panel" style="padding: 20px;">
                <div class="panel-heading">Arrendatario
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-horizontal">
                                    <div class="form-group">
                                        <label class="col-md-12">Nombre Arrendatario</label>
                                        <div class="col-md-12">
                                            <input id="tbx_arrendatario" type="text" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Telefono de contacto</label>
                                        <div class="col-md-12">
                                            <input type="text" id="tbx_tel_arrendatario" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-md-12">Monto de renta</label>
                                        <div class="col-md-12">
                                            <input type="number" id="tbx_monto_renta" class="form-control">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-12">Dia de corte</label>
                                        <div class="col-sm-12">
                                            <select id="ddl_dia_corte" class="form-control">
                                                <option value="-">Seleccione...</option>
                                                <option value="LUNES">LUNES</option>
                                                <option value="MARTES">MARTES</option>
                                                <option value="MIERCOLES">MIERCOLES</option>
                                                <option value="JUEVES">JUEVES</option>
                                                <option value="VIERNES">VIERNES</option>
                                            </select>
                                        </div>
                                    </div>
                                    <%--<div class="form-group">
                                        <label class="col-md-12">Fecha de inicio del periodo</label>
                                        <div class="col-md-12">
                                            <input id="tbx_fecha_inicio" type="text" class="form-control datepicker">
                                        </div>
                                    </div>--%>                                    
                                    <div id="divMsgAddPeriodoDeRenta"></div>
                                    <button id="btn_addPeriodoRenta" type="button" onclick="addPeriodoRenta()" class="pull-right btn btn-success waves-effect waves-light m-r-10">Abrir periodo de renta</button>
                                    <button id="btn_desactivarPeriodoRenta" type="button" onclick="eliminarPeriodoRenta()" class="pull-right btn btn-danger waves-effect waves-light m-r-10">Marcar como disponible</button>
                                    <button id="btn_actualizarRegistroRenta" type="button" onclick="actualizarRegistroRenta()" class="pull-right btn btn-info waves-effect waves-light m-r-10">Actualizar informacion</button>
                                    
                                </div>
                            </div>
                        </div>   
                    </div>                    
                </div>                               
            </div>

        </div>
    </div>    
    
    <script src="javascriptfunctions/a_rentable.js?ver=03.02.2022"></script>

</asp:Content>

