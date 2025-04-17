Imports System.Data
Imports System.IO
Partial Class controllers_alquiler_controller
    Inherits System.Web.UI.Page
    Public exec As New global_exec()
    Public html As New html_constructor()
    Public json As New Json()
    Public db As New sqlConn()
    Public ds As DataSet

    Dim _METHOD As String
    Dim userName As String
    Dim pageName As String
    Dim id_record As String
    Dim nombre As String
    Dim token As String
    Dim telefono As String
    Dim descripcion As String
    Dim clasificacion As String
    Dim id_product As String
    Dim arrendatario As String
    Dim tel_arrendatario As String
    Dim monto_renta As String
    Dim fecha_inicio As String
    Dim dia_corte As String
    Dim monto_pago As String
    Dim metodo_pago As String
    Dim referencia As String
    Dim notas As String
    Dim id_periodo As String
    Dim id_pago As String
    Dim concepto As String
    Dim fecha As String
    Dim monto As String
    Dim comentario As String
    Dim fecha_desde As String
    Dim fecha_hasta As String
    Dim fecha_rentas As String

    Private Sub controllers_alquiler_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()

        If exec.isValidEmployeeToken(userName, token) Then
            Select Case _METHOD
                Case "crearRentable"
                    crearRentable()
                Case "cargarListaDeRentablesActivos"
                    cargarListaDeRentablesActivos()
                Case "eliminarRentable"
                    eliminarRentable()
                Case "getRentableGeralInfo"
                    getRentableGeralInfo()
                Case "actualizarRentable"
                    actualizarRentable()
                Case "actualizarNombreRentable"
                    actualizarNombreRentable()
                Case "getInfoArrendamiento"
                    getInfoArrendamiento()
                Case "addPeriodoRenta"
                    addPeriodoRenta()
                Case "eliminarPeriodoRenta"
                    eliminarPeriodoRenta()
                Case "cargarRentasConPagosPendientes"
                    cargarRentasConPagosPendientes()
                Case "nuevoPagoDeRenta"
                    nuevoPagoDeRenta()
                Case "cargarPagosDeRenta"
                    cargarPagosDeRenta()
                Case "eliminarRenta"
                    eliminarRenta()
                Case "eliminarPagoDeRenta"
                    eliminarPagoDeRenta()
                Case "rentables_agregar_egreso"
                    rentables_agregar_egreso()
                Case "getRentableInfo"
                    getRentableInfo()
                Case "getRentableIngresos"
                    getRentableIngresos()
                Case "getRentableEgresos"
                    getRentableEgresos()
                Case "borrarEgresoRentable"
                    borrarEgresoRentable()
                Case "getRentableRentasPendientes"
                    getRentableRentasPendientes()
                Case "getRentableRentasPorCobrar"
                    getRentableRentasPorCobrar()
                Case "cargarDatosDeRenta"
                    cargarDatosDeRenta()
                Case "editarRenta"
                    editarRenta()
                Case "populateProductsDDL"
                    populateProductsDDL()
                Case "generarReportePagosRentas"
                    generarReportePagosRentas()
                Case "actualizarRegistroRenta"
                    actualizarRegistroRenta()
                Case "nuevoPagoDeRentable"
                    nuevoPagoDeRentable()
                Case "generarRentasPendientes"
                    generarRentasPendientes()
            End Select
        Else
            Response.StatusCode = 401
        End If

    End Sub

    Private Sub generarRentasPendientes()
        Dim dia_hoy As String = ""
        Dim my_date As Date = Convert.ToDateTime(fecha_rentas)
        Dim num_dia_hoy As Integer = my_date.DayOfWeek
        Select Case num_dia_hoy
            Case 1
                dia_hoy = "LUNES"
            Case 2
                dia_hoy = "MARTES"
            Case 3
                dia_hoy = "MIERCOLES"
            Case 4
                dia_hoy = "JUEVES"
            Case 5
                dia_hoy = "VIERNES"
            Case 6
                dia_hoy = "SABADO"
            Case 0
                dia_hoy = "DOMINGO"
        End Select

        ds = exec.getRentablesDeDia(dia_hoy)

        If ds.Tables(0).Rows.Count > 0 Then
            Dim ds_rent As DataSet
            Dim id_product, id_periodo, monto_renta As String
            For i = 0 To ds.Tables(0).Rows.Count - 1
                id_periodo = ds.Tables(0).Rows(i)("id").ToString()
                id_product = ds.Tables(0).Rows(i)("id_product").ToString()
                monto_renta = ds.Tables(0).Rows(i)("monto_renta").ToString()

                ds_rent = exec.getRentaRecordByDate(id_product, id_periodo, my_date)
                If ds_rent.Tables(0).Rows.Count > 0 Then
                    'no se crea porque ya existe
                Else
                    exec.crearRegistroDeRenta(id_product, id_periodo, my_date, monto_renta)
                End If
            Next
        End If
    End Sub

    Private Sub nuevoPagoDeRentable()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentaRecordByDate(id_product, id_periodo, fecha_inicio)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.errorLabel("Ya existe una renta/pago para la fecha seleccionada"))
            Else
                Dim id_record As String = exec.crearRentaDePeriodo(id_product, id_periodo, fecha_inicio, monto_pago)
                exec.nuevoPagoDeRenta(id_product, id_periodo, id_record, monto_pago, userName, notas, metodo_pago, referencia)
                exec.aplicarPagoRenta(id_record, "0")
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub actualizarRegistroRenta()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            exec.actualizarRegistroRenta(id_product, dia_corte, tel_arrendatario, monto_renta)
            exec.salvarLog(userName, "Se actualizo el dia de corte, id_product: " + id_product + ", nuevo dia: " + dia_corte)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub generarReportePagosRentas()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.generarReportePagosRentas(fecha_desde, fecha_hasta, id_product, clasificacion)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderReportePagosDeRentasTable(ds))
            Else
                Response.Write(html.errorLabel("Los filtros aplicados no contienen ningun registro"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub populateProductsDDL()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarListaDeRentablesActivos()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub editarRenta()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            Dim pago_pendiente, monto_original, pagos, monto_nuevo, pago_pendiente_nuevo As Decimal
            ds = exec.getRentaRecordData(id_record)
            Dim id_periodo As String = ds.Tables(0).Rows(0)("id_periodo").ToString()

            pago_pendiente = Convert.ToDecimal(ds.Tables(0).Rows(0)("monto_pendiente").ToString())
            monto_original = Convert.ToDecimal(ds.Tables(0).Rows(0)("monto_original").ToString())
            pagos = monto_original - pago_pendiente
            monto_nuevo = Convert.ToDecimal(monto_renta)
            pago_pendiente_nuevo = monto_nuevo - pagos

            If pago_pendiente_nuevo < 0 Then
                Response.Write(html.errorLabel("No es posible cambiar por un monto menor a los pagos realizados"))
            Else
                exec.editarRenta(id_record, monto_renta, pago_pendiente_nuevo)
                exec.salvarLog(userName, "Edicion de registro de renta ID:" + id_record + " nuevo monto:" + monto_renta)
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarDatosDeRenta()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.getRentaRecordData(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarPagoDeRenta()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.pagoDeRentaRecordData(id_pago)
            monto_pago = ds.Tables(0).Rows(0)("pago_realizado").ToString()
            exec.eliminarPagoDeRenta(id_pago, id_record, monto_pago)
            exec.salvarLog(userName, "Se elimino el registro de pago de renta: " + id_pago)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarRenta()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarPagosDeRenta(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write("No puede eliminar un registro de renta mientras tenga pagos activos, elimine primero los pagos")
            Else
                exec.eliminarRenta(id_record)
                exec.salvarLog(userName, "Se elimino el registro de renta: " + id_record)
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarPagosDeRenta()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarPagosDeRenta(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderPagosDeRentaTable(ds))
            Else
                Response.Write(html.errorLabel("No existen pagos para la renta seleccionada"))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub nuevoPagoDeRenta()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.getRentaRecordData(id_record)
            Dim id_periodo As String = ds.Tables(0).Rows(0)("id_periodo").ToString()
            Dim id_product As String = ds.Tables(0).Rows(0)("id_product").ToString()
            Dim pago_pendiente As Decimal = Convert.ToDecimal(ds.Tables(0).Rows(0)("monto_pendiente").ToString())
            Dim pago_realizado As Decimal = Convert.ToDecimal(monto_pago)
            If pago_realizado > pago_pendiente Then
                Response.Write(html.errorLabel("No se aceptan pagos mayores al monto pendiente"))
            Else
                Dim pago_restante As Decimal = pago_pendiente - pago_realizado
                exec.nuevoPagoDeRenta(id_product, id_periodo, id_record, pago_realizado.ToString(), userName, notas, metodo_pago, referencia)
                exec.aplicarPagoRenta(id_record, pago_restante.ToString())
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarRentasConPagosPendientes()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarRentasConPagosPendientes()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderRentasConPagosPendientesTable(ds))
            Else
                Response.Write(html.successLabel("No existen rentas con pagos pendientes"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarPeriodoRenta()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            exec.desactivarPeriodosDeRenta(id_product)
            exec.salvarLog(userName, "Se eliminó periodo de renta para product_id = " + id_product + "")
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getInfoArrendamiento()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getInfoArrendamiento(id_product)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            Else
                Response.Write("no")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub addPeriodoRenta()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            arrendatario = Replace(arrendatario & "'", "'", "")
            tel_arrendatario = Replace(tel_arrendatario & "'", "'", "")
            exec.desactivarPeriodosDeRenta(id_product)
            fecha_inicio = getFechaInicio(dia_corte)
            Dim newID As String = exec.addPeriodoRenta(id_product, arrendatario, tel_arrendatario, monto_renta, fecha_inicio, dia_corte, userName)
            'exec.crearSiguienteRentaDePeriodo(id_product, newID, fecha_inicio, monto_renta)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Function getFechaInicio(ByVal dia_corte As String) As String
        Dim la_fecha As String = ""
        Dim dia_corte_int As Integer = 0
        Select Case dia_corte
            Case "LUNES"
                dia_corte_int = 1
            Case "MARTES"
                dia_corte_int = 2
            Case "MIERCOLES"
                dia_corte_int = 3
            Case "JUEVES"
                dia_corte_int = 4
            Case "VIERNES"
                dia_corte_int = 5
            Case Else
        End Select

        For i = 0 To 6
            Dim my_date As Date = Today.AddDays(i)
            Dim my_dia As Integer = my_date.DayOfWeek
            If my_dia = dia_corte_int Then
                la_fecha = my_date.ToString()
                Exit For
            End If
        Next

        Return la_fecha
    End Function

    Private Sub crearRentable()
        nombre = Trim(nombre)
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableByName(nombre)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.errorLabel("El producto/servicio ya existe"))
            Else
                exec.crearRentable(nombre, descripcion, clasificacion, userName)
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarListaDeRentablesActivos()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.cargarListaDeRentablesActivos()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderRentablesTable(ds))
            Else
                Response.Write(html.errorLabel("No existen productos activos en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarRentable()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            exec.eliminarRentable(id_product)
            exec.salvarLog(userName, "Se eliminó el producto de alquiler: " + id_product + "")
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getRentableGeralInfo()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableGeralInfo(id_product)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            Else
                Response.Write("no")
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub actualizarRentable()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            exec.actualizarRentable(id_product, descripcion, clasificacion)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub actualizarNombreRentable()
        nombre = Trim(nombre)
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableByName(nombre)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.errorLabel("El nombre del producto ya existe"))
            Else
                exec.actualizarNombreRentable(id_product, nombre)
                exec.salvarLog(userName, "Se actualizo el nombre del productoID: " + id_product + " a: " + nombre)
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub rentables_agregar_egreso()
        nombre = Trim(nombre)
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            exec.rentables_agregar_egreso(id_record, concepto, fecha, monto, comentario, userName)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getRentableInfo()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableInfo(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub getRentableIngresos()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableIngresos(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderRentablesIngresosTable(ds))
            Else
                Response.Write(html.errorLabel("No existen registros en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getRentableEgresos()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableEgresos(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderRentablesEgresosTable(ds))
            Else
                Response.Write(html.errorLabel("No existen registros en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub borrarEgresoRentable()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            exec.borrarEgresoRentable(id_record)
            exec.salvarLog(userName, "Se eliminó el egreso rentable: " + id_record + "")
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getRentableRentasPendientes()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableRentasPendientes(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderRentasIDConPagosPendientesTable(ds))
            Else
                Response.Write(html.successLabel("No existen rentas con pagos pendientes"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getRentableRentasPorCobrar()
        If exec.userHasFunctionAccess(userName, "admin_rentables") Then
            ds = exec.getRentableRentasPorCobrar(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderRentasIDPorCobrarTable(ds))
            Else
                Response.Write(html.successLabel("No existen rentas con pagos pendientes"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub





    Public Sub _getParams()
        _METHOD = Request("method")
        userName = Request("userName")
        token = Request("token")
        nombre = Request("nombre")
        descripcion = Request("descripcion")
        clasificacion = Request("clasificacion")
        id_product = Request("id_product")
        telefono = Request("telefono")
        id_record = Request("id_record")
        arrendatario = Request("arrendatario")
        tel_arrendatario = Request("tel_arrendatario")
        monto_renta = Request("monto_renta")
        fecha_inicio = Request("fecha_inicio")
        dia_corte = Request("dia_corte")
        monto_pago = Request("monto_pago")
        metodo_pago = Request("metodo_pago")
        referencia = Request("referencia")
        notas = Request("notas")
        id_periodo = Request("id_periodo")
        id_pago = Request("id_pago")
        concepto = Request("concepto")
        fecha = Request("fecha")
        monto = Request("monto")
        comentario = Request("comentario")
        fecha_desde = Request("fecha_desde")
        fecha_hasta = Request("fecha_hasta")
        fecha_rentas = Request("fecha_rentas")
    End Sub

End Class
