Imports System.Data
Imports System.IO
Partial Class controllers_cuentas_controller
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
    Dim rfc As String

    Private Sub controllers_cuentas_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()

        If exec.isValidEmployeeToken(userName, token) Then
            Select Case _METHOD
                Case "getClientesConCuentasBanco"
                    getClientesConCuentasBanco()
                Case "getClienteBankLinks"
                    getClienteBankLinks()
                Case "getClienteCuentas"
                    getClienteCuentas()
            End Select
        Else
            Response.StatusCode = 401
        End If
    End Sub

    Private Sub getClienteCuentas()
        If exec.userHasFunctionAccess(userName, "admin_cuentas_banco") Then
            ds = exec.getBelvoBankClientAccounts(rfc)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderCuentasDeClienteTable(ds))
            Else
                Response.Write(html.errorLabel("No existen cuentas activas para este cliente"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getClienteBankLinks()
        If exec.userHasFunctionAccess(userName, "admin_cuentas_banco") Then
            ds = exec.getClienteBelvoBankLinks(rfc)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            Else
                Response.Write("no")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getClientesConCuentasBanco()
        If exec.userHasFunctionAccess(userName, "admin_cuentas_banco") Then
            ds = exec.getClientesConCuentasBanco()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderClientesConCuentasBancoTable(ds))
            Else
                Response.Write(html.errorLabel("No existen clientes con cuentas bancarias vinculadas al sistema"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Public Sub _getParams()
        _METHOD = Request("method")
        userName = Request("userName")
        token = Request("token")
        rfc = Request("rfc")

    End Sub
End Class
