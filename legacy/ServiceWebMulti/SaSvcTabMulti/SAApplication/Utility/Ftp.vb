Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Text.RegularExpressions

Namespace Utility


    Public Class Ftp
        Private pFtpClient As FtpWebRequest
        Private pIndirizzoFtp As Uri = Nothing
        Private pNetworkCredential As NetworkCredential = Nothing
        Private pKeepAlive As Boolean = False
        Private pUsePassive As Boolean = True


        Public Sub New(ByVal UriFtp As Uri, ByVal nc As NetworkCredential)

            If UriFtp.Scheme <> Uri.UriSchemeFtp Then
                Throw New Exception("Formato errato")
            Else
                Me.pIndirizzoFtp = UriFtp
                Me.pNetworkCredential = nc
                Me.pUsePassive = UsePassive
            End If

        End Sub
     
        Public Property UsePassive() As Boolean
            Get
                Return Me.pUsePassive
            End Get
            Set(ByVal value As Boolean)
                Me.pUsePassive = value
            End Set
        End Property
        Public Property KeepAlive() As Boolean
            Get
                Return Me.pKeepAlive
            End Get
            Set(ByVal value As Boolean)
                Me.pKeepAlive = KeepAlive
            End Set
        End Property

        Private Sub CreaFtpWebRequest(ByVal u As Uri)

            Me.pFtpClient = CType(FtpWebRequest.Create(u), FtpWebRequest)
            Me.pFtpClient.Credentials = Me.pNetworkCredential
            Me.pFtpClient.KeepAlive = Me.pKeepAlive
            Me.pFtpClient.UseBinary = True
            Me.pFtpClient.UsePassive = Me.pUsePassive
            Me.pFtpClient.ReadWriteTimeout = 10000000
            Me.pFtpClient.Timeout = 10000000

        End Sub

        Public Function GetDirectory() As List(Of LineaDettaglioFTP)
            Return GetDirectory(pIndirizzoFtp)
        End Function
        Public Function GetDirectory(ByVal u As Uri) As List(Of LineaDettaglioFTP)
            Dim s As String = ""

            CreaFtpWebRequest(u)
            pFtpClient.Method = WebRequestMethods.Ftp.ListDirectoryDetails
            Dim FtpResponse As FtpWebResponse = pFtpClient.GetResponse()
            Dim sr As StreamReader = New StreamReader(FtpResponse.GetResponseStream(), System.Text.Encoding.ASCII)

            s = sr.ReadToEnd()

            sr.Close()

            s = s.Replace(vbCrLf, vbCr).TrimEnd(Chr(13))

            Dim rets As New List(Of LineaDettaglioFTP)

            For Each sl As String In s.Split(Chr(13))
                If sl.Length = 0 Then Continue For
                Try
                    rets.Add(ParserLineaFtp.Parse(sl))
                Catch ex As Exception

                End Try
            Next

            Return rets



        End Function


        Public Sub UploadFile(ByVal FileLocale As String, Optional ByVal Cartella As String = "")

            Try
                Dim fi As FileInfo = New FileInfo(FileLocale)
                Dim DestinazioneRelativa As String = Path.Combine(Cartella, fi.Name)
                Dim newUri As Uri = New Uri(Me.pIndirizzoFtp, DestinazioneRelativa)

                Dim b As Byte() = New Byte(fi.Length) {}
                Dim fr As FileStream = fi.OpenRead
                fr.Read(b, 0, Convert.ToInt32(fi.Length))
                fr.Close()

                CreaFtpWebRequest(newUri)
                pFtpClient.Method = WebRequestMethods.Ftp.UploadFile

                Dim writer As Stream = pFtpClient.GetRequestStream

                writer.Write(b, 0, b.Length)
                writer.Close()

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Sub
        Public Sub DeleteFile(ByVal NomeFileRemoto As String)
            Try
                Dim newUri As Uri = New Uri(Me.pIndirizzoFtp, NomeFileRemoto)
                CreaFtpWebRequest(newUri)
                pFtpClient.Method = WebRequestMethods.Ftp.DeleteFile

                Dim FtpWebResp As FtpWebResponse = pFtpClient.GetResponse()

                Dim rs As Stream = FtpWebResp.GetResponseStream
                rs.Close()

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Sub

        Public Sub DownloadFile(ByVal NomeFileRemoto As String, ByVal PathFileLocale As String)
            Dim FullNameFileLocale As String = ""
            Try

                FullNameFileLocale = Path.Combine(PathFileLocale, NomeFileRemoto)
                Dim newUri As Uri = New Uri(Path.Combine(Me.pIndirizzoFtp.AbsoluteUri, NomeFileRemoto))
                CreaFtpWebRequest(newUri)
                pFtpClient.Method = WebRequestMethods.Ftp.DownloadFile

                Dim FtpWebResp As FtpWebResponse = pFtpClient.GetResponse()
                Dim fs As FileStream = New FileStream(FullNameFileLocale, FileMode.Create, FileAccess.Write)
                Dim rs As Stream = FtpWebResp.GetResponseStream
                Dim buffer As Byte() = New Byte(1024) {}

                Dim bytesRead As Integer = rs.Read(buffer, 0, 1024)
                While bytesRead <> 0
                    fs.Write(buffer, 0, bytesRead)
                    bytesRead = rs.Read(buffer, 0, 1024)
                End While
                fs.Close()
                rs.Close()
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

        End Sub

        Public Function FileExist(ByVal NomeFileRemoto As String) As Boolean
            Dim risulatato As Boolean = False
            Try
                Dim newUri As Uri = New Uri(Me.pIndirizzoFtp, NomeFileRemoto)
                CreaFtpWebRequest(newUri)
                pFtpClient.Method = WebRequestMethods.Ftp.GetFileSize

                Dim FtpWebResp As FtpWebResponse = pFtpClient.GetResponse()
                risulatato = True
            Catch WebEx As WebException
                Dim RispostaWeb As FtpWebResponse = DirectCast(WebEx.Response, FtpWebResponse)
                risulatato = Not (RispostaWeb.StatusCode = FtpStatusCode.ActionNotTakenFileUnavailable)
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

            Return risulatato
        End Function



        Public Structure LineaDettaglioFTP
            Public Nome As String
            Public DataOra As DateTime
            Public Cartella As Boolean
            Public Dimensioni As Long
        End Structure



        Private Class ParserLineaFtp
            Private Shared FormatiParser() As String = { _
                    "(?<dir>[\-dl])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\w+\s+\w+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{4})\s+(?<name>.+)", _
                    "(?<dir>[\-dl])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\d+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{4})\s+(?<name>.+)", _
                    "(?<dir>[\-dl])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\d+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{1,2}:\d{2})\s+(?<name>.+)", _
                    "(?<dir>[\-dl])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\w+\s+\w+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{1,2}:\d{2})\s+(?<name>.+)", _
                    "(?<dir>[\-dl])(?<permission>([\-r][\-w][\-xs]){3})(\s+)(?<size>(\d+))(\s+)(?<ctbit>(\w+\s\w+))(\s+)(?<size2>(\d+))\s+(?<timestamp>\w+\s+\d+\s+\d{2}:\d{2})\s+(?<name>.+)", _
                    "(?<timestamp>\d{2}\-\d{2}\-\d{2}\s+\d{2}:\d{2}[Aa|Pp][mM])\s+(?<dir>\<\w+\>){0,1}(?<size>\d+){0,1}\s+(?<name>.+)"}

            Private Shared Function GetMatchingRegEx(ByVal line As String) As Match
                Dim m As Match
                Dim rx As Regex
                For i As Int16 = 0 To FormatiParser.Length - 1
                    rx = New Regex(FormatiParser(i), RegexOptions.IgnoreCase)
                    m = rx.Match(line)
                    If m.Success Then Return m
                Next
                Return Nothing
            End Function

            Public Shared Function Parse(ByVal line As String) As LineaDettaglioFTP
                Dim m As Match = GetMatchingRegEx(line)
                If IsNothing(m) Then
                    Throw New Exception("Formato linea errato")
                End If

                Dim r As LineaDettaglioFTP = New LineaDettaglioFTP
                r.Dimensioni = Long.Parse(m.Groups("size").Value)
                r.Nome = m.Groups("name").Value
                r.Cartella = (m.Groups("dir").Value <> String.Empty And m.Groups("dir").Value <> "-")

                Try
                    r.DataOra = DateTime.Parse(m.Groups("timestamp").Value)
                Catch ex As Exception
                    r.DataOra = DateTime.MinValue
                End Try

                Return r
            End Function


        End Class

    End Class

    


End Namespace