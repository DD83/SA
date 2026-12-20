Imports System.IO
Imports ICSharpCode.SharpZipLib.Zip.Compression
Imports ICSharpCode.SharpZipLib.Zip.Compression.Streams
Namespace Utility

    Public Class GenericCompressor

        Public Shared Function Comprimi(ByVal b() As Byte) As Byte()

            If b Is Nothing Then Return b
            Dim ms As MemoryStream = New MemoryStream()

            'Dim Stream As DeflaterOutputStream = New DeflaterOutputStream(ms, New Deflater(Deflater.BEST_COMPRESSION), b.Length)
            Dim Stream As DeflaterOutputStream = New DeflaterOutputStream(ms, New Deflater(Deflater.BEST_COMPRESSION))
            Try
                Stream.Write(b, 0, b.Length)
            Catch ex As Exception
                Throw ex
            Finally
                Stream.Close()
                Stream.Dispose()
            End Try
            Return ms.ToArray()


        End Function
        Public Shared Function DeComprimi(ByVal b() As Byte) As Byte()
            If b Is Nothing Then Return b
            Dim ms As MemoryStream = New MemoryStream()
            Dim data As Byte() = New Byte(4096) {}
            Dim Stream As Stream = New InflaterInputStream(New MemoryStream(b))
            Try
                Dim bytes As Integer
                While (True)
                    bytes = Stream.Read(data, 0, data.Length)
                    If bytes < 1 Then Exit While
                    ms.Write(data, 0, bytes)
                End While
            Catch ex As Exception
                Throw ex
            Finally
                Stream.Close()
                Stream.Dispose()
            End Try

            Return ms.ToArray

        End Function

    End Class

End Namespace
