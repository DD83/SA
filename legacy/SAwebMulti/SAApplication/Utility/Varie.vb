Imports System.Web
Imports System.Collections.Specialized
Imports System.Web.UI
Imports System.IO

Imports Config = System.Configuration.ConfigurationManager
Imports System.Text
Imports System.Configuration

Namespace Utility
    Public Class Varie


        ''' <summary>
        ''' Converte un valore booleano in una stringa 1 o 0
        ''' </summary>
        ''' <param name="Boleano"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        'Public Shared Function CBit(ByVal Boleano? As Boolean) As Short
        '    Return Convert.ToByte(Boleano)
        'End Function
        Public Shared Function CBoolean(ByVal o As Object) As Boolean
            Return CBoolean(o, False)
        End Function
        Public Shared Function CBoolean(ByVal o As Object, ByVal ValoreSeDbNull As Boolean) As Boolean
            If o IsNot DBNull.Value Then
                Return CBool(o)
            Else
                Return ValoreSeDbNull
            End If
        End Function






        ''' <summary>
        ''' Invia una email tramite l'account indicato
        ''' </summary>
        ''' <param name="Destinatario"></param>
        ''' <param name="Oggetto"></param>
        ''' <param name="Testo"></param>
        ''' <param name="Mittente"></param>
        ''' <param name="FormatoHtml"></param>
        ''' <param name="Allegati"></param>
        ''' <param name="Bcc"></param>
        ''' <remarks></remarks>
        ''' 
        Public Shared Sub SendMail(ByVal Destinatario As System.Net.Mail.MailAddress, _
                                   ByVal Oggetto As String, _
                                   ByVal Testo As String, _
                                   Optional ByVal Mittente As System.Net.Mail.MailAddress = Nothing, _
                                   Optional ByVal FormatoHtml As Boolean = True, _
                                   Optional ByVal Allegati As List(Of System.Net.Mail.Attachment) = Nothing, _
                                   Optional ByVal Bcc As List(Of System.Net.Mail.MailAddress) = Nothing)

            Dim lista As New List(Of System.Net.Mail.MailAddress)
            lista.Add(Destinatario)

            SendMail(lista, Oggetto, Testo, Mittente, FormatoHtml, Allegati, Bcc)
        End Sub
        ''' <summary>
        ''' Invia una email tramite l'account indicato
        ''' </summary>
        ''' <param name="Destinatari"></param>
        ''' <param name="Oggetto"></param>
        ''' <param name="Testo"></param>
        ''' <param name="Mittente"></param>
        ''' <param name="FormatoHtml"></param>
        ''' <param name="Allegati"></param>
        ''' <param name="Bcc"></param>
        ''' <remarks></remarks>
        Public Shared Sub SendMail(ByVal Destinatari As List(Of System.Net.Mail.MailAddress), _
                                   ByVal Oggetto As String, _
                                   ByVal Testo As String, _
                                   Optional ByVal Mittente As System.Net.Mail.MailAddress = Nothing, _
                                   Optional ByVal FormatoHtml As Boolean = True, _
                                   Optional ByVal Allegati As List(Of System.Net.Mail.Attachment) = Nothing, _
                                   Optional ByVal Bcc As List(Of System.Net.Mail.MailAddress) = Nothing)

            If Destinatari.Count = 0 Then Throw New Exception("Destinatario assente")

            Dim SMTPUser As String = Config.AppSettings("SMTPUser")
            Dim SMTPPwd As String = Config.AppSettings("SMTPPwd")
            Dim SMTPServer As String = Config.AppSettings("SMTPServer")
            Dim SMTPPort As Integer = Config.AppSettings("SMTPPort")
            Dim SMTPSsl As Boolean = CBool(Config.AppSettings("SMTPSsl"))

            Dim cred = New System.Net.NetworkCredential(SMTPUser, SMTPPwd)
            Dim smtp As New System.Net.Mail.SmtpClient(SMTPServer)
            smtp.UseDefaultCredentials = False
            smtp.EnableSsl = SMTPSsl
            smtp.Credentials = cred
            smtp.Port = SMTPPort

            Dim LineFeed As String = IIf(FormatoHtml, "<br>", vbCrLf)

            'If FormatoHtml Then Testo = System.Web.HttpUtility.HtmlEncode(Testo)

            Testo = Testo.Replace(vbCrLf, LineFeed)

            Testo = Testo + LineFeed
            Testo = Testo + LineFeed
            Testo = Testo + "-----------------------------------------------------------" & LineFeed
            Testo = Testo + "ATTENZIONE:" & LineFeed
            Testo = Testo + "Si raccomanda di non rispondere a questo messaggio, " & LineFeed
            Testo = Testo + "in quanto la casella postale da cui è stato inviato " & LineFeed
            Testo = Testo + "non è abilitata alla ricezione di e-mail."

            Dim Messaggio As New System.Net.Mail.MailMessage
            Messaggio.IsBodyHtml = FormatoHtml
            Messaggio.Subject = Oggetto
            Messaggio.Body = Testo


            If Mittente Is Nothing Then Mittente = New System.Net.Mail.MailAddress(SMTPUser)
            Messaggio.From = Mittente


            For Each d As System.Net.Mail.MailAddress In Destinatari
                Messaggio.To.Add(d.Address)
            Next

            If Bcc IsNot Nothing Then
                For Each b As System.Net.Mail.MailAddress In Bcc
                    Messaggio.Bcc.Add(b.Address)
                Next
            End If

            If Allegati IsNot Nothing Then
                For Each a As System.Net.Mail.Attachment In Allegati
                    Dim disposizione As System.Net.Mime.ContentDisposition = a.ContentDisposition
                    disposizione.Inline = False
                    Messaggio.Attachments.Add(a)
                Next
            End If

            Try
                smtp.Send(Messaggio)
            Catch ex As Exception
                Throw ex
            Finally
                Messaggio.Dispose()
            End Try



        End Sub


        ''' <summary>
        ''' Ritorna il percorso di root dell'applicazione
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function RootApplicazione() As String
            'Dim sRisultato As String = String.Empty
            Dim Porta As String = String.Empty
            Dim Protocollo As String = String.Empty
            Dim Server As String = String.Empty
            Dim Applicazione As String = String.Empty

            With HttpContext.Current.Request
                Porta = .ServerVariables("SERVER_PORT")
                Protocollo = .ServerVariables("SERVER_PORT_SECURE")
                Server = .ServerVariables("SERVER_NAME")
                Applicazione = .ApplicationPath
            End With

            If Porta = "80" OrElse Porta = "443" Then
                Porta = String.Empty
            Else
                Porta = ":" & Porta
            End If

            If Protocollo = "0" Then
                Protocollo = "http://"
            Else
                Protocollo = "https://"
            End If

            Return (Protocollo & Server & Porta & Applicazione).TrimEnd("/"c)

        End Function
        Public Shared Function GetMasterPage() As String
            Return GetMasterPage(HttpContext.Current.Request.ApplicationPath)
        End Function
        Public Shared Function GetMasterPage(ByVal PathWebConfig As String) As String
            Dim rootWebConfig As System.Configuration.Configuration = System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration(PathWebConfig)
            Dim PagesSection As System.Web.Configuration.PagesSection = rootWebConfig.GetSection("system.web/pages")
            Return PagesSection.MasterPageFile
        End Function


        Public Shared Sub CancellaCookie(ByVal NomeCookie As String)
            If Trim(NomeCookie) = "" Then Exit Sub

            Dim NomeCompletoCookie As String
            Try

                NomeCompletoCookie = HttpContext.Current.Request.ApplicationPath + "/" + NomeCookie
                NomeCompletoCookie = Replace(NomeCompletoCookie, "=", "")

                HttpContext.Current.Response.Cookies.Remove(NomeCompletoCookie)

            Catch ex As Exception

            End Try


        End Sub
        Public Shared Sub ScriviCookie(ByVal NomeCookie As String, ByVal sValore As String)
            ScriviCookie(NomeCookie, sValore, 30)
        End Sub
        Public Shared Sub ScriviCookie(ByVal NomeCookie As String, ByVal sValore As String, Expires As Integer)
            'If Trim(NomeCookie) = "" Then Exit Sub

            'Dim NomeCompletoCookie As String
            'Try

            '    NomeCompletoCookie = HttpContext.Current.Request.ApplicationPath + "/" + NomeCookie
            '    NomeCompletoCookie = Replace(NomeCompletoCookie, "=", "")
            '    Dim gretacookie As HttpCookie
            '    If Not HttpContext.Current.Request.Cookies(NomeCompletoCookie) Is Nothing Then
            '        gretacookie = HttpContext.Current.Request.Cookies(NomeCompletoCookie)
            '        gretacookie.Value = sValore
            '        gretacookie.Expires = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).AddDays(Expires)
            '    Else
            '        gretacookie = New HttpCookie(NomeCompletoCookie, sValore)
            '        gretacookie.Expires = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).AddDays(Expires)
            '    End If
            '    HttpContext.Current.Response.Cookies.Add(gretacookie)

            'Catch ex As Exception
            If Trim(NomeCookie) = "" Then Exit Sub

            Dim NomeCompletoCookie As String
            Try

                NomeCompletoCookie = HttpContext.Current.Request.ApplicationPath + "/" + NomeCookie
                NomeCompletoCookie = Replace(NomeCompletoCookie, "=", "")
                Dim gretacookie As HttpCookie
                If Not HttpContext.Current.Request.Cookies(NomeCompletoCookie) Is Nothing Then
                    gretacookie = HttpContext.Current.Request.Cookies(NomeCompletoCookie)
                    gretacookie.Value = sValore
                    gretacookie.Expires = Now.AddDays(Expires)
                    gretacookie.SameSite = SameSiteMode.Lax
                    gretacookie.Secure = 0
                    gretacookie.Path = "/"
                    gretacookie.HttpOnly = False
                Else
                    gretacookie = New HttpCookie(NomeCompletoCookie, sValore)
                    gretacookie.Expires = Now.AddDays(Expires)
                    gretacookie.SameSite = SameSiteMode.Lax
                    gretacookie.Secure = 0
                    gretacookie.Path = "/"
                    gretacookie.HttpOnly = False
                End If


                HttpContext.Current.Response.Cookies.Add(gretacookie)

            Catch ex As Exception

            End Try

        End Sub
        Public Shared Function LeggiCookie(ByVal NomeCookie As String) As String
            'Dim NomeCompletoCookie As String
            'Dim valoreCookie As String = ""
            'Try

            '    NomeCompletoCookie = HttpContext.Current.Request.ApplicationPath + "/" + NomeCookie
            '    NomeCompletoCookie = Replace(NomeCompletoCookie, "=", "")

            '    If Not HttpContext.Current.Request.Cookies(NomeCompletoCookie) Is Nothing Then
            '        Dim gretacookie As HttpCookie = HttpContext.Current.Request.Cookies(NomeCompletoCookie)
            '        valoreCookie = HttpContext.Current.Server.HtmlEncode(gretacookie.Value)
            '    End If
            'Catch ex As Exception
            'End Try
            'Return valoreCookie
            Dim NomeCompletoCookie As String
            Dim valoreCookie As String = ""
            Try

                NomeCompletoCookie = HttpContext.Current.Request.ApplicationPath + "/" + NomeCookie
                NomeCompletoCookie = Replace(NomeCompletoCookie, "=", "")

                If Not HttpContext.Current.Request.Cookies(NomeCompletoCookie) Is Nothing Then
                    Dim gretacookie As HttpCookie = HttpContext.Current.Request.Cookies(NomeCompletoCookie)
                    gretacookie.SameSite = SameSiteMode.Lax
                    gretacookie.Secure = 0
                    gretacookie.HttpOnly = False
                    valoreCookie = HttpContext.Current.Server.HtmlEncode(gretacookie.Value)


                End If
            Catch ex As Exception
            End Try
            Return valoreCookie
        End Function


        Public Shared Function CSV2DataTable(ByVal sNomeFile As String) As DataTable

            Dim sr As StreamReader = Nothing
            Dim DT As New DataTable
            Dim ColonnaAggiunta As Boolean = False
            Dim cSeparatore As Char = ";"c

            Try
                sr = New StreamReader(sNomeFile)
                Do While sr.Peek() >= 0
                    Dim campi As String() = System.Text.RegularExpressions.Regex.Split(sr.ReadLine(), cSeparatore)

                    If Not ColonnaAggiunta Then
                        For Each campo As String In campi
                            Dim CampoPulito As String = campo
                            CampoPulito = CampoPulito.Replace(" ", "")
                            CampoPulito = CampoPulito.Replace(Chr(34), "")
                            DT.Columns.Add(CampoPulito)
                        Next
                        ColonnaAggiunta = True
                    Else
                        Dim dr As DataRow = DT.NewRow()
                        If campi.Length = DT.Columns.Count Then
                            For i As Integer = 0 To DT.Columns.Count - 1
                                dr(i) = campi(i).Replace(Chr(34), "")
                            Next
                            DT.Rows.Add(dr)
                        Else
                            Dim a As Integer = 1
                        End If
                    End If
                Loop

                Return DT
            Finally
                If Not sr Is Nothing Then sr.Close()
            End Try
        End Function
        Public Shared Function DataTable2CSV(ByVal dt As DataTable) As Byte()
            Return DataTable2CSV(dt, ";")
        End Function
        Public Shared Function DataTable2CSV(ByVal dt As DataTable, Separatore As Char) As Byte()
            Dim Risultato As Byte() = Nothing
            Dim sb As New StringBuilder
            Dim Colonne() As String = dt.Columns.Cast(Of DataColumn)().Select(Function(c) c.ColumnName).ToArray
            sb.AppendLine(String.Join(Separatore, Colonne))
            For Each dr As DataRow In dt.Rows
                Dim ValoreCampi() As String = dr.ItemArray.Select(Function(f) f.ToString().Replace(Separatore, "")).ToArray
                sb.AppendLine(String.Join(Separatore, ValoreCampi))
            Next

            Using ms As New MemoryStream
                Using sw As New StreamWriter(ms)
                    sw.Write(sb.ToString)
                End Using
                Risultato = ms.ToArray
            End Using

            Return Risultato

        End Function

        Public Shared Function GetPathFisicoApplicazione() As String
            If HttpContext.Current IsNot Nothing Then
                Return HttpContext.Current.Server.MapPath(HttpContext.Current.Request.ApplicationPath)
            Else
                Return System.AppDomain.CurrentDomain.BaseDirectory
            End If

        End Function



        Public Shared ReadOnly Property BaseUrl() As String
            Get
                Dim r As New System.Text.StringBuilder
                r.Append(Config.AppSettings("BaseUrl").TrimEnd("/"c))
                If HttpContext.Current IsNot Nothing Then r.Append(HttpContext.Current.Request.ApplicationPath)
                Return r.ToString
            End Get
        End Property




#Region "random"
        Private Shared Property Randomico As New Random
        Public Shared Function GetNumeroCasuale(ByVal Massimo As Integer) As Integer
            Return GetNumeroCasuale(0, Massimo)
        End Function
        Public Shared Function GetNumeroCasuale(ByVal Minimo As Integer, ByVal Massimo As Integer) As Integer
            Randomize()
            Return Randomico.Next(Minimo, Massimo)
        End Function
        Public Shared Function GetDataCasuale(ByVal DataInizio As Date) As Date
            Randomize()

            Dim GiorniAOggi = DateDiff(DateInterval.Day, DataInizio, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
            Dim IncrementoCasuale As Integer = Randomico.Next(GiorniAOggi)

            Return DateAdd(DateInterval.Day, IncrementoCasuale, DataInizio)

        End Function

        Public Shared Function GetStringaCasuale() As String
            Return GetStringaCasuale(True)
        End Function
        Public Shared Function GetStringaCasuale(ByVal Minuscolo As Boolean) As String
            Return GetStringaCasuale(GetNumeroCasuale(6, 10), Minuscolo)
        End Function

        Public Shared Function GetStringaCasuale(ByVal Lunghezza As Integer, ByVal Minuscolo As Boolean) As String

            Dim sb As New System.Text.StringBuilder()

            Dim ch As Char
            Dim i As Integer
            Dim x As Integer
            For i = 0 To Lunghezza - 1
                x = GetNumeroCasuale(65, 90)
                ch = Convert.ToChar(x)
                If x Mod 2 = 0 Then ch = Char.ToLower(ch)
                sb.Append(ch)
            Next
            If Minuscolo Then
                Return sb.ToString().ToLower()
            End If
            Return sb.ToString()
        End Function

#End Region

#Region "queryStringMaker"

        Public Shared Function queryStringMaker(ByVal page As Page, ByVal Newparameter1 As String, ByVal newValue1 As String, ByVal Newparameter2 As String, ByVal newValue2 As String, ByVal Newparameter3 As String, ByVal newValue3 As String, ByVal Newparameter4 As String, ByVal newValue4 As String, ByVal Newparameter5 As String, ByVal newValue5 As String) As String
            Dim collection1 As NameValueCollection = New NameValueCollection(3)
            collection1.Add(Newparameter1, newValue1)
            collection1.Add(Newparameter2, newValue2)
            collection1.Add(Newparameter3, newValue3)
            collection1.Add(Newparameter4, newValue4)
            collection1.Add(Newparameter5, newValue5)
            Return queryStringMaker(page, collection1)
        End Function
        Public Shared Function queryStringMaker(ByVal page As Page, ByVal Newparameter1 As String, ByVal newValue1 As String, ByVal Newparameter2 As String, ByVal newValue2 As String, ByVal Newparameter3 As String, ByVal newValue3 As String, ByVal Newparameter4 As String, ByVal newValue4 As String) As String
            Dim collection1 As NameValueCollection = New NameValueCollection(3)
            collection1.Add(Newparameter1, newValue1)
            collection1.Add(Newparameter2, newValue2)
            collection1.Add(Newparameter3, newValue3)
            collection1.Add(Newparameter4, newValue4)
            Return queryStringMaker(page, collection1)
        End Function
        Public Shared Function queryStringMaker(ByVal page As Page, ByVal Newparameter1 As String, ByVal newValue1 As String, ByVal Newparameter2 As String, ByVal newValue2 As String, ByVal Newparameter3 As String, ByVal newValue3 As String) As String
            Dim collection1 As NameValueCollection = New NameValueCollection(3)
            collection1.Add(Newparameter1, newValue1)
            collection1.Add(Newparameter2, newValue2)
            collection1.Add(Newparameter3, newValue3)
            Return queryStringMaker(page, collection1)
        End Function
        Public Shared Function queryStringMaker(ByVal page As Page, ByVal Newparameter1 As String, ByVal newValue1 As String, ByVal Newparameter2 As String, ByVal newValue2 As String) As String
            Dim collection1 As NameValueCollection = New NameValueCollection(2)
            collection1.Add(Newparameter1, newValue1)
            collection1.Add(Newparameter2, newValue2)
            Return queryStringMaker(page, collection1)
        End Function
        Public Shared Function queryStringMaker(ByVal page As Page, ByVal Newparameter1 As String, ByVal newValue1 As String) As String
            Dim collection1 As NameValueCollection = New NameValueCollection(1)
            collection1.Add(Newparameter1, newValue1)
            Return queryStringMaker(page, collection1)
        End Function
        ''' <summary>
        ''' Costruisce dinamicamente un querystring
        ''' </summary>
        ''' <param name="page"></param>
        ''' <param name="NewValue"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function queryStringMaker(ByVal page As Page, ByVal NewValue As NameValueCollection) As String
            Dim textArray1 As String()
            Dim collection1 As NameValueCollection = page.Request.QueryString
            'NewValue.Add("bpage", page.Request.Params.Item("page"))
            Dim text1 As String = page.Request.Url.AbsoluteUri
            Dim num1 As Integer = text1.IndexOf("?")
            If (num1 > 0) Then
                text1 = text1.Substring(0, num1)
            End If
            text1 = String.Concat(text1, "?")
            Dim text2 As String
            For Each text2 In collection1
                If (Not NewValue.Item(text2) Is Nothing) Then
                    textArray1 = New String() {text1, text2, "=", NewValue.Item(text2), "&"}
                    text1 = String.Concat(textArray1)
                    NewValue.Remove(text2)
                Else
                    textArray1 = New String() {text1, text2, "=", collection1.Item(text2), "&"}
                    text1 = String.Concat(textArray1)
                End If
            Next
            Dim text3 As String
            For Each text3 In NewValue
                textArray1 = New String() {text1, text3, "=", NewValue.Item(text3), "&"}
                text1 = String.Concat(textArray1)
            Next
            If text1.EndsWith("&") Then
                text1 = text1.Substring(0, (text1.Length - 1))
            End If
            Return text1
        End Function

        Public Shared Function GetDifferenzaFraDateInAnniMesiGiorni(ByVal DataInizio As Date, ByVal DataFine As Date) As String

            Dim Giorni As Integer
            Dim Mesi As Integer
            Dim Anni As Integer
            Dim dataCalcolo As DateTime

            'Anni
            Anni = DateDiff(DateInterval.Month, DataInizio, DataFine) / 12
            dataCalcolo = DateAdd(DateInterval.Year, Anni, DataInizio)

            'Mesi
            Mesi = DateDiff(DateInterval.Month, dataCalcolo, DataFine)
            dataCalcolo = DateAdd(DateInterval.Month, Mesi, dataCalcolo)

            'Giorni
            If DateDiff(DateInterval.Day, dataCalcolo, DataFine) < 0 Then
                Mesi -= 1
                dataCalcolo = DateAdd(DateInterval.Month, -1, dataCalcolo)
            End If
            Giorni = DateDiff(DateInterval.Day, dataCalcolo, DataFine)

            Return Giorni.ToString + "-" + Mesi.ToString + "-" + Anni.ToString

        End Function

#End Region
    End Class

End Namespace