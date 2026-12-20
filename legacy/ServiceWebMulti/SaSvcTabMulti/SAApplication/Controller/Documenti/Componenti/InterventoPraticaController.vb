Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Controller.Supporto.Anagrafica
Namespace Controller.Documenti.Componenti

    Public Class InterventoPraticaController

#Region "GetOggetto"

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDFornitore As Integer?, ByVal IDPratica As Integer?) As InterventoPratica
            Dim _InterventoPratica As New InterventoPratica
            _InterventoPratica.IDFornitore = IDFornitore
            _InterventoPratica.IDPratica = IDPratica
            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select cpf.*,inf.IDDatiDocInfrazione ")
            _StrSql.Append(" from CollegamentiPraticheFornitori cpf  ")
            _StrSql.Append(" left outer join ")
            _StrSql.Append(" ( ")
            _StrSql.Append(" select distinct i.IDDatiDocumento as IDDatiDocInfrazione,di.IDDatiDocPratica,i.IDFornitore ")
            _StrSql.Append(" from  ")
            _StrSql.Append(" Infrazioni i ")
            _StrSql.Append(" inner join DettagliInfrazioni di on i.IDDatiDocumento=di.IDDatiDocInfrazione ")
            _StrSql.Append(" Where i.IDFornitore=" & IDFornitore.ToString)
            _StrSql.Append(" AND di.IDDatiDocPratica=" & IDPratica.ToString)
            _StrSql.Append(" ) inf on cpf.IDDatiDocPratica=inf.IDDatiDocPratica and cpf.IDFornitore=inf.IDFornitore  ")
            _StrSql.Append(" Where CPF.IDFornitore=" & IDFornitore.ToString)
            _StrSql.Append(" AND CPF.IDPratica=" & IDPratica.ToString)
            _StrSql.Append(" and CPF.IDTipoIntervento is null")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                Dim DR As DataRow = DT.Rows(0)
                _InterventoPratica.GetOggetto(DR)
            Else
                Throw New GretaEasyEccezione("Fornitore non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _InterventoPratica
        End Function
#End Region
#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _InterventoPratica As InterventoPratica) As InterventoPratica
            Dim _StrSql As StringBuilder
            If _InterventoPratica.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheFornitori Where IDCollegamentoPraticaFornitore=" & _InterventoPratica.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _InterventoPratica.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)

                        If _InterventoPratica.Fornitore.TipoFornitore.Codice = "CLO" AndAlso _InterventoPratica.Principale AndAlso _InterventoPratica.DataChiamata.HasValue AndAlso _InterventoPratica.DataArrivo.HasValue Then
                            Dim p As Oggetti.Documenti.Pratica = PraticaController.GetOggetto(DM, _InterventoPratica.IdUtente, _InterventoPratica.IDPratica)
                            If p.CodiceStatoDocumento = "2" Then
                                Dim RitadoConsentito As Integer = 60
                                If SAApplication.Utility.FunzioniData.GiornoFestivo(_InterventoPratica.DataChiamata.Value) OrElse _
                                    Hour(_InterventoPratica.DataChiamata) >= 22 OrElse _
                                    Hour(_InterventoPratica.DataChiamata) <= 6 Then RitadoConsentito = 75

                                If DateDiff(DateInterval.Minute, _InterventoPratica.DataChiamata.Value, _InterventoPratica.DataArrivo.Value) > RitadoConsentito Then
                                    InfrazioneController.GestioneRitardo(DM, _InterventoPratica)
                                End If
                            End If
                        End If
                        If _InterventoPratica.Tariffari IsNot Nothing Then
                            For Each _Tariff As Tariffario In _InterventoPratica.Tariffari
                                _Tariff.IDPratica = _InterventoPratica.IDPratica
                                _Tariff.IDFornitore = _InterventoPratica.IDFornitore
                                _Tariff.IdUtenteCreazione = _InterventoPratica.IdUtenteCreazione
                                _Tariff.DataCreazione = _InterventoPratica.DataCreazione
                                _Tariff.IdUtente = _InterventoPratica.IdUtente
                                _Tariff.DataOperazione = _InterventoPratica.DataOperazione
                                _Tariff.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                                _Tariff.DataCancellazione = _InterventoPratica.DataCancellazione
                                _Tariff.IdUtenteCancellazione = _InterventoPratica.IdUtenteCancellazione


                                TariffarioController.Aggiorna(DM, _Tariff)
                            Next
                        End If
                        

                        If _InterventoPratica.DotazioniUsate IsNot Nothing Then
                            For Each _Dot As Dotazione In _InterventoPratica.DotazioniUsate
                                _Dot.IDPratica = _InterventoPratica.IDPratica
                                _Dot.IdUtenteCreazione = _InterventoPratica.IdUtenteCreazione
                                _Dot.DataCreazione = _InterventoPratica.DataCreazione
                                _Dot.IDUtente = _InterventoPratica.IdUtente
                                _Dot.DataOperazione = _InterventoPratica.DataOperazione
                                _Dot.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                                _Dot.DataCancellazione = _InterventoPratica.DataCancellazione
                                _Dot.IdUtenteCancellazione = _InterventoPratica.IdUtenteCancellazione


                                DotazioneController.Aggiorna(DM, _Dot)
                            Next
                        End If
                       
                        If _InterventoPratica.Materiali IsNot Nothing Then
                            For Each _Materiale As Materiale In _InterventoPratica.Materiali
                                _Materiale.IDPratica = _InterventoPratica.IDPratica
                                _Materiale.IDFornitore = _InterventoPratica.IDFornitore
                                _Materiale.IdUtenteCreazione = _InterventoPratica.IdUtenteCreazione
                                _Materiale.DataCreazione = _InterventoPratica.DataCreazione
                                _Materiale.IDUtente = _InterventoPratica.IdUtente
                                _Materiale.DataOperazione = _InterventoPratica.DataOperazione
                                _Materiale.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                                _Materiale.DataCancellazione = _InterventoPratica.DataCancellazione
                                _Materiale.IdUtenteCancellazione = _InterventoPratica.IdUtenteCancellazione


                                MaterialeController.Aggiorna(DM, _Materiale)
                            Next
                        End If
                       
                        If _InterventoPratica.RifiutiPericolosi IsNot Nothing Then
                            For Each _Rifiuto As Rifiuto In _InterventoPratica.RifiutiPericolosi
                                _Rifiuto.IDPratica = _InterventoPratica.IDPratica
                                _Rifiuto.IdUtente = _InterventoPratica.IdUtente
                                If _InterventoPratica.DataCancellazione.HasValue Then
                                    _Rifiuto.DataCancellazione = _InterventoPratica.DataCancellazione
                                    _Rifiuto.IdUtenteCancellazione = _InterventoPratica.IdUtenteCancellazione
                                End If
                                _Rifiuto.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                                RifiutoController.Aggiorna(DM, _Rifiuto)
                            Next
                        End If
                        If _InterventoPratica.RifiutiNonPericolosi IsNot Nothing Then
                            For Each _Rifiuto As Rifiuto In _InterventoPratica.RifiutiNonPericolosi
                                _Rifiuto.IDPratica = _InterventoPratica.IDPratica
                                _Rifiuto.IdUtente = _InterventoPratica.IdUtente
                                _Rifiuto.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                                If _InterventoPratica.DataCancellazione.HasValue Then
                                    _Rifiuto.DataCancellazione = _InterventoPratica.DataCancellazione
                                    _Rifiuto.IdUtenteCancellazione = _InterventoPratica.IdUtenteCancellazione
                                End If
                                RifiutoController.Aggiorna(DM, _Rifiuto)
                            Next
                        End If
                    End If
                    End If
            Else
                    _InterventoPratica = Inserisci(DM, _InterventoPratica)
            End If
            Return _InterventoPratica
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _InterventoPratica As InterventoPratica) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _InterventoPratica As InterventoPratica) As InterventoPratica
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _InterventoPratica.IdUtenteCreazione.HasValue Then _InterventoPratica.IdUtenteCreazione = _InterventoPratica.IdUtente
                If Not _InterventoPratica.DataCreazione.HasValue Then _InterventoPratica.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheFornitori Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _InterventoPratica.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _InterventoPratica.ID = CInt(DM.ExScalarSql("select @@identity"))


                If _InterventoPratica.Fornitore.TipoFornitore.Codice = "CLO" AndAlso _InterventoPratica.Principale AndAlso _InterventoPratica.DataChiamata.HasValue AndAlso _InterventoPratica.DataArrivo.HasValue Then
                    Dim p As Oggetti.Documenti.Pratica = PraticaController.GetOggetto(DM, _InterventoPratica.IdUtente, _InterventoPratica.IDPratica)
                    If p.CodiceStatoDocumento = "2" Then
                        Dim RitadoConsentito As Integer = 60
                        If SAApplication.Utility.FunzioniData.GiornoFestivo(_InterventoPratica.DataChiamata.Value) OrElse _
                            Hour(_InterventoPratica.DataChiamata) >= 22 OrElse _
                            Hour(_InterventoPratica.DataChiamata) <= 6 Then RitadoConsentito = 75

                        If DateDiff(DateInterval.Minute, _InterventoPratica.DataChiamata.Value, _InterventoPratica.DataArrivo.Value) > RitadoConsentito Then
                            InfrazioneController.GestioneRitardo(DM, _InterventoPratica)
                        End If
                    End If
                End If

                If _InterventoPratica.Tariffari IsNot Nothing Then
                    For Each _Tariff As Tariffario In _InterventoPratica.Tariffari
                        _Tariff.IDPratica = _InterventoPratica.IDPratica
                        _Tariff.IDFornitore = _InterventoPratica.IDFornitore
                        _Tariff.IdUtenteCreazione = _InterventoPratica.IdUtenteCreazione
                        _Tariff.DataCreazione = _InterventoPratica.DataCreazione
                        _Tariff.IdUtente = _InterventoPratica.IdUtente
                        _Tariff.DataOperazione = _InterventoPratica.DataOperazione
                        _Tariff.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                        TariffarioController.Aggiorna(DM, _Tariff)
                    Next
                End If
                If _InterventoPratica.DotazioniUsate IsNot Nothing Then
                    For Each _Dot As Dotazione In _InterventoPratica.DotazioniUsate
                        _Dot.IDPratica = _InterventoPratica.IDPratica
                        _Dot.IdUtenteCreazione = _InterventoPratica.IdUtenteCreazione
                        _Dot.DataCreazione = _InterventoPratica.DataCreazione
                        _Dot.IDUtente = _InterventoPratica.IdUtente
                        _Dot.DataOperazione = _InterventoPratica.DataOperazione
                        _Dot.IDCollegamentoPraticaFornitore = _InterventoPratica.ID

                        DotazioneController.Aggiorna(DM, _Dot)
                    Next
                End If
                If _InterventoPratica.Materiali IsNot Nothing Then
                    For Each _Materiale As Materiale In _InterventoPratica.Materiali
                        _Materiale.IDPratica = _InterventoPratica.IDPratica
                        _Materiale.IDFornitore = _InterventoPratica.IDFornitore
                        _Materiale.IdUtenteCreazione = _InterventoPratica.IdUtenteCreazione
                        _Materiale.DataCreazione = _InterventoPratica.DataCreazione
                        _Materiale.IDUtente = _InterventoPratica.IdUtente
                        _Materiale.DataOperazione = _InterventoPratica.DataOperazione
                        _Materiale.IDCollegamentoPraticaFornitore = _InterventoPratica.ID

                        MaterialeController.Aggiorna(DM, _Materiale)
                    Next
                End If
                If _InterventoPratica.RifiutiPericolosi IsNot Nothing Then
                    For Each _Rifiuto As Rifiuto In _InterventoPratica.RifiutiPericolosi
                        _Rifiuto.IDPratica = _InterventoPratica.IDPratica
                        _Rifiuto.IdUtente = _InterventoPratica.IdUtente
                        _Rifiuto.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                        RifiutoController.Aggiorna(DM, _Rifiuto)
                    Next
                End If
                If _InterventoPratica.RifiutiNonPericolosi IsNot Nothing Then
                    For Each _Rifiuto As Rifiuto In _InterventoPratica.RifiutiNonPericolosi
                        _Rifiuto.IDPratica = _InterventoPratica.IDPratica
                        _Rifiuto.IdUtente = _InterventoPratica.IdUtente
                        _Rifiuto.IDCollegamentoPraticaFornitore = _InterventoPratica.ID
                        RifiutoController.Aggiorna(DM, _Rifiuto)
                    Next
                End If
                End If
                Return _InterventoPratica
        End Function

        Public Shared Function Ricerca(ByVal DM As DataManager, ByVal _InterventoPratica As InterventoPratica) As System.Collections.Generic.List(Of IOggetto)
            Dim _StrSql = New StringBuilder("")
            Dim _ListInterventi As New List(Of IOggetto)
            _StrSql.Append("Select B.IDFornitore as ID ,* from Fornitori B Where 1=1")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _InterventoPraticaRicercati As New InterventoPratica()
                _InterventoPraticaRicercati.GetOggetto(DR)
                _ListInterventi.Add(_InterventoPratica)
            Next
            Return _ListInterventi
        End Function

#End Region
#Region "Liste"
        Public Shared Function GetInterventiPratica(ByVal DM As DataManager, ByVal IDPratica As Integer?, ByVal IDTipoFornitore As Integer?) As List(Of InterventoPratica)
            Dim _InterventiPratica As New List(Of InterventoPratica)

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If IDPratica.HasValue Then
                    Dim _StrSql As New StringBuilder

                    _StrSql.Append("select ")
                    _StrSql.Append(" CPF.IDCollegamentoPraticaFornitore")
                    _StrSql.Append(" ,F.IDFornitore ")
                    _StrSql.Append(" ,F.IDUtente ")
                    _StrSql.Append(" ,U.Nome ")
                    _StrSql.Append(" ,F.NoteSalaOperativa ")
                    _StrSql.Append(" ,U.Cognome ")
                    _StrSql.Append(" ,CPF.IDProvincia ")
                    _StrSql.Append(" ,CPF.IDMezzo ")
                    _StrSql.Append(" ,p.Provincia ")
                    _StrSql.Append(" ,p.idregione ")
                    _StrSql.Append(" ,DataChiamata ")
                    _StrSql.Append(" ,DataArrivo ")
                    _StrSql.Append(" ,CoordinataX ")
                    _StrSql.Append(" ,CoordinataY ")
                    _StrSql.Append(" ,DataTermineLavori ")
                    _StrSql.Append(" ,LatitudineTermine ")
                    _StrSql.Append(" ,LongitudineTermine ")
                    _StrSql.Append(" ,DataArrivoOperatoriAggiuntivi ")
                    _StrSql.Append(" ,DataTermineLavoriOperatoriAggiuntivi ")
                    _StrSql.Append(" ,Principale ")
                    _StrSql.Append(" ,CompilatoreModulo ")
                    _StrSql.Append(" ,inf.IDDatiDocInfrazione ")
                    _StrSql.Append(" ,CPF.IDTipoTariffarioCS ")
                    _StrSql.Append(" ,v.IDTipoMezzo ")

                    _StrSql.Append(" FROM Fornitori F")
                    _StrSql.Append(" INNER JOIN CollegamentiPraticheFornitori CPF ON F.IdFornitore=CPF.IdFornitore")
                    _StrSql.Append(" INNER JOIN Utenti U ON F.IdUtente=U.IdUtente")
                    _StrSql.Append(" Left outer join Province p on CPF.idprovincia=p.idprovincia")
                    _StrSql.Append(" Left outer join Veicoli v on CPF.idmezzo=v.idveicolo")

                    _StrSql.Append(" left outer join ")
                    _StrSql.Append(" ( ")
                    _StrSql.Append(" select distinct di.IDDatiDocInfrazione,di.IDDatiDocPratica,di.IDFornitore ")
                    _StrSql.Append(" from  ")
                    _StrSql.Append(" VistaDettagliInfrazioni di ")
                    _StrSql.Append(" Where di.IDDatiDocPratica=" & IDPratica.ToString)
                    _StrSql.Append(" ) inf on cpf.IDDatiDocPratica=inf.IDDatiDocPratica and cpf.IDFornitore=inf.IDFornitore  ")

                    _StrSql.Append(" WHERE CPF.DataCancellazione is null AND CPF.IDDatiDocPratica=" & IDPratica.ToString)
                    _StrSql.Append(" AND CPF.IDTipoIntervento is null")
                    _StrSql.Append(" AND F.IDTipoFornitore=" & IDTipoFornitore.ToString)
                    _StrSql.Append(" Order by Cognome,Nome")


                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    Dim _InterventoPratica As InterventoPratica
                    For Each DR As DataRow In DT.Rows
                        _InterventoPratica = New InterventoPratica
                        _InterventoPratica.GetOggetto(DR)
                        _InterventoPratica.Mezzo.GetOggetto(DR)
                        _InterventoPratica.Fornitore.GetOggetto(DR)
                        _InterventoPratica.Fornitore.Persona.GetOggetto(DR)
                        _InterventoPratica.Zona.GetOggetto(DR)
                        _InterventoPratica.DotazioniUsate = DotazioneController.GetDotazioniUsate(DM, _InterventoPratica.Fornitore.IDCollegamentoPraticaFornitore, IDPratica.Value, _InterventoPratica.Fornitore.ID)
                        _InterventoPratica.Tariffari = TariffarioController.GetTariffari(DM, _InterventoPratica.Fornitore.IDCollegamentoPraticaFornitore, IDPratica.Value, _InterventoPratica.Fornitore.ID, Tariffario.Tipologie.Fornitore)
                        _InterventoPratica.Materiali = MaterialeController.GetMateriali(DM, _InterventoPratica.Fornitore.IDCollegamentoPraticaFornitore, IDPratica.Value, _InterventoPratica.Fornitore.ID)
                        _InterventoPratica.RifiutiNonPericolosi = RifiutoController.GetRifiuti(DM, _InterventoPratica.Fornitore.ID, _InterventoPratica.ID, False)
                        _InterventoPratica.RifiutiPericolosi = RifiutoController.GetRifiuti(DM, _InterventoPratica.Fornitore.ID, _InterventoPratica.ID, True)
                        _InterventiPratica.Add(_InterventoPratica)
                    Next
                End If
            End If
            Return _InterventiPratica
        End Function



#End Region
        Public Shared Function EliminaDaDocumento(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer, ByVal IDUtente As Integer) As Boolean
            DM.ExSql("UPDATE CollegamentiPraticheFornitori set DataCancellazione=GETDATE(), IDUtenteCancellazione=" & IDUtente & _
                     " Where IDDatiDocPratica=" & IDDatiDocumento)
            Return True
        End Function
    End Class
End Namespace


