Imports System.Data
Imports System.Globalization
Imports System.Net
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports Newtonsoft.Json

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class WebService
    Inherits System.Web.Services.WebService
    Public ds As DataSet
    Public jsonSer As New Json
    Public exec As New global_exec
    Public env As String = "dev"

    <WebMethod()>
    Public Sub autoCompleteClientes(ByVal query As String)

        Dim ds As DataSet = exec.loadClientesForAutocompleteDDL(query)

        If ds.Tables(0).Rows.Count > 0 Then
            ds.Tables(0).TableName = "suggestions"
            ds.Tables(0).Columns(0).ColumnName = "data"
            ds.Tables(0).Columns(1).ColumnName = "value"

            Context.Response.Write(jsonSer.Serialize(ds))
        End If
    End Sub

    Public Function getCredentials() As String
        If env = "stage" Then
            Return Convert.ToBase64String(Encoding.ASCII.GetBytes("9fefb020-6830-4169-b70d-8c991d7d93ff:KwMax@@bw20NVZobddHrlfg6lnYXUUy17Nw@RuVBxV4fYpnSlNynF*eKs4ETahig"))
        ElseIf env = "dev" Then
            Return Convert.ToBase64String(Encoding.ASCII.GetBytes("12edd2c7-d4c2-44af-8317-29a100270e2d:u4TDS2nsKINmLW4EkSJ1_bpQWKCaAMihPALkIGTRlq2vOMcyBGMvp6aiJDl4XNQq"))
        ElseIf env = "prod" Then
            Return "na"
        Else
            Return ""
        End If
    End Function

    Public Function getUser() As String
        If env = "stage" Then
            Return "9fefb020-6830-4169-b70d-8c991d7d93ff"
        ElseIf env = "dev" Then
            Return "12edd2c7-d4c2-44af-8317-29a100270e2d"
        ElseIf env = "prod" Then
            Return "na"
        Else
            Return ""
        End If
    End Function

    Public Function getPassword() As String
        If env = "stage" Then
            Return "KwMax@@bw20NVZobddHrlfg6lnYXUUy17Nw@RuVBxV4fYpnSlNynF*eKs4ETahig"
        ElseIf env = "dev" Then
            Return "u4TDS2nsKINmLW4EkSJ1_bpQWKCaAMihPALkIGTRlq2vOMcyBGMvp6aiJDl4XNQq"
        ElseIf env = "prod" Then
            Return "na"
        Else
            Return ""
        End If
    End Function

    Public Function getBaseURL() As String
        If env = "stage" Then
            Return "https://sandbox.belvo.com/api/"
        ElseIf env = "dev" Then
            Return "https://development.belvo.com/api/"
        ElseIf env = "prod" Then
            Return "https://belvo.com/api/"
        Else
            Return ""
        End If
    End Function

    Public Function getHost() As String
        If env = "stage" Then
            Return "sandbox.belvo.com"
        ElseIf env = "dev" Then
            Return "development.belvo.com"
        ElseIf env = "prod" Then
            Return "belvo.com"
        Else
            Return ""
        End If
    End Function

    <WebMethod()>
    Public Sub getToken()
        Dim webClient As New WebClient()
        Dim resByte As Byte()
        Dim reqString() As Byte
        Dim resString As String
        Dim dictData As New Dictionary(Of String, Object)
        dictData.Add("id", getUser())
        dictData.Add("password", getPassword())
        dictData.Add("scopes", "read_institutions,write_links,read_links")

        Dim wdgtBranding As New Dictionary(Of String, Object)
        'wdgtBranding.Add("company_icon", "https://s124.convertio.me/p/Ihosoa_DnBOh1nx1RvLnIg/db0d9fb3695f254a22c85e1e481d291d/logo_m.svg")
        'wdgtBranding.Add("company_logo", "https://s172.convertio.me/p/NWUrfuzpZ9kST_5DYj4cuA/db0d9fb3695f254a22c85e1e481d291d/logotipommendoza.svg")
        wdgtBranding.Add("company_name", "MMendoza")
        wdgtBranding.Add("company_benefit_header", "Mejor experiencia")
        wdgtBranding.Add("company_benefit_content", "AL vincular su cuenta nos permite ser mas eficientes con el calculo de sus impuestos")
        wdgtBranding.Add("opportunity_loss", "No pierda la oportunidad de automatizar su calculo de forma segura y efectiva")

        Dim widget As New Dictionary(Of String, Object)
        widget.Add("branding", wdgtBranding)

        dictData.Add("widget", widget)

        Try
            webClient.Headers("content-type") = "application/json"
            webClient.Headers("Host") = getHost()
            reqString = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(dictData, Formatting.Indented))
            resByte = webClient.UploadData(getBaseURL() + "token", "post", reqString)
            resString = Encoding.Default.GetString(resByte)
            webClient.Dispose()
        Catch ex As Exception
            Context.Response.StatusCode = 500
            resString = ex.Message
        End Try

        Context.Response.Write(resString)

    End Sub

    <WebMethod()>
    Public Sub getCuentas(ByVal link As String, ByVal userName As String, ByVal token As String)
        Dim resString As String
        If exec.isValidClientToken(userName, token) Then
            Dim credentials As String = getCredentials()
            Dim webClient As New WebClient()
            Dim resByte As Byte()
            Dim reqString() As Byte
            Dim dictData As New Dictionary(Of String, Object)
            dictData.Add("save_data", "True")
            dictData.Add("link", link)

            Try
                webClient.Headers(HttpRequestHeader.Authorization) = String.Format("Basic {0}", credentials)
                webClient.Headers("Content-Type") = "application/json"
                webClient.Headers("Accept") = "application/json"
                reqString = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(dictData, Formatting.Indented))
                resByte = webClient.UploadData(getBaseURL() + "accounts", "post", reqString)
                resString = Encoding.Default.GetString(resByte)
                webClient.Dispose()
            Catch ex As Exception
                Context.Response.StatusCode = 500
                resString = ex.Message
            End Try
        Else
            resString = "invalid_cred"
        End If

        Context.Response.Write(resString)
    End Sub

    <WebMethod()>
    Public Sub saveCuentas(ByVal link As String, ByVal institution As String, ByVal userName As String, ByVal token As String)
        Dim resString As String
        If exec.isValidClientToken(userName, token) Then
            Dim credentials As String = getCredentials()
            Dim webClient As New WebClient()
            Dim resByte As Byte()
            Dim reqString() As Byte
            Dim dictData As New Dictionary(Of String, Object)
            dictData.Add("save_data", "True")
            dictData.Add("link", link)

            Try
                webClient.Headers(HttpRequestHeader.Authorization) = String.Format("Basic {0}", credentials)
                webClient.Headers("Content-Type") = "application/json"
                webClient.Headers("Accept") = "application/json"
                reqString = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(dictData, Formatting.Indented))
                resByte = webClient.UploadData(getBaseURL() + "accounts", "post", reqString)
                resString = Encoding.Default.GetString(resByte)
                webClient.Dispose()

                Dim id_cliente, balance, balance_type, bank_product_id, category, currency, id_account, institution_type, internal_identification, number, type, name As String
                id_cliente = exec.getClientIDbyLink(link)

                Dim newDs As DataSet = jsonSer.JSONToDataSet(resString)

                For i = 0 To newDs.Tables(0).Rows.Count - 1
                    balance = Replace(newDs.Tables(0).Rows(i)("balance").ToString(), "current:", "")
                    balance_type = newDs.Tables(0).Rows(i)("balance_type").ToString()
                    bank_product_id = newDs.Tables(0).Rows(i)("bank_product_id").ToString()
                    category = newDs.Tables(0).Rows(i)("category").ToString()
                    currency = newDs.Tables(0).Rows(i)("currency").ToString()
                    id_account = newDs.Tables(0).Rows(i)("id").ToString()
                    institution_type = "bank"
                    internal_identification = newDs.Tables(0).Rows(i)("internal_identification").ToString()
                    number = newDs.Tables(0).Rows(i)("number").ToString()
                    type = newDs.Tables(0).Rows(i)("type").ToString()
                    name = newDs.Tables(0).Rows(i)("name").ToString()

                    exec.saveCuentas(userName, link, id_cliente, institution, balance, balance_type, bank_product_id, category, currency, id_account, institution_type, internal_identification, number, type, name)

                Next
            Catch ex As Exception
                Context.Response.StatusCode = 500
                resString = ex.Message
            End Try
        Else
            resString = "invalid_cred"
        End If

        Context.Response.Write(resString)
    End Sub

    <WebMethod()>
    Public Sub getMovsCuenta(ByVal link As String, ByVal cuenta As String, ByVal userName As String, ByVal token As String)
        Dim resString As String
        If exec.isValidClientToken(userName, token) Then
            Dim credentials As String = getCredentials()
            Dim webClient As New WebClient()
            Dim resByte As Byte()
            Dim reqString() As Byte
            Dim dictData As New Dictionary(Of String, Object)
            dictData.Add("save_data", "True")
            dictData.Add("link", link)
            dictData.Add("account", cuenta)
            dictData.Add("date_from", "2022-07-01")
            Dim to_date As Date
            to_date = Date.Today
            to_date = to_date.AddDays(-1)
            Dim to_date_str = to_date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            dictData.Add("date_to", to_date_str)

            Try
                webClient.Headers(HttpRequestHeader.Authorization) = String.Format("Basic {0}", credentials)
                webClient.Headers("Content-Type") = "application/json"
                webClient.Headers("Accept") = "application/json"
                reqString = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(dictData, Formatting.Indented))
                resByte = webClient.UploadData(getBaseURL() + "transactions", "post", reqString)
                resString = Encoding.Default.GetString(resByte)
                webClient.Dispose()
            Catch ex As Exception
                Context.Response.StatusCode = 500
                resString = ex.Message
            End Try
        Else
            resString = "invalid_cred"
        End If

        Context.Response.Write(resString)
    End Sub

    <WebMethod()>
    Public Sub getCuentasClienteLink(ByVal link As String, ByVal userName As String)
        Dim resString As String
        If exec.userHasFunctionAccess(userName, "admin_cuentas_banco") Then
            Dim credentials As String = getCredentials()
            Dim webClient As New WebClient()
            Dim resByte As Byte()
            Dim reqString() As Byte
            Dim dictData As New Dictionary(Of String, Object)
            dictData.Add("save_data", "True")
            dictData.Add("link", link)

            Try
                webClient.Headers(HttpRequestHeader.Authorization) = String.Format("Basic {0}", credentials)
                webClient.Headers("Content-Type") = "application/json"
                webClient.Headers("Accept") = "application/json"
                reqString = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(dictData, Formatting.Indented))
                resByte = webClient.UploadData(getBaseURL() + "accounts", "post", reqString)
                resString = Encoding.Default.GetString(resByte)
                webClient.Dispose()
            Catch ex As Exception
                Context.Response.StatusCode = 500
                resString = ex.Message
            End Try
        Else
            resString = "invalid_cred"
        End If

        Context.Response.Write(resString)
    End Sub

    <WebMethod()>
    Public Sub getMovsCuentaClienteLink(ByVal link As String, ByVal cuenta As String, ByVal userName As String)
        Dim resString As String
        If exec.userHasFunctionAccess(userName, "admin_cuentas_banco") Then
            Dim credentials As String = getCredentials()
            Dim webClient As New WebClient()
            Dim resByte As Byte()
            Dim reqString() As Byte
            Dim dictData As New Dictionary(Of String, Object)
            dictData.Add("save_data", "True")
            dictData.Add("link", link)
            dictData.Add("account", cuenta)
            dictData.Add("date_from", "2022-07-01")
            Dim to_date As Date
            to_date = Date.Today
            to_date = to_date.AddDays(-1)
            Dim to_date_str = to_date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            dictData.Add("date_to", to_date_str)

            Try
                webClient.Headers(HttpRequestHeader.Authorization) = String.Format("Basic {0}", credentials)
                webClient.Headers("Content-Type") = "application/json"
                webClient.Headers("Accept") = "application/json"
                reqString = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(dictData, Formatting.Indented))
                resByte = webClient.UploadData(getBaseURL() + "transactions", "post", reqString)
                resString = Encoding.Default.GetString(resByte)
                webClient.Dispose()
            Catch ex As Exception
                Context.Response.StatusCode = 500
                resString = ex.Message
            End Try
        Else
            resString = "invalid_cred"
        End If

        Context.Response.Write(resString)
    End Sub

End Class