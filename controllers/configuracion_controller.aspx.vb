Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Windows.Controls
Imports System.Xml
Imports filesMmendoza
Imports Microsoft.SqlServer.Server
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports OfficeOpenXml
Imports OfficeOpenXml.ExcelErrorValue
Imports OfficeOpenXml.Style


Partial Class controllers_configuracion_controller
    Inherits System.Web.UI.Page
    Public exec As New global_exec()
    Public html As New html_constructor()
    Public json As New Json()
    Public db As New sqlConn()
    Public emailSvc As New email_mngr()
    Public ds As DataSet



    Dim _METHOD As String
    Dim userName As String
    Dim pageName As String
    Dim id_user As String
    Dim id_record As String
    Dim nombre As String
    Dim puesto As String
    Dim perfil As String
    Dim password As String
    Dim password2 As String
    Dim apellido_p As String
    Dim apellido_m As String
    Dim email As String
    Dim usuario As String
    Dim myPage As String
    Dim userFunction As String
    Dim token As String
    Dim telefono As String
    Dim comentario As String


    Dim id As String
    Dim titulo As String
    Dim descripcion As String
    Dim parrafo1 As String
    Dim parrafo2 As String
    Dim parrafo3 As String
    Dim parrafo4 As String
    Dim paginaweb As String
    Dim cliente As String
    Dim prospecto As String
    Dim tipo As String
    Dim opcion As String
    Dim fileExt1 As String
    Dim fileExt2 As String
    Dim fileExt3 As String


    Dim rfc As String
    Dim email1 As String
    Dim email2 As String
    Dim email3 As String
    Dim ciec As String
    Dim fiel As String
    Dim whatsAppAlias As String
    Dim wwtelefono As String
    Dim hfc As HttpFileCollection
    Dim fechaArchivo As String
    Dim clasificacion As String
    Dim archivo1 As String
    Dim archivo2 As String

    Dim periodo As String
    Dim ingreso As String
    Dim inicio As String
    Dim fin As String
    Dim clave As String
    Dim facturasData As String
    Dim qry As String
    Dim tableName As String
    Dim tipoArchivos As String

    Private Sub controllers_configuracion_controller_Load(sender As Object, e As EventArgs) Handles Me.Load
        _getParams()

        If _METHOD = "loginUser" Then
            loginUser()
        ElseIf _METHOD = "loginClient" Then
            loginClient()
        ElseIf _METHOD = "logout" Then
            logout()
        Else
            If exec.isValidEmployeeToken(userName, token) Then
                Select Case _METHOD
                    Case "checkPageAccess"
                        checkPageAccess()
                    Case "cargarListaDeEmpleados"
                        cargarListaDeEmpleados()
                    Case "eliminarEmpleado"
                        eliminarEmpleado()
                    Case "crearEmpleado"
                        crearEmpleado()
                    Case "getEmpleadoGeralInfo"
                        getEmpleadoGeralInfo()
                    Case "getEmpleadoPageAcceses"
                        getEmpleadoPageAcceses()
                    Case "eliminarAccesoAPagina"
                        eliminarAccesoAPagina()
                    Case "cargarEmpleadoNoAccessPages"
                        cargarEmpleadoNoAccessPages()
                    Case "addPageAccessToEmpleado"
                        addPageAccessToEmpleado()
                    Case "getEmpleadoFunctionAcceses"
                        getEmpleadoFunctionAcceses()
                    Case "eliminarAccesoAFuncion"
                        eliminarAccesoAFuncion()
                    Case "cargarEmpleadoNoAccessFunctions"
                        cargarEmpleadoNoAccessFunctions()
                    Case "addFunctionAccessToEmpleado"
                        addFunctionAccessToEmpleado()
                    Case "actualizarEmpleado"
                        actualizarEmpleado()
                    Case "actualizarPassword"
                        actualizarPassword()
                    Case "cargarListaDeClientes"
                        cargarListaDeClientes()
                    Case "eliminarCliente"
                        eliminarCliente()
                    Case "getClienteGeralInfo"
                        getClienteGeralInfo()
                    Case "actualizarCliente"
                        actualizarCliente()
                    Case "crearCliente"
                        crearCliente()
                    Case "subirArchivo"
                        subirArchivo()
                    Case "getArchivos"
                        getArchivos()
                    Case "bajarArchivo"
                        bajarArchivo()
                    Case "borrarArchivo"
                        borrarArchivo()
                    Case "crearNoticia"
                        crearNoticia()
                    Case "actualizarPerfilEmpleado"
                        actualizarPerfilEmpleado()
                    Case "cargarListaDeNoticias"
                        cargarListaDeNoticias()
                    Case "getNoticiaGeralInfo"
                        getNoticiaGeralInfo()
                    Case "eliminarNotificacion"
                        eliminarNotificacion()
                    Case "crearNoticiaportada"
                        crearNoticiaportada()
                    Case "NewPasswordRFC"
                        NewPasswordRFC()
                    Case "subirArchivoXML"
                        subirArchivoXML()
                    Case "cargarReporteXML"
                        cargarReporteXML()
                    Case "cargarselectXML"
                        cargarselectXML()
                    Case "cargarReporteXMLIngreso"
                        cargarReporteXMLIngreso()
                    Case "serviciosfinancieros_general"
                        serviciosfinancieros_general()
                    Case "serviciosfinancieros_detallesTabla"
                        serviciosfinancieros_detallesTabla()
                    Case "serviciosfinancieros_detallesGrafica"
                        serviciosfinancieros_detallesGrafica()
                    Case "serviciosfinancieros_detallesGraficaEmisor"
                        serviciosfinancieros_detallesGraficaEmisor()
                    Case "serviciosfinancieros_GraficaPorcentajeIngreso"
                        serviciosfinancieros_GraficaPorcentajeIngreso()
                    Case "serviciosfinancieros_clasificacion"
                        serviciosfinancieros_clasificacion()
                    Case "serviciosfinancieros_general_detallesGrafica"
                        serviciosfinancieros_general_detallesGrafica()
                    Case "getClientDataByIDK"
                        getClientDataByIDK()
                    Case "generarCuadros"
                        generarCuadros()
                    Case "generarComplementos"
                        generarComplementos()
                    Case "getMyQuery"
                        getMyQuery()
                    Case "execMyQuery"
                        execMyQuery()
                    Case "subirArchivos"
                        subirArchivos()
                    Case "getDashboardMainData"
                        getDashboardMainData()
                End Select
            Else

                If _METHOD = "restorePasswordRFC" Then
                    restorePasswordRFC()
                ElseIf _METHOD = "restorePasswordUsuario" Then
                    restorePasswordUsuario()
                ElseIf _METHOD = "contacto" Then
                    contacto()
                ElseIf _METHOD = "cargarListaDeNoticiasDefault" Then
                    cargarListaDeNoticiasDefault()
                ElseIf _METHOD = "consultar_notificacion" Then
                    consultar_notificacion()
                ElseIf _METHOD = "cargarListaDeNotificaciones" Then
                    cargarListaDeNotificaciones()
                ElseIf _METHOD = "perfilImagen" Then
                    perfilImagen()
                ElseIf _METHOD = "actualizarContrasenaCliente" Then
                    actualizarContrasenaCliente()
                ElseIf _METHOD = "cargarselectXML_cliente" Then
                    cargarselectXML_cliente()
                ElseIf _METHOD = "cargarReporteXML_cliente" Then
                    cargarReporteXML_cliente()
                ElseIf _METHOD = "cargarReporteXMLIngreso_cliente" Then
                    cargarReporteXMLIngreso_cliente()

                ElseIf _METHOD = "getClienteGeralInfoCliente" Then
                    getClienteGeralInfoCliente()

                ElseIf _METHOD = "serviciosfinancieros_generalCliente" Then
                    serviciosfinancieros_generalCliente()

                ElseIf _METHOD = "serviciosfinancieros_detallesTabla" Then
                    serviciosfinancieros_detallesTabla()
                ElseIf _METHOD = "serviciosfinancieros_detallesGrafica" Then
                    serviciosfinancieros_detallesGrafica()
                ElseIf _METHOD = "serviciosfinancieros_detallesGraficaEmisor" Then
                    serviciosfinancieros_detallesGraficaEmisor()
                ElseIf _METHOD = "serviciosfinancieros_GraficaPorcentajeIngreso" Then
                    serviciosfinancieros_GraficaPorcentajeIngreso()
                ElseIf _METHOD = "serviciosfinancieros_general_detallesGrafica" Then
                    serviciosfinancieros_general_detallesGrafica()
                Else
                    Response.StatusCode = 401
                End If

            End If
        End If
    End Sub

    'Private Sub subirArchivos()
    '    If exec.userHasFunctionAccess(userName, "admin_archivos") Then
    '        Dim filename, googleFileName, badFiles As String
    '        Dim ext As String

    '        If hfc.Count > 0 Then
    '            badFiles = ""
    '            Dim fileupload As fileClassGoogle = New fileClassGoogle()
    '            'fileupload.auth_init()
    '            For i = 0 To hfc.Count - 1
    '                Dim pf As HttpPostedFile = hfc(i)
    '                ext = Path.GetExtension(pf.FileName).ToLower()
    '                filename = Path.GetFileNameWithoutExtension(pf.FileName).ToUpper()
    '                ext = ext.Remove(0, 1)

    '                If ext.ToUpper() = "PDF" Then
    '                    ds = exec.getClientDataByRFC(filename)
    '                    If ds.Tables(0).Rows.Count > 0 Then
    '                        id_user = ds.Tables(0).Rows(0)("id").ToString()

    '                        googleFileName = filename + "_" + tipoArchivos + "." + ext

    '                        Dim fs As Stream = pf.InputStream

    '                        Dim br As New BinaryReader(fs)
    '                        Dim bytes As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
    '                        Dim base64String As String = Convert.ToBase64String(bytes)

    '                        Dim fsGoole As MemoryStream = New MemoryStream(Convert.FromBase64String(base64String))
    '                        fileupload.update(fsGoole, id_user, googleFileName)

    '                        fileupload.Run().Wait()
    '                        Dim downloadUrl As String = fileupload.getdownloadUrl()

    '                        exec.subirArchivosParaAPI(id_user, googleFileName, downloadUrl, tipoArchivos)
    '                        'exec.subirArchivoBase64(newID, base64String)
    '                    Else
    '                        badFiles += pf.FileName + ", "
    '                    End If
    '                End If
    '            Next
    '            If badFiles = "" Then
    '                Response.Write("ok")
    '            Else
    '                Response.Write(html.errorLabel("Los siguientes archivos no tienen el formato correcto de un RFC valido dentro del sistema: " + badFiles))
    '            End If
    '        End If
    '    Else
    '        Response.StatusCode = 403
    '    End If
    'End Sub

    Private Sub subirArchivos()
        Dim baseURL As String = "https://www.consultoresyasesoresmmendoza.com/"

        Dim tipoPath As String
        If tipoArchivos = "OPINION" Then
            tipoPath = "files/OC/"
        ElseIf tipoArchivos = "CONSTANCIA" Then
            tipoPath = "files/CSF/"
        End If

        If hfc.Count > 0 Then
            Dim sPath As String = System.Web.Hosting.HostingEnvironment.MapPath("~/" + tipoPath)
            If Not Directory.Exists(sPath) Then
                Directory.CreateDirectory(sPath)
            End If
            For i = 0 To hfc.Count - 1
                Dim rfcFile As String = Path.GetFileNameWithoutExtension(hfc(i).FileName)
                Dim dsRFC As DataSet = exec.getIDByRFC(rfcFile)
                If dsRFC.Tables.Count = 0 OrElse dsRFC.Tables(0).Rows.Count = 0 Then
                    ' Skip this file if no ID is found
                    Continue For
                End If
                Dim fileName As String = rfcFile + "_" + tipoArchivos + ".pdf"
                Dim fileURL As String = baseURL + tipoPath + fileName
                Dim rfcID As String = exec.getIDByRFC(rfcFile).Tables(0).Rows(0)("id").ToString()

                Dim pf As HttpPostedFile = hfc(i)
                Dim savePath As String = Path.Combine(sPath, fileName)
                pf.SaveAs(savePath)
                exec.subirArchivosParaAPI(rfcID, fileName, fileURL, tipoArchivos)
            Next
            Response.Write("ok")
        End If
    End Sub

    Private Sub execMyQuery()
        exec.execMyQuery(qry)
        Response.Write("ok")
    End Sub

    Private Sub getMyQuery()
        ds = exec.getMyQuery(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.buildDataTableQuery(ds, tableName))
        Else
            Response.Write(html.errorLabel("no data"))
        End If

    End Sub

    'Envio de información de contacto del sitio web https://consultoresyasesoresmmendoza.com/landing/Default.aspx
    Private Sub contacto()

        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/nuevoContacto.html"))
        body = reader.ReadToEnd
        body = body.Replace("{nombre}", nombre)
        body = body.Replace("{email}", email)
        body = body.Replace("{telefono}", telefono)
        body = body.Replace("{comentario}", comentario)

        emailSvc.sendEmail("admin@consultoresyasesoresmmendoza.com", "Nuevo contacto", body)
        emailSvc.sendEmail("consultores.mmendoza@gmail.com", "Nuevo contacto", body)

        Response.Write("ok")

    End Sub

#Region "Empleados"

    Private Sub restorePasswordUsuario()

        ds = exec.restorePasswordUsuario(rfc)

        If ds.Tables(0).Rows.Count = 0 Then
            Response.Write("bad")
        Else

            Dim email, password, empleado, usuario As String
            email = ds.Tables(0).Rows(0)("email").ToString()
            password = ds.Tables(0).Rows(0)("password").ToString()
            empleado = ds.Tables(0).Rows(0)("empleado").ToString()
            usuario = ds.Tables(0).Rows(0)("usuario").ToString()

            Dim body As String = String.Empty
            Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/recuperarContrasena.html"))
            body = reader.ReadToEnd
            body = body.Replace("{password}", password)
            body = body.Replace("{empleado}", empleado)
            body = body.Replace("{usuario}", usuario)

            If email <> "" Then emailSvc.sendEmail(email, "Recuperar contraseña", body)

            Response.Write("ok")
        End If

    End Sub

    Private Sub actualizarPassword()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            exec.actualizarPassword(usuario, password)
            exec.logout(usuario)

            exec.salvarLog(userName, "Se actualizó el password del usuario: " + usuario)

            '////////////////////////////////////////////////////////////////////////////////////////////

            Dim body As String = String.Empty
            Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/recuperarContrasena.html"))
            body = reader.ReadToEnd
            body = body.Replace("{password}", password)
            body = body.Replace("{empleado}", userName)
            body = body.Replace("{usuario}", usuario)

            If email <> "" Then emailSvc.sendEmail(email, "Recuperar contraseña", body)

            '////////////////////////////////////////////////////////////////////////////////////////////

            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub actualizarEmpleado()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            exec.actualizarEmpleado(nombre, apellido_p, apellido_m, puesto, perfil, email, usuario)
            exec.salvarLog(userName, "Se actualizó el usuario: " + usuario)

            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub actualizarPerfilEmpleado()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            Dim user_id As String = exec.getEmpleadoIDbyUsername(usuario)
            addDefaultAccessPerfil(user_id, usuario, perfil)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub loginUser()
        Dim idUser As String = exec.verifyUserCredentials(usuario, password)
        If idUser = "0" Then
            Response.Write("bad")
        Else
            Dim token As String = Replace(Replace(exec.CreateNewSalt(31), "+", "p"), "-", "m")
            exec.saveEmpleadoToken(idUser, token)
            Response.Write(token)
        End If
    End Sub

    Private Sub addFunctionAccessToEmpleado()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            ds = exec.getEmpleadoFunctionAccessByFunction(userFunction, id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim id As String = ds.Tables(0).Rows(0)("id").ToString()
                exec.reactivateEmpleadoFunctionAccess(id)
            Else
                exec.addFunctionAccessToEmpleado(id_user, userFunction)
            End If

            exec.salvarLog(userName, "Se agrego acceso de función: " + userFunction + " a empleado:" + id_user)

            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub getEmpleadoFunctionAcceses()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            ds = exec.getUserFunctionAcceses(id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderUserFunctionAccesesTable(ds))
            Else
                Response.Write(html.errorLabel("El usuario no tiene acceso a ninguna función del sistema"))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub addPageAccessToEmpleado()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            ds = exec.getEmpleadoPageAccessByPage(myPage, id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim id As String = ds.Tables(0).Rows(0)("id").ToString()
                exec.reactivateEmpleadoPageAccess(id)
            Else
                exec.addPageAccessToEmpleado(id_user, myPage)
            End If

            exec.salvarLog(userName, "Se agrego acceso de página: " + myPage + " a empleado:" + id_user)

            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarEmpleadoNoAccessPages()
        ds = exec.cargarEmpleadoNoAccessPages(id_user)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.datasetToSelect(ds, "ddl_page", "page_code", "pagename"))
        End If
    End Sub

    Private Sub cargarEmpleadoNoAccessFunctions()
        ds = exec.cargarEmpleadoNoAccessFunctions(id_user)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.datasetToSelect(ds, "ddl_function", "function_code", "functionname"))
        End If
    End Sub

    Private Sub eliminarAccesoAPagina()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            exec.eliminarAccesoAPagina(id_record)
            exec.salvarLog(userName, "Se eliminó el acceso a la página (" + id_record + ") del usuario " + id_user + "")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarAccesoAFuncion()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            exec.eliminarAccesoAFuncion(id_record)
            exec.salvarLog(userName, "Se eliminó el acceso a la función (" + id_record + ") del usuario " + id_user + "")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getEmpleadoPageAcceses()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            ds = exec.getUserPageAcceses(id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderUserPageAccesesTable(ds))
            Else
                Response.Write(html.errorLabel("El usuario no tiene acceso a ninguna página del sistema"))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub getEmpleadoGeralInfo()
        If exec.userHasFunctionAccess(userName, "editar_usuarios") Then
            ds = exec.getEmpleadoGeralInfo(id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub crearEmpleado()
        If exec.userHasFunctionAccess(userName, "crear_usuarios") Then
            If exec.existEmpleado(usuario) Then
                Response.Write(html.errorLabel("Nombre de usuario ya existente"))
            Else
                Dim user_id As String = exec.crearEmpleado(nombre, apellido_p, apellido_m, puesto, perfil, email, usuario, password)
                exec.salvarLog(userName, "Se creó el usuario: " + usuario)
                addDefaultAccessPerfil(user_id, usuario, perfil)
                Dim empleado As String = nombre + " " + apellido_p + " " + apellido_m

                Dim body As String = String.Empty
                Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/recuperarContrasena.html"))
                body = reader.ReadToEnd
                body = body.Replace("{password}", password)
                body = body.Replace("{empleado}", empleado)
                body = body.Replace("{usuario}", usuario)

                If email <> "" Then emailSvc.sendEmail(email, "Bienvenido a Consultores MMendoza", body)

                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub addDefaultAccessPerfil(user_id As String, usuario As String, perfil As String)
        exec.removeAllPagesForUser(usuario)
        exec.removeAllFunctionsForUser(usuario)

        Select Case perfil
            Case "Administrador"
                exec.addPageAccessToEmpleado(user_id, "usuarios")
                exec.addPageAccessToEmpleado(user_id, "clientes")
                exec.addPageAccessToEmpleado(user_id, "noticias")
                exec.addPageAccessToEmpleado(user_id, "cobranza")
                exec.addPageAccessToEmpleado(user_id, "rentables")

                exec.addFunctionAccessToEmpleado(user_id, "administrar_empleados")
                exec.addFunctionAccessToEmpleado(user_id, "administrar_clientes")
                exec.addFunctionAccessToEmpleado(user_id, "crear_usuarios")
                exec.addFunctionAccessToEmpleado(user_id, "editar_usuarios")
                exec.addFunctionAccessToEmpleado(user_id, "eliminar_usuarios")
                exec.addFunctionAccessToEmpleado(user_id, "crear_clientes")
                exec.addFunctionAccessToEmpleado(user_id, "editar_clientes")
                exec.addFunctionAccessToEmpleado(user_id, "eliminar_clientes")
                exec.addFunctionAccessToEmpleado(user_id, "admin_archivos")
                exec.addFunctionAccessToEmpleado(user_id, "viz_pagos")
                exec.addFunctionAccessToEmpleado(user_id, "crear_cobros")
                exec.addFunctionAccessToEmpleado(user_id, "crear_noticias")
                exec.addFunctionAccessToEmpleado(user_id, "editar_noticias")
                exec.addFunctionAccessToEmpleado(user_id, "eliminar_noticias")
                exec.addFunctionAccessToEmpleado(user_id, "admin_rentables")
            Case "Archivo"
                exec.addPageAccessToEmpleado(user_id, "clientes")

                exec.addFunctionAccessToEmpleado(user_id, "editar_clientes")
                exec.addFunctionAccessToEmpleado(user_id, "admin_archivos")
            Case "Cobranza"
                exec.addPageAccessToEmpleado(user_id, "clientes")
                exec.addPageAccessToEmpleado(user_id, "cobranza")
                exec.addPageAccessToEmpleado(user_id, "rentables")

                exec.addFunctionAccessToEmpleado(user_id, "editar_clientes")
                exec.addFunctionAccessToEmpleado(user_id, "viz_pagos")
                exec.addFunctionAccessToEmpleado(user_id, "crear_cobros")
                exec.addFunctionAccessToEmpleado(user_id, "admin_rentables")
            Case "Editor"
                exec.addPageAccessToEmpleado(user_id, "noticias")

                exec.addFunctionAccessToEmpleado(user_id, "crear_noticias")
                exec.addFunctionAccessToEmpleado(user_id, "editar_noticias")
                exec.addFunctionAccessToEmpleado(user_id, "eliminar_noticias")
            Case Else

        End Select
    End Sub

    Private Sub eliminarEmpleado()
        If exec.userHasFunctionAccess(userName, "eliminar_usuarios") Then
            ds = exec.getEmployeeDataByID(id_user)
            Dim usuarioEliminado As String = ds.Tables(0).Rows(0)("username").ToString()
            If usuarioEliminado.ToUpper() = "ADMIN" Then
                Response.StatusCode = 403
            ElseIf usuarioEliminado.ToUpper() = userName.ToUpper() Then
                Response.Write("same")
            Else
                exec.eliminarEmpleado(id_user, usuarioEliminado, userName)

                exec.salvarLog(userName, "Se eliminó el usuario " + usuarioEliminado + "")

                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarListaDeEmpleados()
        If exec.userHasFunctionAccess(userName, "administrar_empleados") Then
            ds = exec.cargarListaDeEmpleados()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderEmpleadosTable(ds))
            Else
                Response.Write(html.errorLabel("No existen usuarios activos en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Public Sub logout()
        exec.logout(userName)
    End Sub

    Private Sub checkPageAccess()
        pageName = Request("pageName")
        If Not exec.userHasPageAccess(userName, pageName) Then
            Response.Write("no-access")
        End If
    End Sub

#End Region

#Region "Clientes"

    Private Sub loginClient()
        Dim idUser As String = exec.verifyClientCredentials(usuario, password)
        If idUser = "0" Then
            Response.Write("bad")
        Else

            Dim token As String = Replace(Replace(exec.CreateNewSalt(31), "+", "p"), "-", "m")
            exec.saveClienteToken(idUser, token)

            ds = exec.miperfil(idUser, token)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If

        End If
    End Sub

    Private Sub restorePasswordRFC()

        ds = exec.restorePasswordRFC(rfc)

        If ds.Tables(0).Rows.Count = 0 Then
            Response.Write("bad")
        Else

            Dim email1, email2, email3, password, rfc As String
            email1 = ds.Tables(0).Rows(0)("email1").ToString()
            email2 = ds.Tables(0).Rows(0)("email2").ToString()
            email3 = ds.Tables(0).Rows(0)("email3").ToString()
            password = ds.Tables(0).Rows(0)("password").ToString()
            rfc = ds.Tables(0).Rows(0)("rfc").ToString()

            Dim body As String = String.Empty
            Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/recuperarContrasena.html"))
            body = reader.ReadToEnd
            body = body.Replace("{password}", password)
            body = body.Replace("{empleado}", "")
            body = body.Replace("{usuario}", rfc)

            If email1 <> "" Then emailSvc.sendEmail(email1, "Recuperar contraseña", body)
            If email2 <> "" Then emailSvc.sendEmail(email2, "Recuperar contraseña", body)
            If email3 <> "" Then emailSvc.sendEmail(email3, "Recuperar contraseña", body)

            Response.Write("ok")
        End If

    End Sub

    Private Sub NewPasswordRFC()

        ds = exec.getClienteGeralInfo(id_user)

        If ds.Tables(0).Rows.Count = 0 Then
            Response.Write("bad")
        Else

            Dim email1, email2, email3, password, rfc As String
            rfc = ds.Tables(0).Rows(0)("rfc").ToString()
            ds = exec.restorePasswordRFC(rfc)

            If ds.Tables(0).Rows.Count = 0 Then
                Response.Write("bad")
            Else

                email1 = ds.Tables(0).Rows(0)("email1").ToString()
                email2 = ds.Tables(0).Rows(0)("email2").ToString()
                email3 = ds.Tables(0).Rows(0)("email3").ToString()
                password = ds.Tables(0).Rows(0)("password").ToString()


                Dim body As String = String.Empty
                Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/recuperarContrasena.html"))
                body = reader.ReadToEnd
                body = body.Replace("{password}", password)
                body = body.Replace("{empleado}", "")
                body = body.Replace("{usuario}", rfc)

                If email1 <> "" Then emailSvc.sendEmail(email1, "Bienvenido a Consultores MMendoza", body)
                If email2 <> "" Then emailSvc.sendEmail(email2, "Bienvenido a Consultores MMendoza", body)
                If email3 <> "" Then emailSvc.sendEmail(email3, "Bienvenido a Consultores MMendoza", body)

                Response.Write("ok")
            End If
        End If

    End Sub

    Private Sub cargarListaDeClientes()
        If exec.userHasPageAccess(userName, "clientes") Then
            ds = exec.cargarListaDeClientes()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderClientesTable(ds))
            Else
                Response.Write(html.errorLabel("No existen clientes activos en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub eliminarCliente()
        If exec.userHasFunctionAccess(userName, "eliminar_clientes") Then
            ds = exec.getClientDataByID(id_user)
            Dim clienteEliminado As String = ds.Tables(0).Rows(0)("rfc").ToString()
            If clienteEliminado.ToUpper() = "ADMIN" Then
                Response.StatusCode = 403
            ElseIf clienteEliminado.ToUpper() = userName.ToUpper() Then
                Response.Write("same")
            Else
                exec.eliminarCliente(id_user, clienteEliminado, userName)

                exec.salvarLog(userName, "Se eliminó el cliente " + clienteEliminado + "")

                Response.Write("ok")
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub getClienteGeralInfo()
        If exec.userHasFunctionAccess(userName, "editar_clientes") Or exec.userHasFunctionAccess(userName, "admin_archivos") Then
            ds = exec.getClienteGeralInfo(id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub getClienteGeralInfoCliente()
        ds = exec.getClienteGeralInfoCliente(userName)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(json.Serialize(ds))
        End If
    End Sub

    Private Async Function actualizarCliente() As Task
        If exec.userHasFunctionAccess(userName, "editar_clientes") Then

            If exec.existCliente(rfc, id_user) And rfc <> "" Then
                Response.Write(html.errorLabel("El cliente con RFC " + rfc + " ya existe"))
            Else
                ' --- Start: Handle file uploads ---
                Dim keyFilePath As String = String.Empty
                Dim cerFilePath As String = String.Empty
                Dim baseSavePath As String = "~/files/FIELES/"

                If hfc IsNot Nothing Then
                    ' Create a directory for the client if it doesn't exist
                    Dim clientDirectoryPath As String = System.Web.Hosting.HostingEnvironment.MapPath(baseSavePath & rfc & "/")
                    If Not Directory.Exists(clientDirectoryPath) Then
                        Directory.CreateDirectory(clientDirectoryPath)
                    End If

                    ' Handle .key file
                    Dim keyFile As HttpPostedFile = hfc("keyFile")
                    If keyFile IsNot Nothing AndAlso keyFile.ContentLength > 0 Then
                        ' Use RFC in filename for clarity, ensure RFC is safe for filenames or sanitize it
                        Dim keyFileName As String = Path.GetInvalidFileNameChars().Aggregate(rfc, Function(current, c) current.Replace(c.ToString(), String.Empty)) & ".key"
                        Dim fullKeyPath As String = Path.Combine(clientDirectoryPath, keyFileName)
                        keyFile.SaveAs(fullKeyPath)
                        keyFilePath = baseSavePath & rfc & "/" & keyFileName ' Store relative path or full path as needed
                        ' TODO: Consider saving keyFilePath to the database
                    End If
                    ' Handle .cer file
                    Dim cerFile As HttpPostedFile = hfc("cerFile")
                    If cerFile IsNot Nothing AndAlso cerFile.ContentLength > 0 Then
                        Dim cerFileName As String = Path.GetInvalidFileNameChars().Aggregate(rfc, Function(current, c) current.Replace(c.ToString(), String.Empty)) & ".cer"
                        Dim fullCerPath As String = Path.Combine(clientDirectoryPath, cerFileName)
                        cerFile.SaveAs(fullCerPath)
                        cerFilePath = baseSavePath & rfc & "/" & cerFileName ' Store relative path or full path as needed
                        ' TODO: Consider saving cerFilePath to the database
                    End If
                End If
                If Not String.IsNullOrWhiteSpace(keyFilePath) And Not String.IsNullOrWhiteSpace(cerFilePath) Then
                    Dim res As String = UploadFileWithFormData(keyFilePath, cerFilePath, rfc, fiel).GetAwaiter().GetResult()
                    exec.actualizarClienteFull(nombre, rfc, email1, email2, email3, clasificacion, id_user, whatsAppAlias, wwtelefono, ciec, fiel, keyFilePath, cerFilePath)
                    exec.salvarLog(userName, "Se actualizó el cliente: " + id_user)

                    If (password = "1") Then
                        restorePasswordRFC()
                    End If
                    res = res & "ok"
                    Response.Write(res)
                Else
                    exec.actualizarCliente(nombre, rfc, email1, email2, email3, clasificacion, id_user, whatsAppAlias, wwtelefono, ciec, fiel)
                    exec.salvarLog(userName, "Se actualizó el cliente: " + id_user)

                    If (password = "1") Then
                        restorePasswordRFC()
                    End If
                    Response.Write("ok")
                End If
                'Response.Write("ok")
            End If

                Else
            Response.StatusCode = 403
        End If
    End Function

    Async Function UploadFileWithFormData(keyFilePathRelative As String, cerFilePathRelative As String, rfcValue As String, contrasenaValue As String) As Task(Of String)
        Dim apiUrl As String = "https://sistema.bovedafacturalo.com/api/addFiel"
        Dim cerFilePath As String = Server.MapPath(cerFilePathRelative)
        Dim keyFilePath As String = Server.MapPath(keyFilePathRelative)

        Try
            Using client As New HttpClient()
                Using content As New MultipartFormDataContent()
                    ' Add files
                    Dim cerFileBytes As Byte() = File.ReadAllBytes(cerFilePath)
                    Dim cerFileContent As New ByteArrayContent(cerFileBytes)
                    cerFileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream")
                    content.Add(cerFileContent, "cerFiel", Path.GetFileName(cerFilePath))

                    Dim keyFileBytes As Byte() = File.ReadAllBytes(keyFilePath)
                    Dim keyFileContent As New ByteArrayContent(keyFileBytes)
                    keyFileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream")
                    content.Add(keyFileContent, "keyFiel", Path.GetFileName(keyFilePath))

                    ' Add other form data
                    content.Add(New StringContent(rfcValue), "rfc")
                    content.Add(New StringContent(contrasenaValue), "contrasena")
                    content.Add(New StringContent("6831c74f-6209-40b8-94f6-dbbe07f06f16"), "apiKey")
                    content.Add(New StringContent(GetInitialDate()), "fInicial")
                    content.Add(New StringContent(GetFinalDate()), "fFinal")
                    content.Add(New StringContent("1"), "automatico")

                    Dim response As HttpResponseMessage = Await client.PostAsync(apiUrl, content)
                    Dim responseString As String = Await response.Content.ReadAsStringAsync()
                    If responseString.Contains("200") Then
                        Return "ok"
                    Else
                        Return ""
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("Error: " & ex.Message)
        End Try
    End Function
    Public Function GetInitialDate() As String
        Dim currentYear As Integer = DateTime.Now.Year
        Dim initialYear As Integer = currentYear - 5
        Return $"{initialYear}-01-01" ' Format: yyyy-MM-dd
    End Function

    ' Returns today's date in yyyy-MM-dd format
    Public Function GetFinalDate() As String
        Return DateTime.Now.ToString("yyyy-MM-dd")
    End Function
    Private Sub crearCliente()
        If exec.userHasFunctionAccess(userName, "crear_clientes") Then
            If exec.existCliente(rfc) And rfc <> "" Then
                Response.Write(html.errorLabel("El cliente con RFC " + rfc + " ya existe"))
            Else
                ' --- Start: Handle file uploads ---
                Dim keyFilePath As String = String.Empty
                Dim cerFilePath As String = String.Empty
                Dim baseSavePath As String = "~/files/FIELES/"

                If hfc IsNot Nothing Then
                    ' Create a directory for the client if it doesn't exist
                    Dim clientDirectoryPath As String = System.Web.Hosting.HostingEnvironment.MapPath(baseSavePath & rfc & "/")
                    If Not Directory.Exists(clientDirectoryPath) Then
                        Directory.CreateDirectory(clientDirectoryPath)
                    End If

                    ' Handle .key file
                    Dim keyFile As HttpPostedFile = hfc("keyFile")
                    If keyFile IsNot Nothing AndAlso keyFile.ContentLength > 0 Then
                        ' Use RFC in filename for clarity, ensure RFC is safe for filenames or sanitize it
                        Dim keyFileName As String = Path.GetInvalidFileNameChars().Aggregate(rfc, Function(current, c) current.Replace(c.ToString(), String.Empty)) & ".key"
                        Dim fullKeyPath As String = Path.Combine(clientDirectoryPath, keyFileName)
                        keyFile.SaveAs(fullKeyPath)
                        keyFilePath = baseSavePath & rfc & "/" & keyFileName ' Store relative path or full path as needed
                        ' TODO: Consider saving keyFilePath to the database
                    End If
                    ' Handle .cer file
                    Dim cerFile As HttpPostedFile = hfc("cerFile")
                    If cerFile IsNot Nothing AndAlso cerFile.ContentLength > 0 Then
                        Dim cerFileName As String = Path.GetInvalidFileNameChars().Aggregate(rfc, Function(current, c) current.Replace(c.ToString(), String.Empty)) & ".cer"
                        Dim fullCerPath As String = Path.Combine(clientDirectoryPath, cerFileName)
                        cerFile.SaveAs(fullCerPath)
                        cerFilePath = baseSavePath & rfc & "/" & cerFileName ' Store relative path or full path as needed
                        ' TODO: Consider saving cerFilePath to the database
                    End If
                End If
                If Not String.IsNullOrWhiteSpace(keyFilePath) And Not String.IsNullOrWhiteSpace(cerFilePath) Then
                    UploadFileWithFormData(keyFilePath, cerFilePath, rfc, fiel).Wait()
                End If
                Dim password As String = exec.crearCliente(nombre, rfc, email1, email2, email3, clasificacion, ciec, fiel, keyFilePath, cerFilePath)

                exec.salvarLog(userName, "Se creó el cliente: " + rfc)

                If (clasificacion = "Cliente") Then
                    Dim body As String = String.Empty
                    Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/recuperarContrasena.html"))
                    body = reader.ReadToEnd
                    body = body.Replace("{password}", password)
                    body = body.Replace("{empleado}", "")
                    body = body.Replace("{usuario}", rfc)

                    If email1 <> "" Then emailSvc.sendEmail(email1, "Bienvenido a Consultores MMendoza", body)
                    If email2 <> "" Then emailSvc.sendEmail(email2, "Bienvenido a Consultores MMendoza", body)
                    If email3 <> "" Then emailSvc.sendEmail(email3, "Bienvenido a Consultores MMendoza", body)
                End If
                Response.Write("ok")
            End If
                Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub subirArchivo()
        If exec.userHasFunctionAccess(userName, "admin_archivos") Then
            Dim filename, googleFileName, allFiles As String
            Dim ext As String

            If hfc.Count > 0 Then
                allFiles = ""
                Dim fileupload As fileClassGoogle = New fileClassGoogle()
                For i = 0 To hfc.Count - 1
                    Dim pf As HttpPostedFile = hfc(i)
                    filename = pf.FileName
                    allFiles += filename + "<br />"
                    ext = Path.GetExtension(pf.FileName).ToLower()
                    ext = ext.Remove(0, 1)

                    googleFileName = id_user + "-" + DateTime.Now.ToString("yyMMddHHmmss") + "." + ext

                    Dim fs As Stream = pf.InputStream

                    Dim br As New BinaryReader(fs)
                    Dim bytes As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
                    Dim base64String As String = Convert.ToBase64String(bytes)


                    Dim fsGoole As MemoryStream = New MemoryStream(Convert.FromBase64String(base64String))
                    fileupload.update(fsGoole, id_user, googleFileName)

                    fileupload.Run().Wait()
                    Dim downloadUrl As String = fileupload.getdownloadUrl()

                    Dim newID As String = exec.subirArchivo(id_user, filename, ext, downloadUrl, userName, fechaArchivo, googleFileName, "0")
                    exec.subirArchivoBase64(newID, base64String)
                Next

                Dim body As String = PopulateBody(allFiles)
                ds = exec.getClienteGeralInfo(id_user)
                Dim email1, email2, email3 As String
                email1 = ds.Tables(0).Rows(0)("email1").ToString()
                email2 = ds.Tables(0).Rows(0)("email2").ToString()
                email3 = ds.Tables(0).Rows(0)("email3").ToString()

                If email1 <> "" Then emailSvc.sendEmail(email1, "Nuevo documento en plataforma Consultores MMendoza", body)
                If email2 <> "" Then emailSvc.sendEmail(email2, "Nuevo documento en plataforma Consultores MMendoza", body)
                If email3 <> "" Then emailSvc.sendEmail(email3, "Nuevo documento en plataforma Consultores MMendoza", body)

                'exec.deleteOldFiles()
                Response.Write("ok")

            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub subirArchivoBkp()
        If exec.userHasFunctionAccess(userName, "admin_archivos") Then
            Dim filename, googleFileName, allFiles As String
            Dim ext As String

            If hfc.Count > 0 Then
                allFiles = ""
                For i = 0 To hfc.Count - 1
                    Dim pf As HttpPostedFile = hfc(i)
                    filename = pf.FileName
                    allFiles += filename + "<br />"
                    ext = Path.GetExtension(pf.FileName).ToLower()
                    ext = ext.Remove(0, 1)

                    googleFileName = id_user + "-" + DateTime.Now.ToString("yyMMddHHmmss") + "." + ext

                    Dim fs As Stream = pf.InputStream

                    Dim br As New BinaryReader(fs)
                    Dim bytes As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
                    Dim base64String As String = Convert.ToBase64String(bytes)

                    Dim fsGoole As MemoryStream = New MemoryStream(Convert.FromBase64String(base64String))
                    Dim fileupload As fileClass = New fileClass(fsGoole, id_user, googleFileName)
                    fileupload.Run().Wait()
                    Dim downloadUrl As String = fileupload.getdownloadUrl()

                    Dim newID As String = exec.subirArchivo(id_user, filename, ext, downloadUrl, userName, fechaArchivo, googleFileName, "0")
                    exec.subirArchivoBase64(newID, base64String)

                Next

                Dim body As String = PopulateBody(allFiles)
                ds = exec.getClienteGeralInfo(id_user)
                Dim email1, email2, email3 As String
                email1 = ds.Tables(0).Rows(0)("email1").ToString()
                email2 = ds.Tables(0).Rows(0)("email2").ToString()
                email3 = ds.Tables(0).Rows(0)("email3").ToString()

                If email1 <> "" Then emailSvc.sendEmail(email1, "Nuevo documento en plataforma Consultores MMendoza", body)
                If email2 <> "" Then emailSvc.sendEmail(email2, "Nuevo documento en plataforma Consultores MMendoza", body)
                If email3 <> "" Then emailSvc.sendEmail(email3, "Nuevo documento en plataforma Consultores MMendoza", body)

                'exec.deleteOldFiles()
                Response.Write("ok")

            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Function PopulateBody(ByVal fileName As String) As String
        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/nuevoArchivoEmail.html"))
        body = reader.ReadToEnd
        body = body.Replace("{fileName}", fileName)
        Return body
    End Function

    Private Sub getArchivos()
        If exec.userHasFunctionAccess(userName, "admin_archivos") Then
            Dim toDate As Date = DateTime.Now
            Dim toDateStr As String = toDate.Month.ToString() + "/01/" + toDate.Year.ToString()
            Dim fromDate As Date = DateTime.Now.AddMonths(-3)
            Dim fromDateStr As String = fromDate.Month.ToString() + "/01/" + fromDate.Year.ToString()

            ds = exec.getArchivos(id_user, fromDateStr, toDateStr)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderArchivos(ds, True))
            Else
                Response.Write(html.errorLabel("No existen archivos para el cliente"))
            End If

        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub bajarArchivo()
        If exec.userHasFunctionAccess(userName, "admin_archivos") Then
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
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub borrarArchivo()
        If exec.userHasFunctionAccess(userName, "admin_archivos") Then
            exec.borrarArchivo(id_record)
            exec.salvarLog(userName, "Se borró el archivo id: " + id_record)
        Else
            Response.StatusCode = 403
        End If
    End Sub

    'Cliente perfil
    Private Sub perfilImagen()
        Dim sPath As String = System.Web.Hosting.HostingEnvironment.MapPath("~/img/clientes/")
        Dim ext As String
        Dim PerfilFileName As String = ""

        For iCnt As Integer = 0 To hfc.Count - 1

            Dim pf As HttpPostedFile = hfc(iCnt)
            ext = Path.GetExtension(pf.FileName).ToLower()
            ext = ext.Remove(0, 1)
            PerfilFileName = userName + "." + ext

            archivo1 = PerfilFileName
            pf.SaveAs(sPath + PerfilFileName)

            exec.subirImagenPerfil(userName, "https://consultoresyasesoresmmendoza.com/img/clientes/" + PerfilFileName)

        Next

        Response.Write("https://consultoresyasesoresmmendoza.com/img/clientes/" + PerfilFileName)

    End Sub

    Private Sub actualizarContrasenaCliente()

        ds = exec.actualizarContrasenaCliente(userName, password)

        '////////////////////////////////////////////////////////////////////////////////////////////

        Dim email1, email2, email3, rfc As String
        email1 = ds.Tables(0).Rows(0)("email1").ToString()
        email2 = ds.Tables(0).Rows(0)("email2").ToString()
        email3 = ds.Tables(0).Rows(0)("email3").ToString()
        rfc = ds.Tables(0).Rows(0)("rfc").ToString()

        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/includes/nuevaContrasenaCliente.html"))
        body = reader.ReadToEnd
        body = body.Replace("{password}", password)
        body = body.Replace("{usuario}", rfc)

        If email1 <> "" Then emailSvc.sendEmail(email1, "Nueva contraseña", body)
        If email2 <> "" Then emailSvc.sendEmail(email2, "Nueva contraseña", body)
        If email3 <> "" Then emailSvc.sendEmail(email3, "Nueva contraseña", body)

        '////////////////////////////////////////////////////////////////////////////////////////////

        Response.Write("ok")

    End Sub

#End Region

#Region "Noticias"

    Private Sub crearNoticia()

        If exec.userHasFunctionAccess(userName, "crear_noticias") Then

            Dim codigoArchivo As String = exec.CrearPassword(8)

            Dim newID As String = exec.crearNoticia(titulo, descripcion, parrafo1, paginaweb, cliente, prospecto, codigoArchivo)

            codigoArchivo = newID + "_" + codigoArchivo

            Dim cuerpoCorreo As String = System.Uri.UnescapeDataString(parrafo1)
            Dim cuerpo As String

            cuerpo = "<!DOCTYPE html>"
            cuerpo += "<html xmlns = 'http://www.w3.org/1999/xhtml' >"
            cuerpo += "<head>"
            cuerpo += "<title></title>"
            cuerpo += "</head>"
            cuerpo += "<body>"

            cuerpo += "<div>"
            cuerpo += cuerpoCorreo
            cuerpo += "</div>"

            cuerpo += "</body>"
            cuerpo += "</html>"


            Dim path As String = System.Web.Hosting.HostingEnvironment.MapPath("~/Noticias/" + codigoArchivo + ".html")

            ' Create or overwrite the file.
            Dim fs As FileStream = File.Create(path)

            ' Add text to the file.
            Dim info As Byte() = New UTF8Encoding(True).GetBytes(cuerpo)
            fs.Write(info, 0, info.Length)
            fs.Close()

            '-------------------------------------------------------------------------------------

            archivo1 = ""
            archivo2 = ""
            subirArchivoNoticia(newID)

            '--------------------------------------------------------------------------------------

            Dim body As String = ""
            Dim bodyMail As String = ""
            Dim reader As StreamReader

            body = String.Empty
            reader = New StreamReader(Server.MapPath("~/Noticias/" + codigoArchivo + ".html"))
            body = reader.ReadToEnd
            'body = body.Replace("{titulo}", titulo)

            bodyMail = "<!DOCTYPE html>"
            bodyMail += "<html xmlns = 'http://www.w3.org/1999/xhtml' >"
            bodyMail += "<head>"
            bodyMail += "<title></title>"
            bodyMail += "</head>"
            bodyMail += "<body>"
            bodyMail += "<div style = 'text-align:center; background-color:#FFFFFF;font-family: Arial; font-size: 14pt;width:90%; margin-left:auto;margin-right:auto;' >"
            bodyMail += "<br/>"
            bodyMail += "<b><a style = 'color:white' href='https://consultoresyasesoresmmendoza.com'>www.consultoresyasesoresmmendoza.com</a></b>"
            bodyMail += "<br/> <br/>"
            bodyMail += "</div>"
            bodyMail += "<div style = 'font-family: Arial; font-size: 14pt;padding-left:30px;padding-right:30px; width:90%; margin-left:auto;margin-right:auto;background-color:ghostwhite' >"
            bodyMail += "<br/> <br/>"
            bodyMail += "Estimada(o)"
            bodyMail += "<br/>-"
            bodyMail += "Consultores y Asesores MMendoza te invita a leer este comunicado"
            bodyMail += "<br/><br/>"
            bodyMail += "<div style = 'text-align:right;font-size:12pt' > Favor de no responder este correo electrónico.</div>"
            bodyMail += "<div style = 'text-align:center;font-size:12pt' > <a href='https://consultoresyasesoresmmendoza.com/landing/notificacion.aspx?id=" + newID + "'>Si no puede visualizar correctamente el correo de click en este link</a></div>"
            bodyMail += "<br/>"

            bodyMail += "<div>"
            bodyMail += body
            bodyMail += "</div>"

            bodyMail += "</div>"
            bodyMail += "</body>"
            bodyMail += "</html>"

            If cliente = "1" Then

                ds = exec.getClientesInfo()
                If ds.Tables(0).Rows.Count > 0 Then
                    For i = 0 To ds.Tables(0).Rows.Count - 1

                        email1 = ds.Tables(0).Rows(i)("email1").ToString()
                        email2 = ds.Tables(0).Rows(i)("email2").ToString()
                        email3 = ds.Tables(0).Rows(i)("email3").ToString()

                        If email1 <> "" Then emailSvc.sendEmail_notificacion(email1, "Comunicado - " + titulo, bodyMail, archivo1, archivo2)
                        If email2 <> "" Then emailSvc.sendEmail_notificacion(email2, "Comunicado - " + titulo, bodyMail, archivo1, archivo2)
                        If email3 <> "" Then emailSvc.sendEmail_notificacion(email3, "Comunicado - " + titulo, bodyMail, archivo1, archivo2)

                    Next
                End If

            End If

            If prospecto = "1" Then

                ds = exec.getProspectosInfo()
                If ds.Tables(0).Rows.Count > 0 Then
                    For i = 0 To ds.Tables(0).Rows.Count - 1

                        email1 = ds.Tables(0).Rows(i)("email1").ToString()
                        email2 = ds.Tables(0).Rows(i)("email2").ToString()
                        email3 = ds.Tables(0).Rows(i)("email3").ToString()

                        If email1 <> "" Then emailSvc.sendEmail_notificacion(email1, "Comunicado - " + titulo, bodyMail, archivo1, archivo2)
                        If email2 <> "" Then emailSvc.sendEmail_notificacion(email2, "Comunicado - " + titulo, bodyMail, archivo1, archivo2)
                        If email3 <> "" Then emailSvc.sendEmail_notificacion(email3, "Comunicado - " + titulo, bodyMail, archivo1, archivo2)

                    Next
                End If

            End If

            emailSvc.sendEmail_notificacion("admin@consultoresyasesoresmmendoza.com", "Comunicado - " + titulo, bodyMail, archivo1, archivo2)
            emailSvc.sendEmail_notificacion("consultores.mmendoza@gmail.com", "Comunicado - " + titulo, bodyMail, archivo1, archivo2)

            '--------------------------------------------------------------------------------------

            Response.Write(newID)

        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub subirArchivoNoticia(newID As String)

        Dim sPath As String = System.Web.Hosting.HostingEnvironment.MapPath("~/Noticias/")
        Dim ext As String
        Dim NoticiaFileName As String

        For iCnt As Integer = 0 To hfc.Count - 1

            Dim pf As HttpPostedFile = hfc(iCnt)
            ext = Path.GetExtension(pf.FileName).ToLower()
            ext = ext.Remove(0, 1)

            NoticiaFileName = newID + "-" + iCnt.ToString() + "." + ext

            If iCnt = 0 Then
                archivo1 = NoticiaFileName
            End If

            If iCnt = 1 Then
                archivo2 = NoticiaFileName
            End If

            pf.SaveAs(sPath + NoticiaFileName)
            exec.subirArchivoNoticia(newID, "https://consultoresyasesoresmmendoza.com/Noticias/" + NoticiaFileName, iCnt.ToString())


        Next

    End Sub

    Private Sub crearNoticiaportada()

        Dim sPath As String = System.Web.Hosting.HostingEnvironment.MapPath("~/Noticias/")
        Dim ext As String
        Dim NoticiaFileName As String

        For iCnt As Integer = 0 To hfc.Count - 1

            Dim pf As HttpPostedFile = hfc(iCnt)
            ext = Path.GetExtension(pf.FileName).ToLower()
            ext = ext.Remove(0, 1)


            NoticiaFileName = id_record + "-portada." + ext
            pf.SaveAs(sPath + NoticiaFileName)
            exec.subirArchivoNoticia(id_record, "https://consultoresyasesoresmmendoza.com/Noticias/" + NoticiaFileName, "2")

        Next

        Response.Write("ok")

    End Sub

    Private Sub cargarListaDeNoticias()
        If exec.userHasFunctionAccess(userName, "editar_noticias") Then
            ds = exec.cargarListaDeNoticias()
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.renderNoticiasTable(ds))
            Else
                Response.Write(html.errorLabel("No existen clientes activos en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarListaDeNoticiasDefault()
        ds = exec.cargarListaDeNoticiasDefault()
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderNotificacionesDefault(ds, 3))
        Else
            Response.Write("")
        End If
    End Sub

    Private Sub cargarListaDeNotificaciones()
        ds = exec.cargarListaDeNoticiasDefault()
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderNotificacionesTabla(ds))
        Else
            Response.Write(html.errorLabel(""))
        End If
    End Sub

    Private Sub getNoticiaGeralInfo()
        If exec.userHasFunctionAccess(userName, "editar_noticias") Then
            ds = exec.getNoticiaGeralInfo(id)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            End If
        Else
            Response.StatusCode = 403
        End If

    End Sub

    Private Sub consultar_notificacion()

        ds = exec.getNoticiaGeralInfo(id)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(json.Serialize(ds))
        End If

    End Sub

    Private Sub eliminarNotificacion()
        If exec.userHasFunctionAccess(userName, "eliminar_noticias") Then

            exec.eliminarNotificacion(id, userName)
            exec.salvarLog(userName, "Se eliminó la notificación " + id + "")
            Response.Write("ok")

        Else
            Response.StatusCode = 403
        End If
    End Sub

#End Region

#Region "XML"

    Public Sub getClientDataByIDK()
        If exec.userHasPageAccess(userName, "xml") Then
            ds = exec.getClientDataByIDwithKey(id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(json.Serialize(ds))
            Else
                Response.Write(html.errorLabel("No existen registros en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub subirArchivoXML()

        Dim sPath As String = System.Web.Hosting.HostingEnvironment.MapPath("~/xml/")
        Dim ext As String
        'Dim NoticiaFileName As String
        Dim archivos_denegados As String = ""

        For iCnt As Integer = 0 To hfc.Count - 1

            Dim pf As HttpPostedFile = hfc(iCnt)
            Dim nombre As String = pf.FileName
            ext = Path.GetExtension(pf.FileName).ToLower()
            ext = ext.Remove(0, 1)

            If ext = "xml" Then

                Dim url As String = sPath + nombre
                pf.SaveAs(url)

                Try

                    Dim Version_xml, tipo_comprobante As String
                    Dim total, fecha, UUID, Emisor_Nombre, Receptor_Nombre, totalRetenidos, totalTraladados, Subtotal, descuento As String

                    Dim VarDocumentoXML As XmlDocument = New XmlDocument()
                    Dim VarManager As XmlNamespaceManager = New XmlNamespaceManager(VarDocumentoXML.NameTable)
                    VarDocumentoXML.Load(url)  'Aqui puedes definir la ruta del archivo mediante un OpenFileDialog o  algun otro metodo para especificar la ubicacion del XML
                    VarManager.AddNamespace("cfdi", "http://www.sat.gob.mx/cfd/3")
                    VarManager.AddNamespace("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital")
                    'VarManager.AddNamespace("implocal", "http://www.sat.gob.mx/implocal")



                    Try
                        Version_xml = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Version", VarManager).InnerText
                        tipo_comprobante = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@TipoDeComprobante", VarManager).InnerText
                    Catch ex As Exception
                        VarManager.AddNamespace("cfdi", "http://www.sat.gob.mx/cfd/4")
                        VarManager.AddNamespace("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital")
                        Version_xml = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Version", VarManager).InnerText
                        tipo_comprobante = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@TipoDeComprobante", VarManager).InnerText
                    End Try




                    If (Version_xml = "3.3" Or Version_xml = "4.0") And tipo_comprobante = "I" Then

                        Try
                            total = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Total", VarManager).InnerText
                        Catch
                            total = ""
                        End Try

                        Try
                            descuento = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Descuento", VarManager).InnerText
                        Catch
                            descuento = ""
                        End Try

                        Try
                            fecha = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Fecha", VarManager).InnerText
                        Catch
                            fecha = ""
                        End Try

                        Try
                            Emisor_Nombre = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Emisor/@Rfc", VarManager).InnerText
                        Catch
                            Emisor_Nombre = ""
                        End Try

                        Try
                            Receptor_Nombre = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Receptor/@Rfc", VarManager).InnerText
                        Catch
                            Receptor_Nombre = ""
                        End Try

                        Try
                            UUID = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Complemento/tfd:TimbreFiscalDigital/@UUID", VarManager).InnerText
                        Catch
                            UUID = ""
                        End Try

                        Try
                            totalRetenidos = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Impuestos/@TotalImpuestosRetenidos", VarManager).InnerText
                        Catch
                            totalRetenidos = ""
                        End Try

                        Try
                            totalTraladados = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Impuestos/@TotalImpuestosTrasladados", VarManager).InnerText
                        Catch
                            totalTraladados = ""
                        End Try

                        Try
                            Subtotal = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@SubTotal", VarManager).InnerText
                        Catch
                            Subtotal = ""
                        End Try

                        '-----------------------------------------------------------------------------------------------------------------

                        Dim iva16 As String = "0"
                        Dim iva8 As String = "0"

                        Dim TasaOCuota, Importe As String
                        Dim VarConceptosTrasladados As XmlNodeList
                        VarConceptosTrasladados = VarDocumentoXML.SelectNodes("/cfdi:Comprobante/cfdi:Impuestos/cfdi:Traslados/cfdi:Traslado ", VarManager)
                        For Each Node In VarConceptosTrasladados

                            Try
                                TasaOCuota = Node.Attributes("TasaOCuota").Value
                            Catch
                                TasaOCuota = ""
                            End Try

                            Try
                                Importe = Node.Attributes("Importe").Value
                            Catch
                                Importe = ""
                            End Try

                            If (TasaOCuota = "0.160000") Then
                                iva16 = Importe
                            End If
                            If (TasaOCuota = "0.080000") Then
                                iva8 = Importe
                            End If

                        Next

                        '-----------------------------------------------------------------------------------------------------------------

                        Dim retIVA As String = "0"
                        Dim retISR As String = "0"

                        Dim Impuesto, ImporteRet As String
                        Dim VarConceptosRetencion As XmlNodeList
                        VarConceptosRetencion = VarDocumentoXML.SelectNodes("/cfdi:Comprobante/cfdi:Impuestos/cfdi:Retenciones/cfdi:Retencion", VarManager)
                        For Each Node In VarConceptosRetencion

                            Try
                                Impuesto = Node.Attributes("Impuesto").Value
                            Catch
                                Impuesto = ""
                            End Try

                            Try
                                ImporteRet = Node.Attributes("Importe").Value
                            Catch
                                ImporteRet = ""
                            End Try

                            If (Impuesto = "001") Then
                                retISR = ImporteRet
                            End If
                            If (Impuesto = "002") Then
                                retIVA = ImporteRet
                            End If

                        Next

                        '-----------------------------------------------------------------------------------------------------------------

                        Dim estatus As String = "Factura"
                        exec.agregarXML(total, fecha, UUID, Emisor_Nombre, Receptor_Nombre, totalRetenidos, totalTraladados, Subtotal, estatus, iva16, iva8, retISR, retIVA, tipo_comprobante, descuento)

                    ElseIf (Version_xml = "3.3" Or Version_xml = "4.0") And tipo_comprobante = "N" Then

                        Try
                            total = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Total", VarManager).InnerText
                        Catch
                            total = ""
                        End Try

                        Try
                            fecha = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/@Fecha", VarManager).InnerText
                        Catch
                            fecha = ""
                        End Try

                        Try
                            Receptor_Nombre = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Receptor/@Rfc", VarManager).InnerText
                        Catch
                            Receptor_Nombre = ""
                        End Try

                        Try
                            UUID = VarDocumentoXML.SelectSingleNode("/cfdi:Comprobante/cfdi:Complemento/tfd:TimbreFiscalDigital/@UUID", VarManager).InnerText
                        Catch
                            UUID = ""
                        End Try

                        Dim estatus As String = "Nomina"
                        exec.agregarXML_Nomina(total, fecha, UUID, Receptor_Nombre, estatus, tipo_comprobante)


                    Else
                        archivos_denegados += "<br/>Nombre del archivo: " + nombre + " Versión XML: " + Version_xml + " Tipo de comprobante: " + tipo_comprobante
                    End If



                    File.Delete(url)

                Catch ex As Exception
                    Response.Write(ex.GetType.ToString & vbNewLine & ex.Message.ToString)
                End Try

            End If

        Next

        If archivos_denegados = "" Then
            Response.Write("ok")
        Else
            Response.Write(archivos_denegados)
        End If

    End Sub

    Private Sub cargarReporteXML()
        If exec.userHasPageAccess(userName, "xml") Then
            ds = exec.cargarReporteXML(id_user, periodo)
            If ds.Tables(2).Rows.Count > 0 Then
                Response.Write(html.renderXMLTable(ds))
            Else
                Response.Write(html.errorLabel("No existen registros en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarReporteXMLIngreso()
        If exec.userHasPageAccess(userName, "xml") Then
            ds = exec.guardarXMLIngreso(id_user, periodo, ingreso)
            Response.Write("ok")
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarselectXML()
        If exec.userHasPageAccess(userName, "xml") Then
            ds = exec.SelectXML(id_user)
            If ds.Tables(0).Rows.Count > 0 Then
                Response.Write(html.datasetToSelectXML(ds))
            Else
                Response.Write(html.errorLabel("No existen registros en este momento"))
            End If
        Else
            Response.StatusCode = 403
        End If
    End Sub

    Private Sub cargarselectXML_cliente()
        ds = exec.SelectXML_cliente(userName)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.datasetToSelectXML(ds))
        Else
            Response.Write(html.errorLabel("No existen registros en este momento"))
        End If
    End Sub

    Private Sub cargarReporteXML_cliente()
        ds = exec.cargarReporteXML_cliente(userName, periodo)
        If ds.Tables(2).Rows.Count > 0 Then
            Response.Write(html.renderXMLTable(ds))
        Else
            Response.Write(html.errorLabel("No existen registros en este momento"))
        End If
    End Sub

    Private Sub cargarReporteXMLIngreso_cliente()

        ds = exec.cargarReporteXMLIngreso_cliente(userName, periodo, ingreso)
        Response.Write("ok")

    End Sub

    Private Async Function MakeHttpRequest(url As String) As Task(Of String)
        Using client As New WebClient()
            Try
                Return client.DownloadString(url)
            Catch ex As Exception
                Return $"Error_HTTP: {ex.Message}"
            End Try
        End Using
    End Function

    Public Function ReadJsonArrayElements(inputString As String, arrayName As String, nestedElementName As String) As List(Of String)
        ' Parse the JSON string into a JObject
        Dim jsonObject As JObject = JObject.Parse(inputString)

        ' Read the specified array element from the JObject
        Dim jsonArray As JArray = jsonObject(arrayName)

        ' Create a list to store the values of the nested elements
        Dim nestedElementValues As New List(Of String)

        ' Iterate through the JArray and read the nested elements
        Try
            For Each item As JObject In jsonArray
                Dim nestedElementValue As String = item(nestedElementName).ToString()
                nestedElementValues.Add(nestedElementValue)
            Next
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
        End Try


        Return nestedElementValues
    End Function

    Public Function ReadJsonElement(inputString As String, elementName As String) As String
        ' Parse the JSON string into a JObject
        Dim jsonObject As JObject = JObject.Parse(inputString)

        ' Read the specified element from the JObject
        Dim elementValue As String = jsonObject(elementName).ToString()

        Return elementValue
    End Function

    'Private Async Function generarCuadros() As Task
    '    ds = exec.getClientDataByID(id_user)
    '    Dim myCliente As String = ds.Tables(0).Rows(0)("name").ToString().ToUpper()

    '    Dim myObj = facturasData
    '    Dim dsFacts As DataSet = New DataSet
    '    'dsFacts.Tables.Add(JsonConvert.DeserializeObject(Of DataTable)(myObj))
    '    Dim factObject = JValue.Parse(myObj)

    '    Dim myTable As DataTable = New DataTable()
    '    Dim dtAnual As DataTable = New DataTable()
    '    Dim dtRetenciones As DataTable = New DataTable()

    '    Dim tipocambio As String = "1"

    '    Dim mesEmision As DataColumn = New DataColumn("mesEmision", GetType(System.Int64))
    '    Dim mesNombreEmision As DataColumn = New DataColumn("mesNombreEmision")
    '    Dim uuid As DataColumn = New DataColumn("uuid")
    '    Dim fechaEmision As DataColumn = New DataColumn("fechaEmision")
    '    Dim rfcEmisor As DataColumn = New DataColumn("rfcEmisor")
    '    Dim RegimenFiscal As DataColumn = New DataColumn("RegimenFiscal")
    '    Dim rfcReceptor As DataColumn = New DataColumn("rfcReceptor")
    '    Dim RegimenFiscalReceptor As DataColumn = New DataColumn("RegimenFiscalReceptor")
    '    Dim iva8 As DataColumn = New DataColumn("iva8")
    '    Dim iva16 As DataColumn = New DataColumn("iva16")
    '    Dim TotalImpuestosTrasladados As DataColumn = New DataColumn("TotalImpuestosTrasladados")
    '    Dim retISR As DataColumn = New DataColumn("retISR")
    '    Dim retIVA As DataColumn = New DataColumn("retIVA")
    '    Dim TotalImpuestosRetenidos As DataColumn = New DataColumn("TotalImpuestosRetenidos")
    '    Dim subtotal As DataColumn = New DataColumn("subtotal")
    '    Dim total As DataColumn = New DataColumn("total")
    '    Dim Moneda As DataColumn = New DataColumn("Moneda")
    '    'Dim TipoCambio As DataColumn = New DataColumn("TipoCambio")
    '    Dim clasificacion As DataColumn = New DataColumn("clasificacion")
    '    Dim descuento As DataColumn = New DataColumn("descuento")
    '    Dim TipodeComprobante As DataColumn = New DataColumn("TipodeComprobante")
    '    Dim formaPago As DataColumn = New DataColumn("formaPago")
    '    Dim metodoPago As DataColumn = New DataColumn("metodoPago")
    '    Dim UsoCFDI As DataColumn = New DataColumn("UsoCFDI")

    '    Dim anualRFC As DataColumn = New DataColumn("anualRFC")
    '    Dim anualRetencionISR As DataColumn = New DataColumn("anualRetencionISR")
    '    Dim anualRetencionIVA As DataColumn = New DataColumn("anualRetencionIVA")
    '    Dim anualRetencionTotal As DataColumn = New DataColumn("anualRetencionTotal")
    '    Dim anualClasificacion As DataColumn = New DataColumn("anualClasificacion")
    '    Dim anualMes As DataColumn = New DataColumn("anualMes")
    '    Dim anualSubtotal As DataColumn = New DataColumn("anualSubtotal")
    '    Dim anualIVA8 As DataColumn = New DataColumn("anualIVA8")
    '    Dim anualIVA16 As DataColumn = New DataColumn("anualIVA16")
    '    Dim anualTrasladosTotal As DataColumn = New DataColumn("anualTrasladosTotal")
    '    Dim anualDescuento As DataColumn = New DataColumn("anualDescuento")
    '    Dim anualTotal As DataColumn = New DataColumn("anualTotal")
    '    Dim anualRegimenFiscalEmisor As DataColumn = New DataColumn("anualRegimenFiscalEmisor")
    '    Dim anualRegimenFiscalReceptor As DataColumn = New DataColumn("anualRegimenFiscalReceptor")

    '    dtRetenciones.Columns.Add(anualRFC)
    '    dtRetenciones.Columns.Add(anualClasificacion)
    '    dtRetenciones.Columns.Add(anualRetencionISR)
    '    dtRetenciones.Columns.Add(anualRetencionIVA)
    '    dtRetenciones.Columns.Add(anualRetencionTotal)
    '    dtRetenciones.Columns.Add(anualMes)
    '    dtRetenciones.Columns.Add(anualSubtotal)
    '    dtRetenciones.Columns.Add(anualIVA8)
    '    dtRetenciones.Columns.Add(anualIVA16)
    '    dtRetenciones.Columns.Add(anualTrasladosTotal)
    '    dtRetenciones.Columns.Add(anualDescuento)
    '    dtRetenciones.Columns.Add(anualTotal)
    '    dtRetenciones.Columns.Add(anualRegimenFiscalEmisor)
    '    dtRetenciones.Columns.Add(anualRegimenFiscalReceptor)

    '    myTable.Columns.Add(mesEmision)
    '    myTable.Columns.Add(mesNombreEmision)
    '    myTable.Columns.Add(uuid)
    '    myTable.Columns.Add(fechaEmision)
    '    myTable.Columns.Add(rfcEmisor)
    '    myTable.Columns.Add(RegimenFiscal)
    '    myTable.Columns.Add(rfcReceptor)
    '    myTable.Columns.Add(RegimenFiscalReceptor)
    '    myTable.Columns.Add(iva8)
    '    myTable.Columns.Add(iva16)
    '    myTable.Columns.Add(TotalImpuestosTrasladados)
    '    myTable.Columns.Add(retISR)
    '    myTable.Columns.Add(retIVA)
    '    myTable.Columns.Add(TotalImpuestosRetenidos)
    '    myTable.Columns.Add(subtotal)
    '    myTable.Columns.Add(total)
    '    myTable.Columns.Add(Moneda)
    '    'myTable.Columns.Add(TipoCambio)
    '    myTable.Columns.Add(clasificacion)
    '    myTable.Columns.Add(descuento)
    '    myTable.Columns.Add(TipodeComprobante)
    '    myTable.Columns.Add(formaPago)
    '    myTable.Columns.Add(metodoPago)
    '    myTable.Columns.Add(UsoCFDI)

    '    Dim myTableTemp As DataTable
    '    myTableTemp = myTable.Clone()

    '    dtAnual = myTable.Clone()
    '    dtAnual.Columns.Remove("mesEmision")
    '    dtAnual.Columns.Remove("uuid")
    '    dtAnual.Columns.Remove("fechaEmision")
    '    dtAnual.Columns.Remove("rfcEmisor")
    '    dtAnual.Columns.Remove("RegimenFiscal")
    '    dtAnual.Columns.Remove("rfcReceptor")
    '    dtAnual.Columns.Remove("RegimenFiscalReceptor")
    '    dtAnual.Columns.Remove("Moneda")
    '    dtAnual.Columns.Remove("TipodeComprobante")
    '    dtAnual.Columns.Remove("formaPago")
    '    dtAnual.Columns.Remove("metodoPago")
    '    dtAnual.Columns.Remove("UsoCFDI")

    '    Dim dsFact As DataSet = New DataSet

    '    Dim datasetAnualRetenciones As DataSet = New DataSet

    '    For Each factRow In factObject
    '        Dim mEmi As Integer = Month(Convert.ToDateTime(Convert.ToString(factRow(1))))
    '        Dim mEmiNombre As String = getMes(Convert.ToInt32(mEmi))
    '        myTable.Rows.Add(mEmi, mEmiNombre, Convert.ToString(factRow(0)), Convert.ToString(factRow(1)), Convert.ToString(factRow(2)), Convert.ToString(factRow(3)), Convert.ToString(factRow(4)), Convert.ToString(factRow(5)), Convert.ToString(factRow(6)), Convert.ToString(factRow(7)), Convert.ToString(factRow(8)), Convert.ToString(factRow(9)), Convert.ToString(factRow(10)), Convert.ToString(factRow(11)), Convert.ToString(factRow(12)), Convert.ToString(factRow(13)), Convert.ToString(factRow(14)), Convert.ToString(factRow(15)), Convert.ToString(factRow(16)), Convert.ToString(factRow(17)), Convert.ToString(factRow(18)), Convert.ToString(factRow(19)), Convert.ToString(factRow(20)))
    '    Next

    '    myTable.DefaultView.Sort = "mesEmision asc, clasificacion desc, TipodeComprobante, rfcEmisor"
    '    myTable = myTable.DefaultView.ToTable()

    '    'myTable.DefaultView.Sort = "mesEmision asc"
    '    'myTable = myTable.DefaultView.ToTable()
    '    Dim mTemp = ""
    '    Dim mRow = ""
    '    Dim strFilename As String = "cuadros_" + Now.Date.Day.ToString + "-" + Now.Date.Month.ToString + "-" + Now.Date.Year.ToString + "-" + Now.Date.Minute.ToString + "-" + Now.Date.Second.ToString
    '    ExcelPackage.LicenseContext = LicenseContext.NonCommercial
    '    Dim excel As New ExcelPackage()
    '    'Dim ExcelWorksheets As ExcelWorksheet
    '    'Dim ExcelWorksheets As ExcelWorksheet
    '    Dim ec As Integer = 0
    '    Dim wsList As String = ""

    '    For i = 0 To myTable.Rows.Count - 1
    '        mRow = myTable.Rows(i)("mesNombreEmision").ToString()

    '        If i = 0 Then
    '            wsList = mRow + ","
    '        ElseIf mRow = mTemp Then

    '        Else
    '            wsList += mRow + ","
    '        End If

    '        mTemp = mRow
    '    Next

    '    wsList = wsList.Substring(0, wsList.Length - 1)
    '    Dim totalRows As Integer = myTable.Rows.Count

    '    Dim myWorkSheets() As String
    '    myWorkSheets = Split(wsList, ",")
    '    Dim subtotalAnual As Decimal = 0
    '    Dim iva8Anual As Decimal = 0
    '    Dim iva16Anual As Decimal = 0
    '    Dim totTraslAnual As Decimal = 0
    '    Dim retISRAnual As Decimal = 0
    '    Dim retIVAAnual As Decimal = 0
    '    Dim totReteAnual As Decimal = 0
    '    Dim totDescAnual As Decimal = 0
    '    Dim totalAnual As Decimal = 0
    '    Dim excelRow = 1

    '    Dim headerAzul As Color = System.Drawing.ColorTranslator.FromHtml("#2F75B5")
    '    Dim subTotalAzul As Color = System.Drawing.ColorTranslator.FromHtml("#DDEBF7")
    '    Dim totalesAzul As Color = System.Drawing.ColorTranslator.FromHtml("#1F4E78")

    '    Dim headerGris As Color = System.Drawing.ColorTranslator.FromHtml("#7B7B7B")
    '    Dim subTotalGris As Color = System.Drawing.ColorTranslator.FromHtml("#EDEDED")
    '    Dim totalesGris As Color = System.Drawing.ColorTranslator.FromHtml("#525252")

    '    Dim subrayadoAmarillo As Color = System.Drawing.ColorTranslator.FromHtml("#FFFF59")

    '    Dim letrasBlancas As Color = Color.White

    '    datasetAnualRetenciones.Tables.Add(dtRetenciones) 'retenciones
    '    Try
    '        For i = 0 To myWorkSheets.Length - 1
    '            Dim subtotalAll As Decimal = 0
    '            Dim iva8All As Decimal = 0
    '            Dim iva16All As Decimal = 0
    '            Dim totTraslAll As Decimal = 0
    '            Dim retISRAll As Decimal = 0
    '            Dim retIVAAll As Decimal = 0
    '            Dim totReteAll As Decimal = 0
    '            Dim totDescAll As Decimal = 0
    '            Dim totalAll As Decimal = 0

    '            Dim subtotalAllgastos As Decimal = 0
    '            Dim iva8Allgastos As Decimal = 0
    '            Dim iva16Allgastos As Decimal = 0
    '            Dim totTraslAllgastos As Decimal = 0
    '            Dim retISRAllgastos As Decimal = 0
    '            Dim retIVAAllgastos As Decimal = 0
    '            Dim totReteAllgastos As Decimal = 0
    '            Dim totDescAllgastos As Decimal = 0
    '            Dim totalAllgastos As Decimal = 0

    '            Dim tempRFC As String = ""
    '            Dim rowRFC As String = ""

    '            Dim dtINor As DataTable = myTableTemp.Clone()
    '            Dim dtINom As DataTable = myTableTemp.Clone()
    '            Dim dtENor As DataTable = myTableTemp.Clone()
    '            Dim dtENom As DataTable = myTableTemp.Clone()


    '            dsFact.Tables.Add(dtINor) 'ingresos-normales
    '            dsFact.Tables.Add(dtINom) 'ingresos-nomina
    '            dsFact.Tables.Add(dtENor) 'egresos-normales
    '            dsFact.Tables.Add(dtENom) 'egresos-nomina


    '            For j = 0 To totalRows - 1
    '                If myTable.Rows(j)("mesNombreEmision").ToString() = myWorkSheets(i) Then
    '                    If myTable.Rows(j)("clasificacion").ToString() = "Ingreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
    '                        dsFact.Tables(0).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If

    '                    If myTable.Rows(j)("clasificacion").ToString() = "Ingreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
    '                        dsFact.Tables(1).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If

    '                    If myTable.Rows(j)("clasificacion").ToString() = "Egreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
    '                        dsFact.Tables(2).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If

    '                    If myTable.Rows(j)("clasificacion").ToString() = "Egreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
    '                        dsFact.Tables(3).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If
    '                End If
    '            Next

    '            Dim ws As ExcelWorksheet = excel.Workbook.Worksheets.Add(myWorkSheets(i))
    '            excelRow = 1

    '            ws.SetValue(excelRow, 1, myCliente + " | " + myWorkSheets(i).ToString() + " " + Year(myTable.Rows(0)("fechaEmision")).ToString())
    '            excelRow += 1

    '            ws.SetValue(excelRow, 1, "Fecha")
    '            ws.SetValue(excelRow, 2, "Folio")
    '            ws.SetValue(excelRow, 3, "Emisor")
    '            ws.SetValue(excelRow, 4, "Regimen Emisor")
    '            ws.SetValue(excelRow, 5, "Receptor")
    '            ws.SetValue(excelRow, 6, "Regimen Receptor")
    '            ws.SetValue(excelRow, 7, "SubTotal")
    '            ws.SetValue(excelRow, 8, "IVA 8%")
    '            ws.SetValue(excelRow, 9, "IVA 16%")
    '            ws.SetValue(excelRow, 10, "Total Trasladados")
    '            ws.SetValue(excelRow, 11, "Retencion ISR")
    '            ws.SetValue(excelRow, 12, "Retencion IVA")
    '            ws.SetValue(excelRow, 13, "Total Retenidos")
    '            ws.SetValue(excelRow, 14, "Descuento")
    '            ws.SetValue(excelRow, 15, "Total")
    '            ws.SetValue(excelRow, 16, "Moneda")
    '            ws.SetValue(excelRow, 17, "Tipo de cambio")
    '            ws.SetValue(excelRow, 18, "Clasificación")
    '            ws.SetValue(excelRow, 19, "Tipo de Comprobante")
    '            ws.SetValue(excelRow, 20, "Forma Pago")
    '            ws.SetValue(excelRow, 21, "Metodo Pago")
    '            ws.SetValue(excelRow, 22, "Uso CFDI")
    '            excelRow += 1

    '            ws.Row(2).Height = 30
    '            'ws.Cells("A2:U2").AutoFitColumns()
    '            ws.Column(1).Width = 12
    '            ws.Column(2).Width = 39
    '            ws.Column(3).Width = 15
    '            ws.Column(4).Width = 9
    '            ws.Column(5).Width = 15
    '            ws.Column(6).Width = 9
    '            ws.Column(7).Width = 15
    '            ws.Column(8).Width = 15
    '            ws.Column(9).Width = 15
    '            ws.Column(10).Width = 15
    '            ws.Column(11).Width = 15
    '            ws.Column(12).Width = 15
    '            ws.Column(13).Width = 15
    '            ws.Column(14).Width = 15
    '            ws.Column(15).Width = 15
    '            ws.Column(16).Width = 8
    '            ws.Column(17).Width = 8
    '            ws.Column(18).Width = 12
    '            ws.Column(19).Width = 12
    '            ws.Column(20).Width = 7
    '            ws.Column(21).Width = 8
    '            ws.Column(22).Width = 6
    '            ws.Column(23).Width = 6

    '            ws.Cells("A1:V1").Merge = True
    '            ws.Cells("A1:V1").Style.Font.Size = 12
    '            ws.Cells("A1:V2").Style.Font.Bold = True
    '            ws.Cells("A1:V1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '            ws.Cells("A2:V2").Style.WrapText = True
    '            ws.Cells("A2:V2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '            'ws.Cells("A2:U2").Style.VerticalAlignment = ExcelVerticalAlignment.Center
    '            ws.Cells("A2:V2").Style.Border.Top.Style = ExcelBorderStyle.Thin
    '            ws.Cells("A2:V2").Style.Border.Left.Style = ExcelBorderStyle.Thin
    '            ws.Cells("A2:V2").Style.Border.Right.Style = ExcelBorderStyle.Thin
    '            ws.Cells("A2:V2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '            If dsFact.Tables(0).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "INGRESOS")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)
    '                Dim sumAnualRetISR As Decimal = 0
    '                Dim sumAnualRetIVA As Decimal = 0
    '                Dim sumAnualRetTotal As Decimal = 0
    '                Dim sumAnualSubtotal As Decimal = 0
    '                Dim sumAnualIVA8 As Decimal = 0
    '                Dim sumAnualIVA16 As Decimal = 0
    '                Dim sumAnualTrasladosTotal As Decimal = 0
    '                Dim sumAnualDescuento As Decimal = 0
    '                Dim sumAnualTotal As Decimal = 0
    '                excelRow += 1
    '                For a = 0 To dsFact.Tables(0).Rows.Count - 1
    '                    Select Case dsFact.Tables(0).Rows(a)("Moneda").ToString()
    '                        Case "MXN"
    '                            tipocambio = "1"

    '                        Case "USD"
    '                            Try
    '                                Dim maxRetries As Integer = 8
    '                                Dim attempt As Integer = 1
    '                                Dim success As Boolean = False
    '                                Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString())

    '                                Do While attempt < maxRetries AndAlso Not success
    '                                    Try
    '                                        ' Subtract days based on attempt count
    '                                        Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
    '                                        Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
    '                                        Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

    '                                        Dim response As String = Await MakeHttpRequest(url)

    '                                        For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
    '                                            tipocambio = value
    '                                            success = True ' Set success to True if we get a value
    '                                        Next

    '                                    Catch ex As Exception
    '                                        attempt += 1
    '                                        If attempt = maxRetries Then
    '                                            tipocambio = "1"
    '                                        End If
    '                                    End Try
    '                                Loop
    '                            Catch ex As Exception
    '                                Debug.WriteLine(ex)
    '                            End Try
    '                        Case Else
    '                            tipocambio = "1"
    '                    End Select

    '                    ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString()))
    '                    ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                    ws.SetValue(excelRow, 2, dsFact.Tables(0).Rows(a)("uuid").ToString())
    '                    ws.SetValue(excelRow, 3, dsFact.Tables(0).Rows(a)("rfcEmisor").ToString())
    '                    ws.SetValue(excelRow, 4, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString())
    '                    rowRFC = dsFact.Tables(0).Rows(a)("rfcReceptor").ToString()
    '                    ws.SetValue(excelRow, 5, dsFact.Tables(0).Rows(a)("rfcReceptor").ToString())
    '                    ws.SetValue(excelRow, 6, dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                    ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 16, dsFact.Tables(0).Rows(a)("Moneda").ToString())
    '                    ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 18, dsFact.Tables(0).Rows(a)("clasificacion").ToString())
    '                    ws.SetValue(excelRow, 19, dsFact.Tables(0).Rows(a)("TipodeComprobante").ToString())
    '                    ws.SetValue(excelRow, 20, dsFact.Tables(0).Rows(a)("formaPago").ToString())
    '                    ws.SetValue(excelRow, 21, dsFact.Tables(0).Rows(a)("metodoPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(0).Rows(a)("UsoCFDI").ToString())

    '                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                    ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
    '                    'ws.Cells(excelRow, 1).Style.Border.BorderAround(ExcelBorderStyle.Thick)
    '                    If (dsFact.Tables(0).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                    End If
    '                    sumAnualRetISR = Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualRetIVA = Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualSubtotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualIVA8 = Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualIVA16 = Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualTrasladosTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualDescuento = Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualRetTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                    If (sumAnualRetTotal <> 0) Then
    '                        datasetAnualRetenciones.Tables(0).Rows.Add(rowRFC, "INGRESO", sumAnualRetISR, sumAnualRetIVA, sumAnualRetTotal, getMes(i + 1), sumAnualSubtotal, sumAnualIVA8, sumAnualIVA16, sumAnualTrasladosTotal, sumAnualDescuento, sumAnualTotal, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString(), dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    End If
    '                    excelRow += 1
    '                    subtotalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                    iva8All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                    iva16All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                    totTraslAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                    retISRAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                    retIVAAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                    totReteAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                    totDescAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                    totalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                Next

    '                ws.SetValue(excelRow, 1, "TOTAL INGRESOS NORMALES")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAll)
    '                ws.SetValue(excelRow, 8, iva8All)
    '                ws.SetValue(excelRow, 9, iva16All)
    '                ws.SetValue(excelRow, 10, totTraslAll)
    '                ws.SetValue(excelRow, 11, retISRAll)
    '                ws.SetValue(excelRow, 12, retIVAAll)
    '                ws.SetValue(excelRow, 13, totReteAll)
    '                ws.SetValue(excelRow, 14, totDescAll)
    '                ws.SetValue(excelRow, 15, totalAll)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                subtotalAllgastos += subtotalAll
    '                iva8Allgastos += iva8All
    '                iva16Allgastos += iva16All
    '                totTraslAllgastos += totTraslAll
    '                retISRAllgastos += retISRAll
    '                retIVAAllgastos += retIVAAll
    '                totReteAllgastos += totReteAll
    '                totDescAllgastos += totDescAll
    '                totalAllgastos += totalAll

    '                excelRow += 2
    '            End If
    '            If dsFact.Tables(1).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "INGRESOS - NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                excelRow += 1

    '                subtotalAll = 0
    '                iva8All = 0
    '                iva16All = 0
    '                totTraslAll = 0
    '                retISRAll = 0
    '                retIVAAll = 0
    '                totReteAll = 0
    '                totDescAll = 0
    '                totalAll = 0

    '                For a = 0 To dsFact.Tables(1).Rows.Count - 1


    '                    Select Case dsFact.Tables(1).Rows(a)("Moneda").ToString()
    '                        Case "MXN"
    '                            tipocambio = "1"

    '                        Case "USD"
    '                            Try
    '                                Dim maxRetries As Integer = 8
    '                                Dim attempt As Integer = 1
    '                                Dim success As Boolean = False
    '                                Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(1).Rows(a)("fechaEmision").ToString())

    '                                Do While attempt < maxRetries AndAlso Not success
    '                                    Try
    '                                        ' Subtract days based on attempt count
    '                                        Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
    '                                        Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
    '                                        Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

    '                                        Dim response As String = Await MakeHttpRequest(url)
    '                                        For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
    '                                            tipocambio = value
    '                                            success = True ' Set success to True if we get a value
    '                                        Next

    '                                    Catch ex As Exception
    '                                        attempt += 1
    '                                        If attempt = maxRetries Then
    '                                            tipocambio = "1"
    '                                        End If
    '                                    End Try
    '                                Loop
    '                            Catch ex As Exception
    '                                Debug.WriteLine(ex)
    '                            End Try
    '                        Case Else
    '                            tipocambio = "1"
    '                    End Select

    '                    ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(1).Rows(a)("fechaEmision").ToString()))
    '                    ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                    ws.SetValue(excelRow, 2, dsFact.Tables(1).Rows(a)("uuid").ToString())
    '                    ws.SetValue(excelRow, 3, dsFact.Tables(1).Rows(a)("rfcEmisor").ToString())
    '                    ws.SetValue(excelRow, 4, dsFact.Tables(1).Rows(a)("RegimenFiscal").ToString())
    '                    ws.SetValue(excelRow, 5, dsFact.Tables(1).Rows(a)("rfcReceptor").ToString())
    '                    ws.SetValue(excelRow, 6, dsFact.Tables(1).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                    ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(1).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(1).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(1).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(1).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(1).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 16, dsFact.Tables(1).Rows(a)("Moneda").ToString())
    '                    ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 18, dsFact.Tables(1).Rows(a)("clasificacion").ToString())
    '                    ws.SetValue(excelRow, 19, dsFact.Tables(1).Rows(a)("TipodeComprobante").ToString())
    '                    ws.SetValue(excelRow, 20, dsFact.Tables(1).Rows(a)("formaPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(1).Rows(a)("metodoPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(1).Rows(a)("UsoCFDI").ToString())

    '                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                    ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                    If (dsFact.Tables(1).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                    End If
    '                    excelRow += 1

    '                    subtotalAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                    iva8All += Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                    iva16All += Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                    totTraslAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                    retISRAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                    retIVAAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                    totReteAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                    totDescAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                    totalAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                Next
    '                ws.SetValue(excelRow, 1, "TOTAL INGRESOS NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAll)
    '                ws.SetValue(excelRow, 8, iva8All)
    '                ws.SetValue(excelRow, 9, iva16All)
    '                ws.SetValue(excelRow, 10, totTraslAll)
    '                ws.SetValue(excelRow, 11, retISRAll)
    '                ws.SetValue(excelRow, 12, retIVAAll)
    '                ws.SetValue(excelRow, 13, totReteAll)
    '                ws.SetValue(excelRow, 14, totDescAll)
    '                ws.SetValue(excelRow, 15, totalAll)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                subtotalAllgastos += subtotalAll
    '                iva8Allgastos += iva8All
    '                iva16Allgastos += iva16All
    '                totTraslAllgastos += totTraslAll
    '                retISRAllgastos += retISRAll
    '                retIVAAllgastos += retIVAAll
    '                totReteAllgastos += totReteAll
    '                totDescAllgastos += totDescAll
    '                totalAllgastos += totalAll

    '            End If
    '            If dsFact.Tables(0).Rows.Count > 0 Or dsFact.Tables(1).Rows.Count > 0 Then
    '                'excelRow += 1
    '                ws.SetValue(excelRow, 1, "TOTAL TODOS LOS INGRESOS")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAllgastos)
    '                ws.SetValue(excelRow, 8, iva8Allgastos)
    '                ws.SetValue(excelRow, 9, iva16Allgastos)
    '                ws.SetValue(excelRow, 10, totTraslAllgastos)
    '                ws.SetValue(excelRow, 11, retISRAllgastos)
    '                ws.SetValue(excelRow, 12, retIVAAllgastos)
    '                ws.SetValue(excelRow, 13, totReteAllgastos)
    '                ws.SetValue(excelRow, 14, totDescAllgastos)
    '                ws.SetValue(excelRow, 15, totalAllgastos)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesAzul)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                dtAnual.Rows.Add(myWorkSheets(i), iva8Allgastos, iva16Allgastos, totTraslAllgastos, retISRAllgastos, retIVAAllgastos, totReteAllgastos, subtotalAllgastos, totalAllgastos, "INGRESOS", totDescAllgastos)

    '            End If

    '            If dsFact.Tables(2).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "GASTOS")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerGris)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                excelRow += 1
    '                rowRFC = ""

    '                subtotalAll = 0
    '                iva8All = 0
    '                iva16All = 0
    '                totTraslAll = 0
    '                retISRAll = 0
    '                retIVAAll = 0
    '                totReteAll = 0
    '                totDescAll = 0
    '                totalAll = 0

    '                subtotalAllgastos = 0
    '                iva8Allgastos = 0
    '                iva16Allgastos = 0
    '                totTraslAllgastos = 0
    '                retISRAllgastos = 0
    '                retIVAAllgastos = 0
    '                totReteAllgastos = 0
    '                totDescAllgastos = 0
    '                totalAllgastos = 0

    '                For a = 0 To dsFact.Tables(2).Rows.Count - 1
    '                    Select Case dsFact.Tables(2).Rows(a)("Moneda").ToString()
    '                        Case "MXN"
    '                            tipocambio = "1"

    '                        Case "USD"
    '                            Try
    '                                Dim maxRetries As Integer = 8
    '                                Dim attempt As Integer = 1
    '                                Dim success As Boolean = False
    '                                Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString())

    '                                Do While attempt < maxRetries AndAlso Not success
    '                                    Try
    '                                        ' Subtract days based on attempt count
    '                                        Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
    '                                        Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
    '                                        Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

    '                                        Dim response As String = Await MakeHttpRequest(url)
    '                                        For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
    '                                            tipocambio = value
    '                                            success = True ' Set success to True if we get a value
    '                                        Next

    '                                    Catch ex As Exception
    '                                        attempt += 1
    '                                        If attempt = maxRetries Then
    '                                            tipocambio = "1"
    '                                        End If
    '                                    End Try
    '                                Loop
    '                            Catch ex As Exception
    '                                Debug.WriteLine(ex)
    '                            End Try
    '                        Case Else
    '                            tipocambio = "1"
    '                    End Select
    '                    rowRFC = dsFact.Tables(2).Rows(a)("rfcEmisor").ToString()

    '                    subtotalAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio)
    '                    iva8Allgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio)
    '                    iva16Allgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio)
    '                    totTraslAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio)
    '                    retISRAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio)
    '                    retIVAAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio)
    '                    totReteAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio)
    '                    totDescAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio)
    '                    totalAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio)
    '                    If a = 0 Or rowRFC = tempRFC Then
    '                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString()))
    '                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                        ws.SetValue(excelRow, 2, dsFact.Tables(2).Rows(a)("uuid").ToString())
    '                        ws.SetValue(excelRow, 3, dsFact.Tables(2).Rows(a)("rfcEmisor").ToString())
    '                        ws.SetValue(excelRow, 4, dsFact.Tables(2).Rows(a)("RegimenFiscal").ToString())
    '                        ws.SetValue(excelRow, 5, dsFact.Tables(2).Rows(a)("rfcReceptor").ToString())
    '                        ws.SetValue(excelRow, 6, dsFact.Tables(2).Rows(a)("RegimenFiscalReceptor").ToString())
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 16, dsFact.Tables(2).Rows(a)("Moneda").ToString())
    '                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 18, dsFact.Tables(2).Rows(a)("clasificacion").ToString())
    '                        ws.SetValue(excelRow, 19, dsFact.Tables(2).Rows(a)("TipodeComprobante").ToString())
    '                        ws.SetValue(excelRow, 20, dsFact.Tables(2).Rows(a)("formaPago").ToString())
    '                        ws.SetValue(excelRow, 21, dsFact.Tables(2).Rows(a)("metodoPago").ToString())
    '                        ws.SetValue(excelRow, 22, dsFact.Tables(2).Rows(a)("UsoCFDI").ToString())

    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        If (dsFact.Tables(2).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                        End If

    '                        excelRow += 1

    '                        subtotalAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                        iva8All += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                        iva16All += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                        totTraslAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                        retISRAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                        retIVAAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                        totReteAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                        totDescAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                        totalAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                    Else
    '                        'primero totales
    '                        ws.SetValue(excelRow, 1, "TOTAL " + tempRFC)
    '                        ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                        ws.SetValue(excelRow, 7, subtotalAll)
    '                        ws.SetValue(excelRow, 8, iva8All)
    '                        ws.SetValue(excelRow, 9, iva16All)
    '                        ws.SetValue(excelRow, 10, totTraslAll)
    '                        ws.SetValue(excelRow, 11, retISRAll)
    '                        ws.SetValue(excelRow, 12, retIVAAll)
    '                        ws.SetValue(excelRow, 13, totReteAll)
    '                        ws.SetValue(excelRow, 14, totDescAll)
    '                        ws.SetValue(excelRow, 15, totalAll)
    '                        Dim RFE As String = dsFact.Tables(2).Rows(a - 1)("RegimenFiscal").ToString()
    '                        Dim RFR As String = dsFact.Tables(2).Rows(a - 1)("RegimenFiscalReceptor").ToString()
    '                        If (totReteAll <> 0) Then
    '                            datasetAnualRetenciones.Tables(0).Rows.Add(tempRFC, "EGRESO", retISRAll, retIVAAll, totReteAll, getMes(i + 1), subtotalAll, iva8All, iva16All, totTraslAll, totDescAll, totalAll, RFE, RFR)
    '                        End If
    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        excelRow += 2
    '                        'luego lienas del nuevo

    '                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString()))
    '                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                        ws.SetValue(excelRow, 2, dsFact.Tables(2).Rows(a)("uuid").ToString())
    '                        ws.SetValue(excelRow, 3, dsFact.Tables(2).Rows(a)("rfcEmisor").ToString())
    '                        ws.SetValue(excelRow, 4, dsFact.Tables(2).Rows(a)("RegimenFiscal").ToString())
    '                        ws.SetValue(excelRow, 5, dsFact.Tables(2).Rows(a)("rfcReceptor").ToString())
    '                        ws.SetValue(excelRow, 6, dsFact.Tables(2).Rows(a)("RegimenFiscalReceptor").ToString())
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 16, dsFact.Tables(2).Rows(a)("Moneda").ToString())
    '                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 18, dsFact.Tables(2).Rows(a)("clasificacion").ToString())
    '                        ws.SetValue(excelRow, 19, dsFact.Tables(2).Rows(a)("TipodeComprobante").ToString())
    '                        ws.SetValue(excelRow, 20, dsFact.Tables(2).Rows(a)("formaPago").ToString())
    '                        ws.SetValue(excelRow, 21, dsFact.Tables(2).Rows(a)("metodoPago").ToString())
    '                        ws.SetValue(excelRow, 22, dsFact.Tables(2).Rows(a)("UsoCFDI").ToString())

    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        If (dsFact.Tables(2).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                        End If

    '                        excelRow += 1
    '                        'se resetea porque son por RFC


    '                        subtotalAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                        iva8All = Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                        iva16All = Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                        totTraslAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                        retISRAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                        retIVAAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                        totReteAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                        totDescAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                        totalAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                    End If

    '                    If a = dsFact.Tables(2).Rows.Count - 1 Then
    '                        ws.SetValue(excelRow, 1, "TOTAL " + rowRFC)
    '                        ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
    '                        ws.SetValue(excelRow, 7, subtotalAll)
    '                        ws.SetValue(excelRow, 8, iva8All)
    '                        ws.SetValue(excelRow, 9, iva16All)
    '                        ws.SetValue(excelRow, 10, totTraslAll)
    '                        ws.SetValue(excelRow, 11, retISRAll)
    '                        ws.SetValue(excelRow, 12, retIVAAll)
    '                        ws.SetValue(excelRow, 13, totReteAll)
    '                        ws.SetValue(excelRow, 14, totDescAll)
    '                        ws.SetValue(excelRow, 15, totalAll)

    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        excelRow += 1
    '                    End If

    '                    tempRFC = rowRFC

    '                Next

    '                excelRow += 1
    '                ws.SetValue(excelRow, 1, "TOTAL GASTOS NORMALES")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAllgastos)
    '                ws.SetValue(excelRow, 8, iva8Allgastos)
    '                ws.SetValue(excelRow, 9, iva16Allgastos)
    '                ws.SetValue(excelRow, 10, totTraslAllgastos)
    '                ws.SetValue(excelRow, 11, retISRAllgastos)
    '                ws.SetValue(excelRow, 12, retIVAAllgastos)
    '                ws.SetValue(excelRow, 13, totReteAllgastos)
    '                ws.SetValue(excelRow, 14, totDescAllgastos)
    '                ws.SetValue(excelRow, 15, totalAllgastos)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '            End If

    '            If dsFact.Tables(3).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "GASTOS - NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerGris)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                excelRow += 1

    '                subtotalAll = 0
    '                iva8All = 0
    '                iva16All = 0
    '                totTraslAll = 0
    '                retISRAll = 0
    '                retIVAAll = 0
    '                totReteAll = 0
    '                totDescAll = 0
    '                totalAll = 0

    '                For a = 0 To dsFact.Tables(3).Rows.Count - 1
    '                    ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(3).Rows(a)("fechaEmision").ToString()))
    '                    ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                    ws.SetValue(excelRow, 2, dsFact.Tables(3).Rows(a)("uuid").ToString())
    '                    ws.SetValue(excelRow, 3, dsFact.Tables(3).Rows(a)("rfcEmisor").ToString())
    '                    ws.SetValue(excelRow, 4, dsFact.Tables(3).Rows(a)("RegimenFiscal").ToString())
    '                    ws.SetValue(excelRow, 5, dsFact.Tables(3).Rows(a)("rfcReceptor").ToString())
    '                    ws.SetValue(excelRow, 6, dsFact.Tables(3).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                    ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(3).Rows(a)("subtotal").ToString()))
    '                    ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva8").ToString()))
    '                    ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva16").ToString()))
    '                    ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosTrasladados").ToString()))
    '                    ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(3).Rows(a)("retISR").ToString()))
    '                    ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(3).Rows(a)("retIVA").ToString()))
    '                    ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosRetenidos").ToString()))
    '                    ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(3).Rows(a)("descuento").ToString()))
    '                    ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(3).Rows(a)("total").ToString()))
    '                    ws.SetValue(excelRow, 16, dsFact.Tables(3).Rows(a)("Moneda").ToString())
    '                    ws.SetValue(excelRow, 18, dsFact.Tables(3).Rows(a)("clasificacion").ToString())
    '                    ws.SetValue(excelRow, 19, dsFact.Tables(3).Rows(a)("TipodeComprobante").ToString())
    '                    ws.SetValue(excelRow, 20, dsFact.Tables(3).Rows(a)("formaPago").ToString())
    '                    ws.SetValue(excelRow, 21, dsFact.Tables(3).Rows(a)("metodoPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(3).Rows(a)("UsoCFDI").ToString())

    '                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"

    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                    If (dsFact.Tables(3).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                    End If

    '                    excelRow += 1

    '                    subtotalAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("subtotal").ToString())
    '                    iva8All += Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva8").ToString())
    '                    iva16All += Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva16").ToString())
    '                    totTraslAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosTrasladados").ToString())
    '                    retISRAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("retISR").ToString())
    '                    retIVAAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("retIVA").ToString())
    '                    totReteAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosRetenidos").ToString())
    '                    totDescAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("descuento").ToString())
    '                    totalAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("total").ToString())
    '                Next

    '                ws.SetValue(excelRow, 1, "TOTAL GASTOS NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAll)
    '                ws.SetValue(excelRow, 8, iva8All)
    '                ws.SetValue(excelRow, 9, iva16All)
    '                ws.SetValue(excelRow, 10, totTraslAll)
    '                ws.SetValue(excelRow, 11, retISRAll)
    '                ws.SetValue(excelRow, 12, retIVAAll)
    '                ws.SetValue(excelRow, 13, totReteAll)
    '                ws.SetValue(excelRow, 14, totDescAll)
    '                ws.SetValue(excelRow, 15, totalAll)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                subtotalAllgastos += subtotalAll
    '                iva8Allgastos += iva8All
    '                iva16Allgastos += iva16All
    '                totTraslAllgastos += totTraslAll
    '                retISRAllgastos += retISRAll
    '                retIVAAllgastos += retIVAAll
    '                totReteAllgastos += totReteAll
    '                totDescAllgastos += totDescAll
    '                totalAllgastos += totalAll

    '            End If

    '            If dsFact.Tables(2).Rows.Count > 0 Or dsFact.Tables(3).Rows.Count > 0 Then
    '                'excelRow += 1
    '                ws.SetValue(excelRow, 1, "TOTAL TODOS LOS GASTOS")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAllgastos)
    '                ws.SetValue(excelRow, 8, iva8Allgastos)
    '                ws.SetValue(excelRow, 9, iva16Allgastos)
    '                ws.SetValue(excelRow, 10, totTraslAllgastos)
    '                ws.SetValue(excelRow, 11, retISRAllgastos)
    '                ws.SetValue(excelRow, 12, retIVAAllgastos)
    '                ws.SetValue(excelRow, 13, totReteAllgastos)
    '                ws.SetValue(excelRow, 14, totDescAllgastos)
    '                ws.SetValue(excelRow, 15, totalAllgastos)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesGris)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                dtAnual.Rows.Add(myWorkSheets(i), iva8Allgastos, iva16Allgastos, totTraslAllgastos, retISRAllgastos, retIVAAllgastos, totReteAllgastos, subtotalAllgastos, totalAllgastos, "GASTOS", totDescAllgastos)

    '            End If
    '            dsFact.Tables.Remove("Table1")
    '            dsFact.Tables.Remove("Table2")
    '            dsFact.Tables.Remove("Table3")
    '            dsFact.Tables.Remove("Table4")

    '        Next
    '    Catch ex As Exception
    '        Debug.WriteLine(ex)
    '    End Try

    '    Dim wst As ExcelWorksheet = excel.Workbook.Worksheets.Add("TOTAL")
    '    excelRow = 1
    '    wst.SetValue(excelRow, 1, myCliente + " | " + Year(myTable.Rows(0)("fechaEmision")).ToString())
    '    excelRow += 1

    '    Dim subtotalIngresos As Decimal = 0
    '    Dim iva8Ingresos As Decimal = 0
    '    Dim iva16Ingresos As Decimal = 0
    '    Dim totTraslIngresos As Decimal = 0
    '    Dim retISRIngresos As Decimal = 0
    '    Dim retIVAIngresos As Decimal = 0
    '    Dim totReteIngresos As Decimal = 0
    '    Dim totDescIngresos As Decimal = 0
    '    Dim totalIngresos As Decimal = 0

    '    Dim subtotalGastos As Decimal = 0
    '    Dim iva8Gastos As Decimal = 0
    '    Dim iva16Gastos As Decimal = 0
    '    Dim totTraslGastos As Decimal = 0
    '    Dim retISRGastos As Decimal = 0
    '    Dim retIVAGastos As Decimal = 0
    '    Dim totReteGastos As Decimal = 0
    '    Dim totDescGastos As Decimal = 0
    '    Dim totalGastos As Decimal = 0

    '    wst.SetValue(excelRow, 1, "Mes")
    '    wst.SetValue(excelRow, 2, "Clasificacion")
    '    wst.SetValue(excelRow, 3, "SubTotal")
    '    wst.SetValue(excelRow, 4, "IVA 8%")
    '    wst.SetValue(excelRow, 5, "IVA 16%")
    '    wst.SetValue(excelRow, 6, "Total Trasladados")
    '    wst.SetValue(excelRow, 7, "Retencion ISR")
    '    wst.SetValue(excelRow, 8, "Retencion IVA")
    '    wst.SetValue(excelRow, 9, "Total Retenidos")
    '    wst.SetValue(excelRow, 10, "Descuento")
    '    wst.SetValue(excelRow, 11, "Total")

    '    wst.Columns(1, 11).Width = 16

    '    wst.Cells("A1:K1").Merge = True
    '    wst.Cells("A1:K1").Style.Font.Size = 12
    '    wst.Cells("A1:K2").Style.Font.Bold = True
    '    wst.Cells("A1:K1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    wst.Cells("A2:K2").Style.WrapText = True
    '    wst.Cells("A2:K2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    'wts.Cells("A2:U2").Style.VerticalAlignment = ExcelVerticalAlignment.Center
    '    wst.Cells("A2:K2").Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wst.Cells("A2:K2").Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wst.Cells("A2:K2").Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wst.Cells("A2:K2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin
    '    excelRow += 1
    '    For n = 0 To dtAnual.Rows.Count - 1
    '        wst.SetValue(excelRow, 1, dtAnual.Rows(n)("mesNombreEmision").ToString())
    '        wst.SetValue(excelRow, 2, dtAnual.Rows(n)("clasificacion").ToString())
    '        wst.SetValue(excelRow, 3, Convert.ToDouble(dtAnual.Rows(n)("subtotal").ToString()))
    '        wst.SetValue(excelRow, 4, Convert.ToDouble(dtAnual.Rows(n)("iva8").ToString()))
    '        wst.SetValue(excelRow, 5, Convert.ToDouble(dtAnual.Rows(n)("iva16").ToString()))
    '        wst.SetValue(excelRow, 6, Convert.ToDouble(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString()))
    '        wst.SetValue(excelRow, 7, Convert.ToDouble(dtAnual.Rows(n)("retISR").ToString()))
    '        wst.SetValue(excelRow, 8, Convert.ToDouble(dtAnual.Rows(n)("retIVA").ToString()))
    '        wst.SetValue(excelRow, 9, Convert.ToDouble(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString()))
    '        wst.SetValue(excelRow, 10, Convert.ToDouble(dtAnual.Rows(n)("descuento").ToString()))
    '        wst.SetValue(excelRow, 11, Convert.ToDouble(dtAnual.Rows(n)("total").ToString()))

    '        wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"

    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '        If dtAnual.Rows(n)("clasificacion").ToString() = "INGRESOS" Then
    '            subtotalIngresos += Convert.ToDecimal(dtAnual.Rows(n)("subtotal").ToString())
    '            iva8Ingresos += Convert.ToDecimal(dtAnual.Rows(n)("iva8").ToString())
    '            iva16Ingresos += Convert.ToDecimal(dtAnual.Rows(n)("iva16").ToString())
    '            totTraslIngresos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString())
    '            retISRIngresos += Convert.ToDecimal(dtAnual.Rows(n)("retISR").ToString())
    '            retIVAIngresos += Convert.ToDecimal(dtAnual.Rows(n)("retIVA").ToString())
    '            totReteIngresos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString())
    '            totDescIngresos += Convert.ToDecimal(dtAnual.Rows(n)("descuento").ToString())
    '            totalIngresos += Convert.ToDecimal(dtAnual.Rows(n)("total").ToString())

    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

    '        ElseIf dtAnual.Rows(n)("clasificacion").ToString() = "GASTOS" Then
    '            subtotalGastos += Convert.ToDecimal(dtAnual.Rows(n)("subtotal").ToString())
    '            iva8Gastos += Convert.ToDecimal(dtAnual.Rows(n)("iva8").ToString())
    '            iva16Gastos += Convert.ToDecimal(dtAnual.Rows(n)("iva16").ToString())
    '            totTraslGastos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString())
    '            retISRGastos += Convert.ToDecimal(dtAnual.Rows(n)("retISR").ToString())
    '            retIVAGastos += Convert.ToDecimal(dtAnual.Rows(n)("retIVA").ToString())
    '            totReteGastos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString())
    '            totDescGastos += Convert.ToDecimal(dtAnual.Rows(n)("descuento").ToString())
    '            totalGastos += Convert.ToDecimal(dtAnual.Rows(n)("total").ToString())

    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '        End If

    '        excelRow += 1

    '    Next

    '    excelRow += 1
    '    wst.SetValue(excelRow, 1, "TOTAL INGRESOS")
    '    wst.SetValue(excelRow, 3, subtotalIngresos)
    '    wst.SetValue(excelRow, 4, iva8Ingresos)
    '    wst.SetValue(excelRow, 5, iva16Ingresos)
    '    wst.SetValue(excelRow, 6, totTraslIngresos)
    '    wst.SetValue(excelRow, 7, retISRIngresos)
    '    wst.SetValue(excelRow, 8, retIVAIngresos)
    '    wst.SetValue(excelRow, 9, totReteIngresos)
    '    wst.SetValue(excelRow, 10, totDescIngresos)
    '    wst.SetValue(excelRow, 11, totalIngresos)

    '    wst.Cells(excelRow, 1, excelRow, 2).Merge = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"
    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(totalesAzul)
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Font.Color.SetColor(letrasBlancas)

    '    excelRow += 1
    '    wst.SetValue(excelRow, 1, "TOTAL GASTOS")
    '    wst.SetValue(excelRow, 3, subtotalGastos)
    '    wst.SetValue(excelRow, 4, iva8Gastos)
    '    wst.SetValue(excelRow, 5, iva16Gastos)
    '    wst.SetValue(excelRow, 6, totTraslGastos)
    '    wst.SetValue(excelRow, 7, retISRGastos)
    '    wst.SetValue(excelRow, 8, retIVAGastos)
    '    wst.SetValue(excelRow, 9, totReteGastos)
    '    wst.SetValue(excelRow, 10, totDescGastos)
    '    wst.SetValue(excelRow, 11, totalGastos)

    '    wst.Cells(excelRow, 1, excelRow, 2).Merge = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"
    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(totalesGris)
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Font.Color.SetColor(letrasBlancas)

    '    Dim wsr As ExcelWorksheet = excel.Workbook.Worksheets.Add("RETENCIONES")
    '    excelRow = 1
    '    wsr.SetValue(excelRow, 1, myCliente + " | " + Year(myTable.Rows(0)("fechaEmision")).ToString())
    '    wsr.Cells("A1:N1").Merge = True
    '    wsr.Cells("A1:N1").Style.Font.Size = 12
    '    wsr.Cells("A1:N1").Style.Font.Bold = True
    '    wsr.Cells("A1:N1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    wsr.Columns(1, 14).Width = 16
    '    excelRow += 1
    '    wsr.SetValue(excelRow, 1, "RFC")
    '    wsr.SetValue(excelRow, 2, "Regimen Emisor")
    '    wsr.SetValue(excelRow, 3, "Regimen Receptor")
    '    wsr.SetValue(excelRow, 4, "Clasificacion")
    '    wsr.SetValue(excelRow, 5, "SubTotal")
    '    wsr.SetValue(excelRow, 6, "IVA 8%")
    '    wsr.SetValue(excelRow, 7, "IVA 16%")
    '    wsr.SetValue(excelRow, 8, "Total Trasladados")
    '    wsr.SetValue(excelRow, 9, "RetencionISR")
    '    wsr.SetValue(excelRow, 10, "RetencionIVA")
    '    wsr.SetValue(excelRow, 11, "RetencionTotal")
    '    wsr.SetValue(excelRow, 12, "Descuento")
    '    wsr.SetValue(excelRow, 13, "Total")
    '    wsr.SetValue(excelRow, 14, "Mes")
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Font.Bold = True
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.WrapText = True
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
    '    For Each row As DataRow In datasetAnualRetenciones.Tables(0).Rows
    '        excelRow += 1
    '        wsr.SetValue(excelRow, 1, row("anualRFC"))
    '        wsr.SetValue(excelRow, 2, row("anualRegimenFiscalEmisor"))
    '        wsr.SetValue(excelRow, 3, row("anualRegimenFiscalReceptor"))
    '        wsr.SetValue(excelRow, 4, row("anualClasificacion"))
    '        wsr.SetValue(excelRow, 5, Convert.ToDouble(row("anualSubtotal")))
    '        wsr.SetValue(excelRow, 6, Convert.ToDouble(row("anualIVA8")))
    '        wsr.SetValue(excelRow, 7, Convert.ToDouble(row("anualIVA16")))
    '        wsr.SetValue(excelRow, 8, Convert.ToDouble(row("anualTrasladosTotal")))
    '        wsr.SetValue(excelRow, 9, Convert.ToDouble(row("anualRetencionISR")))
    '        wsr.SetValue(excelRow, 10, Convert.ToDouble(row("anualRetencionIVA")))
    '        wsr.SetValue(excelRow, 11, Convert.ToDouble(row("anualRetencionTotal")))
    '        wsr.SetValue(excelRow, 12, Convert.ToDouble(row("anualDescuento")))
    '        wsr.SetValue(excelRow, 13, Convert.ToDouble(row("anualTotal")))
    '        wsr.SetValue(excelRow, 14, row("anualMes"))
    '        wsr.Cells(excelRow, 5, excelRow, 13).Style.Numberformat.Format = "$#,##0.00"
    '        wsr.Cells(excelRow, 1, excelRow, 14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '        If (row("anualClasificacion") = "INGRESO") Then
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.BackgroundColor.SetColor(subTotalAzul)
    '        Else
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.BackgroundColor.SetColor(subTotalGris)
    '        End If


    '    Next


    '    Dim myBites() = excel.GetAsByteArray()
    '    Dim base64 As String = Convert.ToBase64String(myBites)

    '    'Dim Path As String = Server.MapPath("~/includes/" + strFilename.ToString() + ".xlsx")
    '    'File.WriteAllBytes(Path, myBites)
    '    Response.Write(base64)

    'End Function

    Private Async Function generarCuadros() As Task
        ds = exec.getClientDataByID(id_user)
        Dim myCliente As String = ds.Tables(0).Rows(0)("name").ToString().ToUpper()

        Dim myObj = facturasData
        Dim dsFacts As DataSet = New DataSet
        'dsFacts.Tables.Add(JsonConvert.DeserializeObject(Of DataTable)(myObj))
        Dim factObject = JValue.Parse(myObj)

        Dim myTable As DataTable = New DataTable()
        Dim dtAnual As DataTable = New DataTable()
        Dim dtRetenciones As DataTable = New DataTable()

        Dim tipocambio As String = "1"

        Dim mesEmision As DataColumn = New DataColumn("mesEmision", GetType(System.Int64))
        Dim mesNombreEmision As DataColumn = New DataColumn("mesNombreEmision")
        Dim uuid As DataColumn = New DataColumn("uuid")
        Dim fechaEmision As DataColumn = New DataColumn("fechaEmision")
        Dim rfcEmisor As DataColumn = New DataColumn("rfcEmisor")
        Dim RegimenFiscal As DataColumn = New DataColumn("RegimenFiscal")
        Dim rfcReceptor As DataColumn = New DataColumn("rfcReceptor")
        Dim RegimenFiscalReceptor As DataColumn = New DataColumn("RegimenFiscalReceptor")
        Dim iva8 As DataColumn = New DataColumn("iva8")
        Dim iva16 As DataColumn = New DataColumn("iva16")
        Dim TotalImpuestosTrasladados As DataColumn = New DataColumn("TotalImpuestosTrasladados")
        Dim retISR As DataColumn = New DataColumn("retISR")
        Dim retIVA As DataColumn = New DataColumn("retIVA")
        Dim TotalImpuestosRetenidos As DataColumn = New DataColumn("TotalImpuestosRetenidos")
        Dim subtotal As DataColumn = New DataColumn("subtotal")
        Dim total As DataColumn = New DataColumn("total")
        Dim Moneda As DataColumn = New DataColumn("Moneda")
        'Dim TipoCambio As DataColumn = New DataColumn("TipoCambio")
        Dim clasificacion As DataColumn = New DataColumn("clasificacion")
        Dim descuento As DataColumn = New DataColumn("descuento")
        Dim TipodeComprobante As DataColumn = New DataColumn("TipodeComprobante")
        Dim formaPago As DataColumn = New DataColumn("formaPago")
        Dim metodoPago As DataColumn = New DataColumn("metodoPago")
        Dim UsoCFDI As DataColumn = New DataColumn("UsoCFDI")

        Dim anualRFC As DataColumn = New DataColumn("anualRFC")
        Dim anualRetencionISR As DataColumn = New DataColumn("anualRetencionISR")
        Dim anualRetencionIVA As DataColumn = New DataColumn("anualRetencionIVA")
        Dim anualRetencionTotal As DataColumn = New DataColumn("anualRetencionTotal")
        Dim anualClasificacion As DataColumn = New DataColumn("anualClasificacion")
        Dim anualMes As DataColumn = New DataColumn("anualMes")
        Dim anualSubtotal As DataColumn = New DataColumn("anualSubtotal")
        Dim anualIVA8 As DataColumn = New DataColumn("anualIVA8")
        Dim anualIVA16 As DataColumn = New DataColumn("anualIVA16")
        Dim anualTrasladosTotal As DataColumn = New DataColumn("anualTrasladosTotal")
        Dim anualDescuento As DataColumn = New DataColumn("anualDescuento")
        Dim anualTotal As DataColumn = New DataColumn("anualTotal")
        Dim anualRegimenFiscalEmisor As DataColumn = New DataColumn("anualRegimenFiscalEmisor")
        Dim anualRegimenFiscalReceptor As DataColumn = New DataColumn("anualRegimenFiscalReceptor")

        dtRetenciones.Columns.Add(anualRFC)
        dtRetenciones.Columns.Add(anualClasificacion)
        dtRetenciones.Columns.Add(anualRetencionISR)
        dtRetenciones.Columns.Add(anualRetencionIVA)
        dtRetenciones.Columns.Add(anualRetencionTotal)
        dtRetenciones.Columns.Add(anualMes)
        dtRetenciones.Columns.Add(anualSubtotal)
        dtRetenciones.Columns.Add(anualIVA8)
        dtRetenciones.Columns.Add(anualIVA16)
        dtRetenciones.Columns.Add(anualTrasladosTotal)
        dtRetenciones.Columns.Add(anualDescuento)
        dtRetenciones.Columns.Add(anualTotal)
        dtRetenciones.Columns.Add(anualRegimenFiscalEmisor)
        dtRetenciones.Columns.Add(anualRegimenFiscalReceptor)

        myTable.Columns.Add(mesEmision)
        myTable.Columns.Add(mesNombreEmision)
        myTable.Columns.Add(uuid)
        myTable.Columns.Add(fechaEmision)
        myTable.Columns.Add(rfcEmisor)
        myTable.Columns.Add(RegimenFiscal)
        myTable.Columns.Add(rfcReceptor)
        myTable.Columns.Add(RegimenFiscalReceptor)
        myTable.Columns.Add(iva8)
        myTable.Columns.Add(iva16)
        myTable.Columns.Add(TotalImpuestosTrasladados)
        myTable.Columns.Add(retISR)
        myTable.Columns.Add(retIVA)
        myTable.Columns.Add(TotalImpuestosRetenidos)
        myTable.Columns.Add(subtotal)
        myTable.Columns.Add(total)
        myTable.Columns.Add(Moneda)
        'myTable.Columns.Add(TipoCambio)
        myTable.Columns.Add(clasificacion)
        myTable.Columns.Add(descuento)
        myTable.Columns.Add(TipodeComprobante)
        myTable.Columns.Add(formaPago)
        myTable.Columns.Add(metodoPago)
        myTable.Columns.Add(UsoCFDI)

        Dim myTableTemp As DataTable
        myTableTemp = myTable.Clone()

        dtAnual = myTable.Clone()
        dtAnual.Columns.Remove("mesEmision")
        dtAnual.Columns.Remove("uuid")
        dtAnual.Columns.Remove("fechaEmision")
        dtAnual.Columns.Remove("rfcEmisor")
        dtAnual.Columns.Remove("RegimenFiscal")
        dtAnual.Columns.Remove("rfcReceptor")
        dtAnual.Columns.Remove("RegimenFiscalReceptor")
        dtAnual.Columns.Remove("Moneda")
        dtAnual.Columns.Remove("TipodeComprobante")
        dtAnual.Columns.Remove("formaPago")
        dtAnual.Columns.Remove("metodoPago")
        dtAnual.Columns.Remove("UsoCFDI")

        Dim dsFact As DataSet = New DataSet

        Dim datasetAnualRetenciones As DataSet = New DataSet

        For Each factRow In factObject
            Dim mEmi As Integer = Month(Convert.ToDateTime(Convert.ToString(factRow(1))))
            Dim mEmiNombre As String = getMes(Convert.ToInt32(mEmi))
            myTable.Rows.Add(mEmi, mEmiNombre, Convert.ToString(factRow(0)), Convert.ToString(factRow(1)), Convert.ToString(factRow(2)), Convert.ToString(factRow(3)), Convert.ToString(factRow(4)), Convert.ToString(factRow(5)), Convert.ToString(factRow(6)), Convert.ToString(factRow(7)), Convert.ToString(factRow(8)), Convert.ToString(factRow(9)), Convert.ToString(factRow(10)), Convert.ToString(factRow(11)), Convert.ToString(factRow(12)), Convert.ToString(factRow(13)), Convert.ToString(factRow(14)), Convert.ToString(factRow(15)), Convert.ToString(factRow(16)), Convert.ToString(factRow(17)), Convert.ToString(factRow(18)), Convert.ToString(factRow(19)), Convert.ToString(factRow(20)))
        Next

        myTable.DefaultView.Sort = "mesEmision asc, clasificacion desc, TipodeComprobante, rfcEmisor"
        myTable = myTable.DefaultView.ToTable()

        'myTable.DefaultView.Sort = "mesEmision asc"
        'myTable = myTable.DefaultView.ToTable()
        Dim mTemp = ""
        Dim mRow = ""
        Dim strFilename As String = "cuadros_" + Now.Date.Day.ToString + "-" + Now.Date.Month.ToString + "-" + Now.Date.Year.ToString + "-" + Now.Date.Minute.ToString + "-" + Now.Date.Second.ToString
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial
        Dim excel As New ExcelPackage()
        'Dim ExcelWorksheets As ExcelWorksheet
        'Dim ExcelWorksheets As ExcelWorksheet
        Dim ec As Integer = 0
        Dim wsList As String = ""

        For i = 0 To myTable.Rows.Count - 1
            mRow = myTable.Rows(i)("mesNombreEmision").ToString()

            If i = 0 Then
                wsList = mRow + ","
            ElseIf mRow = mTemp Then

            Else
                wsList += mRow + ","
            End If

            mTemp = mRow
        Next

        wsList = wsList.Substring(0, wsList.Length - 1)
        Dim totalRows As Integer = myTable.Rows.Count

        Dim myWorkSheets() As String
        myWorkSheets = Split(wsList, ",")
        Dim subtotalAnual As Decimal = 0
        Dim iva8Anual As Decimal = 0
        Dim iva16Anual As Decimal = 0
        Dim totTraslAnual As Decimal = 0
        Dim retISRAnual As Decimal = 0
        Dim retIVAAnual As Decimal = 0
        Dim totReteAnual As Decimal = 0
        Dim totDescAnual As Decimal = 0
        Dim totalAnual As Decimal = 0
        Dim excelRow = 1

        Dim headerAzul As Color = System.Drawing.ColorTranslator.FromHtml("#2F75B5")
        Dim subTotalAzul As Color = System.Drawing.ColorTranslator.FromHtml("#DDEBF7")
        Dim totalesAzul As Color = System.Drawing.ColorTranslator.FromHtml("#1F4E78")

        Dim headerGris As Color = System.Drawing.ColorTranslator.FromHtml("#7B7B7B")
        Dim subTotalGris As Color = System.Drawing.ColorTranslator.FromHtml("#EDEDED")
        Dim totalesGris As Color = System.Drawing.ColorTranslator.FromHtml("#525252")

        Dim subrayadoAmarillo As Color = System.Drawing.ColorTranslator.FromHtml("#FFFF59")

        Dim letrasBlancas As Color = Color.White

        datasetAnualRetenciones.Tables.Add(dtRetenciones) 'retenciones
        Try
            For i = 0 To myWorkSheets.Length - 1
                Dim subtotalAll As Decimal = 0
                Dim iva8All As Decimal = 0
                Dim iva16All As Decimal = 0
                Dim totTraslAll As Decimal = 0
                Dim retISRAll As Decimal = 0
                Dim retIVAAll As Decimal = 0
                Dim totReteAll As Decimal = 0
                Dim totDescAll As Decimal = 0
                Dim totalAll As Decimal = 0

                Dim subtotalAllgastos As Decimal = 0
                Dim iva8Allgastos As Decimal = 0
                Dim iva16Allgastos As Decimal = 0
                Dim totTraslAllgastos As Decimal = 0
                Dim retISRAllgastos As Decimal = 0
                Dim retIVAAllgastos As Decimal = 0
                Dim totReteAllgastos As Decimal = 0
                Dim totDescAllgastos As Decimal = 0
                Dim totalAllgastos As Decimal = 0

                Dim tempRFC As String = ""
                Dim rowRFC As String = ""

                Dim dtINor As DataTable = myTableTemp.Clone()
                Dim dtINom As DataTable = myTableTemp.Clone()
                Dim dtENor As DataTable = myTableTemp.Clone()
                Dim dtENom As DataTable = myTableTemp.Clone()


                dsFact.Tables.Add(dtINor) 'ingresos-normales
                dsFact.Tables.Add(dtINom) 'ingresos-nomina
                dsFact.Tables.Add(dtENor) 'egresos-normales
                dsFact.Tables.Add(dtENom) 'egresos-nomina


                For j = 0 To totalRows - 1
                    If myTable.Rows(j)("mesNombreEmision").ToString() = myWorkSheets(i) Then
                        If myTable.Rows(j)("clasificacion").ToString() = "Ingreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
                            dsFact.Tables(0).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                        End If

                        If myTable.Rows(j)("clasificacion").ToString() = "Ingreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
                            dsFact.Tables(1).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                        End If

                        If myTable.Rows(j)("clasificacion").ToString() = "Egreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
                            dsFact.Tables(2).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                        End If

                        If myTable.Rows(j)("clasificacion").ToString() = "Egreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
                            dsFact.Tables(3).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                        End If
                    End If
                Next

                Dim ws As ExcelWorksheet = excel.Workbook.Worksheets.Add(myWorkSheets(i))
                excelRow = 1

                ws.SetValue(excelRow, 1, myCliente + " | " + myWorkSheets(i).ToString() + " " + Year(myTable.Rows(0)("fechaEmision")).ToString())
                excelRow += 1

                ws.SetValue(excelRow, 1, "Fecha")
                ws.SetValue(excelRow, 2, "Folio")
                ws.SetValue(excelRow, 3, "Emisor")
                ws.SetValue(excelRow, 4, "Regimen Emisor")
                ws.SetValue(excelRow, 5, "Receptor")
                ws.SetValue(excelRow, 6, "Regimen Receptor")
                ws.SetValue(excelRow, 7, "SubTotal")
                ws.SetValue(excelRow, 8, "IVA 8%")
                ws.SetValue(excelRow, 9, "IVA 16%")
                ws.SetValue(excelRow, 10, "Total Trasladados")
                ws.SetValue(excelRow, 11, "Retencion ISR")
                ws.SetValue(excelRow, 12, "Retencion IVA")
                ws.SetValue(excelRow, 13, "Total Retenidos")
                ws.SetValue(excelRow, 14, "Descuento")
                ws.SetValue(excelRow, 15, "Total")
                ws.SetValue(excelRow, 16, "Moneda")
                ws.SetValue(excelRow, 17, "Tipo de cambio")
                ws.SetValue(excelRow, 18, "Clasificación")
                ws.SetValue(excelRow, 19, "Tipo de Comprobante")
                ws.SetValue(excelRow, 20, "Forma Pago")
                ws.SetValue(excelRow, 21, "Metodo Pago")
                ws.SetValue(excelRow, 22, "Uso CFDI")
                excelRow += 1

                ws.Row(2).Height = 30
                'ws.Cells("A2:U2").AutoFitColumns()
                ws.Column(1).Width = 12
                ws.Column(2).Width = 39
                ws.Column(3).Width = 15
                ws.Column(4).Width = 9
                ws.Column(5).Width = 15
                ws.Column(6).Width = 9
                ws.Column(7).Width = 15
                ws.Column(8).Width = 15
                ws.Column(9).Width = 15
                ws.Column(10).Width = 15
                ws.Column(11).Width = 15
                ws.Column(12).Width = 15
                ws.Column(13).Width = 15
                ws.Column(14).Width = 15
                ws.Column(15).Width = 15
                ws.Column(16).Width = 8
                ws.Column(17).Width = 8
                ws.Column(18).Width = 12
                ws.Column(19).Width = 12
                ws.Column(20).Width = 7
                ws.Column(21).Width = 8
                ws.Column(22).Width = 6
                ws.Column(23).Width = 6

                ws.Cells("A1:V1").Merge = True
                ws.Cells("A1:V1").Style.Font.Size = 12
                ws.Cells("A1:V2").Style.Font.Bold = True
                ws.Cells("A1:V1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                ws.Cells("A2:V2").Style.WrapText = True
                ws.Cells("A2:V2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                'ws.Cells("A2:U2").Style.VerticalAlignment = ExcelVerticalAlignment.Center
                ws.Cells("A2:V2").Style.Border.Top.Style = ExcelBorderStyle.Thin
                ws.Cells("A2:V2").Style.Border.Left.Style = ExcelBorderStyle.Thin
                ws.Cells("A2:V2").Style.Border.Right.Style = ExcelBorderStyle.Thin
                ws.Cells("A2:V2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                If dsFact.Tables(0).Rows.Count > 0 Then

                    ws.SetValue(excelRow, 1, "INGRESOS")
                    ws.Cells(excelRow, 1, excelRow, 22).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)
                    Dim sumAnualRetISR As Decimal = 0
                    Dim sumAnualRetIVA As Decimal = 0
                    Dim sumAnualRetTotal As Decimal = 0
                    Dim sumAnualSubtotal As Decimal = 0
                    Dim sumAnualIVA8 As Decimal = 0
                    Dim sumAnualIVA16 As Decimal = 0
                    Dim sumAnualTrasladosTotal As Decimal = 0
                    Dim sumAnualDescuento As Decimal = 0
                    Dim sumAnualTotal As Decimal = 0
                    excelRow += 1
                    For a = 0 To dsFact.Tables(0).Rows.Count - 1
                        Select Case dsFact.Tables(0).Rows(a)("Moneda").ToString()
                            Case "MXN"
                                tipocambio = "1"

                            Case "USD"
                                Try
                                    Dim maxRetries As Integer = 8
                                    Dim attempt As Integer = 1
                                    Dim success As Boolean = False
                                    Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString())

                                    Do While attempt < maxRetries AndAlso Not success
                                        Try
                                            ' Subtract days based on attempt count
                                            Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
                                            Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
                                            Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

                                            Dim response As String = Await MakeHttpRequest(url)

                                            For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
                                                tipocambio = value
                                                success = True ' Set success to True if we get a value
                                            Next

                                        Catch ex As Exception
                                            attempt += 1
                                            If attempt = maxRetries Then
                                                tipocambio = "1"
                                            End If
                                        End Try
                                    Loop
                                Catch ex As Exception
                                    Debug.WriteLine(ex)
                                End Try
                            Case Else
                                tipocambio = "1"
                        End Select

                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString()))
                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
                        ws.SetValue(excelRow, 2, dsFact.Tables(0).Rows(a)("uuid").ToString())
                        ws.SetValue(excelRow, 3, dsFact.Tables(0).Rows(a)("rfcEmisor").ToString())
                        ws.SetValue(excelRow, 4, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString())
                        rowRFC = dsFact.Tables(0).Rows(a)("rfcReceptor").ToString()
                        ws.SetValue(excelRow, 5, dsFact.Tables(0).Rows(a)("rfcReceptor").ToString())
                        ws.SetValue(excelRow, 6, dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 16, dsFact.Tables(0).Rows(a)("Moneda").ToString())
                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 18, dsFact.Tables(0).Rows(a)("clasificacion").ToString())
                        ws.SetValue(excelRow, 19, dsFact.Tables(0).Rows(a)("TipodeComprobante").ToString())
                        ws.SetValue(excelRow, 20, dsFact.Tables(0).Rows(a)("formaPago").ToString())
                        ws.SetValue(excelRow, 21, dsFact.Tables(0).Rows(a)("metodoPago").ToString())
                        ws.SetValue(excelRow, 22, dsFact.Tables(0).Rows(a)("UsoCFDI").ToString())

                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                        'ws.Cells(excelRow, 1).Style.Border.BorderAround(ExcelBorderStyle.Thick)
                        If (dsFact.Tables(0).Rows(a)("formaPago").ToString() = "Efectivo") Then
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
                        End If
                        sumAnualRetISR = Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualRetIVA = Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualSubtotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualIVA8 = Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualIVA16 = Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualTrasladosTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualDescuento = Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))
                        sumAnualRetTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
                        If (sumAnualRetTotal <> 0) Then
                            datasetAnualRetenciones.Tables(0).Rows.Add(rowRFC, "INGRESO", sumAnualRetISR, sumAnualRetIVA, sumAnualRetTotal, getMes(i + 1), sumAnualSubtotal, sumAnualIVA8, sumAnualIVA16, sumAnualTrasladosTotal, sumAnualDescuento, sumAnualTotal, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString(), dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
                        End If
                        excelRow += 1
                        subtotalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
                        iva8All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
                        iva16All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
                        totTraslAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
                        retISRAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
                        retIVAAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
                        totReteAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
                        totDescAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
                        totalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

                    Next

                    ws.SetValue(excelRow, 1, "TOTAL INGRESOS NORMALES")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    ws.SetValue(excelRow, 7, subtotalAll)
                    ws.SetValue(excelRow, 8, iva8All)
                    ws.SetValue(excelRow, 9, iva16All)
                    ws.SetValue(excelRow, 10, totTraslAll)
                    ws.SetValue(excelRow, 11, retISRAll)
                    ws.SetValue(excelRow, 12, retIVAAll)
                    ws.SetValue(excelRow, 13, totReteAll)
                    ws.SetValue(excelRow, 14, totDescAll)
                    ws.SetValue(excelRow, 15, totalAll)

                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                    subtotalAllgastos += subtotalAll
                    iva8Allgastos += iva8All
                    iva16Allgastos += iva16All
                    totTraslAllgastos += totTraslAll
                    retISRAllgastos += retISRAll
                    retIVAAllgastos += retIVAAll
                    totReteAllgastos += totReteAll
                    totDescAllgastos += totDescAll
                    totalAllgastos += totalAll

                    excelRow += 2
                End If
                If dsFact.Tables(1).Rows.Count > 0 Then
                    ws.SetValue(excelRow, 1, "INGRESOS - NOMINA")
                    ws.Cells(excelRow, 1, excelRow, 22).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

                    excelRow += 1

                    subtotalAll = 0
                    iva8All = 0
                    iva16All = 0
                    totTraslAll = 0
                    retISRAll = 0
                    retIVAAll = 0
                    totReteAll = 0
                    totDescAll = 0
                    totalAll = 0

                    For a = 0 To dsFact.Tables(1).Rows.Count - 1


                        Select Case dsFact.Tables(1).Rows(a)("Moneda").ToString()
                            Case "MXN"
                                tipocambio = "1"

                            Case "USD"
                                Try
                                    Dim maxRetries As Integer = 8
                                    Dim attempt As Integer = 1
                                    Dim success As Boolean = False
                                    Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(1).Rows(a)("fechaEmision").ToString())

                                    Do While attempt < maxRetries AndAlso Not success
                                        Try
                                            ' Subtract days based on attempt count
                                            Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
                                            Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
                                            Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

                                            Dim response As String = Await MakeHttpRequest(url)
                                            For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
                                                tipocambio = value
                                                success = True ' Set success to True if we get a value
                                            Next

                                        Catch ex As Exception
                                            attempt += 1
                                            If attempt = maxRetries Then
                                                tipocambio = "1"
                                            End If
                                        End Try
                                    Loop
                                Catch ex As Exception
                                    Debug.WriteLine(ex)
                                End Try
                            Case Else
                                tipocambio = "1"
                        End Select

                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(1).Rows(a)("fechaEmision").ToString()))
                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
                        ws.SetValue(excelRow, 2, dsFact.Tables(1).Rows(a)("uuid").ToString())
                        ws.SetValue(excelRow, 3, dsFact.Tables(1).Rows(a)("rfcEmisor").ToString())
                        ws.SetValue(excelRow, 4, dsFact.Tables(1).Rows(a)("RegimenFiscal").ToString())
                        ws.SetValue(excelRow, 5, dsFact.Tables(1).Rows(a)("rfcReceptor").ToString())
                        ws.SetValue(excelRow, 6, dsFact.Tables(1).Rows(a)("RegimenFiscalReceptor").ToString())
                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(1).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(1).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(1).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(1).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(1).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 16, dsFact.Tables(1).Rows(a)("Moneda").ToString())
                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 18, dsFact.Tables(1).Rows(a)("clasificacion").ToString())
                        ws.SetValue(excelRow, 19, dsFact.Tables(1).Rows(a)("TipodeComprobante").ToString())
                        ws.SetValue(excelRow, 20, dsFact.Tables(1).Rows(a)("formaPago").ToString())
                        ws.SetValue(excelRow, 22, dsFact.Tables(1).Rows(a)("metodoPago").ToString())
                        ws.SetValue(excelRow, 22, dsFact.Tables(1).Rows(a)("UsoCFDI").ToString())

                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                        If (dsFact.Tables(1).Rows(a)("formaPago").ToString() = "Efectivo") Then
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
                        End If
                        excelRow += 1

                        subtotalAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
                        iva8All += Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
                        iva16All += Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
                        totTraslAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
                        retISRAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
                        retIVAAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
                        totReteAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
                        totDescAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
                        totalAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

                    Next
                    ws.SetValue(excelRow, 1, "TOTAL INGRESOS NOMINA")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    ws.SetValue(excelRow, 7, subtotalAll)
                    ws.SetValue(excelRow, 8, iva8All)
                    ws.SetValue(excelRow, 9, iva16All)
                    ws.SetValue(excelRow, 10, totTraslAll)
                    ws.SetValue(excelRow, 11, retISRAll)
                    ws.SetValue(excelRow, 12, retIVAAll)
                    ws.SetValue(excelRow, 13, totReteAll)
                    ws.SetValue(excelRow, 14, totDescAll)
                    ws.SetValue(excelRow, 15, totalAll)

                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                    excelRow += 2

                    subtotalAllgastos += subtotalAll
                    iva8Allgastos += iva8All
                    iva16Allgastos += iva16All
                    totTraslAllgastos += totTraslAll
                    retISRAllgastos += retISRAll
                    retIVAAllgastos += retIVAAll
                    totReteAllgastos += totReteAll
                    totDescAllgastos += totDescAll
                    totalAllgastos += totalAll

                End If
                If dsFact.Tables(0).Rows.Count > 0 Or dsFact.Tables(1).Rows.Count > 0 Then
                    'excelRow += 1
                    ws.SetValue(excelRow, 1, "TOTAL TODOS LOS INGRESOS")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    ws.SetValue(excelRow, 7, subtotalAllgastos)
                    ws.SetValue(excelRow, 8, iva8Allgastos)
                    ws.SetValue(excelRow, 9, iva16Allgastos)
                    ws.SetValue(excelRow, 10, totTraslAllgastos)
                    ws.SetValue(excelRow, 11, retISRAllgastos)
                    ws.SetValue(excelRow, 12, retIVAAllgastos)
                    ws.SetValue(excelRow, 13, totReteAllgastos)
                    ws.SetValue(excelRow, 14, totDescAllgastos)
                    ws.SetValue(excelRow, 15, totalAllgastos)

                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesAzul)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                    excelRow += 2

                    dtAnual.Rows.Add(myWorkSheets(i), iva8Allgastos, iva16Allgastos, totTraslAllgastos, retISRAllgastos, retIVAAllgastos, totReteAllgastos, subtotalAllgastos, totalAllgastos, "INGRESOS", totDescAllgastos)

                End If

                If dsFact.Tables(2).Rows.Count > 0 Then
                    ws.SetValue(excelRow, 1, "GASTOS")
                    ws.Cells(excelRow, 1, excelRow, 22).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerGris)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

                    excelRow += 1
                    rowRFC = ""

                    subtotalAll = 0
                    iva8All = 0
                    iva16All = 0
                    totTraslAll = 0
                    retISRAll = 0
                    retIVAAll = 0
                    totReteAll = 0
                    totDescAll = 0
                    totalAll = 0

                    subtotalAllgastos = 0
                    iva8Allgastos = 0
                    iva16Allgastos = 0
                    totTraslAllgastos = 0
                    retISRAllgastos = 0
                    retIVAAllgastos = 0
                    totReteAllgastos = 0
                    totDescAllgastos = 0
                    totalAllgastos = 0

                    For a = 0 To dsFact.Tables(2).Rows.Count - 1
                        Select Case dsFact.Tables(2).Rows(a)("Moneda").ToString()
                            Case "MXN"
                                tipocambio = "1"

                            Case "USD"
                                Try
                                    Dim maxRetries As Integer = 8
                                    Dim attempt As Integer = 1
                                    Dim success As Boolean = False
                                    Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString())

                                    Do While attempt < maxRetries AndAlso Not success
                                        Try
                                            ' Subtract days based on attempt count
                                            Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
                                            Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
                                            Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

                                            Dim response As String = Await MakeHttpRequest(url)
                                            For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
                                                tipocambio = value
                                                success = True ' Set success to True if we get a value
                                            Next

                                        Catch ex As Exception
                                            attempt += 1
                                            If attempt = maxRetries Then
                                                tipocambio = "1"
                                            End If
                                        End Try
                                    Loop
                                Catch ex As Exception
                                    Debug.WriteLine(ex)
                                End Try
                            Case Else
                                tipocambio = "1"
                        End Select
                        rowRFC = dsFact.Tables(2).Rows(a)("rfcEmisor").ToString()

                        subtotalAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio)
                        iva8Allgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio)
                        iva16Allgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio)
                        totTraslAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio)
                        retISRAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio)
                        retIVAAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio)
                        totReteAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio)
                        totDescAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio)
                        totalAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio)
                        If a = 0 Or rowRFC = tempRFC Then
                            ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString()))
                            ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
                            ws.SetValue(excelRow, 2, dsFact.Tables(2).Rows(a)("uuid").ToString())
                            ws.SetValue(excelRow, 3, dsFact.Tables(2).Rows(a)("rfcEmisor").ToString())
                            ws.SetValue(excelRow, 4, dsFact.Tables(2).Rows(a)("RegimenFiscal").ToString())
                            ws.SetValue(excelRow, 5, dsFact.Tables(2).Rows(a)("rfcReceptor").ToString())
                            ws.SetValue(excelRow, 6, dsFact.Tables(2).Rows(a)("RegimenFiscalReceptor").ToString())
                            ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                            ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 16, dsFact.Tables(2).Rows(a)("Moneda").ToString())
                            ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 18, dsFact.Tables(2).Rows(a)("clasificacion").ToString())
                            ws.SetValue(excelRow, 19, dsFact.Tables(2).Rows(a)("TipodeComprobante").ToString())
                            ws.SetValue(excelRow, 20, dsFact.Tables(2).Rows(a)("formaPago").ToString())
                            ws.SetValue(excelRow, 21, dsFact.Tables(2).Rows(a)("metodoPago").ToString())
                            ws.SetValue(excelRow, 22, dsFact.Tables(2).Rows(a)("UsoCFDI").ToString())

                            ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                            ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                            If (dsFact.Tables(2).Rows(a)("formaPago").ToString() = "Efectivo") Then
                                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
                            End If

                            excelRow += 1

                            subtotalAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
                            iva8All += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
                            iva16All += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
                            totTraslAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
                            retISRAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
                            retIVAAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
                            totReteAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
                            totDescAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
                            totalAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

                        Else
                            'primero totales
                            ws.SetValue(excelRow, 1, "TOTAL " + tempRFC)
                            ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                            ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                            ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                            ws.SetValue(excelRow, 7, subtotalAll)
                            ws.SetValue(excelRow, 8, iva8All)
                            ws.SetValue(excelRow, 9, iva16All)
                            ws.SetValue(excelRow, 10, totTraslAll)
                            ws.SetValue(excelRow, 11, retISRAll)
                            ws.SetValue(excelRow, 12, retIVAAll)
                            ws.SetValue(excelRow, 13, totReteAll)
                            ws.SetValue(excelRow, 14, totDescAll)
                            ws.SetValue(excelRow, 15, totalAll)
                            Dim RFE As String = dsFact.Tables(2).Rows(a - 1)("RegimenFiscal").ToString()
                            Dim RFR As String = dsFact.Tables(2).Rows(a - 1)("RegimenFiscalReceptor").ToString()
                            If (totReteAll <> 0) Then
                                datasetAnualRetenciones.Tables(0).Rows.Add(tempRFC, "EGRESO", retISRAll, retIVAAll, totReteAll, getMes(i + 1), subtotalAll, iva8All, iva16All, totTraslAll, totDescAll, totalAll, RFE, RFR)
                            End If
                            ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                            ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True

                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                            excelRow += 2
                            'luego lienas del nuevo

                            ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString()))
                            ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
                            ws.SetValue(excelRow, 2, dsFact.Tables(2).Rows(a)("uuid").ToString())
                            ws.SetValue(excelRow, 3, dsFact.Tables(2).Rows(a)("rfcEmisor").ToString())
                            ws.SetValue(excelRow, 4, dsFact.Tables(2).Rows(a)("RegimenFiscal").ToString())
                            ws.SetValue(excelRow, 5, dsFact.Tables(2).Rows(a)("rfcReceptor").ToString())
                            ws.SetValue(excelRow, 6, dsFact.Tables(2).Rows(a)("RegimenFiscalReceptor").ToString())
                            ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                            ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 16, dsFact.Tables(2).Rows(a)("Moneda").ToString())
                            ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
                            ws.SetValue(excelRow, 18, dsFact.Tables(2).Rows(a)("clasificacion").ToString())
                            ws.SetValue(excelRow, 19, dsFact.Tables(2).Rows(a)("TipodeComprobante").ToString())
                            ws.SetValue(excelRow, 20, dsFact.Tables(2).Rows(a)("formaPago").ToString())
                            ws.SetValue(excelRow, 21, dsFact.Tables(2).Rows(a)("metodoPago").ToString())
                            ws.SetValue(excelRow, 22, dsFact.Tables(2).Rows(a)("UsoCFDI").ToString())

                            ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                            ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                            If (dsFact.Tables(2).Rows(a)("formaPago").ToString() = "Efectivo") Then
                                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
                            End If

                            excelRow += 1
                            'se resetea porque son por RFC


                            subtotalAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
                            iva8All = Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
                            iva16All = Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
                            totTraslAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
                            retISRAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
                            retIVAAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
                            totReteAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
                            totDescAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
                            totalAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

                        End If

                        If a = dsFact.Tables(2).Rows.Count - 1 Then
                            ws.SetValue(excelRow, 1, "TOTAL " + rowRFC)
                            ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                            ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                            ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                            ws.SetValue(excelRow, 7, subtotalAll)
                            ws.SetValue(excelRow, 8, iva8All)
                            ws.SetValue(excelRow, 9, iva16All)
                            ws.SetValue(excelRow, 10, totTraslAll)
                            ws.SetValue(excelRow, 11, retISRAll)
                            ws.SetValue(excelRow, 12, retIVAAll)
                            ws.SetValue(excelRow, 13, totReteAll)
                            ws.SetValue(excelRow, 14, totDescAll)
                            ws.SetValue(excelRow, 15, totalAll)

                            ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                            ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                            excelRow += 1
                        End If

                        tempRFC = rowRFC

                    Next

                    excelRow += 1
                    ws.SetValue(excelRow, 1, "TOTAL GASTOS NORMALES")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    ws.SetValue(excelRow, 7, subtotalAllgastos)
                    ws.SetValue(excelRow, 8, iva8Allgastos)
                    ws.SetValue(excelRow, 9, iva16Allgastos)
                    ws.SetValue(excelRow, 10, totTraslAllgastos)
                    ws.SetValue(excelRow, 11, retISRAllgastos)
                    ws.SetValue(excelRow, 12, retIVAAllgastos)
                    ws.SetValue(excelRow, 13, totReteAllgastos)
                    ws.SetValue(excelRow, 14, totDescAllgastos)
                    ws.SetValue(excelRow, 15, totalAllgastos)

                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                    excelRow += 2

                End If

                If dsFact.Tables(3).Rows.Count > 0 Then
                    ws.SetValue(excelRow, 1, "GASTOS - NOMINA")
                    ws.Cells(excelRow, 1, excelRow, 22).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerGris)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

                    excelRow += 1

                    subtotalAll = 0
                    iva8All = 0
                    iva16All = 0
                    totTraslAll = 0
                    retISRAll = 0
                    retIVAAll = 0
                    totReteAll = 0
                    totDescAll = 0
                    totalAll = 0

                    For a = 0 To dsFact.Tables(3).Rows.Count - 1
                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(3).Rows(a)("fechaEmision").ToString()))
                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
                        ws.SetValue(excelRow, 2, dsFact.Tables(3).Rows(a)("uuid").ToString())
                        ws.SetValue(excelRow, 3, dsFact.Tables(3).Rows(a)("rfcEmisor").ToString())
                        ws.SetValue(excelRow, 4, dsFact.Tables(3).Rows(a)("RegimenFiscal").ToString())
                        ws.SetValue(excelRow, 5, dsFact.Tables(3).Rows(a)("rfcReceptor").ToString())
                        ws.SetValue(excelRow, 6, dsFact.Tables(3).Rows(a)("RegimenFiscalReceptor").ToString())
                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(3).Rows(a)("subtotal").ToString()))
                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva8").ToString()))
                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva16").ToString()))
                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosTrasladados").ToString()))
                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(3).Rows(a)("retISR").ToString()))
                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(3).Rows(a)("retIVA").ToString()))
                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosRetenidos").ToString()))
                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(3).Rows(a)("descuento").ToString()))
                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(3).Rows(a)("total").ToString()))
                        ws.SetValue(excelRow, 16, dsFact.Tables(3).Rows(a)("Moneda").ToString())
                        ws.SetValue(excelRow, 18, dsFact.Tables(3).Rows(a)("clasificacion").ToString())
                        ws.SetValue(excelRow, 19, dsFact.Tables(3).Rows(a)("TipodeComprobante").ToString())
                        ws.SetValue(excelRow, 20, dsFact.Tables(3).Rows(a)("formaPago").ToString())
                        ws.SetValue(excelRow, 21, dsFact.Tables(3).Rows(a)("metodoPago").ToString())
                        ws.SetValue(excelRow, 22, dsFact.Tables(3).Rows(a)("UsoCFDI").ToString())

                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"

                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                        If (dsFact.Tables(3).Rows(a)("formaPago").ToString() = "Efectivo") Then
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
                        End If

                        excelRow += 1

                        subtotalAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("subtotal").ToString())
                        iva8All += Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva8").ToString())
                        iva16All += Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva16").ToString())
                        totTraslAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosTrasladados").ToString())
                        retISRAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("retISR").ToString())
                        retIVAAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("retIVA").ToString())
                        totReteAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosRetenidos").ToString())
                        totDescAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("descuento").ToString())
                        totalAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("total").ToString())
                    Next

                    ws.SetValue(excelRow, 1, "TOTAL GASTOS NOMINA")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    ws.SetValue(excelRow, 7, subtotalAll)
                    ws.SetValue(excelRow, 8, iva8All)
                    ws.SetValue(excelRow, 9, iva16All)
                    ws.SetValue(excelRow, 10, totTraslAll)
                    ws.SetValue(excelRow, 11, retISRAll)
                    ws.SetValue(excelRow, 12, retIVAAll)
                    ws.SetValue(excelRow, 13, totReteAll)
                    ws.SetValue(excelRow, 14, totDescAll)
                    ws.SetValue(excelRow, 15, totalAll)

                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                    excelRow += 2

                    subtotalAllgastos += subtotalAll
                    iva8Allgastos += iva8All
                    iva16Allgastos += iva16All
                    totTraslAllgastos += totTraslAll
                    retISRAllgastos += retISRAll
                    retIVAAllgastos += retIVAAll
                    totReteAllgastos += totReteAll
                    totDescAllgastos += totDescAll
                    totalAllgastos += totalAll

                End If

                If dsFact.Tables(2).Rows.Count > 0 Or dsFact.Tables(3).Rows.Count > 0 Then
                    'excelRow += 1
                    ws.SetValue(excelRow, 1, "TOTAL TODOS LOS GASTOS")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    ws.SetValue(excelRow, 7, subtotalAllgastos)
                    ws.SetValue(excelRow, 8, iva8Allgastos)
                    ws.SetValue(excelRow, 9, iva16Allgastos)
                    ws.SetValue(excelRow, 10, totTraslAllgastos)
                    ws.SetValue(excelRow, 11, retISRAllgastos)
                    ws.SetValue(excelRow, 12, retIVAAllgastos)
                    ws.SetValue(excelRow, 13, totReteAllgastos)
                    ws.SetValue(excelRow, 14, totDescAllgastos)
                    ws.SetValue(excelRow, 15, totalAllgastos)

                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesGris)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                    excelRow += 2

                    dtAnual.Rows.Add(myWorkSheets(i), iva8Allgastos, iva16Allgastos, totTraslAllgastos, retISRAllgastos, retIVAAllgastos, totReteAllgastos, subtotalAllgastos, totalAllgastos, "GASTOS", totDescAllgastos)

                End If
                dsFact.Tables.Remove("Table1")
                dsFact.Tables.Remove("Table2")
                dsFact.Tables.Remove("Table3")
                dsFact.Tables.Remove("Table4")

            Next
        Catch ex As Exception
            Debug.WriteLine(ex)
        End Try

        Dim wst As ExcelWorksheet = excel.Workbook.Worksheets.Add("TOTAL")
        excelRow = 1
        wst.SetValue(excelRow, 1, myCliente + " | " + Year(myTable.Rows(0)("fechaEmision")).ToString())
        excelRow += 1

        Dim subtotalIngresos As Decimal = 0
        Dim iva8Ingresos As Decimal = 0
        Dim iva16Ingresos As Decimal = 0
        Dim totTraslIngresos As Decimal = 0
        Dim retISRIngresos As Decimal = 0
        Dim retIVAIngresos As Decimal = 0
        Dim totReteIngresos As Decimal = 0
        Dim totDescIngresos As Decimal = 0
        Dim totalIngresos As Decimal = 0

        Dim subtotalGastos As Decimal = 0
        Dim iva8Gastos As Decimal = 0
        Dim iva16Gastos As Decimal = 0
        Dim totTraslGastos As Decimal = 0
        Dim retISRGastos As Decimal = 0
        Dim retIVAGastos As Decimal = 0
        Dim totReteGastos As Decimal = 0
        Dim totDescGastos As Decimal = 0
        Dim totalGastos As Decimal = 0

        wst.SetValue(excelRow, 1, "Mes")
        wst.SetValue(excelRow, 2, "Clasificacion")
        wst.SetValue(excelRow, 3, "SubTotal")
        wst.SetValue(excelRow, 4, "IVA 8%")
        wst.SetValue(excelRow, 5, "IVA 16%")
        wst.SetValue(excelRow, 6, "Total Trasladados")
        wst.SetValue(excelRow, 7, "Retencion ISR")
        wst.SetValue(excelRow, 8, "Retencion IVA")
        wst.SetValue(excelRow, 9, "Total Retenidos")
        wst.SetValue(excelRow, 10, "Descuento")
        wst.SetValue(excelRow, 11, "Total")

        wst.Columns(1, 11).Width = 16

        wst.Cells("A1:K1").Merge = True
        wst.Cells("A1:K1").Style.Font.Size = 12
        wst.Cells("A1:K2").Style.Font.Bold = True
        wst.Cells("A1:K1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
        wst.Cells("A2:K2").Style.WrapText = True
        wst.Cells("A2:K2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
        'wts.Cells("A2:U2").Style.VerticalAlignment = ExcelVerticalAlignment.Center
        wst.Cells("A2:K2").Style.Border.Top.Style = ExcelBorderStyle.Thin
        wst.Cells("A2:K2").Style.Border.Left.Style = ExcelBorderStyle.Thin
        wst.Cells("A2:K2").Style.Border.Right.Style = ExcelBorderStyle.Thin
        wst.Cells("A2:K2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin
        excelRow += 1
        For n = 0 To dtAnual.Rows.Count - 1
            wst.SetValue(excelRow, 1, dtAnual.Rows(n)("mesNombreEmision").ToString())
            wst.SetValue(excelRow, 2, dtAnual.Rows(n)("clasificacion").ToString())
            wst.SetValue(excelRow, 3, Convert.ToDouble(dtAnual.Rows(n)("subtotal").ToString()))
            wst.SetValue(excelRow, 4, Convert.ToDouble(dtAnual.Rows(n)("iva8").ToString()))
            wst.SetValue(excelRow, 5, Convert.ToDouble(dtAnual.Rows(n)("iva16").ToString()))
            wst.SetValue(excelRow, 6, Convert.ToDouble(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString()))
            wst.SetValue(excelRow, 7, Convert.ToDouble(dtAnual.Rows(n)("retISR").ToString()))
            wst.SetValue(excelRow, 8, Convert.ToDouble(dtAnual.Rows(n)("retIVA").ToString()))
            wst.SetValue(excelRow, 9, Convert.ToDouble(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString()))
            wst.SetValue(excelRow, 10, Convert.ToDouble(dtAnual.Rows(n)("descuento").ToString()))
            wst.SetValue(excelRow, 11, Convert.ToDouble(dtAnual.Rows(n)("total").ToString()))

            wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"

            wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
            wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
            wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
            wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

            If dtAnual.Rows(n)("clasificacion").ToString() = "INGRESOS" Then
                subtotalIngresos += Convert.ToDecimal(dtAnual.Rows(n)("subtotal").ToString())
                iva8Ingresos += Convert.ToDecimal(dtAnual.Rows(n)("iva8").ToString())
                iva16Ingresos += Convert.ToDecimal(dtAnual.Rows(n)("iva16").ToString())
                totTraslIngresos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString())
                retISRIngresos += Convert.ToDecimal(dtAnual.Rows(n)("retISR").ToString())
                retIVAIngresos += Convert.ToDecimal(dtAnual.Rows(n)("retIVA").ToString())
                totReteIngresos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString())
                totDescIngresos += Convert.ToDecimal(dtAnual.Rows(n)("descuento").ToString())
                totalIngresos += Convert.ToDecimal(dtAnual.Rows(n)("total").ToString())

                wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
                wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

            ElseIf dtAnual.Rows(n)("clasificacion").ToString() = "GASTOS" Then
                subtotalGastos += Convert.ToDecimal(dtAnual.Rows(n)("subtotal").ToString())
                iva8Gastos += Convert.ToDecimal(dtAnual.Rows(n)("iva8").ToString())
                iva16Gastos += Convert.ToDecimal(dtAnual.Rows(n)("iva16").ToString())
                totTraslGastos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString())
                retISRGastos += Convert.ToDecimal(dtAnual.Rows(n)("retISR").ToString())
                retIVAGastos += Convert.ToDecimal(dtAnual.Rows(n)("retIVA").ToString())
                totReteGastos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString())
                totDescGastos += Convert.ToDecimal(dtAnual.Rows(n)("descuento").ToString())
                totalGastos += Convert.ToDecimal(dtAnual.Rows(n)("total").ToString())

                wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
                wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(subTotalGris)

            End If

            excelRow += 1

        Next

        excelRow += 1
        wst.SetValue(excelRow, 1, "TOTAL INGRESOS")
        wst.SetValue(excelRow, 3, subtotalIngresos)
        wst.SetValue(excelRow, 4, iva8Ingresos)
        wst.SetValue(excelRow, 5, iva16Ingresos)
        wst.SetValue(excelRow, 6, totTraslIngresos)
        wst.SetValue(excelRow, 7, retISRIngresos)
        wst.SetValue(excelRow, 8, retIVAIngresos)
        wst.SetValue(excelRow, 9, totReteIngresos)
        wst.SetValue(excelRow, 10, totDescIngresos)
        wst.SetValue(excelRow, 11, totalIngresos)

        wst.Cells(excelRow, 1, excelRow, 2).Merge = True
        wst.Cells(excelRow, 1, excelRow, 2).Style.Font.Bold = True
        wst.Cells(excelRow, 1, excelRow, 2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

        wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"
        wst.Cells(excelRow, 3, excelRow, 11).Style.Font.Bold = True
        wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
        wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(totalesAzul)
        wst.Cells(excelRow, 1, excelRow, 11).Style.Font.Color.SetColor(letrasBlancas)

        excelRow += 1
        wst.SetValue(excelRow, 1, "TOTAL GASTOS")
        wst.SetValue(excelRow, 3, subtotalGastos)
        wst.SetValue(excelRow, 4, iva8Gastos)
        wst.SetValue(excelRow, 5, iva16Gastos)
        wst.SetValue(excelRow, 6, totTraslGastos)
        wst.SetValue(excelRow, 7, retISRGastos)
        wst.SetValue(excelRow, 8, retIVAGastos)
        wst.SetValue(excelRow, 9, totReteGastos)
        wst.SetValue(excelRow, 10, totDescGastos)
        wst.SetValue(excelRow, 11, totalGastos)

        wst.Cells(excelRow, 1, excelRow, 2).Merge = True
        wst.Cells(excelRow, 1, excelRow, 2).Style.Font.Bold = True
        wst.Cells(excelRow, 1, excelRow, 2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

        wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"
        wst.Cells(excelRow, 3, excelRow, 11).Style.Font.Bold = True
        wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
        wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(totalesGris)
        wst.Cells(excelRow, 1, excelRow, 11).Style.Font.Color.SetColor(letrasBlancas)

        Dim wsr As ExcelWorksheet = excel.Workbook.Worksheets.Add("RETENCIONES")
        excelRow = 1
        wsr.SetValue(excelRow, 1, myCliente + " | " + Year(myTable.Rows(0)("fechaEmision")).ToString())
        wsr.Cells("A1:N1").Merge = True
        wsr.Cells("A1:N1").Style.Font.Size = 12
        wsr.Cells("A1:N1").Style.Font.Bold = True
        wsr.Cells("A1:N1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
        wsr.Columns(1, 14).Width = 16
        excelRow += 1
        wsr.SetValue(excelRow, 1, "RFC")
        wsr.SetValue(excelRow, 2, "Regimen Emisor")
        wsr.SetValue(excelRow, 3, "Regimen Receptor")
        wsr.SetValue(excelRow, 4, "Clasificacion")
        wsr.SetValue(excelRow, 5, "SubTotal")
        wsr.SetValue(excelRow, 6, "IVA 8%")
        wsr.SetValue(excelRow, 7, "IVA 16%")
        wsr.SetValue(excelRow, 8, "Total Trasladados")
        wsr.SetValue(excelRow, 9, "RetencionISR")
        wsr.SetValue(excelRow, 10, "RetencionIVA")
        wsr.SetValue(excelRow, 11, "RetencionTotal")
        wsr.SetValue(excelRow, 12, "Descuento")
        wsr.SetValue(excelRow, 13, "Total")
        wsr.SetValue(excelRow, 14, "Mes")
        wsr.Cells(excelRow, 1, excelRow, 14).Style.Font.Bold = True
        wsr.Cells(excelRow, 1, excelRow, 14).Style.WrapText = True
        wsr.Cells(excelRow, 1, excelRow, 14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
        wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Top.Style = ExcelBorderStyle.Thin
        wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Left.Style = ExcelBorderStyle.Thin
        wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Right.Style = ExcelBorderStyle.Thin
        wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
        For Each row As DataRow In datasetAnualRetenciones.Tables(0).Rows
            excelRow += 1
            wsr.SetValue(excelRow, 1, row("anualRFC"))
            wsr.SetValue(excelRow, 2, row("anualRegimenFiscalEmisor"))
            wsr.SetValue(excelRow, 3, row("anualRegimenFiscalReceptor"))
            wsr.SetValue(excelRow, 4, row("anualClasificacion"))
            wsr.SetValue(excelRow, 5, Convert.ToDouble(row("anualSubtotal")))
            wsr.SetValue(excelRow, 6, Convert.ToDouble(row("anualIVA8")))
            wsr.SetValue(excelRow, 7, Convert.ToDouble(row("anualIVA16")))
            wsr.SetValue(excelRow, 8, Convert.ToDouble(row("anualTrasladosTotal")))
            wsr.SetValue(excelRow, 9, Convert.ToDouble(row("anualRetencionISR")))
            wsr.SetValue(excelRow, 10, Convert.ToDouble(row("anualRetencionIVA")))
            wsr.SetValue(excelRow, 11, Convert.ToDouble(row("anualRetencionTotal")))
            wsr.SetValue(excelRow, 12, Convert.ToDouble(row("anualDescuento")))
            wsr.SetValue(excelRow, 13, Convert.ToDouble(row("anualTotal")))
            wsr.SetValue(excelRow, 14, row("anualMes"))
            wsr.Cells(excelRow, 5, excelRow, 13).Style.Numberformat.Format = "$#,##0.00"
            wsr.Cells(excelRow, 1, excelRow, 14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
            If (row("anualClasificacion") = "INGRESO") Then
                wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.PatternType = ExcelFillStyle.Solid
                wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.BackgroundColor.SetColor(subTotalAzul)
            Else
                wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.PatternType = ExcelFillStyle.Solid
                wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.BackgroundColor.SetColor(subTotalGris)
            End If


        Next


        Dim myBites() = excel.GetAsByteArray()
        Dim base64 As String = Convert.ToBase64String(myBites)

        'Dim Path As String = Server.MapPath("~/includes/" + strFilename.ToString() + ".xlsx")
        'File.WriteAllBytes(Path, myBites)
        Response.Write(base64)

    End Function

    Private Async Function generarComplementos() As Task
        ds = exec.getClientDataByID(id_user)
        Dim myCliente As String = ds.Tables(0).Rows(0)("name").ToString().ToUpper()

        Dim factObject = JValue.Parse(facturasData)
        Dim myTable As DataTable = New DataTable()

        'Debug.WriteLine("Entrando al método de carga de facturas")
        'Debug.WriteLine("Complementos" & factObject.ToString())

        Dim tipocambio As String = "1"

        ' Define columns for myTable
        Dim mesEmision As DataColumn = New DataColumn("mesEmision", GetType(System.Int64))
        Dim mesNombreEmision As DataColumn = New DataColumn("mesNombreEmision")
        Dim uuid As DataColumn = New DataColumn("uuid")
        Dim fechaEmision As DataColumn = New DataColumn("fechaEmision")
        Dim rfcEmisor As DataColumn = New DataColumn("rfcEmisor")
        Dim RegimenFiscal As DataColumn = New DataColumn("RegimenFiscal")
        Dim rfcReceptor As DataColumn = New DataColumn("rfcReceptor")
        Dim RegimenFiscalReceptor As DataColumn = New DataColumn("RegimenFiscalReceptor")
        Dim iva8 As DataColumn = New DataColumn("iva8")
        Dim iva16 As DataColumn = New DataColumn("iva16")
        Dim TotalImpuestosTrasladados As DataColumn = New DataColumn("TotalImpuestosTrasladados")
        Dim retISR As DataColumn = New DataColumn("retISR")
        Dim retIVA As DataColumn = New DataColumn("retIVA")
        Dim TotalImpuestosRetenidos As DataColumn = New DataColumn("TotalImpuestosRetenidos")
        Dim subtotal As DataColumn = New DataColumn("subtotal")
        Dim total As DataColumn = New DataColumn("total")
        Dim Moneda As DataColumn = New DataColumn("Moneda")
        Dim clasificacion As DataColumn = New DataColumn("clasificacion")
        Dim descuento As DataColumn = New DataColumn("descuento")
        Dim TipodeComprobante As DataColumn = New DataColumn("TipodeComprobante")
        Dim formaPago As DataColumn = New DataColumn("formaPago")
        Dim metodoPago As DataColumn = New DataColumn("metodoPago")
        Dim UsoCFDI As DataColumn = New DataColumn("UsoCFDI")

        myTable.Columns.Add(mesEmision)
        myTable.Columns.Add(mesNombreEmision)
        myTable.Columns.Add(uuid)
        myTable.Columns.Add(fechaEmision)
        myTable.Columns.Add(rfcEmisor)
        myTable.Columns.Add(RegimenFiscal)
        myTable.Columns.Add(rfcReceptor)
        myTable.Columns.Add(RegimenFiscalReceptor)
        myTable.Columns.Add(iva8)
        myTable.Columns.Add(iva16)
        myTable.Columns.Add(TotalImpuestosTrasladados)
        myTable.Columns.Add(retISR)
        myTable.Columns.Add(retIVA)
        myTable.Columns.Add(TotalImpuestosRetenidos)
        myTable.Columns.Add(subtotal)
        myTable.Columns.Add(total)
        myTable.Columns.Add(Moneda)
        myTable.Columns.Add(clasificacion)
        myTable.Columns.Add(descuento)
        myTable.Columns.Add(TipodeComprobante)
        myTable.Columns.Add(formaPago)
        myTable.Columns.Add(metodoPago)
        myTable.Columns.Add(UsoCFDI)

        Dim myTableTemp As DataTable = myTable.Clone()
        Dim dsFact As DataSet = New DataSet()

        ' Populate myTable
        For Each factRow In factObject
            Dim mEmi As Integer = Month(Convert.ToDateTime(Convert.ToString(factRow(1))))
            Dim mEmiNombre As String = getMes(Convert.ToInt32(mEmi))
            myTable.Rows.Add(mEmi, mEmiNombre, Convert.ToString(factRow(0)), Convert.ToString(factRow(1)), Convert.ToString(factRow(2)), Convert.ToString(factRow(3)), Convert.ToString(factRow(4)), Convert.ToString(factRow(5)), Convert.ToString(factRow(6)), Convert.ToString(factRow(7)), Convert.ToString(factRow(8)), Convert.ToString(factRow(9)), Convert.ToString(factRow(10)), Convert.ToString(factRow(11)), Convert.ToString(factRow(12)), Convert.ToString(factRow(13)), Convert.ToString(factRow(14)), Convert.ToString(factRow(15)), Convert.ToString(factRow(16)), Convert.ToString(factRow(17)), Convert.ToString(factRow(18)), Convert.ToString(factRow(19)), Convert.ToString(factRow(20)))
        Next

        myTable.DefaultView.Sort = "mesEmision asc, clasificacion desc, TipodeComprobante, rfcEmisor"
        myTable = myTable.DefaultView.ToTable()

        ' Print myTable contents
        Debug.WriteLine("myTable Contents:")
        Debug.WriteLine("Rows: " & myTable.Rows.Count)

        For Each row As DataRow In myTable.Rows
            Debug.WriteLine($"mesEmision: {row("mesEmision")}, mesNombreEmision: {row("mesNombreEmision")}, uuid: {row("uuid")}, fechaEmision: {row("fechaEmision")}, rfcEmisor: {row("rfcEmisor")}, RegimenFiscal: {row("RegimenFiscal")}, rfcReceptor: {row("rfcReceptor")}, RegimenFiscalReceptor: {row("RegimenFiscalReceptor")}, iva8: {row("iva8")}, iva16: {row("iva16")}, TotalImpuestosTrasladados: {row("TotalImpuestosTrasladados")}, retISR: {row("retISR")}, retIVA: {row("retIVA")}, TotalImpuestosRetenidos: {row("TotalImpuestosRetenidos")}, subtotal: {row("subtotal")}, total: {row("total")}, Moneda: {row("Moneda")}, clasificacion: {row("clasificacion")}, descuento: {row("descuento")}, TipodeComprobante: {row("TipodeComprobante")}, formaPago: {row("formaPago")}, metodoPago: {row("metodoPago")}, UsoCFDI: {row("UsoCFDI")}")
        Next

        ' Initialize Excel
        Dim strFilename As String = "cuadros_" + Now.Date.Day.ToString + "-" + Now.Date.Month.ToString + "-" + Now.Date.Year.ToString + "-" + Now.Date.Minute.ToString + "-" + Now.Date.Second.ToString
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial
        Dim excel As New ExcelPackage()

        Debug.WriteLine("Before create worksheet")

        ' Create worksheet list
        Dim wsList As String = ""
        Dim mTemp = ""
        Dim mRow = ""
        For i = 0 To myTable.Rows.Count - 1
            mRow = myTable.Rows(i)("mesNombreEmision").ToString()
            If i = 0 Then
                wsList = mRow + ","
            ElseIf mRow <> mTemp Then
                wsList += mRow + ","
            End If
            mTemp = mRow
        Next
        wsList = wsList.Substring(0, wsList.Length - 1)
        Dim myWorkSheets() As String = Split(wsList, ",")
        Dim totalRows As Integer = myTable.Rows.Count

        ' Define colors
        Dim headerAzul As Color = System.Drawing.ColorTranslator.FromHtml("#2F75B5")
        Dim subTotalAzul As Color = System.Drawing.ColorTranslator.FromHtml("#DDEBF7")
        Dim totalesAzul As Color = System.Drawing.ColorTranslator.FromHtml("#1F4E78")
        Dim headerGris As Color = System.Drawing.ColorTranslator.FromHtml("#7B7B7B")
        Dim subTotalGris As Color = System.Drawing.ColorTranslator.FromHtml("#EDEDED")
        Dim totalesGris As Color = System.Drawing.ColorTranslator.FromHtml("#525252")
        Dim subrayadoAmarillo As Color = System.Drawing.ColorTranslator.FromHtml("#FFFF59")
        Dim letrasBlancas As Color = Color.White

        Try
            For i = 0 To myWorkSheets.Length - 1
                Dim subtotalAll As Decimal = 0
                Dim iva8All As Decimal = 0
                Dim iva16All As Decimal = 0
                Dim totTraslAll As Decimal = 0
                Dim retISRAll As Decimal = 0
                Dim retIVAAll As Decimal = 0
                Dim totReteAll As Decimal = 0
                Dim totDescAll As Decimal = 0
                Dim totalAll As Decimal = 0
                Dim subtotalAllgastos As Decimal = 0
                Dim iva8Allgastos As Decimal = 0
                Dim iva16Allgastos As Decimal = 0
                Dim totTraslAllgastos As Decimal = 0
                Dim retISRAllgastos As Decimal = 0
                Dim retIVAAllgastos As Decimal = 0
                Dim totReteAllgastos As Decimal = 0
                Dim totDescAllgastos As Decimal = 0
                Dim totalAllgastos As Decimal = 0
                Dim tempRFC As String = ""
                Dim rowRFC As String = ""

                Debug.WriteLine("Creating Tables")

                'Dim dtINor As DataTable = myTableTemp.Clone()

                'dsFact.Tables.Add(dtINor) ' tabla complementos

                'For j = 0 To totalRows - 1
                '    If myTable.Rows(j)("mesNombreEmision").ToString() = myWorkSheets(i) Then
                '        'If myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
                '        dsFact.Tables(0).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                '        'End If
                '        'If myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
                '        '    dsFact.Tables(1).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                '        'End If
                '    End If
                'Next

                Dim dtINor As DataTable = myTableTemp.Clone()
                Dim dtINom As DataTable = myTableTemp.Clone()
                Dim dtENor As DataTable = myTableTemp.Clone()
                Dim dtENom As DataTable = myTableTemp.Clone()

                dsFact.Tables.Add(dtINor) ' ingresos-normales
                dsFact.Tables.Add(dtINom) ' ingresos-nomina
                dsFact.Tables.Add(dtENor) ' egresos-normales
                dsFact.Tables.Add(dtENom) ' egresos-nomina

                For j = 0 To totalRows - 1
                    If myTable.Rows(j)("mesNombreEmision").ToString() = myWorkSheets(i) Then
                        Debug.WriteLine("Populate rows")

                        If myTable.Rows(j)("TipodeComprobante").ToString() = "Pago" Then
                            dsFact.Tables(0).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                        End If
                        'If myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
                        '    dsFact.Tables(1).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
                        'End If
                    End If
                Next




                Dim ws As ExcelWorksheet = excel.Workbook.Worksheets.Add(myWorkSheets(i))
                Dim excelRow = 1

                ws.SetValue(excelRow, 1, myCliente + " | " + myWorkSheets(i).ToString() + " " + Year(myTable.Rows(0)("fechaEmision")).ToString())
                ws.Cells("A1:V1").Merge = True
                ws.Cells("A1:V1").Style.Font.Size = 12
                ws.Cells("A1:V1").Style.Font.Bold = True
                ws.Cells("A1:V1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                excelRow += 1

                'ws.SetValue(excelRow, 1, "Fecha")
                'ws.SetValue(excelRow, 2, "Folio")
                'ws.SetValue(excelRow, 3, "Emisor")
                'ws.SetValue(excelRow, 4, "Regimen Emisor")
                'ws.SetValue(excelRow, 5, "Receptor")
                'ws.SetValue(excelRow, 6, "Regimen Receptor")
                'ws.SetValue(excelRow, 7, "Fecha Pago")
                'ws.SetValue(excelRow, 8, "SubTotal")
                'ws.SetValue(excelRow, 9, "IVA 8%")
                'ws.SetValue(excelRow, 10, "IVA 16%")
                'ws.SetValue(excelRow, 11, "Total Trasladados")
                'ws.SetValue(excelRow, 12, "Retencion ISR")
                'ws.SetValue(excelRow, 13, "Retencion IVA")
                'ws.SetValue(excelRow, 14, "Total Retenidos")
                'ws.SetValue(excelRow, 15, "Descuento")
                'ws.SetValue(excelRow, 16, "Total")
                'ws.SetValue(excelRow, 17, "Forma Pago")
                'ws.SetValue(excelRow, 18, "Moneda")
                'ws.SetValue(excelRow, 19, "Tipo de cambio")
                'ws.SetValue(excelRow, 20, "Clasificación")
                'ws.SetValue(excelRow, 19, "Tipo de Comprobante")
                'ws.SetValue(excelRow, 20, "Forma Pago")
                'ws.SetValue(excelRow, 21, "Metodo Pago")
                'ws.SetValue(excelRow, 22, "Uso CFDI")
                ws.SetValue(excelRow, 1, "Fecha")
                ws.SetValue(excelRow, 2, "Folio")
                ws.SetValue(excelRow, 3, "Emisor")
                ws.SetValue(excelRow, 4, "Regimen Emisor")
                ws.SetValue(excelRow, 5, "Receptor")
                ws.SetValue(excelRow, 6, "Regimen Receptor")
                ws.SetValue(excelRow, 7, "SubTotal")
                ws.SetValue(excelRow, 8, "IVA 8%")
                ws.SetValue(excelRow, 9, "IVA 16%")
                ws.SetValue(excelRow, 10, "Total Trasladados")
                ws.SetValue(excelRow, 11, "Retencion ISR")
                ws.SetValue(excelRow, 12, "Retencion IVA")
                ws.SetValue(excelRow, 13, "Total Retenidos")
                ws.SetValue(excelRow, 14, "Descuento")
                ws.SetValue(excelRow, 15, "Total")
                ws.SetValue(excelRow, 16, "Moneda")
                ws.SetValue(excelRow, 17, "Tipo de cambio")
                ws.SetValue(excelRow, 18, "Clasificación")
                ws.SetValue(excelRow, 19, "Tipo de Comprobante")
                ws.SetValue(excelRow, 20, "Forma Pago")
                ws.SetValue(excelRow, 21, "Metodo Pago")
                ws.SetValue(excelRow, 22, "Uso CFDI")
                excelRow += 1

                ws.Row(2).Height = 30
                ws.Column(1).Width = 12
                ws.Column(2).Width = 39
                ws.Column(3).Width = 15
                ws.Column(4).Width = 9
                ws.Column(5).Width = 15
                ws.Column(6).Width = 9
                ws.Column(7).Width = 15
                ws.Column(8).Width = 15
                ws.Column(9).Width = 15
                ws.Column(10).Width = 15
                ws.Column(11).Width = 15
                ws.Column(12).Width = 15
                ws.Column(13).Width = 15
                ws.Column(14).Width = 15
                ws.Column(15).Width = 15
                ws.Column(16).Width = 8
                ws.Column(17).Width = 8
                ws.Column(18).Width = 12
                ws.Column(19).Width = 12
                ws.Column(20).Width = 7
                ws.Column(21).Width = 8
                ws.Column(22).Width = 6

                ws.Cells("A2:V2").Style.Font.Bold = True
                ws.Cells("A2:V2").Style.WrapText = True
                ws.Cells("A2:V2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                ws.Cells("A2:V2").Style.Border.Top.Style = ExcelBorderStyle.Thin
                ws.Cells("A2:V2").Style.Border.Left.Style = ExcelBorderStyle.Thin
                ws.Cells("A2:V2").Style.Border.Right.Style = ExcelBorderStyle.Thin
                ws.Cells("A2:V2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin

                If dsFact.Tables(0).Rows.Count > 0 Then
                    ws.SetValue(excelRow, 1, "INGRESOS")
                    ws.Cells(excelRow, 1, excelRow, 22).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)
                    excelRow += 1

                    'Conversion tipo cambio
                    For a = 0 To dsFact.Tables(0).Rows.Count - 1
                        Select Case dsFact.Tables(0).Rows(a)("Moneda").ToString()
                            Case "MXN"
                                tipocambio = "1"
                            Case "USD"
                                Try
                                    Dim maxRetries As Integer = 8
                                    Dim attempt As Integer = 1
                                    Dim success As Boolean = False
                                    Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString())
                                    Do While attempt < maxRetries AndAlso Not success
                                        Try
                                            Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
                                            Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
                                            Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate
                                            Dim response As String = Await MakeHttpRequest(url)
                                            For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
                                                tipocambio = value
                                                success = True
                                            Next
                                        Catch ex As Exception
                                            attempt += 1
                                            If attempt = maxRetries Then
                                                tipocambio = "1"
                                            End If
                                        End Try
                                    Loop
                                Catch ex As Exception
                                    Debug.WriteLine(ex)
                                End Try
                            Case Else
                                tipocambio = "1"
                        End Select

                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString()))
                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
                        ws.SetValue(excelRow, 2, dsFact.Tables(0).Rows(a)("uuid").ToString())
                        ws.SetValue(excelRow, 3, dsFact.Tables(0).Rows(a)("rfcEmisor").ToString())
                        ws.SetValue(excelRow, 4, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString())
                        rowRFC = dsFact.Tables(0).Rows(a)("rfcReceptor").ToString()
                        ws.SetValue(excelRow, 5, dsFact.Tables(0).Rows(a)("rfcReceptor").ToString())
                        ws.SetValue(excelRow, 6, dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 16, dsFact.Tables(0).Rows(a)("Moneda").ToString())
                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
                        ws.SetValue(excelRow, 18, dsFact.Tables(0).Rows(a)("clasificacion").ToString())
                        ws.SetValue(excelRow, 19, dsFact.Tables(0).Rows(a)("TipodeComprobante").ToString())
                        ws.SetValue(excelRow, 20, dsFact.Tables(0).Rows(a)("formaPago").ToString())
                        ws.SetValue(excelRow, 21, dsFact.Tables(0).Rows(a)("metodoPago").ToString())
                        ws.SetValue(excelRow, 22, dsFact.Tables(0).Rows(a)("UsoCFDI").ToString())

                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                        If dsFact.Tables(0).Rows(a)("formaPago").ToString() = "Efectivo" Then
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
                        End If

                        subtotalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio)
                        iva8All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio)
                        iva16All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio)
                        totTraslAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio)
                        retISRAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio)
                        retIVAAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio)
                        totReteAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio)
                        totDescAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio)
                        totalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio)
                        excelRow += 1
                    Next

                    ws.SetValue(excelRow, 1, "TOTAL INGRESOS NORMALES")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    ws.SetValue(excelRow, 7, subtotalAll)
                    ws.SetValue(excelRow, 8, iva8All)
                    ws.SetValue(excelRow, 9, iva16All)
                    ws.SetValue(excelRow, 10, totTraslAll)
                    ws.SetValue(excelRow, 11, retISRAll)
                    ws.SetValue(excelRow, 12, retIVAAll)
                    ws.SetValue(excelRow, 13, totReteAll)
                    ws.SetValue(excelRow, 14, totDescAll)
                    ws.SetValue(excelRow, 15, totalAll)
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    subtotalAllgastos += subtotalAll
                    iva8Allgastos += iva8All
                    iva16Allgastos += iva16All
                    totTraslAllgastos += totTraslAll
                    retISRAllgastos += retISRAll
                    retIVAAllgastos += retIVAAll
                    totReteAllgastos += totReteAll
                    totDescAllgastos += totDescAll
                    totalAllgastos += totalAll
                    excelRow += 2
                End If


                If dsFact.Tables(0).Rows.Count > 0 Or dsFact.Tables(1).Rows.Count > 0 Then
                    ws.SetValue(excelRow, 1, "TOTAL TODOS LOS INGRESOS")
                    ws.Cells(excelRow, 1, excelRow, 6).Merge = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    ws.SetValue(excelRow, 7, subtotalAllgastos)
                    ws.SetValue(excelRow, 8, iva8Allgastos)
                    ws.SetValue(excelRow, 9, iva16Allgastos)
                    ws.SetValue(excelRow, 10, totTraslAllgastos)
                    ws.SetValue(excelRow, 11, retISRAllgastos)
                    ws.SetValue(excelRow, 12, retIVAAllgastos)
                    ws.SetValue(excelRow, 13, totReteAllgastos)
                    ws.SetValue(excelRow, 14, totDescAllgastos)
                    ws.SetValue(excelRow, 15, totalAllgastos)
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
                    ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesAzul)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    excelRow += 2
                End If



                dsFact.Tables.Clear()
            Next

            ' Output Excel as Base64
            Dim myBites() As Byte = excel.GetAsByteArray()
            Dim base64 As String = Convert.ToBase64String(myBites)
            Response.Write(base64)

        Catch ex As Exception
            Debug.WriteLine(ex)
            Response.Write("Error generating report: " & ex.Message)
        Finally
            excel.Dispose()
        End Try
    End Function

    'Private Async Function generarComplementos() As Task
    '    ds = exec.getClientDataByID(id_user)
    '    Dim myCliente As String = ds.Tables(0).Rows(0)("name").ToString().ToUpper()

    '    Dim myObj = facturasData
    '    Dim dsFacts As DataSet = New DataSet
    '    'dsFacts.Tables.Add(JsonConvert.DeserializeObject(Of DataTable)(myObj))
    '    Dim factObject = JValue.Parse(myObj)

    '    Dim myTable As DataTable = New DataTable()
    '    Dim dtAnual As DataTable = New DataTable()
    '    Dim dtRetenciones As DataTable = New DataTable()

    '    Dim tipocambio As String = "1"

    '    Dim mesEmision As DataColumn = New DataColumn("mesEmision", GetType(System.Int64))
    '    Dim mesNombreEmision As DataColumn = New DataColumn("mesNombreEmision")
    '    Dim uuid As DataColumn = New DataColumn("uuid")
    '    Dim fechaEmision As DataColumn = New DataColumn("fechaEmision")
    '    Dim rfcEmisor As DataColumn = New DataColumn("rfcEmisor")
    '    Dim RegimenFiscal As DataColumn = New DataColumn("RegimenFiscal")
    '    Dim rfcReceptor As DataColumn = New DataColumn("rfcReceptor")
    '    Dim RegimenFiscalReceptor As DataColumn = New DataColumn("RegimenFiscalReceptor")
    '    Dim iva8 As DataColumn = New DataColumn("iva8")
    '    Dim iva16 As DataColumn = New DataColumn("iva16")
    '    Dim TotalImpuestosTrasladados As DataColumn = New DataColumn("TotalImpuestosTrasladados")
    '    Dim retISR As DataColumn = New DataColumn("retISR")
    '    Dim retIVA As DataColumn = New DataColumn("retIVA")
    '    Dim TotalImpuestosRetenidos As DataColumn = New DataColumn("TotalImpuestosRetenidos")
    '    Dim subtotal As DataColumn = New DataColumn("subtotal")
    '    Dim total As DataColumn = New DataColumn("total")
    '    Dim Moneda As DataColumn = New DataColumn("Moneda")
    '    'Dim TipoCambio As DataColumn = New DataColumn("TipoCambio")
    '    Dim clasificacion As DataColumn = New DataColumn("clasificacion")
    '    Dim descuento As DataColumn = New DataColumn("descuento")
    '    Dim TipodeComprobante As DataColumn = New DataColumn("TipodeComprobante")
    '    Dim formaPago As DataColumn = New DataColumn("formaPago")
    '    Dim metodoPago As DataColumn = New DataColumn("metodoPago")
    '    Dim UsoCFDI As DataColumn = New DataColumn("UsoCFDI")

    '    Dim anualRFC As DataColumn = New DataColumn("anualRFC")
    '    Dim anualRetencionISR As DataColumn = New DataColumn("anualRetencionISR")
    '    Dim anualRetencionIVA As DataColumn = New DataColumn("anualRetencionIVA")
    '    Dim anualRetencionTotal As DataColumn = New DataColumn("anualRetencionTotal")
    '    Dim anualClasificacion As DataColumn = New DataColumn("anualClasificacion")
    '    Dim anualMes As DataColumn = New DataColumn("anualMes")
    '    Dim anualSubtotal As DataColumn = New DataColumn("anualSubtotal")
    '    Dim anualIVA8 As DataColumn = New DataColumn("anualIVA8")
    '    Dim anualIVA16 As DataColumn = New DataColumn("anualIVA16")
    '    Dim anualTrasladosTotal As DataColumn = New DataColumn("anualTrasladosTotal")
    '    Dim anualDescuento As DataColumn = New DataColumn("anualDescuento")
    '    Dim anualTotal As DataColumn = New DataColumn("anualTotal")
    '    Dim anualRegimenFiscalEmisor As DataColumn = New DataColumn("anualRegimenFiscalEmisor")
    '    Dim anualRegimenFiscalReceptor As DataColumn = New DataColumn("anualRegimenFiscalReceptor")

    '    dtRetenciones.Columns.Add(anualRFC)
    '    dtRetenciones.Columns.Add(anualClasificacion)
    '    dtRetenciones.Columns.Add(anualRetencionISR)
    '    dtRetenciones.Columns.Add(anualRetencionIVA)
    '    dtRetenciones.Columns.Add(anualRetencionTotal)
    '    dtRetenciones.Columns.Add(anualMes)
    '    dtRetenciones.Columns.Add(anualSubtotal)
    '    dtRetenciones.Columns.Add(anualIVA8)
    '    dtRetenciones.Columns.Add(anualIVA16)
    '    dtRetenciones.Columns.Add(anualTrasladosTotal)
    '    dtRetenciones.Columns.Add(anualDescuento)
    '    dtRetenciones.Columns.Add(anualTotal)
    '    dtRetenciones.Columns.Add(anualRegimenFiscalEmisor)
    '    dtRetenciones.Columns.Add(anualRegimenFiscalReceptor)

    '    myTable.Columns.Add(mesEmision)
    '    myTable.Columns.Add(mesNombreEmision)
    '    myTable.Columns.Add(uuid)
    '    myTable.Columns.Add(fechaEmision)
    '    myTable.Columns.Add(rfcEmisor)
    '    myTable.Columns.Add(RegimenFiscal)
    '    myTable.Columns.Add(rfcReceptor)
    '    myTable.Columns.Add(RegimenFiscalReceptor)
    '    myTable.Columns.Add(iva8)
    '    myTable.Columns.Add(iva16)
    '    myTable.Columns.Add(TotalImpuestosTrasladados)
    '    myTable.Columns.Add(retISR)
    '    myTable.Columns.Add(retIVA)
    '    myTable.Columns.Add(TotalImpuestosRetenidos)
    '    myTable.Columns.Add(subtotal)
    '    myTable.Columns.Add(total)
    '    myTable.Columns.Add(Moneda)
    '    'myTable.Columns.Add(TipoCambio)
    '    myTable.Columns.Add(clasificacion)
    '    myTable.Columns.Add(descuento)
    '    myTable.Columns.Add(TipodeComprobante)
    '    myTable.Columns.Add(formaPago)
    '    myTable.Columns.Add(metodoPago)
    '    myTable.Columns.Add(UsoCFDI)

    '    Dim myTableTemp As DataTable
    '    myTableTemp = myTable.Clone()

    '    dtAnual = myTable.Clone()
    '    dtAnual.Columns.Remove("mesEmision")
    '    dtAnual.Columns.Remove("uuid")
    '    dtAnual.Columns.Remove("fechaEmision")
    '    dtAnual.Columns.Remove("rfcEmisor")
    '    dtAnual.Columns.Remove("RegimenFiscal")
    '    dtAnual.Columns.Remove("rfcReceptor")
    '    dtAnual.Columns.Remove("RegimenFiscalReceptor")
    '    dtAnual.Columns.Remove("Moneda")
    '    dtAnual.Columns.Remove("TipodeComprobante")
    '    dtAnual.Columns.Remove("formaPago")
    '    dtAnual.Columns.Remove("metodoPago")
    '    dtAnual.Columns.Remove("UsoCFDI")

    '    Dim dsFact As DataSet = New DataSet

    '    Dim datasetAnualRetenciones As DataSet = New DataSet

    '    For Each factRow In factObject
    '        Dim mEmi As Integer = Month(Convert.ToDateTime(Convert.ToString(factRow(1))))
    '        Dim mEmiNombre As String = getMes(Convert.ToInt32(mEmi))
    '        myTable.Rows.Add(mEmi, mEmiNombre, Convert.ToString(factRow(0)), Convert.ToString(factRow(1)), Convert.ToString(factRow(2)), Convert.ToString(factRow(3)), Convert.ToString(factRow(4)), Convert.ToString(factRow(5)), Convert.ToString(factRow(6)), Convert.ToString(factRow(7)), Convert.ToString(factRow(8)), Convert.ToString(factRow(9)), Convert.ToString(factRow(10)), Convert.ToString(factRow(11)), Convert.ToString(factRow(12)), Convert.ToString(factRow(13)), Convert.ToString(factRow(14)), Convert.ToString(factRow(15)), Convert.ToString(factRow(16)), Convert.ToString(factRow(17)), Convert.ToString(factRow(18)), Convert.ToString(factRow(19)), Convert.ToString(factRow(20)))
    '    Next

    '    myTable.DefaultView.Sort = "mesEmision asc, clasificacion desc, TipodeComprobante, rfcEmisor"
    '    myTable = myTable.DefaultView.ToTable()

    '    'myTable.DefaultView.Sort = "mesEmision asc"
    '    'myTable = myTable.DefaultView.ToTable()
    '    Dim mTemp = ""
    '    Dim mRow = ""
    '    Dim strFilename As String = "cuadros_" + Now.Date.Day.ToString + "-" + Now.Date.Month.ToString + "-" + Now.Date.Year.ToString + "-" + Now.Date.Minute.ToString + "-" + Now.Date.Second.ToString
    '    ExcelPackage.LicenseContext = LicenseContext.NonCommercial
    '    Dim excel As New ExcelPackage()
    '    'Dim ExcelWorksheets As ExcelWorksheet
    '    'Dim ExcelWorksheets As ExcelWorksheet
    '    Dim ec As Integer = 0
    '    Dim wsList As String = ""

    '    For i = 0 To myTable.Rows.Count - 1
    '        mRow = myTable.Rows(i)("mesNombreEmision").ToString()

    '        If i = 0 Then
    '            wsList = mRow + ","
    '        ElseIf mRow = mTemp Then

    '        Else
    '            wsList += mRow + ","
    '        End If

    '        mTemp = mRow
    '    Next

    '    wsList = wsList.Substring(0, wsList.Length - 1)
    '    Dim totalRows As Integer = myTable.Rows.Count

    '    Dim myWorkSheets() As String
    '    myWorkSheets = Split(wsList, ",")
    '    Dim subtotalAnual As Decimal = 0
    '    Dim iva8Anual As Decimal = 0
    '    Dim iva16Anual As Decimal = 0
    '    Dim totTraslAnual As Decimal = 0
    '    Dim retISRAnual As Decimal = 0
    '    Dim retIVAAnual As Decimal = 0
    '    Dim totReteAnual As Decimal = 0
    '    Dim totDescAnual As Decimal = 0
    '    Dim totalAnual As Decimal = 0
    '    Dim excelRow = 1

    '    Dim headerAzul As Color = System.Drawing.ColorTranslator.FromHtml("#2F75B5")
    '    Dim subTotalAzul As Color = System.Drawing.ColorTranslator.FromHtml("#DDEBF7")
    '    Dim totalesAzul As Color = System.Drawing.ColorTranslator.FromHtml("#1F4E78")

    '    Dim headerGris As Color = System.Drawing.ColorTranslator.FromHtml("#7B7B7B")
    '    Dim subTotalGris As Color = System.Drawing.ColorTranslator.FromHtml("#EDEDED")
    '    Dim totalesGris As Color = System.Drawing.ColorTranslator.FromHtml("#525252")

    '    Dim subrayadoAmarillo As Color = System.Drawing.ColorTranslator.FromHtml("#FFFF59")

    '    Dim letrasBlancas As Color = Color.White

    '    datasetAnualRetenciones.Tables.Add(dtRetenciones) 'retenciones
    '    Try
    '        For i = 0 To myWorkSheets.Length - 1
    '            Dim subtotalAll As Decimal = 0
    '            Dim iva8All As Decimal = 0
    '            Dim iva16All As Decimal = 0
    '            Dim totTraslAll As Decimal = 0
    '            Dim retISRAll As Decimal = 0
    '            Dim retIVAAll As Decimal = 0
    '            Dim totReteAll As Decimal = 0
    '            Dim totDescAll As Decimal = 0
    '            Dim totalAll As Decimal = 0

    '            Dim subtotalAllgastos As Decimal = 0
    '            Dim iva8Allgastos As Decimal = 0
    '            Dim iva16Allgastos As Decimal = 0
    '            Dim totTraslAllgastos As Decimal = 0
    '            Dim retISRAllgastos As Decimal = 0
    '            Dim retIVAAllgastos As Decimal = 0
    '            Dim totReteAllgastos As Decimal = 0
    '            Dim totDescAllgastos As Decimal = 0
    '            Dim totalAllgastos As Decimal = 0

    '            Dim tempRFC As String = ""
    '            Dim rowRFC As String = ""

    '            Dim dtINor As DataTable = myTableTemp.Clone()
    '            Dim dtINom As DataTable = myTableTemp.Clone()
    '            Dim dtENor As DataTable = myTableTemp.Clone()
    '            Dim dtENom As DataTable = myTableTemp.Clone()


    '            dsFact.Tables.Add(dtINor) 'ingresos-normales
    '            dsFact.Tables.Add(dtINom) 'ingresos-nomina
    '            dsFact.Tables.Add(dtENor) 'egresos-normales
    '            dsFact.Tables.Add(dtENom) 'egresos-nomina


    '            For j = 0 To totalRows - 1
    '                If myTable.Rows(j)("mesNombreEmision").ToString() = myWorkSheets(i) Then
    '                    If myTable.Rows(j)("clasificacion").ToString() = "Ingreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
    '                        dsFact.Tables(0).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If

    '                    If myTable.Rows(j)("clasificacion").ToString() = "Ingreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
    '                        dsFact.Tables(1).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If

    '                    If myTable.Rows(j)("clasificacion").ToString() = "Egreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Ingreso" Then
    '                        dsFact.Tables(2).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If

    '                    If myTable.Rows(j)("clasificacion").ToString() = "Egreso" And myTable.Rows(j)("TipodeComprobante").ToString() = "Nomina" Then
    '                        dsFact.Tables(3).Rows.Add(myTable.Rows(j)("mesEmision").ToString(), myTable.Rows(j)("mesNombreEmision").ToString(), myTable.Rows(j)("uuid").ToString(), myTable.Rows(j)("fechaEmision").ToString(), myTable.Rows(j)("rfcEmisor").ToString(), myTable.Rows(j)("RegimenFiscal").ToString(), myTable.Rows(j)("rfcReceptor").ToString(), myTable.Rows(j)("RegimenFiscalReceptor").ToString(), myTable.Rows(j)("iva8").ToString(), myTable.Rows(j)("iva16").ToString(), myTable.Rows(j)("TotalImpuestosTrasladados").ToString(), myTable.Rows(j)("retISR").ToString(), myTable.Rows(j)("retIVA").ToString(), myTable.Rows(j)("TotalImpuestosRetenidos").ToString(), myTable.Rows(j)("subtotal").ToString(), myTable.Rows(j)("total").ToString(), myTable.Rows(j)("Moneda").ToString(), myTable.Rows(j)("clasificacion").ToString(), myTable.Rows(j)("descuento").ToString(), myTable.Rows(j)("TipodeComprobante").ToString(), getFormaDePago(myTable.Rows(j)("formaPago").ToString()), myTable.Rows(j)("metodoPago").ToString(), myTable.Rows(j)("UsoCFDI").ToString())
    '                    End If
    '                End If
    '            Next

    '            Dim ws As ExcelWorksheet = excel.Workbook.Worksheets.Add(myWorkSheets(i))
    '            excelRow = 1

    '            ws.SetValue(excelRow, 1, myCliente + " | " + myWorkSheets(i).ToString() + " " + Year(myTable.Rows(0)("fechaEmision")).ToString())
    '            excelRow += 1

    '            ws.SetValue(excelRow, 1, "Fecha")
    '            ws.SetValue(excelRow, 2, "Folio")
    '            ws.SetValue(excelRow, 3, "Emisor")
    '            ws.SetValue(excelRow, 4, "Regimen Emisor")
    '            ws.SetValue(excelRow, 5, "Receptor")
    '            ws.SetValue(excelRow, 6, "Regimen Receptor")
    '            ws.SetValue(excelRow, 7, "SubTotal")
    '            ws.SetValue(excelRow, 8, "IVA 8%")
    '            ws.SetValue(excelRow, 9, "IVA 16%")
    '            ws.SetValue(excelRow, 10, "Total Trasladados")
    '            ws.SetValue(excelRow, 11, "Retencion ISR")
    '            ws.SetValue(excelRow, 12, "Retencion IVA")
    '            ws.SetValue(excelRow, 13, "Total Retenidos")
    '            ws.SetValue(excelRow, 14, "Descuento")
    '            ws.SetValue(excelRow, 15, "Total")
    '            ws.SetValue(excelRow, 16, "Moneda")
    '            ws.SetValue(excelRow, 17, "Tipo de cambio")
    '            ws.SetValue(excelRow, 18, "Clasificación")
    '            ws.SetValue(excelRow, 19, "Tipo de Comprobante")
    '            ws.SetValue(excelRow, 20, "Forma Pago")
    '            ws.SetValue(excelRow, 21, "Metodo Pago")
    '            ws.SetValue(excelRow, 22, "Uso CFDI")
    '            excelRow += 1

    '            ws.Row(2).Height = 30
    '            'ws.Cells("A2:U2").AutoFitColumns()
    '            ws.Column(1).Width = 12
    '            ws.Column(2).Width = 39
    '            ws.Column(3).Width = 15
    '            ws.Column(4).Width = 9
    '            ws.Column(5).Width = 15
    '            ws.Column(6).Width = 9
    '            ws.Column(7).Width = 15
    '            ws.Column(8).Width = 15
    '            ws.Column(9).Width = 15
    '            ws.Column(10).Width = 15
    '            ws.Column(11).Width = 15
    '            ws.Column(12).Width = 15
    '            ws.Column(13).Width = 15
    '            ws.Column(14).Width = 15
    '            ws.Column(15).Width = 15
    '            ws.Column(16).Width = 8
    '            ws.Column(17).Width = 8
    '            ws.Column(18).Width = 12
    '            ws.Column(19).Width = 12
    '            ws.Column(20).Width = 7
    '            ws.Column(21).Width = 8
    '            ws.Column(22).Width = 6
    '            ws.Column(23).Width = 6

    '            ws.Cells("A1:V1").Merge = True
    '            ws.Cells("A1:V1").Style.Font.Size = 12
    '            ws.Cells("A1:V2").Style.Font.Bold = True
    '            ws.Cells("A1:V1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '            ws.Cells("A2:V2").Style.WrapText = True
    '            ws.Cells("A2:V2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '            'ws.Cells("A2:U2").Style.VerticalAlignment = ExcelVerticalAlignment.Center
    '            ws.Cells("A2:V2").Style.Border.Top.Style = ExcelBorderStyle.Thin
    '            ws.Cells("A2:V2").Style.Border.Left.Style = ExcelBorderStyle.Thin
    '            ws.Cells("A2:V2").Style.Border.Right.Style = ExcelBorderStyle.Thin
    '            ws.Cells("A2:V2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '            If dsFact.Tables(0).Rows.Count > 0 Then

    '                ws.SetValue(excelRow, 1, "INGRESOS")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)
    '                Dim sumAnualRetISR As Decimal = 0
    '                Dim sumAnualRetIVA As Decimal = 0
    '                Dim sumAnualRetTotal As Decimal = 0
    '                Dim sumAnualSubtotal As Decimal = 0
    '                Dim sumAnualIVA8 As Decimal = 0
    '                Dim sumAnualIVA16 As Decimal = 0
    '                Dim sumAnualTrasladosTotal As Decimal = 0
    '                Dim sumAnualDescuento As Decimal = 0
    '                Dim sumAnualTotal As Decimal = 0
    '                excelRow += 1
    '                For a = 0 To dsFact.Tables(0).Rows.Count - 1
    '                    Select Case dsFact.Tables(0).Rows(a)("Moneda").ToString()
    '                        Case "MXN"
    '                            tipocambio = "1"

    '                        Case "USD"
    '                            Try
    '                                Dim maxRetries As Integer = 8
    '                                Dim attempt As Integer = 1
    '                                Dim success As Boolean = False
    '                                Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString())

    '                                Do While attempt < maxRetries AndAlso Not success
    '                                    Try
    '                                        ' Subtract days based on attempt count
    '                                        Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
    '                                        Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
    '                                        Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

    '                                        Dim response As String = Await MakeHttpRequest(url)

    '                                        For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
    '                                            tipocambio = value
    '                                            success = True ' Set success to True if we get a value
    '                                        Next

    '                                    Catch ex As Exception
    '                                        attempt += 1
    '                                        If attempt = maxRetries Then
    '                                            tipocambio = "1"
    '                                        End If
    '                                    End Try
    '                                Loop
    '                            Catch ex As Exception
    '                                Debug.WriteLine(ex)
    '                            End Try
    '                        Case Else
    '                            tipocambio = "1"
    '                    End Select

    '                    ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(0).Rows(a)("fechaEmision").ToString()))
    '                    ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                    ws.SetValue(excelRow, 2, dsFact.Tables(0).Rows(a)("uuid").ToString())
    '                    ws.SetValue(excelRow, 3, dsFact.Tables(0).Rows(a)("rfcEmisor").ToString())
    '                    ws.SetValue(excelRow, 4, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString())
    '                    rowRFC = dsFact.Tables(0).Rows(a)("rfcReceptor").ToString()
    '                    ws.SetValue(excelRow, 5, dsFact.Tables(0).Rows(a)("rfcReceptor").ToString())
    '                    ws.SetValue(excelRow, 6, dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                    ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 16, dsFact.Tables(0).Rows(a)("Moneda").ToString())
    '                    ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 18, dsFact.Tables(0).Rows(a)("clasificacion").ToString())
    '                    ws.SetValue(excelRow, 19, dsFact.Tables(0).Rows(a)("TipodeComprobante").ToString())
    '                    ws.SetValue(excelRow, 20, dsFact.Tables(0).Rows(a)("formaPago").ToString())
    '                    ws.SetValue(excelRow, 21, dsFact.Tables(0).Rows(a)("metodoPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(0).Rows(a)("UsoCFDI").ToString())

    '                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                    ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
    '                    'ws.Cells(excelRow, 1).Style.Border.BorderAround(ExcelBorderStyle.Thick)
    '                    If (dsFact.Tables(0).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                    End If
    '                    sumAnualRetISR = Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualRetIVA = Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualSubtotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualIVA8 = Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualIVA16 = Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualTrasladosTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualDescuento = Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))
    '                    sumAnualRetTotal = Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                    If (sumAnualRetTotal <> 0) Then
    '                        datasetAnualRetenciones.Tables(0).Rows.Add(rowRFC, "INGRESO", sumAnualRetISR, sumAnualRetIVA, sumAnualRetTotal, getMes(i + 1), sumAnualSubtotal, sumAnualIVA8, sumAnualIVA16, sumAnualTrasladosTotal, sumAnualDescuento, sumAnualTotal, dsFact.Tables(0).Rows(a)("RegimenFiscal").ToString(), dsFact.Tables(0).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    End If
    '                    excelRow += 1
    '                    subtotalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                    iva8All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                    iva16All += Convert.ToDouble(dsFact.Tables(0).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                    totTraslAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                    retISRAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                    retIVAAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                    totReteAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                    totDescAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                    totalAll += Convert.ToDouble(dsFact.Tables(0).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                Next

    '                ws.SetValue(excelRow, 1, "TOTAL INGRESOS NORMALES")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAll)
    '                ws.SetValue(excelRow, 8, iva8All)
    '                ws.SetValue(excelRow, 9, iva16All)
    '                ws.SetValue(excelRow, 10, totTraslAll)
    '                ws.SetValue(excelRow, 11, retISRAll)
    '                ws.SetValue(excelRow, 12, retIVAAll)
    '                ws.SetValue(excelRow, 13, totReteAll)
    '                ws.SetValue(excelRow, 14, totDescAll)
    '                ws.SetValue(excelRow, 15, totalAll)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                subtotalAllgastos += subtotalAll
    '                iva8Allgastos += iva8All
    '                iva16Allgastos += iva16All
    '                totTraslAllgastos += totTraslAll
    '                retISRAllgastos += retISRAll
    '                retIVAAllgastos += retIVAAll
    '                totReteAllgastos += totReteAll
    '                totDescAllgastos += totDescAll
    '                totalAllgastos += totalAll

    '                excelRow += 2
    '            End If
    '            If dsFact.Tables(1).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "INGRESOS - NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerAzul)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                excelRow += 1

    '                subtotalAll = 0
    '                iva8All = 0
    '                iva16All = 0
    '                totTraslAll = 0
    '                retISRAll = 0
    '                retIVAAll = 0
    '                totReteAll = 0
    '                totDescAll = 0
    '                totalAll = 0

    '                For a = 0 To dsFact.Tables(1).Rows.Count - 1


    '                    Select Case dsFact.Tables(1).Rows(a)("Moneda").ToString()
    '                        Case "MXN"
    '                            tipocambio = "1"

    '                        Case "USD"
    '                            Try
    '                                Dim maxRetries As Integer = 8
    '                                Dim attempt As Integer = 1
    '                                Dim success As Boolean = False
    '                                Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(1).Rows(a)("fechaEmision").ToString())

    '                                Do While attempt < maxRetries AndAlso Not success
    '                                    Try
    '                                        ' Subtract days based on attempt count
    '                                        Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
    '                                        Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
    '                                        Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

    '                                        Dim response As String = Await MakeHttpRequest(url)
    '                                        For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
    '                                            tipocambio = value
    '                                            success = True ' Set success to True if we get a value
    '                                        Next

    '                                    Catch ex As Exception
    '                                        attempt += 1
    '                                        If attempt = maxRetries Then
    '                                            tipocambio = "1"
    '                                        End If
    '                                    End Try
    '                                Loop
    '                            Catch ex As Exception
    '                                Debug.WriteLine(ex)
    '                            End Try
    '                        Case Else
    '                            tipocambio = "1"
    '                    End Select

    '                    ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(1).Rows(a)("fechaEmision").ToString()))
    '                    ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                    ws.SetValue(excelRow, 2, dsFact.Tables(1).Rows(a)("uuid").ToString())
    '                    ws.SetValue(excelRow, 3, dsFact.Tables(1).Rows(a)("rfcEmisor").ToString())
    '                    ws.SetValue(excelRow, 4, dsFact.Tables(1).Rows(a)("RegimenFiscal").ToString())
    '                    ws.SetValue(excelRow, 5, dsFact.Tables(1).Rows(a)("rfcReceptor").ToString())
    '                    ws.SetValue(excelRow, 6, dsFact.Tables(1).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                    ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(1).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(1).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(1).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(1).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(1).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 16, dsFact.Tables(1).Rows(a)("Moneda").ToString())
    '                    ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                    ws.SetValue(excelRow, 18, dsFact.Tables(1).Rows(a)("clasificacion").ToString())
    '                    ws.SetValue(excelRow, 19, dsFact.Tables(1).Rows(a)("TipodeComprobante").ToString())
    '                    ws.SetValue(excelRow, 20, dsFact.Tables(1).Rows(a)("formaPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(1).Rows(a)("metodoPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(1).Rows(a)("UsoCFDI").ToString())

    '                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                    ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                    If (dsFact.Tables(1).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                    End If
    '                    excelRow += 1

    '                    subtotalAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                    iva8All += Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                    iva16All += Convert.ToDouble(dsFact.Tables(1).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                    totTraslAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                    retISRAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                    retIVAAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                    totReteAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                    totDescAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                    totalAll += Convert.ToDouble(dsFact.Tables(1).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                Next
    '                ws.SetValue(excelRow, 1, "TOTAL INGRESOS NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAll)
    '                ws.SetValue(excelRow, 8, iva8All)
    '                ws.SetValue(excelRow, 9, iva16All)
    '                ws.SetValue(excelRow, 10, totTraslAll)
    '                ws.SetValue(excelRow, 11, retISRAll)
    '                ws.SetValue(excelRow, 12, retIVAAll)
    '                ws.SetValue(excelRow, 13, totReteAll)
    '                ws.SetValue(excelRow, 14, totDescAll)
    '                ws.SetValue(excelRow, 15, totalAll)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                subtotalAllgastos += subtotalAll
    '                iva8Allgastos += iva8All
    '                iva16Allgastos += iva16All
    '                totTraslAllgastos += totTraslAll
    '                retISRAllgastos += retISRAll
    '                retIVAAllgastos += retIVAAll
    '                totReteAllgastos += totReteAll
    '                totDescAllgastos += totDescAll
    '                totalAllgastos += totalAll

    '            End If
    '            If dsFact.Tables(0).Rows.Count > 0 Or dsFact.Tables(1).Rows.Count > 0 Then
    '                'excelRow += 1
    '                ws.SetValue(excelRow, 1, "TOTAL TODOS LOS INGRESOS")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAllgastos)
    '                ws.SetValue(excelRow, 8, iva8Allgastos)
    '                ws.SetValue(excelRow, 9, iva16Allgastos)
    '                ws.SetValue(excelRow, 10, totTraslAllgastos)
    '                ws.SetValue(excelRow, 11, retISRAllgastos)
    '                ws.SetValue(excelRow, 12, retIVAAllgastos)
    '                ws.SetValue(excelRow, 13, totReteAllgastos)
    '                ws.SetValue(excelRow, 14, totDescAllgastos)
    '                ws.SetValue(excelRow, 15, totalAllgastos)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesAzul)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                dtAnual.Rows.Add(myWorkSheets(i), iva8Allgastos, iva16Allgastos, totTraslAllgastos, retISRAllgastos, retIVAAllgastos, totReteAllgastos, subtotalAllgastos, totalAllgastos, "INGRESOS", totDescAllgastos)

    '            End If

    '            If dsFact.Tables(2).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "GASTOS")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerGris)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                excelRow += 1
    '                rowRFC = ""

    '                subtotalAll = 0
    '                iva8All = 0
    '                iva16All = 0
    '                totTraslAll = 0
    '                retISRAll = 0
    '                retIVAAll = 0
    '                totReteAll = 0
    '                totDescAll = 0
    '                totalAll = 0

    '                subtotalAllgastos = 0
    '                iva8Allgastos = 0
    '                iva16Allgastos = 0
    '                totTraslAllgastos = 0
    '                retISRAllgastos = 0
    '                retIVAAllgastos = 0
    '                totReteAllgastos = 0
    '                totDescAllgastos = 0
    '                totalAllgastos = 0

    '                For a = 0 To dsFact.Tables(2).Rows.Count - 1
    '                    Select Case dsFact.Tables(2).Rows(a)("Moneda").ToString()
    '                        Case "MXN"
    '                            tipocambio = "1"

    '                        Case "USD"
    '                            Try
    '                                Dim maxRetries As Integer = 8
    '                                Dim attempt As Integer = 1
    '                                Dim success As Boolean = False
    '                                Dim dateemi As DateTime = Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString())

    '                                Do While attempt < maxRetries AndAlso Not success
    '                                    Try
    '                                        ' Subtract days based on attempt count
    '                                        Dim firstDate As String = dateemi.AddDays(-attempt).ToString("dd-MM-yyyy")
    '                                        Dim secondDate As String = dateemi.ToString("dd-MM-yyyy")
    '                                        Dim url As String = "https://sidofqa.segob.gob.mx/dof/sidof/indicadores/158/" & firstDate & "/" & secondDate

    '                                        Dim response As String = Await MakeHttpRequest(url)
    '                                        For Each value As String In ReadJsonArrayElements(response, "ListaIndicadores", "valor")
    '                                            tipocambio = value
    '                                            success = True ' Set success to True if we get a value
    '                                        Next

    '                                    Catch ex As Exception
    '                                        attempt += 1
    '                                        If attempt = maxRetries Then
    '                                            tipocambio = "1"
    '                                        End If
    '                                    End Try
    '                                Loop
    '                            Catch ex As Exception
    '                                Debug.WriteLine(ex)
    '                            End Try
    '                        Case Else
    '                            tipocambio = "1"
    '                    End Select
    '                    rowRFC = dsFact.Tables(2).Rows(a)("rfcEmisor").ToString()

    '                    subtotalAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio)
    '                    iva8Allgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio)
    '                    iva16Allgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio)
    '                    totTraslAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio)
    '                    retISRAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio)
    '                    retIVAAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio)
    '                    totReteAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio)
    '                    totDescAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio)
    '                    totalAllgastos += Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio)
    '                    If a = 0 Or rowRFC = tempRFC Then
    '                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString()))
    '                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                        ws.SetValue(excelRow, 2, dsFact.Tables(2).Rows(a)("uuid").ToString())
    '                        ws.SetValue(excelRow, 3, dsFact.Tables(2).Rows(a)("rfcEmisor").ToString())
    '                        ws.SetValue(excelRow, 4, dsFact.Tables(2).Rows(a)("RegimenFiscal").ToString())
    '                        ws.SetValue(excelRow, 5, dsFact.Tables(2).Rows(a)("rfcReceptor").ToString())
    '                        ws.SetValue(excelRow, 6, dsFact.Tables(2).Rows(a)("RegimenFiscalReceptor").ToString())
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 16, dsFact.Tables(2).Rows(a)("Moneda").ToString())
    '                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 18, dsFact.Tables(2).Rows(a)("clasificacion").ToString())
    '                        ws.SetValue(excelRow, 19, dsFact.Tables(2).Rows(a)("TipodeComprobante").ToString())
    '                        ws.SetValue(excelRow, 20, dsFact.Tables(2).Rows(a)("formaPago").ToString())
    '                        ws.SetValue(excelRow, 21, dsFact.Tables(2).Rows(a)("metodoPago").ToString())
    '                        ws.SetValue(excelRow, 22, dsFact.Tables(2).Rows(a)("UsoCFDI").ToString())

    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        If (dsFact.Tables(2).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                        End If

    '                        excelRow += 1

    '                        subtotalAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                        iva8All += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                        iva16All += Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                        totTraslAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                        retISRAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                        retIVAAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                        totReteAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                        totDescAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                        totalAll += Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                    Else
    '                        'primero totales
    '                        ws.SetValue(excelRow, 1, "TOTAL " + tempRFC)
    '                        ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                        ws.SetValue(excelRow, 7, subtotalAll)
    '                        ws.SetValue(excelRow, 8, iva8All)
    '                        ws.SetValue(excelRow, 9, iva16All)
    '                        ws.SetValue(excelRow, 10, totTraslAll)
    '                        ws.SetValue(excelRow, 11, retISRAll)
    '                        ws.SetValue(excelRow, 12, retIVAAll)
    '                        ws.SetValue(excelRow, 13, totReteAll)
    '                        ws.SetValue(excelRow, 14, totDescAll)
    '                        ws.SetValue(excelRow, 15, totalAll)
    '                        Dim RFE As String = dsFact.Tables(2).Rows(a - 1)("RegimenFiscal").ToString()
    '                        Dim RFR As String = dsFact.Tables(2).Rows(a - 1)("RegimenFiscalReceptor").ToString()
    '                        If (totReteAll <> 0) Then
    '                            datasetAnualRetenciones.Tables(0).Rows.Add(tempRFC, "EGRESO", retISRAll, retIVAAll, totReteAll, getMes(i + 1), subtotalAll, iva8All, iva16All, totTraslAll, totDescAll, totalAll, RFE, RFR)
    '                        End If
    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        excelRow += 2
    '                        'luego lienas del nuevo

    '                        ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(2).Rows(a)("fechaEmision").ToString()))
    '                        ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                        ws.SetValue(excelRow, 2, dsFact.Tables(2).Rows(a)("uuid").ToString())
    '                        ws.SetValue(excelRow, 3, dsFact.Tables(2).Rows(a)("rfcEmisor").ToString())
    '                        ws.SetValue(excelRow, 4, dsFact.Tables(2).Rows(a)("RegimenFiscal").ToString())
    '                        ws.SetValue(excelRow, 5, dsFact.Tables(2).Rows(a)("rfcReceptor").ToString())
    '                        ws.SetValue(excelRow, 6, dsFact.Tables(2).Rows(a)("RegimenFiscalReceptor").ToString())
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                        ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString()) * Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 16, dsFact.Tables(2).Rows(a)("Moneda").ToString())
    '                        ws.SetValue(excelRow, 17, Convert.ToDouble(tipocambio))
    '                        ws.SetValue(excelRow, 18, dsFact.Tables(2).Rows(a)("clasificacion").ToString())
    '                        ws.SetValue(excelRow, 19, dsFact.Tables(2).Rows(a)("TipodeComprobante").ToString())
    '                        ws.SetValue(excelRow, 20, dsFact.Tables(2).Rows(a)("formaPago").ToString())
    '                        ws.SetValue(excelRow, 21, dsFact.Tables(2).Rows(a)("metodoPago").ToString())
    '                        ws.SetValue(excelRow, 22, dsFact.Tables(2).Rows(a)("UsoCFDI").ToString())

    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 17, excelRow, 17).Style.Numberformat.Format = "$#,##0.00"

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        If (dsFact.Tables(2).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                            ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                        End If

    '                        excelRow += 1
    '                        'se resetea porque son por RFC


    '                        subtotalAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("subtotal").ToString() * Convert.ToDouble(tipocambio))
    '                        iva8All = Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva8").ToString() * Convert.ToDouble(tipocambio))
    '                        iva16All = Convert.ToDouble(dsFact.Tables(2).Rows(a)("iva16").ToString() * Convert.ToDouble(tipocambio))
    '                        totTraslAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosTrasladados").ToString() * Convert.ToDouble(tipocambio))
    '                        retISRAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("retISR").ToString() * Convert.ToDouble(tipocambio))
    '                        retIVAAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("retIVA").ToString() * Convert.ToDouble(tipocambio))
    '                        totReteAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("TotalImpuestosRetenidos").ToString() * Convert.ToDouble(tipocambio))
    '                        totDescAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("descuento").ToString() * Convert.ToDouble(tipocambio))
    '                        totalAll = Convert.ToDouble(dsFact.Tables(2).Rows(a)("total").ToString() * Convert.ToDouble(tipocambio))

    '                    End If

    '                    If a = dsFact.Tables(2).Rows.Count - 1 Then
    '                        ws.SetValue(excelRow, 1, "TOTAL " + rowRFC)
    '                        ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                        ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
    '                        ws.SetValue(excelRow, 7, subtotalAll)
    '                        ws.SetValue(excelRow, 8, iva8All)
    '                        ws.SetValue(excelRow, 9, iva16All)
    '                        ws.SetValue(excelRow, 10, totTraslAll)
    '                        ws.SetValue(excelRow, 11, retISRAll)
    '                        ws.SetValue(excelRow, 12, retIVAAll)
    '                        ws.SetValue(excelRow, 13, totReteAll)
    '                        ws.SetValue(excelRow, 14, totDescAll)
    '                        ws.SetValue(excelRow, 15, totalAll)

    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                        ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                        excelRow += 1
    '                    End If

    '                    tempRFC = rowRFC

    '                Next

    '                excelRow += 1
    '                ws.SetValue(excelRow, 1, "TOTAL GASTOS NORMALES")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAllgastos)
    '                ws.SetValue(excelRow, 8, iva8Allgastos)
    '                ws.SetValue(excelRow, 9, iva16Allgastos)
    '                ws.SetValue(excelRow, 10, totTraslAllgastos)
    '                ws.SetValue(excelRow, 11, retISRAllgastos)
    '                ws.SetValue(excelRow, 12, retIVAAllgastos)
    '                ws.SetValue(excelRow, 13, totReteAllgastos)
    '                ws.SetValue(excelRow, 14, totDescAllgastos)
    '                ws.SetValue(excelRow, 15, totalAllgastos)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '            End If

    '            If dsFact.Tables(3).Rows.Count > 0 Then
    '                ws.SetValue(excelRow, 1, "GASTOS - NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 22).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(headerGris)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                excelRow += 1

    '                subtotalAll = 0
    '                iva8All = 0
    '                iva16All = 0
    '                totTraslAll = 0
    '                retISRAll = 0
    '                retIVAAll = 0
    '                totReteAll = 0
    '                totDescAll = 0
    '                totalAll = 0

    '                For a = 0 To dsFact.Tables(3).Rows.Count - 1
    '                    ws.SetValue(excelRow, 1, Convert.ToDateTime(dsFact.Tables(3).Rows(a)("fechaEmision").ToString()))
    '                    ws.Cells(excelRow, 1).Style.Numberformat.Format = "dd-mm-yyyy"
    '                    ws.SetValue(excelRow, 2, dsFact.Tables(3).Rows(a)("uuid").ToString())
    '                    ws.SetValue(excelRow, 3, dsFact.Tables(3).Rows(a)("rfcEmisor").ToString())
    '                    ws.SetValue(excelRow, 4, dsFact.Tables(3).Rows(a)("RegimenFiscal").ToString())
    '                    ws.SetValue(excelRow, 5, dsFact.Tables(3).Rows(a)("rfcReceptor").ToString())
    '                    ws.SetValue(excelRow, 6, dsFact.Tables(3).Rows(a)("RegimenFiscalReceptor").ToString())
    '                    ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '                    ws.SetValue(excelRow, 7, Convert.ToDouble(dsFact.Tables(3).Rows(a)("subtotal").ToString()))
    '                    ws.SetValue(excelRow, 8, Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva8").ToString()))
    '                    ws.SetValue(excelRow, 9, Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva16").ToString()))
    '                    ws.SetValue(excelRow, 10, Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosTrasladados").ToString()))
    '                    ws.SetValue(excelRow, 11, Convert.ToDouble(dsFact.Tables(3).Rows(a)("retISR").ToString()))
    '                    ws.SetValue(excelRow, 12, Convert.ToDouble(dsFact.Tables(3).Rows(a)("retIVA").ToString()))
    '                    ws.SetValue(excelRow, 13, Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosRetenidos").ToString()))
    '                    ws.SetValue(excelRow, 14, Convert.ToDouble(dsFact.Tables(3).Rows(a)("descuento").ToString()))
    '                    ws.SetValue(excelRow, 15, Convert.ToDouble(dsFact.Tables(3).Rows(a)("total").ToString()))
    '                    ws.SetValue(excelRow, 16, dsFact.Tables(3).Rows(a)("Moneda").ToString())
    '                    ws.SetValue(excelRow, 18, dsFact.Tables(3).Rows(a)("clasificacion").ToString())
    '                    ws.SetValue(excelRow, 19, dsFact.Tables(3).Rows(a)("TipodeComprobante").ToString())
    '                    ws.SetValue(excelRow, 20, dsFact.Tables(3).Rows(a)("formaPago").ToString())
    '                    ws.SetValue(excelRow, 21, dsFact.Tables(3).Rows(a)("metodoPago").ToString())
    '                    ws.SetValue(excelRow, 22, dsFact.Tables(3).Rows(a)("UsoCFDI").ToString())

    '                    ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"

    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                    ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                    If (dsFact.Tables(3).Rows(a)("formaPago").ToString() = "Efectivo") Then
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                        ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subrayadoAmarillo)
    '                    End If

    '                    excelRow += 1

    '                    subtotalAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("subtotal").ToString())
    '                    iva8All += Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva8").ToString())
    '                    iva16All += Convert.ToDouble(dsFact.Tables(3).Rows(a)("iva16").ToString())
    '                    totTraslAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosTrasladados").ToString())
    '                    retISRAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("retISR").ToString())
    '                    retIVAAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("retIVA").ToString())
    '                    totReteAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("TotalImpuestosRetenidos").ToString())
    '                    totDescAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("descuento").ToString())
    '                    totalAll += Convert.ToDouble(dsFact.Tables(3).Rows(a)("total").ToString())
    '                Next

    '                ws.SetValue(excelRow, 1, "TOTAL GASTOS NOMINA")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAll)
    '                ws.SetValue(excelRow, 8, iva8All)
    '                ws.SetValue(excelRow, 9, iva16All)
    '                ws.SetValue(excelRow, 10, totTraslAll)
    '                ws.SetValue(excelRow, 11, retISRAll)
    '                ws.SetValue(excelRow, 12, retIVAAll)
    '                ws.SetValue(excelRow, 13, totReteAll)
    '                ws.SetValue(excelRow, 14, totDescAll)
    '                ws.SetValue(excelRow, 15, totalAll)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                subtotalAllgastos += subtotalAll
    '                iva8Allgastos += iva8All
    '                iva16Allgastos += iva16All
    '                totTraslAllgastos += totTraslAll
    '                retISRAllgastos += retISRAll
    '                retIVAAllgastos += retIVAAll
    '                totReteAllgastos += totReteAll
    '                totDescAllgastos += totDescAll
    '                totalAllgastos += totalAll

    '            End If

    '            If dsFact.Tables(2).Rows.Count > 0 Or dsFact.Tables(3).Rows.Count > 0 Then
    '                'excelRow += 1
    '                ws.SetValue(excelRow, 1, "TOTAL TODOS LOS GASTOS")
    '                ws.Cells(excelRow, 1, excelRow, 6).Merge = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 6).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '                ws.SetValue(excelRow, 7, subtotalAllgastos)
    '                ws.SetValue(excelRow, 8, iva8Allgastos)
    '                ws.SetValue(excelRow, 9, iva16Allgastos)
    '                ws.SetValue(excelRow, 10, totTraslAllgastos)
    '                ws.SetValue(excelRow, 11, retISRAllgastos)
    '                ws.SetValue(excelRow, 12, retIVAAllgastos)
    '                ws.SetValue(excelRow, 13, totReteAllgastos)
    '                ws.SetValue(excelRow, 14, totDescAllgastos)
    '                ws.SetValue(excelRow, 15, totalAllgastos)

    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Numberformat.Format = "$#,##0.00"
    '                ws.Cells(excelRow, 7, excelRow, 15).Style.Font.Bold = True
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.PatternType = ExcelFillStyle.Solid
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Fill.BackgroundColor.SetColor(totalesGris)
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Font.Color.SetColor(letrasBlancas)

    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '                ws.Cells(excelRow, 1, excelRow, 22).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '                excelRow += 2

    '                dtAnual.Rows.Add(myWorkSheets(i), iva8Allgastos, iva16Allgastos, totTraslAllgastos, retISRAllgastos, retIVAAllgastos, totReteAllgastos, subtotalAllgastos, totalAllgastos, "GASTOS", totDescAllgastos)

    '            End If
    '            dsFact.Tables.Remove("Table1")
    '            dsFact.Tables.Remove("Table2")
    '            dsFact.Tables.Remove("Table3")
    '            dsFact.Tables.Remove("Table4")

    '        Next
    '    Catch ex As Exception
    '        Debug.WriteLine(ex)
    '    End Try

    '    Dim wst As ExcelWorksheet = excel.Workbook.Worksheets.Add("TOTAL")
    '    excelRow = 1
    '    wst.SetValue(excelRow, 1, myCliente + " | " + Year(myTable.Rows(0)("fechaEmision")).ToString())
    '    excelRow += 1

    '    Dim subtotalIngresos As Decimal = 0
    '    Dim iva8Ingresos As Decimal = 0
    '    Dim iva16Ingresos As Decimal = 0
    '    Dim totTraslIngresos As Decimal = 0
    '    Dim retISRIngresos As Decimal = 0
    '    Dim retIVAIngresos As Decimal = 0
    '    Dim totReteIngresos As Decimal = 0
    '    Dim totDescIngresos As Decimal = 0
    '    Dim totalIngresos As Decimal = 0

    '    Dim subtotalGastos As Decimal = 0
    '    Dim iva8Gastos As Decimal = 0
    '    Dim iva16Gastos As Decimal = 0
    '    Dim totTraslGastos As Decimal = 0
    '    Dim retISRGastos As Decimal = 0
    '    Dim retIVAGastos As Decimal = 0
    '    Dim totReteGastos As Decimal = 0
    '    Dim totDescGastos As Decimal = 0
    '    Dim totalGastos As Decimal = 0

    '    wst.SetValue(excelRow, 1, "Mes")
    '    wst.SetValue(excelRow, 2, "Clasificacion")
    '    wst.SetValue(excelRow, 3, "SubTotal")
    '    wst.SetValue(excelRow, 4, "IVA 8%")
    '    wst.SetValue(excelRow, 5, "IVA 16%")
    '    wst.SetValue(excelRow, 6, "Total Trasladados")
    '    wst.SetValue(excelRow, 7, "Retencion ISR")
    '    wst.SetValue(excelRow, 8, "Retencion IVA")
    '    wst.SetValue(excelRow, 9, "Total Retenidos")
    '    wst.SetValue(excelRow, 10, "Descuento")
    '    wst.SetValue(excelRow, 11, "Total")

    '    wst.Columns(1, 11).Width = 16

    '    wst.Cells("A1:K1").Merge = True
    '    wst.Cells("A1:K1").Style.Font.Size = 12
    '    wst.Cells("A1:K2").Style.Font.Bold = True
    '    wst.Cells("A1:K1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    wst.Cells("A2:K2").Style.WrapText = True
    '    wst.Cells("A2:K2").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    'wts.Cells("A2:U2").Style.VerticalAlignment = ExcelVerticalAlignment.Center
    '    wst.Cells("A2:K2").Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wst.Cells("A2:K2").Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wst.Cells("A2:K2").Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wst.Cells("A2:K2").Style.Border.Bottom.Style = ExcelBorderStyle.Thin
    '    excelRow += 1
    '    For n = 0 To dtAnual.Rows.Count - 1
    '        wst.SetValue(excelRow, 1, dtAnual.Rows(n)("mesNombreEmision").ToString())
    '        wst.SetValue(excelRow, 2, dtAnual.Rows(n)("clasificacion").ToString())
    '        wst.SetValue(excelRow, 3, Convert.ToDouble(dtAnual.Rows(n)("subtotal").ToString()))
    '        wst.SetValue(excelRow, 4, Convert.ToDouble(dtAnual.Rows(n)("iva8").ToString()))
    '        wst.SetValue(excelRow, 5, Convert.ToDouble(dtAnual.Rows(n)("iva16").ToString()))
    '        wst.SetValue(excelRow, 6, Convert.ToDouble(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString()))
    '        wst.SetValue(excelRow, 7, Convert.ToDouble(dtAnual.Rows(n)("retISR").ToString()))
    '        wst.SetValue(excelRow, 8, Convert.ToDouble(dtAnual.Rows(n)("retIVA").ToString()))
    '        wst.SetValue(excelRow, 9, Convert.ToDouble(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString()))
    '        wst.SetValue(excelRow, 10, Convert.ToDouble(dtAnual.Rows(n)("descuento").ToString()))
    '        wst.SetValue(excelRow, 11, Convert.ToDouble(dtAnual.Rows(n)("total").ToString()))

    '        wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"

    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '        wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '        If dtAnual.Rows(n)("clasificacion").ToString() = "INGRESOS" Then
    '            subtotalIngresos += Convert.ToDecimal(dtAnual.Rows(n)("subtotal").ToString())
    '            iva8Ingresos += Convert.ToDecimal(dtAnual.Rows(n)("iva8").ToString())
    '            iva16Ingresos += Convert.ToDecimal(dtAnual.Rows(n)("iva16").ToString())
    '            totTraslIngresos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString())
    '            retISRIngresos += Convert.ToDecimal(dtAnual.Rows(n)("retISR").ToString())
    '            retIVAIngresos += Convert.ToDecimal(dtAnual.Rows(n)("retIVA").ToString())
    '            totReteIngresos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString())
    '            totDescIngresos += Convert.ToDecimal(dtAnual.Rows(n)("descuento").ToString())
    '            totalIngresos += Convert.ToDecimal(dtAnual.Rows(n)("total").ToString())

    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(subTotalAzul)

    '        ElseIf dtAnual.Rows(n)("clasificacion").ToString() = "GASTOS" Then
    '            subtotalGastos += Convert.ToDecimal(dtAnual.Rows(n)("subtotal").ToString())
    '            iva8Gastos += Convert.ToDecimal(dtAnual.Rows(n)("iva8").ToString())
    '            iva16Gastos += Convert.ToDecimal(dtAnual.Rows(n)("iva16").ToString())
    '            totTraslGastos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosTrasladados").ToString())
    '            retISRGastos += Convert.ToDecimal(dtAnual.Rows(n)("retISR").ToString())
    '            retIVAGastos += Convert.ToDecimal(dtAnual.Rows(n)("retIVA").ToString())
    '            totReteGastos += Convert.ToDecimal(dtAnual.Rows(n)("TotalImpuestosRetenidos").ToString())
    '            totDescGastos += Convert.ToDecimal(dtAnual.Rows(n)("descuento").ToString())
    '            totalGastos += Convert.ToDecimal(dtAnual.Rows(n)("total").ToString())

    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(subTotalGris)

    '        End If

    '        excelRow += 1

    '    Next

    '    excelRow += 1
    '    wst.SetValue(excelRow, 1, "TOTAL INGRESOS")
    '    wst.SetValue(excelRow, 3, subtotalIngresos)
    '    wst.SetValue(excelRow, 4, iva8Ingresos)
    '    wst.SetValue(excelRow, 5, iva16Ingresos)
    '    wst.SetValue(excelRow, 6, totTraslIngresos)
    '    wst.SetValue(excelRow, 7, retISRIngresos)
    '    wst.SetValue(excelRow, 8, retIVAIngresos)
    '    wst.SetValue(excelRow, 9, totReteIngresos)
    '    wst.SetValue(excelRow, 10, totDescIngresos)
    '    wst.SetValue(excelRow, 11, totalIngresos)

    '    wst.Cells(excelRow, 1, excelRow, 2).Merge = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"
    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(totalesAzul)
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Font.Color.SetColor(letrasBlancas)

    '    excelRow += 1
    '    wst.SetValue(excelRow, 1, "TOTAL GASTOS")
    '    wst.SetValue(excelRow, 3, subtotalGastos)
    '    wst.SetValue(excelRow, 4, iva8Gastos)
    '    wst.SetValue(excelRow, 5, iva16Gastos)
    '    wst.SetValue(excelRow, 6, totTraslGastos)
    '    wst.SetValue(excelRow, 7, retISRGastos)
    '    wst.SetValue(excelRow, 8, retIVAGastos)
    '    wst.SetValue(excelRow, 9, totReteGastos)
    '    wst.SetValue(excelRow, 10, totDescGastos)
    '    wst.SetValue(excelRow, 11, totalGastos)

    '    wst.Cells(excelRow, 1, excelRow, 2).Merge = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Border.Bottom.Style = ExcelBorderStyle.Thin

    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Numberformat.Format = "$#,##0.00"
    '    wst.Cells(excelRow, 3, excelRow, 11).Style.Font.Bold = True
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.PatternType = ExcelFillStyle.Solid
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Fill.BackgroundColor.SetColor(totalesGris)
    '    wst.Cells(excelRow, 1, excelRow, 11).Style.Font.Color.SetColor(letrasBlancas)

    '    Dim wsr As ExcelWorksheet = excel.Workbook.Worksheets.Add("RETENCIONES")
    '    excelRow = 1
    '    wsr.SetValue(excelRow, 1, myCliente + " | " + Year(myTable.Rows(0)("fechaEmision")).ToString())
    '    wsr.Cells("A1:N1").Merge = True
    '    wsr.Cells("A1:N1").Style.Font.Size = 12
    '    wsr.Cells("A1:N1").Style.Font.Bold = True
    '    wsr.Cells("A1:N1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    wsr.Columns(1, 14).Width = 16
    '    excelRow += 1
    '    wsr.SetValue(excelRow, 1, "RFC")
    '    wsr.SetValue(excelRow, 2, "Regimen Emisor")
    '    wsr.SetValue(excelRow, 3, "Regimen Receptor")
    '    wsr.SetValue(excelRow, 4, "Clasificacion")
    '    wsr.SetValue(excelRow, 5, "SubTotal")
    '    wsr.SetValue(excelRow, 6, "IVA 8%")
    '    wsr.SetValue(excelRow, 7, "IVA 16%")
    '    wsr.SetValue(excelRow, 8, "Total Trasladados")
    '    wsr.SetValue(excelRow, 9, "RetencionISR")
    '    wsr.SetValue(excelRow, 10, "RetencionIVA")
    '    wsr.SetValue(excelRow, 11, "RetencionTotal")
    '    wsr.SetValue(excelRow, 12, "Descuento")
    '    wsr.SetValue(excelRow, 13, "Total")
    '    wsr.SetValue(excelRow, 14, "Mes")
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Font.Bold = True
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.WrapText = True
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Top.Style = ExcelBorderStyle.Thin
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Left.Style = ExcelBorderStyle.Thin
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Right.Style = ExcelBorderStyle.Thin
    '    wsr.Cells(excelRow, 1, excelRow, 14).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
    '    For Each row As DataRow In datasetAnualRetenciones.Tables(0).Rows
    '        excelRow += 1
    '        wsr.SetValue(excelRow, 1, row("anualRFC"))
    '        wsr.SetValue(excelRow, 2, row("anualRegimenFiscalEmisor"))
    '        wsr.SetValue(excelRow, 3, row("anualRegimenFiscalReceptor"))
    '        wsr.SetValue(excelRow, 4, row("anualClasificacion"))
    '        wsr.SetValue(excelRow, 5, Convert.ToDouble(row("anualSubtotal")))
    '        wsr.SetValue(excelRow, 6, Convert.ToDouble(row("anualIVA8")))
    '        wsr.SetValue(excelRow, 7, Convert.ToDouble(row("anualIVA16")))
    '        wsr.SetValue(excelRow, 8, Convert.ToDouble(row("anualTrasladosTotal")))
    '        wsr.SetValue(excelRow, 9, Convert.ToDouble(row("anualRetencionISR")))
    '        wsr.SetValue(excelRow, 10, Convert.ToDouble(row("anualRetencionIVA")))
    '        wsr.SetValue(excelRow, 11, Convert.ToDouble(row("anualRetencionTotal")))
    '        wsr.SetValue(excelRow, 12, Convert.ToDouble(row("anualDescuento")))
    '        wsr.SetValue(excelRow, 13, Convert.ToDouble(row("anualTotal")))
    '        wsr.SetValue(excelRow, 14, row("anualMes"))
    '        wsr.Cells(excelRow, 5, excelRow, 13).Style.Numberformat.Format = "$#,##0.00"
    '        wsr.Cells(excelRow, 1, excelRow, 14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
    '        If (row("anualClasificacion") = "INGRESO") Then
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.BackgroundColor.SetColor(subTotalAzul)
    '        Else
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.PatternType = ExcelFillStyle.Solid
    '            wsr.Cells(excelRow, 1, excelRow, 14).Style.Fill.BackgroundColor.SetColor(subTotalGris)
    '        End If


    '    Next


    '    Dim myBites() = excel.GetAsByteArray()
    '    Dim base64 As String = Convert.ToBase64String(myBites)

    '    'Dim Path As String = Server.MapPath("~/includes/" + strFilename.ToString() + ".xlsx")
    '    'File.WriteAllBytes(Path, myBites)
    '    Response.Write(base64)

    'End Function

    Public Function getFormaDePago(code As String) As String
        Select Case code
            Case "01"
                Return "Efectivo"
            Case "02"
                Return "Cheque Nominativo"
            Case "03"
                Return "Transferencia Electrónica de Fondos SPEI"
            Case "04"
                Return "Tarjeta de Crédito"
            Case "05"
                Return "Monedero Electrónico"
            Case "06"
                Return "Dinero Electrónico"
            Case "08"
                Return "Vales de Despensa"
            Case "12"
                Return "Dación en Pago"
            Case "13"
                Return "Pago por Subrogación"
            Case "14"
                Return "Pago por Consignación"
            Case "15"
                Return "Condonación"
            Case "17"
                Return "Compensación"
            Case "23"
                Return "Novación"
            Case "24"
                Return "Confusión"
            Case "25"
                Return "Remisión de Deuda"
            Case "26"
                Return "Prescripción o Caducidad"
            Case "27"
                Return "A Satisfacción del Acreedor"
            Case "28"
                Return "Tarjeta de Débito"
            Case "29"
                Return "Tarjeta de Servicios"
            Case "30"
                Return "Aplicación de Anticipos"
            Case "31"
                Return "Intermediario Pagos"
            Case "99"
                Return "Por Definir"
            Case Else
                Return code
        End Select
    End Function

    Public Function getMes(mesNum As String) As String
        Select Case mesNum
            Case 1
                Return "ENERO"
            Case 2
                Return "FEBRERO"
            Case 3
                Return "MARZO"
            Case 4
                Return "ABRIL"
            Case 5
                Return "MAYO"
            Case 6
                Return "JUNIO"
            Case 7
                Return "JULIO"
            Case 8
                Return "AGOSTO"
            Case 9
                Return "SEPTIEMBRE"
            Case 10
                Return "OCTUBRE"
            Case 11
                Return "NOVIEMBRE"
            Case 12
                Return "DICIEMBRE"
            Case Else
                Return "DESCONOCIDO"
        End Select
    End Function

    Public Class Factura
        Private _name As String
        Public Property Name As String
            Get
                Return _name
            End Get
            Set(ByVal value As String)
                _name = value
            End Set
        End Property
        Private _population As Integer
        Public Property Population As Integer
            Get
                Return _population
            End Get
            Set(ByVal value As Integer)
                _population = value
            End Set
        End Property
    End Class

#End Region

#Region "Servicios financieros"
    Private Sub getDashboardMainData()
        ds = exec.getDashboardHeaders(id_user, inicio, fin)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(json.Serialize(ds))
        End If
    End Sub

    Private Sub serviciosfinancieros_general()
        ds = exec.serviciosfinancieros_general(rfc, inicio, fin, tipo)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.ContentEncoding = Encoding.UTF8
            Response.ContentType = "text/html; charset=UTF-8"
            Response.Write(html.renderserviciosfinancieros_generalTable(ds, rfc, tipo))
        Else
            Response.Write(html.errorLabel("No existen información del cliente en este momento"))
        End If
    End Sub

    Private Sub serviciosfinancieros_general_detallesGrafica()
        ds = exec.serviciosfinancieros_generalGrafica(rfc, inicio, fin, tipo)
        Response.Write(json.Serialize(ds))
    End Sub

    Private Sub serviciosfinancieros_generalCliente()
        ds = exec.serviciosfinancieros_general(rfc, inicio, fin, tipo)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.ContentEncoding = Encoding.UTF8
            Response.ContentType = "text/html; charset=UTF-8"
            Response.Write(html.renderserviciosfinancieros_generalTableCliente(ds, rfc))
        Else
            Response.Write(html.errorLabel("No existen información del cliente en este momento"))
        End If
    End Sub



    Private Sub serviciosfinancieros_detallesTabla()
        ds = exec.serviciosfinancieros_detallesTabla(rfc, inicio, fin, clave, tipo)
        If ds.Tables(0).Rows.Count > 0 Then
            Response.Write(html.renderserviciosfinancieros_detallesTable(ds))
        Else
            Response.Write(html.errorLabel("No existen información del cliente en este momento"))
        End If
    End Sub

    Private Sub serviciosfinancieros_detallesGrafica()
        ds = exec.serviciosfinancieros_detallesGrafica(rfc, inicio, fin, clave, tipo)
        Response.Write(json.Serialize(ds))
    End Sub

    Private Sub serviciosfinancieros_GraficaPorcentajeIngreso()
        ds = exec.serviciosfinancieros_GraficaPorcentajeIngreso(rfc, inicio, fin, clave, tipo)
        Response.Write(json.Serialize(ds))
    End Sub

    Private Sub serviciosfinancieros_detallesGraficaEmisor()
        ds = exec.serviciosfinancieros_detallesGraficaEmisor(rfc, inicio, fin, clave, tipo)
        Response.Write(json.Serialize(ds))
    End Sub


    Private Sub serviciosfinancieros_clasificacion()
        exec.serviciosfinancieros_clasificacion(clasificacion, clave, id_user)
        Response.Write("ok")
    End Sub


#End Region


    Public Sub _getParams()
        usuario = Request("usuario")
        userName = Request("userName")
        _METHOD = Request("method")
        id_user = Request("id_user")
        id_record = Request("id_record")
        nombre = Request("nombre")
        perfil = Request("perfil")
        puesto = Request("puesto")
        password = Request("password")
        password2 = Request("password2")
        apellido_p = Request("apellido_p")
        apellido_m = Request("apellido_m")
        myPage = Request("myPage")
        userFunction = Request("userFunction")
        token = Request("token")
        email = Request("email")
        telefono = Request("telefono")
        comentario = Request("comentario")

        id = Request("id")
        titulo = Request("titulo")
        descripcion = Request("descripcion")
        parrafo1 = Request("parrafo1")
        parrafo2 = Request("parrafo2")
        parrafo3 = Request("parrafo3")
        parrafo4 = Request("parrafo4")
        paginaweb = Request("paginaweb")
        cliente = Request("cliente")
        prospecto = Request("prospecto")
        tipo = Request("tipo")
        opcion = Request("opcion")
        fileExt1 = Request("fileExt1")
        fileExt2 = Request("fileExt2")
        fileExt3 = Request("fileExt3")

        rfc = Request("rfc")
        email1 = Request("email1")
        email2 = Request("email2")
        email3 = Request("email3")
        ciec = Request("ciec")
        fiel = Request("fiel")
        whatsAppAlias = Request("whatsAppAlias")
        wwtelefono = Request("wwtelefono")
        hfc = HttpContext.Current.Request.Files
        fechaArchivo = Request("fechaArchivo")
        clasificacion = Request("clasificacion")

        periodo = Request("periodo")
        ingreso = Request("ingreso")

        inicio = Request("inicio")
        fin = Request("fin")
        clave = Request("clave")

        facturasData = Request("facturasData")
        qry = Request("qry")
        tableName = Request("tableName")
        tipoArchivos = Request("tipoArchivos")

    End Sub

End Class
