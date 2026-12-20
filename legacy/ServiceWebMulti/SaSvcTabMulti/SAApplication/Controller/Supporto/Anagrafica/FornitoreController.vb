Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti


Namespace Controller.Supporto.Anagrafica

    Public Class FornitoreController
#Region "Costruttori"

        Public Shared Function getOggetto(ByVal IdFornitore As Integer?) As Fornitore
            Dim Dm As New DataManager
            Dim _Fornitore As Fornitore = Nothing
            Try
                _Fornitore = getOggetto(Dm, IdFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try

            Return _Fornitore

        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDFornitore As Integer?) As Fornitore
            Dim _StrSql As StringBuilder
            Dim _Fornitore As Fornitore = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select f.*,tf.*,u.Nome,u.Cognome,cff.IdFornitoreCollegato")
                _StrSql.Append(" from Fornitori f")
                _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore")
                _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
                _StrSql.Append(" left outer join CollegamentiFornitoriFornitori cff on f.IdFornitore=cff.IdFornitore")

                _StrSql.Append(" Where f.IDFornitore=" & IDFornitore.ToString)
                _StrSql.Append(" and isnull(cancellato,0)=0 and f.IDFornitore=" & IDFornitore.ToString)


                _Fornitore = New Fornitore
                _Fornitore.ID = IDFornitore
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Fornitore.GetOggetto(DR)

                    ' _Fornitore.Dotazioni = FornitoreController.GetListDotazioni(DM, _Fornitore)
                    '_Fornitore.Zone = FornitoreController.GetListZone(DM, _Fornitore)
                    _Fornitore.Persona = PersonaController.getOggetto(DM, _Fornitore.Persona.ID)
                    _Fornitore.Allegati = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "FileFornitore", "0")
                    _Fornitore.AllegatiDeleghe = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                    _Fornitore.ContrattiConvenzione = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "ContrattoConvenzione", "0")
                    If _Fornitore.IDTariffario.HasValue Then _Fornitore.Tariffari = TariffarioController.GetTariffari(_Fornitore.IDTariffario, Tariffario.Tipologie.Tariffario)

                Else
                    Throw New GretaEasyEccezione("Fornitore non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Fornitore
        End Function

        Public Shared Function getOggettoDaUtente(ByVal _IDPersonaFornitore As Integer?) As Fornitore

            Dim DM As New DataManager
            Dim _Fornitore As Fornitore = Nothing
            Try
                _Fornitore = getOggettoDaUtente(DM, _IDPersonaFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Fornitore
        End Function
        Public Shared Function getOggettoDaUtente(ByVal DM As DataManager, ByVal _IDPersonaFornitore As Integer?) As Fornitore
            Dim _StrSql As StringBuilder
            Dim _Fornitore As Fornitore = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                _StrSql = New StringBuilder("SELECT distinct f.*,VI.* FROM VistaFornitori F")
                _StrSql.Append(" left outer JOIN VistaIndirizzi VI ON F.IDIndirizzoRecapito=VI.IDIndirizzo")
                _StrSql.Append(" Where f.IDUtente=" & _IDPersonaFornitore)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Fornitore = New Fornitore
                    _Fornitore.GetOggetto(DT.Rows(0))
                    _Fornitore.Persona.GetOggetto(DT.Rows(0))
                    _Fornitore.Persona.IndirizzoResidenza.GetOggetto(DT.Rows(0))
                    _Fornitore.Allegati = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "FileFornitore", "0")
                    _Fornitore.AllegatiDeleghe = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                    _Fornitore.ContrattiConvenzione = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "ContrattoConvenzione", "0")

                Else
                    Throw New GretaEasyEccezione("Fornitore non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If

            End If
            Return _Fornitore
        End Function

        Public Shared Function getOggettoDaUtente(ByVal _IDPersonaFornitore As Integer?, Codice As String) As Fornitore

            Dim DM As New DataManager
            Dim _Fornitore As Fornitore = Nothing
            Try
                _Fornitore = getOggettoDaUtente(DM, _IDPersonaFornitore, Codice)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Fornitore
        End Function
        Public Shared Function getOggettoDaUtente(ByVal DM As DataManager, ByVal _IDPersonaFornitore As Integer?, Codice As String) As Fornitore
            Dim _StrSql As StringBuilder
            Dim _Fornitore As Fornitore = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                _StrSql = New StringBuilder("SELECT distinct f.*,VI.* FROM VistaFornitori F")
                _StrSql.Append(" left outer JOIN VistaIndirizzi VI ON F.IDIndirizzoRecapito=VI.IDIndirizzo")
                _StrSql.Append(" Where f.IDUtente=" & _IDPersonaFornitore)
                _StrSql.Append(" AND f.CodiceTipoFornitore='" & Codice & "'")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Fornitore = New Fornitore
                    _Fornitore.GetOggetto(DT.Rows(0))
                    _Fornitore.Persona.GetOggetto(DT.Rows(0))
                    _Fornitore.Persona.IndirizzoResidenza.GetOggetto(DT.Rows(0))
                    _Fornitore.Allegati = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "FileFornitore", "0")
                    _Fornitore.AllegatiDeleghe = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                Else
                    Throw New GretaEasyEccezione("Fornitore non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If

            End If
            Return _Fornitore
        End Function

        Public Shared Function getOggettoDaUtente(ByVal _IDPersonaFornitore As Integer?, Codice As String, ByVal _abilitato As Boolean?) As Fornitore
            'ae: funzione fatta per poter pescare solo i Fornitori ABILITATI
            Dim _StrSql As StringBuilder
            Dim _Fornitore As Fornitore = Nothing

            Using DM As New DataManager

                _StrSql = New StringBuilder("SELECT distinct f.*,VI.* FROM VistaFornitori F")
                _StrSql.Append(" left outer JOIN VistaIndirizzi VI ON F.IDIndirizzoRecapito=VI.IDIndirizzo")
                _StrSql.Append(" Where f.IDUtente=" & _IDPersonaFornitore)
                _StrSql.Append(" AND f.CodiceTipoFornitore='" & Codice & "'")
                If _abilitato IsNot Nothing Then
                    If _abilitato Then
                        _StrSql.Append(" and f.abilitato=1")
                    Else
                        _StrSql.Append(" and f.abilitato=0")
                    End If

                End If
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Fornitore = New Fornitore
                    _Fornitore.GetOggetto(DT.Rows(0))
                    _Fornitore.Persona.GetOggetto(DT.Rows(0))
                    _Fornitore.Persona.IndirizzoResidenza.GetOggetto(DT.Rows(0))
                    _Fornitore.Allegati = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "FileFornitore", "0")
                    _Fornitore.AllegatiDeleghe = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                Else
                    Throw New GretaEasyEccezione("Fornitore non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If

            End Using

            Return _Fornitore
        End Function
#End Region

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As Fornitore
            Dim _StrSql As StringBuilder
            If (_Fornitore.ID > 0 AndAlso Not _Fornitore.IDPratica.HasValue) OrElse _Fornitore.IDCollegamentoPraticaFornitore.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    If _Fornitore.Tariffari.Count > 0 Then
                        If Not _Fornitore.IDTariffario.HasValue Then
                            Dim _tar As New Tariffario(Tariffario.Tipologie.Tariffario)
                            _tar.Descrizione = _Fornitore.Persona.Denominazione
                            _tar.DataInizio = Now
                            _tar.IdUtente = _Fornitore.IDUtente
                            _tar.DataOperazione = Now
                            _tar = TariffarioController.Aggiorna(DM, _tar)
                            _Fornitore.IDTariffario = _tar.ID
                        End If
                        For Each _t As Tariffario In _Fornitore.Tariffari
                            _t.Tipologia = Tariffario.Tipologie.DettaglioTariffario
                            _t.IDTariffario = _Fornitore.IDTariffario
                            _t.IdUtente = _Fornitore.IDUtente
                            _t.DataOperazione = Now
                            _t = TariffarioController.Aggiorna(DM, _t)
                        Next
                    End If

                    If Not _Fornitore.IDPratica.HasValue Then
                        _Fornitore.Persona = PersonaController.Aggiorna(DM, _Fornitore.Persona)
                        _StrSql = New StringBuilder("SELECT * FROM Fornitori Where IDFornitore=" & _Fornitore.ID)
                    Else
                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheFornitori Where IDCollegamentoPraticaFornitore=" & _Fornitore.IDCollegamentoPraticaFornitore)
                    End If



                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        If GestioneOgetti.NothingOrMinValue(_Fornitore.ID) OrElse _Fornitore.CancellaCollegamentoPraticaFornitore Then
                            DR.Delete()
                        Else
                            DR = _Fornitore.PutOggetto(DR)
                        End If
                        DM.UpdateDataTable(DT, _StrSql.ToString)

                    End If

                    If Not _Fornitore.IDPratica.HasValue Then

                        If _Fornitore.ServiziAggiuntivi IsNot Nothing Then
                            For Each _Servizio As ServizioAggiuntivo In _Fornitore.ServiziAggiuntivi
                                _Servizio.IDUtente = _Fornitore.IDUtente
                                _Servizio.DataOperazione = _Fornitore.DataOperazione
                                _Servizio.Fornitore = _Fornitore
                                _Servizio = ServizioAggiuntivoController.Aggiorna(DM, _Servizio)
                            Next
                        End If
                        If _Fornitore.DelegheIncasso IsNot Nothing Then
                            For Each _Delega As DelegaIncasso In _Fornitore.DelegheIncasso
                                _Delega.IDUtente = _Fornitore.IDUtente
                                _Delega.DataOperazione = _Fornitore.DataOperazione
                                _Delega.Fornitore = _Fornitore
                                _Delega = DelegaIncassoController.Aggiorna(DM, _Delega)
                            Next
                        End If

                        If _Fornitore.Contratti IsNot Nothing Then
                            For Each _Contratto As ContrattoFornitore In _Fornitore.Contratti
                                _Contratto.IDUtente = _Fornitore.IDUtente
                                _Contratto.DataOperazione = _Fornitore.DataOperazione
                                _Contratto.Fornitore = _Fornitore
                                _Contratto = ContrattoFornitoreController.Aggiorna(DM, _Contratto)
                            Next
                        End If

                        If _Fornitore.Richiami IsNot Nothing Then
                            For Each _Richiamo As RichiamoFornitore In _Fornitore.Richiami
                                _Richiamo.IDUtente = _Fornitore.IDUtente
                                _Richiamo.DataOperazione = _Fornitore.DataOperazione
                                _Richiamo.IDFornitore = _Fornitore.ID
                                _Richiamo = RichiamoFornitoreController.Aggiorna(DM, _Richiamo)
                            Next
                        End If

                        If _Fornitore.Rateizzazioni IsNot Nothing Then
                            For Each _Rateizzazione As RateizzazioneFornitore In _Fornitore.Rateizzazioni
                                _Rateizzazione.IDUtente = _Fornitore.IDUtente
                                _Rateizzazione.DataOperazione = _Fornitore.DataOperazione
                                _Rateizzazione.Fornitore.ID = _Fornitore.ID
                                _Rateizzazione = RateizzazioneFornitoreController.Aggiorna(DM, _Rateizzazione)
                            Next
                        End If
                        If _Fornitore.Liquidatori IsNot Nothing Then
                            For Each _Liquidatore As Liquidatore In _Fornitore.Liquidatori
                                _Liquidatore.IDUtente = _Fornitore.IDUtente
                                _Liquidatore.DataOperazione = _Fornitore.DataOperazione
                                _Liquidatore.Fornitore.ID = _Fornitore.ID
                                _Liquidatore = LiquidatoreController.Aggiorna(DM, _Liquidatore)
                            Next
                        End If

                        If _Fornitore.DocumentazioniAggiuntive IsNot Nothing Then
                            For Each _Documentazione As DocumentazioneAggiuntiva In _Fornitore.DocumentazioniAggiuntive
                                _Documentazione.IDUtente = _Fornitore.IDUtente
                                _Documentazione.DataOperazione = _Fornitore.DataOperazione
                                _Documentazione.Fornitore = _Fornitore
                                _Documentazione = DocumentazioneAggiuntivaController.Aggiorna(DM, _Documentazione)
                            Next
                        End If

                        If _Fornitore.Materiali IsNot Nothing Then
                            For Each _Materiale As Materiale In _Fornitore.Materiali
                                If _Materiale.Valore.HasValue Then
                                    _Materiale.IDUtente = _Fornitore.IDUtente
                                    _Materiale.DataOperazione = _Fornitore.DataOperazione
                                    _Materiale.IDFornitore = _Fornitore.ID
                                    _Materiale = MaterialeController.Aggiorna(DM, _Materiale)
                                End If
                            Next
                        End If
                        If _Fornitore.Dotazioni IsNot Nothing Then
                            For Each _Dotazione As Dotazione In _Fornitore.Dotazioni
                                _Dotazione.IDUtente = _Fornitore.IDUtente
                                _Dotazione.DataOperazione = _Fornitore.DataOperazione
                                _Dotazione.IDFornitore = _Fornitore.ID
                                _Dotazione = DotazioneController.Aggiorna(DM, _Dotazione)
                            Next
                            _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriDotazioni Where IDFornitore=" & _Fornitore.ID)
                            DT = DM.GetDataTable(_StrSql.ToString)
                            For Each DR As DataRow In DT.Rows
                                Dim IDDotazione As Integer = DR("IDDotazione")
                                Dim Index As Integer = -1
                                If _Fornitore.Dotazioni IsNot Nothing AndAlso _Fornitore.Dotazioni.Count > 0 Then
                                    Index = _Fornitore.Dotazioni.FindIndex(Function(Dot) Dot.ID = IDDotazione)
                                End If
                                If Index < 0 Then
                                    DR.Delete()
                                End If
                            Next
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                        End If

                        If _Fornitore.Veicoli IsNot Nothing Then
                            For Each _Veicolo As Veicolo In _Fornitore.Veicoli
                                _Veicolo.IdUtente = _Fornitore.IDUtente
                                _Veicolo.DataOperazione = _Fornitore.DataOperazione
                                _Veicolo.IDFornitore = _Fornitore.ID
                                _Veicolo = VeicoloController.Aggiorna(DM, _Veicolo)
                            Next
                            _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriVeicoli Where IDFornitore=" & _Fornitore.ID)
                            DT = DM.GetDataTable(_StrSql.ToString)
                            For Each DR As DataRow In DT.Rows
                                Dim IDVeicolo As Integer = DR("IDVeicolo")
                                Dim Index As Integer = -1
                                If _Fornitore.Veicoli IsNot Nothing AndAlso _Fornitore.Veicoli.Count > 0 Then
                                    Index = _Fornitore.Veicoli.FindIndex(Function(Dot) Dot.ID = IDVeicolo)
                                End If
                                If Index < 0 Then
                                    DR.Delete()
                                End If
                            Next
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                        End If

                        If _Fornitore.ListaPenne IsNot Nothing Then
                            Dim DTP As DataTable = DM.GetDataTable("select * from CollegamentoPenneFornitori where IDFornitore=" & _Fornitore.ID)
                            For Each _Penna As PennaFornitore In _Fornitore.ListaPenne

                                _Penna.IDFornitore = _Fornitore.ID
                                If _Penna.ID.HasValue Then
                                    Dim DRP() As DataRow = DTP.Select(" IDCollegamentoFornitorePenna=" & _Penna.ID)
                                    DRP(0) = _Penna.PutOggetto(DRP(0))
                                Else
                                    _Penna.IDUtente = _Fornitore.IDUtente
                                    _Penna.IdUtenteCreazione = _Fornitore.IDUtente
                                    _Penna.DataCreazione = Now
                                    Dim DRP As DataRow = DTP.NewRow
                                    DRP = _Penna.PutOggetto(DRP)
                                    DTP.Rows.Add(DRP)
                                End If
                            Next
                            For Each DR As DataRow In DTP.Rows
                                If DataUtility.EsisteCampoDBNonDBNull(DR, "IDCollegamentoFornitorePenna") Then
                                    Dim IDPenna As Integer = DR("IDCollegamentoFornitorePenna")
                                    Dim Index As Integer = -1
                                    If _Fornitore.ListaPenne IsNot Nothing AndAlso _Fornitore.ListaPenne.Count > 0 Then
                                        Index = _Fornitore.ListaPenne.FindIndex(Function(Dot) Dot.ID.HasValue AndAlso Dot.ID = IDPenna)
                                    End If
                                    If Index < 0 Then
                                        DR("IDUtenteCancellazione") = _Fornitore.IDUtente
                                        DR("DataCancellazione") = Now

                                    End If
                                End If

                            Next
                            DM.UpdateDataTable(DTP, "select * from CollegamentoPenneFornitori where IDFornitore=" & _Fornitore.ID)
                        End If

                        If Not _Fornitore.Allegati Is Nothing Then


                            _Fornitore = SetChiavi(_Fornitore)
                            For Each r As Risorsa In _Fornitore.Allegati
                                If r.DataCancellazione.HasValue Then
                                    RisorsaController.Elimina(r.ID)
                                Else
                                    r.Versione = 0
                                    r = RisorsaController.Aggiorna(r, False)
                                End If
                            Next
                        End If

                        If Not _Fornitore.AllegatiDeleghe Is Nothing Then


                            _Fornitore = SetChiaviDeleghe(_Fornitore)
                            For Each r As Risorsa In _Fornitore.AllegatiDeleghe
                                If r.DataCancellazione.HasValue Then
                                    RisorsaController.Elimina(r.ID)
                                Else
                                    r.Versione = 0
                                    r = RisorsaController.Aggiorna(r, False)
                                End If
                            Next
                        End If
                        If Not _Fornitore.ContrattiConvenzione Is Nothing Then
                            _Fornitore = SetChiaviContrattiConvenzione(_Fornitore)
                            For Each r As Risorsa In _Fornitore.ContrattiConvenzione
                                If r.DataCancellazione.HasValue Then
                                    RisorsaController.Elimina(r.ID)
                                Else
                                    r.Versione = 0
                                    r = RisorsaController.Aggiorna(r, False)
                                End If
                            Next
                        End If

                        If _Fornitore.TipoFornitore.Codice.ToLower <> "CLO".ToLower AndAlso _Fornitore.TipoFornitore.Codice.ToLower <> "Fe".ToLower AndAlso _Fornitore.Acconti IsNot Nothing Then
                            For Each _Acconto As Acconto In _Fornitore.Acconti
                                _Acconto.IdUtente = _Fornitore.IDUtente
                                _Acconto.DataOperazione = _Fornitore.DataOperazione
                                _Acconto.Fornitore.ID = _Fornitore.ID
                                _Acconto = AccontoController.Aggiorna(DM, _Acconto)
                            Next
                        End If





                        Select Case _Fornitore.TipoFornitore.Codice.ToLower
                            Case "Enti".ToLower, "Liq".ToLower, "CeLi".ToLower, "Per".ToLower
                            Case "CLO".ToLower
                                _Fornitore.Zone = GestioneTratte(DM, _Fornitore)
                            Case "Sup".ToLower, "VisConsap".ToLower
                                _Fornitore.Zone = GestioneRegioni(DM, _Fornitore)
                            Case "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                                'Porcata per gestire il Commerciale Di Benedetto Ermanno che ha la provincia di Roma ma non Roma e quindi deve essere gestito per Comune
                                ' e per il commerciale Di somma Giovanni che gestisce la provincia di Napoli ma non il comune di Napoli
                                ' aggiunto in data 09/10/2013 anche il commerciale FANTOZZI FERRUCCIO che sostituisce Di Benedetto Ermanno
                                'aggiunto in data 05/03/2014 per i commerciali Barbara Santangelo e  FANTOZZI FERRUCCIO
                                If _Fornitore.ID = 10297 OrElse _Fornitore.ID = 11463 OrElse _Fornitore.ID = 1363 OrElse _Fornitore.ID = 1710 Then
                                    _Fornitore.Zone = GestioneComuni(DM, _Fornitore)
                                Else
                                    _Fornitore.Zone = GestioneProvincie(DM, _Fornitore)
                                End If
                            Case Else
                                If _Fornitore.Zone IsNot Nothing AndAlso _Fornitore.Zone.Count > 0 Then
                                    _Fornitore.Zone = GestioneComuni(DM, _Fornitore)
                                End If
                        End Select
                    End If
                End If
            Else
                If Not _Fornitore.CancellaCollegamentoPraticaFornitore Then _Fornitore = Inserisci(DM, _Fornitore)
                '_Fornitore = Inserisci(DM, _Fornitore)
            End If
            Return _Fornitore
        End Function

        Private Shared Function GestioneTratte(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As List(Of Zona)
            Dim _StrSql As New StringBuilder("SELECT * FROM CollegamentiFornitoriZone Where IDFornitore=" & _Fornitore.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim IDTratta As Integer = DR("IDTratta")
                Dim index As Integer = _Fornitore.Zone.FindIndex(Function(_Trat) _Trat.IdTratta = IDTratta)
                If index < 0 Then
                    DR.Delete()
                End If
            Next

            For Each _Tratta As Zona In _Fornitore.Zone
                If GestioneOgetti.NothingOrMinValue(_Tratta.IdTratta) AndAlso Not GestioneOgetti.NothingOrMinValue(_Tratta.IdComune.HasValue) Then
                    Dim DT2 As DataTable = DM.GetDataTable("SELECT IDTratta FROM VistaGeografia Where IDComune=" & _Tratta.IdComune)
                    For Each DR2 As DataRow In DT2.Rows
                        Dim DR As DataRow = DT.NewRow
                        DR("IDTratta") = DR2("IDTratta")
                        DR("IDFornitore") = _Fornitore.ID
                        If _Tratta.Ordine.HasValue Then
                            DR("Ordine") = _Tratta.Ordine
                        End If
                        DT.Rows.Add(DR)
                    Next
                Else
                    'Dim DrArr() As DataRow = DT.Select(" IDTratta=" & _Tratta.IdTratta)
                    'If DrArr Is Nothing OrElse DrArr.Count = 0 Then
                    '    Dim DR As DataRow = DT.NewRow
                    '    DR("IDTratta") = _Tratta.IdTratta
                    '    DR("IDFornitore") = _Fornitore.ID
                    '    DT.Rows.Add(DR)
                    'End If
                    For Each _Forn In _Tratta.Fornitori
                        Dim TrattaLambda As Integer? = _Tratta.IdTratta
                        _Tratta.Ordine = _Forn.Zone.Find(Function(F) F.IdTratta = TrattaLambda).Ordine
                        ZonaController.Aggiorna(DM, _Tratta, Nothing, _Forn.ID)
                    Next
                End If
            Next
            DM.UpdateDataTable(DT, _StrSql.ToString)
            Return _Fornitore.Zone
        End Function

        Private Shared Function GestioneRegioni(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As List(Of Zona)
            Dim _StrSql As New StringBuilder("SELECT CFZ.*,IDRegione FROM VistaGeografia VG")
            _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ ON VG.IDTratta=CFZ.IDTratta")
            _StrSql.Append(" Where IDFornitore = " & _Fornitore.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim IDRegione As Integer = DR("IDRegione")
                Dim index As Integer = _Fornitore.Zone.FindIndex(Function(_Trat) _Trat.IdRegione = IDRegione)
                If index < 0 Then
                    DR.Delete()
                End If
            Next
            For Each _Tratta As Zona In _Fornitore.Zone

                Dim DT2 As DataTable = DM.GetDataTable("SELECT IDTratta FROM VistaGeografia Where IDRegione=" & _Tratta.IdRegione)

                For Each DR2 As DataRow In DT2.Rows
                    Dim DrArr() As DataRow = DT.Select(" IDTratta=" & DR2("IDTratta").ToString)
                    If DrArr Is Nothing OrElse DrArr.Count = 0 Then
                        Dim DR As DataRow = DT.NewRow
                        DR("IDTratta") = DR2("IDTratta")
                        DR("IDFornitore") = _Fornitore.ID
                        DT.Rows.Add(DR)
                    End If
                Next

            Next
            DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone Where IDFornitore=" & _Fornitore.ID)
            Return _Fornitore.Zone
        End Function

        Private Shared Function GestioneProvincie(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As List(Of Zona)
            Dim _StrSql As New StringBuilder("SELECT CFZ.*,IDProvincia FROM VistaGeografia VG")
            _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ ON VG.IDTratta=CFZ.IDTratta")
            _StrSql.Append(" Where IDFornitore = " & _Fornitore.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim IDProvincia As Integer = DR("IDProvincia")
                Dim index As Integer = _Fornitore.Zone.FindIndex(Function(_Trat) _Trat.IdProvincia = IDProvincia)
                If index < 0 Then
                    DR.Delete()
                End If
            Next
            For Each _Tratta As Zona In _Fornitore.Zone
                Dim DT2 As DataTable = DM.GetDataTable("SELECT IDTratta FROM VistaGeografia Where IDProvincia=" & _Tratta.IdProvincia)
                For Each DR2 As DataRow In DT2.Rows
                    Dim DrArr() As DataRow = DT.Select(" IDTratta=" & DR2("IDTratta").ToString)
                    If DrArr Is Nothing OrElse DrArr.Count = 0 Then
                        Dim DR As DataRow = DT.NewRow
                        DR("IDTratta") = DR2("IDTratta")
                        DR("IDFornitore") = _Fornitore.ID
                        DT.Rows.Add(DR)
                    End If
                Next

            Next
            DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone Where IDFornitore=" & _Fornitore.ID)
            Return _Fornitore.Zone
        End Function

        Private Shared Function GestioneComuni(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As List(Of Zona)
            Dim _StrSql As New StringBuilder("SELECT CFZ.*,IDComune FROM VistaGeografia VG")
            _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ ON VG.IDTratta=CFZ.IDTratta")
            _StrSql.Append(" Where IDFornitore = " & _Fornitore.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim IDComune As Integer = DR("IDComune")
                Dim index As Integer = _Fornitore.Zone.FindIndex(Function(_Trat) _Trat.IdComune = IDComune)
                If index < 0 Then
                    DR.Delete()
                End If
            Next
            For Each _Tratta As Zona In _Fornitore.Zone

                Dim DT2 As DataTable = DM.GetDataTable("SELECT IDTratta FROM VistaGeografia Where IDComune=" & _Tratta.IdComune)
                For Each DR2 As DataRow In DT2.Rows
                    Dim DrArr() As DataRow = DT.Select(" IDTratta=" & DR2("IDTratta").ToString)
                    If DrArr Is Nothing OrElse DrArr.Count = 0 Then
                        Dim DR As DataRow = DT.NewRow
                        DR("IDTratta") = DR2("IDTratta")
                        DR("IDFornitore") = _Fornitore.ID
                        DT.Rows.Add(DR)
                    End If
                Next

            Next
            DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone Where IDFornitore=" & _Fornitore.ID)
            Return _Fornitore.Zone
        End Function

        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Fornitore As Fornitore) As Fornitore


            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                If _Fornitore.Tariffari.Count > 0 Then
                    If Not _Fornitore.IDTariffario.HasValue Then
                        Dim _tar As New Tariffario(Tariffario.Tipologie.Tariffario)
                        _tar.Descrizione = _Fornitore.Persona.Denominazione
                        _tar.DataInizio = Now
                        _tar.IdUtente = _Fornitore.IDUtente
                        _tar.DataOperazione = Now
                        _tar = TariffarioController.Aggiorna(DM, _tar)
                        _Fornitore.IDTariffario = _tar.ID
                    End If
                    For Each _t As Tariffario In _Fornitore.Tariffari
                        _t.Tipologia = Tariffario.Tipologie.DettaglioTariffario
                        _t.IDTariffario = _Fornitore.IDTariffario
                        _t.IdUtente = _Fornitore.IDUtente
                        _t.DataOperazione = Now
                        _t = TariffarioController.Aggiorna(DM, _t)
                    Next
                End If

                If Not _Fornitore.IdUtenteCreazione.HasValue Then _Fornitore.IdUtenteCreazione = _Fornitore.IDUtente
                If Not _Fornitore.DataCreazione.HasValue Then _Fornitore.DataCreazione = Now
                If Not _Fornitore.IDPratica.HasValue Then
                    _Fornitore.Persona.IDUtente = _Fornitore.IDUtente
                    _Fornitore.Persona.DataOperazione = _Fornitore.DataOperazione
                    _Fornitore.Persona = PersonaController.Aggiorna(DM, _Fornitore.Persona)
                    _StrSql = New StringBuilder("SELECT * FROM Fornitori Where 1=2")
                Else
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheFornitori  Where 1=2")
                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Fornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                If Not _Fornitore.IDPratica.HasValue Then
                    _Fornitore.ID = CInt(DM.ExScalarSql("select @@identity"))

                    If _Fornitore.ServiziAggiuntivi IsNot Nothing Then
                        For Each _Servizio As ServizioAggiuntivo In _Fornitore.ServiziAggiuntivi
                            _Servizio.IDUtente = _Fornitore.IDUtente
                            _Servizio.DataOperazione = _Fornitore.DataOperazione
                            _Servizio.Fornitore = _Fornitore
                            _Servizio = ServizioAggiuntivoController.Aggiorna(DM, _Servizio)
                        Next
                    End If
                    If _Fornitore.DelegheIncasso IsNot Nothing Then
                        For Each _Delega As DelegaIncasso In _Fornitore.DelegheIncasso
                            _Delega.IDUtente = _Fornitore.IDUtente
                            _Delega.DataOperazione = _Fornitore.DataOperazione
                            _Delega.Fornitore = _Fornitore
                            _Delega = DelegaIncassoController.Aggiorna(DM, _Delega)
                        Next
                    End If

                    If _Fornitore.Contratti IsNot Nothing Then
                        For Each _Contratto As ContrattoFornitore In _Fornitore.Contratti
                            _Contratto.IDUtente = _Fornitore.IDUtente
                            _Contratto.DataOperazione = _Fornitore.DataOperazione
                            _Contratto.Fornitore = _Fornitore
                            _Contratto = ContrattoFornitoreController.Aggiorna(DM, _Contratto)
                        Next
                    End If

                    If _Fornitore.Richiami IsNot Nothing Then
                        For Each _Richiamo As RichiamoFornitore In _Fornitore.Richiami
                            _Richiamo.IDUtente = _Fornitore.IDUtente
                            _Richiamo.DataOperazione = _Fornitore.DataOperazione
                            _Richiamo.IDFornitore = _Fornitore.ID
                            _Richiamo = RichiamoFornitoreController.Aggiorna(DM, _Richiamo)
                        Next
                    End If


                    If _Fornitore.Rateizzazioni IsNot Nothing Then
                        For Each _Rateizzazione As RateizzazioneFornitore In _Fornitore.Rateizzazioni
                            _Rateizzazione.IDUtente = _Fornitore.IDUtente
                            _Rateizzazione.DataOperazione = _Fornitore.DataOperazione
                            _Rateizzazione.Fornitore.ID = _Fornitore.ID
                            _Rateizzazione = RateizzazioneFornitoreController.Aggiorna(DM, _Rateizzazione)
                        Next
                    End If

                    If _Fornitore.Liquidatori IsNot Nothing Then
                        For Each _Liquidatore As Liquidatore In _Fornitore.Liquidatori
                            _Liquidatore.IDUtente = _Fornitore.IDUtente
                            _Liquidatore.DataOperazione = _Fornitore.DataOperazione
                            _Liquidatore.Fornitore.ID = _Fornitore.ID
                            _Liquidatore = LiquidatoreController.Aggiorna(DM, _Liquidatore)
                        Next
                    End If

                    If _Fornitore.DocumentazioniAggiuntive IsNot Nothing Then
                        For Each _Documentazione As DocumentazioneAggiuntiva In _Fornitore.DocumentazioniAggiuntive
                            _Documentazione.IDUtente = _Fornitore.IDUtente
                            _Documentazione.DataOperazione = _Fornitore.DataOperazione
                            _Documentazione.Fornitore = _Fornitore
                            _Documentazione = DocumentazioneAggiuntivaController.Aggiorna(DM, _Documentazione)
                        Next
                    End If

                    If _Fornitore.Materiali IsNot Nothing Then
                        For Each _Materiale As Materiale In _Fornitore.Materiali
                            If _Materiale.Valore.HasValue Then
                                _Materiale.IDUtente = _Fornitore.IDUtente
                                _Materiale.DataOperazione = _Fornitore.DataOperazione
                                _Materiale.IDFornitore = _Fornitore.ID
                                _Materiale = MaterialeController.Aggiorna(DM, _Materiale)
                            End If
                        Next
                    End If
                    If _Fornitore.Dotazioni IsNot Nothing Then
                        For Each _Dotazione As Dotazione In _Fornitore.Dotazioni
                            _Dotazione.IDUtente = _Fornitore.IDUtente
                            _Dotazione.DataOperazione = _Fornitore.DataOperazione
                            _Dotazione.IDFornitore = _Fornitore.ID
                            _Dotazione.IDCollegamentoPraticaFornitore = _Fornitore.IDCollegamentoPraticaFornitore
                            _Dotazione = DotazioneController.Aggiorna(DM, _Dotazione)
                        Next
                    End If
                    If _Fornitore.TipoFornitore.Codice.ToLower <> "CLO".ToLower AndAlso _Fornitore.TipoFornitore.Codice.ToLower <> "Fe".ToLower Then
                        For Each _Acconto As Acconto In _Fornitore.Acconti
                            _Acconto.IdUtente = _Fornitore.IDUtente
                            _Acconto.DataOperazione = _Fornitore.DataOperazione
                            _Acconto.Fornitore.ID = _Fornitore.ID
                            _Acconto = AccontoController.Aggiorna(DM, _Acconto)
                        Next
                    End If

                    If _Fornitore.Veicoli IsNot Nothing Then
                        For Each _Veicolo As Veicolo In _Fornitore.Veicoli
                            _Veicolo.IdUtente = _Fornitore.IDUtente
                            _Veicolo.DataOperazione = _Fornitore.DataOperazione
                            _Veicolo.IDFornitore = _Fornitore.ID
                            _Veicolo = VeicoloController.Aggiorna(DM, _Veicolo)
                        Next
                    End If
                    If _Fornitore.ListaPenne IsNot Nothing Then
                        Dim DTP As DataTable = DM.GetDataTable("select * from CollegamentoPenneFornitori where IDFornitore=" & _Fornitore.ID)
                        For Each _Penna As PennaFornitore In _Fornitore.ListaPenne
                            _Penna.IDUtente = _Fornitore.IDUtente
                            _Penna.IdUtenteCreazione = _Fornitore.IDUtente
                            _Penna.DataCreazione = Now
                            _Penna.IDFornitore = _Fornitore.ID
                            Dim DRP As DataRow = DTP.NewRow
                            DRP = _Penna.PutOggetto(DRP)
                            DTP.Rows.Add(DRP)
                        Next
                        DM.UpdateDataTable(DT, "select * from CollegamentoPenneFornitori where IDFornitore=" & _Fornitore.ID)
                    End If
                    If Not _Fornitore.Allegati Is Nothing Then


                        _Fornitore = SetChiavi(_Fornitore)
                        For Each r As Risorsa In _Fornitore.Allegati
                            If Not String.IsNullOrEmpty(r.NomeFile) Then
                                r.Versione = 0
                                r = RisorsaController.Aggiorna(r, False)
                            End If
                        Next
                    End If

                    If Not _Fornitore.AllegatiDeleghe Is Nothing Then
                        _Fornitore = SetChiaviDeleghe(_Fornitore)
                        For Each r As Risorsa In _Fornitore.AllegatiDeleghe
                            If Not String.IsNullOrEmpty(r.NomeFile) Then
                                r.Versione = 0
                                r = RisorsaController.Aggiorna(r, False)
                            End If
                        Next
                    End If
                    If Not _Fornitore.ContrattiConvenzione Is Nothing Then
                        _Fornitore = SetChiaviContrattiConvenzione(_Fornitore)
                        For Each r As Risorsa In _Fornitore.ContrattiConvenzione
                            If Not String.IsNullOrEmpty(r.NomeFile) Then
                                r.Versione = 0
                                r = RisorsaController.Aggiorna(r, False)
                            End If
                        Next
                    End If


                    Select Case _Fornitore.TipoFornitore.Codice.ToLower
                        Case "Enti".ToLower, "Liq".ToLower, "CeLi".ToLower, "Per".ToLower
                            If _Fornitore.Zone IsNot Nothing AndAlso _Fornitore.Zone.Count > 0 Then
                                _Fornitore.Zone = GestioneComuni(DM, _Fornitore)
                            End If
                        Case "CLO".ToLower
                            _Fornitore.Zone = GestioneTratte(DM, _Fornitore)
                        Case "Sup".ToLower, "VisConsap".ToLower
                            _Fornitore.Zone = GestioneRegioni(DM, _Fornitore)
                        Case "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                            'Porcata per gestire il Commerciale Di Benedetto Ermanno che ha la provincia di Roma ma non Roma e quindi deve essere gestito per Comune
                            ' e per il commerciale Di somma Giovanni che gestisce la provincia di Napoli ma non il comune di Napoli
                            ' aggiunto in data 09/10/2013 anche il commerciale FANTOZZI FERRUCCIO che sostituisce Di Benedetto Ermanno
                            'aggiunto in data 05/03/2014 per i commerciali Barbara Santangelo e  FANTOZZI FERRUCCIO
                            If _Fornitore.ID = 10297 OrElse _Fornitore.ID = 11463 OrElse _Fornitore.ID = 1363 OrElse _Fornitore.ID = 1710 Then
                                _Fornitore.Zone = GestioneComuni(DM, _Fornitore)
                            Else
                                _Fornitore.Zone = GestioneProvincie(DM, _Fornitore)
                            End If
                        Case "flo"
                            ''ae20140220: se è flotta devo creare un pagamento per poi 
                            'far funzioanre la pagina MartiniFlotte
                            Dim ht As New List(Of SqlClient.SqlParameter)
                            ht.Add(New SqlClient.SqlParameter("@IDFornitoreFlotta", _Fornitore.ID))
                            ht.Add(New SqlClient.SqlParameter("@IDDatiDocPagamento", DBNull.Value))
                            DM.ExNonQueryByProcedure("pFlottaCreaPagamnento", ht)
                            If _Fornitore.Zone IsNot Nothing AndAlso _Fornitore.Zone.Count > 0 Then
                                _Fornitore.Zone = GestioneComuni(DM, _Fornitore)
                            End If
                        Case Else
                            If _Fornitore.Zone IsNot Nothing AndAlso _Fornitore.Zone.Count > 0 Then
                                _Fornitore.Zone = GestioneComuni(DM, _Fornitore)
                            End If
                    End Select



                Else
                    _Fornitore.IDCollegamentoPraticaFornitore = CInt(DM.ExScalarSql("select @@identity"))
                End If

            End If
            Return _Fornitore
        End Function

#End Region

#Region "Shared"

        Public Shared Function GetFornitori(ByVal IDRegione As Integer?, ByVal IDProvincia As Integer?, ByVal IDComune As Integer?, ByVal IDStrada As Integer?, ByVal IDTratta As Integer?, ByVal IDDotazione As Integer?, ByVal IDTipoFornitore As Integer?, ByVal _Fornitore As String, ByVal _top As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" z.IDFornitore,u.IDUtente,Nome,Cognome,NoteSalaOperativa,Trasparenza")
            If Not GestioneOgetti.NothingOrMinValue(IDTratta) Then _StrSql.Append(",isnull(ordine,999)")
            _StrSql.Append(" from Fornitori f ")
            _StrSql.Append(" INNER JOIN (")
            _StrSql.Append(" select distinct")
            _StrSql.Append(" Fz.IDFornitore,ordine")
            _StrSql.Append(" from")
            _StrSql.Append(" CollegamentiFornitoriZone fz")
            _StrSql.Append(" inner join tratte t on fz.idTratta=t.idTratta")
            If Not GestioneOgetti.NothingOrMinValue(IDProvincia) Or Not GestioneOgetti.NothingOrMinValue(IDRegione) Then _StrSql.Append(" inner join comuni c on t.idcomune=c.idcomune")
            If Not GestioneOgetti.NothingOrMinValue(IDRegione) Then _StrSql.Append("  inner join province p on c.idprovincia=p.idprovincia")
            _StrSql.Append(" Where 1=1")
            If Not GestioneOgetti.NothingOrMinValue(IDRegione) Then _StrSql.Append(" AND p.IDRegione=" & IDRegione)
            If Not GestioneOgetti.NothingOrMinValue(IDProvincia) And Not GestioneOgetti.NothingOrMinValue(IDRegione) Then
                _StrSql.Append(" AND P.IDProvincia=" & IDProvincia)
            ElseIf Not GestioneOgetti.NothingOrMinValue(IDProvincia) Then
                _StrSql.Append(" AND C.IDProvincia=" & IDProvincia)
            End If
            If Not GestioneOgetti.NothingOrMinValue(IDDotazione) Then _StrSql.Append(" and  Fz.IDFornitore in (select IDFornitore from CollegamentiFornitoriDotazioni CFD Where 1=1 AND CFD.IDDotazione=" & IDDotazione & ")")
            If Not GestioneOgetti.NothingOrMinValue(IDComune) Then _StrSql.Append(" AND t.IDComune=" & IDComune)
            If Not GestioneOgetti.NothingOrMinValue(IDStrada) Then _StrSql.Append(" AND t.IDStrada=" & IDStrada)
            If Not GestioneOgetti.NothingOrMinValue(IDTratta) Then _StrSql.Append(" AND fz.IDTratta=" & IDTratta)
            _StrSql.Append(") z ON f.IDFornitore=z.IDFornitore")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" where 1=1")
            _StrSql.Append(" and f.abilitato=1")
            _StrSql.Append(" and isnull(f.cancellato, 0) = 0")
            If Not GestioneOgetti.NothingOrMinValue(IDTipoFornitore) Then _StrSql.Append(" AND f.IDTipoFornitore=" & IDTipoFornitore)
            If _Fornitore IsNot Nothing AndAlso _Fornitore.Trim().Length > 0 Then _StrSql.Append(" AND  Cognome + ISNULL(' ' + Nome,'') like '%" & _Fornitore & "%'")
            _StrSql.Append("  Order by ")
            If Not GestioneOgetti.NothingOrMinValue(IDTratta) Then _StrSql.Append("isnull(ordine,999),")
            _StrSql.Append("  cognome,nome")
            Return FornitoreController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitori(ByVal IDDatiDocPratica As Integer?, ByVal IDProvincia As Integer?, ByVal IDComune As Integer?, ByVal IDStrada As Integer?, ByVal IDTratta As Integer?, ByVal DenominazioneFornitore As String, ByVal TipiFornitori As List(Of TipoGenerico), ByVal Singolo As Boolean) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            If IDDatiDocPratica.HasValue Then
                _StrSql.Append("select distinct")
                _StrSql.Append(" pf.IDCollegamentoPraticaFornitore,pf.IDFornitore,f.idtipoFornitore,tf.TipoFornitore,u.IDUtente,Nome,Cognome,NoteSalaOperativa,pf.idprovincia,pr.provincia,CodiceTipoFornitore=tf.Codice,DataScadConvenzione")
                _StrSql.Append(" from")
                _StrSql.Append(" CollegamentiPraticheFornitori pf")
                _StrSql.Append(" inner join Pratiche p on pf.IDDatiDocPratica=p.IDDatiDocumento")
                _StrSql.Append(" inner join Fornitori f on pf.idfornitore=f.idfornitore")
                _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore")
                _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
                _StrSql.Append(" Left outer join Province pr on pf.idprovincia=pr.idprovincia")
                _StrSql.Append(" Where pf.IDDatiDocPratica =" & IDDatiDocPratica & " AND (pf.Cancellato is null OR pf.Cancellato=0) ")
                _StrSql.Append(" and pf.idtipointervento is null")
                _StrSql.Append(" and f.abilitato=1")
            Else
                _StrSql.Append(" select distinct ")
                _StrSql.Append(" F.IDFornitore,f.idtipoFornitore,tf.TipoFornitore,u.IDUtente,Nome,Cognome,NoteSalaOperativa ,CodiceTipoFornitore=tf.Codice,DataScadConvenzione")
                _StrSql.Append(" from ")
                _StrSql.Append(" Fornitori f")
                _StrSql.Append(" inner JOIN(")
                _StrSql.Append(" select distinct")
                _StrSql.Append(" Fz.IDFornitore")
                _StrSql.Append(" from CollegamentiFornitoriZone fz ")
                _StrSql.Append(" inner join tratte t on fz.idTratta=t.idTratta")
                If IDProvincia.HasValue Then _StrSql.Append(" inner join comuni c on t.idcomune=c.idcomune ")
                _StrSql.Append(" Where 1=1 ")
                If Not GestioneOgetti.NothingOrMinValue(IDProvincia) Then _StrSql.Append(" AND c.IDProvincia=" & IDProvincia)
                If Not GestioneOgetti.NothingOrMinValue(IDComune) Then
                    If Not GestioneOgetti.NothingOrMinValue(IDProvincia) Then
                        _StrSql.Append(" AND c.IDComune=" & IDComune)
                    Else
                        _StrSql.Append(" AND t.IDComune=" & IDComune)
                    End If
                End If
                If Not GestioneOgetti.NothingOrMinValue(IDStrada) Then _StrSql.Append(" AND t.IDStrada=" & IDStrada)
                If Not GestioneOgetti.NothingOrMinValue(IDTratta) Then _StrSql.Append(" AND fz.IDTratta=" & IDTratta)
                _StrSql.Append(") fz ON  f.IDFornitore=fz.IDFornitore")
                _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
                _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
                _StrSql.Append(" where 1=1")
                _StrSql.Append(" and f.abilitato=1")
                _StrSql.Append(" and isnull(f.cancellato, 0) = 0")
                If Not String.IsNullOrEmpty(DenominazioneFornitore) Then _StrSql.Append(" and u.Cognome+isnull(' '+u.nome,'') like '" & DenominazioneFornitore & "%' ")
            End If

            If TipiFornitori IsNot Nothing AndAlso TipiFornitori.Count > 0 Then
                Dim s As String
                s = " AND f.IDTipoFornitore in ("
                For Each T As TipoGenerico In TipiFornitori
                    If (GestioneOgetti.NothingOrMinValue(IDTratta) AndAlso Not T.Codice = "Enti") OrElse Not GestioneOgetti.NothingOrMinValue(IDTratta) OrElse Not Singolo Then
                        s += T.ID & ","
                    End If
                Next
                s = s.TrimEnd(",") & ")"
                _StrSql.Append(s)
            End If
            _StrSql.Append("  Order by Cognome,Nome")

            Return FornitoreController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitoriIntervenuti(ByVal IDDatiDocPratica As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder

            If IDDatiDocPratica.HasValue Then
                _StrSql.Append("  select distinct pc.IDCollegamentoPraticaFornitore")
                _StrSql.Append(" , ti.IDTipoIntervento")
                _StrSql.Append(" , ti.TipoIntervento ")
                _StrSql.Append(" , ti.Ordine")
                _StrSql.Append(" , f.IDTipoFornitore")
                _StrSql.Append(" , f.TipoFornitore")
                _StrSql.Append(" ,f.IDFornitore")
                _StrSql.Append(" ,f.IDTipoFornitore")
                _StrSql.Append(" ,f.Cognome")
                _StrSql.Append(" ,f.IDIndirizzoResidenza")
                _StrSql.Append(" ,f.Note")
                _StrSql.Append(" ,f.Abilitato")
                _StrSql.Append(" ,f.NoteSalaOperativa")
                _StrSql.Append(" ,VE.IDVeicolo")
                _StrSql.Append(" ,VE.Targa ")
                _StrSql.Append(" ,isnull(pc.idcomune,p.idcomune) as IDComune ")
                _StrSql.Append(" from  TipiInterventi ti   ")
                _StrSql.Append(" inner join pratiche p on p.iddatidocumento =  " & IDDatiDocPratica)
                _StrSql.Append(" left outer join CollegamentiPraticheFornitori pc on  ti.IDTipoIntervento=pc.IDTipoIntervento and IDDatiDocPratica = " & IDDatiDocPratica)
                _StrSql.Append(" left outer join VistaFornitori f on pc.idfornitore=f.idfornitore")
                _StrSql.Append(" left outer join Veicoli VE on pc.IDVeicolo=VE.IDVeicolo  ")
                _StrSql.Append(" Where (pc.Cancellato=0 OR pc.Cancellato is null) and ti.Codice<>'Chia'")
                _StrSql.Append(" Order by ti.ordine")

            Else
                _StrSql.Append(" select ")
                _StrSql.Append(" ti.IDTipoIntervento")
                _StrSql.Append(" ,ti.TipoIntervento")
                _StrSql.Append(" ,null as idcomune")
                _StrSql.Append(" from ")
                _StrSql.Append(" TipiInterventi ti ")
                _StrSql.Append(" Where  ti.Codice<>'Chia'")
                _StrSql.Append(" Order by ti.ordine")

            End If

            Return FornitoreController.GetLista(_StrSql.ToString, True, True)
        End Function

        Public Shared Function GetFornitoriIntervenuti(ByVal IDComune As Integer?, ByVal IDTipoFornitore As Integer?, ByVal Fornitore As String, ByVal count As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If count.HasValue Then _StrSql.Append(" TOP " & count)
            _StrSql.Append("  T.IDTipoFornitore,T.TipoFornitore,C.*,u.* ")
            If IDComune.HasValue Then
                _StrSql.Append("  ,co.comune")
            Else
                _StrSql.Append("  ,comune=''")
            End If
            _StrSql.Append("  from TipiFornitori T")
            _StrSql.Append(" INNER JOIN Fornitori C ON T.IDTipoFornitore=C.IDTipoFornitore")
            _StrSql.Append(" INNER JOIN UTENTI U ON c.IDUtente=U.IDUtente")
            If IDComune.HasValue Then
                _StrSql.Append(" inner JOIN VistaFornitoriPerZona v ON c.IDFornitore=v.IDFornitore")
                _StrSql.Append(" inner JOIN Comuni Co ON v.IDComune=Co.IDComune")
                _StrSql.Append(" AND v.IDComune=" & IDComune)
            End If
            _StrSql.Append(" Where isnull(Abilitato,0)=1")

            If IDTipoFornitore.HasValue Then
                _StrSql.Append(" AND T.IDTipoFornitore=" & IDTipoFornitore)
            End If
            If Not String.IsNullOrEmpty(Fornitore) Then
                _StrSql.Append(" AND u.Cognome like '%" & Fornitore & "%'")
            End If
            _StrSql.Append("  Order by TipoFornitore,u.cognome")
            Return FornitoreController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitoriIntervenuti(ByVal IDComune As Integer?, ByVal CodiciTipiFornitori() As String, ByVal Fornitore As String, ByVal count As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If count.HasValue Then _StrSql.Append(" TOP " & count)

            _StrSql.Append("  T.IDTipoFornitore,T.TipoFornitore,C.*,u.* ")
            If IDComune.HasValue Then
                _StrSql.Append("  ,co.comune")
            Else
                _StrSql.Append("  ,comune=''")
            End If
            _StrSql.Append("  from TipiFornitori T")
            _StrSql.Append(" INNER JOIN Fornitori C ON T.IDTipoFornitore=C.IDTipoFornitore")
            _StrSql.Append(" INNER JOIN UTENTI U ON c.IDUtente=U.IDUtente")
            If IDComune.HasValue Then
                _StrSql.Append(" inner JOIN VistaFornitoriPerZona v ON c.IDFornitore=v.IDFornitore")
                _StrSql.Append(" inner JOIN Comuni Co ON v.IDComune=Co.IDComune")
                _StrSql.Append(" AND v.IDComune=" & IDComune)
            End If
            _StrSql.Append(" Where isnull(Abilitato,0)=1")

            If CodiciTipiFornitori IsNot Nothing And CodiciTipiFornitori.Length > 0 Then
                Dim Concat As String = String.Join("','", CodiciTipiFornitori)
                Concat = "'" & Concat & "'"
                _StrSql.Append(" AND T.Codice in (" & Concat & ")")
            End If
            If Not String.IsNullOrEmpty(Fornitore) Then
                _StrSql.Append(" AND u.Cognome like '%" & Fornitore & "%'")
            End If
            _StrSql.Append("  Order by TipoFornitore,u.cognome")
            Return FornitoreController.GetLista(_StrSql.ToString)
        End Function


        Public Shared Function GetFornitoriCompetenza(ByVal IDUtente As Integer?, ByVal CodiciTipiFornitori() As String, ByVal Fornitore As String, ByVal count As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If count.HasValue Then _StrSql.Append(" TOP " & count)

            _StrSql.Append("  T.IDTipoFornitore,T.TipoFornitore,C.*,u.* ")
            _StrSql.Append("  ,i.comune")
            _StrSql.Append("  from TipiFornitori T")
            _StrSql.Append(" INNER JOIN Fornitori C ON T.IDTipoFornitore=C.IDTipoFornitore")
            _StrSql.Append(" INNER JOIN UTENTI U ON c.IDUtente=U.IDUtente")
            _StrSql.Append(" INNER JOIN VistaIndirizzi i ON U.IDIndirizzoResidenza=i.IDIndirizzo")
            If IDUtente.HasValue Then

                _StrSql.Append(" and i.IDComune in ")
                _StrSql.Append(" ( ")
                _StrSql.Append(" select  ")
                _StrSql.Append(" t.idcomune   ")
                _StrSql.Append(" from  ")
                _StrSql.Append(" Fornitori f ")
                _StrSql.Append(" inner join CollegamentiFornitoriZone AS z WITH (nolock) ON f.IDFornitore = z.IDFornitore  ")
                _StrSql.Append(" INNER JOIN dbo.Tratte AS t WITH (nolock) ON z.IDTratta = t.IDTratta ")
                _StrSql.Append(" where  ")
                _StrSql.Append(" f.IDUtente=" & IDUtente)
                _StrSql.Append(" group by t.idcomune  ")
                _StrSql.Append(" ) ")

            End If
            _StrSql.Append(" Where isnull(Abilitato,0)=1")

            If CodiciTipiFornitori IsNot Nothing And CodiciTipiFornitori.Length > 0 Then
                Dim Concat As String = String.Join("','", CodiciTipiFornitori)
                Concat = "'" & Concat & "'"
                _StrSql.Append(" AND T.Codice in (" & Concat & ")")
            End If
            If Not String.IsNullOrEmpty(Fornitore) Then
                _StrSql.Append(" AND u.Cognome+isnull(' '+i.comune,'')  like '%" & Fornitore & "%'")
            End If
            _StrSql.Append("  Order by TipoFornitore,u.cognome")
            Return FornitoreController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitori(ByVal DenominazioneFornitore As String, ByVal TipiFornitori As List(Of TipoGenerico)) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select ")
            _StrSql.Append(" F.IDFornitore,f.idtipoFornitore,tf.TipoFornitore,u.IDUtente,Nome,Cognome ")
            _StrSql.Append(" from ")
            _StrSql.Append(" Fornitori f")
            _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" where 1=1")
            _StrSql.Append(" and f.abilitato=1")
            _StrSql.Append(" and isnull(f.cancellato, 0) = 0")

            If Not String.IsNullOrEmpty(DenominazioneFornitore) Then _StrSql.Append(" and u.Cognome+isnull(' '+u.nome,'') like '" & DenominazioneFornitore & "%' ")

            If TipiFornitori IsNot Nothing AndAlso TipiFornitori.Count > 0 Then
                Dim s As String

                s = " AND f.IDTipoFornitore in ("
                For Each T As TipoGenerico In TipiFornitori
                    s += T.ID & ","
                Next
                s = s.TrimEnd(",") & ")"
                _StrSql.Append(s)
            End If

            _StrSql.Append("  Order by Cognome,Nome")

            Return FornitoreController.GetLista(_StrSql.ToString)


        End Function

        Public Shared Function GetFornitori(ByVal IDTratta As Integer) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select F.IDFornitore,F.IDTipoFornitore,Codice,")
            _StrSql.Append(" TipoFornitore,u.IDUtente,Cognome,Nome,Cognome+isnull(' '+Nome,'') AS Denominazione")
            _StrSql.Append(" from")
            _StrSql.Append(" Tratte T")
            _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ ON T.IDTratta=CFZ.IDTratta")
            _StrSql.Append(" INNER JOIN Fornitori F ON CFZ.IDFornitore=F.IDFornitore")
            _StrSql.Append(" INNER JOIN TipiFornitori TF ON F.IDTipoFornitore=TF.IDTipoFornitore")
            _StrSql.Append(" INNER JOIN Utenti U ON F.IDUtente=U.IDUtente")
            _StrSql.Append(" where")
            _StrSql.Append(" (Codice in ('Enti','Sup','Ref','Com') OR")
            _StrSql.Append(" (Codice='CLO' and Ordine=1))")
            _StrSql.Append(" AND F.Cancellato=0")
            _StrSql.Append(" AND T.IDTRATTA=" & IDTratta)

            Return GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitori(ByVal IDTratta As Integer, ByVal Descrizione As String, ByVal CodiceTipoFornitore As String) As List(Of Fornitore)
            Return GetFornitori(IDTratta, Descrizione, CodiceTipoFornitore, Nothing)
        End Function

        Public Shared Function GetFornitori(ByVal IDTratta As Integer?, ByVal Descrizione As String, ByVal CodiceTipoFornitore As String, ByVal count As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If count.HasValue Then _StrSql.Append(" TOP " & count)
            _StrSql.Append(" isnull(CFZ.Ordine,999),F.IDFornitore,F.IDTipoFornitore,Codice,")
            _StrSql.Append(" TipoFornitore,u.IDUtente,Cognome,Nome,CFZ.Ordine")
            _StrSql.Append(" from")
            _StrSql.Append(" Tratte T")
            _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ ON T.IDTratta=CFZ.IDTratta")
            _StrSql.Append(" INNER JOIN Fornitori F ON CFZ.IDFornitore=F.IDFornitore")
            _StrSql.Append(" INNER JOIN TipiFornitori TF ON F.IDTipoFornitore=TF.IDTipoFornitore")
            _StrSql.Append(" INNER JOIN Utenti U ON F.IDUtente=U.IDUtente")
            _StrSql.Append(" where")
            _StrSql.Append(" Codice = '" & CodiceTipoFornitore & "'")
            If Not String.IsNullOrEmpty(Descrizione) Then _StrSql.Append(" AND U.Cognome+isnull(', '+U.Nome,'') like '%" & Descrizione & "%'")
            _StrSql.Append(" AND F.Cancellato=0")
            If IDTratta.HasValue Then _StrSql.Append(" AND T.IDTRATTA=" & IDTratta)
            _StrSql.Append(" AND F.Abilitato=1")
            _StrSql.Append(" Order by isnull(CFZ.Ordine,999),Cognome,Nome")

            Return GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitori(ByVal DenominazioneFornitore As String, ByVal CodiceTipoFornitore As String, ByVal count As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select")
            If count.HasValue Then _StrSql.Append(" TOP " & count)
            _StrSql.Append(" * from Fornitori f ")
            _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" left outer join VistaIndirizzi VI on u.IDIndirizzoResidenza=VI.IDIndirizzo")
            _StrSql.Append(" WHERE tf.Codice='" & CodiceTipoFornitore & "'")
            _StrSql.Append(" and Cognome like '%" & DenominazioneFornitore.Replace("'", "''") & "%'")
            _StrSql.Append(" and isnull(f.cancellato, 0) = 0")
            _StrSql.Append(" ORDER BY Cognome,Nome")
            Return GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitori() As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select f.*, tf.*, u.*, vi.*, Email.Valore as Email, Tel.Valore as Telefono,Fax.Valore as Fax,Cel.Valore as Cellulare ")
            _StrSql.Append(" ,v.targa,v.GPSAttivo,v.NumeroSerialeGPS ")
            _StrSql.Append(" ,tc.TipoConvenzione ")
            _StrSql.Append(" ,sa.IDServizioAggiuntivo ")
            _StrSql.Append(" ,sa.ServizioAggiuntivo ")
            _StrSql.Append(" ,di.IDDelegaIncasso  ")
            _StrSql.Append(" ,di.DelegaIncasso ")
            _StrSql.Append(" ,da.IDDocumentazioneAggiuntiva ")
            _StrSql.Append(" ,da.DocumentazioneAggiuntiva ")
            _StrSql.Append(" from Fornitori f ")
            _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi vi on u.IDIndirizzoResidenza=vi.IDIndirizzo")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Email on Email.IDUtente=u.IDUtente and Email.Codice='Email' and Email.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Tel on Tel.IDUtente=u.IDUtente and Tel.Codice='Tel' and Tel.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Fax on Fax.IDUtente=u.IDUtente and Fax.Codice='Fax' and Fax.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Cel on Cel.IDUtente=u.IDUtente and Cel.Codice='Cel' and Cel.Predefinito=1")
            _StrSql.Append(" left outer join TipiConvenzioni tc on f.IDTipoConvenzione=tc.IDTipoConvenzione")
            'Queste join servono solo per riempire le proprietà usate esclusivamente per la ricerca nell'anagrafica dei CLO
            _StrSql.Append(" LEFT OUTER JOIN VistaVeicoliFornitori v on f.IDFornitore=v.IDFornitore")
            'Queste join servono solo per riempire le proprietà usate esclusivamente per la ricerca nell'anagrafica degli Enti
            _StrSql.Append(" left outer join CollegamentiServiziAggiuntivi csa on f.IDFornitore=csa.IDFornitore and csa.Attivo=1 ")
            _StrSql.Append(" left outer join ServiziAggiuntivi sa on csa.IDServizioAggiuntivo=sa.IDServizioAggiuntivo ")
            _StrSql.Append(" left outer join CollegamentiDelegheIncassi cdi on f.IDFornitore=cdi.IDFornitore and cdi.Attivo=1 ")
            _StrSql.Append(" left outer join DelegheIncassi di on cdi.IDDelegaIncasso=di.IDDelegaIncasso ")
            _StrSql.Append(" left outer join CollegamentiDocumentazioniAggiuntive cda on f.IDFornitore=cda.IDFornitore and cda.Attivo=1 ")
            _StrSql.Append(" left outer join DocumentazioniAggiuntive da on cda.IDDocumentazioneAggiuntiva=da.IDDocumentazioneAggiuntiva ")

            _StrSql.Append(" where isnull(f.cancellato, 0) = 0")


            _StrSql.Append(" ORDER BY IDFornitore,Cognome,Nome")
            Return GetListaCompleta(_StrSql.ToString, True)
        End Function

        Public Shared Function GetFornitoriIntervenuti() As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select f.*, tf.*, u.*, vi.*, Email.Valore as Email, Tel.Valore as Telefono,Fax.Valore as Fax,Cel.Valore as Cellulare ")
            _StrSql.Append(" ,v.targa,v.GPSAttivo,v.NumeroSerialeGPS,c.comune ")
            _StrSql.Append(" from Fornitori f ")
            _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi vi on u.IDIndirizzoResidenza=vi.IDIndirizzo")
            _StrSql.Append(" LEFT OUTER JOIN Comuni c on vi.IDComune=c.IDComune")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Email on Email.IDUtente=u.IDUtente and Email.Codice='Email' and Email.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Tel on Tel.IDUtente=u.IDUtente and Tel.Codice='Tel' and Tel.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Fax on Fax.IDUtente=u.IDUtente and Fax.Codice='Fax' and Fax.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Cel on Cel.IDUtente=u.IDUtente and Cel.Codice='Cel' and Cel.Predefinito=1")
            'Queste join servono solo per riempire le proprietà usate esclusivamente per la ricerca nell'anagrafica dei CLO
            _StrSql.Append(" LEFT OUTER JOIN VistaVeicoliFornitori v on f.IDFornitore=v.IDFornitore")
            _StrSql.Append(" where isnull(f.cancellato, 0) = 0")
            _StrSql.Append(" and tf.codice in('CC', 'GF', 'CFS','PolFerr', 'VVFF', 'PM', 'PP', 'PS', 'PC', 'Altro', '118', 'ATAC', 'AMIA', 'FFSS Cal', 'TPL', 'TE.AM.', 'VAI')")
            _StrSql.Append(" ORDER BY tf.TipoFornitore,Cognome,Nome")
            Return GetLista(_StrSql.ToString, True)
        End Function

        Public Shared Function GetFornitori(ByVal CodFornitore As String) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from Fornitori f ")
            _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" WHERE tf.Codice='" & CodFornitore & "'")
            _StrSql.Append(" and isnull(f.cancellato, 0) = 0")
            _StrSql.Append(" ORDER BY Cognome,Nome")
            Return GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetFornitoriAssicurazioni(ByVal IDAssicurazione As Integer, ByVal CodFornitore As String) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from Fornitori f ")
            _StrSql.Append(" inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore ")
            _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")
            _StrSql.Append(" inner join CollegamentiAssicurazioniFornitori ca on f.idfornitore=ca.idfornitore")
            _StrSql.Append(" WHERE tf.Codice='" & CodFornitore & "'")
            _StrSql.Append(" and isnull(f.cancellato, 0) = 0")
            _StrSql.Append(" and ca.IDAssicurazione = " & IDAssicurazione)
            _StrSql.Append(" ORDER BY Cognome,Nome")
            Return GetLista(_StrSql.ToString)
        End Function

        Private Shared Function GetListaCompleta(ByVal _StrSql As String, Optional ByVal CaricaVeicoli As Boolean = False, Optional ByVal CaricaZone As Boolean = False) As List(Of Fornitore)
            Dim _Fornitori As New List(Of Fornitore)
            Dim _Fornitore As Fornitore = Nothing
            Dim _TipoGenerico As TipoGenerico
            Dim _Persona As Persona
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    Dim IDForn As Integer = DR("IDFornitore")
                    If _Fornitore Is Nothing OrElse _Fornitore.ID <> IDForn Then
                        If _Fornitore IsNot Nothing Then _Fornitori.Add(_Fornitore)
                        _Fornitore = New Fornitore
                        _Fornitore.GetOggetto(DR)
                        _TipoGenerico = New TipoGenerico
                        _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.Fornitore
                        If DataUtility.EsisteCampoDBNonDBNull(DR, "CodiceTipoFornitore") Then _TipoGenerico.Codice = DR("CodiceTipoFornitore")
                        If DataUtility.EsisteCampoDBNonDBNull(DR, "TipoFornitore") Then _TipoGenerico.DescrizioneTipo = DR("TipoFornitore")
                        If DataUtility.EsisteCampoDBNonDBNull(DR, "IDTipoFornitore") Then _TipoGenerico.ID = DR("IDTipoFornitore")
                        _Fornitore.TipoFornitore = _TipoGenerico
                        _Persona = New Persona()
                        _Persona.GetOggetto(DR)
                        _Persona.IndirizzoResidenza.GetOggetto(DR)
                        _Fornitore.Persona = _Persona
                        _Fornitore.Persona.IndirizzoResidenza.GetOggetto(DR)

                        If CaricaZone AndAlso IsNumeric(DR("IDComune")) Then

                            Dim _Zona As New Zona
                            Try

                            Catch ex As Exception

                            End Try
                            _Zona = ZonaController.GetComune(DR("IDComune"))
                            _Fornitore.Zone.Add(_Zona)
                        End If

                    End If

                    If DataUtility.EsisteCampoDBNonDBNull(DR, "IDDocumentazioneAggiuntiva") Then
                        Dim Appo As Integer = DR("IDDocumentazioneAggiuntiva")
                        If _Fornitore.DocumentazioniAggiuntive.FindIndex(Function(_Doc) _Doc.DocumentazioneAggiuntiva.ID.HasValue AndAlso _Doc.DocumentazioneAggiuntiva.ID = Appo) = -1 Then
                            Dim _DocumentazioneAggiuntiva = New DocumentazioneAggiuntiva
                            _DocumentazioneAggiuntiva.GetOggetto(DR)
                            _Fornitore.DocumentazioniAggiuntive.Add(_DocumentazioneAggiuntiva)
                        End If
                    End If

                    If DataUtility.EsisteCampoDBNonDBNull(DR, "IDDelegaIncasso") Then
                        Dim Appo As Integer = DR("IDDelegaIncasso")
                        If _Fornitore.DelegheIncasso.FindIndex(Function(_Del) _Del.Delega.ID = Appo) = -1 Then
                            Dim _DelegaIncasso = New DelegaIncasso
                            _DelegaIncasso.GetOggetto(DR)
                            _Fornitore.DelegheIncasso.Add(_DelegaIncasso)
                        End If
                    End If
                    If DataUtility.EsisteCampoDBNonDBNull(DR, "IDServizioAggiuntivo") Then
                        Dim Appo As Integer = DR("IDServizioAggiuntivo")
                        If _Fornitore.ServiziAggiuntivi.FindIndex(Function(_Serv) _Serv.Servizio.ID = Appo) = -1 Then
                            Dim _ServizioAggiuntivo = New ServizioAggiuntivo
                            _ServizioAggiuntivo.GetOggetto(DR)
                            _Fornitore.ServiziAggiuntivi.Add(_ServizioAggiuntivo)
                        End If
                    End If

                    If DataUtility.EsisteCampoDBNonDBNull(DR, "IDContatto") Then
                        Dim Appo As Integer = DR("IDContatto")
                        Dim _TipoContatto As String = DR("ContattoCodice")
                        If DR("ContattoPredefinito") IsNot DBNull.Value AndAlso DR("ContattoPredefinito") = "1" Then
                            Select Case _TipoContatto.ToUpper
                                Case "Tel".ToUpper
                                    _Fornitore.Telefono = DR("Contatto")
                                Case "Email".ToUpper
                                    _Fornitore.Email = DR("Contatto")
                                Case "Fax".ToUpper
                                    _Fornitore.Fax = DR("Contatto")
                                Case "Cel".ToUpper
                                    _Fornitore.Cellulare = DR("Contatto")
                            End Select
                        End If

                        If _Fornitore.Persona.Contatti.FindIndex(Function(_Cont) _Cont.ID = Appo) = -1 Then
                            Dim _contatto = New Contatto
                            _contatto.GetOggetto(DR)
                            _Fornitore.Persona.Contatti.Add(_contatto)
                        End If
                    End If
                    If CaricaVeicoli Then
                        If DataUtility.EsisteCampoDBNonDBNull(DR, "IDVeicolo") Then
                            Dim Appo As Integer = DR("IDVeicolo")
                            If _Fornitore.Veicoli.FindIndex(Function(_Vei) _Vei.ID = Appo) = -1 Then
                                Dim _Veicolo = New Veicolo
                                _Veicolo.GetOggetto(DR)
                                _Fornitore.Veicoli.Add(_Veicolo)
                            End If
                        End If
                    End If

                    ' _Fornitori.Add(_Fornitore)
                Next
                If _Fornitore IsNot Nothing Then _Fornitori.Add(_Fornitore)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Fornitori
        End Function

        Private Shared Function GetLista(ByVal _StrSql As String, Optional ByVal CaricaVeicoli As Boolean = False, Optional ByVal CaricaZone As Boolean = False) As List(Of Fornitore)
            Dim _Fornitori As New List(Of Fornitore)
            Dim _Fornitore As Fornitore
            Dim _TipoGenerico As TipoGenerico
            Dim _Persona As Persona
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _Fornitore = New Fornitore
                    _Fornitore.GetOggetto(DR)
                    _TipoGenerico = New TipoGenerico
                    _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.Fornitore
                    _TipoGenerico.GetOggetto(DR)
                    _Fornitore.TipoFornitore = _TipoGenerico
                    _Persona = New Persona()
                    _Persona.GetOggetto(DR)
                    _Persona.IndirizzoResidenza.GetOggetto(DR)
                    ' _Persona.Contatti = ContattoController.GetListaContatti(_Persona.ID)
                    _Fornitore.Persona = _Persona
                    _Fornitore.Persona.IndirizzoResidenza.GetOggetto(DR)
                    If CaricaVeicoli Then
                        Dim _Veicolo As New Veicolo
                        _Veicolo.GetOggetto(DR)
                        _Fornitore.Veicoli.Add(_Veicolo)
                        _Fornitore.VeicoloPratica = _Veicolo
                    End If
                    If CaricaZone AndAlso DR("IDComune") IsNot DBNull.Value AndAlso IsNumeric(DR("IDComune")) Then

                        Dim _Zona As New Zona
                        _Zona = ZonaController.GetComune(DR("IDComune"))
                        _Fornitore.Zone.Add(_Zona)

                    End If
                    ' _Fornitore.Veicoli = VeicoloController.GetVeicoliFornitore(_Fornitore.ID)
                    _Fornitori.Add(_Fornitore)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Fornitori
        End Function

        Public Shared Function FillDDLTipi(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            dt = DM.GetDataTable("Select IdTipoFornitore, TipoFornitore from TipiFornitori ORDER BY 2")
            DM.Dispose()
            Return dt
        End Function
        Public Shared Function FillDDLTipiContratti(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Using DM As New DataManager
                dt = DM.GetDataTable("Select IdTipoContratto, TipoContratto from TipiContratti ORDER BY 2")
            End Using
            Return dt
        End Function

        Public Shared Function FillDDLTipiFornitoriIntervenuti(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select IdTipoFornitore, TipoFornitore from TipiFornitori tf")
            _StrSql.Append(" where tf.codice not in('CLO','Enti','Sup','Ref','Com','CeLi','Liq','Per','Fe')")

            dt = DM.GetDataTable(_StrSql.ToString)
            DM.Dispose()
            Return dt
        End Function

        Public Shared Function FillDocumentazioniAggiuntive(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDDocumentazioneAggiuntiva,DocumentazioneAggiuntiva from DocumentazioniAggiuntive")
            dt = DM.GetDataTable(_StrSql.ToString)
            DM.Dispose()
            Return dt
        End Function

        Public Shared Function FillDelegheIncassi(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDDelegaIncasso,DelegaIncasso from DelegheIncassi")
            dt = DM.GetDataTable(_StrSql.ToString)
            DM.Dispose()
            Return dt
        End Function
        Public Shared Function FillServiziAggiuntivi(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDServizioAggiuntivo,ServizioAggiuntivo from ServiziAggiuntivi")
            dt = DM.GetDataTable(_StrSql.ToString)
            DM.Dispose()
            Return dt
        End Function
        Public Shared Function FillTipiConvenzione(ByVal idUtente As Integer, ByVal IdCommittente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDTipoConvenzione,TipoConvenzione from TipiConvenzioni")
            dt = DM.GetDataTable(_StrSql.ToString)
            DM.Dispose()
            Return dt
        End Function

        Public Shared Function GetFornitoriPerAllineamentoRID() As List(Of Fornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select f.*")
            _StrSql.Append(" from")
            _StrSql.Append(" VistaFornitori F")
            _StrSql.Append(" where")
            _StrSql.Append(" f.CodiceTipoFornitore='CLO'")
            _StrSql.Append(" AND F.Cancellato=0")
            _StrSql.Append(" AND F.Abilitato=1")
            _StrSql.Append(" and not f.AllineamentoRidInviato= 1 ")
            _StrSql.Append(" and ImportoTotale>0")
            _StrSql.Append(" and DataUltimaRata>getdate()")

            Return GetLista(_StrSql.ToString)
        End Function

#End Region

        'Public GetListaFornitori As IEnumerable(Of Fornitore) = From forni In GetFornitori()
        Public GetListaFornitoriIntervenuti As IEnumerable(Of Fornitore) = From forni In GetFornitoriIntervenuti()
        Public Shared Function SetChiavi(ByVal _Fornitore As Fornitore) As Fornitore
            For Each r As Risorsa In _Fornitore.Allegati
                With r
                    .Chiave1 = _Fornitore.ID
                    .Chiave2 = String.Empty
                    .Chiave3 = "FileFornitore"
                    .Chiave4 = "0"
                End With
            Next

            Return _Fornitore
        End Function

        Public Shared Function SetChiaviDeleghe(ByVal _Fornitore As Fornitore) As Fornitore
            For Each r As Risorsa In _Fornitore.AllegatiDeleghe
                With r
                    .Chiave1 = _Fornitore.ID
                    .Chiave2 = String.Empty
                    .Chiave3 = "DelegaFornitore"
                    .Chiave4 = "0"
                End With
            Next

            Return _Fornitore
        End Function

        Public Shared Function SetChiaviContrattiConvenzione(ByVal _Fornitore As Fornitore) As Fornitore
            For Each r As Risorsa In _Fornitore.ContrattiConvenzione
                With r
                    .Chiave1 = _Fornitore.ID
                    .Chiave2 = String.Empty
                    .Chiave3 = "ContrattoConvenzione"
                    .Chiave4 = "0"
                End With
            Next

            Return _Fornitore
        End Function
        Public Shared Function RicercaFornitori(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Fornitore)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select ")
            _StrSql.Append(" f.* ,CONT.IDContatto, CONT.Valore as Contatto,CONT.Predefinito as ContattoPredefinito, CONT.Codice as ContattoCodice ")
            _StrSql.Append(" ,v.IDVeicolo,v.targa,v.Telaio,v.GPSAttivo,v.NumeroSerialeGPS,v.MatricolaDotazione ")
            _StrSql.Append(" ,sa.IDServizioAggiuntivo ")
            _StrSql.Append(" ,sa.ServizioAggiuntivo ")
            _StrSql.Append(" ,di.IDDelegaIncasso  ")
            _StrSql.Append(" ,di.DelegaIncasso ")
            _StrSql.Append(" ,da.IDDocumentazioneAggiuntiva ")
            _StrSql.Append(" ,da.DocumentazioneAggiuntiva ")
            'ae:20140120 aggiunta Ente CS di appartenenza per mostrarlo nella gridview dei Dealer
            _StrSql.Append(" ,EnteCS=(select top 1 isnull(f0.nominativo,'') from VistaFornitori f0 ")
            _StrSql.Append(" inner join CollegamentiFornitoriFornitori cff on cff.IDFornitore=f.IDFornitore and cff.Attivo=1 and cff.DataCancellazione is null ")
            _StrSql.Append(" where f0.IDFornitore=cff.IDFornitoreCollegato and f0.Cancellato=0 and f0.IDTipoFornitore=41 /*EnteCS*/)")
            '---------------------------
            _StrSql.Append(" from ( ")
            _StrSql.Append("select ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" f.*,  vi.*,tc.TipoConvenzione")
            _StrSql.Append(" from VistaFornitori f ")
            If _HashTable.ContainsKey("Targa") Or _HashTable.ContainsKey("Telaio") Then
                _StrSql.Append(" INNER JOIN (")
                _StrSql.Append(" select distinct IDFornitore from VistaVeicoliFornitori v where 1=1")
                If _HashTable.ContainsKey("Targa") Then _StrSql.Append(" and v.Targa like '" & _HashTable("Targa").ToString & "%'")
                If _HashTable.ContainsKey("Telaio") Then _StrSql.Append(" and v.Telaio like '" & _HashTable("Telaio").ToString & "%'")
                If _HashTable.ContainsKey("MatricolaDotazione") Then _StrSql.Append(" and v.MatricolaDotazione like '" & _HashTable("MatricolaDotazione").ToString & "%'")
                _StrSql.Append(" ) VVF ON F.IDFornitore=VVF.IDFornitore")
            End If
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi vi on f.IDIndirizzoResidenza=vi.IDIndirizzo")
            _StrSql.Append(" left outer join TipiConvenzioni tc on f.IDTipoConvenzione=tc.IDTipoConvenzione")
            _StrSql.Append(" where isnull(f.cancellato, 0) = 0")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Persona.Denominazione".ToLower
                        _StrSql.Append(" AND f.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")

                    Case "TipoFornitore.Codice".ToLower
                        _StrSql.Append(" AND f.CodiceTipoFornitore ='" & _HashTable(Prop).ToString & "'")

                    Case "TipoFornitore.ID".ToLower
                        _StrSql.Append(" AND f.IDTipoFornitore =" & _HashTable(Prop).ToString)

                    Case "Abilitato".ToLower
                        _StrSql.Append(" AND isnull(f.Abilitato,0) =" & Varie.CBoolean(_HashTable(Prop)).ToBit)

                    Case "Persona.IndirizzoResidenza.Regione".ToLower
                        _StrSql.Append(" AND VI.Regione like '" & _HashTable(Prop).ToString & "%'")

                    Case "Persona.IndirizzoResidenza.SiglaProvincia".ToLower
                        _StrSql.Append(" AND (")
                        _StrSql.Append(" VI.SiglaProvincia like '" & _HashTable(Prop).ToString & "%'")
                        _StrSql.Append(" OR")
                        _StrSql.Append(" VI.Provincia like '" & _HashTable(Prop).ToString & "%'")
                        _StrSql.Append(" )")

                    Case "Persona.IndirizzoResidenza.Provincia".ToLower
                        _StrSql.Append(" AND VI.Provincia like '" & _HashTable(Prop).ToString & "%'")

                    Case "Persona.IndirizzoResidenza.Comune".ToLower
                        _StrSql.Append(" AND VI.Comune like '" & _HashTable(Prop).ToString & "%'")

                        'Case "Targa".ToLower
                        '    _StrSql.Append(" AND V.Targa like '" & _HashTable(Prop).ToString & "%'")

                        'Case "MatricolaDotazione".ToLower
                        '    _StrSql.Append(" AND V.MatricolaDotazione like '" & _HashTable(Prop).ToString & "%'")

                    Case "DocumentazioniAggiuntive.DocumentazioneAggiuntiva.ID".ToLower
                        _StrSql.Append(" and f.IDFornitore in (select IDFornitore from CollegamentiDocumentazioniAggiuntive where IDDocumentazioneAggiuntiva in(" & _HashTable(Prop).ToString & ") AND Attivo=1)")

                    Case "DelegheIncasso.Delega.ID".ToLower
                        _StrSql.Append(" and f.IDFornitore in (select IDFornitore from CollegamentiDelegheIncassi CDI where CDI.IDDelegaIncasso in(" & _HashTable(Prop).ToString & ") AND Attivo=1)")

                    Case "ContrattoFornitore.TipoContratto.ID".ToLower
                        _StrSql.Append(" and f.IDFornitore in (select IDFornitore from CollegamentiFornitoriTipiContratti CFC where CFC.IdTipoContratto in(" & _HashTable(Prop).ToString & ") AND Attivo=1)")

                    Case "ServiziAggiuntivi.Servizio.ID".ToLower
                        _StrSql.Append(" and f.IDFornitore in (select IDFornitore from CollegamentiServiziAggiuntivi CSA where CSA.IDServizioAggiuntivo in(" & _HashTable(Prop).ToString & ") AND Attivo=1)")

                    Case "TipoConvenzione.ID".ToLower
                        _StrSql.Append(" and f.IDTipoConvenzione=" & _HashTable(Prop).ToString)

                    Case "CreditoDiServizio".ToLower
                        _StrSql.Append(" and  f.CreditoDiServizio=" & Utility.Varie.CBoolean(_HashTable(Prop)).ToBit)

                    Case "Corpo".ToLower
                        _StrSql.Append(" and f.CodiceTipoFornitore in ('CC', 'GF', 'CFS','PolFerr', 'VVFF', 'PM', 'PP', 'PS', 'PC', 'Altro', '118', 'ATAC', 'AMIA', 'FFSS Cal', 'TPL', 'TE.AM.', 'VAI')")

                    Case "Bonifica".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then
                            _StrSql.Append(" AND f.Bonifica=1")
                        Else
                            _StrSql.Append(" AND f.Bonifica=0")
                        End If
                    Case "Infrastruttura".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then
                            _StrSql.Append(" AND f.Infrastruttura=1")
                        Else
                            _StrSql.Append(" AND f.Infrastruttura=0")
                        End If

                    Case "Trasparenza".ToLower
                        _StrSql.Append(" and  f.Trasparenza=" & Utility.Varie.CBoolean(_HashTable(Prop)).ToBit)

                    Case "Rinnovo".ToLower
                        _StrSql.Append(" and  f.Rinnovo=" & Utility.Varie.CBoolean(_HashTable(Prop)).ToBit)
                    Case "Consip".ToLower
                        _StrSql.Append(" and  f.Consip=" & Utility.Varie.CBoolean(_HashTable(Prop)).ToBit)
                    Case "TipoContratto".ToLower
                        _StrSql.Append(" and  f.Consip=" & Utility.Varie.CBoolean(_HashTable(Prop)).ToBit)

                End Select
            Next
            _StrSql.Append(" ) F")
            'Queste join servono solo per riempire le proprietà usate esclusivamente per la ricerca nell'anagrafica degli Enti
            _StrSql.Append(" left outer join CollegamentiServiziAggiuntivi csa on f.IDFornitore=csa.IDFornitore and csa.Attivo=1 ")
            _StrSql.Append(" left outer join ServiziAggiuntivi sa on csa.IDServizioAggiuntivo=sa.IDServizioAggiuntivo ")
            _StrSql.Append(" left outer join CollegamentiDelegheIncassi cdi on f.IDFornitore=cdi.IDFornitore and cdi.Attivo=1 ")
            _StrSql.Append(" left outer join DelegheIncassi di on cdi.IDDelegaIncasso=di.IDDelegaIncasso ")
            _StrSql.Append(" left outer join CollegamentiDocumentazioniAggiuntive cda on f.IDFornitore=cda.IDFornitore and cda.Attivo=1 ")
            _StrSql.Append(" left outer join DocumentazioniAggiuntive da on cda.IDDocumentazioneAggiuntiva=da.IDDocumentazioneAggiuntiva ")
            '-------
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti CONT on CONT.IDUtente=f.IDUtente")
            _StrSql.Append(" LEFT OUTER JOIN VistaVeicoliFornitori v on f.IDFornitore=v.IDFornitore")
            _StrSql.Append(" ORDER BY IDFornitore,f.Nominativo")
            Return GetListaCompleta(_StrSql.ToString, True)
        End Function
        Public Shared Function ListaPenneFornitore(ByVal _IDFornitore As Integer) As List(Of PennaFornitore)
            Dim DM As New DataManager
            Dim _List As New List(Of PennaFornitore)
            Try
                _List = ListaPenneFornitore(DM, _IDFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function ListaPenneFornitore(ByVal DM As DataManager, ByVal _IDFornitore As Integer) As List(Of PennaFornitore)
            Dim _List As New List(Of PennaFornitore)
            Dim DT As DataTable = DM.GetDataTable("select * from CollegamentoPenneFornitori where DataCancellazione is null AND IDFornitore=" & _IDFornitore)
            For Each DR As DataRow In DT.Rows
                Dim _Penna As New PennaFornitore
                _Penna.GetOggetto(DR)
                _List.Add(_Penna)
            Next
            Return _List
        End Function
        Public Shared Function StatisticaMezziInterventoTrasparenza(ByVal IDFornitore As Integer) As DataTable
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select")
            _StrSql.Append(" ltrim(SUBSTRING (V.TipoMezzo,CHARINDEX('Saldo intervento',V.TipoMezzo)+LEN('Saldo intervento'),LEN(V.TipoMezzo)-LEN('Saldo intervento'))) as TipoMezzo")
            _StrSql.Append(" ,COUNT(*) AS Contatore")
            _StrSql.Append(" from")
            _StrSql.Append(" DatiDocumenti DD")
            _StrSql.Append(" INNER JOIN vTrasparenza T ON DD.IDDatiDocumento=T.IDDatiDocumento")
            _StrSql.Append(" INNER JOIN CollegamentiPraticheFornitori CPF ON T.IDDatiDocumento=CPF.IDDatiDocPratica and CPF.DataCancellazione is null")
            _StrSql.Append(" INNER JOIN VistaFornitori VF ON CPF.IDFornitore=VF.IDFornitore")
            _StrSql.Append(" INNER JOIN VistaVeicoli V ON CPF.IDMEzzo=V.IDVeicolo")
            _StrSql.Append(" where")
            _StrSql.Append(" DD.DataDocumento between DATEADD(mm, DATEDIFF(mm, 0, GETDATE()), 0)")
            _StrSql.Append(" AND DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,GETDATE())+1,0))")
            _StrSql.Append(" and CPF.IDFornitore=" & IDFornitore.ToString)
            _StrSql.Append(" group by ltrim(SUBSTRING (V.TipoMezzo,CHARINDEX('Saldo intervento',V.TipoMezzo)+LEN('Saldo intervento'),LEN(V.TipoMezzo)-LEN('Saldo intervento')))")

            Dim DM As New DataManager
            Dim DT As DataTable = Nothing
            Try
                DT = DM.GetDataTable(_StrSql.ToString)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return DT
        End Function
    End Class
End Namespace