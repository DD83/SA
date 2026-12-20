Imports System.IO
Namespace Utility
    Public Class FileSystem
        Public Shared Function GetArrDiRigheDaFile(ByVal sFile As String) As ArrayList
            Dim arrRighe As New ArrayList
            Dim tmpFile As New StreamReader(sFile)

            Dim Contenuto As String

            Do
                Contenuto = tmpFile.ReadLine()
                If Contenuto <> Nothing Then arrRighe.Add(Contenuto)
            Loop While (Contenuto <> Nothing)

            tmpFile.Close()

            Return arrRighe
        End Function


        ''' <summary>
        ''' Legge un file di testo
        ''' </summary>
        ''' <param name="path"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function LeggiFileDiTesto(ByVal path As String) As String
            If Not File.Exists(path) Then Throw New Exception("File non trovato")
            Dim Risultato As String = ""

            Try
                Risultato = File.ReadAllText(path)
            Catch ex As Exception
                Throw ex
            End Try

            Return Risultato

        End Function

        ''' <summary>
        ''' Salva su un file di testo
        ''' </summary>
        ''' <param name="path"></param>
        ''' <param name="Testo"></param>
        ''' <remarks></remarks>
        Public Shared Sub SalvaFileDiTesto(ByVal path As String, ByVal Testo As String)

            Try
                Dim file As New FileStream(path, FileMode.OpenOrCreate, FileAccess.Write)
                Dim sw As New StreamWriter(file)
                Try
                    sw.WriteLine(Testo)
                Catch ex As Exception
                    Throw ex
                Finally
                    sw.Close()
                    file.Close()
                End Try

            Catch ex As Exception
                Throw ex
            End Try
        End Sub

        ''' <summary>
        ''' Converte un file in un vettore di Byte
        ''' </summary>
        ''' <param name="path"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function LeggeFileBinario(ByVal path As String) As Byte()
            If Not File.Exists(path) Then Throw New Exception("File non trovato")

            Dim bytes() As Byte

            Dim fi As New FileInfo(path)

            If fi.Length > 50000000 Then
                Const BUF_SIZE As Integer = 1024
                Dim fs As New FileStream(path, FileMode.Open)
                bytes = New Byte(BUF_SIZE) {}
                Dim bytesLetti As Integer

                Try
                    Do
                        bytesLetti = fs.Read(bytes, 0, BUF_SIZE)
                    Loop While (bytesLetti = BUF_SIZE)
                Catch ex As Exception
                    Throw ex
                Finally
                    fs.Close()
                    fs.Dispose()
                End Try
            Else
                Try
                    bytes = File.ReadAllBytes(path)
                Catch ex As Exception
                    Throw ex
                End Try
            End If


            Return bytes

        End Function

        ''' <summary>
        ''' Converte uno stream in un array di byte
        ''' </summary>
        ''' <param name="s"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function ConverteStreamInByteArray(ByVal s As Stream) As Byte()
            Dim l As Integer = Convert.ToInt32(s.Length)
            Dim Dati As Byte() = New Byte(l) {}
            s.Read(Dati, 0, l)
            s.Close()
            Return Dati
        End Function
       
    End Class
End Namespace
