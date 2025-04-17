Imports System.Data
Imports System.IO

Partial Class controllers_banco_controller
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
    Dim id_cliente As String
    Dim name As String
    Dim user_name As String
    Dim password As String
    Dim monto As String
    Dim metodo_pago As String
    Dim referencia As String

    Private Sub controllers_cuentas_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()

        If exec.isValidEmployeeToken(userName, token) Then
            Select Case _METHOD
                Case "getClientesBancoMmendoza"
                    getClientesBancoMmendoza()
                Case "crearClienteBancoMmendoza"
                    crearClienteBancoMmendoza()
                Case "eliminarClienteBancoMmendoza"
                    eliminarClienteBancoMmendoza()
                Case "getMovimientosCliente"
                    getMovimientosCliente()
                Case "nuevoDeposito"
                    nuevoDeposito()
                Case "nuevoRetiro"
                    nuevoRetiro()
            End Select
        Else
            Response.StatusCode = 401
        End If
    End Sub

    Private Sub nuevoRetiro()
        If exec.userHasFunctionAccess(userName, "admin_banco_mmendoza") Then
            Dim balance As Double = Convert.ToDouble(exec.getCurrentBalanceClientBancoMMendoza(id_cliente))
            If Convert.ToDouble(monto) > balance Then
                Response.Write("Saldo insuficiente")
            Else
                exec.nuevoRetiro(id_cliente, monto, referencia)
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub nuevoDeposito()
        If exec.userHasFunctionAccess(userName, "admin_banco_mmendoza") Then
            exec.nuevoDeposito(id_cliente, monto, metodo_pago, referencia)
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub crearClienteBancoMmendoza()
        If exec.userHasFunctionAccess(userName, "admin_banco_mmendoza") Then
            user_name = Replace(user_name, "'", "")

            ds = exec.getClienteByUserName(user_name)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write("Cliente con nombre de usuario ya existente")
            Else
                id_cliente = exec.crearClienteBancoMmendoza(name, user_name, password, monto)
                exec.salvarLog(userName, "Se creo un nuevo cliente ID:" + id_cliente + " de nombre: " + Replace(name & "'", "'", ""))
                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarClienteBancoMmendoza()
        If exec.userHasFunctionAccess(userName, "admin_banco_mmendoza") Then
            exec.eliminarClienteBancoMmendoza(id_cliente)
            exec.salvarLog(userName, "Se desactivo el cliente ID:" + id_cliente)
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getClientesBancoMmendoza()
        If exec.userHasFunctionAccess(userName, "admin_banco_mmendoza") Then
            ds = exec.getClientesBancoMmendoza()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderClientesBancoMmendozaTable(ds))
            Else
                Response.Write(html.errorLabel("No existen clientes activos"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getMovimientosCliente()
        If exec.userHasFunctionAccess(userName, "admin_banco_mmendoza") Then
            ds = exec.getMovimientosCliente(id_cliente)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderMovimientosClienteBancoMmendozaTable(ds))
            Else
                Response.Write(html.errorLabel("No existen movimientos para este cliente"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Public Sub _getParams()
        _METHOD = Request("method")
        userName = Request("userName")
        token = Request("token")
        id_cliente = Request("id_cliente")
        name = Request("name")
        user_name = Request("user_name")
        password = Request("password")
        monto = Request("monto")
        metodo_pago = Request("metodo_pago")
        referencia = Request("referencia")
    End Sub

End Class
