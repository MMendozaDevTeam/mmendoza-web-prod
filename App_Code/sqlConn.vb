Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Data
Imports System.IO

Public Class sqlConn
    Private SQL_CONN_ERROR As Boolean
    Private SQL_CONNECTION As SqlConnection
    Private SQL_COMMAND As New SqlCommand
    Private SQL_ADAPTER As New SqlDataAdapter
    Public env As String = ConfigurationManager.AppSettings("env")
    Public dataSet As DataSet
    Public Inserted_ID As Integer
    Public queryString As String

    Public Sub New()
        queryString = ""
        SQL_CONN_ERROR = False
    End Sub

    Public Sub ExecuteQuery(ByVal Query As String)
        queryString = Query
        InitConnection()
        If SQL_CONN_ERROR Then Return
        Try
            dataSet = New DataSet()
            SQL_ADAPTER = New SqlDataAdapter(SQL_COMMAND)
            SQL_ADAPTER.Fill(dataSet)
        Catch ex As Exception
            OnError(ex, queryString)
            Throw ex
        Finally
            EndConnection()
        End Try
    End Sub

    Public Sub ExecuteSP(ByVal cmd As SqlCommand)
        cmd.CommandTimeout = 120

        SQL_CONN_ERROR = False
        SQL_CONNECTION = New SqlConnection()
        SQL_CONNECTION.ConnectionString = ConfigurationManager.ConnectionStrings(env + "_ConnectionString").ToString()
        SQL_CONNECTION.Open()
        SQL_COMMAND = cmd
        SQL_COMMAND.Connection = SQL_CONNECTION
        SQL_COMMAND.CommandTimeout = 90
        SQL_COMMAND.CommandType = CommandType.StoredProcedure


        If SQL_CONN_ERROR Then Return
        Try
            dataSet = New DataSet()
            SQL_ADAPTER = New SqlDataAdapter(SQL_COMMAND)
            SQL_ADAPTER.Fill(dataSet)
        Catch ex As Exception
            OnError(ex, cmd.CommandText)
            Throw ex
        Finally
            EndConnection()
        End Try
    End Sub

    Public Sub ExecuteNonQuery(ByVal Query As String)
        Query += " ;SELECT @thisId = SCOPE_IDENTITY();"
        queryString = Query
        InitConnection()
        If SQL_CONN_ERROR Then Return
        Try
            SQL_COMMAND.Parameters.Add("@thisId", System.Data.SqlDbType.Int).Direction = ParameterDirection.Output
            SQL_COMMAND.ExecuteNonQuery()
            If IsNumeric(SQL_COMMAND.Parameters("@thisId").Value) Then Inserted_ID = Convert.ToInt32(SQL_COMMAND.Parameters("@thisId").Value.ToString())
        Catch ex As Exception
            OnError(ex, queryString)
            Throw ex
        Finally
            EndConnection()
        End Try
    End Sub

    Public Sub ExecuteNonQuery(cmd As SqlCommand)
        Try
            SQL_CONN_ERROR = False
            SQL_CONNECTION = New SqlConnection(ConfigurationManager.ConnectionStrings(env + "_ConnectionString").ToString())
            SQL_CONNECTION.Open()
            cmd.Connection = SQL_CONNECTION
            cmd.CommandTimeout = 90
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            SQL_CONN_ERROR = True
            OnError(ex, cmd.CommandText)
            Throw
        Finally
            SQL_CONNECTION.Close()
            SQL_CONNECTION.Dispose()
            cmd.Dispose()
        End Try
    End Sub


    Private Sub InitConnection()
        Try
            SQL_CONN_ERROR = False
            SQL_CONNECTION = New SqlConnection()
            SQL_CONNECTION.ConnectionString = ConfigurationManager.ConnectionStrings(env + "_ConnectionString").ToString()
            SQL_CONNECTION.Open()
            SQL_COMMAND.Connection = SQL_CONNECTION
            SQL_COMMAND.CommandTimeout = 90
            SQL_COMMAND.CommandText = queryString
        Catch ex As Exception
            SQL_CONN_ERROR = True
            OnError(ex, queryString)
            Throw ex
        End Try
    End Sub

    Private Sub EndConnection()
        SQL_COMMAND.Dispose()
        SQL_COMMAND.Parameters.Clear()
        SQL_CONNECTION.Close()
        SQL_CONNECTION.Dispose()
    End Sub

    Private Sub OnError(ByVal ex As Exception, ByVal myQuery As String)
        File.AppendAllText("C:\temp\sql_error_log.txt", DateTime.Now.ToString() & " - " & ex.Message & vbCrLf & myQuery & vbCrLf)
        'Dim email As New email_mngr()

        'Dim mybody As String = "<h1>Error de SQL</h1>"
        'mybody += "<table style='border:1px solid black; border-collapse:collapse' border='1'><tr><td>Mensaje</td><td>" + ex.Message.ToString() + "</td></tr>"
        'mybody += "<tr><td>QUERY</td><td>" + myQuery + "</td></tr>"
        'mybody += "</table>"

        'Dim body As String = String.Empty
        'Dim reader As StreamReader = New StreamReader(HttpContext.Current.Server.MapPath("~/emails/errorEmail.html"))
        'body = reader.ReadToEnd
        'body = body.Replace("{errorString}", mybody)

        'email.sendEmail("joabian.alvarez@gmail.com", "Error en sistema de radiadores vencedores", body)

    End Sub

    Public Function getData(ByVal Column As String) As String
        Dim numberRows As Integer
        numberRows = dataSet.Tables(0).Rows.Count
        If numberRows > 0 And 0 < numberRows Then
            Return dataSet.Tables(0).Rows(0)(Column).ToString().Trim()
        End If
        Return "-"
    End Function

    Public Function getData(ByVal Column As Integer) As String

        Dim numberRows As Integer
        numberRows = dataSet.Tables(0).Rows.Count
        If numberRows > 0 And 0 < numberRows Then
            Return dataSet.Tables(0).Rows(0)(Column).ToString().Trim()
        End If
        Return "-"
    End Function

    Public Function getData(ByVal Column As String, ByVal Row As Integer) As String

        Dim numberRows As Integer
        numberRows = dataSet.Tables(0).Rows.Count
        If numberRows > 0 And Row < numberRows Then
            Return dataSet.Tables(0).Rows(Row)(Column).ToString().Trim()
        End If
        Return "-"

    End Function

    Public Function getData(ByVal Column As Integer, ByVal Row As Integer) As String

        Dim numberRows As Integer
        numberRows = dataSet.Tables(0).Rows.Count
        If numberRows > 0 And Row < numberRows Then
            Return dataSet.Tables(0).Rows(Row)(Column).ToString().Trim()
        End If
        Return "-"

    End Function

    Public Function getIndexRowWhereFindData(ByVal value As String) As Integer
        Dim numberRows As Integer = dataSet.Tables(0).Rows.Count
        Dim numberColumns As Integer = dataSet.Tables(0).Columns.Count
        For row As Integer = 0 To numberRows - 1
            For column As Integer = 0 To numberColumns - 1
                If dataSet.Tables(0).Rows(row)(column).ToString().Trim() = value Then Return row
            Next
        Next
        Return -1
    End Function

    Public Function getNameColumn(ByVal Column As Integer) As String

        Dim numberColumns As Integer
        numberColumns = dataSet.Tables(0).Columns.Count()
        If numberColumns > 0 And Column < numberColumns Then
            Return dataSet.Tables(0).Columns.Item(Column).ToString()
        End If
        Return "-"

    End Function

    Public Function rowsCount() As Integer

        Return dataSet.Tables(0).Rows.Count

    End Function

    Public Function ColumnsCount() As Integer
        Return dataSet.Tables(0).Columns.Count
    End Function
End Class