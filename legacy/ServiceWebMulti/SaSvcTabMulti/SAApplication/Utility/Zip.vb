Imports System.IO
Imports ICSharpCode.SharpZipLib.Zip
Namespace Utility

   
    Public Class Zip

        Public Shared Function Zippa(ByVal ListaFile As List(Of String)) As Byte()
            Dim e As Elemento
            Dim fi As FileInfo
            Dim Lista As New List(Of Elemento)

            For Each f As String In ListaFile
                fi = New FileInfo(f)
                e = New Elemento(fi.Name, File.ReadAllBytes(f))
                Lista.Add(e)
            Next

            Return Zippa(Lista)

        End Function
        Public Shared Function Zippa(ByVal Elementi As List(Of Elemento)) As Byte()
            Dim msCompresso As New MemoryStream
            Dim MiaZIPEntry As ZipEntry

            Dim ZipStreamCompresso As ZipOutputStream = New ZipOutputStream(msCompresso)
            ZipStreamCompresso.SetLevel(7)

            For Each e As Elemento In Elementi
                MiaZIPEntry = New ZipEntry(e.Nome)
                MiaZIPEntry.Size = e.Bytes.Length

                ZipStreamCompresso.PutNextEntry(MiaZIPEntry)
                ZipStreamCompresso.Write(e.Bytes, 0, e.Bytes.Length)
            Next
            ZipStreamCompresso.Finish()
            ZipStreamCompresso.Close()

            msCompresso.Close()
            Return msCompresso.ToArray()

        End Function

        Public Shared Function UnZippa(ByVal _File As String) As List(Of Elemento)
            Return UnZippa(File.ReadAllBytes(_File))
        End Function
        Public Shared Function UnZippa(ByVal b As Byte()) As List(Of Elemento)
            Dim Lista As New List(Of Elemento)

            Dim msCompresso As New MemoryStream(b)
            Dim e As Elemento = Nothing

            Dim zis As ZipInputStream = New ZipInputStream(msCompresso)

            With zis
                Dim ze As ZipEntry = zis.GetNextEntry
                While ze IsNot Nothing
                    Dim sNomeFile As String = Path.GetFileName(ze.Name)

                    If sNomeFile <> String.Empty Then
                        Using ms As New MemoryStream
                            Dim i As Integer = 2048
                            Dim by As Byte() = New Byte(2048) {}
                            While True
                                i = zis.Read(by, 0, by.Length)
                                If i > 0 Then
                                    ms.Write(by, 0, i)
                                Else
                                    Exit While
                                End If
                            End While
                            e = New Elemento(sNomeFile, ms.ToArray)
                            Lista.Add(e)
                        End Using
                    End If

                    ze = zis.GetNextEntry
                End While
            End With
           
            msCompresso.Close()

            Return Lista

        End Function

        Public Class Elemento
            Public Nome As String
            Public [Bytes] As Byte()

            Public Sub New(ByVal Nome As String, ByVal Bytes As Byte())
                Me.Nome = Nome
                Me.Bytes = Bytes
            End Sub
        End Class
    End Class

End Namespace