Imports System.Web
Imports System.Web.Services
Imports SAApplication
Imports SAApplication.Controller
Imports SAApplication.Controller.Comunicazioni
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Utility
Imports System.ServiceModel.Syndication
Imports System.IO
Imports System.Xml
Imports System.Text



Public Class rss
    Implements System.Web.IHttpHandler
    Dim _Utente As SAApplication.Oggetti.Utente

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        Try
            Dim IdUtente As Integer = Integer.Parse(Crypt.DecryptQueryString(context.Request("Id")))
            _Utente = Controller.UtenteController.getOggetto(IdUtente)
        Catch ex As Exception
        End Try

        Dim Feed As New SyndicationFeed("Greta 2.1 (" & _Utente.Persona.Denominazione & ")", _
                                        "Rss Specifico per l'utente: " & _Utente.Persona.Denominazione, _
                                        New Uri(Utility.Varie.RootApplicazione & "/default.aspx"), _
                                        "", _
                                        DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
        Feed.Copyright = New TextSyndicationContent((Date.Today.Year & " - GromaSistema srl."))
        Feed.Authors.Add(New SyndicationPerson("greta@groma.it"))
        Feed.Generator = "Greta 2.1"
        Feed.Language = "it-it"
        Feed.ImageUrl = New Uri(Utility.Varie.RootApplicazione & "/images/icone/logoCasaIco.png")

        Dim Righe As New List(Of SyndicationItem)
        Dim Riga As SyndicationItem

        Dim Spedizioni As List(Of Spedizione) = SpedizioneController.GetLista(_Utente.Persona.ID.Value, Spedizione.TipiInvio.Ctesibio, True)
        For Each s As Spedizione In Spedizioni
            Riga = New SyndicationItem(s.Oggetto, s.Testo, New Uri(s.Link), s.ID, s.DataCreazione)
            Riga.Categories.Add(New SyndicationCategory("Attività"))
            Righe.Add(Riga)
        Next

        'Dim protocolli As List(Of Oggetti.Protocollo) = ProtocolloController.ListaProtocolli(_Utente.Persona.ID.Value, True, True)
        'For Each p As Oggetti.Protocollo In protocolli
        '    Riga = New SyndicationItem(p.Oggetto, p.Descrizione, New Uri(Utility.Varie.RootApplicazione & "/default.aspx?codfun=ModProtE&IdProtocollo=" & p.ID), p.ID, p.DataCreazione)
        '    Riga.Categories.Add(New SyndicationCategory("Prot. Entrata"))
        '    Righe.Add(Riga)
        'Next

        Feed.Items = Righe
        Dim ms As New MemoryStream
        Dim xw As XmlWriter = XmlWriter.Create(ms)
        Feed.SaveAsRss20(xw)
        xw.Flush()
        xw.Close()
        ms.Close()

        Dim enc As New UTF8Encoding
        Dim Risultato As String = enc.GetString(ms.ToArray)

        context.Response.Cache.SetCacheability(HttpCacheability.NoCache)
        context.Response.ContentType = "text/xml"
        context.Response.ContentEncoding = System.Text.Encoding.UTF8
        context.Response.Charset = Encoding.UTF8.WebName
        context.Response.Write(Risultato)

    End Sub


    Private Function CostruisciXML() As String

        Dim Descrizione As String = "Rss Specifico per l'utente: " & _Utente.Persona.Denominazione

        Dim XML As New System.Text.StringBuilder

        XML.Append("<?xml version=""1.0"" encoding=""UTF-8""?>")
        XML.Append("<rss version=""2.0"">")
        XML.Append("<channel>")

        XML.Append("<title>")
        XML.Append("Greta 2.1 (" & _Utente.Persona.Denominazione & ")")
        XML.Append("</title>")

        XML.Append("<copyright>")
        XML.Append(Date.Today.Year & " Sicurezza & Ambiente spa")
        XML.Append("</copyright>")

        'XML.Append("<language>")
        'XML.Append("it-it")
        'XML.Append("</language>")

        'XML.Append("<image>")
        'XML.Append("<url>http://greta2.groma.it/images/icone/logoCasaIco.png</url>")
        'XML.Append("<title>Greta 2.1</title>")
        'XML.Append("<link>http://greta2.groma.it</link>")
        'XML.Append("</image>")

        'XML.Append("<link>")
        'XML.Append("http://greta2.groma.it")
        'XML.Append("</link>")
        'XML.Append("<lastBuildDate>" & DateAdd(DateInterval.Day, -2, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) & "</lastBuildDate>")

        XML.Append("<description>")
        XML.Append("<![CDATA[")
        XML.Append(HttpUtility.HtmlEncode(Descrizione))
        XML.Append("]]>")
        XML.Append("</description>")

        XML.Append("<ttl>")
        XML.Append("60")
        XML.Append("</ttl>")

        AggiungiElementi(XML)

        XML.Append("</channel>")
        XML.Append("</rss>")

        Return XML.ToString()
    End Function

    Private Sub AggiungiElementi(ByVal xml As System.Text.StringBuilder)
        If _Utente Is Nothing Then Exit Sub

        Dim l As List(Of Spedizione) = SpedizioneController.GetLista(_Utente.Persona.ID.Value, Spedizione.TipiInvio.Ctesibio, True)

        For Each s As Spedizione In l

            xml.Append("<item>")

            xml.Append("<title>")
            xml.Append("<![CDATA[")
            xml.Append(HttpUtility.HtmlEncode(s.Oggetto))
            xml.Append("]]>")
            xml.Append("</title>")

            xml.Append("<link>")
            xml.Append(HttpUtility.HtmlEncode(s.Link))
            xml.Append("</link>")

            'xml.Append("<guid isPermaLink=""false"">")
            'xml.Append(HttpUtility.HtmlEncode(s.Link))
            'xml.Append("</guid>")

            xml.Append("<description>")
            xml.Append("<![CDATA[")
            xml.Append(HttpUtility.HtmlEncode(s.Testo))
            xml.Append("]]>")
            xml.Append("</description>")

            xml.Append("<pubDate>")
            'xml.Append("<pubDate>Thu, 10 Jun 2010 09:57:05 GMT</pubDate>")
            xml.Append(GetRFC822Date(s.DataCreazione))
            xml.Append("</pubDate>")

            xml.Append("<category>")
            xml.Append("Attività")
            'Select Case s.IDTipoOggettoInviante
            '    Case 1 : xml.Append("Attività")
            '    Case 3 : xml.Append("Protocollo")
            'End Select
            xml.Append("</category>")

            xml.Append("</item>")

        Next


        'Dim protocolli As List(Of Oggetti.Protocollo) = ProtocolloController.ListaProtocolli(_Utente.Persona.ID.Value, True, True)

        'For Each p As Oggetti.Protocollo In protocolli


        '    Dim asciiChars As Byte() = System.Text.Encoding.UTF8.GetBytes(p.Oggetto)
        '    Dim Risultato As String = System.Text.Encoding.UTF8.GetString(asciiChars)


        '    xml.Append("<item>")

        '    xml.Append("<title>")
        '    xml.Append("<![CDATA[")
        '    xml.Append(HttpUtility.HtmlEncode(Risultato))
        '    xml.Append("]]>")
        '    xml.Append("</title>")

        '    xml.Append("<link>")
        '    xml.Append(HttpUtility.HtmlEncode("http://greta2.groma.it/default.aspx?codfun=ModProtE&IdProtocollo=" & p.ID))
        '    xml.Append("</link>")

        '    xml.Append("<description>")
        '    xml.Append("<![CDATA[")
        '    xml.Append(HttpUtility.HtmlEncode(p.Descrizione))
        '    xml.Append("]]>")
        '    xml.Append("</description>")

        '    xml.Append("<pubDate>")
        '    'xml.Append("<pubDate>Thu, 10 Jun 2010 09:57:05 GMT</pubDate>")
        '    xml.Append(GetRFC822Date(p.DataCreazione))
        '    xml.Append("</pubDate>")

        '    xml.Append("<category>")
        '    xml.Append("Prot. Entrata")
        '    'Select Case s.IDTipoOggettoInviante
        '    '    Case 1 : xml.Append("Attività")
        '    '    Case 3 : xml.Append("Protocollo")
        '    'End Select
        '    xml.Append("</category>")

        '    xml.Append("</item>")
        'Next
   End Sub

	
    Private Function GetRFC822Date(ByVal data As DateTime) As String

        Try
            Dim RV As String
            Dim giorno As String = data.Day.ToString.PadLeft(2, "0")
            Dim mese As String = data.Month.ToString
            Select Case mese
                Case "1" : mese = "January"
                Case "2" : mese = "February"
                Case "3" : mese = "March"
                Case "4" : mese = "April"
                Case "5" : mese = "May"
                Case "6" : mese = "June"
                Case "7" : mese = "July"
                Case "8" : mese = "August"
                Case "9" : mese = "September"
                Case "10" : mese = "October"
                Case "11" : mese = "November"
                Case "12" : mese = "December"
            End Select

            Dim Mtime As String
            Dim mDate As Date = data.ToUniversalTime
            Mtime = mDate.Hour.ToString.PadLeft(2, "0")
            Mtime += ":"
            Mtime += mDate.Minute.ToString.PadLeft(2, "0")
            Mtime += ":"
            Mtime += mDate.Second.ToString.ToString.PadLeft(2, "0")

            RV = data.DayOfWeek.ToString.Substring(0, 3)
            RV += ", " & giorno & " " & mese.Substring(0, 3)
            RV += " " & data.Year.ToString & " " & Mtime & " GMT"
            Return RV
        Catch ex As Exception
            Return ""
        End Try
    End Function






    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class