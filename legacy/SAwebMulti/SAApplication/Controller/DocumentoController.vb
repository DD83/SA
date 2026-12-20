Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports System.Text
Imports Microsoft.Reporting.WinForms
Imports System.Web
Imports System.IO
Imports System.Xml

'Imports Microsoft.Reporting.WinForms

Namespace Controller
    Public Class DocumentoController

        Dim _ReportDataSources As New List(Of ReportDataSource)

#Region "Costruttori"
        Public Sub New()

        End Sub
        Public Shared Function getOggetto(ByVal IdUtente As Integer?, ByVal IDCommittente As Integer?, ByVal _Documento As Documento) As Documento
            Dim Dm As New DataManager
            Try

                _Documento = DocumentoController.getOggetto(Dm, IdUtente, IDCommittente, _Documento)

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                Dm.Dispose()
            End Try
            Return _Documento
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDCommittente As Integer?, ByVal _Documento As Documento) As Documento
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non valorizzato", GretaEasyEccezione.TipiErrore.NULL)
            Try
                If String.IsNullOrEmpty(_Documento.ModelloDocumento.Codice) Then _
                Throw New GretaEasyEccezione("Codice Documento non valorizzato", GretaEasyEccezione.TipiErrore.NULL)
                _Documento.ModelloDocumento = ModelloDocumentoController.getOggetto(DM, IdUtente, IDCommittente, _Documento.ModelloDocumento.Codice)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Documento
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Documento
            Dim _Documento As Documento
            _Documento = New Documento()
            _Documento.IDUtente = IdUtente
            _Documento.ID = IDDatiDocumento
            Try
                If IdUtente.HasValue Then
                    _Documento = DocumentoController.getOggetto(DM, _Documento, IdUtente)
                Else
                    _Documento = DocumentoController.getOggetto(DM, _Documento)
                End If

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Documento
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _Documento As Documento, ByVal IdUtente As Integer?) As Documento
            Dim _StrSql As StringBuilder
            _Documento.IDUtente = IdUtente
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  D.*")
                _StrSql.Append(" from")
                _StrSql.Append(" VistaDocumenti D")
                _StrSql.Append(" left outer JOIN DocumentiStati DS  with(nolock) ON DS.IDStatoDocumento=D.IDStatoDocumento")
                _StrSql.Append(" INNER JOIN SicurezzaDocumenti SD  with(nolock) ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD  with(nolock) ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & IdUtente.ToString)
                _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo ")
                If IdUtente.HasValue Then _StrSql.Append(" and UC.idutente=" & IdUtente.ToString)
                _StrSql.Append(" Where ")
                If _Documento.ID.HasValue Then
                    _StrSql.Append("  D.IDDatiDocumento=" & _Documento.ID.ToString)
                Else
                    _StrSql.Append("  D.Numero='" & _Documento.Numero & "'")
                    _StrSql.Append("  AND D.CodiceDocumento='" & _Documento.ModelloDocumento.Codice & "'")
                End If
                _StrSql.Append(" AND (ROU.IDRuoloOrganizzativo is not null OR UC.IDUtente is not null)")
                _Documento = DocumentoController.CaricaDocumento(DM, _Documento, _StrSql.ToString)
                _Documento.ModelloDocumento = ModelloDocumentoController.getOggetto(DM, IdUtente, _Documento.IDModelloDocumento)
                _Documento.Committente = CommittenteController.GetOggetto(IdUtente, _Documento.ModelloDocumento.Committente.ID)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Documento
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _Documento As Documento) As Documento
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  D.*,DS.Stato,Ds.Codice as CodiceStatoDocumento")
                _StrSql.Append(" from")
                _StrSql.Append(" DatiDocumenti D with(nolock) ")
                _StrSql.Append(" left outer JOIN DocumentiStati DS  with(nolock) ON DS.IDStatoDocumento=D.IDStatoDocumento")
                _StrSql.Append(" Where D.IDDatiDocumento=" & _Documento.ID.ToString)
                _Documento = DocumentoController.CaricaDocumento(DM, _Documento, _StrSql.ToString)
                _Documento.ModelloDocumento = ModelloDocumentoController.getOggetto(DM, _Documento.IDModelloDocumento)
                _Documento.Committente = CommittenteController.GetOggetto(_Documento.ModelloDocumento.Committente.ID)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Documento
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer, ByVal IDDatiDocumento As Integer, ByVal IDTraccia As Integer) As Documento
            Dim _Documento As Documento
            _Documento = New Documento()
            _Documento.IDUtente = IdUtente
            _Documento.ID = IDDatiDocumento
            Try
                _Documento = DocumentoController.getOggetto(DM, IdUtente, _Documento.IDModelloDocumento)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Documento
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _Documento As Documento, ByVal IDUtente As Integer?, ByVal IDTraccia As Integer) As Documento
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  D.*")
                _StrSql.Append(" from")
                _StrSql.Append(" DatiDocumenti D with(nolock) ")
                _StrSql.Append(" INNER JOIN SicurezzaDocumenti SD  with(nolock) ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD  with(nolock) ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & IDUtente.ToString)
                _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & IDUtente.ToString)
                _StrSql.Append(" Where D.IDDatiDocumento=" & _Documento.ID.ToString)
                _StrSql.Append(" AND (ROU.IDRuoloOrganizzativo is not null OR UC.IDUtente is not null)")
                _Documento = DocumentoController.CaricaDocumento(DM, _Documento, _StrSql.ToString)
                _Documento.ModelloDocumento = ModelloDocumentoController.getOggetto(DM, IDUtente, _Documento.IDModelloDocumento)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Documento
        End Function
#End Region

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Documento As Documento) As Documento
            Dim _StrSql As StringBuilder
            If _Documento.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Try
                        'Remmato perchpè al protocollo in ingresso di tipo fattura non fa match
                        ' se scelgo una committente diversa da quella che ho in identità corrente
                        'If _Documento.ModelloDocumento.Committente.ID <> SicurezzaUtente.IdentitaCorrente.IdCommittente Then
                        '    Throw New GretaEasyEccezione("Documento creato in un'altra committente", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        'End If

                        'DMDocumento.BeginTrans()
                        _StrSql = New StringBuilder("SELECT * FROM DatiDocumenti dd  with(nolock) Where IDDatiDocumento=" & _Documento.ID)
                        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                        If DT.Rows.Count > 0 Then
                            Dim DR As DataRow = DT.Rows(0)
                            DR = _Documento.PutOggetto(DR)
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                            'DM.CommitTrans()
                        Else
                            Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                        End If
                    Catch ex As Exception
                        'My.Computer.FileSystem.WriteAllText("c:\temp\aaa.txt", ex.Message, False)
                        Throw New GretaEasyEccezione("Errore nella DatiDocumenti", GretaEasyEccezione.TipiErrore.SQL)
                    End Try
                End If
            Else
                _Documento = DocumentoController.Inserisci(DM, _Documento)
            End If
            Return _Documento
        End Function

        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Documento As Documento) As Boolean
            _Documento.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Documento = DocumentoController.Aggiorna(DM, _Documento)
            Return True
        End Function
        Public Shared Sub RollBackDatiDocumenti()
            Dim DMDocumento As New DataManager
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder("SELECT * FROM DatiDocumenti dd  with(nolock) Where Inserito=0")
                Dim DT As DataTable = DMDocumento.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    DR.Delete()
                Next
                DMDocumento.UpdateDataTable(DT, _StrSql.ToString)
            Catch ex As Exception
                Throw New GretaEasyEccezione("Errore nella RollBackDatiDocumenti: " & ex.Message, GretaEasyEccezione.TipiErrore.SQL)
            Finally
                DMDocumento.Dispose()
            End Try
        End Sub

        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Documento As Documento) As Documento
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NULL)
            Else
                If _Documento.ModelloDocumento Is Nothing Then
                    Throw New GretaEasyEccezione("ModelloDocumento non trovato", GretaEasyEccezione.TipiErrore.NULL)
                Else
                    If Not _Documento.IdUtenteCreazione.HasValue Then
                        _Documento.IdUtenteCreazione = _Documento.IDUtente
                    End If

                    If Not _Documento.DataCreazione.HasValue Then
                        _Documento.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    End If

                    If Not _Documento.Inserito.HasValue Then _Documento.Inserito = False
                    Dim DMDocumento As New DataManager
                    Try
                        DMDocumento.BeginTrans()
                        _StrSql = New StringBuilder("SELECT * from DatiDocumenti Where  1=2")
                        Dim DT As DataTable = DMDocumento.GetDataTable(_StrSql.ToString)
                        Dim DR As DataRow = DT.NewRow
                        DR = _Documento.PutOggetto(DR)
                        DT.Rows.Add(DR)
                        DMDocumento.UpdateDataTable(DT, _StrSql.ToString)
                        _Documento.ID = CInt(DMDocumento.ExScalarSql("select @@identity"))
                        DMDocumento.CommitTrans()
                    Catch ex As Exception
                        Throw New GretaEasyEccezione("Errore nella DatiDocumenti", GretaEasyEccezione.TipiErrore.SQL)
                    Finally
                        DMDocumento.Dispose()
                    End Try
                End If
                Return _Documento
            End If
        End Function

#End Region

#Region "Stampa"
        Public Function Stampa(ByVal _r As Risorsa, ByVal NomeFileReport As String, ByVal _DS As DataSet, Optional ByVal SalvaRisorsa As Boolean = True) As Risorsa
            Return Stampa(_r, NomeFileReport, _DS, False, SalvaRisorsa)
        End Function


        Public Function Stampa(ByVal _r As Risorsa, ByVal NomeFileReport As String, ByVal _DS As DataSet, ByVal LandScape As Boolean, ByVal SalvaRisorsa As Boolean) As Risorsa
            Return StampaRDLC(_r, NomeFileReport, _DS, LandScape, SalvaRisorsa)
        End Function

        Public Function Stampa(ByVal _r As Risorsa, ByVal _Ds As ReportDataSource, ByVal NomeFileReport As String, Optional ByVal LandScape As Boolean = False, Optional ByVal SalvaRisorsa As Boolean = True) As Risorsa
            Dim _lds As New List(Of ReportDataSource)
            _lds.Add(_Ds)
            Return Stampa(_r, _lds, NomeFileReport, LandScape, SalvaRisorsa)

        End Function
        Public Function Stampa(ByVal _r As Risorsa, ByVal _lds As List(Of ReportDataSource), ByVal NomeFileReport As String, Optional ByVal LandScape As Boolean = False, Optional ByVal SalvaRisorsa As Boolean = True) As Risorsa
            Return StampaRDLC(_r, NomeFileReport, _lds, LandScape, SalvaRisorsa)

        End Function

        Private Function StampaRDLC(ByVal _r As Risorsa, ByVal NomeFileReport As String, ByVal _DS As DataSet, ByVal LandScape As Boolean, ByVal SalvaRisorsa As Boolean) As Risorsa
            Dim _DataSources As New List(Of ReportDataSource)
            Dim _DataSource As ReportDataSource = Nothing
            For Each Dt As DataTable In _DS.Tables
                _DataSource = New ReportDataSource
                _DataSource.Value = Dt
                _DataSource.Name = Dt.TableName
                _DataSources.Add(_DataSource)
            Next

            Return StampaRDLC(_r, NomeFileReport, _DataSources, LandScape, SalvaRisorsa)

        End Function

        Private Function StampaRDLC(ByVal _r As Risorsa, ByVal NomeFileReport As String, ByVal _DS As List(Of ReportDataSource), ByVal LandScape As Boolean, ByVal SalvaRisorsa As Boolean) As Risorsa
            Dim localReport As New LocalReport

            AddHandler localReport.SubreportProcessing, AddressOf CaricaSottoreport

            localReport.ReportPath = Utility.Varie.GetPathFisicoApplicazione
            If HttpContext.Current IsNot Nothing Then localReport.ReportPath = Path.Combine(localReport.ReportPath, "bin")
            localReport.ReportPath = Path.Combine(localReport.ReportPath, "Report")
            localReport.ReportPath = Path.Combine(localReport.ReportPath, NomeFileReport)

            Try
                LandScape = localReport.GetDefaultPageSettings.IsLandscape
                Dim doc As New XmlDocument()
                doc.Load(localReport.ReportPath)
                doc = TraduzioneReport(doc)
                Using rdlcOutputStream As StringReader = New StringReader(doc.DocumentElement.OuterXml)

                    localReport.LoadReportDefinition(rdlcOutputStream)
                End Using
                localReport.ReportPath = String.Empty
            Catch ex As Exception
            End Try

            'Dim _DataSource As ReportDataSource = Nothing
            'For Each Dt As DataTable In _DS.Tables
            '    _DataSource = New ReportDataSource(Dt.TableName, Dt)
            '    _ReportDataSources.Add(_DataSource)
            '    localReport.DataSources.Add(_DataSource)
            'Next

            For Each d As ReportDataSource In _DS
                _ReportDataSources.Add(d)
                localReport.DataSources.Add(d)
            Next


            'Dim reportType As String = "PDF"
            Dim mimeType As String = Nothing
            Dim encoding As String = Nothing
            'Dim fileNameExtension As String = "pdf"
            Dim warnings As Warning() = Nothing
            Dim streams As String() = Nothing

            Dim deviceInfo As String = _
            "<DeviceInfo>" + _
            "  <OutputFormat>PDF</OutputFormat>" + _
            "  <PageWidth>8.5in</PageWidth>" + _
            "  <PageHeight>11in</PageHeight>" + _
            "</DeviceInfo>"

            If LandScape Then
                deviceInfo = _
               "<DeviceInfo>" + _
               "  <OutputFormat>PDF</OutputFormat>" + _
               "  <PageWidth>11in</PageWidth>" + _
               "  <PageHeight>8.5in</PageHeight>" + _
               "</DeviceInfo>"
            End If

            Dim renderedBytes As Byte()

            Try

                renderedBytes = localReport.Render("PDF", deviceInfo, mimeType, encoding, "pdf", streams, warnings)
                'renderedBytes = TranslateReport(New MemoryStream(renderedBytes))
                _r.NomeFile = _r.NomeFileSenzaEstensione & ".pdf"
                _r.ByteData = renderedBytes

                'Dim PdfReader As New iTextSharp.text.pdf.PdfReader(renderedBytes)
                'Dim ms As New MemoryStream
                'Dim PdfStamper As New iTextSharp.text.pdf.PdfStamper(PdfReader, ms)
                'PdfStamper.FormFlattening = True
                'PdfStamper.SetFullCompression()
                'PdfStamper.Close()
                '_r.ByteData = ms.ToArray
                'ms.Close()

                If SalvaRisorsa Then _r = RisorsaController.Aggiorna(_r, False)
            Catch ex As Exception
                Dim obj As Object
                obj = ex
                'Dim str As String = ex.Message & vbCrLf
                'While Not obj Is Nothing
                '    If Not IsNothing(CType(obj, Exception).InnerException) Then
                '        str += CType(obj, Exception).InnerException.Message.ToString & vbCrLf
                '    End If
                '    obj = CType(obj, Exception).InnerException
                'End While
                'str += ex.StackTrace.ToString

                'My.Computer.FileSystem.WriteAllText("C:\Temp\Pippo.txt", str, False)
                Throw ex
            End Try

            localReport.Dispose()

            Return _r
        End Function

        Private Sub CaricaSottoreport(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
            Dim dsLambda As String
            For Each ds As String In e.DataSourceNames
                dsLambda = ds
                e.DataSources.Add(_ReportDataSources.Find(Function(s) s.Name = dsLambda))
            Next
        End Sub
        Private Function TraduzioneReport(xmldoc As XmlDocument) As XmlDocument
            Dim doc As XDocument = XDocument.Load(New XmlNodeReader(xmldoc))
            For Each element As XElement In doc.Descendants(XName.Get("Value", "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition"))

                Dim _attribute As XAttribute = element.Attribute(XName.Get("LocID", "http://schemas.microsoft.com/SQLServer/reporting/reportdesigner"))

                If (_attribute IsNot Nothing) Then

                    Dim translatedValue As String = Resources.Reports.ResourceManager.GetString(_attribute.Value)
                    element.Value = If(String.IsNullOrEmpty(translatedValue), element.Value, translatedValue)
                End If
            Next
            Using xmlReader As XmlReader = doc.CreateReader()

                xmldoc.Load(xmlReader)
            End Using
            Return xmldoc
        End Function


     
#End Region





#Region "Metodi"
        Public Shared Function ListaStati(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable = ModelloDocumentoController.getStati(_IdDocumento)
            Return dt
        End Function
        Public Shared Function CaricaDocumento(ByVal DM As DataManager, ByVal _Documento As Documento, ByVal _StrSql As String) As Documento
            If _Documento Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                If DT.Rows.Count > 0 Then
                    _Documento.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
                DT.Dispose()
            End If
            Return _Documento
        End Function
#End Region

#Region "Shared"
        Public Shared Function Ricerca(ByVal _Documento As Documento) As System.Collections.Generic.List(Of Documento)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of Documento)
            Try

                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select distinct  MD.Descrizione,MD.Nome,DS.Stato,D.*")
                _StrSql.Append("  from")
                _StrSql.Append("  DatiDocumenti D with(nolock) ")
                _StrSql.Append(" INNER JOIN DocumentiStati DS  with(nolock) ON DS.IDStatoDocumento=D.IDStatoDocumento")
                _StrSql.Append("  INNER JOIN Documenti MD  with(nolock) ON D.IDDocumento=MD.IDDocumento")
                _StrSql.Append("  INNER JOIN SicurezzaDocumenti SD  with(nolock) ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append("  INNER JOIN AutorizzazioniDocumenti ASD  with(nolock) ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & _Documento.IDUtente)
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append("  LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _Documento.IDUtente)
                _StrSql.Append("  Where DS.Stato='Aperta'")
                _StrSql.Append(" order by D.IDDocumento")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New Documento
                    _Doc.GetOggetto(Dr)
                    Dim _ModDoc As New ModelloDocumento
                    _ModDoc.GetOggetto(Dr)
                    _Doc.ModelloDocumento = _ModDoc
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function
        Public Shared Function RicercaDocumenti(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Documento)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Documento)
            Dim _Documento As Documento

            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select distinct")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" DD.*,D.nome,DS.Stato")
            _StrSql.Append(" from")
            _StrSql.Append(" DatiDocumenti DD with(nolock) ")
            _StrSql.Append(" INNER JOIN Documenti D  with(nolock) ON DD.IDDocumento=D.IDDocumento ")
            _StrSql.Append(" inner join (")
            _StrSql.Append(" select distinct SD.IDDocumento")
            _StrSql.Append(" from ")
            _StrSql.Append(" SicurezzaDocumenti SD with(nolock) ")
            _StrSql.Append(" inner join (")
            _StrSql.Append(" select distinct AD.IDSicurezzaDocumento")
            _StrSql.Append(" from ")
            _StrSql.Append(" AutorizzazioniDocumenti AD  with(nolock) ")
            _StrSql.Append(" inner join (")
            _StrSql.Append(" Select  distinct idruoloOrganizzativo")
            _StrSql.Append(" from RuoliOrganizzativi_Utenti ROU  with(nolock) ")
            _StrSql.Append(" where ROU.idutente=" & _IDUtente)
            _StrSql.Append(" union ")
            _StrSql.Append(" Select  distinct idruoloOrganizzativo")
            _StrSql.Append(" from UtentiCommittenti UC  with(nolock) ")
            _StrSql.Append(" Inner join RuoliOrganizzativi_Ruoli ROR  with(nolock) ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _IDUtente)
            _StrSql.Append(" ) ruoli on ad.IDRuoloOrganizzativo=Ruoli.IDRuoloOrganizzativo")
            _StrSql.Append(" where Visualizza=1 ")
            _StrSql.Append(" ) aut on sd.IDSicurezzaDocumento=aut.IDSicurezzaDocumento ")
            _StrSql.Append(" ) sic on d.iddocumento=sic.iddocumento")
            _StrSql.Append(" LEFT OUTER JOIN DocumentiStati DS  with(nolock) ON DD.IDStatoDocumento=DS.IDStatoDocumento")
            _StrSql.Append(" where")
            _StrSql.Append(" 1=1")

            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "IDTipologia".ToLower
                        _StrSql.Append(" AND DD.IDDocumento=" & _HashTable(Prop).ToString & "")
                    Case "Parametro1".ToLower
                        _StrSql.Append(" AND DD.IDDocumento=" & _HashTable(Prop).ToString & "")
                    Case "Numero".ToLower
                        _StrSql.Append(" AND DD.Numero='" & _HashTable(Prop).ToString & "'")
                    Case "Anno".ToLower
                        _StrSql.Append(" AND DD.Anno=" & _HashTable(Prop).ToString & "")
                    Case "ID".ToLower
                        _StrSql.Append(" AND DD.IDDatiDocumento=" & _HashTable(Prop).ToString & "")
                    Case "IDStato".ToLower
                        _StrSql.Append(" AND DD.IDStatoDocumento=" & _HashTable(Prop).ToString)
                End Select
            Next
            _StrSql.Append(" Order By DataDocumento desc")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _Documento = New Documento
                _Documento.GetOggetto(dr)
                '_TipoWorkFlow.IDUtente = _IDUtente
                l.Add(_Documento)
            Next

            Return l
        End Function
        'Public Shared Function GetListaFibonacci(ByVal StrSql As String, ByVal Oggetto As String) As List(Of Documento)
        '    Dim Lista As List(Of Documento) = Nothing
        '    Dim DM As New DataManager
        '    Try
        '        Dim _TipoDoc As Type = Type.GetType(Oggetto)
        '        Dim DT As DataTable = DM.GetDataTable(StrSql)
        '        Lista = New List(Of Documento)
        '        For Each DR As DataRow In DT.Rows
        '            Dim _Documento As Documento = DirectCast(Activator.CreateInstance(_TipoDoc), Documento)
        '            _Documento.GetOggetto(DR)
        '            Lista.Add(_Documento)
        '        Next

        '    Catch ex As Exception
        '    Finally
        '        DM.Dispose()
        '    End Try
        '    Return Lista
        'End Function
#End Region

        Public Shared Function getDataOperazione(ByVal IDDatiDocumento As Integer) As Date?
            Dim DM As New DataManager
            Try
                Return getDataOperazione(DM, IDDatiDocumento)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return Nothing
        End Function
        Public Shared Function getDataOperazione(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer) As Date?
            Dim DT As DataTable = DM.GetDataTable("select DataOperazione from DatiDocumenti where IDDatiDocumento=" & IDDatiDocumento)
            If DT.Rows.Count = 0 Then
                Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Return If(DT.Rows(0)("DataOperazione") Is DBNull.Value, Nothing, DT.Rows(0)("DataOperazione"))
            End If
        End Function
    End Class
End Namespace
