
Imports System.IO

Partial Class server_controller
    Inherits System.Web.UI.Page
    Public emailSvc As New email_mngr()

    Dim _METHOD As String
    Dim nombre As String
    Dim correo As String
    Dim telefono As String
    Dim comentario As String

    Dim hfc As HttpFileCollection
    Dim archivo1 As String

    Private Sub server_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()
        Select Case _METHOD
            Case "mandarComentario"
                mandarComentario()

        End Select
    End Sub

    Private Sub mandarComentario()
        Dim adjuntoNombre, ext, adjuntoBase64 As String
        Dim body As String = "<br /><h3>La siguiente persona dejo sus datos para ser contactada:</h3><br />"
        body += "Nombre: <b>" + nombre + "</b><br />"
        body += "Correo Electronico: <b>" + correo + "</b><br />"
        body += "Telefono: <b>" + telefono + "</b><br />"
        body += "Comentario: <b>" + comentario + "</b><br />"

        If hfc.Count > 0 Then
            Dim pf As HttpPostedFile = hfc(0)
            adjuntoNombre = pf.FileName
            ext = Path.GetExtension(pf.FileName).ToLower()
            ext = ext.Remove(0, 1)

            Dim fs As Stream = pf.InputStream
            Dim br As New BinaryReader(fs)
            Dim bytes As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
            adjuntoBase64 = Convert.ToBase64String(bytes)
            body += "Archivo adjunto: <b>" + adjuntoNombre + "</b><br />"
        Else
            adjuntoNombre = ""
            adjuntoBase64 = ""
        End If

        emailSvc.sendComentarioEmail(body, adjuntoNombre, adjuntoBase64)
    End Sub

    Public Sub _getParams()
        _METHOD = Request("method")
        nombre = Request("nombre")
        correo = Request("correo")
        telefono = Request("telefono")
        comentario = Request("comentario")
        hfc = HttpContext.Current.Request.Files

    End Sub
End Class
