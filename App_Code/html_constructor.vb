Imports System
Imports System.Data
Imports System.Diagnostics
Imports System.Net
Imports System.Net.Http
Imports System.Threading.Tasks
Imports Microsoft.VisualBasic
Imports Newtonsoft.Json.Linq
Imports Stripe

Public Class html_constructor

    Public Function buildDataTableQuery(ByVal ds As DataSet, ByVal idTable As String) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='" + idTable + "' class='table table-bordered table-striped table-hover'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"

        For i = 0 To ds.Tables(0).Columns.Count - 1
            htmlDiv += "	<th>" + ds.Tables(0).Columns(i).ColumnName.ToString() + "</th>"
        Next

        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            For m = 0 To ds.Tables(0).Columns.Count - 1
                htmlDiv += " <td>" + ds.Tables(0).Rows(j)(m).ToString() + "</td>"
            Next
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function datasetToSelect(ByVal ds As DataSet, ByVal controlID As String, ByVal valueCol As String, ByVal textCol As String) As String
        Dim element As String = ""

        element += "<select class='form-control' id='" + controlID + "'>"
        element += "<option value='-'>Seleccione...</option>"
        For i = 0 To ds.Tables(0).Rows.Count - 1
            element += "<option value='" + ds.Tables(0).Rows(i)(valueCol).ToString() + "'>" + ds.Tables(0).Rows(i)(textCol).ToString() + "</option>"
        Next
        element += "</select>"

        Return element
    End Function

    Public Function errorLabel(ByVal msg As String) As String
        Return "<div class='alert alert-danger'>" + msg + "</div>"
    End Function

    Public Function successLabel(ByVal msg As String) As String
        Return "<div class='alert alert-success'>" + msg + "</div>"
    End Function

    Public Function renderUserPageAccesesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table class='table table-striped table-bordered table-hover'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Página</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"
        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("page_name").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("description").ToString() + "</td>"
            htmlDiv += "        <td><div class='btn-group'>"
            htmlDiv += "            <button type='button' onclick='eliminarAccesoAPagina(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Eliminar</button>"
            htmlDiv += "        </div></td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderCuentasDeClienteTable(ds As DataSet) As String

        Dim htmlDiv As String = ""
        Dim instTemp As String = ""
        Dim instRow As String = ""

        For i = 0 To ds.Tables(0).Rows.Count - 1
            instRow = ds.Tables(0).Rows(i)("institution").ToString()
            If instTemp = instRow Then

                htmlDiv += "	<tr>"
                htmlDiv += "	    <td>" + ds.Tables(0).Rows(i)("type").ToString() + "</td>"
                htmlDiv += "	    <td>" + ds.Tables(0).Rows(i)("name").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("number").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("currency").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("category").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("balance").ToString() + "</td>"
                htmlDiv += "        <td><button type='button' onclick='cargarMovsCuenta(&apos;" + ds.Tables(0).Rows(i)("id_link").ToString() + "&apos;,&apos;" + ds.Tables(0).Rows(i)("id_account").ToString() + "&apos;)' class='btn btn-info btn-rounded'>Ver movimientos</button></td>"
                htmlDiv += "	</tr>"

                If i = ds.Tables(0).Rows.Count Then
                    'es la ultima linea -cerramos la tabla y el div
                    htmlDiv += "	</tbody>"
                    htmlDiv += "  </table>"
                    htmlDiv += "</div>"
                End If

            Else
                If i <> 0 Then
                    'cerrar la tabla y el div de la fecha anterior
                    htmlDiv += "	</tbody>"
                    htmlDiv += "  </table>"
                    htmlDiv += "</div>"
                    htmlDiv += "<hr /><br />"
                End If
                'primer div y tabla

                htmlDiv += "<h3 class='box-title'>" + instRow + " - " + ds.Tables(0).Rows(i)("institution_type").ToString() + "</h3>"
                htmlDiv += "<div>"
                htmlDiv += "  <table class='table table-striped table-bordered table-hover'>"

                htmlDiv += "	<thead>"
                htmlDiv += "	<tr>"
                htmlDiv += "        <th>Tipo</th>"
                htmlDiv += "        <th>Nombre</th>"
                htmlDiv += "        <th>Numero</th>"
                htmlDiv += "        <th>Moneda</th>"
                htmlDiv += "        <th>Categoria</th>"
                htmlDiv += "        <th>Balance</th>"
                htmlDiv += "        <th>Movimientos</th>"
                htmlDiv += "	</tr>"
                htmlDiv += "	</thead>"

                htmlDiv += "	<tbody>"

                htmlDiv += "	<tr>"
                htmlDiv += "	    <td>" + ds.Tables(0).Rows(i)("type").ToString() + "</td>"
                htmlDiv += "	    <td>" + ds.Tables(0).Rows(i)("name").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("number").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("currency").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("category").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("balance").ToString() + "</td>"
                htmlDiv += "        <td><button type='button' onclick='cargarMovsCuenta(&apos;" + ds.Tables(0).Rows(i)("id_link").ToString() + "&apos;,&apos;" + ds.Tables(0).Rows(i)("id_account").ToString() + "&apos;)' class='btn btn-info btn-rounded'>Ver movimientos</button></td>"
                htmlDiv += "	</tr>"
            End If

            instTemp = instRow
        Next

        Return htmlDiv

    End Function

    Public Function renderMovimientosClienteBancoMmendozaTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_divMovimientos_banco_mmendoza' class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Tipo</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Saldo Inicial</th>"
        htmlDiv += "        <th>Saldo Final</th>"
        htmlDiv += "        <th>Metodo</th>"
        htmlDiv += "        <th>Referencia</th>"
        ' htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("tipo").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("balance_original").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("balance_nuevo").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("metodo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("referencia").ToString() + "</td>"
            'htmlDiv += "        <td><div class='btn-group'>"
            'htmlDiv += "            <button type='button' onclick='eliminarPeriodoRenta(" + ds.Tables(0).Rows(j)("id").ToString() + "," + ds.Tables(0).Rows(j)("id_product").ToString() + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
            'htmlDiv += "        </div></td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderPeriodosDeRentaActivosTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Tel Arrendatario</th>"
        htmlDiv += "        <th>Monto de Renta</th>"
        htmlDiv += "        <th>Inicio del periodo</th>"
        htmlDiv += "        <th>Fin del periodo</th>"
        htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Numero de rentas</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("arrendatario").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("tel_arrendatario").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto_renta").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_inicio").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_fin_periodo").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("periodo").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("cantidad_pagos").ToString() + "</td>"
            htmlDiv += "        <td><div class='btn-group'>"
            htmlDiv += "            <button type='button' onclick='eliminarPeriodoRenta(" + ds.Tables(0).Rows(j)("id").ToString() + "," + ds.Tables(0).Rows(j)("id_product").ToString() + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
            htmlDiv += "        </div></td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderPagosDeCobroTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Método de Pago</th>"
        htmlDiv += "        <th>Referencia</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("metodo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("referencia").ToString() + "</td>"
            htmlDiv += "        <td><div class='btn-group'>"
            htmlDiv += "            <button type='button' onclick='eliminarPago(" + ds.Tables(0).Rows(j)("id").ToString() + "," + ds.Tables(0).Rows(j)("id_cobro").ToString() + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
            htmlDiv += "        </div></td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderPagosDeRentaTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Método de Pago</th>"
        htmlDiv += "        <th>Referencia</th>"
        htmlDiv += "        <th>Notas</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pago_realizado").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("metodo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("referencia").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("notas").ToString() + "</td>"
            htmlDiv += "        <td><div class='btn-group'>"
            htmlDiv += "            <button type='button' onclick='eliminarPagoDeRenta(" + ds.Tables(0).Rows(j)("id").ToString() + "," + ds.Tables(0).Rows(j)("id_renta").ToString() + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
            htmlDiv += "        </div></td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderReportePagosDeRentasTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id = 'tabla_pagos' class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Clasificacion</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Monto de renta</th>"
        htmlDiv += "        <th>Monto de pago</th>"
        htmlDiv += "        <th>Fecha de pago</th>"
        htmlDiv += "        <th>Método de Pago</th>"
        htmlDiv += "        <th>Referencia</th>"
        htmlDiv += "        <th>Notas</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("nombre").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("clasificacion").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("arrendatario").ToString() + "</td>"
            htmlDiv += "	    <td>" + Left(ds.Tables(0).Rows(j)("f_inicio").ToString(), 6) + " - " + Left(ds.Tables(0).Rows(j)("f_final").ToString(), 6) + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("monto_original").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pago_realizado").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("metodo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("referencia").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("notas").ToString() + "</td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderClientesBancoMmendozaTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_clientes_banco_mmendoza' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Cliente</th>"
        htmlDiv += "        <th>Usuario</th>"
        htmlDiv += "        <th>Saldo Actual</th>"
        htmlDiv += "        <th>Activo desde</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Cliente</th>"
        htmlDiv += "        <th>Saldo Actual</th>"
        htmlDiv += "        <th>Activo desde</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("name").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("user_name").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("current_balance_f").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("created_date").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <button type='button' onclick='openNuevoDepositoModal(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-success btn-rounded'>Deposito</button>"
            htmlDiv += "            <button type='button' onclick='openNuevoRetiroModal(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-rounded'>Retiro</button>"
            htmlDiv += "            <button type='button' onclick='getMovimientosCliente(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-info btn-rounded'>Ver movimientos</button>"
            htmlDiv += "            <button type='button' onclick='eliminarClienteBancoMmendoza(" + ds.Tables(0).Rows(j)("id").ToString() + "," + ds.Tables(0).Rows(j)("current_balance").ToString() + ")' class='btn btn-warning btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderPagosPendientesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""
        Dim cobroDateRow, mes, myYear, id_cobro, id_cliente As String
        Dim mifecha As Date

        htmlDiv += "<table id='tabla_pagospendientes' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>RFC</th>"
        htmlDiv += "        <th>Cliente</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Pago</th>"
        htmlDiv += "        <th>Pendiente</th>"
        htmlDiv += "        <th>Fecha último pago</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>RFC</th>"
        htmlDiv += "        <th>Cliente</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Pago</th>"
        htmlDiv += "        <th>Pendiente</th>"
        htmlDiv += "        <th>Fecha último pago</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            cobroDateRow = ds.Tables(0).Rows(j)("fecha").ToString()
            id_cliente = ds.Tables(0).Rows(j)("id_cliente").ToString()
            id_cobro = ds.Tables(0).Rows(j)("id").ToString()
            mifecha = Convert.ToDateTime(cobroDateRow)
            mes = parseMes(mifecha.Month)
            myYear = mifecha.Year.ToString()

            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("rfc").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("name").ToString() + "</td>"
            htmlDiv += "        <td>" + mes + " - " + myYear + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pendiente").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_ultimo_pago").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <button type='button' onclick='openNuevoPagoModal(" + id_cobro + "," + id_cliente + ")' class='btn btn-success btn-rounded'>Pagar</button>"
            htmlDiv += "            <button type='button' onclick='cargarPagosDeCobro(" + id_cobro + ")' class='btn btn-info btn-rounded'>Ver pagos</button>"
            htmlDiv += "            <button type='button' onclick='eliminarCobro(" + id_cobro + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderRentasConPagosPendientesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_pagospendientes' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Dia corte</th>"
        htmlDiv += "        <th>Fecha Inicio</th>"
        htmlDiv += "        <th>Fecha Final</th>"
        htmlDiv += "        <th>Monto Renta</th>"
        htmlDiv += "        <th>Monto Pendiente</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Dia corte</th>"
        htmlDiv += "        <th>Fecha Inicio</th>"
        htmlDiv += "        <th>Fecha Final</th>"
        htmlDiv += "        <th>Monto Renta</th>"
        htmlDiv += "        <th>Monto Pendiente</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("nombre").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("dia_corte").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_inicio").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_final").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("monto_original").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("monto_pendiente").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("arrendatario").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <button type='button' onclick='openNuevoPagoDeRentaModal(" + ds.Tables(0).Rows(j)("id_renta").ToString() + ")' class='btn btn-success btn-rounded'>Pagar</button>"
            htmlDiv += "            <button type='button' onclick='cargarDatosDeRenta(" + ds.Tables(0).Rows(j)("id_renta").ToString() + ")' class='btn btn-info btn-rounded'>Editar</button>"
            htmlDiv += "            <button type='button' onclick='cargarPagosDeRenta(" + ds.Tables(0).Rows(j)("id_renta").ToString() + ")' class='btn btn-info btn-rounded'>Ver pagos</button>"
            htmlDiv += "            <button type='button' onclick='eliminarRenta(" + ds.Tables(0).Rows(j)("id_renta").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderPagosPendientesClienteTable(ds As DataSet, admin As Boolean) As String
        Dim htmlDiv As String = ""
        Dim cobroDateRow, mes, myYear, id_cobro, id_cliente As String
        Dim mifecha As Date

        htmlDiv += "<table class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Pago</th>"
        htmlDiv += "        <th>Pendiente</th>"
        htmlDiv += "        <th>Fecha último pago</th>"
        htmlDiv += "        <th>Notas</th>"
        'htmlDiv += "        <th></th>"
        If admin Then
            'htmlDiv += "        <th></th>"
        End If
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"
        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            cobroDateRow = ds.Tables(0).Rows(j)("fecha").ToString()
            id_cliente = ds.Tables(0).Rows(j)("id_cliente").ToString()
            id_cobro = ds.Tables(0).Rows(j)("id").ToString()
            mifecha = Convert.ToDateTime(cobroDateRow)
            mes = parseMes(mifecha.Month)
            myYear = mifecha.Year.ToString()

            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + mes + " - " + myYear + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pendiente").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_ultimo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("notas").ToString() + "</td>"
            'htmlDiv += "        <td><div class='btn-group'>"
            'htmlDiv += "            <a href='c_pago_enlinea.aspx?id_cobro=" + id_cobro + "' class='btn btn-info btn-xs'><i class='fa fa-money'></i> Pagar</a>"
            'htmlDiv += "        </div></td>"
            If admin Then
                'htmlDiv += "        <td><div class='btn-group'>"
                'htmlDiv += "            <button type='button' onclick='eliminarCobro(" + id_cobro + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
                'htmlDiv += "            <button type='button' onclick='openNuevoPagoModal(" + id_cobro + "," + id_cliente + ")' class='btn btn-success btn-xs'>Pagar</button>"
                'htmlDiv += "            <button type='button' onclick='cargarPagosDeCobro(" + id_cobro + ")' class='btn btn-default btn-xs'>Ver pagos</button>"
                'htmlDiv += "        </div></td>"
            End If
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderPagosPendientesClienteTestTable(ds As DataSet, admin As Boolean) As String
        Dim htmlDiv As String = ""
        Dim cobroDateRow, mes, myYear, id_cobro, id_cliente As String
        Dim mifecha As Date

        htmlDiv += "<table class='table table-striped table-bordered table-hover dataTables-example'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Pago</th>"
        htmlDiv += "        <th>Pendiente</th>"
        htmlDiv += "        <th>Fecha último pago</th>"
        htmlDiv += "        <th>Notas</th>"
        htmlDiv += "        <th></th>"
        If admin Then
            'htmlDiv += "        <th></th>"
        End If
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"
        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            cobroDateRow = ds.Tables(0).Rows(j)("fecha").ToString()
            id_cliente = ds.Tables(0).Rows(j)("id_cliente").ToString()
            id_cobro = ds.Tables(0).Rows(j)("id").ToString()
            mifecha = Convert.ToDateTime(cobroDateRow)
            mes = parseMes(mifecha.Month)
            myYear = mifecha.Year.ToString()

            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + mes + " - " + myYear + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("pendiente").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_ultimo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("notas").ToString() + "</td>"
            htmlDiv += "        <td><div class='btn-group'>"
            htmlDiv += "            <a href='c_pago_enlinea.aspx?id_cobro=" + id_cobro + "' class='btn btn-info btn-xs'><i class='fa fa-money'></i> Pagar</a>"
            htmlDiv += "        </div></td>"
            If admin Then
                'htmlDiv += "        <td><div class='btn-group'>"
                'htmlDiv += "            <button type='button' onclick='eliminarCobro(" + id_cobro + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
                'htmlDiv += "            <button type='button' onclick='openNuevoPagoModal(" + id_cobro + "," + id_cliente + ")' class='btn btn-success btn-xs'>Pagar</button>"
                'htmlDiv += "            <button type='button' onclick='cargarPagosDeCobro(" + id_cobro + ")' class='btn btn-default btn-xs'>Ver pagos</button>"
                'htmlDiv += "        </div></td>"
            End If
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function generarReportePagosRealizados(ds As DataSet) As String
        Dim htmlDiv As String = ""
        Dim cobroDateRow, mes, myYear As String
        Dim mifecha As Date

        htmlDiv += "<table id = 'tabla_pagos' class='table table-striped table-bordered table-hover dataTables-example' id='tabla_historial'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Cliente</th>"
        htmlDiv += "        <th>RFC</th>"
        htmlDiv += "        <th>Fecha de cobro</th>"
        htmlDiv += "        <th>Monto de cobro</th>"
        htmlDiv += "        <th>Fecha de pago</th>"
        htmlDiv += "        <th>Monto de pago</th>"
        htmlDiv += "        <th>Método de pago</th>"
        htmlDiv += "        <th>Referencia</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"
        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            cobroDateRow = ds.Tables(0).Rows(j)("fecha").ToString()
            mifecha = Convert.ToDateTime(cobroDateRow)
            mes = parseMes(mifecha.Month)
            myYear = mifecha.Year.ToString()

            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("name").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("rfc").ToString() + "</td>"
            htmlDiv += "        <td>" + mes + " - " + myYear + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto_pagado").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("metodo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("referencia").ToString() + "</td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function cargarHistorialDePagosCliente(ds As DataSet, admin As Boolean) As String
        Dim htmlDiv As String = ""
        Dim cobroDateRow, mes, myYear, id_cobro, id_cliente, id_pago As String
        Dim mifecha As Date

        htmlDiv += "<table class='table table-striped table-bordered table-hover dataTables-example' id='tabla_historial'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Fecha de cobro</th>"
        htmlDiv += "        <th>Monto de cobro</th>"
        htmlDiv += "        <th>Notas</th>"
        htmlDiv += "        <th>Fecha de pago</th>"
        htmlDiv += "        <th>Monto de pago</th>"
        htmlDiv += "        <th>Método de pago</th>"
        htmlDiv += "        <th>Referencia</th>"
        If admin Then
            htmlDiv += "        <th></th>"
        End If
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"
        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            cobroDateRow = ds.Tables(0).Rows(j)("fecha").ToString()
            id_cliente = ds.Tables(0).Rows(j)("id_cliente").ToString()
            id_cobro = ds.Tables(0).Rows(j)("id_cobro").ToString()
            id_pago = ds.Tables(0).Rows(j)("id").ToString()
            mifecha = Convert.ToDateTime(cobroDateRow)
            mes = parseMes(mifecha.Month)
            myYear = mifecha.Year.ToString()

            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + mes + " - " + myYear + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("notas").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("monto_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("metodo_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("referencia").ToString() + "</td>"
            If admin Then
                htmlDiv += "        <td><div class='btn-group'>"
                htmlDiv += "            <button type='button' onclick='eliminarPago(" + id_pago + "," + id_cobro + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Borrar</button>"
                'htmlDiv += "            <button type='button' onclick='openNuevoPagoModal(" + id_cobro + "," + id_cliente + ")' class='btn btn-success btn-xs'>Pagar</button>"
                'htmlDiv += "            <button type='button' onclick='cargarPagosDeCobro(" + id_cobro + ")' class='btn btn-default btn-xs'>Ver pagos</button>"
                htmlDiv += "        </div></td>"
            End If
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderUserFunctionAccesesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table class='table table-striped table-bordered table-hover'>"
        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Funcion</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"
        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("function_name").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("description").ToString() + "</td>"
            htmlDiv += "        <td><div class='btn-group'>"
            htmlDiv += "            <button type='button' onclick='eliminarAccesoAFuncion(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-xs'><i class='fa fa-trash'></i> Eliminar</button>"
            htmlDiv += "        </div></td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderEmpleadosTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_empleados' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Nombre</th>"
        htmlDiv += "        <th>Email</th>"
        htmlDiv += "        <th>Puesto</th>"
        htmlDiv += "        <th>Perfil</th>"
        htmlDiv += "        <th>Nombre usuario</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Nombre</th>"
        htmlDiv += "        <th>Email</th>"
        htmlDiv += "        <th>Puesto</th>"
        htmlDiv += "        <th>Perfil</th>"
        htmlDiv += "        <th>Nombre usuario</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("nombre").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("email").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("puesto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("perfil").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("username").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <a href='a_usuario.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Editar</a>"
            htmlDiv += "            <button type='button' onclick='eliminarEmpleado(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderClientesTable(ds As DataSet) As String
        Dim htmlDiv As New StringBuilder()

        htmlDiv.AppendLine("<table id='tabla_clientes' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>")
        htmlDiv.AppendLine("    <thead>")
        htmlDiv.AppendLine("    <tr>")
        htmlDiv.AppendLine("        <th>Accion</th>")
        htmlDiv.AppendLine("        <th>Nombre</th>")
        htmlDiv.AppendLine("        <th>RFC</th>")
        htmlDiv.AppendLine("        <th>CFDIS (" + DateTime.Now.Year.ToString() + ")</th>")
        htmlDiv.AppendLine("        <th>Fiel</th>")

        htmlDiv.AppendLine("    </tr>")
        htmlDiv.AppendLine("    </thead>")
        htmlDiv.AppendLine("    <tfoot>")
        htmlDiv.AppendLine("    <tr>")
        htmlDiv.AppendLine("        <th>Accion</th>")
        htmlDiv.AppendLine("        <th>Nombre</th>")
        htmlDiv.AppendLine("        <th>RFC</th>")
        htmlDiv.AppendLine("        <th>CFDIS (" + DateTime.Now.Year.ToString() + ")</th>")
        htmlDiv.AppendLine("        <th>Fiel</th>")

        htmlDiv.AppendLine("    </tr>")
        htmlDiv.AppendLine("    </tfoot>")
        htmlDiv.AppendLine("    <tbody>")

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv.AppendLine("    <tr>")
            htmlDiv.AppendLine("    <td>")
            htmlDiv.AppendLine("        <button class='btn btn-secondary btn-rounded toggle-btn' onclick='toggleButtons(event, this)'>&#9662;</button>")
            htmlDiv.AppendLine("        <div class='btn-container' style='display: none;'>")
            htmlDiv.AppendLine("        <a  href='a_cliente.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Editar</a>")
            If ds.Tables(0).Rows(j)("Clasificacion").ToString() = "Cliente" Then
                htmlDiv.AppendLine("            <a  href='a_clientes_archivos.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Archivos</a>")
            End If
            htmlDiv.AppendLine("        <a  href='a_clientes_pagos.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Pagos</a>")
            htmlDiv.AppendLine("        <a  href='a_cliente_xml.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>XML</a>")
            htmlDiv.AppendLine("        <a  href='a_financieros.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Servicios financieros</a>")
            htmlDiv.AppendLine("        <a  href='#' onclick='eliminarCliente(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger  btn-rounded' >ELIMINAR</a>")
            htmlDiv.AppendLine("        </div>")
            htmlDiv.AppendLine("    </td>")
            htmlDiv.AppendLine("        <td>" + ds.Tables(0).Rows(j)("Nombre").ToString() + "</td>")
            htmlDiv.AppendLine("        <td>" + ds.Tables(0).Rows(j)("RFC").ToString() + "</td>")
            htmlDiv.AppendLine("        <td>" + ds.Tables(0).Rows(j)("cfdiscount").ToString() + "</td>")
            'If ds.Tables(0).Rows(j)("validFiel").ToString() = "1" Then
            '    htmlDiv.AppendLine("        <td>✅</td>")
            'ElseIf ds.Tables(0).Rows(j)("validFiel").ToString() = "0" Then
            '    htmlDiv.AppendLine("        <td>❌</td>")
            'ElseIf ds.Tables(0).Rows(j)("validFiel").ToString() = "2" Then
            '    htmlDiv.AppendLine("        <td>🔃</td>")
            'End If

            If ds.Tables(0).Rows(j)("validFiel").ToString() = "1" Then
                htmlDiv.AppendLine("        <td>✅</td>")
            ElseIf ds.Tables(0).Rows(j)("validFiel").ToString() = "0" Then
                htmlDiv.AppendLine("        <td>❌</td>")
            ElseIf ds.Tables(0).Rows(j)("validFiel").ToString() = "2" Then
                htmlDiv.AppendLine("        <td>🔃</td>")
            Else
                htmlDiv.AppendLine("        <td>?</td>") ' Valor por defecto para evitar romper tabla
            End If

            htmlDiv.AppendLine("    </tr>")
        Next

        htmlDiv.AppendLine("    </tbody>")
        htmlDiv.AppendLine("</table>")

        Return htmlDiv.ToString()
    End Function

    Public Function renderClientesConCuentasBancoTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_clientes' class='table table-hover table-bordered table-striped' cellspacing='0'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "         <th>Nombre</th>"
        htmlDiv += "        <th>RFC</th>"
        htmlDiv += "        <th></th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Nombre</th>"
        htmlDiv += "        <th>RFC</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("name").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("rfc").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <a  href='a_cuentas_cliente.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Ver cuentas</a>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"

        htmlDiv += "</table>"
        Return htmlDiv
    End Function

    Public Function datasetToSelectXML(ByVal ds As DataSet) As String
        Dim element As String = ""

        element += "<select class='form-control' id='selectXML' onchange='cargarReporteXML()'>"
        For i = 0 To ds.Tables(0).Rows.Count - 1
            element += "<option value='" + ds.Tables(0).Rows(i)("mes").ToString() + "-" + ds.Tables(0).Rows(i)("año").ToString() + "'>" + parseMes(ds.Tables(0).Rows(i)("mes").ToString()) + "/" + ds.Tables(0).Rows(i)("año").ToString() + "</option>"
        Next
        element += "</select>"

        Return element
    End Function

    Public Function renderXMLTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_XML' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "         <th>UUID</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Emisor</th>"
        htmlDiv += "        <th>Receptor</th>"
        htmlDiv += "        <th>IVA 8%</th>"
        htmlDiv += "        <th>IVA 16%</th>"
        htmlDiv += "        <th>Total trasladados</th>"
        htmlDiv += "        <th>Retencion ISR</th>"
        htmlDiv += "        <th>Retencion IVA</th>"
        htmlDiv += "        <th>Total retenidos</th>"
        htmlDiv += "        <th>Sub total</th>"
        htmlDiv += "        <th>Total</th>"
        htmlDiv += "        <th>Moneda</th>"
        htmlDiv += "        <th>Clasificacion</th>"
        htmlDiv += "        <th>Descuento</th>"
        htmlDiv += "        <th>Tipo de Comprobante</th>"
        'htmlDiv += "        <th>Clave Producto Servicio</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "         <th>UUID</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Emisor</th>"
        htmlDiv += "        <th>Receptor</th>"
        htmlDiv += "        <th>IVA 8%</th>"
        htmlDiv += "        <th>IVA 16%</th>"
        htmlDiv += "        <th>Total trasladados</th>"
        htmlDiv += "        <th>Retencion ISR</th>"
        htmlDiv += "        <th>Retencion IVA</th>"
        htmlDiv += "        <th>Total retenidos</th>"
        htmlDiv += "        <th>Sub total</th>"
        htmlDiv += "        <th>Total</th>"
        htmlDiv += "        <th>Moneda</th>"
        htmlDiv += "        <th>Clasificacion</th>"
        htmlDiv += "        <th>Descuento</th>"
        htmlDiv += "        <th>Tipo de comprobante</th>"
        'htmlDiv += "        <th>Clave Producto Servicio</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(2).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(2).Rows(j)("uuid").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("fecha").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("emisor").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("receptor").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("iva8").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("iva16").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("totaltrasladados").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("retISR").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("retIVA").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("totalretenidos").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("subtotal").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("total").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("Moneda").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("clasificacion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("descuento").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("Tipo de comprobante").ToString() + "</td>"
            'htmlDiv += "        <td>" + ds.Tables(2).Rows(j)("claveProductoServicio").ToString() + "</td>"

            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"

        htmlDiv += "</table>"


        If (ds.Tables(0).Rows.Count > 0) Then
            htmlDiv += "<input id='Egreso'  type='hidden' value='" + ds.Tables(0).Rows(0)("Total").ToString() + "'>"
            htmlDiv += "<input id='input_e_iva'  type='hidden' value='" + ds.Tables(0).Rows(0)("iva").ToString() + "'>"
            htmlDiv += "<input id='input_e_retISR'  type='hidden' value='" + ds.Tables(0).Rows(0)("retISR").ToString() + "'>"
            htmlDiv += "<input id='input_e_retIVA'  type='hidden' value='" + ds.Tables(0).Rows(0)("retIVA").ToString() + "'>"
            htmlDiv += "<input id='input_e_Subtotal'  type='hidden' value='" + ds.Tables(0).Rows(0)("Subtotal").ToString() + "'>"
        Else
            htmlDiv += "<input id='Egreso'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_e_iva'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_e_retISR'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_e_retIVA'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_e_Subtotal'  type='hidden' value='0'>"
        End If

        If (ds.Tables(1).Rows.Count > 0) Then
            htmlDiv += "<input id='Ingreso'  type='hidden' value='" + ds.Tables(1).Rows(0)("Total").ToString() + "'>"
            htmlDiv += "<input id='input_i_iva'  type='hidden' value='" + ds.Tables(1).Rows(0)("iva").ToString() + "'>"
            htmlDiv += "<input id='input_i_retISR'  type='hidden' value='" + ds.Tables(1).Rows(0)("retISR").ToString() + "'>"
            htmlDiv += "<input id='input_i_retIVA'  type='hidden' value='" + ds.Tables(1).Rows(0)("retIVA").ToString() + "'>"
            htmlDiv += "<input id='input_i_Subtotal'  type='hidden' value='" + ds.Tables(1).Rows(0)("Subtotal").ToString() + "'>"
        Else
            htmlDiv += "<input id='Ingreso'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_i_iva'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_i_retISR'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_i_retIVA'  type='hidden' value='0'>"
            htmlDiv += "<input id='input_i_Subtotal'  type='hidden' value='0'>"
        End If

        If (ds.Tables(3).Rows.Count > 0) Then
            htmlDiv += "<input id='Ingreso_bancario'  type='hidden' value='" + ds.Tables(3).Rows(0)("ingreso").ToString() + "'>"
        Else
            htmlDiv += "<input id='Ingreso_bancario'  type='hidden' value='0'>"
        End If


        Return htmlDiv
    End Function

    Public Function renderNoticiasTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_noticias' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Título</th>"
        'htmlDiv += "        <th style='max-width:400px;'>Descripcion</th>"
        htmlDiv += "        <th>Creacion</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Título</th>"
        'htmlDiv += "        <th style='max-width:400px;'>Descripcion</th>"
        htmlDiv += "        <th>Creacion</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("titulo").ToString() + "</td>"
            'htmlDiv += "        <td style='max-width:400px;'>" + ds.Tables(0).Rows(j)("descripcion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("Creacion").ToString() + "</td>"
            htmlDiv += "        <td>"


            htmlDiv += "            <a href='a_noticia.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Visualizar notificacion</a>    "
            htmlDiv += "            <button  type='button' onclick='eliminarNoticia(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"

        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderNotificacionesDefault(ds As DataSet, notificaciones As Integer) As String
        Dim htmlDiv As String = ""

        Dim contador As Integer = ds.Tables(0).Rows.Count - 1

        If contador > 2 And notificaciones = 3 Then
            contador = 2
        End If

        For j = 0 To contador

            htmlDiv += "<div Class='col-md-4 col-sm-6'>"
            htmlDiv += "<div Class='news-thumb wow fadeInUp' data-wow-delay='0.6s'>"
            htmlDiv += "<a href = 'notificacion.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' >"

            If ds.Tables(0).Rows(j)("portada").ToString() <> "" Then
                htmlDiv += "<img src='" + ds.Tables(0).Rows(j)("portada").ToString() + "' Class='img-responsive' alt=''>"
            Else
                htmlDiv += "<img src='images/news-image2.jpg' Class='img-responsive' alt=''>"
            End If


            htmlDiv += "</a>"
            htmlDiv += "<div Class='news-info'>"
            htmlDiv += "<span> " + ds.Tables(0).Rows(j)("Creacion").ToString() + "</span>"
            htmlDiv += "<h3> <a href = 'notificacion.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' > " + ds.Tables(0).Rows(j)("titulo").ToString() + "</a></h3>"
            htmlDiv += "<p> " + ds.Tables(0).Rows(j)("Descripcion").ToString() + "</p>"
            htmlDiv += "</div>"
            htmlDiv += "</div>"
            htmlDiv += "</div>"

        Next


        Return htmlDiv
    End Function

    Public Function renderNotificacionesTabla(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_noticias' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Título</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Creacion</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Título</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Creacion</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("titulo").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("descripcion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("Creacion").ToString() + "</td>"
            htmlDiv += "        <td>"


            htmlDiv += "            <a href = 'notificacion.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Visualizar notificacion</a>    "
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"

        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderArchivos(ds As DataSet, adminArea As Boolean) As String
        Dim htmlDiv As String = ""
        Dim fileDate As String = ""
        Dim fileDateRow As String = ""

        For i = 0 To ds.Tables(0).Rows.Count - 1
            fileDateRow = ds.Tables(0).Rows(i)("fileDate").ToString()
            If fileDate = fileDateRow Then

                htmlDiv += "	<tr>"
                htmlDiv += "	    <td>" + ds.Tables(0).Rows(i)("fileName").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("fileExt").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("upload_by_employee").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("upload_date").ToString() + "</td>"
                htmlDiv += "        <td><button type='button' onclick='bajarArchivo(" + ds.Tables(0).Rows(i)("id").ToString() + ")' class='btn btn-info btn-rounded'>Descargar</a></td>"
                If adminArea Then
                    htmlDiv += "        <td><button type='button' onclick='borrarArchivo(" + ds.Tables(0).Rows(i)("id").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button></td>"
                End If

                htmlDiv += "	</tr>"



                If i = ds.Tables(0).Rows.Count Then
                    'es la ultima linea -cerramos la tabla y el div
                    htmlDiv += "	</tbody>"
                    htmlDiv += "  </table>"
                    htmlDiv += "</div>"
                End If

            Else
                If i <> 0 Then
                    'cerrar la tabla y el div de la fecha anterior
                    htmlDiv += "	</tbody>"
                    htmlDiv += "  </table>"
                    htmlDiv += "</div>"
                    htmlDiv += "<hr /><br />"
                End If
                'primer div y tabla
                Dim mifecha As Date = Convert.ToDateTime(fileDateRow)
                Dim mes As String = parseMes(mifecha.Month)
                Dim myYear As String = mifecha.Year.ToString()

                htmlDiv += "<h3 class='box-title'>Archivos de " + mes + " - " + myYear + "</h3>"
                htmlDiv += "<div>"
                htmlDiv += "  <table class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

                htmlDiv += "	<thead>"
                htmlDiv += "	<tr>"
                htmlDiv += "        <th>Archivo</th>"
                htmlDiv += "        <th>Extension</th>"
                htmlDiv += "        <th>Actualizado por</th>"
                htmlDiv += "        <th>Fecha</th>"
                htmlDiv += "        <th>Descarga</th>"
                If adminArea Then
                    htmlDiv += "        <th>Borrar</th>"
                End If
                htmlDiv += "	</tr>"
                htmlDiv += "	</thead>"

                htmlDiv += "	<tbody>"

                htmlDiv += "	<tr>"
                htmlDiv += "	    <td>" + ds.Tables(0).Rows(i)("fileName").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("fileExt").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("upload_by_employee").ToString() + "</td>"
                htmlDiv += "        <td>" + ds.Tables(0).Rows(i)("upload_date").ToString() + "</td>"
                htmlDiv += "        <td><button type='button' onclick='bajarArchivo(" + ds.Tables(0).Rows(i)("id").ToString() + ")' class='btn btn-info btn-rounded'>Descargar</a></td>"
                If adminArea Then
                    htmlDiv += "        <td><button type='button' onclick='borrarArchivo(" + ds.Tables(0).Rows(i)("id").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button></td>"
                End If
                htmlDiv += "	</tr>"
            End If

            fileDate = fileDateRow
        Next

        Return htmlDiv
    End Function

    Public Function renderserviciosfinancieros_generalTable(ds As DataSet, rfc As String, tipo As String) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_resumen' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Clave</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Inversion</th>"
        htmlDiv += "        <th>Ingreso</th>"
        htmlDiv += "        <th>%</th>"
        If tipo = "egreso" Then
            htmlDiv += "        <th style='width:250px;'>Tipo de egreso</th>"
            htmlDiv += "        <th style='width:250px;'>Clasificar</th>"
        End If
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "         <th>Clave</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Inversion</th>"
        htmlDiv += "        <th>Ingreso</th>"
        htmlDiv += "        <th>%</th>"
        If tipo = "egreso" Then
            htmlDiv += "        <th style='width:250px;'>Tipo de egreso</th>"
            htmlDiv += "        <th style='width:250px;'>Clasificar</th>"
        End If
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1

            If ds.Tables(0).Rows(j)("acumulado").ToString() = "1" Then
                htmlDiv += "	<tr style='color:orange;'>"
            Else
                htmlDiv += "	<tr>"
            End If

            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("clave").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("descripcion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("inversion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("Ingreso").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("porcentaje").ToString() + "</td>"

            If tipo = "egreso" Then


                If ds.Tables(0).Rows(j)("egreso").ToString() = "Sin clasificar" Then
                    htmlDiv += "        <td id='tabla_egreso_" + j.ToString() + "'>* " + ds.Tables(0).Rows(j)("egreso").ToString() + "</td>"
                Else
                    htmlDiv += "        <td id='tabla_egreso_" + j.ToString() + "'>" + ds.Tables(0).Rows(j)("egreso").ToString() + "</td>"
                End If

                htmlDiv += "        <td>"
                If ds.Tables(0).Rows(j)("egreso").ToString() = "administrativo" Then
                    htmlDiv += "        <div class='radio-list'>"
                    htmlDiv += "        <label Class='radio-inline p-0'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio1_" + j.ToString() + "' value='option1_" + j.ToString() + "' checked onchange='egresofuncion(1," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio1_" + j.ToString() + "'>Administrativo</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        <label class='radio-inline'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio2_" + j.ToString() + "' value='option2_" + j.ToString() + "' onchange='egresofuncion(2," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio2_" + j.ToString() + "'>Operativo</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        <label class='radio-inline'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio3_" + j.ToString() + "' value='option3_" + j.ToString() + "' onchange='egresofuncion(3," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio3_" + j.ToString() + "'>Sin clasificar</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        </div>"
                ElseIf ds.Tables(0).Rows(j)("egreso").ToString() = "operativo" Then
                    htmlDiv += "        <div class='radio-list'>"
                    htmlDiv += "        <label Class='radio-inline p-0'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio1_" + j.ToString() + "' value='option1_" + j.ToString() + "' onchange='egresofuncion(1," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio1_" + j.ToString() + "'>Administrativo</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        <label class='radio-inline'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio2_" + j.ToString() + "' value='option2_" + j.ToString() + "' checked onchange='egresofuncion(2," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio2_" + j.ToString() + "'>Operativo</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        <label class='radio-inline'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio3_" + j.ToString() + "' value='option3_" + j.ToString() + "' onchange='egresofuncion(3," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio3_" + j.ToString() + "'>Sin clasificar</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        </div>"
                Else
                    htmlDiv += "        <div class='radio-list'>"
                    htmlDiv += "        <label Class='radio-inline p-0'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio1_" + j.ToString() + "' value='option1_" + j.ToString() + "' onchange='egresofuncion(1," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio1_" + j.ToString() + "'>Administrativo</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        <label class='radio-inline'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio2_" + j.ToString() + "' value='option2_" + j.ToString() + "' onchange='egresofuncion(2," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio2_" + j.ToString() + "'>Operativo</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        <label class='radio-inline'>"
                    htmlDiv += "            <div class='radio radio-info'>"
                    htmlDiv += "                <input type='radio' name='radio_" + j.ToString() + "' id='radio3_" + j.ToString() + "' value='option3_" + j.ToString() + "' checked onchange='egresofuncion(3," + j.ToString() + "," + ds.Tables(0).Rows(j)("clave").ToString() + ");'>"
                    htmlDiv += "                <label for='radio3_" + j.ToString() + "'>Sin clasificar</label>"
                    htmlDiv += "            </div>"
                    htmlDiv += "        </label>"
                    htmlDiv += "        </div>"
                End If
                htmlDiv += "        </td>"

            End If

            htmlDiv += "        <td>"
            htmlDiv += "            <a href='a_serviciosfinancierosdetalles.aspx?c=" + ds.Tables(0).Rows(j)("clave").ToString() + "' class='btn btn-info btn-rounded'>Consultar</a>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderserviciosfinancieros_generalTableCliente(ds As DataSet, rfc As String, vista As String, id_user As String, tipo As String, inicio As String, fin As String) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_resumen' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Clave</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Inversion</th>"
        htmlDiv += "        <th>Porcentaje contra los ingresos</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "         <th>Clave</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Inversion</th>"
        htmlDiv += "        <th>Porcentaje contra los ingresos</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1

            If ds.Tables(0).Rows(j)("acumulado").ToString() = "1" Then
                htmlDiv += "	<tr style='color:orange;'>"
            Else
                htmlDiv += "	<tr>"
            End If

            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("clave").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("descripcion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("inversion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("porcentaje").ToString() + "</td>"
            htmlDiv += "        <td>"

            If vista = "admin" Then
                htmlDiv += "<a href='a_serviciosFinancierosDesglose.aspx?c=" + ds.Tables(0).Rows(j)("clave").ToString() + "&id=" + id_user + "&tipo=" + tipo + "&inicio=" + inicio + "&fin=" + fin + " ' class='btn btn-info btn-rounded'>Consultar</a>"
            Else
                htmlDiv += "<a href='c_serviciosfinancierosdetalles.aspx?c=" + ds.Tables(0).Rows(j)("clave").ToString() + "' class='btn btn-info btn-rounded'>Consultar</a>"
            End If

            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderserviciosfinancieros_detallesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<input type='hidden' id='hid_inversion' value='" + ds.Tables(1).Rows(0)("inversion").ToString() + "'>"
        htmlDiv += "<input type='hidden' id='hid_descripcion' value='" + ds.Tables(2).Rows(0)("descripcion").ToString() + "'>"

        htmlDiv += "<table id='tabla_resumen' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>UUID</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Emisor o Cliente</th>"
        htmlDiv += "        <th>Razon social</th>"
        htmlDiv += "        <th>Moneda</th>"
        htmlDiv += "        <th>Cantidad</th>"
        htmlDiv += "        <th>Unidad</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Valor unitario</th>"
        htmlDiv += "        <th>Importe</th>"
        htmlDiv += "        <th>Descuento</th>"
        htmlDiv += "        <th>IVA</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>UUID</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Emisor o Cliente</th>"
        htmlDiv += "        <th>Razon social</th>"
        htmlDiv += "        <th>Moneda</th>"
        htmlDiv += "        <th>Cantidad</th>"
        htmlDiv += "        <th>Unidad</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Valor unitario</th>"
        htmlDiv += "        <th>Importe</th>"
        htmlDiv += "        <th>Descuento</th>"
        htmlDiv += "        <th>IVA</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1

            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("uuid").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("emisor").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("RazonSocialEmisor").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("moneda").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("cantidad").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("unidad").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("descripcion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("valorunitario").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("importe").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("descuento").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("IVA").ToString() + "</td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function parseMes(ByVal elMes As Integer) As String
        Select Case elMes
            Case 1
                Return "ENERO"
            Case 2
                Return "FEBRERO"
            Case 3
                Return "MARZO"
            Case 4
                Return "ABRIL"
            Case 5
                Return "MAYO"
            Case 6
                Return "JUNIO"
            Case 7
                Return "JULIO"
            Case 8
                Return "AGOSTO"
            Case 9
                Return "SEPTIEMBRE"
            Case 10
                Return "OCTUBRE"
            Case 11
                Return "NOVIEMBRE"
            Case 12
                Return "DICIEMBRE"
            Case Else
                Return "NA"
        End Select
    End Function

    Public Function renderRentablesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_rentables' class='display table table-hover table-striped' cellspacing='0' width='95%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Nombre</th>"
        htmlDiv += "        <th style='width:250px'>Descripcion</th>"
        htmlDiv += "        <th>Clasificacion</th>"
        htmlDiv += "        <th>Estatus</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th style='width:400px;'>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("nombre").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("descripcion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("clasificacion").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("estatus").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("arrendatario").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <a href='a_rentable.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Editar</a>"
            htmlDiv += "            <button type='button' onclick='openNuevoEgresoModal(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-info btn-rounded'>Egreso</button>"
            htmlDiv += "            <button type='button' onclick='agregarPagoModal(" + ds.Tables(0).Rows(j)("id").ToString() + "," + ds.Tables(0).Rows(j)("id_periodo").ToString() + ")' class='btn btn-info btn-rounded'>Pago</button>"
            htmlDiv += "            <a href='a_rentable_resumen.aspx?id=" + ds.Tables(0).Rows(j)("id").ToString() + "' class='btn btn-info btn-rounded'>Resumen</a>"
            htmlDiv += "            <button type='button' onclick='eliminarRentable(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Nombre</th>"
        htmlDiv += "        <th>Descripcion</th>"
        htmlDiv += "        <th>Clasificacion</th>"
        'htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Estatus</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderRentablesIngresosTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_rentables_ingresos' class='display table table-hover table-striped' cellspacing='0' width='95%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Pago</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Notas</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("pago_realizado").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("fecha_pago").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("notas").ToString() + "</td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Pago</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Notas</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderRentablesEgresosTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_rentables_egresos' class='display table table-hover table-striped' cellspacing='0' width='95%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Concepto</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Comentarios</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("Concepto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("Fecha").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("Monto").ToString() + "</td>"
            htmlDiv += "        <td>" + ds.Tables(0).Rows(j)("Comentario").ToString() + "</td>"
            htmlDiv += "        <td>"
            htmlDiv += "            <button type='button' onclick='eliminarEgresoRentable(" + ds.Tables(0).Rows(j)("id").ToString() + ")' class='btn btn-danger btn-outline btn-circle btn-sm m-r-5'><i class='ti-trash'></i></button>"
            htmlDiv += "        </td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Concepto</th>"
        htmlDiv += "        <th>Fecha</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Comentarios</th>"
        htmlDiv += "        <th>Accion</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderRentasIDConPagosPendientesTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_pagospendientes' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Fecha Inicio</th>"
        htmlDiv += "        <th>Fecha Final</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Telefono</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Fecha Inicio</th>"
        htmlDiv += "        <th>Fecha Final</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Telefono</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("nombre").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("periodo").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_inicio").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_final").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("monto_pendiente").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("arrendatario").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("tel_arrendatario").ToString() + "</td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderRentasIDPorCobrarTable(ds As DataSet) As String
        Dim htmlDiv As String = ""

        htmlDiv += "<table id='tabla_rentasporcobrar' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>"

        htmlDiv += "	<thead>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Fecha Inicio</th>"
        htmlDiv += "        <th>Fecha Final</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Telefono</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</thead>"

        htmlDiv += "	<tfoot>"
        htmlDiv += "	<tr>"
        htmlDiv += "        <th>Producto</th>"
        htmlDiv += "        <th>Periodo</th>"
        htmlDiv += "        <th>Fecha Inicio</th>"
        htmlDiv += "        <th>Fecha Final</th>"
        htmlDiv += "        <th>Monto</th>"
        htmlDiv += "        <th>Arrendatario</th>"
        htmlDiv += "        <th>Telefono</th>"
        htmlDiv += "	</tr>"
        htmlDiv += "	</tfoot>"

        htmlDiv += "	<tbody>"

        For j = 0 To ds.Tables(0).Rows.Count - 1
            htmlDiv += "	<tr>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("nombre").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("periodo").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_inicio").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("fecha_final").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("monto_pendiente").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("arrendatario").ToString() + "</td>"
            htmlDiv += "	    <td>" + ds.Tables(0).Rows(j)("tel_arrendatario").ToString() + "</td>"
            htmlDiv += "	</tr>"
        Next

        htmlDiv += "	</tbody>"
        htmlDiv += "</table>"

        Return htmlDiv
    End Function

    Public Function renderFormularioDiot(ds As DataSet) As String
        Dim htmlDiv As New Text.StringBuilder()

        If ds Is Nothing OrElse ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
            Return "<div class='alert alert-warning'>No hay datos para mostrar</div>"
        End If

        ' --- Cabecera de tabla ---
        htmlDiv.AppendLine("<table id='tabla_formulario' class='display nowrap table table-hover table-striped' cellspacing='0' width='100%'>")
        htmlDiv.AppendLine("  <thead>")
        htmlDiv.AppendLine("    <tr>")

        For Each col As DataColumn In ds.Tables(0).Columns
            htmlDiv.AppendLine("      <th>" & col.ColumnName & "</th>")
        Next

        'htmlDiv.AppendLine("      <th>Acciones</th>")
        htmlDiv.AppendLine("    </tr>")
        htmlDiv.AppendLine("  </thead>")
        htmlDiv.AppendLine("  <tbody>")

        ' --- Filas de datos ---
        For Each row As DataRow In ds.Tables(0).Rows
            htmlDiv.AppendLine("    <tr>")

            Dim isFirstColumn As Boolean = True

            For Each col As DataColumn In ds.Tables(0).Columns
                Dim valor As String = If(IsDBNull(row(col)), "", row(col).ToString())

                If IsNumericColumn(col.ColumnName) Then
                    valor = RoundToInteger(valor)
                End If

                ' El primer elemento es solo texto, el resto son inputs de formulario
                If isFirstColumn Then
                    htmlDiv.AppendLine("      <td>" & valor & "</td>")
                    isFirstColumn = False
                Else
                    htmlDiv.AppendLine("      <td><input type='text' name='" & col.ColumnName & "' value='" & valor & "' class='form-control' /></td>")
                End If
            Next

            htmlDiv.AppendLine("    </tr>")
        Next


        htmlDiv.AppendLine("  </tbody>")
        htmlDiv.AppendLine("</table>")

        Return htmlDiv.ToString()
    End Function

    ' Función para redondear valores numéricos a enteros
    Private Function RoundToInteger(value As Object) As String
        If IsDBNull(value) OrElse value Is Nothing Then
            Return "0"
        End If

        Dim numericValue As Double
        If Double.TryParse(value.ToString(), numericValue) Then
            ' Redondeo personalizado usando Floor y Ceiling
            Dim rounded As Integer

            If (numericValue - Math.Floor(numericValue)) = 0.5 Then
                ' Si es exactamente .5, usar Floor (redondear hacia abajo)
                rounded = CInt(Math.Floor(numericValue))
            Else
                ' Para otros casos, usar redondeo normal
                rounded = CInt(Math.Round(numericValue, 0))
            End If

            Return rounded.ToString()
        Else
            Return value.ToString()
        End If
    End Function

    Private Function IsNumericColumn(columnName As String) As Boolean
        Dim numericColumns As String() = {
            "monto", "pago", "pendiente", "total", "subtotal", "iva", "iva8", "iva16",
            "retISR", "retIVA", "totaltrasladados", "totalretenidos", "descuento",
            "inversion", "porcentaje", "valorunitario", "importe", "cantidad",
            "balance", "current_balance", "pago_realizado", "monto_original",
            "monto_pendiente", "Base IVA 8", "Base IVA 16", "Base IVA 0", "Base IVA Exento",
            "IVA 8", "IVA 16"
        }

        Return numericColumns.Any(Function(col) columnName.ToLower().Contains(col.ToLower()))
    End Function



End Class
