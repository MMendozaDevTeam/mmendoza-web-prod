Imports System.Data
Imports System.IO

Partial Class controllers_clientes_controller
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
    Dim myPage As String
    Dim token As String
    Dim institution As String
    Dim link As String

    Private Sub controllers_configuracion_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()

        If _METHOD = "logoutCliente" Then
            logoutCliente()
        Else
            If exec.isValidClientToken(userName, token) Then
                Select Case _METHOD
                    Case "getClienteGeralInfo"
                        getClienteGeralInfo()
                    Case "getArchivos"
                        getArchivos()
                    Case "bajarArchivo"
                        bajarArchivo()
                    Case "cargarPagosPendientesCliente"
                        cargarPagosPendientesCliente()
                    Case "cargarHistorialDePagosCliente"
                        cargarHistorialDePagosCliente()
                    Case "getClienteBankLinks"
                        getClienteBankLinks()
                    Case "saveClienteLink"
                        saveClienteLink()
                    Case "getCuentasDeCliente"
                        getCuentasDeCliente()
                    Case "cargarInfoCobro"
                        cargarInfoCobro()
                    Case "cargarPagosPendientesClienteTest"
                        cargarPagosPendientesClienteTest()
                End Select
            Else
                Response.StatusCode = 401
            End If
        End If
    End Sub

    Private Sub cargarInfoCobro()
        Response.Write("1000")
    End Sub

    Private Sub getCuentasDeCliente()
        ds = exec.getBelvoBankClientAccounts(userName)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderCuentasDeClienteTable(ds))
        Else
            Response.Write(html.errorLabel("No existen cuentas activas para este cliente"))
        End If
    End Sub

    Private Sub saveClienteLink()
        exec.saveClienteLink(userName, link, institution)
        Response.Write("ok")
    End Sub

    Private Sub getClienteBankLinks()
        ds = exec.getClienteBelvoBankLinks(userName)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(json.Serialize(ds))
        Else
            Response.Write("no")
        End If
    End Sub

    Private Sub cargarHistorialDePagosCliente()
        Dim idCliente As String = exec.getidCliente(userName)
        ds = exec.cargarHistorialDePagosCliente(idCliente)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.cargarHistorialDePagosCliente(ds, False))
        Else
            Response.Write(html.errorLabel("No existen pagos realizados"))
        End If
    End Sub

    Private Sub cargarPagosPendientesCliente()
        Dim idCliente As String = exec.getidCliente(userName)
        ds = exec.cargarPagosPendientesCliente(idCliente)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderPagosPendientesClienteTable(ds, False))
        Else
            Response.Write(html.successLabel("No existen pagos pendientes"))
        End If
    End Sub

    Private Sub cargarPagosPendientesClienteTest()
        Dim idCliente As String = exec.getidCliente(userName)
        ds = exec.cargarPagosPendientesCliente(idCliente)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderPagosPendientesClienteTestTable(ds, False))
        Else
            Response.Write(html.successLabel("No existen pagos pendientes"))
        End If
    End Sub

    Private Sub getClienteGeralInfo()
        Dim idCliente As String = exec.getidCliente(userName)
        ds = exec.getClienteGeralInfo(idCliente)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(json.Serialize(ds))
        End If
    End Sub

    Private Sub getArchivos()
        Dim idCliente As String = exec.getidCliente(userName)
        Dim toDate As Date = DateTime.Now
        Dim toDateStr As String = toDate.Month.ToString() + "/01/" + toDate.Year.ToString()
        Dim fromDate As Date = DateTime.Now.AddMonths(-3)
        Dim fromDateStr As String = fromDate.Month.ToString() + "/01/" + fromDate.Year.ToString()

        ds = exec.getArchivos(idCliente, fromDateStr, toDateStr)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderArchivos(ds, False))
        Else
            Response.Write(html.errorLabel("No existen archivos para el cliente"))
        End If
    End Sub

    Private Sub bajarArchivo()
        Dim idCliente As String = exec.getidCliente(userName)

        If exec.isValidFileForCliente(id_record, idCliente) Then
            ds = exec.getBase64data(id_record)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim base64data As String = ds.Tables(0).Rows(0)("base64data").ToString()
                Dim filename As String = ds.Tables(0).Rows(0)("fileName").ToString()

                Dim bytes As Byte() = Convert.FromBase64String(base64data)

                Response.Clear()
                Response.AddHeader("content-disposition", "attachment;  filename=" + filename)
                Response.OutputStream.Write(bytes, 0, bytes.Length)
                Response.Flush()
                Response.End()
            End If
        End If
    End Sub

    Public Sub logoutCliente()
        exec.logoutCliente(userName)
    End Sub

    Public Sub _getParams()
        userName = Request("userName")
        _METHOD = Request("method")
        id_record = Request("id_record")
        myPage = Request("myPage")
        token = Request("token")
        link = Request("link")
        institution = Request("institution")
    End Sub

End Class
