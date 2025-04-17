Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports Firebase.Auth
Imports Firebase.Storage

Public Class fileClassGoogle

    'Private Shared ApiKey As String = "AIzaSyA085CVSIuIqiwkzAIyflwki5bv6MltfDw"
    'Private Shared Bucket As String = "ksi-test-b7d9a.appspot.com"
    'Private Shared AuthEmail As String = "ksi-docs@ksi-test.com"
    'Private Shared AuthPassword As String = "pa55KSI-22!"

    Private Shared ApiKey As String = "AIzaSyAlAaWR6h6SV1JYUSAK14fCVgjG0XxvEak"
    Private Shared Bucket As String = "mmendoza-7deb9.appspot.com"
    Private Shared AuthEmail As String = "mmendoza@itlab.com.mx"
    Private Shared AuthPassword As String = "mmendoza2021"

    Public downloadUrl As String
    Public fs As Stream
    Public clientID As String
    Public fileName As String
    Public authkey As FirebaseAuthLink

    Public Sub New()
        auth_init().Wait()
    End Sub

    Public Async Function auth_init() As Task
        'Dim auth = New FirebaseAuthProvider(New FirebaseConfig(ApiKey))
        'Me.authkey = Await auth.SignInWithEmailAndPasswordAsync(AuthEmail, AuthPassword)
    End Function
    Public Sub update(ByVal fs As Stream, ByVal clientID As String, ByVal fileName As String)
        Me.fs = fs
        Me.clientID = clientID
        Me.fileName = fileName
    End Sub

    Public Function getdownloadUrl() As String
        Return Me.downloadUrl
    End Function

    Public Sub upload()
        Run().Wait()
    End Sub
    Public Async Function Run() As Task
        'Dim stream = Me.fs
        ''Dim b = Await auth.SignInAnonymouslyAsync()
        'Dim cancellation = New CancellationTokenSource()

        'Dim task = New FirebaseStorage(Bucket, New FirebaseStorageOptions With {
        '    .AuthTokenAsyncFactory = Function() System.Threading.Tasks.Task.FromResult(authkey.FirebaseToken),
        '    .ThrowOnCancel = True
        '}).Child("Archivos Clientes").Child(clientID).Child(fileName).PutAsync(stream, cancellation.Token)

        'Me.downloadUrl = Await task
    End Function



End Class
