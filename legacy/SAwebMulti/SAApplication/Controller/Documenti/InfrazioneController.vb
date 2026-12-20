Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow

Namespace Controller.Documenti

    Public Class InfrazioneController


#Region "Costruttori"
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As Infrazione
            Dim _Infrazione As New Infrazione
            _Infrazione.ModelloDocumento.Codice = Codice
            _Infrazione = DocumentoController.getOggetto(IDUtente, IDCommittente, _Infrazione)
            Return _Infrazione
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Infrazione
            Dim _Infrazione As New Infrazione
            _Infrazione.ModelloDocumento.Codice = "Infrazione"
            _Infrazione = DocumentoController.getOggetto(IDUtente, IDCommittente, _Infrazione)
            Return _Infrazione
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Infrazione
            Dim _StrSql As StringBuilder
            Dim _Infrazione As New Infrazione
            _Infrazione.ID = IDDatiDocumento
            _Infrazione = DocumentoController.getOggetto(DM, _Infrazione, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select *")
                _StrSql.Append(" from")
                _StrSql.Append(" Infrazioni i ")
                _StrSql.Append(" inner join vistafornitori f on i.idfornitore=f.idfornitore ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Infrazione.GetOggetto(DT.Rows(0))
                    _Infrazione.Fornitore.GetOggetto(DT.Rows(0))
                    _Infrazione.Fornitore.Persona.GetOggetto(DT.Rows(0))
                    _Infrazione.DettagliInfrazione = DettaglioInfrazioneController.GetDettagliInfrazione(_Infrazione.ID, Nothing).FindAll(Function(f) f.Infrazione.ID.HasValue)
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Infrazione
        End Function
#End Region


#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Infrazione As Infrazione) As Infrazione
            Dim _StrSql As StringBuilder
            Try
                _Infrazione = DocumentoController.Inserisci(DM, _Infrazione)
                _Infrazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Infrazioni where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Infrazione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                For Each _Dettaglio As DettaglioInfrazione In _Infrazione.DettagliInfrazione
                    _Dettaglio.Infrazione = _Infrazione
                    _Dettaglio.IdUtenteCreazione = _Infrazione.IDUtente
                    _Dettaglio.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Dettaglio.IdUtente = _Infrazione.IDUtente
                    _Dettaglio.DataOperazione = _Infrazione.DataOperazione
                    DettaglioInfrazioneController.Aggiorna(DM, _Dettaglio)
                Next

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _Infrazione
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Infrazione As Infrazione, ByVal _SalvaInBozza As Boolean) As Infrazione
            Dim _StrSql As StringBuilder
            If _Infrazione.ID > 0 Then

                If _Infrazione.DettagliInfrazione.FindAll(Function(d) Not d.Cancellato AndAlso d.AccettazioneGiustificazione.HasValue AndAlso d.AccettazioneGiustificazione).Count = _Infrazione.DettagliInfrazione.FindAll(Function(d) Not d.Cancellato).Count Then
                    _Infrazione.IDStato = ModelloDocumentoController.getStato(_Infrazione.ModelloDocumento.ID, "3")
                    WorkFlowController.EliminaProcessi(DM, _Infrazione.IDUtente, _Infrazione.ID)
                End If

                _Infrazione = DocumentoController.Aggiorna(DM, _Infrazione)
                _Infrazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Infrazioni where IDDatiDocumento=" & _Infrazione.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Infrazione.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                    For Each _Dettaglio As DettaglioInfrazione In _Infrazione.DettagliInfrazione
                        _Dettaglio.Infrazione = _Infrazione
                        If Not _Dettaglio.IdUtenteCreazione.HasValue Then _Dettaglio.IdUtenteCreazione = _Infrazione.IDUtente
                        If Not _Dettaglio.DataCreazione.HasValue Then _Dettaglio.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Dettaglio.IdUtente = _Infrazione.IDUtente
                        _Dettaglio.DataOperazione = _Infrazione.DataOperazione
                        DettaglioInfrazioneController.Aggiorna(DM, _Dettaglio)
                    Next



                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _Infrazione = Inserisci(DM, _Infrazione)
            End If
            Return _Infrazione


        End Function


        Public Shared Function Ricerca(ByVal _Infrazione As Infrazione) As System.Collections.Generic.List(Of Infrazione)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of Infrazione)
            Try
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select distinct  MD.Descrizione,MD.Nome,DS.Stato,D.*,P.*,u.Cognome+isnull(' '+Nome,'') as Beneficiario")
                _StrSql.Append("  from")
                _StrSql.Append("  DatiDocumenti D")
                _StrSql.Append(" INNER JOIN Infrazioni P On D.IDDatiDocumento=P.IDDatiDocumento")
                _StrSql.Append(" left outer JOIN Fornitori f On p.IDFornitore=f.IDFornitore")
                _StrSql.Append(" left outer JOIN Utenti u On f.IDUtente=u.IDUtente")
                _StrSql.Append(" INNER JOIN DocumentiStati DS ON DS.IDStatoDocumento=D.IDStatoDocumento")
                _StrSql.Append("  INNER JOIN Documenti MD ON D.IDDocumento=MD.IDDocumento")
                _StrSql.Append("  INNER JOIN SicurezzaDocumenti SD ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append("  INNER JOIN AutorizzazioniDocumenti ASD ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & _Infrazione.IDUtente)
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append("  LEFT OUTER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _Infrazione.IDUtente)
                _StrSql.Append("  Where 1=1")
                If Not String.IsNullOrEmpty(_Infrazione.Stato) Then
                    _StrSql.Append("  AND DS.Stato='" & _Infrazione.Stato & "'")
                End If
                _StrSql.Append(" order by D.IDDocumento")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New Infrazione
                    _Doc.GetOggetto(Dr)
                    Dim _ModDoc As New ModelloDocumento
                    _ModDoc.GetOggetto(Dr)
                    _Doc.ModelloDocumento = _ModDoc
                    _Doc.DettagliInfrazione = DettaglioInfrazioneController.GetDettagliInfrazione(_Doc.ID, Nothing)
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function



        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Infrazione As Infrazione, ByVal _Stampa As Stampa) As Stampa

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _Infrazione.ID)
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaInfrazione", _par)

            _DS.Tables(0).TableName = "Infrazione"
            _Stampa.Risorsa.Chiave1 = _Infrazione.ModelloDocumento.Committente.ID.ToString
            _Stampa.Risorsa.Chiave2 = _Infrazione.ID.ToString
            _Stampa.Risorsa.Chiave3 = "0"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)

            Return _Stampa

        End Function
#End Region


#Region "MetodiRicerca"
        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _Infrazione As Infrazione = InfrazioneController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_Infrazione.ModelloDocumento.ID)
        End Function

        Public Shared Function GetInfrazioneAttiva(ByVal IDFornitore As Integer?) As Infrazione
            Dim dm As New DataManager
            Dim _Infrazione As Infrazione
            Try
                _Infrazione = GetInfrazioneAttiva(dm, IDFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Return _Infrazione
        End Function
        Public Shared Function GetInfrazioneAttiva(ByVal DM As DataManager, ByVal IDFornitore As Integer?) As Infrazione
            Dim _StrSql As StringBuilder
            Dim _Infrazione As Infrazione = Nothing
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" Infrazioni i ")
                _StrSql.Append(" inner join vistadocumenti d on i.iddatidocumento=d.iddatidocumento ")
                _StrSql.Append(" Where i.idfornitore=" & IDFornitore.ToString)
                _StrSql.Append(" and d.cancellato=0")
                _StrSql.Append(" and d.codicestato<>'3'")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Infrazione = New Infrazione
                    _Infrazione.GetOggetto(DT.Rows(0))
                    _Infrazione.DettagliInfrazione = DettaglioInfrazioneController.GetDettagliInfrazione(_Infrazione.ID, Nothing)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Infrazione
        End Function

        Public Shared Sub GestioneRitardo(ByVal DM As DataManager, ByVal _InterventoPratica As InterventoPratica)

            
            If Not _InterventoPratica.IDDatiDocInfrazione.HasValue Then
                Dim _DettagliInfrazione As New List(Of DettaglioInfrazione)
                Dim _DettaglioInfrazione As DettaglioInfrazione = DettaglioInfrazioneController.GetDettaglioInfrazione(DM, _InterventoPratica.IDFornitore, "Rit")

                _DettaglioInfrazione.Pratica.ID = _InterventoPratica.IDPratica
                _DettagliInfrazione.Add(_DettaglioInfrazione)
                GeneraInfrazione(DM, _InterventoPratica.IdUtente, _InterventoPratica.IDFornitore, _DettagliInfrazione)
            End If
        End Sub

        Public Shared Function GeneraInfrazione(ByVal dm As DataManager, ByVal IDUtente As Integer?, ByVal IDFornitore As Integer?, ByVal _DettagliInfrazione As List(Of DettaglioInfrazione)) As Infrazione

            'Cerco l'eventuale pratica di infrazione ancora attiva per il CLO
            Dim _Infrazione As Oggetti.Documenti.Infrazione = InfrazioneController.GetInfrazioneAttiva(IDFornitore)
            Dim _DettaglioInfrazione As New DettaglioInfrazione

            If _Infrazione Is Nothing Then
                _Infrazione = New Oggetti.Documenti.Infrazione
                Dim _ModelloDocumento As New ModelloDocumento
                _Infrazione.Fornitore = FornitoreController.getOggetto(IDFornitore)
                _ModelloDocumento = New ModelloDocumento
                _Infrazione.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Infrazione.IdUtenteCreazione = IDUtente
                _Infrazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Infrazione.IDUtente = IDUtente
                _Infrazione.DettagliInfrazione = _DettagliInfrazione
                _Infrazione = CreaInfrazione(dm, _Infrazione)
            Else
                'gestione Sanzione
                _Infrazione.DettagliInfrazione = _DettagliInfrazione
                _Infrazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Infrazione.IDUtente = IDUtente
                _Infrazione = InfrazioneController.Aggiorna(dm, _Infrazione, True)
            End If

            Return _Infrazione

        End Function
        Private Shared Function CreaInfrazione(ByVal dm As DataManager, ByVal _Infrazione As Oggetti.Documenti.Infrazione) As Oggetti.Documenti.Infrazione

            Dim _TipoWorkflow As TipoWorkFlow = TipoWorkFlowController.GetOggetto(_Infrazione.IDUtente, "Infrazione", 1)

            Dim _WorkFlow As New WorkFlow
            Dim _Nastro As NastroController


            _WorkFlow.TipoWorkFlow = _TipoWorkflow
            _WorkFlow.IDTipoWorkFlow = _TipoWorkflow.ID
            _WorkFlow.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

            _Infrazione.ModelloDocumento = ModelloDocumentoController.getOggetto(dm, _Infrazione.IDUtente, 1, "Infrazione")
            _Infrazione = InfrazioneController.Aggiorna(dm, _Infrazione, False)

            If _WorkFlow.TipoWorkFlow.TempoMassimo.HasValue AndAlso _WorkFlow.TipoWorkFlow.TempoMassimo > 0 Then
                _WorkFlow.DataScadenza = DateAdd(DateInterval.Hour, CDbl(_WorkFlow.TipoWorkFlow.TempoMassimo), Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
            End If
            _WorkFlow.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
            _WorkFlow = WorkFlowController.Aggiorna(dm, _WorkFlow)

            _Nastro = New NastroController(dm, _Infrazione.IDUtente, _WorkFlow, _Infrazione)
            _Nastro.IniziaProcesso(_Infrazione.IDUtente, False)

            _Infrazione.Inserito = True
            _Infrazione = InfrazioneController.Aggiorna(dm, _Infrazione, True)

            Return _Infrazione

        End Function


#End Region

    End Class
End Namespace