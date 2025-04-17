Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json
Imports System.IO

Public Class Json
    Dim dataSet As New DataSet()

    Function DataSetToJSON(ByVal DataSet As DataSet) As String
        Dim Jserializer As New System.Web.Script.Serialization.JavaScriptSerializer()
        Dim rowsList As New List(Of Dictionary(Of String, Object))()
        Dim row As Dictionary(Of String, Object)
        For Each dr As DataRow In DataSet.Tables(0).Rows
            row = New Dictionary(Of String, Object)()
            For Each col As DataColumn In DataSet.Tables(0).Columns
                row.Add(col.ColumnName, dr(col).ToString().Trim())
            Next
            rowsList.Add(row)
        Next
        Return Jserializer.Serialize(rowsList)
    End Function

    Function JSONToDataSet(ByVal JSON As String) As DataSet
        Dim dataSet As New DataSet
        If JSON = Nothing Then Return dataSet
        JSON = JSON.Replace("\", "")
        Dim jsonStringArray As String() = Regex.Split(JSON.Replace("[", "").Replace("]", ""), "},{")
        Dim ColumnsName As List(Of String) = New List(Of String)

        For Each jSA As String In jsonStringArray
            Dim jsonStringData As String() = Regex.Split(jSA.Replace("{", "").Replace("}", ""), ",")

            For Each ColumnsNameData As String In jsonStringData
                Dim idx As Integer = ColumnsNameData.IndexOf(":")
                Dim ColumnsNameString As String = ColumnsNameData.Substring(0, idx - 1).Replace("""", "")
                If (ColumnsName.Contains(ColumnsNameString) = False) Then
                    ColumnsName.Add(ColumnsNameString)
                End If
            Next
        Next
        dataSet.Tables.Add()
        For Each AddColumnName In ColumnsName
            dataSet.Tables(0).Columns.Add(AddColumnName)
        Next

        For Each jSA As String In jsonStringArray
            Dim RowData As String() = Regex.Split(jSA.Replace("{", "").Replace("}", ""), ",")
            Dim nr As DataRow = dataSet.Tables(0).NewRow()
            For Each data As String In RowData
                Dim idx As Integer = data.IndexOf(":")
                Dim RowColumns As String = data.Substring(0, idx - 1).Replace("""", "")
                Dim RowDataString As String = data.Substring(idx + 1).Replace("""", "")
                nr(RowColumns) = RowDataString
            Next
            dataSet.Tables(0).Rows.Add(nr)
        Next
        Return dataSet
    End Function

    Sub initDataSetFromStringJson(ByVal Json As String)
        dataSet = JSONToDataSet(Json)
    End Sub

    Function getData(ByVal column As String) As String
        Return dataSet.Tables(0).Rows(0)(column).ToString().Trim()
    End Function

    Public Function Serialize(myds As DataSet) As String
        Dim json As New Newtonsoft.Json.JsonSerializer()

        json.NullValueHandling = NullValueHandling.Include

        json.ObjectCreationHandling = Newtonsoft.Json.ObjectCreationHandling.Replace
        json.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore
        json.ReferenceLoopHandling = ReferenceLoopHandling.Ignore

        Dim sw As New StringWriter()
        Dim writer As Newtonsoft.Json.JsonTextWriter = New JsonTextWriter(sw)
        writer.Formatting = Formatting.None

        writer.QuoteChar = """"c
        json.Serialize(writer, myds)

        Dim output As String = sw.ToString()
        writer.Close()
        sw.Close()

        Return output
    End Function

    Public Function Deserialize(jsonText As String, valueType As Type) As Object
        Dim json As New Newtonsoft.Json.JsonSerializer()

        json.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
        json.ObjectCreationHandling = Newtonsoft.Json.ObjectCreationHandling.Replace
        json.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore
        json.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore

        Dim sr As New StringReader(jsonText)
        Dim reader As Newtonsoft.Json.JsonTextReader = New JsonTextReader(sr)
        Dim result As Object = json.Deserialize(reader, valueType)
        reader.Close()

        Return result
    End Function

    Public Function serializeObject(ByVal obj As Object) As String

        Return JsonConvert.SerializeObject(obj, Formatting.Indented)

    End Function

    Public Function DeserializeObject(obj As Object) As Object
        Dim result = Newtonsoft.Json.JsonConvert.DeserializeObject(obj)
        Return result
    End Function

End Class
