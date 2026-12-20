
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.RichiestaISVAP
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports Microsoft.Reporting.WinForms
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class RichiestaISVAPController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdRichiestaISVAP As Integer?) As RichiestaISVAP
            Dim _RichiestaISVAP As RichiestaISVAP = Nothing
            Dim Dm As New DataManager
            Try
                _RichiestaISVAP = getOggetto(Dm, IdRichiestaISVAP)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _RichiestaISVAP
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdRichiestaISVAP As Integer?) As RichiestaISVAP
            Dim _StrSql As StringBuilder
            Dim _RichiestaISVAP As RichiestaISVAP = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append(" select r.* ")
                _StrSql.Append(" ,p.Numero ")
                _StrSql.Append(" ,p.Anno ")
                _StrSql.Append(" ,DataSinistro=convert(date,p.DataCreazione) ")
                _StrSql.Append(" ,p.SiglaProvincia as Provincia ")
                _StrSql.Append(" ,p.Comune ")
                _StrSql.Append(" ,p.IndirizzoIncidente ")
                _StrSql.Append(" ,EnteGestore=(select top 1 vfp.Nominativo from VistaFornitoriPratiche vfp where vfp.Codice='Enti' and vfp.Cancellato=0 and vfp.IDDatiDocPratica=r.IDDatiDocPratica and vfp.IDTipoIntervento is null) ")
                _StrSql.Append(" ,Targa=vp.Targa ")
                _StrSql.Append(" from RichiesteISVAP  r ")
                _StrSql.Append(" inner join VistaPratiche p on r.IDDatiDocPratica=p.IDDatiDocumento ")
                _StrSql.Append(" inner join VistaVeicoliPratiche vp on r.IDDatiDocPratica=vp.IDDatiDocPratica and r.idveicolo=vp.IDVeicolo ")
                _StrSql.Append(" Where r.IdRichiestaISVAP=" & IdRichiestaISVAP.ToString)


                _RichiestaISVAP = New RichiestaISVAP
                _RichiestaISVAP.ID = IdRichiestaISVAP
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _RichiestaISVAP.GetOggetto(DR)

                Else
                    Throw New GretaEasyEccezione("RichiestaISVAP non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _RichiestaISVAP
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RichiestaISVAP As RichiestaISVAP) As RichiestaISVAP
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _RichiestaISVAP.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM RichiesteISVAP Where IDRichiestaISVAP=" & _RichiestaISVAP.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _RichiestaISVAP.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _RichiestaISVAP = Inserisci(DM, _RichiestaISVAP)
                End If
            End If
            Return _RichiestaISVAP
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _RichiestaISVAP As RichiestaISVAP) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _RichiestaISVAP As RichiestaISVAP) As RichiestaISVAP
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _RichiestaISVAP.IdUtenteCreazione.HasValue Then _RichiestaISVAP.IdUtenteCreazione = _RichiestaISVAP.IDUtente
                If Not _RichiestaISVAP.DataCreazione.HasValue Then _RichiestaISVAP.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM RichiesteISVAP Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _RichiestaISVAP.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _RichiestaISVAP.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _RichiestaISVAP
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetRichiesteISVAP(ByVal _IDUtente As Integer?) As List(Of RichiestaISVAP)
            Dim Dm As New DataManager
            Dim _List As List(Of RichiestaISVAP) = Nothing
            Try
                _List = RichiestaISVAPController.GetRichiesteISVAP(Dm, _IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetRichiesteISVAP(ByVal Dm As DataManager, ByVal _IDUtente As Integer?) As List(Of RichiestaISVAP)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@IDUtente", _IDUtente))
            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetRichiesteISVAP", ht)

            Return RichiestaISVAPController.GetLista(dt)
        End Function
        Private Shared Function GetLista(ByVal dt As DataTable) As List(Of RichiestaISVAP)
            Dim _RichiesteISVAP As New List(Of RichiestaISVAP)
            Dim _RichiestaISVAP As RichiestaISVAP

            For Each DR As DataRow In dt.Rows
                _RichiestaISVAP = New RichiestaISVAP
                _RichiestaISVAP.GetOggetto(DR)
                _RichiestaISVAP.Pratica.GetOggetto(DR)
                _RichiesteISVAP.Add(_RichiestaISVAP)
            Next

            Return _RichiesteISVAP
        End Function
        Public Shared Function GetRichiesteISVAPPerPratica(ByVal Dm As DataManager, ByVal _IDDatiDocPratica As Integer) As List(Of RichiestaISVAP)
            Dim l As New List(Of RichiestaISVAP)
            Dim sqlstr As New StringBuilder
            sqlstr.Append("SELECT * FROM RichiesteISVAP where IdDatiDocPratica=" & _IDDatiDocPratica)
            Dim dt As DataTable = Dm.GetDataTable(sqlstr.ToString)
            For Each dr As DataRow In dt.Rows
                Dim r As New RichiestaISVAP
                r.GetOggetto(dr)
                l.Add(r)
            Next
            Return l
        End Function
#End Region

        'Public GetConve As IEnumerable(Of RichiestaISVAP) = From conv In GetRichiesteISVAP()

        Public Shared Function RicercaRichiesteISVAP(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of RichiestaISVAP)
            Dim _StrSql As New StringBuilder
            '_StrSql.Append("select ")
            'If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            '_StrSql.Append(" * from RichiesteISVAP ")
            '_StrSql.Append(" where 1=1 ")
            'For Each Prop As String In _HashTable.Keys
            '    Select Case Prop.ToLower
            '        Case "NumeroRichiestaISVAP".ToLower
            '            _StrSql.Append(" AND NumeroRichiestaISVAP like '%" & _HashTable(Prop).ToString & "%'")
            '        Case "DescrizioneRichiestaISVAP".ToLower
            '            _StrSql.Append(" AND DescrizioneRichiestaISVAP like '%" & _HashTable(Prop).ToString & "%'")
            '        Case "DataScadenzaDal".ToLower
            '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaDal AS FLOAT)) AS DATETIME) >= '" & _HashTable(Prop).ToString & "'")
            '        Case "DataScadenzaAl".ToLower
            '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaAl AS FLOAT)) AS DATETIME) <= '" & _HashTable(Prop).ToString & "'")
            '    End Select
            'Next
            '_StrSql.Append(" Order by NumeroRichiestaISVAP")
            Dim dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            Return RichiestaISVAPController.GetLista(dt)

        End Function

        Public Shared Function CreaESpedisciRichiestaIsvap(ByVal DM As DataManager, ByVal _RichiestaISVAP As RichiestaISVAP) As Risorsa

            Dim _Destinatario As New Persona
            _Destinatario.Cognome = "CONSAP S.p.A. - Centro di Informazioni Italiano"
            Dim c As New Contatto
            c.Valore = "0685796270"
            c.TipoContatto.Codice = "Fax"
            c.Predefinito = True
            _Destinatario.Contatti.Add(c)


            Dim Report As String = "LetteraRichiestaISVAP"
            Dim _Stampa As New Oggetti.Supporto.Stampa
            _Stampa.Risorsa.NomeFile = Report & "_" & _RichiestaISVAP.Pratica.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = _RichiestaISVAP.ID.ToString
            _Stampa.Risorsa.Chiave2 = _RichiestaISVAP.IDUtente.ToString
            _Stampa.Risorsa.Chiave3 = Report
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 0
            Dim d As New Controller.DocumentoController
            Dim l As New List(Of RichiestaISVAP)
            l.Add(_RichiestaISVAP)
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, New ReportDataSource("RichiestaISVAP", l), Report & ".rdlc", False, True)

            'My.Computer.FileSystem.WriteAllBytes("C:\temp\a.pdf", _Stampa.Risorsa.ByteData, False)


            Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, _RichiestaISVAP.IDUtente, _RichiestaISVAP.Pratica.ID)
            Dim _Elem As New ElementoFascicolo
            _Elem.Chiave = "RichiestaISVAP"
            _Elem.Descrizione = "Richiesta"
            _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Elem.Risorsa = New Risorsa
            _Elem.Risorsa.ByteData = _Stampa.Risorsa.ByteData
            _Elem.Risorsa.NomeFile = Report & "_" & _RichiestaISVAP.Pratica.ID.ToString & ".pdf"
            _Elem.IDDatiDocumento = _RichiestaISVAP.Pratica.ID
            _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
            _Fascicolo.ElementiFascicolo.Add(_Elem)
            FascicoloController.Aggiorna(DM, _Fascicolo)




            Dim _Messaggio As New Messaggio
            _Messaggio.IDUtente = _RichiestaISVAP.IDUtente
            _Messaggio.Mittente.ID = _RichiestaISVAP.IDUtente
            _Messaggio.Committente.ID = 1
            _Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.RichiestaISVAP
            _Messaggio.IDOggettoInviante = _RichiestaISVAP.ID


            Dim Allegati As New List(Of Risorsa)
            Allegati.Add(_Stampa.Risorsa)

            Dim _Spedizione As Spedizione = New Spedizione(SAApplication.Oggetti.Comunicazioni.Spedizione.TipiInvio.Fax, "Richiesta pratica n. " & _RichiestaISVAP.Pratica.Numero, "", _Destinatario, Allegati)

            _Messaggio.Spedizioni.Add(_Spedizione)
            MessaggioController.Aggiorna(DM, _Messaggio)

            Return _Stampa.Risorsa
        End Function

    End Class
End Namespace