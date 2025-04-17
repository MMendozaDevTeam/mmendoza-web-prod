Imports System.Diagnostics
Imports System.IO
Imports System.Net
Imports System.Net.Mail

Public Class email_mngr
    Private Smtp_Server As New SmtpClient
    Private e_mail As MailMessage = New MailMessage
    Private Sub initEmail()
        Smtp_Server.Credentials = New NetworkCredential("admin@consultoresyasesoresmmendoza.com", "AdMIn43$#/84Mmendoza")
        Smtp_Server.Port = 587
        Smtp_Server.EnableSsl = True
        Smtp_Server.Host = "p1436.use1.mysecurecloudhost.com"

        e_mail.From = New MailAddress("admin@consultoresyasesoresmmendoza.com", "Consultores MMendoza")
        'e_mail.Bcc.Add("joabian.alvarez@gmail.com")
        e_mail.IsBodyHtml = True
    End Sub

    Public Sub sendEmail(ByVal emailTo As String, ByVal emailSbject As String, ByVal emailBody As String)
        initEmail()

        e_mail.To.Add(emailTo)
        e_mail.Subject = emailSbject
        e_mail.Body = emailBody

        Try
            Smtp_Server.Send(e_mail)
        Catch ex As SmtpException
            Debug.WriteLine($"SMTP Exception: {ex.Message}")
            Debug.WriteLine($"SMTP Exception: {ex}")
        Catch ex As Exception
            Debug.WriteLine($"General Exception: {ex.Message}")
        End Try

    End Sub

    Public Sub sendEmail_notificacion(ByVal emailTo As String, ByVal emailSbject As String, ByVal emailBody As String, ByVal Archivo1 As String, ByVal Archivo2 As String)
        initEmail()

        e_mail.To.Add(emailTo)
        e_mail.Bcc.Add("correos@consultoresyasesoresmmendoza.com")
        e_mail.Subject = emailSbject
        e_mail.Body = emailBody

        Dim sPath As String = System.Web.Hosting.HostingEnvironment.MapPath("~/Noticias/")

        If Archivo1 <> "" Then
            Dim attArchivo1 As Attachment = New Attachment(sPath.Trim() + Archivo1)
            e_mail.Attachments.Add(attArchivo1)
        End If

        If Archivo2 <> "" Then
            Dim attArchivo2 As Attachment = New Attachment(sPath.Trim() + Archivo2)
            e_mail.Attachments.Add(attArchivo2)
        End If

        Try
            Smtp_Server.Send(e_mail)
        Catch ex As SmtpException
            Debug.WriteLine($"SMTP Exception: {ex.Message}")
            Debug.WriteLine($"SMTP Exception: {ex}")
        Catch ex As Exception
            Debug.WriteLine($"General Exception: {ex.Message}")
        End Try

    End Sub

    Public Sub sendEmailCobroConFactura(ByVal emailTo As String, ByVal emailSbject As String,
                                      ByVal emailBody As String, ByVal facturaNombre As String,
                                      ByVal facturaBase64 As String, ByVal xmlNombre As String,
                                      ByVal xmlBase64 As String)

        initEmail()

        e_mail.To.Add(emailTo)
        e_mail.Bcc.Add("correos@consultoresyasesoresmmendoza.com")
        e_mail.Subject = emailSbject
        e_mail.Body = emailBody

        If facturaNombre <> "" Then
            Dim msFactura As MemoryStream = New MemoryStream(Convert.FromBase64String(facturaBase64))
            Dim attFactura As Attachment = New Attachment(msFactura, facturaNombre, "application/pdf")
            e_mail.Attachments.Add(attFactura)
        End If

        If xmlNombre <> "" Then
            Dim msXml As MemoryStream = New MemoryStream(Convert.FromBase64String(xmlBase64))
            Dim attFactura As Attachment = New Attachment(msXml, xmlNombre, "application/xml")
            e_mail.Attachments.Add(attFactura)
        End If

        Try
            Smtp_Server.Send(e_mail)
        Catch ex As SmtpException
            Debug.WriteLine($"SMTP Exception: {ex.Message}")
            Debug.WriteLine($"SMTP Exception: {ex}")
        Catch ex As Exception
            Debug.WriteLine($"General Exception: {ex.Message}")
        End Try
    End Sub

    Public Sub sendErrorEmail(ByVal emailBody As String)
        initEmail()

        e_mail.To.Add("joabian.alvarez@gmail.com")
        e_mail.Subject = "Error en sistema de consultores mmendoza"
        e_mail.Body = emailBody

        Try
            Smtp_Server.Send(e_mail)
        Catch ex As SmtpException
            Debug.WriteLine($"SMTP Exception: {ex.Message}")
            Debug.WriteLine($"SMTP Exception: {ex}")
        Catch ex As Exception
            Debug.WriteLine($"General Exception: {ex.Message}")
        End Try
    End Sub

    Public Sub sendComentarioEmail(ByVal emailBody As String, ByVal adjuntoNombre As String, ByVal adjuntoBase64 As String)
        initEmail()

        e_mail.To.Add("contabilidad@mmendoza.com.mx")
        e_mail.Subject = "Un prospecto requiere informacion (pagina web)"
        e_mail.Body = emailBody

        If adjuntoNombre <> "" Then
            Dim msAdjunto As MemoryStream = New MemoryStream(Convert.FromBase64String(adjuntoBase64))
            Dim attAdjunto As Attachment = New Attachment(msAdjunto, adjuntoNombre, "application/pdf")
            e_mail.Attachments.Add(attAdjunto)
        End If

        Try
            Smtp_Server.Send(e_mail)
        Catch ex As SmtpException
            Debug.WriteLine($"SMTP Exception: {ex.Message}")
            Debug.WriteLine($"SMTP Exception: {ex}")
        Catch ex As Exception
            Debug.WriteLine($"General Exception: {ex.Message}")
        End Try
    End Sub

End Class
