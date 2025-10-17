<%@ Application Language="VB" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="Stripe" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
        StripeConfiguration.ApiKey = "sk_test_51O0qqmAzvPEbT6FpfxBHB4x9T86Lgbnb555J4gbf5R7zMHrJgqzs2kBwX8QoXSnYtLkwKZ83Dzz86O5sK43EInOG00p7gSKIRj"
    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
        Dim lastErrorWrapper As HttpException = CType(Server.GetLastError(), HttpException)
        Dim lastError As Exception = lastErrorWrapper
        'Dim username = HttpContext.Current.Items("UserName").ToString
        'Dim username = HttpContext.Current.Request("userName").ToString()

        Dim username As String = "N/A"
        Try
            If HttpContext.Current IsNot Nothing Then
                If HttpContext.Current.Request IsNot Nothing AndAlso
                   HttpContext.Current.Request("userName") IsNot Nothing Then
                    username = HttpContext.Current.Request("userName").ToString()
                ElseIf HttpContext.Current.Session IsNot Nothing AndAlso
                       HttpContext.Current.Session("userName") IsNot Nothing Then
                    username = HttpContext.Current.Session("userName").ToString()
                End If
            End If
        Catch
            ' Si falla obtener username, usar "N/A"
            username = "N/A"
        End Try

        'Dim username = ""
        If lastErrorWrapper.InnerException IsNot Nothing Then
            lastError = lastErrorWrapper.InnerException
        End If

        Dim lastErrorTypeName As String = lastError.GetType().ToString()
        Dim lastErrorMessage As String = lastError.Message
        Dim lastErrorStackTrace As String = lastError.StackTrace
        Dim YSODmarkup As String = lastErrorWrapper.GetHtmlErrorMessage()

        Dim email As New email_mngr
        Dim mybody As String = "<h1>Ha ocurrido un error!</h1>"
        mybody += "<table style='border:1px solid black; border-collapse:collapse' border='1'><tr><td>URL</td><td>" + Request.RawUrl + "</td></tr>"
        mybody += "<tr><td>Usuario</td><td>" + username + "</td></tr>"
        mybody += "<tr><td>Excepcion</td><td>" + lastErrorTypeName + "</td></tr>"
        mybody += "<tr><td>Mensaje</td><td>" + lastErrorMessage + "</td></tr>"
        mybody += "<tr><td>Stack Trace</td><td>" + lastErrorStackTrace.Replace(Environment.NewLine, "<br />") + "</td></tr>"
        mybody += "</table>"

        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/errorEmail.html"))
        body = reader.ReadToEnd
        body = body.Replace("{errorString}", mybody)
        body += "</br></br>" + YSODmarkup

        email.sendErrorEmail(body)
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a new session is started
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a session ends. 
        ' Note: The Session_End event is raised only when the sessionstate mode
        ' is set to InProc in the Web.config file. If session mode is set to StateServer 
        ' or SQLServer, the event is not raised.
    End Sub

</script>