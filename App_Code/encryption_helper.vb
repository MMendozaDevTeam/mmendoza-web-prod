Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Configuration

Public Class EncryptionHelper

    Private Shared ReadOnly encryptionKey As String = ConfigurationManager.AppSettings("encryptionKey")

    Public Shared Function EncryptBytes(inputBytes As Byte()) As Byte()
        Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(encryptionKey.Substring(0, 32))
        Using aes As Aes = Aes.Create()
            aes.Key = keyBytes
            aes.GenerateIV()
            Using ms As New MemoryStream()
                ' Guardar IV al inicio del stream
                ms.Write(aes.IV, 0, aes.IV.Length)
                Using cs As New CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write)
                    cs.Write(inputBytes, 0, inputBytes.Length)
                    cs.FlushFinalBlock()
                    Return ms.ToArray()
                End Using
            End Using
        End Using
    End Function

    Public Shared Function DecryptBytes(encryptedBytes As Byte()) As Byte()
        Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(encryptionKey.Substring(0, 32))
        Using ms As New MemoryStream(encryptedBytes)
            Dim iv(15) As Byte
            ms.Read(iv, 0, iv.Length)
            Using aes As Aes = Aes.Create()
                aes.Key = keyBytes
                aes.IV = iv
                Using cs As New CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read)
                    Using msOut As New MemoryStream()
                        cs.CopyTo(msOut)
                        Return msOut.ToArray()
                    End Using
                End Using
            End Using
        End Using
    End Function

End Class
