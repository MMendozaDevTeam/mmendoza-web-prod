Imports System.Activities.Statements
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.VisualBasic
Imports Stripe
Imports System.Configuration

Public Class global_exec
    Public db As New sqlConn()
    Public query As String

    Public Function getMyQuery(qry As String) As DataSet
        db.ExecuteQuery(qry)
        Return db.dataSet
    End Function

    Public Sub execMyQuery(qry As String)
        db.ExecuteNonQuery(qry)
    End Sub

    Public Function getQueryResult(myQuery As String) As DataSet
        db.ExecuteQuery(myQuery)
        Return db.dataSet
    End Function
    Public Function miperfil(idUser As String, token As String) As DataSet
        query = " select * ,'" + token + "' as token from tb_clientes where id = " + idUser
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

#Region "EMPLEADOS"

    Public Function getEmpleadoIDbyUsername(usuario As String) As String
        query = "select id from tb_empleados"
        query += " where username = '" + usuario + "' and active=1"
        db.ExecuteQuery(query)
        Return db.getData("id")
    End Function

    Public Function restorePasswordUsuario(username As String) As DataSet

        Dim password As String = CrearPassword(8)
        Dim encriptacion As String = GetHash(password)

        query = "update tb_empleados SET [password]='" + password + "' where username = '" + username + "' and active=1; "

        query += " SELECT "
        query += " [name]+ ' ' + [flastname] + ' ' +[slastname] as empleado,"
        query += " [email] ,"
        query += " username as [usuario],"
        query += " '" + password + "' as [password]"
        query += " FROM tb_empleados"
        query += " where username = '" + username + "' and active=1"
        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function isValidEmployeeToken(userName As String, token As String) As Boolean
        If token = "null" Or userName = "null" Or token = "" Or userName = "" Or token = Nothing Or userName = Nothing Then
            Return False
        Else
            query = "Select id from tb_empleados_tokens where id_employee in (select id from tb_empleados where username = '" + userName + "')"
            query += " and token = '" + token + "' and convert(varchar,isnull(login_date,'1900-01-01'),101) = convert(varchar,getdate(),101)"
            db.ExecuteQuery(query)
            If db.rowsCount > 0 Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

    Public Function getSaldoAfavor(id_cliente As String) As DataSet
        query = "select isnull(sum(monto),0) as total from tb_clientes_pagos_afavor"
        query += " where activo = 1 and id_cliente = " + id_cliente
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClienteByUserName(user_name As String) As DataSet
        query = "select * from tb_banco_clientes where user_name = '" + user_name + "' and active = 1"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getidCliente(rfc As String) As String
        query = "select id from tb_clientes where active = 1 and rfc = '" + rfc + "'"
        db.ExecuteQuery(query)
        Return db.getData("id")
    End Function

    Public Function userHasPageAccess(userName As String, pageName As String) As Boolean
        query = "usp_userHasPageAccess '" + userName + "','" + pageName + "'"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Public Function userHasFunctionAccess(userName As String, functionName As String) As Boolean
        query = "usp_userHasFunctionAccess '" + userName + "','" + functionName + "'"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Public Function verifyUserCredentials(usuario As String, password As String) As String
        query = "Select id from tb_empleados where active = 1 and username = '" + usuario + "' and BINARY_CHECKSUM(password) = BINARY_CHECKSUM('" + password + "')"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return db.getData("id")
        Else
            Return "0"
        End If
    End Function

    Public Function getRentaRecordByDate(id_product As String, id_periodo As String, fecha_inicio As String) As DataSet
        query = "select id from tb_productos_alquiler_rentas "
        query += " where id_product = " + id_product + " and id_periodo = " + id_periodo
        query += " and fecha_inicio = '" + fecha_inicio + "' and activo = 1"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub saveEmpleadoToken(idEmpleado As String, token As String)
        query = "delete from tb_empleados_tokens where id_employee = " + idEmpleado + " and login_date <= getdate()-1"
        query += " insert into tb_empleados_tokens (id_employee,token,login_date) values ("
        query += idEmpleado + ",'" + token + "',getdate())"

        db.ExecuteNonQuery(query)
    End Sub

    Public Function getRentablesDeDia(dia_hoy As String) As DataSet
        query = "select * from tb_productos_alquiler_periodos where activo = 1"
        query += " and dia_corte = '" + dia_hoy + "'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function CreateNewSalt(size As Integer) As String
        ' use the crypto random number generator to create
        ' a new random salt 
        Using rng As New RNGCryptoServiceProvider
            ' dont allow very small salt
            Dim data(If(size < 7, 7, size)) As Byte
            ' fill the array
            rng.GetBytes(data)
            ' convert to B64 for saving as text
            Return Convert.ToBase64String(data)
        End Using
    End Function

    Public Function existEmpleado(username As String) As Boolean
        query = "select id from tb_empleados where username = '" + username + "'"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Sub logout(userName As String)
        query = "delete from tb_empleados_tokens where id_employee in (select id from tb_empleados where username = '" + userName + "')"
        db.ExecuteNonQuery(query)
    End Sub

#End Region

#Region "CLIENTES"

    Public Function isValidClientToken(userName As String, token As String) As Boolean
        If token = "null" Or userName = "null" Or token = "" Or userName = "" Or token = Nothing Or userName = Nothing Then
            Return False
        Else
            query = "Select id from tb_clientes_tokens where id_client in (select id from tb_clientes where rfc = '" + userName + "')"
            query += " and token = '" + token + "' and convert(varchar,isnull(login_date,'1900-01-01'),101) = convert(varchar,getdate(),101)"
            db.ExecuteQuery(query)
            If db.rowsCount > 0 Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

    Public Function isValidFileForCliente(id_record As String, idCliente As String) As Boolean
        query = "select id from tb_clientes_archivos where id = " + id_record
        query += " and cliente_id = " + idCliente
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function cargarListaDeClientes(username As String) As DataSet

        'If (username = "Mendoza") Then
        '    query = "select "
        '    query += " c.id"
        '    query += ",c.[name] as Nombre"
        '    query += ",c.RFC "
        '    query += ",c.clasificacion as [Clasificacion]"
        '    query += ",c.email1"
        '    query += ",c.cfdiscount"
        '    query += ",c.validFiel"
        '    query += " from tb_clientes c"
        '    query += " where c.id = 135 or c.id = 58 or c.id = 234 or c.id = 229"
        '    query += " order by c.[name]"
        'Else
        '    query = "select "
        '    query += " c.id"
        '    query += ",c.[name] as Nombre"
        '    query += ",c.RFC "
        '    query += ",c.clasificacion as [Clasificacion]"
        '    query += ",c.email1"
        '    query += ",c.cfdiscount"
        '    query += ",c.validFiel"
        '    query += " from tb_clientes c"
        '    query += " where c.active = 1"
        '    query += " order by c.[name]"
        'End If

        query = "select "
        query += " c.id"
        query += ",c.[name] as Nombre"
        query += ",c.RFC "
        query += ",c.clasificacion as [Clasificacion]"
        query += ",c.email1"
        query += ",c.cfdiscount"
        query += ",c.validFiel"
        query += " from tb_clientes c"
        query += " where c.active = 1"
        query += " order by c.[name]"


        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClientDataByID(id_user As String) As DataSet
        query = "select * from tb_clientes where id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClientDataByRFC(rfc As String) As DataSet
        query = "select * from tb_clientes where rfc = '" + rfc + "'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClientDataByIDwithKey(id_user As String) As DataSet
        query = "select *, '6831c74f-6209-40b8-94f6-dbbe07f06f16' as myKey from tb_clientes where id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarCliente(id_user As String, ByVal clienteEliminado As String, ByVal userName As String)

        query = "update tb_clientes set active = 0 where id = " + id_user
        db.ExecuteNonQuery(query)

        salvarLog(userName, "Se desactivo el cliente: " + clienteEliminado)

    End Sub

    Public Function getClienteGeralInfo(id_user As String) As DataSet
        query = "select  [name], rfc, email1, email2, email3,clasificacion,whatsapp_alias, telefono, ciec, fiel "
        query += " from tb_clientes where id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClienteGeralInfoCliente(rfc As String) As DataSet
        query = "select  [name], rfc, email1, email2, email3,clasificacion "
        query += " from tb_clientes where rfc = '" + rfc + "'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getProspectosInfo() As DataSet
        query = "select  [name], rfc, email1, email2, email3,clasificacion "
        query += " from tb_clientes where active=1 and clasificacion='Prospecto'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClientesInfo() As DataSet
        query = "select  [name], rfc, email1, email2, email3,clasificacion "
        query += " from tb_clientes where active=1 and clasificacion='Cliente'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub actualizarClienteFull(nombre As String, rfc As String, email1 As String, email2 As String, email3 As String, clasificacion As String, id_user As String, whatsAppAlias As String, wwtelefono As String, ciec As String, fiel As String, keyFilePath As Byte(), cerFilePath As Byte())

        Dim query As String = "
        UPDATE tb_clientes 
        SET name = @nombre,
            email1 = @email1,
            email2 = @email2,
            email3 = @email3,
            clasificacion = @clasificacion,
            rfc = UPPER(@rfc),
            whatsapp_alias = @whatsAppAlias,
            telefono = @wwtelefono,
            ciec = @ciec,
            fiel = @fiel,
            keyFile = @keyFile,
            cerFile = @cerFile
        WHERE id = @id_user AND active = 1
        "

        Dim db As New sqlConn()

        Try
            ' --- Crear comando y asignar parámetros ---
            Dim cmd As New SqlCommand(query)
            cmd.Parameters.AddWithValue("@nombre", Replace(nombre, "'", ""))
            cmd.Parameters.AddWithValue("@email1", email1)
            cmd.Parameters.AddWithValue("@email2", email2)
            cmd.Parameters.AddWithValue("@email3", email3)
            cmd.Parameters.AddWithValue("@clasificacion", clasificacion)
            cmd.Parameters.AddWithValue("@rfc", rfc)
            cmd.Parameters.AddWithValue("@whatsAppAlias", whatsAppAlias)
            cmd.Parameters.AddWithValue("@wwtelefono", wwtelefono)
            cmd.Parameters.AddWithValue("@ciec", ciec)
            cmd.Parameters.AddWithValue("@fiel", fiel)
            cmd.Parameters.Add("@keyFile", SqlDbType.VarBinary).Value = If(keyFilePath IsNot Nothing, keyFilePath, DBNull.Value)
            cmd.Parameters.Add("@cerFile", SqlDbType.VarBinary).Value = If(cerFilePath IsNot Nothing, cerFilePath, DBNull.Value)
            cmd.Parameters.AddWithValue("@id_user", id_user)

            ' --- Ejecutar UPDATE parametrizado ---
            db.ExecuteNonQuery(cmd)

        Catch ex As Exception
            Throw New Exception("Error al actualizar cliente: " & ex.Message)
        End Try
    End Sub

    Public Sub actualizarCliente(nombre As String, rfc As String, email1 As String, email2 As String, email3 As String, clasificacion As String, id_user As String, whatsAppAlias As String, wwtelefono As String, ciec As String, fiel As String)
        query = "update tb_clientes set"
        query += " name = '" + Replace(nombre, "'", "") + "'"
        query += ",email1 = '" + email1 + "'"
        query += ",email2 = '" + email2 + "'"
        query += ",email3 = '" + email3 + "'"
        query += ",clasificacion = '" + clasificacion + "'"
        query += ",rfc = '" + rfc + "'"
        query += ",whatsapp_alias = '" + whatsAppAlias + "'"
        query += ",telefono = '" + wwtelefono + "'"
        query += ",ciec = '" + ciec + "'"
        query += ",fiel = '" + fiel + "'"
        query += " where id = '" + id_user + "' and active=1"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function existCliente(rfc As String) As Boolean
        query = "select id from tb_clientes where upper(rfc) = upper('" + rfc + "') and active=1"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function existCliente(rfc As String, id As String) As Boolean
        query = "select id from tb_clientes where upper(rfc) = upper('" + rfc + "') and active=1 and id <> " + id + ""
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function crearCliente(nombre As String, rfc As String, email1 As String, email2 As String, email3 As String,
                             clasificacion As String, ciec As String, fiel As String,
                             keyFile As Byte(), cerFile As Byte()) As String

        ' --- Generar contraseña aleatoria y cifrarla ---
        Dim password As String = CrearPassword(8)
        Dim encriptacion As String = GetHash(password)

        ' --- Query parametrizado ---
        Dim query As String = "
        INSERT INTO tb_clientes
        (name, rfc, email1, email2, email3, [password], active, clasificacion, ciec, fiel, keyFile, cerFile)
        VALUES (@nombre, UPPER(@rfc), @email1, @email2, @email3, @password, 1, @clasificacion, @ciec, @fiel, @keyFile, @cerFile)
        "

        Dim db As New sqlConn()

        Try
            ' --- Crear comando y asignar parámetros ---
            Dim cmd As New SqlCommand(query)
            cmd.Parameters.AddWithValue("@nombre", nombre)
            cmd.Parameters.AddWithValue("@rfc", rfc)
            cmd.Parameters.AddWithValue("@email1", email1)
            cmd.Parameters.AddWithValue("@email2", email2)
            cmd.Parameters.AddWithValue("@email3", email3)
            cmd.Parameters.AddWithValue("@password", encriptacion)
            cmd.Parameters.AddWithValue("@clasificacion", clasificacion)
            cmd.Parameters.AddWithValue("@ciec", ciec)
            cmd.Parameters.AddWithValue("@fiel", fiel)
            cmd.Parameters.Add("@keyFile", SqlDbType.VarBinary).Value = If(keyFile IsNot Nothing, keyFile, DBNull.Value)
            cmd.Parameters.Add("@cerFile", SqlDbType.VarBinary).Value = If(cerFile IsNot Nothing, cerFile, DBNull.Value)

            ' --- Ejecutar como INSERT parametrizado ---
            db.ExecuteNonQuery(cmd)

            Return password

        Catch ex As Exception
            Throw New Exception("Error al crear cliente: " & ex.Message)
        End Try
    End Function



    Public Function verifyClientCredentials(usuario As String, password As String) As String

        Dim encriptacion As String = GetHash(password)

        query = "Select id from tb_clientes where active = 1 and rfc = '" + usuario + "' and BINARY_CHECKSUM(password) = BINARY_CHECKSUM('" + encriptacion + "') and clasificacion='Cliente'"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return db.getData("id")
        Else
            Return "0"
        End If

    End Function

    Public Function restorePasswordRFC(rfc As String) As DataSet

        Dim password As String = CrearPassword(8)
        Dim encriptacion As String = GetHash(password)

        query = "update tb_clientes SET [password]='" + encriptacion + "' where upper(rfc) = upper('" + rfc + "') and active=1 and clasificacion='Cliente'; "

        query += " SELECT "
        query += " [email1] ,"
        query += " [email2] ,"
        query += " [email3] ,"
        query += " [rfc] ,"
        query += " '" + password + "' as [password]"
        query += " FROM tb_clientes"
        query += " where upper(rfc) = upper('" + rfc + "') and active=1 and clasificacion='Cliente'"
        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Sub saveClienteToken(idCliente As String, token As String)
        query = "delete from tb_clientes_tokens where id_client = " + idCliente + " and login_date <= getdate()-1"
        query += " insert into tb_clientes_tokens (id_client,token,login_date) values ("
        query += idCliente + ",'" + token + "',getdate())"

        db.ExecuteNonQuery(query)
    End Sub

    Public Sub logoutCliente(userName As String)
        query = "delete from tb_clientes_tokens where id_client in (select id from tb_clientes where rfc = '" + userName + "')"
        db.ExecuteNonQuery(query)
    End Sub

    Friend Function loadClientesForAutocompleteDDL(search_value As String) As DataSet
        search_value = Replace(search_value & "'", "'", "")

        query = "select top 10 id, rfc + ' - ' + name as name from tb_clientes c where active = 1 "
        query += " and (name like '%" + search_value + "%' or rfc like '%" + search_value + "%')"
        'query += ""
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function CrearPassword(longitud As Integer) As String
        Dim caracteres As String = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"
        Dim res As New StringBuilder()
        Dim rnd As New Random()
        While 0 < System.Math.Max(System.Threading.Interlocked.Decrement(longitud), longitud + 1)
            res.Append(caracteres(rnd.[Next](caracteres.Length)))
        End While
        Return res.ToString()
    End Function

    Public Sub deleteOldFiles()

    End Sub

    Public Function subirArchivo(id_user As String, filename As String, ext As String, downloadUrl As String, userName As String, fechaArchivo As String, googleFileName As String, id_cobro As String) As String

        query = "insert into tb_clientes_archivos (cliente_id,fileName,fileExt,google_url,upload_date,upload_by_employee,fileDate,googleFileName,active,id_cobro) values ("
        query += "'" + id_user + "'"
        query += ",'" + filename + "'"
        query += ",'" + ext + "'"
        query += ",'" + downloadUrl + "'"
        query += ",getdate()"
        query += ",'" + userName + "'"
        query += ",'" + fechaArchivo + "'"
        query += ",'" + googleFileName + "'"
        query += ",1," + id_cobro + ")"
        db.ExecuteNonQuery(query)

        Return db.Inserted_ID
    End Function

    'Public Sub subirArchivosParaAPI(id_user As String, filename As String, downloadUrl As String, tipo As String)
    '    query = "delete from tb_clientes_archivos_para_api where cliente_id = " + id_user + " and tipo = '" + tipo + "'"

    '    query += " insert into tb_clientes_archivos_para_api (cliente_id,fileName,google_url,upload_date,active,tipo)"
    '    query += " values ("
    '    query += "'" + id_user + "'"
    '    query += ",'" + filename + "'"
    '    query += ",'" + downloadUrl + "'"
    '    query += ",getdate()"
    '    query += ",1"
    '    query += ",'" + tipo + "'"
    '    query += ")"
    '    db.ExecuteNonQuery(query)

    'End Sub

    Public Sub subirArchivosParaAPI(id_user As String, filename As String, downloadUrl As String, tipo As String)
        query = "delete from tb_clientes_archivos_para_api where cliente_id = " + id_user + " and tipo = '" + tipo + "'"

        query += " insert into tb_clientes_archivos_para_api (cliente_id,fileName,google_url,upload_date,active,tipo)"
        query += " values ("
        query += "'" + id_user + "'"
        query += ",'" + filename + "'"
        query += ",'" + downloadUrl + "'"
        query += ",getdate()"
        query += ",1"
        query += ",'" + tipo + "'"
        query += ")"
        db.ExecuteNonQuery(query)

    End Sub

    Public Function getIDByRFC(rfc As String) As DataSet
        query = "select id from tb_clientes where rfc = '" + rfc + "';"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getArchivos(id_user As String, fromDate As String, toDate As String) As DataSet
        query = "select id, fileName, fileExt, google_url, upload_date, upload_by_employee, fileDate"
        query += " from tb_clientes_archivos where active = 1 "
        query += " and cliente_id = '" + id_user + "'"
        query += " and cast(convert(varchar, fileDate, 101) as date) >= cast(convert(varchar, '" + fromDate + "', 101) as date)"
        query += " and cast(convert(varchar, fileDate, 101) as date) <= cast(convert(varchar, '" + toDate + "', 101) as date)"
        query += " order by fileDate desc"
        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function getBase64data(id_record As String) As DataSet
        query = "select a.fileName, b.base64data  "
        query += " from [tb_clientes_archivos] a"
        query += " inner join [tb_clientes_archivos_base64] b on a.id = b.id_archivo"
        query += " where a.active = 1 and a.id = " + id_record
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub borrarArchivo(id_record As String)
        query = "update tb_clientes_archivos set active = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub subirArchivoBase64(newID As String, base64String As String)
        query = "insert into [tb_clientes_archivos_base64] (id_archivo,base64data) values ("
        query += "'" + newID + "','" + base64String + "')"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getFielPath(id_user As String) As DataSet
        query = "SELECT rfc, keyFile, cerFile FROM tb_clientes WHERE id = '" + id_user + "' and active=1"

        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Shared Function GetHash(theInput As String) As String
        Using hasher As MD5 = MD5.Create()    ' create hash object
            ' Convert to byte array and get hash
            Dim dbytes As Byte() =
                 hasher.ComputeHash(Encoding.UTF8.GetBytes(theInput))
            ' sb to create string from bytes
            Dim sBuilder As New StringBuilder()
            ' convert byte data to hex string
            For n As Integer = 0 To dbytes.Length - 1
                sBuilder.Append(dbytes(n).ToString("X2"))
            Next n

            Return sBuilder.ToString()
        End Using
    End Function

    'Cliente perfil

    Public Sub subirImagenPerfil(userName As String, ruta As String)

        query = "update  tb_clientes set "
        query += "img = '" + ruta + "'"
        query += "where rfc= '" + userName + "' and active=1"
        db.ExecuteNonQuery(query)

    End Sub

    Public Function actualizarContrasenaCliente(usuario As String, password As String) As DataSet

        Dim encriptacion As String = GetHash(password)

        query = "update tb_clientes set"
        query += " password = '" + encriptacion + "'"
        query += " where rfc = '" + usuario + "'"
        query += " select * from tb_clientes"
        query += " where rfc = '" + usuario + "' and active=1"
        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function getClienteBelvoBankLinks(userName As String) As DataSet
        query = "select l.* from tb_belvo_links l inner join tb_clientes c on l.id_cliente = c.id"
        query += " where l.active = 1 and c.active = 1 and c.rfc = '" + userName + "' and institution not like '%fiscal%' order by l.institution"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub saveClienteLink(userName As String, link As String, institution As String)
        query = "insert into tb_belvo_links (id_cliente,id_link,institution,external_id,created_at,active)"
        query += "select top 1 id,'" + link + "','" + institution + "','" + userName + "'"
        query += ",getdate(),1 from tb_clientes where active = 1 and rfc = '" + userName + "'"
        db.ExecuteNonQuery(query)
    End Sub



#End Region

#Region "NOTICIAS"

    Public Function crearNoticia(titulo As String, descripcion As String, parrafo1 As String, paginaweb As String, cliente As String, prospecto As String, codigoArchivo As String) As String

        query = "insert into tb_noticia (titulo,descripcion,parrafo1,publicar_web,enviar_cliente,enviar_prospecto,active,fecha_creacion,codigoArchivo) values ("
        query += "'" + Replace(titulo, "'", "") + "'"
        query += ",upper('" + Replace(descripcion, "'", "") + "')"
        query += ",'" + parrafo1 + "'"
        query += ",'" + paginaweb + "'"
        query += ",'" + cliente + "'"
        query += ",'" + prospecto + "'"
        query += ",1,getdate()"
        query += ",'" + codigoArchivo + "'"
        query += ")"
        db.ExecuteNonQuery(query)

        Return db.Inserted_ID

    End Function

    Public Sub subirArchivoNoticia(id As String, ruta As String, tipo As String)

        'If (tipo = "principal") Then
        '    query = "update  noticia set "
        '    query += "img_principal = '" + ruta + "'"
        '    query += "where id= '" + id + "'"
        '    db.ExecuteNonQuery(query)
        'End If

        If (tipo = "0") Then
            query = "update  tb_noticia set "
            query += "img_1 = '" + ruta + "'"
            query += "where id= '" + id + "'"
            db.ExecuteNonQuery(query)
        End If


        If (tipo = "1") Then
            query = "update  tb_noticia set "
            query += "img_2 = '" + ruta + "'"
            query += "where id= '" + id + "'"
            db.ExecuteNonQuery(query)
        End If

        If (tipo = "2") Then
            query = "update  tb_noticia set "
            query += "portada = '" + ruta + "'"
            query += "where id= '" + id + "'"
            db.ExecuteNonQuery(query)
        End If



    End Sub

    Public Function getNoticiaDataByID(id As String) As DataSet
        query = "select * from tb_noticia where id = " + id
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarListaDeNoticias() As DataSet
        query = "select id,titulo , Descripcion,  convert(varchar, fecha_creacion, 0) as [Creacion] from tb_noticia where active=1 order by [fecha_creacion] desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarListaDeNoticiasDefault() As DataSet
        query = "select id,titulo , Descripcion,codigoArchivo, convert(varchar, fecha_creacion, 0) as [Creacion],portada from tb_noticia where active=1 and publicar_web=1 order by [fecha_creacion] desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getNoticiaGeralInfo(id As String) As DataSet
        query = " select"
        query += " titulo"
        query += " ,descripcion"
        query += " ,img_principal"
        query += " ,opcion"
        query += " ,parrafo1"
        query += " ,parrafo2"
        query += " ,parrafo3"
        query += " ,parrafo4"
        query += " ,img_1"
        query += " ,img_2"
        query += " ,publicar_web"
        query += " ,enviar_cliente"
        query += " ,enviar_prospecto"
        query += " ,codigoArchivo"
        query += " ,convert(varchar, fecha_creacion, 0) as [Creacion]"
        query += " from tb_noticia where id = " + id
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarNotificacion(id As String, ByVal userName As String)

        query = "update tb_noticia set active = 0 where id= " + id
        db.ExecuteNonQuery(query)
        salvarLog(userName, "Se desactivo la notificación: " + id)

    End Sub

#End Region

#Region "XML"

    'Deshabilitado
    Public Sub agregarXML(total As String, fecha As String, UUID As String, Emisor_Nombre As String, Receptor_Nombre As String, totalRetenidos As String, totalTraladados As String, Subtotal As String, estatus As String, iva16 As String, iva8 As String, retISR As String, retIVA As String, tipo_comprobante As String, descuento As String)

        query = " Declare @count int"
        query += " Select @count = count(*) from [tb_clientes_xml] where uuid='" + UUID + "' and active=1"

        query += " If @count > 0 begin"

        query += "  update tb_clientes_xml set "
        query += "      uuid = '" + UUID + "'"
        query += "      ,fecha = '" + fecha + "'"
        query += "      ,emisor = '" + Emisor_Nombre + "'"
        query += "      ,receptor = '" + Receptor_Nombre + "'"
        query += "      ,totaltrasladados = '" + totalTraladados + "'"
        query += "      ,totalretenidos = '" + totalRetenidos + "'"
        query += "      ,subtotal = '" + Subtotal + "'"
        query += "      ,total = '" + total + "'"
        query += "      ,estatus = '" + estatus + "'"
        query += "      ,active = 1,fechacaptura = getdate()"
        query += "      ,iva16 = '" + iva16 + "'"
        query += "      ,iva8 = '" + iva8 + "'"
        query += "      ,retISR = '" + retISR + "'"
        query += "      ,retIVA = '" + retIVA + "'"
        query += "      ,tipoComprobante = '" + tipo_comprobante + "'"
        query += "      ,descuento = '" + descuento + "'"
        query += "      where uuid='" + UUID + "' and active=1"

        query += " End"

        query += " If @count = 0 begin"

        query += "  insert into tb_clientes_xml (uuid,fecha,emisor,receptor,totaltrasladados,totalretenidos,subtotal,total,estatus,active,fechacaptura, iva16, iva8, retISR, retIVA,tipoComprobante,descuento) values ("
        query += "      '" + UUID + "'"
        query += "      ,'" + fecha + "'"
        query += "      ,'" + Emisor_Nombre + "'"
        query += "      ,'" + Receptor_Nombre + "'"
        query += "      ,'" + totalTraladados + "'"
        query += "      ,'" + totalRetenidos + "'"
        query += "      ,'" + Subtotal + "'"
        query += "      ,'" + total + "'"
        query += "      ,'" + estatus + "'"
        query += "      ,1,getdate()"
        query += "      ,'" + iva16 + "'"
        query += "      ,'" + iva8 + "'"
        query += "      ,'" + retISR + "'"
        query += "      ,'" + retIVA + "'"
        query += "      ,'" + tipo_comprobante + "'"
        query += "      ,'" + descuento + "'"
        query += "  )"

        query += " End"



        db.ExecuteNonQuery(query)

    End Sub
    'Deshabilitado
    Public Sub agregarXML_Nomina(total As String, fecha As String, UUID As String, Receptor_Nombre As String, estatus As String, tipo_comprobante As String)

        query = " Declare @count int"
        query += " Select @count = count(*) from [tb_clientes_xml] where uuid='" + UUID + "' and active=1"

        'query += "If @count > 0 begin"
        'query += "Select Case'hola'"
        'query += "End"

        query += " If @count > 0 begin"

        query += "  update tb_clientes_xml set "
        query += "      uuid = '" + UUID + "'"
        query += "      ,fecha = '" + fecha + "'"
        query += "      ,emisor = ''"
        query += "      ,receptor = '" + Receptor_Nombre + "'"
        query += "      ,totaltrasladados = ''"
        query += "      ,totalretenidos = ''"
        query += "      ,subtotal = ''"
        query += "      ,total = '" + total + "'"
        query += "      ,estatus = '" + estatus + "'"
        query += "      ,active = 1,fechacaptura = getdate()"
        query += "      ,iva16 = ''"
        query += "      ,iva8 = ''"
        query += "      ,retISR = ''"
        query += "      ,retIVA = ''"
        query += "      ,tipoComprobante = '" + tipo_comprobante + "'"
        query += "      where uuid='" + UUID + "' and active=1"

        query += " End"

        query += " If @count = 0 begin"

        query += "  insert tb_into tb_clientes_xml (uuid,fecha,receptor,total,estatus,active,fechacaptura, tipoComprobante) values ("
        query += "      '" + UUID + "'"
        query += "      ,'" + fecha + "'"
        query += "      ,'" + Receptor_Nombre + "'"
        query += "      ,'" + total + "'"
        query += "      ,'" + estatus + "'"
        query += "      ,1,getdate()"
        query += "      ,'" + tipo_comprobante + "'"
        query += "  )"

        query += " End"

        db.ExecuteNonQuery(query)

    End Sub
    'Deshabilitado
    Public Function cargarReporteXML(id_user As String, periodo As String) As DataSet


        Dim vectorconsulta() As String
        vectorconsulta = periodo.Split("-")

        Dim mes, anio As String
        mes = vectorconsulta(0)
        anio = vectorconsulta(1)

        query = " Select "
        query += " Month(fact.fecha) As Mes"
        query += " ,year(fact.fecha) as [Año]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladadoIVA)) as [iva]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoISR)) as [retISR]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoIVA)) as [retIVA]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladado)) as [Trasladados]"
        query += " ,CONVERT(decimal(18,2),sum(fact.totalretenidos)) as [Retenidos]"
        query += " ,CONVERT(decimal(18,2),sum(fact.subtotal))  as [Subtotal]"
        query += " ,CONVERT(decimal(18,2),sum(fact.total)) as [Total]"
        query += " ,fact.Movimiento as Clasificacion"
        query += " From tb_clientes c"
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " where  c.id= " + id_user
        query += " and month(fact.fecha) =  " + mes
        query += " and year(fact.fecha) =  " + anio
        query += " and fact.[Status]='VIGENTE'"
        query += " Group by "
        query += " Month(fact.fecha)"
        query += " ,year(fact.fecha) "
        query += " ,fact.Movimiento "  'VERIFICAR


        query += " Select "
        query += " Month(fact.fecha) As Mes"
        query += " ,year(fact.fecha) as [Año]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladadoIVA)) as [iva]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoISR)) as [retISR]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoIVA)) as [retIVA]"
        query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladado)) as [Trasladados]"
        query += " ,CONVERT(decimal(18,2),sum(fact.totalretenidos)) as [Retenidos]"
        query += " ,CONVERT(decimal(18,2),sum(fact.subtotal))  as [Subtotal]"
        query += " ,CONVERT(decimal(18,2),sum(fact.total)) as [Total]"
        query += " ,fact.Movimiento as Clasificacion"
        query += " From tb_clientes c"
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " where fact.TipoComprobante in ('Ingreso','Nomina')"
        query += " and c.id= " + id_user
        query += " and month(fact.fecha) =  " + mes
        query += " and year(fact.fecha) =  " + anio
        query += " and fact.[Status]='VIGENTE'"
        query += " Group by "
        query += " Month(fact.fecha)"
        query += " ,year(fact.fecha)"
        query += " ,fact.Movimiento "  'VERIFICAR


        query += " Select "
        query += " fact.uuid"
        query += " ,fact.fecha"
        query += " ,fact.RFC_emisor as emisor"
        query += " ,fact.RFC_receptor as receptor"
        query += " ,CONVERT(decimal(18,2),fact.TotalTrasladadoIVAOcho) as iva8"
        query += " ,CONVERT(decimal(18,2),fact.TotalTrasladadoIVADieciseis) as iva16"
        query += " ,CONVERT(decimal(18,2),fact.TotalTrasladado) as totaltrasladados"
        query += " ,CONVERT(decimal(18,2),fact.TotalRetenidoISR) as retISR"
        query += " ,CONVERT(decimal(18,2),fact.TotalRetenidoIVA) as retIVA"
        query += " ,CONVERT(decimal(18,2),fact.totalretenidos) as totalretenidos"
        query += " ,CONVERT(decimal(18,2),fact.subtotal) as subtotal"
        query += " ,CONVERT(decimal(18,2),fact.total) as total"
        query += " ,fact.Moneda"
        query += " ,CONVERT(decimal(18,2),fact.descuento) as Descuento"
        query += " ,fact.Movimiento as Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante]"
        query += " From tb_clientes c"
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " where  c.id= " + id_user
        query += " and month(fact.fecha) =  " + mes
        query += " and year(fact.fecha) =  " + anio
        query += " and fact.[Status]='VIGENTE'"

        query += " Union all"

        query += " Select "
        query += " fact.uuid"
        query += " ,fact.fecha"
        query += " ,fact.RFC_emisor as emisor"
        query += " ,fact.RFC_receptor as receptor"
        query += " ,CONVERT(decimal(18,2),fact.TotalTrasladadoIVAOcho) as iva8"
        query += " ,CONVERT(decimal(18,2),fact.TotalTrasladadoIVADieciseis) as iva16"
        query += " ,CONVERT(decimal(18,2),fact.TotalTrasladado) as totaltrasladados"
        query += " ,CONVERT(decimal(18,2),fact.TotalRetenidoISR) as retISR"
        query += " ,CONVERT(decimal(18,2),fact.TotalRetenidoIVA) as retIVA"
        query += " ,CONVERT(decimal(18,2),fact.totalretenidos) as totalretenidos"
        query += " ,CONVERT(decimal(18,2),fact.subtotal) as subtotal"
        query += " ,CONVERT(decimal(18,2),fact.total) as total"
        query += " ,fact.Moneda"
        query += " ,CONVERT(decimal(18,2),fact.descuento) as Descuento"
        query += " ,fact.Movimiento as Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante]"
        query += " From tb_clientes c"
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " where fact.TipoComprobante in ('Ingreso','Nomina')"
        query += " and c.id= " + id_user
        query += " and month(fact.fecha) =  " + mes
        query += " and year(fact.fecha) =  " + anio
        query += " and fact.[Status]='VIGENTE'"
        query += " Select  CONVERT(decimal(18,2),ingreso) as ingreso from tb_clientes_xml_ingreso where id_cliente= " + id_user + "  And mes= " + mes + "  And anio= " + anio

        db.ExecuteQuery(query)
        Return db.dataSet
    End Function
    'Deshabilitado
    Public Function guardarXMLIngreso(id_user As String, periodo As String, ingreso As String) As DataSet


        Dim vectorconsulta() As String
        vectorconsulta = periodo.Split("-")

        Dim mes, anio As String
        mes = vectorconsulta(0)
        anio = vectorconsulta(1)

        query = "delete from tb_clientes_xml_ingreso where id_cliente=" + id_user + " and mes=" + mes + " and anio=" + anio
        query += "  insert into tb_clientes_xml_ingreso (id_cliente,mes,anio,ingreso) values (" + id_user + "," + mes + "," + anio + "," + ingreso + ")"

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function SelectXML(id_user As String) As DataSet

        query = "Select  distinct"
        query += " Month(fact.fecha) As mes"
        query += " ,year(fact.fecha) as [año]"
        query += " From tb_clientes c"
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " where c.id =  " + id_user
        query += " And fact.[Status]='VIGENTE'"
        query += " order by "
        query += " Year(fact.fecha),month(fact.fecha)"

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function cargarReporteXML_cliente(userName As String, periodo As String) As DataSet

        ' Separar periodo en mes y año
        Dim vectorconsulta() As String = periodo.Split("-")
        Dim mes As String = vectorconsulta(0)
        Dim anio As String = vectorconsulta(1)

        Dim query As String = ""

        ' 1) Tabla temporal 
        query += "IF OBJECT_ID('tempdb..#CFDI') IS NOT NULL DROP TABLE #CFDI; "
        query += "SELECT "
        query += "    fact.uuid,"
        query += "    CAST(fact.fecha AS datetime) AS fecha_local,"
        query += "    fact.RFC_emisor,"
        query += "    fact.RFC_receptor,"
        query += "    CONVERT(decimal(18,2),fact.TotalTrasladadoIVAOcho) AS iva8,"
        query += "    CONVERT(decimal(18,2),fact.TotalTrasladadoIVADieciseis) AS iva16,"
        query += "    CONVERT(decimal(18,2),fact.TotalTrasladado) AS totaltrasladados,"
        query += "    CONVERT(decimal(18,2),fact.TotalRetenidoISR) AS retISR,"
        query += "    CONVERT(decimal(18,2),fact.TotalRetenidoIVA) AS retIVA,"
        query += "    CONVERT(decimal(18,2),fact.totalretenidos) AS totalretenidos,"
        query += "    CONVERT(decimal(18,2),fact.subtotal) AS subtotal,"
        query += "    CONVERT(decimal(18,2),fact.total) AS total,"
        query += "    fact.Moneda,"
        query += "    CONVERT(decimal(18,2),fact.descuento) AS Descuento,"
        query += "    fact.Movimiento,"
        query += "    fact.TipoComprobante,"
        query += "    c.rfc"
        query += " INTO #CFDI"
        query += " FROM tb_clientes c"
        query += " INNER JOIN facturalo_cfdis fact ON fact.rfc_cliente = c.rfc"
        query += " WHERE fact.[Status] = 'VIGENTE' AND c.rfc = '" & userName & "';"

        ' 2) Totales EGRESO
        query += " SELECT "
        query += "    MONTH(fecha_local) AS Mes,"
        query += "    YEAR(fecha_local) AS [Año],"
        query += "    CONVERT(decimal(18,2),SUM(iva8)) AS iva8,"
        query += "    CONVERT(decimal(18,2),SUM(iva16)) AS iva16,"
        query += "    CONVERT(decimal(18,2),SUM(iva8 + iva16)) AS iva,"
        query += "    CONVERT(decimal(18,2),SUM(totaltrasladados)) AS TotalTrasladados,"
        query += "    CONVERT(decimal(18,2),SUM(retISR)) AS retISR,"
        query += "    CONVERT(decimal(18,2),SUM(retIVA)) AS retIVA,"
        query += "    CONVERT(decimal(18,2),SUM(totalretenidos)) AS TotalRetenidos,"
        query += "    CONVERT(decimal(18,2),SUM(subtotal)) AS Subtotal,"
        query += "    CONVERT(decimal(18,2),SUM(total)) AS Total,"
        query += "    Movimiento AS Clasificacion"
        query += " FROM #CFDI"
        query += " WHERE MONTH(fecha_local) = " & mes
        query += "   AND YEAR(fecha_local) = " & anio
        query += "   AND Movimiento = 'Egreso'"
        query += " GROUP BY MONTH(fecha_local), YEAR(fecha_local), Movimiento;"

        ' 3) Totales INGRESO 
        query += " SELECT "
        query += "    MONTH(fecha_local) AS Mes,"
        query += "    YEAR(fecha_local) AS [Año],"
        query += "    CONVERT(decimal(18,2),SUM(iva8)) AS iva8,"
        query += "    CONVERT(decimal(18,2),SUM(iva16)) AS iva16,"
        query += "    CONVERT(decimal(18,2),SUM(iva8 + iva16)) AS iva,"
        query += "    CONVERT(decimal(18,2),SUM(totaltrasladados)) AS TotalTrasladados,"
        query += "    CONVERT(decimal(18,2),SUM(retISR)) AS retISR,"
        query += "    CONVERT(decimal(18,2),SUM(retIVA)) AS retIVA,"
        query += "    CONVERT(decimal(18,2),SUM(totalretenidos)) AS TotalRetenidos,"
        query += "    CONVERT(decimal(18,2),SUM(subtotal)) AS Subtotal,"
        query += "    CONVERT(decimal(18,2),SUM(total)) AS Total,"
        query += "    Movimiento AS Clasificacion"
        query += " FROM #CFDI"
        query += " WHERE MONTH(fecha_local) = " & mes
        query += "   AND YEAR(fecha_local) = " & anio
        query += "   AND Movimiento = 'Ingreso'"
        query += " GROUP BY MONTH(fecha_local), YEAR(fecha_local), Movimiento;"

        ' 4) CFDIs detallados
        query += " SELECT "
        query += "    uuid,"
        query += "    fecha_local AS fecha,"
        query += "    RFC_emisor AS emisor,"
        query += "    RFC_receptor AS receptor,"
        query += "    iva8,"
        query += "    iva16,"
        query += "    totaltrasladados,"
        query += "    retISR,"
        query += "    retIVA,"
        query += "    totalretenidos,"
        query += "    subtotal,"
        query += "    total,"
        query += "    Moneda,"
        query += "    Descuento,"
        query += "    Movimiento AS Clasificacion,"
        query += "    TipoComprobante AS [Tipo de comprobante]"
        query += " FROM #CFDI"
        query += " WHERE MONTH(fecha_local) = " & mes
        query += "   AND YEAR(fecha_local) = " & anio
        query += " ORDER BY fecha_local ASC;"

        ' 5) Ingresos manuales 'No implementado
        query += " SELECT "
        query += "    CONVERT(decimal(18,2),i.ingreso) AS ingreso"
        query += " FROM tb_clientes_xml_ingreso i"
        query += " INNER JOIN tb_clientes c ON c.id = i.id_cliente"
        query += " WHERE c.rfc = '" & userName & "'"
        query += "   AND i.mes = " & mes
        query += "   AND i.anio = " & anio & ";"

        ' Ejecutar consulta
        db.ExecuteQuery(query)
        Return db.dataSet

    End Function


    'Public Function cargarReporteXML_cliente(userName As String, periodo As String) As DataSet

    '    ' Separar periodo en mes y año
    '    Dim vectorconsulta() As String = periodo.Split("-")
    '    Dim mes As String = vectorconsulta(0)
    '    Dim anio As String = vectorconsulta(1)

    '    Dim query As String = ""

    '    ' 1) Creamos tabla temporal con fechas convertidas a hora local
    '    query += "IF OBJECT_ID('tempdb..#CFDI') IS NOT NULL DROP TABLE #CFDI; "
    '    query += "SELECT "
    '    query += "    fact.uuid,"
    '    query += "    CAST(fact.fecha AT TIME ZONE 'UTC' AT TIME ZONE 'Mountain Standard Time' AS datetime) AS fecha_local,"
    '    query += "    fact.RFC_emisor,"
    '    query += "    fact.RFC_receptor,"
    '    query += "    CONVERT(decimal(18,2),fact.TotalTrasladadoIVAOcho) AS iva8,"
    '    query += "    CONVERT(decimal(18,2),fact.TotalTrasladadoIVADieciseis) AS iva16,"
    '    query += "    CONVERT(decimal(18,2),fact.TotalTrasladado) AS totaltrasladados,"
    '    query += "    CONVERT(decimal(18,2),fact.TotalRetenidoISR) AS retISR,"
    '    query += "    CONVERT(decimal(18,2),fact.TotalRetenidoIVA) AS retIVA,"
    '    query += "    CONVERT(decimal(18,2),fact.totalretenidos) AS totalretenidos,"
    '    query += "    CONVERT(decimal(18,2),fact.subtotal) AS subtotal,"
    '    query += "    CONVERT(decimal(18,2),fact.total) AS total,"
    '    query += "    fact.Moneda,"
    '    query += "    CONVERT(decimal(18,2),fact.descuento) AS Descuento,"
    '    query += "    fact.Movimiento,"
    '    query += "    fact.TipoComprobante,"
    '    query += "    c.rfc"
    '    query += " INTO #CFDI"
    '    query += " FROM tb_clientes c"
    '    query += " INNER JOIN facturalo_cfdis fact ON fact.rfc_cliente = c.rfc"
    '    query += " WHERE fact.[Status] = 'VIGENTE' AND c.rfc = '" & userName & "';"

    '    ' 2) Totales EGRESO
    '    query += " SELECT "
    '    query += "    MONTH(fecha_local) AS Mes,"
    '    query += "    YEAR(fecha_local) AS [Año],"
    '    query += "    CONVERT(decimal(18,2),SUM(totaltrasladados - iva8 - iva16)) AS iva,"
    '    query += "    CONVERT(decimal(18,2),SUM(retISR)) AS retISR,"
    '    query += "    CONVERT(decimal(18,2),SUM(retIVA)) AS retIVA,"
    '    query += "    CONVERT(decimal(18,2),SUM(totaltrasladados)) AS Trasladados,"
    '    query += "    CONVERT(decimal(18,2),SUM(totalretenidos)) AS Retenidos,"
    '    query += "    CONVERT(decimal(18,2),SUM(subtotal)) AS Subtotal,"
    '    query += "    CONVERT(decimal(18,2),SUM(total)) AS Total,"
    '    query += "    Movimiento AS Clasificacion"
    '    query += " FROM #CFDI"
    '    query += " WHERE MONTH(fecha_local) = " & mes
    '    query += "   AND YEAR(fecha_local) = " & anio
    '    query += "   AND Movimiento = 'Egreso'"
    '    query += " GROUP BY MONTH(fecha_local), YEAR(fecha_local), Movimiento;"

    '    ' 3) Totales INGRESO
    '    query += " SELECT "
    '    query += "    MONTH(fecha_local) AS Mes,"
    '    query += "    YEAR(fecha_local) AS [Año],"
    '    query += "    CONVERT(decimal(18,2),SUM(totaltrasladados - iva8 - iva16)) AS iva,"
    '    query += "    CONVERT(decimal(18,2),SUM(retISR)) AS retISR,"
    '    query += "    CONVERT(decimal(18,2),SUM(retIVA)) AS retIVA,"
    '    query += "    CONVERT(decimal(18,2),SUM(totaltrasladados)) AS Trasladados,"
    '    query += "    CONVERT(decimal(18,2),SUM(totalretenidos)) AS Retenidos,"
    '    query += "    CONVERT(decimal(18,2),SUM(subtotal)) AS Subtotal,"
    '    query += "    CONVERT(decimal(18,2),SUM(total)) AS Total,"
    '    query += "    Movimiento AS Clasificacion"
    '    query += " FROM #CFDI"
    '    query += " WHERE MONTH(fecha_local) = " & mes
    '    query += "   AND YEAR(fecha_local) = " & anio
    '    query += "   AND Movimiento = 'Ingreso'"
    '    query += " GROUP BY MONTH(fecha_local), YEAR(fecha_local), Movimiento;"

    '    ' 4) CFDIs detallados
    '    query += " SELECT "
    '    query += "    uuid,"
    '    query += "    fecha_local AS fecha,"
    '    query += "    RFC_emisor AS emisor,"
    '    query += "    RFC_receptor AS receptor,"
    '    query += "    iva8,"
    '    query += "    iva16,"
    '    query += "    totaltrasladados,"
    '    query += "    retISR,"
    '    query += "    retIVA,"
    '    query += "    totalretenidos,"
    '    query += "    subtotal,"
    '    query += "    total,"
    '    query += "    Moneda,"
    '    query += "    Descuento,"
    '    query += "    Movimiento AS Clasificacion,"
    '    query += "    TipoComprobante AS [Tipo de comprobante]"
    '    query += " FROM #CFDI"
    '    query += " WHERE MONTH(fecha_local) = " & mes
    '    query += "   AND YEAR(fecha_local) = " & anio
    '    query += " ORDER BY fecha_local ASC;"

    '    ' 5) Ingresos manuales
    '    query += " SELECT "
    '    query += "    CONVERT(decimal(18,2),i.ingreso) AS ingreso"
    '    query += " FROM tb_clientes_xml_ingreso i"
    '    query += " INNER JOIN tb_clientes c ON c.id = i.id_cliente"
    '    query += " WHERE c.rfc = '" & userName & "'"
    '    query += "   AND i.mes = " & mes
    '    query += "   AND i.anio = " & anio & ";"

    '    ' Ejecutar consulta
    '    db.ExecuteQuery(query)
    '    Return db.dataSet

    'End Function



    'Public Function cargarReporteXML_cliente(userName As String, periodo As String) As DataSet


    '    Dim vectorconsulta() As String
    '    vectorconsulta = periodo.Split("-")

    '    Dim mes, anio As String
    '    mes = vectorconsulta(0)
    '    anio = vectorconsulta(1)

    '    'Totales Ingreso
    '    query = " Select "
    '    query += " Month(fact.fecha) As Mes"
    '    query += " ,year(fact.fecha) as [Año]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladadoIVA)) as [iva]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoISR)) as [retISR]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoIVA)) as [retIVA]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladado)) as [Trasladados]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.totalretenidos)) as [Retenidos]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.subtotal))  as [Subtotal]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.total)) as [Total]"
    '    query += " ,fact.Movimiento as Clasificacion"
    '    query += " From tb_clientes c"
    '    query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
    '    query += " where  c.rfc= '" + userName + "'"
    '    query += " and month(fact.fecha) =  " + mes
    '    query += " and year(fact.fecha) =  " + anio
    '    query += " and fact.[Status]='VIGENTE'"
    '    query += "and fact.Movimiento = 'Egreso'"
    '    query += " Group by "
    '    query += " Month(fact.fecha)"
    '    query += " ,year(fact.fecha) "
    '    query += " ,fact.Movimiento "

    '    'Totales Egreso
    '    query += " Select "
    '    query += " Month(fact.fecha) As Mes"
    '    query += " ,year(fact.fecha) as [Año]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladadoIVA)) as [iva]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoISR)) as [retISR]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalRetenidoIVA)) as [retIVA]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.TotalTrasladado)) as [Trasladados]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.totalretenidos)) as [Retenidos]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.subtotal))  as [Subtotal]"
    '    query += " ,CONVERT(decimal(18,2),sum(fact.total)) as [Total]"
    '    query += " ,fact.Movimiento as Clasificacion"
    '    query += " From tb_clientes c"
    '    query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
    '    query += " where  c.rfc= '" + userName + "'"
    '    query += " and month(fact.fecha) =  " + mes
    '    query += " and year(fact.fecha) =  " + anio
    '    query += " and fact.[Status]='VIGENTE'"
    '    query += "and fact.Movimiento = 'Ingreso'"
    '    query += " Group by "
    '    query += " Month(fact.fecha)"
    '    query += " ,year(fact.fecha)"
    '    query += " ,fact.Movimiento "

    '    ' CFDIs 
    '    query += " Select "
    '    query += " fact.uuid"
    '    query += " ,fact.fecha"
    '    query += " ,fact.RFC_emisor as emisor"
    '    query += " ,fact.RFC_receptor as receptor"
    '    query += " ,CONVERT(decimal(18,2),fact.TotalTrasladadoIVAOcho) as iva8"
    '    query += " ,CONVERT(decimal(18,2),fact.TotalTrasladadoIVADieciseis) as iva16"
    '    query += " ,CONVERT(decimal(18,2),fact.TotalTrasladado) as totaltrasladados"
    '    query += " ,CONVERT(decimal(18,2),fact.TotalRetenidoISR) as retISR"
    '    query += " ,CONVERT(decimal(18,2),fact.TotalRetenidoIVA) as retIVA"
    '    query += " ,CONVERT(decimal(18,2),fact.totalretenidos) as totalretenidos"
    '    query += " ,CONVERT(decimal(18,2),fact.subtotal) as subtotal"
    '    query += " ,CONVERT(decimal(18,2),fact.total) as total"
    '    query += " ,fact.Moneda"
    '    query += " ,CONVERT(decimal(18,2),fact.descuento) as Descuento"
    '    query += " ,fact.Movimiento as Clasificacion"
    '    query += " ,fact.TipoComprobante as [Tipo de comprobante]"
    '    query += " From tb_clientes c"
    '    query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
    '    query += " where  c.rfc= '" + userName + "'"
    '    query += " and month(fact.fecha) =  " + mes
    '    query += " and year(fact.fecha) =  " + anio
    '    query += " and fact.[Status]='VIGENTE'"

    '    'INGRESO MANUAL
    '    query += " Select  CONVERT(decimal(18,2),i.ingreso) as ingreso from tb_clientes_xml_ingreso i"
    '    query += " inner Join tb_clientes c on  c.id = i.id_cliente "
    '    query += " where c.rfc = '" + userName + "'  and i.mes= " + mes + "  and i.anio= " + anio


    '    db.ExecuteQuery(query)
    '    Return db.dataSet
    'End Function


    Public Function SelectXML_cliente(userName As String) As DataSet

        query = "Select  distinct"
        query += " Month(fact.fecha) As mes"
        query += " ,year(fact.fecha) as [año]"
        query += " From tb_clientes c"
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " where c.rfc =  '" + userName + "'"
        query += " And  fact.[Status]='VIGENTE'"
        query += " order by "
        query += " Year(fact.fecha),month(fact.fecha)"


        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function cargarReporteXMLIngreso_cliente(username As String, periodo As String, ingreso As String) As DataSet

        Dim vectorconsulta() As String
        vectorconsulta = periodo.Split("-")

        Dim mes, anio As String
        mes = vectorconsulta(0)
        anio = vectorconsulta(1)

        query = " declare @id_usuario int select @id_usuario = id from [tb_clientes] where rfc='" + username + "' and active=1"
        query += " delete from tb_clientes_xml_ingreso where id_cliente=@id_usuario and mes=" + mes + " and anio=" + anio
        query += "  insert into tb_clientes_xml_ingreso (id_cliente,mes,anio,ingreso) values (@id_usuario," + mes + "," + anio + "," + ingreso + ")"

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function generarCuadro(rfc As String, inicio As String, fin As String, isChecked_PUE As String) As DataSet

        'Debug.WriteLine("Parámetros recibidos -> RFC: " & rfc & ", Inicio: " & inicio & ", Fin: " & fin & " isChecked_PUE: " & isChecked_PUE)

        Dim isPUE As Boolean = Convert.ToBoolean(isChecked_PUE)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        ' --- Construcción dinámica del query ---
        Dim query As New Text.StringBuilder()

        ' Crear #CFDI
        query.AppendLine("IF OBJECT_ID('tempdb..#CFDI') IS NOT NULL DROP TABLE #CFDI;")
        query.AppendLine("SELECT")
        query.AppendLine("    fact.uuid,")
        query.AppendLine("    CAST(fact.fecha AS datetime) AS fecha_local,")
        query.AppendLine("    fact.RFC_emisor,")
        query.AppendLine("    fact.RegimenFiscal,")
        query.AppendLine("    fact.RFC_receptor,")
        query.AppendLine("    fact.RegimenFiscalReceptor,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.TotalTrasladadoIVAOcho) AS iva8,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.TotalTrasladadoIVADieciseis) AS iva16,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.TotalTrasladado) AS totaltrasladados,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.TotalRetenidoISR) AS retISR,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.TotalRetenidoIVA) AS retIVA,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.totalretenidos) AS totalretenidos,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.subtotal) AS subtotal,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.total) AS total,")
        query.AppendLine("    fact.Moneda,")
        query.AppendLine("    CONVERT(decimal(18,2),fact.descuento) AS Descuento,")
        query.AppendLine("    fact.Movimiento,")
        query.AppendLine("    fact.TipoComprobante,")
        query.AppendLine("    fact.TipoPago,")
        query.AppendLine("    fact.MetodoPago,")
        query.AppendLine("    fact.UsoCFDI,")
        query.AppendLine("    c.rfc")
        query.AppendLine("INTO #CFDI")
        query.AppendLine("FROM tb_clientes c")
        query.AppendLine("INNER JOIN facturalo_cfdis fact ON fact.rfc_cliente = c.rfc")
        query.AppendLine("WHERE fact.[Status] = 'VIGENTE'")
        query.AppendLine("  AND c.rfc = '" & rfc & "'")

        ' --- Agregar filtro por MetodoPago si es PUE ---
        If isPUE Then
            query.AppendLine("  AND fact.MetodoPago = 'PUE'")
        End If

        ' --- Selección final ---
        query.AppendLine("SELECT")
        query.AppendLine("    uuid,")
        query.AppendLine("    fecha_local AS fecha,")
        query.AppendLine("    RFC_emisor AS emisor,")
        query.AppendLine("    RegimenFiscal AS regimenFiscalEmisor,")
        query.AppendLine("    RFC_receptor AS receptor,")
        query.AppendLine("    RegimenFiscalReceptor AS regimenFiscalReceptor,")
        query.AppendLine("    iva8,")
        query.AppendLine("    iva16,")
        query.AppendLine("    totaltrasladados,")
        query.AppendLine("    retISR,")
        query.AppendLine("    retIVA,")
        query.AppendLine("    totalretenidos,")
        query.AppendLine("    subtotal,")
        query.AppendLine("    total,")
        query.AppendLine("    Moneda,")
        query.AppendLine("    Movimiento AS Clasificacion,")
        query.AppendLine("    Descuento,")
        query.AppendLine("    TipoComprobante AS [Tipo de comprobante],")
        query.AppendLine("    TipoPago,")
        query.AppendLine("    MetodoPago,")
        query.AppendLine("    UsoCFDI")
        query.AppendLine("FROM #CFDI")
        query.AppendLine("WHERE fecha_local >= '" & fromDateSql & "' AND fecha_local <= '" & toDateSql & "'")
        query.AppendLine("ORDER BY fecha_local ASC;")

        Try
            db.ExecuteQuery(query.ToString())
            Debug.WriteLine("Consulta ejecutada correctamente. Tablas devueltas: " & db.dataSet.Tables.Count)

            'If db.dataSet.Tables.Count > 0 AndAlso db.dataSet.Tables(0).Rows.Count > 0 Then
            '    Debug.WriteLine("Filas devueltas: " & db.dataSet.Tables(0).Rows.Count)
            '    For i As Integer = 0 To db.dataSet.Tables(0).Rows.Count - 1
            '        Dim valores As New List(Of String)
            '        For j As Integer = 0 To db.dataSet.Tables(0).Columns.Count - 1
            '            valores.Add(db.dataSet.Tables(0).Rows(i)(j).ToString())
            '        Next
            '        Debug.WriteLine("Fila " & i & ": " & String.Join(" | ", valores))
            '    Next
            'Else
            '    Debug.WriteLine("No hay filas para imprimir.")
            '    ' Debug.WriteLine("SQL Ejecutado: " & Environment.NewLine & query.ToString())
            'End If

            Return db.dataSet
        Catch ex As Exception
            Debug.WriteLine("ERROR en la ejecución SQL: " & ex.Message)
            Throw
        End Try
    End Function

    Public Function generarComplementoDesglose(rfc As String, inicio As String, fin As String) As DataSet

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        Dim query As New Text.StringBuilder()

        query.AppendLine("SELECT")
        query.AppendLine("c.UUID                AS UUID_Pago,")
        query.AppendLine("c.Fecha               AS FechaCFDI_Pago,")
        query.AppendLine("c.RFC_Emisor,")
        query.AppendLine("c.RazonSocialEmisor,")
        query.AppendLine("c.RegimenFiscal,")
        query.AppendLine("c.RFC_Receptor,")
        query.AppendLine("c.RazonSocialReceptor,")
        query.AppendLine("c.RegimenFiscalReceptor,")

        query.AppendLine("p.fecha_pago,")
        query.AppendLine("p.forma_pago,")
        query.AppendLine("p.moneda,")
        query.AppendLine("p.tipoCambio,")
        query.AppendLine("p.monto_total_pagos,")
        query.AppendLine("p.no_operacion,")
        query.AppendLine("p.emisorCuentaOrdenante,")
        query.AppendLine("p.bancoOrdenante,")
        query.AppendLine("p.cuentaOrdenante,")
        query.AppendLine("p.emisorCuentaBeneficiaria,")
        query.AppendLine("p.cuentaBeneficiaria,")

        query.AppendLine("cfdi_rel.UUID,")
        query.AppendLine("cfdi_rel.Serie,")
        query.AppendLine("cfdi_rel.Folio,")
        query.AppendLine("cfdi_rel.Moneda,")
        query.AppendLine("dr.equivalencia,")
        query.AppendLine("dr.numParcialidad,")
        query.AppendLine("dr.saldo_anterior,")
        query.AppendLine("dr.saldo_pagado,")
        query.AppendLine("dr.saldo_insoluto,")
        query.AppendLine("dr.objetoImpuesto, ")
        query.AppendLine("cfdi_rel.MetodoPago,")
        query.AppendLine("cfdi_rel.Fecha,")
        query.AppendLine("cfdi_rel.TipoPago,")
        query.AppendLine("'0',") 'query.AppendLine("-- condiciones pago")
        query.AppendLine("cfdi_rel.Subtotal,")
        query.AppendLine("cfdi_rel.Descuento,")
        query.AppendLine("cfdi_rel.Moneda,")
        query.AppendLine("cfdi_rel.tipoCambio, ")
        query.AppendLine("cfdi_rel.Total,")
        query.AppendLine("c.TipoComprobante,")
        query.AppendLine("cfdi_rel.exportacion,")
        query.AppendLine("cfdi_rel.MetodoPago,")

        query.AppendLine("cfdi_rel.TotalTrasladado,")
        query.AppendLine("cfdi_rel.TotalRetenidos,")

        query.AppendLine("cfdi_rel.BaseIVA16,")
        query.AppendLine("CASE WHEN cfdi_rel.BaseIVA16 IS NOT NULL THEN '002' END,")
        query.AppendLine("CASE WHEN cfdi_rel.BaseIVA16 IS NOT NULL THEN 'Tasa' END,")
        query.AppendLine("CASE WHEN cfdi_rel.BaseIVA16 IS NOT NULL THEN '0.160000' END,")
        query.AppendLine("cfdi_rel.TotalTrasladadoIVADieciseis,")

        query.AppendLine("'0',") 'Base Retenidos
        query.AppendLine("cfdi_rel.TotalRetenidos,")

        query.AppendLine("cfdi_rel.BaseIVA8,")
        query.AppendLine("CASE WHEN cfdi_rel.BaseIVA8 IS NOT NULL THEN '002' END,")
        query.AppendLine("CASE WHEN cfdi_rel.BaseIVA8 IS NOT NULL THEN 'Tasa' END,")
        query.AppendLine("CASE WHEN cfdi_rel.BaseIVA8 IS NOT NULL THEN '0.08' END,")
        query.AppendLine("cfdi_rel.TotalTrasladadoIVAOcho,")

        query.AppendLine("CASE WHEN cfdi_rel.TotalTrasladadoIVAExento > 0 THEN cfdi_rel.BaseIVAExento END,")
        query.AppendLine("cfdi_rel.TotalTrasladadoIVAExento,")
        query.AppendLine("CASE WHEN cfdi_rel.TotalTrasladadoIVAExento IS NOT NULL THEN 'Exento' END")

        query.AppendLine("FROM facturalo_cfdis c")
        query.AppendLine("INNER JOIN facturalo_pagos p")
        query.AppendLine("    ON c.UUID = p.UUID")
        query.AppendLine("   AND c.rfc_cliente = p.rfc_cliente")
        query.AppendLine("INNER JOIN facturalo_pago_doc_relacionado dr")
        query.AppendLine("    ON dr.pago_id = p.Id")
        query.AppendLine("LEFT JOIN facturalo_cfdis cfdi_rel")
        query.AppendLine("    ON cfdi_rel.UUID = dr.uuid_doc_relacionado")
        query.AppendLine("   AND cfdi_rel.rfc_cliente = c.rfc_cliente")
        query.AppendLine("WHERE c.rfc_cliente = '" & rfc & "'")
        query.AppendLine("  AND c.fecha BETWEEN '" & fromDateSql & "' AND '" & toDateSql & "'")
        query.AppendLine("  AND c.Status = 'Vigente'")
        query.AppendLine("ORDER BY p.fecha_pago;")

        Try
            db.ExecuteQuery(query.ToString())
            Debug.WriteLine("Consulta ejecutada correctamente. Tablas devueltas: " & db.dataSet.Tables.Count)

            'If db.dataSet.Tables.Count > 0 AndAlso db.dataSet.Tables(0).Rows.Count > 0 Then
            '    Debug.WriteLine("Filas devueltas: " & db.dataSet.Tables(0).Rows.Count)
            '    For i As Integer = 0 To db.dataSet.Tables(0).Rows.Count - 1
            '        Dim valores As New List(Of String)
            '        For j As Integer = 0 To db.dataSet.Tables(0).Columns.Count - 1
            '            valores.Add(db.dataSet.Tables(0).Rows(i)(j).ToString())
            '        Next
            '        Debug.WriteLine("Fila " & i & ": " & String.Join(" | ", valores))
            '    Next
            'Else
            '    Debug.WriteLine("No hay filas para imprimir.")
            '    Debug.WriteLine("SQL Ejecutado: " & Environment.NewLine & query.ToString())
            'End If
            'Debug.WriteLine("SQL Ejecutado con error: " & Environment.NewLine & query.ToString())

            Return db.dataSet
        Catch ex As Exception
            Debug.WriteLine("ERROR en la ejecución SQL: " & ex.Message)
            Debug.WriteLine("SQL Ejecutado con error: " & Environment.NewLine & query.ToString())
            Throw
        End Try
    End Function

    Public Function generarComplemento(rfc As String, inicio As String, fin As String) As DataSet

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        Dim query As New Text.StringBuilder()

        query.AppendLine("SELECT")
        query.AppendLine("    c.UUID                AS UUID_Pago,")
        query.AppendLine("    c.Fecha               AS FechaCFDI_Pago,")
        query.AppendLine("    c.RFC_Emisor,")
        query.AppendLine("    c.RegimenFiscal,")
        query.AppendLine("    c.RFC_Receptor,")
        query.AppendLine("    c.RegimenFiscalReceptor,")

        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.TotalTrasladadoIVAOcho * cfdi_rel.TipoCambio ELSE cfdi_rel.TotalTrasladadoIVAOcho END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.TotalTrasladadoIVADieciseis * cfdi_rel.TipoCambio ELSE cfdi_rel.TotalTrasladadoIVADieciseis END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.TotalTrasladado * cfdi_rel.TipoCambio ELSE cfdi_rel.TotalTrasladado END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.TotalRetenidoISR * cfdi_rel.TipoCambio ELSE cfdi_rel.TotalRetenidoISR END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.TotalRetenidoIVA * cfdi_rel.TipoCambio ELSE cfdi_rel.TotalRetenidoIVA END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.TotalRetenidos * cfdi_rel.TipoCambio ELSE cfdi_rel.TotalRetenidos END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.Subtotal * cfdi_rel.TipoCambio ELSE cfdi_rel.Subtotal END,")
        query.AppendLine("    CASE WHEN cfdi_rel.Moneda = 'USD' THEN cfdi_rel.Total * cfdi_rel.TipoCambio ELSE cfdi_rel.Total END,")

        query.AppendLine("    p.Moneda                             AS MonedaPago,")
        query.AppendLine("    c.Movimiento                         AS Clasificación,")
        query.AppendLine("    cfdi_rel.Descuento,")
        query.AppendLine("    c.TipoComprobante                    AS TipoComprobante_Pago,")
        query.AppendLine("    p.forma_pago,")
        query.AppendLine("    c.MetodoPago,")
        query.AppendLine("    c.UsoCFDI                            AS Uso_CFDI,")
        query.AppendLine("    p.fecha_pago")

        query.AppendLine("FROM facturalo_cfdis c")
        query.AppendLine("INNER JOIN facturalo_pagos p")
        query.AppendLine("    ON c.UUID = p.UUID")
        query.AppendLine("   AND c.rfc_cliente = p.rfc_cliente")
        query.AppendLine("INNER JOIN facturalo_pago_doc_relacionado dr")
        query.AppendLine("    ON dr.pago_id = p.Id")
        query.AppendLine("LEFT JOIN facturalo_cfdis cfdi_rel")
        query.AppendLine("    ON cfdi_rel.UUID = dr.uuid_doc_relacionado")
        query.AppendLine("   AND cfdi_rel.rfc_cliente = c.rfc_cliente")
        query.AppendLine("WHERE c.rfc_cliente = '" & rfc & "'")
        query.AppendLine("  AND c.fecha BETWEEN '" & fromDateSql & "' AND '" & toDateSql & "'")
        query.AppendLine("  AND c.Status = 'Vigente'")
        query.AppendLine("ORDER BY c.fecha")

        Try
            db.ExecuteQuery(query.ToString())
            Debug.WriteLine("Consulta ejecutada correctamente. Tablas devueltas: " & db.dataSet.Tables.Count)

            'If db.dataSet.Tables.Count > 0 AndAlso db.dataSet.Tables(0).Rows.Count > 0 Then
            '    Debug.WriteLine("Filas devueltas: " & db.dataSet.Tables(0).Rows.Count)
            '    For i As Integer = 0 To db.dataSet.Tables(0).Rows.Count - 1
            '        Dim valores As New List(Of String)
            '        For j As Integer = 0 To db.dataSet.Tables(0).Columns.Count - 1
            '            valores.Add(db.dataSet.Tables(0).Rows(i)(j).ToString())
            '        Next
            '        Debug.WriteLine("Fila " & i & ": " & String.Join(" | ", valores))
            '    Next
            'Else
            '    Debug.WriteLine("No hay filas para imprimir.")
            '    Debug.WriteLine("SQL Ejecutado: " & Environment.NewLine & query.ToString())
            'End If

            Return db.dataSet
        Catch ex As Exception
            Debug.WriteLine("ERROR en la ejecución SQL: " & ex.Message)
            Debug.WriteLine("SQL Ejecutado con error: " & Environment.NewLine & query.ToString())
            Throw
        End Try
    End Function

    Public Function generarDiot(rfc As String, inicio As String, fin As String) As DataSet
        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        Dim query As New Text.StringBuilder()

        query.AppendLine("IF OBJECT_ID('tempdb..#CFDIConverted') IS NOT NULL DROP TABLE #CFDIConverted;")

        query.AppendLine("SELECT ")
        query.AppendLine("RFC_Emisor,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN Subtotal * TipoCambio ELSE Subtotal END AS SubtotalMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN Total * TipoCambio ELSE Total END AS TotalMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidoIVA * TipoCambio ELSE TotalRetenidoIVA END AS TotalRetenidoIVAMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidoIEPS * TipoCambio ELSE TotalRetenidoIEPS END AS TotalRetenidoIEPSMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidoISR * TipoCambio ELSE TotalRetenidoISR END AS TotalRetenidoISRMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidos * TipoCambio ELSE TotalRetenidos END AS TotalRetenidosMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVA * TipoCambio ELSE TotalTrasladadoIVA END AS TotalTrasladadoIVAMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIEPS * TipoCambio ELSE TotalTrasladadoIEPS END AS TotalTrasladadoIEPSMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladado * TipoCambio ELSE TotalTrasladado END AS TotalTrasladadoMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVADieciseis * TipoCambio ELSE TotalTrasladadoIVADieciseis END AS iva16MXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVAExento * TipoCambio ELSE TotalTrasladadoIVAExento END AS ivaExentoMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVACero * TipoCambio ELSE TotalTrasladadoIVACero END AS ivaCeroMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVAOcho * TipoCambio ELSE TotalTrasladadoIVAOcho END AS iva8MXN,")

        query.AppendLine("CASE WHEN Moneda = 'USD' THEN BaseIVA8 * TipoCambio ELSE BaseIVA8 END AS BaseIVA8,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN BaseIVA16 * TipoCambio ELSE BaseIVA16 END AS BaseIVA16,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN BaseIVA0 * TipoCambio ELSE BaseIVA0 END AS BaseIVA0,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN BaseIVAExento * TipoCambio ELSE BaseIVAExento END AS BaseIVAExento,")

        query.AppendLine("rfc_cliente")
        query.AppendLine("INTO #CFDIConverted")
        query.AppendLine("FROM facturalo_cfdis")
        query.AppendLine("WHERE Movimiento = 'Egreso'")
        query.AppendLine("AND Fecha BETWEEN '" & fromDateSql & "' AND '" & toDateSql & "'")
        query.AppendLine("AND rfc_cliente = '" & rfc & "'")
        query.AppendLine("AND TipoComprobante = 'I'")
        query.AppendLine("AND Status = 'Vigente'")


        query.AppendLine("SELECT ")
        query.AppendLine("RFC_Emisor,")
        'query.AppendLine("SUM([SubtotalMXN])     ")
        'query.AppendLine(",SUM([TotalMXN])")
        'query.AppendLine(",SUM([TotalRetenidoIVAMXN])")
        'query.AppendLine(",SUM([TotalRetenidoIEPSMXN])")
        'query.AppendLine(",SUM([TotalRetenidoISRMXN])")
        'query.AppendLine(",SUM([TotalRetenidosMXN])")
        'query.AppendLine(",SUM([TotalTrasladadoIVAMXN])")
        'query.AppendLine(",SUM([TotalTrasladadoIEPSMXN])")
        'query.AppendLine(",SUM([TotalTrasladadoMXN])")
        'query.AppendLine(",SUM([ivaExentoMXN]) As 'IVA Exento'")
        'query.AppendLine(",SUM([ivaCeroMXN]) As 'IVA 0'")
        query.AppendLine("SUM([BaseIVA8]) As 'Base IVA 8'")
        query.AppendLine(",SUM([iva8MXN])    As 'IVA 8'")
        query.AppendLine(",SUM([BaseIVA16]) As 'Base IVA 16'")
        query.AppendLine(",SUM([iva16MXN]) As 'IVA 16'")
        query.AppendLine(",SUM([BaseIVA0]) As 'Base IVA 0'")
        query.AppendLine(",SUM([BaseIVAExento]) As 'Base IVA Exento'")

        query.AppendLine("FROM #CFDIConverted")
        query.AppendLine("GROUP BY RFC_Emisor")

        Try
            db.ExecuteQuery(query.ToString())
            Debug.WriteLine("Consulta ejecutada correctamente.")

            Return db.dataSet
        Catch ex As Exception
            Debug.WriteLine("ERROR en la ejecución SQL: " & ex.Message)
            Debug.WriteLine("SQL Ejecutado con error: " & Environment.NewLine & query.ToString())
            Throw
        End Try

    End Function

    Public Function generarEgresos(rfc As String, inicio As String, fin As String) As DataSet
        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        Dim query As New Text.StringBuilder()

        query.AppendLine("IF OBJECT_ID('tempdb..#CFDIConverted') IS NOT NULL DROP TABLE #CFDIConverted;")

        query.AppendLine("SELECT ")
        query.AppendLine("UUID,")
        query.AppendLine("Fecha,")
        query.AppendLine("RFC_Emisor,")
        query.AppendLine("RegimenFiscal,")
        query.AppendLine("RFC_Receptor,")
        query.AppendLine("RegimenFiscalReceptor,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVAOcho * TipoCambio ELSE TotalTrasladadoIVAOcho END AS iva8MXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladadoIVADieciseis * TipoCambio ELSE TotalTrasladadoIVADieciseis END AS iva16MXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalTrasladado * TipoCambio ELSE TotalTrasladado END AS TotalTrasladadoMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidoISR * TipoCambio ELSE TotalRetenidoISR END AS TotalRetenidoISRMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidoIVA * TipoCambio ELSE TotalRetenidoIVA END AS TotalRetenidoIVAMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN TotalRetenidos * TipoCambio ELSE TotalRetenidos END AS TotalRetenidosMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN Subtotal * TipoCambio ELSE Subtotal END AS SubtotalMXN,")
        query.AppendLine("CASE WHEN Moneda = 'USD' THEN Total * TipoCambio ELSE Total END AS TotalMXN,")
        query.AppendLine("Moneda,")
        query.AppendLine("Descuento,")
        query.AppendLine("TipoComprobante,")
        query.AppendLine("MetodoPago,")
        query.AppendLine("TipoPago,")
        query.AppendLine("UsoCFDI")

        query.AppendLine("INTO #CFDIConverted")
        query.AppendLine("FROM facturalo_cfdis")
        query.AppendLine("WHERE TipoComprobante = 'E'")
        query.AppendLine("AND Fecha BETWEEN '" & fromDateSql & "' AND '" & toDateSql & "'")
        query.AppendLine("AND rfc_cliente = '" & rfc & "'")
        query.AppendLine("AND Status = 'Vigente'")


        query.AppendLine("SELECT ")
        query.AppendLine("UUID,")
        query.AppendLine("Fecha,")
        query.AppendLine("RFC_Emisor,")
        query.AppendLine("RegimenFiscal,")
        query.AppendLine("RFC_Receptor,")
        query.AppendLine("RegimenFiscalReceptor,")
        query.AppendLine("iva8MXN,")
        query.AppendLine("iva16MXN,")
        query.AppendLine("TotalTrasladadoMXN,")
        query.AppendLine("TotalRetenidoISRMXN,")
        query.AppendLine("TotalRetenidoIVAMXN,")
        query.AppendLine("TotalRetenidosMXN,")
        query.AppendLine("SubtotalMXN,")
        query.AppendLine("TotalMXN,")
        query.AppendLine("Moneda,")
        query.AppendLine("Descuento,")
        query.AppendLine("TipoComprobante,")
        query.AppendLine("MetodoPago,")
        query.AppendLine("TipoPago,")
        query.AppendLine("UsoCFDI")

        query.AppendLine("FROM #CFDIConverted")

        Try
            db.ExecuteQuery(query.ToString())
            Debug.WriteLine("Consulta ejecutada correctamente.")

            Return db.dataSet
        Catch ex As Exception
            Debug.WriteLine("ERROR en la ejecución SQL: " & ex.Message)
            Debug.WriteLine("SQL Ejecutado con error: " & Environment.NewLine & query.ToString())
            Throw
        End Try

    End Function


#End Region

#Region "SERVICIOS FINANCIEROS"
    Public Function getDashboardHeaders(id_user As String, inicio As String, fin As String) As DataSet
        Dim fromDate As Date = Convert.ToDateTime(inicio)
        Dim ToDate As Date = Convert.ToDateTime(fin)

        query = "exec usp_getDashboardMainData " + id_user + ",'" + inicio + "','" + fin + "'"
        db.ExecuteQuery(query)
        Return db.dataSet

    End Function
    Public Function serviciosfinancieros_general(rfc As String, inicio As String, fin As String, tipo As String) As DataSet
        'Dim fromDate As Date = Convert.ToDateTime(inicio)
        'Dim ToDate As Date = Convert.ToDateTime(fin)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        query = " Declare @facturas as  TABLE  "
        query += "( "
        query += " uuid nvarchar(150) "
        query += " ,fecha datetime "
        query += " ,periodo nvarchar(15) "
        query += " ,emisor nvarchar(50) "
        query += " ,receptor  nvarchar(50) "
        query += " ,moneda  nvarchar(50) "
        query += " ,clasificacion  nvarchar(50) "
        query += " ,[Tipo de comprobante] nvarchar(50) "
        query += " ,clave  nvarchar(50) "
        query += " ,cantidad decimal "
        query += " ,claveUnidad  nvarchar(50) "
        query += " ,unidad  nvarchar(50) "
        query += " ,descripcion  nvarchar(500) "
        query += " ,valorunitario money "
        query += " ,importe money "
        query += " ,descuento money "
        query += " ) "
        'LogQuery(query)

        query += " insert @facturas "
        'LogQuery(query)
        If tipo = "egreso" Then

            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(month(fact.fecha) as nvarchar) + '/' + cast ( year(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where  c.rfc= '" + rfc + "' "
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"
            query += " and con.[movimiento] = 'Egreso'"

            'query += " Union all "

        End If


        If tipo = "ingreso" Then
            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(month(fact.fecha) as varchar) + '/' + cast ( year(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where c.rfc= '" + rfc + "'"
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"
            query += " and con.[movimiento] = 'Ingreso'"
        End If

        query += " Declare @ingreso as  money "
        query += " Select  "
        query += " @ingreso = sum(con.importe) "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where  c.rfc= '" + rfc + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"

        If tipo = "Egreso" Then
            query += " And fact.[movimiento] = 'Egreso'"
        Else
            query += " And fact.[movimiento] = 'Ingreso'"
        End If


        query += " Declare @resumen as  TABLE   "
        query += " ( "
        query += " clave nvarchar(150) "
        query += " ,inversion money "
        query += " ) "

        query += " insert @resumen "
        query += " Select  "
        query += " clave as [Clave de producto/servicio] "
        query += " ,sum(importe) as Invesion "
        query += " from  @facturas "
        query += " group by clave "
        query += " order by sum(importe) desc "

        query += " Select  "
        query += " t.clave "
        query += " ,cat.descripcion "
        query += " ,t.inversion "
        query += " ,t.acumulado "
        query += " ,@ingreso as Ingreso"
        query += " ,t.inversion * 100/ @ingreso as porcentaje"
        query += " ,case when catcliente.egreso is NULL THEN 'Sin clasificar' else catcliente.egreso end as egreso"
        query += " from ( "
        query += " 	Select * "
        query += " 	, case when  Cast(1.0 * Sum(inversion) Over(	Order By inversion Desc "
        query += " 	Rows Unbounded Preceding "
        query += " 	) / Sum(inversion) Over() As decimal(5,2)) "
        query += " 	<= 0.80 then 1 else 0 end as acumulado "
        query += " 	from  "
        query += " 	@resumen "
        query += " ) t "
        query += " left join [tb_catprodserv] cat On cat.clave = t.clave "
        query += " left join [tb_catprodserv_cliente] catcliente On catcliente.clave = t.clave "
        query += " order by t.inversion desc "

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function
    Public Function serviciosfinancieros_generalGrafica(rfc As String, inicio As String, fin As String, tipo As String) As DataSet
        'Dim fromDate As Date = Convert.ToDateTime(inicio)
        'Dim ToDate As Date = Convert.ToDateTime(fin)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        query = " Declare @facturas as  TABLE  "
        query += "( "
        query += " uuid nvarchar(150) "
        query += " ,fecha datetime "
        query += " ,periodo nvarchar(15) "
        query += " ,emisor nvarchar(50) "
        query += " ,receptor  nvarchar(50) "
        query += " ,moneda  nvarchar(50) "
        query += " ,clasificacion  nvarchar(50) "
        query += " ,[Tipo de comprobante] nvarchar(50) "
        query += " ,clave  nvarchar(50) "
        query += " ,cantidad decimal "
        query += " ,claveUnidad  nvarchar(50) "
        query += " ,unidad  nvarchar(50) "
        query += " ,descripcion  nvarchar(500) "
        query += " ,valorunitario money "
        query += " ,importe money "
        query += " ,descuento money "
        query += " ) "

        query += " insert @facturas "


        query += " Select  "
        query += " fact.uuid "
        query += " ,fact.fecha "
        query += " ,cast(month(fact.fecha) as nvarchar) + '/' + cast ( year(fact.fecha) as varchar) Periodo "
        query += " ,fact.RFC_emisor emisor "
        query += " ,fact.RFC_receptor receptor "
        query += " ,fact.Moneda "
        query += " ,fact.Movimiento as Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante] "
        query += " ,con.claveProductoServicio "
        query += " ,con.cantidad "
        query += " ,con.claveunidad "
        query += " ,con.unidad "
        query += " ,con.descripcion "
        query += " ,con.valorunitario "
        query += " ,con.importe "
        query += " ,con.descuento "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where  c.rfc= '" + rfc + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"

        query += " Union all "

        query += " Select  "
        query += " fact.uuid "
        query += " ,fact.fecha "
        query += " ,cast(month(fact.fecha) as varchar) + '/' + cast ( year(fact.fecha) as varchar) Periodo "
        query += " ,fact.RFC_emisor emisor "
        query += " ,fact.RFC_receptor receptor "
        query += " ,fact.Moneda "
        query += " ,fact.Movimiento as Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante] "
        query += " ,con.claveProductoServicio "
        query += " ,con.cantidad "
        query += " ,con.claveunidad "
        query += " ,con.unidad "
        query += " ,con.descripcion "
        query += " ,con.valorunitario "
        query += " ,con.importe "
        query += " ,con.descuento "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where c.rfc= '" + rfc + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"

        query += " Declare @ingreso as  money "
        query += " Select  "
        query += " @ingreso = sum(con.importe) "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where  c.rfc= '" + rfc + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"


        query += " Declare @resumen as  TABLE   "
        query += "( "
        query += " clave nvarchar(150) "
        query += " ,inversion money  "
        query += " ,clasificacion nvarchar(50) "
        query += " )  "

        query += " insert @resumen  "
        query += " Select  "
        query += " clave as [Clave de producto/servicio]  "
        query += " ,sum(importe) as Invesion  "
        query += " ,clasificacion "
        query += " from  @facturas  "
        query += " group by clave , clasificacion "
        query += " order by sum(importe) desc  "

        query += " select sum(t.inversion) as inversion , case when t.egreso <> '* Ingreso' then t.egreso + ' ' + cast( sum(t.inversion)*100/ @ingreso as varchar) + '%' else t.egreso end as egreso from ("
        query += " Select  "
        query += " sum(t.inversion) as inversion  "
        query += " , "
        query += " Case when t.clasificacion = 'Ingreso' then  "
        query += " 	 '* Ingreso' "
        query += " Else "
        query += "  Case when catcliente.egreso = 'administrativo' then  "
        query += "  	 'Egreso administrativo' "
        query += "  Else "
        query += "      Case when catcliente.egreso = 'operativo' then  "
        query += "  	     'Egreso operativo' "
        query += "      Else "
        query += "      Case when catcliente.egreso Is NULL THEN 'Sin clasificar' else catcliente.egreso end "
        query += "      End"
        query += "  End"
        query += " End As egreso "
        query += " from (  "
        query += " 	Select * "
        query += " 	, case when  Cast(1.0 * Sum(inversion) Over(	Order By inversion Desc  "
        query += " 	Rows Unbounded Preceding  "
        query += " 	) / Sum(inversion) Over() As decimal(5,2))  "
        query += " 	<= 0.80 then 1 else 0 end as acumulado  "
        query += " 	from   "
        query += " 	@resumen "
        query += " ) t  "
        query += " left join [tb_catprodserv] cat On cat.clave = t.clave  "
        query += " left join [tb_catprodserv_cliente] catcliente On catcliente.clave = t.clave  "
        query += " group by t.clasificacion,catcliente.egreso "
        query += " ) t group by t.egreso"

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function serviciosfinancieros_detallesTabla(rfc As String, inicio As String, fin As String, clave As String, tipo As String) As DataSet
        'Dim fromDate As Date = Convert.ToDateTime(inicio)
        'Dim ToDate As Date = Convert.ToDateTime(fin)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        query = " Declare @facturas As  TABLE  "
        query += "( "
        query += " uuid nvarchar(150) "
        query += " ,fecha datetime "
        query += " ,periodo nvarchar(15) "
        query += " ,emisor nvarchar(50) "
        query += " ,RazonSocialEmisor nvarchar(500) "
        query += " ,receptor  nvarchar(50) "
        query += " ,RazonSocialReceptor  nvarchar(500) "
        query += " ,moneda  nvarchar(50) "
        query += " ,clasificacion  nvarchar(50) "
        query += " ,[Tipo de comprobante] nvarchar(50) "
        query += " ,clave  nvarchar(50) "
        query += " ,cantidad Decimal "
        query += " ,claveUnidad  nvarchar(50) "
        query += " ,unidad  nvarchar(50) "
        query += " ,descripcion  nvarchar(500) "
        query += " ,valorunitario money "
        query += " ,importe money "
        query += " ,descuento money "
        query += " ,IVA  nvarchar(50) "
        query += " ) "

        query += " insert @facturas "

        If tipo = "egreso" Then

            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(year(fact.fecha) As nvarchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RazonSocialEmisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.RazonSocialReceptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " ,case when fact.TotalTrasladadoIVADieciseis > 0 then '16%' else case when fact.TotalTrasladadoIVAOcho > 0 then '8%' else '' end end  as IVA"
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where  c.rfc= '" + rfc + "'"
            query += " and con.claveProductoServicio='" + clave + "'"
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"
            query += " and fact.[movimiento]='egreso'"

            'query += " Union all "

        Else

            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(year(fact.fecha) as varchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RazonSocialEmisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.RazonSocialReceptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " ,case when fact.TotalTrasladadoIVADieciseis > 0 then '16%' else case when fact.TotalTrasladadoIVAOcho > 0 then '8%' else '' end end  as IVA"
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where c.rfc= '" + rfc + "'"
            query += " and con.claveProductoServicio='" + clave + "'"
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"
            query += " and fact.[movimiento]='ingreso'"


        End If

        query += " select  "
        query += " uuid "
        query += " ,fecha "

        If tipo = "egreso" Then
            query += " ,emisor "
            query += " ,RazonSocialEmisor "
        Else
            query += " ,receptor as emisor "
            query += " ,RazonSocialReceptor as RazonSocialEmisor "
        End If

        query += " ,moneda "
        query += " ,cantidad "
        query += " ,unidad "
        query += " ,descripcion "
        query += " ,valorunitario "
        query += " ,importe "
        query += " ,descuento "
        query += " ,IVA "
        query += " from @facturas "
        query += " order by fecha desc "

        query += " Select  cast(sum(importe) as decimal(20,2)) As inversion from @facturas "
        query += " Select  descripcion from tb_catprodserv where clave='" + clave + "' "

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function serviciosfinancieros_detallesGrafica(rfc As String, inicio As String, fin As String, clave As String, tipo As String) As DataSet
        'Dim fromDate As Date = Convert.ToDateTime(inicio)
        'Dim ToDate As Date = Convert.ToDateTime(fin)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        query = " Declare @facturas as  TABLE  "
        query += "( "
        query += " uuid nvarchar(150) "
        query += " ,fecha datetime "
        query += " ,periodo nvarchar(15) "
        query += " ,emisor nvarchar(50) "
        query += " ,RazonSocialEmisor nvarchar(500) "
        query += " ,receptor  nvarchar(50) "
        query += " ,RazonSocialReceptor  nvarchar(500) "
        query += " ,moneda  nvarchar(50) "
        query += " ,clasificacion  nvarchar(50) "
        query += " ,[Tipo de comprobante] nvarchar(50) "
        query += " ,clave  nvarchar(50) "
        query += " ,cantidad decimal "
        query += " ,claveUnidad  nvarchar(50) "
        query += " ,unidad  nvarchar(50) "
        query += " ,descripcion  nvarchar(500) "
        query += " ,valorunitario money "
        query += " ,importe money "
        query += " ,descuento money "
        query += " ) "

        query += " insert @facturas "

        If tipo = "egreso" Then

            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(year(fact.fecha) as nvarchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RazonSocialEmisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.RazonSocialReceptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where  c.rfc= '" + rfc + "'"
            query += " and con.claveProductoServicio='" + clave + "'"
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"

            query += " Union all "

        End If

        query += " Select  "
        query += " fact.uuid "
        query += " ,fact.fecha "
        query += " ,cast(year(fact.fecha) as varchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
        query += " ,fact.RFC_emisor emisor "
        query += " ,fact.RazonSocialEmisor "
        query += " ,fact.RFC_receptor receptor "
        query += " ,fact.RazonSocialReceptor "
        query += " ,fact.Moneda "
        query += " ,fact.Movimiento as Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante] "
        query += " ,con.claveProductoServicio "
        query += " ,con.cantidad "
        query += " ,con.claveunidad "
        query += " ,con.unidad "
        query += " ,con.descripcion "
        query += " ,con.valorunitario "
        query += " ,con.importe "
        query += " ,con.descuento "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where  c.rfc= '" + rfc + "'"
        query += " and con.claveProductoServicio='" + clave + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"

        query += " select  "
        query += " periodo "
        query += " ,sum(importe) as inversion "
        query += " from @facturas "
        query += " group by periodo "
        query += " order by periodo "

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function serviciosfinancieros_GraficaPorcentajeIngreso(rfc As String, inicio As String, fin As String, clave As String, tipo As String) As DataSet
        'Dim fromDate As Date = Convert.ToDateTime(inicio)
        'Dim ToDate As Date = Convert.ToDateTime(fin)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        query = " Declare @facturas as  TABLE  "
        query += "( "
        query += " uuid nvarchar(150) "
        query += " ,fecha datetime "
        query += " ,periodo nvarchar(15) "
        query += " ,emisor nvarchar(50) "
        query += " ,RazonSocialEmisor nvarchar(500) "
        query += " ,receptor  nvarchar(50) "
        query += " ,RazonSocialReceptor  nvarchar(500) "
        query += " ,moneda  nvarchar(50) "
        query += " ,clasificacion  nvarchar(50) "
        query += " ,[Tipo de comprobante] nvarchar(50) "
        query += " ,clave  nvarchar(50) "
        query += " ,cantidad decimal "
        query += " ,claveUnidad  nvarchar(50) "
        query += " ,unidad  nvarchar(50) "
        query += " ,descripcion  nvarchar(500) "
        query += " ,valorunitario money "
        query += " ,importe money "
        query += " ,descuento money "
        query += " ) "

        query += " insert @facturas "

        If tipo = "egreso" Then

            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(year(fact.fecha) as nvarchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RazonSocialEmisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.RazonSocialReceptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where  c.rfc= '" + rfc + "'"
            query += " and con.claveProductoServicio='" + clave + "'"
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"

            query += " Union all "

        End If

        query += " Select  "
        query += " fact.uuid "
        query += " ,fact.fecha "
        query += " ,cast(year(fact.fecha) as varchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
        query += " ,fact.RFC_emisor emisor "
        query += " ,fact.RazonSocialEmisor "
        query += " ,fact.RFC_receptor receptor "
        query += " ,fact.RazonSocialReceptor "
        query += " ,fact.Moneda "
        query += " ,'Ingreso' Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante] "
        query += " ,con.claveProductoServicio "
        query += " ,con.cantidad "
        query += " ,con.claveunidad "
        query += " ,con.unidad "
        query += " ,con.descripcion "
        query += " ,con.valorunitario "
        query += " ,con.importe "
        query += " ,con.descuento "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where  c.rfc= '" + rfc + "'"
        query += " and con.claveProductoServicio='" + clave + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"

        query += " select  "
        query += " t.periodo "
        query += " ,cast(t.Ingreso as decimal(20,2)) as Ingreso "
        query += " ,cast(sum(importe) as decimal(20,2)) as Inversion "
        query += " ,cast(sum(importe) *100/ Ingreso as decimal(20,2)) as porcentaje "
        query += " from ( "
        query += "           Select   "
        query += "           cast(year(fact.fecha) as varchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo  "
        query += " 		     ,sum(con.importe)  as Ingreso "
        query += "           From tb_clientes c  "
        query += "           inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += "           inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += "           where  c.rfc= '" + rfc + "'"
        query += "           and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += "           and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += "           and fact.[Status]='VIGENTE'"
        query += " 		  group by cast(year(fact.fecha) as varchar) + '/' + cast ( month(fact.fecha) as varchar) "
        query += " ) t "
        query += " inner join @facturas f on f.periodo = t.periodo "
        query += " group by  "
        query += " t.Periodo "
        query += " ,Ingreso "
        query += " order by t.periodo "

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function serviciosfinancieros_detallesGraficaEmisor(rfc As String, inicio As String, fin As String, clave As String, tipo As String) As DataSet
        'Dim fromDate As Date = Convert.ToDateTime(inicio)
        'Dim ToDate As Date = Convert.ToDateTime(fin)

        Dim fromDate As DateTime
        Dim toDate As DateTime

        ' Validar y convertir fechas con formato explícito
        If Not DateTime.TryParseExact(inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fromDate) Then
            Throw New Exception("Formato de fecha 'inicio' inválido: " & inicio)
        End If
        If Not DateTime.TryParseExact(fin, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, toDate) Then
            Throw New Exception("Formato de fecha 'fin' inválido: " & fin)
        End If

        Dim fromDateSql As String = fromDate.ToString("yyyy-MM-dd")
        Dim toDateSql As String = toDate.ToString("yyyy-MM-dd")

        query = " Declare @facturas as  TABLE  "
        query += "( "
        query += " uuid nvarchar(150) "
        query += " ,fecha datetime "
        query += " ,periodo nvarchar(15) "
        query += " ,emisor nvarchar(50) "
        query += " ,RazonSocialEmisor nvarchar(500) "
        query += " ,receptor  nvarchar(50) "
        query += " ,RazonSocialReceptor  nvarchar(500) "
        query += " ,moneda  nvarchar(50) "
        query += " ,clasificacion  nvarchar(50) "
        query += " ,[Tipo de comprobante] nvarchar(50) "
        query += " ,clave  nvarchar(50) "
        query += " ,cantidad decimal "
        query += " ,claveUnidad  nvarchar(50) "
        query += " ,unidad  nvarchar(50) "
        query += " ,descripcion  nvarchar(500) "
        query += " ,valorunitario money "
        query += " ,importe money "
        query += " ,descuento money "
        query += " ) "

        query += " insert @facturas "

        If tipo = "egreso" Then

            query += " Select  "
            query += " fact.uuid "
            query += " ,fact.fecha "
            query += " ,cast(year(fact.fecha) as nvarchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
            query += " ,fact.RFC_emisor emisor "
            query += " ,fact.RazonSocialEmisor "
            query += " ,fact.RFC_receptor receptor "
            query += " ,fact.RazonSocialReceptor "
            query += " ,fact.Moneda "
            query += " ,fact.Movimiento as Clasificacion"
            query += " ,fact.TipoComprobante as [Tipo de comprobante] "
            query += " ,con.claveProductoServicio "
            query += " ,con.cantidad "
            query += " ,con.claveunidad "
            query += " ,con.unidad "
            query += " ,con.descripcion "
            query += " ,con.valorunitario "
            query += " ,con.importe "
            query += " ,con.descuento "
            query += " From tb_clientes c "
            query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
            query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
            query += " where  c.rfc= '" + rfc + "'"
            query += " and con.claveProductoServicio='" + clave + "'"
            query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
            query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
            query += " and fact.[Status]='VIGENTE'"
            query += " Union all "

        End If



        query += " Select  "
        query += " fact.uuid "
        query += " ,fact.fecha "
        query += " ,cast(year(fact.fecha) as varchar) + '/' + cast ( month(fact.fecha) as varchar) Periodo "
        query += " ,fact.RFC_emisor emisor "
        query += " ,fact.RazonSocialEmisor "
        query += " ,fact.RFC_receptor receptor "
        query += " ,fact.RazonSocialReceptor "
        query += " ,fact.Moneda "
        query += " ,fact.Movimiento as Clasificacion"
        query += " ,fact.TipoComprobante as [Tipo de comprobante] "
        query += " ,con.claveProductoServicio "
        query += " ,con.cantidad "
        query += " ,con.claveunidad "
        query += " ,con.unidad "
        query += " ,con.descripcion "
        query += " ,con.valorunitario "
        query += " ,con.importe "
        query += " ,con.descuento "
        query += " From tb_clientes c "
        query += " inner Join facturalo_cfdis fact On fact.rfc_cliente = c.rfc"
        query += " inner Join facturalo_conceptos con On con.uuid = fact.uuid and con.rfc_cliente = fact.rfc_cliente"
        query += " where  c.rfc= '" + rfc + "'"
        query += " and con.claveProductoServicio='" + clave + "'"
        query += " and cast(fact.fecha as date) >= cast('" + fromDateSql + "' as date)"
        query += " and cast(fact.fecha as date) <= cast('" + toDateSql + "' as date)  "
        query += " and fact.[Status]='VIGENTE'"

        query += " select  "

        If tipo = "egreso" Then
            query += " RazonSocialEmisor "
        Else
            query += " RazonSocialReceptor as RazonSocialEmisor "
        End If
        query += " ,sum(importe) as inversion "
        query += " from @facturas "
        If tipo = "egreso" Then
            query += " group by RazonSocialEmisor "
        Else
            query += " group by RazonSocialReceptor  "
        End If
        query += " order by sum(importe) desc "

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function

    Public Function serviciosfinancieros_clasificacion(clasificacion As String, clave As String, id_user As String) As DataSet
        query = "declare @total as int "

        query += " select @total = count(*)  "
        query += " FROM tb_catprodserv_cliente "
        query += " where clave='" + clave + "' and cliente = '" + id_user + "' "

        query += " if @total=0 begin "
        query += " 	insert tb_catprodserv_cliente (clave,cliente,egreso) values ('" + clave + "','" + id_user + "','" + clasificacion + "') "
        query += " end "

        query += " if @total>0 begin "
        query += " 	update tb_catprodserv_cliente set egreso='" + clasificacion + "' where clave='" + clave + "' and cliente='" + id_user + "' "
        query += " end "

        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

#End Region

#Region "CONFIGURACION"

    Public Sub removeAllFunctionsForUser(usuario As String)
        query = "delete from tb_user_function_access where username = '" + usuario + "'"
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub removeAllPagesForUser(usuario As String)
        query = "delete from tb_user_page_access where username = '" + usuario + "'"
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub salvarLog(username As String, evento As String)
        query = "insert into tb_logs (user_name,event,date) values ("
        query += "'" + username + "','" + evento + "',getdate())"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function cargarListaDeEmpleados() As DataSet
        query = "select id,name + ' ' + flastname + ' ' + isnull(slastname,'') as nombre,username,puesto,perfil,email"
        query += " from tb_empleados where active = 1 order by 2"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getEmpleadoGeralInfo(id_user As String) As DataSet
        query = "select id,name,flastname,slastname,username,puesto,perfil,email"
        query += " from tb_empleados where id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getEmployeeDataByID(id_user As String) As DataSet
        query = "select * from tb_empleados where id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarEmpleado(id_user As String, ByVal usuarioEliminado As String, ByVal userName As String)

        query = "update tb_empleados set active = 0 where id = " + id_user
        query += " delete from tb_user_page_access where username = '" + usuarioEliminado + "'"
        query += " delete from tb_user_function_access where username = '" + usuarioEliminado + "'"
        db.ExecuteNonQuery(query)

        salvarLog(userName, "Se desactivo el usuario: " + usuarioEliminado)

    End Sub

    Public Sub actualizarEmpleado(nombre As String, apellido_p As String, apellido_m As String, puesto As String, perfil As String, email As String, usuario As String)
        query = "update tb_empleados set"
        query += " name = '" + Replace(nombre, "'", "") + "'"
        query += ",flastname = '" + Replace(apellido_p, "'", "") + "'"
        query += ",slastname = '" + Replace(apellido_m, "'", "") + "'"
        query += ",puesto = '" + Replace(puesto, "'", "").ToUpper() + "'"
        query += ",perfil = '" + perfil + "'"
        query += ",email = '" + email + "'"
        query += " where username = '" + usuario + "'"
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub actualizarPassword(usuario As String, password As String)
        query = "update tb_empleados set"
        query += " password = '" + Replace(password, "'", "") + "'"
        query += " where username = '" + usuario + "'"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function crearEmpleado(nombre As String, apellido_p As String, apellido_m As String, puesto As String, perfil As String, email As String, usuario As String, password As String) As String
        query = "insert into tb_empleados (name,flastname,slastname,active,username,password,puesto,perfil,email) values ("
        query += "'" + Replace(nombre, "'", "") + "'"
        query += ",'" + Replace(apellido_p, "'", "") + "'"
        query += ",'" + Replace(apellido_m, "'", "") + "'"
        query += ",1"
        query += ",'" + usuario + "'"
        query += ",'" + password + "'"
        query += ",'" + Replace(puesto, "'", "").ToUpper() + "'"
        query += ",'" + perfil + "'"
        query += ",'" + email + "'"
        query += ")"
        db.ExecuteNonQuery(query)
        Return db.Inserted_ID
    End Function

    Public Function getUserPageAcceses(id_user As String) As DataSet
        query = " select "
        query += " 	upa.id"
        query += " 	,sp.page_name"
        query += " 	,sp.description"
        query += " from tb_user_page_access upa"
        query += " inner join tb_system_pages sp on upa.pagename = sp.page_code"
        query += " inner join tb_empleados u on upa.username = u.username"
        query += " where upa.active = 1"
        query += " and sp.active = 1"
        query += " and u.active = 1"
        query += " and u.id = " + id_user
        query += " order by sp.page_name"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getUserFunctionAcceses(id_user As String) As DataSet
        query = " select "
        query += " 	ufa.id"
        query += " 	,sf.function_name"
        query += " 	,sf.description"
        query += " from tb_user_function_access ufa"
        query += " inner join tb_system_functions sf on ufa.functionname = sf.function_code"
        query += " inner join tb_empleados u on ufa.username = u.username"
        query += " where ufa.active = 1"
        query += " and sf.active = 1"
        query += " and u.active = 1"
        query += " and u.id = " + id_user
        query += " order by sf.function_code"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarAccesoAPagina(id_record As Object)
        query = "update tb_user_page_access set active = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub eliminarAccesoAFuncion(id_record As String)
        query = "update tb_user_function_access set active = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Function cargarEmpleadoNoAccessPages(id_user As String) As DataSet
        query = " select "
        query += " 	page_code"
        query += " 	,page_name + ': ' + description as pagename"
        query += " from tb_system_pages where active = 1 and page_code not in ("
        query += " select "
        query += " 	sp.page_code"
        query += " from tb_user_page_access upa"
        query += " inner join tb_system_pages sp on upa.pagename = sp.page_code"
        query += " inner join tb_empleados u on upa.username = u.username"
        query += " where upa.active = 1"
        query += " and sp.active = 1"
        query += " and u.active = 1"
        query += " and u.id = " + id_user + ")"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarEmpleadoNoAccessFunctions(id_user As String) As DataSet
        query = " select "
        query += " 	function_code"
        query += " 	,function_name + ': ' + description as functionname"
        query += " from tb_system_functions where active = 1 and function_code not in ("
        query += " select "
        query += " 	sf.function_code"
        query += " from tb_user_function_access ufa"
        query += " inner join tb_system_functions sf on ufa.functionname = sf.function_code"
        query += " inner join tb_empleados u on ufa.username = u.username"
        query += " where ufa.active = 1"
        query += " and sf.active = 1"
        query += " and u.active = 1"
        query += " and u.id = " + id_user + ")"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getEmpleadoPageAccessByPage(pageName As String, id_user As String) As DataSet
        query = " select upa.id "
        query += " from tb_user_page_access upa"
        query += " inner join tb_empleados u on upa.username = u.username"
        query += " where upa.pagename = '" + pageName + "' and u.id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getEmpleadoFunctionAccessByFunction(userFunction As String, id_user As String) As DataSet
        query = " select ufa.id "
        query += " from tb_user_function_access ufa"
        query += " inner join tb_empleados u on ufa.username = u.username"
        query += " where ufa.functionname = '" + userFunction + "' and u.id = " + id_user
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub reactivateEmpleadoPageAccess(id_record As String)
        query = "update tb_user_page_access set active = 1 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub reactivateEmpleadoFunctionAccess(id_record As String)
        query = "update tb_user_function_access set active = 1 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub addPageAccessToEmpleado(id_user As String, pageName As String)
        query = " insert into tb_user_page_access (username,pagename,active)"
        query += " select top 1 username, '" + pageName + "', 1 from tb_empleados where id = " + id_user
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub addFunctionAccessToEmpleado(id_user As String, userFunction As String)
        query = " insert into tb_user_function_access (username,functionname,active)"
        query += " select top 1 username, '" + userFunction + "', 1 from tb_empleados where id = " + id_user
        db.ExecuteNonQuery(query)
    End Sub

#End Region

#Region "REPORTES"


#End Region

#Region "PAGOS"

    Public Function nuevoCobro(id_cliente As String, fecha_cobro As String, monto As String, userName As String, notas As String) As String
        query = "insert into tb_clientes_cobros (id_cliente,fecha,monto,fecha_creacion,creado_por_empleado,notas) values ("
        query += "'" + id_cliente + "'"
        query += ",'" + fecha_cobro + "'"
        query += ",'" + monto + "'"
        query += ",getdate()"
        query += ",'" + userName + "'"
        query += ",'" + notas + "'"
        query += ")"
        db.ExecuteNonQuery(query)

        Return db.Inserted_ID

    End Function

    Public Function cargarPagosPendientes() As DataSet
        query = " select"
        query += " 	cc.id"
        query += " 	,cc.id_cliente"
        query += " 	,c.rfc"
        query += " 	,c.name"
        query += " 	,cc.fecha"
        query += " 	,cc.monto"
        query += " 	,isnull(p.monto,0.00) as pago"
        query += " 	,(cc.monto - isnull(p.monto,0.00)) as pendiente"
        query += " 	,convert(varchar,cc.fecha_ultimo_pago,101) as fecha_ultimo_pago"
        query += " from tb_clientes_cobros cc"
        query += " inner join tb_clientes c on cc.id_cliente = c.id"
        query += " left join ("
        query += " 	select id_cobro, sum(monto) as monto "
        query += " 	from tb_clientes_pagos where activo = 1"
        query += " 	group by id_cobro "
        query += " ) p"
        query += " on cc.id = p.id_cobro"
        query += " where cc.activo = 1"
        query += " and cc.pagado = 0"
        query += " order by c.name, c.rfc, cc.fecha desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarInformacionDeCobro(id_cobro As String) As DataSet
        query = " select"
        query += " 	cc.id"
        query += " 	,cc.id_cliente"
        query += " 	,c.rfc"
        query += " 	,c.name"
        query += " 	,cc.fecha"
        query += " 	,cc.monto"
        query += " 	,isnull(p.monto,0.00) as pago"
        query += " 	,(cc.monto - isnull(p.monto,0.00)) as pendiente"
        query += " 	,convert(varchar,cc.fecha_ultimo_pago,101) as fecha_ultimo_pago"
        query += " from tb_clientes_cobros cc"
        query += " inner join tb_clientes c on cc.id_cliente = c.id"
        query += " left join ("
        query += " 	select id_cobro, sum(monto) as monto "
        query += " 	from tb_clientes_pagos where activo = 1 and id_cobro = " + id_cobro
        query += " 	group by id_cobro "
        query += " ) p"
        query += " on cc.id = p.id_cobro"
        query += " where cc.activo = 1"
        query += " and cc.id = " + id_cobro
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarHistorialDePagosCliente(id_cliente As String) As DataSet
        query = " select "
        query += " 	cp.id"
        query += " 	,cp.id_cobro"
        query += " 	,cc.id_cliente"
        query += " 	,cc.fecha"
        query += " 	,cc.monto"
        query += " 	,cc.fecha_creacion"
        query += " 	,cc.notas"
        query += " 	,cp.fecha_pago"
        query += " 	,cp.monto as [monto_pago]"
        query += " 	,cp.metodo_pago"
        query += " 	,cp.referencia"
        query += " from tb_clientes_cobros cc"
        query += " inner join tb_clientes_pagos cp on cc.id = cp.id_cobro"
        query += " where cc.id_cliente = " + id_cliente
        query += " and cc.activo = 1"
        query += " and cp.activo = 1"
        query += " order by cc.fecha desc, cp.id_cobro desc, cp.fecha_pago desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function generarReportePagosRealizados(fecha_desde As String, fecha_hasta As String, id_cliente As String) As DataSet
        Dim q_fecha As String = ""
        Dim q_cliente As String = ""

        If fecha_desde <> "" Then
            q_fecha = " and cast(convert(varchar,cp.fecha_pago,101) as date) >= cast(convert(varchar,'" + fecha_desde + "',101) as date)"
            q_fecha += " and cast(convert(varchar,cp.fecha_pago,101) as date) <= cast(convert(varchar,'" + fecha_hasta + "',101) as date)"
        End If

        If id_cliente <> "0" Then
            q_cliente = " and cc.id_cliente = " + id_cliente
        End If

        query = " select "
        query += " 	c.name"
        query += " 	,c.rfc"
        query += " 	,cc.fecha"
        query += " 	,cc.monto"
        query += " 	,cp.fecha_pago"
        query += " 	,cp.monto as monto_pagado"
        query += " 	,cp.metodo_pago"
        query += " 	,cp.referencia"
        query += " from tb_clientes_pagos cp"
        query += " inner join tb_clientes_cobros cc on cp.id_cobro = cc.id"
        query += " inner join tb_clientes c on cc.id_cliente = c.id"
        query += " where cp.activo = 1"
        query += " and cc.pagado = 1"
        query += q_fecha
        query += q_cliente
        query += " order by cp.fecha_pago, c.name, cc.fecha"

        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarPagosAfavor(id_cliente As String) As DataSet
        query = " select"
        query += " 	cp.id"
        query += " 	,cp.id_cliente"
        query += " 	,cp.fecha_pago"
        query += " 	,cp.monto"
        query += " 	,cp.metodo_pago"
        query += " 	,cp.referencia"
        query += " from tb_clientes_pagos_afavor cp"
        query += " where cp.id_cliente = " + id_cliente
        query += " and cp.activo = 1"
        query += " and cp.monto > 0"
        query += " order by cp.fecha_pago"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub desactivarPagoAfavor(id_record As String)
        query = "update tb_clientes_pagos_afavor set activo = 0, monto = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub actualizarPagoAfavor(id_record As String, monto_restante As String)
        query = "update tb_clientes_pagos_afavor set monto = " + monto_restante + " where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub nuevoPagoAfavor(id_cliente As String, userName As String, monto As String, metodo_pago As String, referencia As String)
        query = "insert into tb_clientes_pagos_afavor (id_cliente,fecha_pago,capturado_por_empleado,monto,monto_original,metodo_pago,referencia) values ("
        query += "'" + id_cliente + "'"
        query += ",getdate()"
        query += ",'" + userName + "'"
        query += ",'" + monto + "'"
        query += ",'" + monto + "'"
        query += ",'" + metodo_pago + "'"
        query += ",'" + referencia + "'"
        query += ")"
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub nuevoPago(id_cliente As String, id_record As String, userName As String, monto As String, metodo_pago As String, referencia As String)
        query = "insert into tb_clientes_pagos (id_cliente,id_cobro,fecha_pago,capturado_por_empleado,monto,metodo_pago,referencia) values ("
        query += "'" + id_cliente + "'"
        query += ",'" + id_record + "'"
        query += ",getdate()"
        query += ",'" + userName + "'"
        query += ",'" + monto + "'"
        query += ",'" + metodo_pago + "'"
        query += ",'" + referencia + "'"
        query += ")"
        db.ExecuteNonQuery(query)

        query = "update tb_clientes_cobros set fecha_ultimo_pago = getdate() where id = " + id_record
        db.ExecuteNonQuery(query)

        'verificamos si ya se cubrio el monto original
        query = "select cc.id from tb_clientes_cobros cc inner join ("
        query += "select id_cobro, sum(monto) as monto from tb_clientes_pagos where activo = 1"
        query += "group by id_cobro) p on cc.id = p.id_cobro where cc.activo = 1"
        query += "and p.monto >= cc.monto and cc.id = " + id_record
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            'ya se completo el pago
            query = "update tb_clientes_cobros set pagado = 1 where id = " + id_record
            db.ExecuteNonQuery(query)
        End If
    End Sub

    Public Function cargarPagosDeCobro(id_record As String) As DataSet
        query = "select * from tb_clientes_pagos where activo = 1 and id_cobro = " + id_record
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarPago(id_record As String, id_cobro As String)
        query = "update tb_clientes_pagos set activo = 0 where id = " + id_record
        db.ExecuteNonQuery(query)

        query = "update tb_clientes_cobros set pagado = 0, fecha_ultimo_pago = p.fecha_pago"
        query += " from tb_clientes_cobros cc left join (select id_cobro, max(fecha_pago)"
        query += "  as fecha_pago from tb_clientes_pagos where activo = 1 group by id_cobro"
        query += " ) p on cc.id = p.id_cobro where cc.id = " + id_cobro
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub eliminarCobro(id_record As String)
        query = "update tb_clientes_cobros set activo = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Function cargarPagosPendientesCliente(id_cliente As String) As DataSet
        query = " select"
        query += " 	cc.id"
        query += " 	,cc.id_cliente"
        query += " 	,cc.fecha"
        query += " 	,cc.monto"
        query += " 	,isnull(p.monto,0.00) as pago"
        query += " 	,(cc.monto - isnull(p.monto,0.00)) as pendiente"
        query += " 	,convert(varchar,cc.fecha_ultimo_pago,101) as fecha_ultimo_pago"
        query += " 	,cc.notas"
        query += " from tb_clientes_cobros cc"
        query += " inner join tb_clientes c on cc.id_cliente = c.id"
        query += " left join ("
        query += " 	select id_cobro, sum(monto) as monto "
        query += " 	from tb_clientes_pagos where activo = 1"
        query += "  and id_cliente = " + id_cliente
        query += " 	group by id_cobro "
        query += " ) p"
        query += " on cc.id = p.id_cobro"
        query += " where cc.activo = 1"
        query += " and cc.pagado = 0"
        query += " and c.id = " + id_cliente
        query += " order by cc.fecha desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function


#End Region

#Region "Producto de alquiler (Rentables)"

    Public Sub crearRentable(nombre As String, descripcion As String, clasificacion As String, userName As String)
        nombre = Replace(nombre & "'", "'", "")
        descripcion = Replace(descripcion & "'", "'", "")

        query = "insert into tb_productos_alquiler (nombre,descripcion,clasificacion,creado_por,fecha_creacion,activo) values ("
        query += "'" + nombre + "'"
        query += ",'" + descripcion + "'"
        query += ",'" + clasificacion + "'"
        query += ",'" + userName + "'"
        query += ",GETDATE(),1)"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getRentableByName(nombre As String) As DataSet
        nombre = Replace(nombre & "'", "'", "")
        query = "select * from tb_productos_alquiler where nombre = '" + nombre + "'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarListaDeRentablesActivos() As DataSet
        query = " select "
        query += " 	pa.id"
        query += " 	,pa.nombre"
        query += " 	,pa.descripcion"
        query += " 	,pa.clasificacion"
        query += " 	,case when disponible = 1 then 'DISPONIBLE' else 'NO-DISPONIBLE' end as estatus"
        query += " 	,pap.arrendatario"
        query += " 	,pap.id as id_periodo"
        query += " from tb_productos_alquiler pa"
        query += " left join tb_productos_alquiler_periodos pap"
        query += " on pa.id = pap.id_product and pap.activo = 1"
        query += " where pa.activo = 1 order by pa.nombre"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarRentable(id_product As String)
        query = "update tb_productos_alquiler set activo = 0, nombre = nombre + '-ELIMINADO' where id = " + id_product
        query += " update tb_productos_alquiler_periodos set activo = 0 where id_product = " + id_product
        'query += " update productos_alquiler_rentas set activo = 0 where cast(convert(varchar,fecha_inicio,101) as date) >= cast(convert(varchar,getdate(),101) as date) and id_product = " + id_product
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getRentableGeralInfo(id_product As String) As DataSet
        query = "select * from tb_productos_alquiler where id = '" + id_product + "'"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub actualizarRentable(id_product As String, descripcion As String, clasificacion As String)
        descripcion = Replace(descripcion & "'", "'", "")
        query = "update tb_productos_alquiler set descripcion = '" + descripcion + "',clasificacion = '" + clasificacion + "' where id = " + id_product
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub actualizarNombreRentable(id_product As String, nombre As String)
        nombre = Replace(nombre & "'", "'", "")
        query = "update tb_productos_alquiler set nombre = '" + nombre + "' where id = " + id_product
        db.ExecuteNonQuery(query)
    End Sub

    Public Function addPeriodoRenta(id_product As String, arrendatario As String, tel_arrendatario As String, monto_renta As String, fecha_inicio As String, dia_corte As String, userName As String) As String
        query = "update tb_productos_alquiler set disponible = 0 where id = " + id_product
        db.ExecuteNonQuery(query)

        query = "insert into tb_productos_alquiler_periodos (id_product,arrendatario,tel_arrendatario,monto_renta,fecha_inicio"
        query += ",dia_corte,fecha_creacion,creado_por,activo) values ("
        query += "'" + id_product + "'"
        query += ",'" + arrendatario + "'"
        query += ",'" + tel_arrendatario + "'"
        query += ",'" + monto_renta + "'"
        query += ",'" + fecha_inicio + "'"
        query += ",'" + dia_corte + "'"
        query += ",getdate()"
        query += ",'" + userName + "'"
        query += ",1)"
        db.ExecuteNonQuery(query)

        Return db.Inserted_ID

    End Function

    Public Function getInfoArrendamiento(id_product As String) As DataSet
        query = "SELECT top 1"
        query += " id"
        query += ",id_product"
        query += ",arrendatario"
        query += ",tel_arrendatario"
        query += ",monto_renta"
        query += ",convert(varchar,fecha_inicio,101) as fecha_inicio"
        query += ",fecha_creacion"
        query += ",dia_corte"
        query += ",creado_por"
        query += " from [tb_productos_alquiler_periodos] where activo = 1 and id_product = " + id_product
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub crearRegistroDeRenta(id_product As String, id_periodo As String, fecha_inicio As String, monto_renta As String)
        query = "insert into tb_productos_alquiler_rentas (id_product,id_periodo,fecha_inicio,fecha_final"
        query += ",monto_original,monto_pendiente,activo) values ("
        query += "'" + id_product + "'"
        query += ",'" + id_periodo + "'"
        query += ",'" + fecha_inicio + "'"
        query += ",dateadd(dd,6,'" + fecha_inicio + "')"
        query += ",'" + monto_renta + "'"
        query += ",'" + monto_renta + "'"
        query += ",1)"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function cargarRentasConPagosPendientes() As DataSet
        query = " select "
        query += " 	par.id as id_renta"
        query += " 	,pap.id as id_periodo"
        query += " 	,pa.id as id_product"
        query += " 	,pa.nombre"
        query += " 	,convert(varchar,par.fecha_inicio,101) as fecha_inicio"
        query += " 	,convert(varchar,par.fecha_final,101) as fecha_final"
        query += " 	,par.monto_pendiente"
        query += " 	,par.monto_original"
        query += " 	,pap.arrendatario"
        query += "  ,pap.dia_corte"
        query += " from tb_productos_alquiler_rentas par"
        query += " inner join tb_productos_alquiler pa on par.id_product = pa.id"
        query += " inner join tb_productos_alquiler_periodos pap on par.id_periodo = pap.id"
        query += " where par.activo = 1"
        query += " and par.monto_pendiente > 0"
        query += " order by par.fecha_inicio"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getRentaRecordData(id_record As String) As DataSet
        query = "select * from tb_productos_alquiler_rentas where id = " + id_record
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getRentasPendientesAnteriores(id_record As String, id_periodo As String) As DataSet
        query = "select id from tb_productos_alquiler_rentas where id < " + id_record
        query += " and id_periodo = " + id_periodo + " and activo = 1 and monto_pendiente > 0"
        query += " order by id desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getRentasPendientesPosteriores(id_record As String, id_periodo As String) As DataSet
        query = "select * from tb_productos_alquiler_rentas where id > " + id_record
        query += " and id_periodo = " + id_periodo + " and activo = 1 and monto_pendiente > 0"
        query += " order by id"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub nuevoPagoDeRenta(id_product As String, id_periodo As String, id_renta As String, pago_realizado As String, userName As String, notas As String, metodo_pago As String, referencia As String)
        notas = Replace(notas & "'", "'", "")
        referencia = Replace(referencia & "'", "'", "")

        query = "insert into tb_productos_alquiler_pagos (id_product,id_periodo,id_renta,pago_realizado"
        query += ",usuario_pago,notas,metodo_pago,referencia,activo,fecha_pago) values ("
        query += "'" + id_product + "'"
        query += ",'" + id_periodo + "'"
        query += ",'" + id_renta + "'"
        query += ",'" + pago_realizado + "'"
        query += ",'" + userName + "'"
        query += ",'" + notas + "'"
        query += ",'" + metodo_pago + "'"
        query += ",'" + referencia + "'"
        query += ",1"
        query += ",getdate()"
        query += ")"
        db.ExecuteNonQuery(query)

    End Sub

    Public Sub aplicarPagoRenta(id_record As String, pago_restante As String)
        query = "update tb_productos_alquiler_rentas set monto_pendiente = '" + pago_restante + "' where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub recorrerPagoRestante(id_record As String, pago_realizado As String, pago_restante As String, id_siguiente_renta As String)
        query = "update tb_productos_alquiler_rentas set monto_pendiente = '0' where id = " + id_record
        query += " update tb_productos_alquiler_rentas set monto_original = monto_original + " + pago_restante + ", monto_pendiente = monto_pendiente + " + pago_restante + " where id = " + id_siguiente_renta
        db.ExecuteNonQuery(query)
    End Sub
    Public Sub rentables_agregar_egreso(id_record As String, concepto As String, fecha As String, monto As String, comentario As String, userName As String)
        query = "insert into tb_productos_alquiler_egresos (id_record,concepto,fecha,monto,comentario,creado_por,fecha_creacion,activo) values ("
        query += id_record
        query += ",'" + concepto + "'"
        query += ",'" + fecha + "'"
        query += "," + monto
        query += ",'" + comentario + "'"
        query += ",'" + userName + "'"
        query += ",getdate()"
        query += ",1)"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getRentableIngresos(id_record As String) As DataSet
        query = " Select  p.pago_realizado,p.fecha_pago,p.notas "
        query += " from tb_productos_alquiler_pagos p"
        query += " where p.activo=1 And p.id_product= " + id_record
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getRentableInfo(id_record As String) As DataSet

        query = "Declare @egreso  money"
        query += " Select @egreso=sum(e.monto) "
        query += " from tb_productos_alquiler_egresos e"
        query += " where e.activo=1 And e.id_record=" + id_record

        query += " Declare @ingreso  money"
        query += " Select @ingreso= sum(p.pago_realizado)"
        query += " from tb_productos_alquiler_pagos p"
        query += " where p.activo=1 And p.id_product=" + id_record

        query += " Declare @pagoVencido  money"
        query += " Select "
        query += " @pagoVencido=sum(par.monto_pendiente)"
        query += " from tb_productos_alquiler_rentas par"
        query += " inner join tb_productos_alquiler pa On par.id_product = pa.id"
        query += " inner join tb_productos_alquiler_periodos pap On par.id_periodo = pap.id"
        query += " where par.activo = 1 And pa.id= " + id_record
        query += " And par.monto_pendiente > 0"
        query += " And cast(convert(varchar,par.fecha_inicio,101) as date) <= cast(convert(varchar,getdate(),101) as date)"

        query += " Declare @pagoPendiente  money"
        query += " Select "
        query += " @pagoPendiente=sum(par.monto_pendiente)"
        query += " from tb_productos_alquiler_rentas par"
        query += " inner join tb_productos_alquiler pa On par.id_product = pa.id"
        query += " inner join tb_productos_alquiler_periodos pap On par.id_periodo = pap.id"
        query += " where par.activo = 1 And pa.id= " + id_record
        query += " And par.monto_pendiente > 0"
        query += " And cast(convert(varchar,par.fecha_inicio,101) as date) > cast(convert(varchar,getdate(),101) as date)"

        query += " Select "
        query += " a.nombre"
        query += " ,a.descripcion"
        query += " ,a.clasificacion "
        query += " ,'$' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST(@egreso  AS MONEY), 1)) as egreso"
        query += " ,'$' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST(@ingreso  AS MONEY), 1)) as ingreso"
        query += " ,'$' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST(@pagoVencido  AS MONEY), 1)) as vencido"
        query += " ,'$' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST(@pagoPendiente  AS MONEY), 1)) as pendiente"
        query += " from tb_productos_alquiler a"
        query += " where a.id=" + id_record

        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function cargarPagosDeRenta(id_record As String) As DataSet
        query = "select * from tb_productos_alquiler_pagos where activo = 1 and id_renta = " + id_record
        query += " order by fecha_pago desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarRenta(id_record As String)
        query = "update tb_productos_alquiler_rentas set activo = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Function pagoDeRentaRecordData(id_pago As String) As DataSet
        query = "select * from tb_productos_alquiler_pagos where id = " + id_pago
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getRentableEgresos(id_record As String) As DataSet
        query = "select id,Concepto, Fecha, Monto, Comentario from tb_productos_alquiler_egresos where  activo=1 and id_record=" + id_record + " order by fecha desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub borrarEgresoRentable(id_record As String)
        query = " update tb_productos_alquiler_egresos set activo = 0 where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getRentableRentasPendientes(id_record As String) As DataSet
        query = " select "
        query += " 	par.id as id_renta"
        query += " 	,pap.id as id_periodo"
        query += " 	,pa.id as id_product"
        query += " 	,pa.nombre"
        query += " 	,pap.periodo"
        query += " 	,convert(varchar,par.fecha_inicio,101) as fecha_inicio"
        query += " 	,convert(varchar,par.fecha_final,101) as fecha_final"
        query += " 	,par.monto_pendiente"
        query += " 	,pap.arrendatario"
        query += " 	,pap.tel_arrendatario"
        query += " from tb_productos_alquiler_rentas par"
        query += " inner join tb_productos_alquiler pa on par.id_product = pa.id"
        query += " inner join tb_productos_alquiler_periodos pap on par.id_periodo = pap.id"
        query += " where par.activo = 1 and pa.id=" + id_record
        query += " and par.monto_pendiente > 0"
        query += " and cast(convert(varchar,par.fecha_inicio,101) as date) <= cast(convert(varchar,getdate(),101) as date)"
        query += " order by par.fecha_inicio"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarPagoDeRenta(id_pago As String, id_renta As String, monto_pago As String)
        query = "update tb_productos_alquiler_rentas set monto_pendiente = monto_pendiente + '" + monto_pago + "' where id = " + id_renta
        query += " update tb_productos_alquiler_pagos set activo = 0 where id = " + id_pago
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getRentableRentasPorCobrar(id_record As String) As DataSet
        query = " select "
        query += " 	par.id as id_renta"
        query += " 	,pap.id as id_periodo"
        query += " 	,pa.id as id_product"
        query += " 	,pa.nombre"
        query += " 	,pap.periodo"
        query += " 	,convert(varchar,par.fecha_inicio,101) as fecha_inicio"
        query += " 	,convert(varchar,par.fecha_final,101) as fecha_final"
        query += " 	,par.monto_pendiente"
        query += " 	,pap.arrendatario"
        query += " 	,pap.tel_arrendatario"
        query += " from tb_productos_alquiler_rentas par"
        query += " inner join tb_productos_alquiler pa on par.id_product = pa.id"
        query += " inner join tb_productos_alquiler_periodos pap on par.id_periodo = pap.id"
        query += " where par.activo = 1 and pa.id=" + id_record
        query += " and par.monto_pendiente > 0"
        query += " and cast(convert(varchar,par.fecha_inicio,101) as date) > cast(convert(varchar,getdate(),101) as date)"
        query += " order by par.fecha_inicio"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub editarRenta(id_record As String, monto_renta As String, pago_pendiente As String)
        query = "update tb_productos_alquiler_rentas set monto_original = " + monto_renta + ", monto_pendiente = " + pago_pendiente
        query += " where id = " + id_record
        db.ExecuteNonQuery(query)
    End Sub

    Public Sub desactivarPeriodosDeRenta(id_product As String)
        query = "update tb_productos_alquiler set disponible = 1 where id = " + id_product
        db.ExecuteNonQuery(query)

        query = "update tb_productos_alquiler_periodos set activo = 0, fecha_fin = getdate() where activo = 1 and id_product = " + id_product
        db.ExecuteNonQuery(query)
    End Sub

    Public Function crearRentaDePeriodo(id_product As String, id_periodo As String, fecha_inicio As String, monto_renta As String) As String
        query = "insert into tb_productos_alquiler_rentas (id_product,id_periodo,fecha_inicio,fecha_final"
        query += ",monto_original,monto_pendiente,activo) values ("
        query += "'" + id_product + "'"
        query += ",'" + id_periodo + "'"
        query += ",'" + fecha_inicio + "'"
        query += ",dateadd(dd,6,'" + fecha_inicio + "')"
        query += ",'" + monto_renta + "'"
        query += ",'" + monto_renta + "'"
        query += ",'1')"
        db.ExecuteNonQuery(query)

        Return db.Inserted_ID
    End Function

    Public Sub actualizarRegistroRenta(id_product As String, dia_corte As String, tel_arrendatario As String, monto_renta As String)
        tel_arrendatario = Replace(tel_arrendatario & "'", "'", "")
        query = "update tb_productos_alquiler_periodos set dia_corte = '" + dia_corte + "', tel_arrendatario = '" + tel_arrendatario + "', monto_renta = '" + monto_renta + "' where id_product = '" + id_product + "' and activo = 1"
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getLastRentaRecord(id_periodo As String) As DataSet
        query = "select top 1 *, dateadd(dd,1,fecha_final) as fecha_next from tb_productos_alquiler_rentas where activo = 1 "
        query += " and id_periodo = " + id_periodo + " order by id desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function generarReportePagosRentas(fecha_desde As String, fecha_hasta As String, id_product As String, clasificacion As String) As DataSet
        Dim q_fecha As String = ""
        Dim q_class As String = ""
        Dim q_product As String = ""

        If fecha_desde <> "" Then
            q_fecha = " and cast(convert(varchar,p.fecha_pago,101) as date) >= cast(convert(varchar,'" + fecha_desde + "',101) as date)"
            q_fecha += " and cast(convert(varchar,p.fecha_pago,101) as date) <= cast(convert(varchar,'" + fecha_hasta + "',101) as date)"
        End If

        If clasificacion <> "TODOS" Then
            q_class = " and pa.clasificacion = '" + clasificacion + "'"
        End If

        If id_product <> "TODOS" Then
            q_product = " and pa.id = " + id_product
        End If

        query = " select "
        query += " 	pa.nombre"
        query += " 	,pa.clasificacion"
        query += " 	,pap.arrendatario"
        query += " 	,par.monto_original"
        query += " 	,p.pago_realizado"
        query += " 	,p.usuario_pago"
        query += " 	,p.fecha_pago"
        query += " 	,p.metodo_pago"
        query += " 	,p.referencia"
        query += " 	,p.notas"
        query += " 	,convert(varchar,par.fecha_inicio,106) as f_inicio"
        query += " 	,convert(varchar,par.fecha_final,106) as f_final"
        query += " from tb_productos_alquiler_pagos p"
        query += " inner join tb_productos_alquiler_rentas par on p.id_renta = par.id"
        query += " inner join tb_productos_alquiler_periodos pap on par.id_periodo = pap.id"
        query += " inner join tb_productos_alquiler pa on par.id_product = pa.id"
        query += " where p.activo = 1"
        query += " and par.monto_pendiente = 0"
        query += q_product
        query += q_fecha
        query += q_class
        query += " order by p.fecha_pago desc, par.id, pap.id, pa.id"

        db.ExecuteQuery(query)
        Return db.dataSet

    End Function


#End Region

#Region "CUENTAS BANCOS"
    Public Function getClientesConCuentasBanco() As DataSet
        query = " select distinct"
        query += " 	c.rfc"
        query += " 	,c.name"
        query += " 	,c.id"
        query += " from tb_belvo_links l"
        query += " inner join tb_clientes c on l.id_cliente = c.id"
        query += " where l.active = 1 and c.active = 1"
        query += " and l.institution not like '%fiscal%'"
        query += " and c.clasificacion = 'Cliente'"
        query += " order by c.name"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getBelvoBankClientAccounts(rfc As String) As DataSet
        query = " select "
        query += " 	ba.id_link"
        query += " 	,ba.id_account"
        query += " 	,ba.institution"
        query += " 	,ba.institution_type"
        query += " 	,ba.type"
        query += " 	,ba.name"
        query += " 	,ba.number"
        query += " 	,ba.currency"
        query += " 	,ba.category"
        query += " 	,ba.balance"
        query += " from tb_belvo_accounts ba"
        query += " inner join tb_belvo_links bl on ba.id_link = bl.id_link"
        query += " inner join tb_clientes c on c.id = bl.id_cliente"
        query += " where bl.active = 1"
        query += " and ba.active = 1"
        query += " and c.active = 1"
        query += " and c.rfc = '" + rfc + "'"
        query += " order by bl.institution"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Function getClientIDbyLink(link) As String
        query = "select id_cliente from tb_belvo_links where id_link = '" + link + "'"
        db.ExecuteQuery(query)
        If db.rowsCount > 0 Then
            Return db.getData("id_cliente")
        Else
            Return "0"
        End If
    End Function

    Public Sub saveCuentas(userName As String, link As String, id_cliente As String, institution As String, balance As String, balance_type As String _
            , bank_product_id As String, category As String, currency As String, id_account As String, institution_type As String _
            , internal_identification As String, number As String, type As String, name As String)
        query = " insert into tb_belvo_accounts ("
        query += " 	[id_cliente]"
        query += " 	,[name]"
        query += " 	,[id_link]"
        query += " 	,[institution]"
        query += " 	,[created_by]"
        query += " 	,[created_at]"
        query += " 	,[balance]"
        query += " 	,[balance_type]"
        query += " 	,[bank_product_id]"
        query += " 	,[category]"
        query += " 	,[currency]"
        query += " 	,[id_account]"
        query += " 	,[institution_type]"
        query += " 	,[internal_identification]"
        query += " 	,[number]"
        query += " 	,[type]"
        query += " 	,[active])"
        query += " values ("
        query += " " + id_cliente
        query += " ,'" + name + "'"
        query += " ,'" + link + "'"
        query += " ,'" + institution + "'"
        query += " ,'" + userName + "'"
        query += " ,getdate()"
        query += " ,'" + balance + "'"
        query += " ,'" + balance_type + "'"
        query += " ,'" + bank_product_id + "'"
        query += " ,'" + category + "'"
        query += " ,'" + currency + "'"
        query += " ,'" + id_account + "'"
        query += " ,'" + institution_type + "'"
        query += " ,'" + internal_identification + "'"
        query += " ,'" + number + "'"
        query += " ,'" + type + "'"
        query += " ,1"
        query += " )"
        db.ExecuteNonQuery(query)
    End Sub

#End Region

#Region "BANCO MMENDOZA"

    Public Function getMovimientosCliente(id_cliente As String) As DataSet
        query = " select top 100"
        query += " 	id"
        query += " 	,case when type = 'D' then 'Deposito' else 'Retiro' end as tipo"
        query += " 	,FORMAT(AMOUNT,'C') AS monto"
        query += " 	,FORMAT(current_balance,'C') AS balance_original"
        query += " 	,FORMAT(new_balance,'C') AS balance_nuevo"
        query += " 	,convert(varchar(17),move_date,109) as fecha"
        query += " 	,metodo_pago"
        query += " 	,referencia"
        query += " from tb_banco_movimientos"
        query += " where active = 1 and id_client = " + id_cliente
        query += " order by id desc"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function


    Public Function getCurrentBalanceClientBancoMMendoza(id_cliente As String) As Object
        query = "select current_balance from tb_banco_clientes where id = " + id_cliente
        db.ExecuteQuery(query)
        Return db.getData("current_balance")
    End Function

    Public Sub nuevoRetiro(id_cliente As String, monto As String, referencia As String)
        query = " insert into tb_banco_movimientos (id_client,type,amount,current_balance,new_balance,move_date,active,referencia)"
        query += " select"
        query += " 	id"
        query += " 	,'R'"
        query += " 	,'" + monto + "'"
        query += " 	,current_balance"
        query += " 	,current_balance - '" + monto + "'"
        query += " 	,getdate()"
        query += " 	,1"
        query += " 	,'" + referencia + "'"
        query += " from tb_banco_clientes"
        query += " where id = " + id_cliente
        query += " "
        query += " update tb_banco_clientes set current_balance = current_balance - '" + monto + "' where id = " + id_cliente
        db.ExecuteNonQuery(query)
    End Sub


    Public Sub nuevoDeposito(id_cliente As String, monto As String, metodo_pago As String, referencia As String)
        query = " insert into tb_banco_movimientos (id_client,type,amount,current_balance,new_balance,move_date,active,metodo_pago,referencia)"
        query += " select"
        query += " 	id"
        query += " 	,'D'"
        query += " 	,'" + monto + "'"
        query += " 	,current_balance"
        query += " 	,current_balance + '" + monto + "'"
        query += " 	,getdate()"
        query += " 	,1"
        query += " 	,'" + metodo_pago + "'"
        query += " 	,'" + referencia + "'"
        query += " from tb_banco_clientes"
        query += " where id = " + id_cliente
        query += " "
        query += " update tb_banco_clientes set current_balance = current_balance + '" + monto + "' where id = " + id_cliente
        db.ExecuteNonQuery(query)
    End Sub

    Public Function getClientesBancoMmendoza() As DataSet
        query = "select *, FORMAT(current_balance,'C') as current_balance_f from tb_banco_clientes where active = 1"
        db.ExecuteQuery(query)
        Return db.dataSet
    End Function

    Public Sub eliminarClienteBancoMmendoza(id_cliente As String)
        query = "update tb_banco_clientes set active = 0 where id = " + id_cliente
        db.ExecuteNonQuery(query)
    End Sub

    Public Function crearClienteBancoMmendoza(name As String, user_name As String, password As String, monto As String) As String
        name = Replace(name, "'", "")
        user_name = Replace(user_name, "'", "")
        password = Replace(password, "'", "")

        query = "insert into tb_banco_clientes (name,user_name,password,current_balance,created_date,active) values ("
        query += "'" + name + "'"
        query += ",'" + user_name + "'"
        query += ",'" + password + "'"
        query += ",'" + monto + "'"
        query += ",getdate(),1)"
        db.ExecuteNonQuery(query)
        Return db.Inserted_ID
    End Function



#End Region




End Class

