Imports System.Data
Imports System.IO
Imports filesMmendoza

Partial Class controllers_pagos_controller
    Inherits System.Web.UI.Page
    Public exec As New global_exec()
    Public html As New html_constructor()
    Public json As New Json()
    Public db As New sqlConn()
    Public emailSvc As New email_mngr()
    Public ds As DataSet

    Dim _METHOD As String
    Dim userName As String
    Dim token As String
    Dim monto As String
    Dim fecha_cobro As String
    Dim metodo_pago As String
    Dim referencia As String
    Dim notas As String
    Dim id_cliente As String
    Dim id_record As String
    Dim id_cobro As String
    Dim hfc As HttpFileCollection
    Dim fecha_desde As String
    Dim fecha_hasta As String

    Private Sub controllers_configuracion_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()

        If exec.isValidEmployeeToken(userName, token) Then
            Select Case _METHOD
                Case "nuevoCobro"
                    nuevoCobro()
                Case "cargarPagosPendientes"
                    cargarPagosPendientes()
                Case "eliminarCobro"
                    eliminarCobro()
                Case "nuevoPago"
                    nuevoPago()
                Case "cargarPagosDeCobro"
                    cargarPagosDeCobro()
                Case "eliminarPago"
                    eliminarPago()
                Case "cargarPagosPendientesCliente"
                    cargarPagosPendientesCliente()
                Case "cargarHistorialDePagosCliente"
                    cargarHistorialDePagosCliente()
                Case "getSaldoAfavor"
                    getSaldoAfavor()
                Case "generarReportePagosRealizados"
                    generarReportePagosRealizados()
            End Select
        Else
            Response.StatusCode = 401
        End If
    End Sub



    Private Sub generarReportePagosRealizados()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.generarReportePagosRealizados(fecha_desde, fecha_hasta, id_cliente)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.generarReportePagosRealizados(ds))
            Else
                Response.Write(html.errorLabel("No existen pagos realizados por este cliente"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getSaldoAfavor()
        ds = exec.getSaldoAfavor(id_cliente)
        Dim monto_afavor As Double = Convert.ToDouble(ds.Tables(0).Rows(0)("total").ToString())

        If monto_afavor > 0.00 Then
            Response.Write(html.successLabel("El cliente tiene saldo a favor de: <b>$" + monto_afavor.ToString() + "</b> el cual su usara para cubrir total o parcialmente el monto de este cobro"))
        End If
    End Sub

    Private Sub cargarHistorialDePagosCliente()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarHistorialDePagosCliente(id_cliente)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.cargarHistorialDePagosCliente(ds, True))
            Else
                Response.Write(html.errorLabel("No existen pagos realizados por este cliente"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarPagosPendientesCliente()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarPagosPendientesCliente(id_cliente)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderPagosPendientesClienteTable(ds, True))
            Else
                Response.Write(html.successLabel("No existen pagos pendientes"))
            End If

        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarPago()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            exec.eliminarPago(id_record, id_cobro)
            exec.salvarLog(userName, "Se borro un registro de pago id:" + id_record)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarPagosDeCobro()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarPagosDeCobro(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderPagosDeCobroTable(ds))
            Else
                Response.Write(html.errorLabel("No existen registros de pago"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub nuevoPago()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            referencia = Replace(referencia & "'", "'", "")
            ds = exec.cargarInformacionDeCobro(id_record)
            Dim monto_pendiente As String = ds.Tables(0).Rows(0)("pendiente").ToString()
            Dim pago_favor_msg As String = "Pago aplicado con éxito"

            If Convert.ToDouble(monto_pendiente) >= Convert.ToDouble(monto) Then

            Else
                pago_favor_msg = "EL monto de pago excede la cantidad pendiente, la diferiencia se tomara como pago a favor para proximos cobros"
                Dim pago_favor As Double
                pago_favor = Convert.ToDouble(monto) - Convert.ToDouble(monto_pendiente)
                monto = monto_pendiente
                exec.nuevoPagoAfavor(id_cliente, userName, pago_favor, metodo_pago, referencia)
            End If

            exec.nuevoPago(id_cliente, id_record, userName, monto, metodo_pago, referencia)
            exec.salvarLog(userName, "Se agrego un nuevo pago al cliente:" + id_cliente + " del cobro:" + id_record)

            ds = exec.getClienteGeralInfo(id_cliente)
            Dim email1, email2, email3, nombreCliente As String
            nombreCliente = ds.Tables(0).Rows(0)("name").ToString()
            email1 = ds.Tables(0).Rows(0)("email1").ToString()
            email2 = ds.Tables(0).Rows(0)("email2").ToString()
            email3 = ds.Tables(0).Rows(0)("email3").ToString()
            If Not monto.Contains(".") Then monto += ".00"
            Dim body As String = populateNuevoPagoBody(nombreCliente, monto)

            If email1 <> "" Then emailSvc.sendEmail(email1, "Recepcion de pago en plataforma MMENDOZA", body)
            If email2 <> "" Then emailSvc.sendEmail(email2, "Recepcion de pago en plataforma MMENDOZA", body)
            If email3 <> "" Then emailSvc.sendEmail(email3, "Recepcion de pago en plataforma MMENDOZA", body)

            Response.Write(pago_favor_msg)

        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub nuevoPago_bkp()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarInformacionDeCobro(id_record)
            Dim monto_pendiente As String = ds.Tables(0).Rows(0)("pendiente").ToString()

            If Convert.ToDouble(monto_pendiente) >= Convert.ToDouble(monto) Then
                referencia = Replace(referencia & "'", "'", "")
                exec.nuevoPago(id_cliente, id_record, userName, monto, metodo_pago, referencia)
                exec.salvarLog(userName, "Se agrego un nuevo pago al cliente:" + id_cliente + " del cobro:" + id_record)

                ds = exec.getClienteGeralInfo(id_cliente)
                Dim email1, email2, email3, nombreCliente As String
                nombreCliente = ds.Tables(0).Rows(0)("name").ToString()
                email1 = ds.Tables(0).Rows(0)("email1").ToString()
                email2 = ds.Tables(0).Rows(0)("email2").ToString()
                email3 = ds.Tables(0).Rows(0)("email3").ToString()
                If Not monto.Contains(".") Then monto += ".00"
                Dim body As String = populateNuevoPagoBody(nombreCliente, monto)

                If email1 <> "" Then emailSvc.sendEmail(email1, "Recepcion de pago en plataforma MMENDOZA", body)
                If email2 <> "" Then emailSvc.sendEmail(email2, "Recepcion de pago en plataforma MMENDOZA", body)
                If email3 <> "" Then emailSvc.sendEmail(email3, "Recepcion de pago en plataforma MMENDOZA", body)

                Response.Write("ok")
            Else
                Response.Write(html.errorLabel("EL monto de pago excede la cantidad pendiente"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarCobro()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarPagosDeCobro(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write("No se puede borrar un requerimiento de cobro que aun tiene pagos activos")
            Else
                exec.eliminarCobro(id_record)
                exec.salvarLog(userName, "Se borro un registro de cobro id:" + id_record)
                Response.Write("ok")
            End If

        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarPagosPendientes()
        If exec.userHasFunctionAccess(userName, "viz_pagos") Then
            ds = exec.cargarPagosPendientes()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderPagosPendientesTable(ds))
            Else
                Response.Write(html.successLabel("No existen pagos pendientes"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub nuevoCobro()
        If exec.userHasFunctionAccess(userName, "crear_cobros") Then
            Dim downloadUrl, filenamePDF, filenameXML, googleFileName, ext, facturaBase64, xmlBase64 As String
            notas = Replace(notas & "'", "'", "")

            id_cobro = exec.nuevoCobro(id_cliente, fecha_cobro, monto, userName, notas)
            exec.salvarLog(userName, "Se creo un nuevo registro de cobro al cliente:" + id_cliente + " del mes: " + fecha_cobro)

            If hfc.Count > 0 Then
                Dim filePDF As HttpPostedFile = hfc(0)
                If filePDF.ContentLength > 0 Then
                    filenamePDF = filePDF.FileName
                    ext = Path.GetExtension(filePDF.FileName).ToLower()
                    ext = ext.Remove(0, 1)
                    googleFileName = id_cliente + "-1-" + DateTime.Now.ToString("yyMMddHHmmss") + "." + ext

                    Dim fs As Stream = filePDF.InputStream

                    Dim br As New BinaryReader(fs)
                    Dim bytes As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
                    facturaBase64 = Convert.ToBase64String(bytes)

                    Dim fsGoole As MemoryStream = New MemoryStream(Convert.FromBase64String(facturaBase64))
                    Dim fileupload As fileClass = New fileClass(fsGoole, id_cliente, googleFileName)
                    fileupload.Run().Wait()
                    downloadUrl = fileupload.getdownloadUrl()

                    Dim newID As String = exec.subirArchivo(id_cliente, filenamePDF, ext, downloadUrl, userName, fecha_cobro, googleFileName, id_cobro)
                    exec.subirArchivoBase64(newID, facturaBase64)

                Else
                    filenamePDF = ""
                    facturaBase64 = ""
                End If

                Dim fileXML As HttpPostedFile = hfc(1)
                If fileXML.ContentLength > 0 Then
                    filenameXML = fileXML.FileName
                    ext = Path.GetExtension(fileXML.FileName).ToLower()
                    ext = ext.Remove(0, 1)
                    googleFileName = id_cliente + "-2-" + DateTime.Now.ToString("yyMMddHHmmss") + "." + ext

                    Dim fs As Stream = fileXML.InputStream

                    Dim br As New BinaryReader(fs)
                    Dim bytes As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
                    xmlBase64 = Convert.ToBase64String(bytes)

                    Dim fsGoole As MemoryStream = New MemoryStream(Convert.FromBase64String(xmlBase64))
                    Dim fileupload As fileClass = New fileClass(fsGoole, id_cliente, googleFileName)
                    fileupload.Run().Wait()
                    downloadUrl = fileupload.getdownloadUrl()

                    Dim newID As String = exec.subirArchivo(id_cliente, filenamePDF, ext, downloadUrl, userName, fecha_cobro, googleFileName, id_cobro)
                    exec.subirArchivoBase64(newID, facturaBase64)
                Else
                    filenameXML = ""
                    xmlBase64 = ""
                End If
            Else
                filenamePDF = ""
                facturaBase64 = ""
                filenameXML = ""
                xmlBase64 = ""
            End If

            'seccion para calcular pagos a favor
            ds = exec.cargarPagosAfavor(id_cliente)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim monto_pago_afavor As Double
                Dim monto_de_cobro As Double
                monto_de_cobro = Convert.ToDouble(monto)
                'tiene pagos a favor iterar por cada uno de ellos
                'hasta que se cubra el monto del cargo o se acaben el saldo
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    monto_pago_afavor = Convert.ToDouble(ds.Tables(0).Rows(i)("monto").ToString())

                    If monto_de_cobro = monto_pago_afavor Then
                        'iguales, se migra el pago directo a este cobro y se sale del loop
                        exec.nuevoPago(id_cliente, id_cobro, userName, monto, ds.Tables(0).Rows(i)("metodo_pago").ToString(), ds.Tables(0).Rows(i)("referencia").ToString())
                        exec.desactivarPagoAfavor(ds.Tables(0).Rows(i)("id").ToString())
                        Exit For
                    ElseIf monto_de_cobro < monto_pago_afavor Then
                        'el cobro es menor, se migra el pago con el monto del cobro
                        'y se resta este monto al pago para que siga teniendo saldo a favor
                        'se sale del loop
                        Dim monto_restante As Double
                        monto_restante = monto_pago_afavor - monto_de_cobro
                        exec.nuevoPago(id_cliente, id_cobro, userName, monto_de_cobro, ds.Tables(0).Rows(i)("metodo_pago").ToString(), ds.Tables(0).Rows(i)("referencia").ToString())
                        exec.actualizarPagoAfavor(ds.Tables(0).Rows(i)("id").ToString(), monto_restante.ToString())
                        Exit For
                    Else
                        'monto es mayor al saldo, se migra lo que queda de saldo y se continua
                        'restandoselo al monto original, en caso de tener mas pagos a favor se 
                        'podra seguir descontando, no se sale del loop
                        exec.nuevoPago(id_cliente, id_cobro, userName, monto_pago_afavor.ToString(), ds.Tables(0).Rows(i)("metodo_pago").ToString(), ds.Tables(0).Rows(i)("referencia").ToString())
                        exec.desactivarPagoAfavor(ds.Tables(0).Rows(i)("id").ToString())
                        monto_de_cobro = monto_de_cobro - monto_pago_afavor
                    End If
                Next
            End If

            ds = exec.getClienteGeralInfo(id_cliente)
            Dim email1, email2, email3, nombreCliente As String
            nombreCliente = ds.Tables(0).Rows(0)("name").ToString()
            email1 = ds.Tables(0).Rows(0)("email1").ToString()
            email2 = ds.Tables(0).Rows(0)("email2").ToString()
            email3 = ds.Tables(0).Rows(0)("email3").ToString()
            If Not monto.Contains(".") Then monto += ".00"
            Dim body As String = populateNuevoCobroBody(nombreCliente, monto, notas)

            If email1 <> "" Then emailSvc.sendEmailCobroConFactura(email1, "Nuevo cobro en plataforma MMENDOZA", body, filenamePDF, facturaBase64, filenameXML, xmlBase64)
            If email2 <> "" Then emailSvc.sendEmailCobroConFactura(email2, "Nuevo cobro en plataforma MMENDOZA", body, filenamePDF, facturaBase64, filenameXML, xmlBase64)
            If email3 <> "" Then emailSvc.sendEmailCobroConFactura(email3, "Nuevo cobro en plataforma MMENDOZA", body, filenamePDF, facturaBase64, filenameXML, xmlBase64)

            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Function populateNuevoCobroBody(nombreCliente As String, monto As String, notas As String) As String
        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/nuevoCobroEmail.html"))
        body = reader.ReadToEnd
        body = body.Replace("{nombreCliente}", nombreCliente)
        body = body.Replace("{monto}", monto)
        body = body.Replace("{notas}", notas)
        Return body
    End Function

    Private Function populateNuevoPagoBody(nombreCliente As String, monto As String) As String
        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/nuevoPagoEmail.html"))
        body = reader.ReadToEnd
        body = body.Replace("{nombreCliente}", nombreCliente)
        body = body.Replace("{monto}", monto)
        Return body
    End Function

    Public Sub _getParams()
        _METHOD = Request("method")
        userName = Request("userName")
        token = Request("token")
        monto = Request("monto")
        fecha_cobro = Request("fecha_cobro")
        notas = Request("notas")
        id_cliente = Request("id_cliente")
        id_record = Request("id_record")
        metodo_pago = Request("metodo_pago")
        referencia = Request("referencia")
        id_cobro = Request("id_cobro")
        hfc = HttpContext.Current.Request.Files
        fecha_desde = Request("fecha_desde")
        fecha_hasta = Request("fecha_hasta")
    End Sub

End Class
