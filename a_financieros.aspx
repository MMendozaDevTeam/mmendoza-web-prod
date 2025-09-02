<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="a_financieros.aspx.vb" Inherits="a_financieros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/highcharts/code/highcharts.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/data.js"></script>
    <%--<script type="text/javascript" src="js/highcharts/code/modules/series-label.js"></script>--%>
    <script type="text/javascript" src="js/highcharts/code/modules/exporting.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/export-data.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/drilldown.js"></script>
    <script type="text/javascript" src="js/highcharts/code/modules/accessibility.js"></script>


    <style type="text/css">
        .small-box {
          border-radius: 0.50rem;
          box-shadow: 0 0 1px rgba(0, 0, 0, 0.125), 0 1px 3px rgba(0, 0, 0, 0.2);
          display: block;
          margin-bottom: 10px;
          position: relative;
          height:160px
        }

        .small-box > .inner {
          padding-top: 5px;
          padding-left: 10px;
        }

        .small-box > .inner > h3 {
            color: white;
            font-size:2em
        }

        .small-box > .inner > h5 {
            color: white;
            font-size:1.5em
        }

        .small-box > .inner > h2 {
            color: white;
            font-size:2.5em
        }

        .small-box > .small-box-footer {
          background-color: rgba(0, 0, 0, 0.1);
          color: rgba(255, 255, 255, 0.8);
          display: block;
          padding: 3px 0;
          position: relative;
          text-align: center;
          text-decoration: none;
          z-index: 10;
        }

        .small-box > .small-box-footer:hover {
          background-color: rgba(0, 0, 0, 0.15);
          color: #fff;
        }

        .custom-title-container {
          display: flex;
          align-items: center;
          justify-content: space-between;
          flex-wrap: wrap; /* en caso de pantallas muy pequeñas */
        }
        /* Contenedor para los controles: inputs y botón en línea */
        .custom-controls {
          display: flex;
          align-items: center;
          gap: 10px; /* espacio entre elementos */
        }
        /* Opcional: ajusta el ancho de los inputs */
        .custom-controls input {
          width: 120px;
        }
        /* Evitar márgenes verticales en el título */
        .page-title2 {
          margin: 0;
        }

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row bg-title" style="margin-bottom: 5px;">
    <div class="col-md-12 custom-title-container">
      <h4 class="page-title">Servicios Financieros</h4>
      <div class="control-group custom-controls">
        <h4>Seleccione rango de fechas:</h4>  
        <input type="date" class="form-control" style="width:140px" id="tbx_from" />A:
        <input type="date" class="form-control" style="width:140px" id="tbx_to" />
        <button type="button" onclick="refreshData()" class="btn btn-info"><i class="fa fa-redo"></i></button>
      </div>
    </div>
  </div>
    <div class="panel block1" style="padding: 5px; margin-bottom: 5px">
        <div class="row">
            <div class="col-sm-6 col-md-4">
                <div class="small-box bg-success">
                    <div class="inner">
                        <h3><span id="lbl_mes">INGRESOS</span></h3>                        
                        <h2><b><span id="lbl_ingresos_total"></span></b></h2>
                        <h5><span id="lbl_ingresos_facturas"></span> - Facturas</h5>
                    </div>
                    <a href="#" onclick="traerDetallesTable('ingresos')" class="small-box-footer">Detalles <i class="fas fa-arrow-circle-right"></i></a>
                </div>
            </div>
            <div class="col-sm-6 col-md-4">
                <div class="small-box bg-info">
                    <div class="inner">
                        <h3><span id="lbl_cuarto">EGRESOS</span></h3>
                        <h2><b><span id="lbl_egresos_total"></span></b></h2>
                        <h5><span id="lbl_egresos_facturas"></span> - Facturas</h5>
                    </div>

                    <a href="#" onclick="traerDetallesTable('egresos')" class="small-box-footer">Detalles <i class="fas fa-arrow-circle-right"></i></a>
                </div>
            </div>
            <div class="col-sm-6 col-md-4">
                <div class="small-box bg-inverse">
                    <div class="inner">
                        <h3><span>FLUJO</span></h3>
                        <h2 style="font-size:2.5em; margin-top:20px"><b><span id="lbl_flujo_total"></span></b></h2>
                        <h5 style="font-size:1.2em">Ingresos - Egresos</h5>
                    </div>
            
                </div>
            </div>            
        </div>
    </div>


     <div class="row">
        <label class="col-sm-1 col-form-label" style="text-align: right; margin-top:4px">Clasificación:</label>
        <div class="col-sm-11" style="text-align: left;">
            <select name="tipo" id="tipo" class="form-control">
                <option value="ingreso">Ingreso</option>
                <option value="egreso" selected>Egreso</option>
            </select>
        </div>
    </div>

     <div class="row" style="margin-top:5px;">
     <div class="col-md-12">
         <div >
             <div id="divGrafica"></div>
             <%--<a class="btn btn-primary btn-sm" style="width: 100%;" onclick="actualizar_grafica();"><span class="bold" style="color: white !important; display: none;" id="botongrafica">Actualizar tabla</span></a>--%>
         </div>
         <div class="panel block1" style="padding: 20px;">
             <div class="panel-heading" style="padding: 0px" >Resumen</div>
             <div id="divClientesActivos" class="table-responsive">
             </div>
         </div>
     </div>
 </div>

    <div class="panel block1" style="padding: 5px;">
        <div id="graficaVentas" style="height: 400px;width: 100%">
        </div>
    </div>
    <div class="panel block1" style="padding: 5px;">
        <div class="row">
            <div class="col-md-6">
                <div id="graficaGastos" style="height: 400px;width: 100%">
                </div>
            </div>
            <div class="col-md-6">
                <div id="graficaIngresos" style="height: 400px;width: 100%">
                </div>
            </div>
        </div>
    </div>
    <div class="panel block1" style="padding: 5px;">
        <div id="graficaEmpresasGastos" style="height: 400px;width: 100%">
        </div>
    </div>
    <div class="panel block1" style="padding: 5px;">
        <div id="graficaEmpresasIngresos" style="height: 400px;width: 100%">
        </div>
    </div>
    <div class="panel block1" style="padding: 5px;">
        <div id="divTablaPrincipal" class="table-responsive">

        </div>
    </div>
    
    

    <script src="javascriptfunctions/a_financieros.js?ver=02.19.2025"></script>
</asp:Content>

