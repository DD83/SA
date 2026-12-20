Imports System.Web.UI
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Imports Microsoft.Reporting.WinForms

Namespace Controller.Supporto
    Public Class ModelloDocumentoController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDModelloDocumento As Integer?) As ModelloDocumento
            Dim _StrSql As StringBuilder
            Dim _ModelloDocumento As ModelloDocumento = Nothing
            Try
                _ModelloDocumento = New ModelloDocumento
                _ModelloDocumento.ID = IDModelloDocumento
                _StrSql = New StringBuilder
                _StrSql.Append("select  top 1 D.*,IDOrganigramma,IDSicurezzaDocumento")
                _StrSql.Append(" from Documenti D")
                _StrSql.Append(" LEFT OUTER JOIN SezioniDocumenti SD ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append(" LEFT OUTER JOIN SicurezzaDocumenti SicD ON D.IDDocumento=SicD.IDDocumento")
                _StrSql.Append(" Where D.IDDocumento=" & IDModelloDocumento.ToString)
                _ModelloDocumento = ModelloDocumentoController.CaricaDocumento(DM, _StrSql.ToString, _ModelloDocumento)
                _ModelloDocumento = ModelloDocumentoController.CaricaSezioni(DM, _ModelloDocumento)
                _ModelloDocumento.Stampe = StampaController.GetStampeDocumento(_ModelloDocumento.ID, DM)
                _ModelloDocumento.StatiDocumento = TipoGenericoController.GetListaStati(DM, _ModelloDocumento.ID)
            Catch ex As Exception
                Throw ex
            End Try
            Return _ModelloDocumento
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDModelloDocumento As Integer?) As ModelloDocumento
            Dim _StrSql As StringBuilder
            Dim _ModelloDocumento As ModelloDocumento = Nothing
            Try
                _ModelloDocumento = New ModelloDocumento
                _ModelloDocumento.ID = IDModelloDocumento
                _ModelloDocumento.IDUtente = IdUtente
                _StrSql = New StringBuilder
                '_StrSql.Append("select  top 1 D.*")
                '_StrSql.Append(" from Documenti D")
                '_StrSql.Append(" INNER JOIN SicurezzaDocumenti SD ON SD.IDDocumento=D.IDDocumento")
                '_StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                '_StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and idutente=" & IdUtente.ToString)
                '_StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                '_StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & IdUtente.ToString)
                '_StrSql.Append(" Where D.IDDocumento=" & IDModelloDocumento.ToString)
                _StrSql.Append("select top 1 D.*,C.*,SD.Visualizza,SD.Modifica,SD.Elimina")
                _StrSql.Append(" from Documenti D")
                _StrSql.Append(" inner join VistaCommittenti c on d.idcommittente=c.idcommittente")
                _StrSql.Append(" INNER JOIN")
                _StrSql.Append(" (SELECT SD.IDDocumento, Cast(MAX(ABS(Visualizza)) AS Bit) Visualizza ,")
                _StrSql.Append(" CAST(Max(ABS(Modifica)) AS Bit) Modifica,CAST(Max(ABS(Elimina )) AS Bit) Elimina ")
                _StrSql.Append(" FROM Documenti D ")
                _StrSql.Append(" inner join SicurezzaDocumenti SD on d.iddocumento=sd.iddocumento and D.IDDocumento=" & IDModelloDocumento.ToString)
                _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD")
                _StrSql.Append("   ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1  ")
                _StrSql.Append("   inner JOIN (")
                _StrSql.Append("   select idruoloorganizzativo")
                _StrSql.Append("   from RuoliOrganizzativi_Utenti ROU ")
                _StrSql.Append("   where idutente=" & IdUtente)
                _StrSql.Append("   union")
                _StrSql.Append("   select idruoloorganizzativo")
                _StrSql.Append("   from RuoliOrganizzativi_Ruoli ROR ")
                _StrSql.Append("   inner JOIN UtentiCommittenti UC ")
                _StrSql.Append("   ON ROR.IDRuolo=UC.IDRuolo and UC.idutente= " & IdUtente)
                _StrSql.Append("   ) sic on asd.idruoloorganizzativo=sic.idruoloorganizzativo")
                _StrSql.Append(" group by SD.IDDocumento) SD ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append(" Where D.IDDocumento=" & IDModelloDocumento.ToString)
                _ModelloDocumento = ModelloDocumentoController.CaricaDocumento(DM, _StrSql.ToString, _ModelloDocumento)
                _ModelloDocumento = ModelloDocumentoController.CaricaSezioniAutorizzazioniUtente(DM, _ModelloDocumento, IdUtente)
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _ModelloDocumento
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDCommittente As Integer?, ByVal CodiceModello As String) As ModelloDocumento
            Dim _StrSql As StringBuilder
            Dim _ModelloDocumento As ModelloDocumento = Nothing
            Try
                _ModelloDocumento = New ModelloDocumento
                _ModelloDocumento.Codice = CodiceModello
                _ModelloDocumento.IDUtente = IdUtente
                _StrSql = New StringBuilder
                _StrSql.Append("select top 1 D.*,SD.Visualizza,SD.Modifica,SD.Elimina")
                _StrSql.Append(" from Documenti D")
                _StrSql.Append(" INNER JOIN")
                _StrSql.Append(" (SELECT SD.IDDocumento, Cast(MAX(ABS(Visualizza)) AS Bit) Visualizza ,")
                _StrSql.Append(" CAST(Max(ABS(Modifica)) AS Bit) Modifica,CAST(Max(ABS(Elimina )) AS Bit) Elimina ")
                _StrSql.Append(" FROM Documenti D ")
                _StrSql.Append(" inner join SicurezzaDocumenti SD on d.iddocumento=sd.iddocumento and codice='" & CodiceModello & "' and D.IDCommittente=" & IDCommittente)
                _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1 ")
                _StrSql.Append("   inner JOIN (")
                _StrSql.Append("   select idruoloorganizzativo")
                _StrSql.Append("   from RuoliOrganizzativi_Utenti ROU ")
                _StrSql.Append("   where idutente=" & IdUtente)
                _StrSql.Append("   union")
                _StrSql.Append("   select idruoloorganizzativo")
                _StrSql.Append("   from RuoliOrganizzativi_Ruoli ROR ")
                _StrSql.Append("   inner JOIN UtentiCommittenti UC ")
                _StrSql.Append("   ON ROR.IDRuolo=UC.IDRuolo and UC.idutente= " & IdUtente)
                _StrSql.Append("   ) sic on asd.idruoloorganizzativo=sic.idruoloorganizzativo")
                _StrSql.Append(" group by SD.IDDocumento) SD ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append(" Where D.Codice='" & CodiceModello & "' AND D.IDCommittente=" & IDCommittente)
                _ModelloDocumento = ModelloDocumentoController.CaricaDocumento(DM, _StrSql.ToString, _ModelloDocumento)
                _ModelloDocumento = ModelloDocumentoController.CaricaSezioniAutorizzazioniUtente(DM, _ModelloDocumento, IdUtente)
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _ModelloDocumento
        End Function

        Public Shared Function getOggetto(ByVal IDModelloDocumento As Integer?, ByVal IDUtente As Integer?, ByVal IDPasso As Integer?, ByVal DM As DataManager) As ModelloDocumento
            Dim _StrSql As StringBuilder
            Dim _ModelloDocumento As ModelloDocumento = Nothing
            Try
                _ModelloDocumento = New ModelloDocumento
                _ModelloDocumento.ID = IDModelloDocumento
                _StrSql = New StringBuilder
                _StrSql.Append("SELECT D.*,CAST(1 as bit) AS Visualizza,CAST(1 as bit) AS Modifica,CAST(1 as bit) AS Obbligatorio")
                _StrSql.Append(" FROM Documenti D")
                _StrSql.Append(" INNER JOIN Step S ON S.IDDocumento=D.IDDocumento")
                _StrSql.Append(" Where D.IDDocumento =" & _ModelloDocumento.ID.ToString)
                _StrSql.Append(" AND S.IDStep=" & IDPasso.ToString)
                _ModelloDocumento = ModelloDocumentoController.CaricaDocumento(DM, _StrSql.ToString, _ModelloDocumento)
                _ModelloDocumento = ModelloDocumentoController.CaricaSezioni(DM, _ModelloDocumento, IDPasso)
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _ModelloDocumento
        End Function

        Public Shared Function getOggettoConSicurezza(ByVal IDModelloDocumento As Integer?, ByVal IDRuoloOrganizzatio As Integer?) As ModelloDocumento
            Dim DM As New DataManager
            Dim _ModelloDocumento As ModelloDocumento = Nothing
            Try
                _ModelloDocumento = getOggettoConSicurezza(DM, IDModelloDocumento, IDRuoloOrganizzatio)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ModelloDocumento
        End Function

        Public Shared Function getOggettoConSicurezza(ByVal DM As DataManager, ByVal IDModelloDocumento As Integer?, ByVal IDRuoloOrganizzatio As Integer?) As ModelloDocumento
            Dim _StrSql As StringBuilder
            Dim _ModelloDocumento As ModelloDocumento = Nothing
            Try
                _ModelloDocumento = New ModelloDocumento
                _ModelloDocumento.ID = IDModelloDocumento
                _ModelloDocumento.IDRuoloOrganizzativo = IDRuoloOrganizzatio
                _StrSql = New StringBuilder
                _StrSql.Append(" select D.*,O.*")
                If IDRuoloOrganizzatio.HasValue Then _StrSql.Append(" ,Visualizza,Modifica,Elimina,SD.IDSicurezzaDocumento,IDAutorizzazioneDocumento,IDRuoloOrganizzativo")
                _StrSql.Append(" from")
                _StrSql.Append(" Documenti D")
                _StrSql.Append(" INNER JOIN SicurezzaDocumenti SD ON D.IDDocumento=SD.IDDocumento")
                _StrSql.Append(" INNER JOIN Organigrammi O ON SD.IDOrganigramma=O.IDOrganigramma")
                If IDRuoloOrganizzatio.HasValue Then _StrSql.Append(" LEFT OUTER JOIN AutorizzazioniDocumenti AD ON SD.IDSicurezzaDocumento=AD.IDSicurezzaDocumento AND AD.IDRuoloOrganizzativo=" & IDRuoloOrganizzatio)
                _StrSql.Append(" where")
                _StrSql.Append(" D.IDDocumento=" & IDModelloDocumento)
                _ModelloDocumento = ModelloDocumentoController.CaricaDocumento(DM, _StrSql.ToString, _ModelloDocumento)
                '_ModelloDocumento = ModelloDocumentoController.CaricaSezioniAutorizzazioniUtente(DM, _ModelloDocumento, IdUtente)
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _ModelloDocumento
        End Function

        Public Shared Function getStati(ByVal DM As DataManager, ByVal _IdDocumento As Integer) As DataTable

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder
            If _IdDocumento < 0 Then
                _StrSql.Append("select DS.IdStatoDocumento,Stato,Codice from")
                _StrSql.Append(" StepStatiDocumentiAmmessi SSDA")
                _StrSql.Append(" INNER JOIN DocumentiStati DS ON SSDA.IDStatoDocumento=DS.IDStatoDocumento")
                _StrSql.Append(" Where IDStep=" & (-1 * _IdDocumento).ToString)
            Else
                _StrSql.Append("SELECT IdStatoDocumento,Stato,Codice")
                _StrSql.Append(" FROM DocumentiStati")
                _StrSql.Append(" Where IDDocumento=" & _IdDocumento.ToString)
            End If

            Return DM.GetDataTable(_StrSql.ToString)

        End Function

#End Region

#Region "Enumeratori"
        Public Enum AzioniModellDocumento
            Inserisci
            Aggiorna
            Elimina
        End Enum
#End Region

#Region "Interfaccia IOggetto"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento) As ModelloDocumento
            Dim _StrSql As StringBuilder
            If _ModelloDocumento.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM Documenti where IDDocumento =" & _ModelloDocumento.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ModelloDocumento.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        For Each s As Stampa In _ModelloDocumento.Stampe
                            s.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                            s.IDDocumento = _ModelloDocumento.ID
                            StampaController.Aggiorna(DM, s)
                        Next
                        Dim DTAppo As DataTable = DM.GetDataTable("SELECT * FROM StampeDocumenti  with(nolock) Where IDDocumento=" & _ModelloDocumento.ID)
                        For Each DRAppo As DataRow In DTAppo.Rows
                            Dim _ID As Integer = DRAppo("IDStampa")
                            If _ModelloDocumento.Stampe.FindIndex(Function(_Stam) _Stam.ID.HasValue AndAlso _Stam.ID = _ID) = -1 Then
                                DRAppo("DataCancellazione") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                DRAppo("IDUtenteCancellazione") = _ModelloDocumento.IDUtente
                                DRAppo("Cancellato") = 1
                            End If

                        Next
                        DM.UpdateDataTable(DTAppo, "SELECT * FROM StampeDocumenti  with(nolock) Where IDDocumento=" & _ModelloDocumento.ID)
                        For Each sd As TipoGenerico In _ModelloDocumento.StatiDocumento
                            sd.Tipo = TipoGenerico.TipiGenerici.Stati
                            sd.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                            sd.IDCommittente = SicurezzaUtente.IdentitaCorrente.IdCommittente
                            sd.IDPadre = _ModelloDocumento.ID
                            TipoGenericoController.Aggiorna(DM, sd)
                        Next
                        'DTAppo = DM.GetDataTable("SELECT * FROM DocumentiStati  with(nolock) Where IDDocumento=" & _ModelloDocumento.ID)
                        'For Each DRAppo As DataRow In DTAppo.Rows
                        '    Dim _ID As Integer = DRAppo("IDStampa")
                        '    If _ModelloDocumento.Stampe.FindIndex(Function(_Stam) _Stam.ID.HasValue AndAlso _Stam.ID = _ID) = -1 Then
                        '        DRAppo("DataCancellazione") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        '        DRAppo("IDUtenteCancellazione") = _ModelloDocumento.IDUtente
                        '        DRAppo("Cancellato") = 1
                        '    End If
                        'Next
                        'DM.UpdateDataTable(DTAppo, "SELECT * FROM DocumentiStati  with(nolock) Where IDDocumento=" & _ModelloDocumento.ID)
                        For Each s As Sezione In _ModelloDocumento.Sezioni
                            s.IdDocumeno = _ModelloDocumento.ID
                            SezioneController.Aggiorna(DM, s)
                        Next
                        DTAppo = DM.GetDataTable("SELECT * FROM SezioniDocumenti  with(nolock) Where IDDocumento=" & _ModelloDocumento.ID)
                        For Each DRAppo As DataRow In DTAppo.Rows
                            Dim _ID As Integer = DRAppo("IDSezioneDocumento")
                            If _ModelloDocumento.Sezioni.FindIndex(Function(_Sez) _Sez.ID.HasValue AndAlso _Sez.ID = _ID) = -1 Then
                                DRAppo("DataCancellazione") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                            End If
                        Next
                        DM.UpdateDataTable(DTAppo, "SELECT * FROM SezioniDocumenti  with(nolock) Where IDDocumento=" & _ModelloDocumento.ID)
                    End If
                End If
            Else
                _ModelloDocumento = ModelloDocumentoController.Inserisci(DM, _ModelloDocumento)
            End If
            Return _ModelloDocumento
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento) As Boolean

            _ModelloDocumento.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _ModelloDocumento = ModelloDocumentoController.CaricaSezioni(DM, _ModelloDocumento)
            _ModelloDocumento = ModelloDocumentoController.Aggiorna(DM, _ModelloDocumento)
            ModelloDocumentoController.AggiornaSezioni(DM, _ModelloDocumento, AzioniModellDocumento.Elimina)
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento) As ModelloDocumento
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM Documenti where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                _ModelloDocumento.Committente.ID = SicurezzaUtente.IdentitaCorrente.IdCommittente
                DR = _ModelloDocumento.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ModelloDocumento.ID = Integer.Parse(DM.ExScalarSql("select @@identity"))
                ModelloDocumentoController.AggiornaSezioni(DM, _ModelloDocumento, AzioniModellDocumento.Inserisci)
                For Each s As Stampa In _ModelloDocumento.Stampe
                    s.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                    s.IDDocumento = _ModelloDocumento.ID
                    StampaController.Aggiorna(DM, s)
                Next
                For Each sd As TipoGenerico In _ModelloDocumento.StatiDocumento
                    sd.Tipo = TipoGenerico.TipiGenerici.Stati
                    sd.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                    sd.IDCommittente = SicurezzaUtente.IdentitaCorrente.IdCommittente
                    sd.IDPadre = _ModelloDocumento.ID
                    TipoGenericoController.Aggiorna(DM, sd)
                Next
            End If
            Return _ModelloDocumento
        End Function
#End Region

#Region "Metodi Oggetto"
        Public Shared Sub AggiornaSicurezza(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento)
            Dim DT As DataTable = DM.GetDataTable("SELECT * from SicurezzaDocumenti Where IDDocumento=" & _ModelloDocumento.ID)
            If DT.Rows.Count > 0 Then
                Dim DT2 As DataTable = DM.GetDataTable("SELECT * from AutorizzazioniDocumenti Where IDSicurezzaDocumento=" & DT.Rows(0)("IDSicurezzaDocumento").ToString)
                For Each DR2 As DataRow In DT2.Rows
                    DM.ExSql("DELETE  from AutorizzazioniSezioniDocumenti Where IDAutorizzazioneDocumento=" & DR2("IDAutorizzazioneDocumento").ToString)
                    DR2.Delete()
                Next
                DM.UpdateDataTable(DT2, "SELECT * from AutorizzazioniDocumenti Where IDSicurezzaDocumento=" & DT.Rows(0)("IDSicurezzaDocumento").ToString)
                DT.Rows(0).Delete()
            End If
            Dim DR As DataRow = DT.NewRow
            DR = _ModelloDocumento.PutOggetto(DR)
            DT.Rows.Add(DR)
            DM.UpdateDataTable(DT, "SELECT * from SicurezzaDocumenti Where IDDocumento=" & _ModelloDocumento.ID)
        End Sub

        Public Shared Function AggiornaAutorizzazioneRuoloOrganizzativo(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento) As ModelloDocumento
            Dim DT As DataTable = DM.GetDataTable("SELECT * from AutorizzazioniDocumenti Where IDAutorizzazioneDocumento=" & If(_ModelloDocumento.IDAutorizzazioneDocumento.HasValue, _ModelloDocumento.IDAutorizzazioneDocumento, -1))
            Dim DR As DataRow
            If DT.Rows.Count > 0 Then
                DR = DT.Rows(0)
                DR = _ModelloDocumento.PutOggetto(DR)
                DR = _ModelloDocumento.Sicurezza.PutOggetto(DR)
            Else
                DR = DT.NewRow
                DR = _ModelloDocumento.PutOggetto(DR)
                'DR = _ModelloDocumento.Sicurezza.PutOggetto(DR)
                DT.Rows.Add(DR)
            End If
            DM.UpdateDataTable(DT, "SELECT * from AutorizzazioniDocumenti Where IDAutorizzazioneDocumento=" & If(_ModelloDocumento.IDAutorizzazioneDocumento.HasValue, _ModelloDocumento.IDAutorizzazioneDocumento, -1))
            Dim _IDAut As Object = DM.ExScalarSql("select @@identity")
            If _IDAut IsNot DBNull.Value Then _ModelloDocumento.IDAutorizzazioneDocumento = Integer.Parse(_IDAut)
            DT = DM.GetDataTable("SELECT * from AutorizzazioniSezioniDocumenti Where IDAutorizzazioneDocumento=" & _ModelloDocumento.IDAutorizzazioneDocumento)
            DR = Nothing
            For Each _Sezione As Sezione In _ModelloDocumento.Sezioni
                Dim DRArray() As DataRow = DT.Select("IDSezioneDocumento=" & _Sezione.ID)
                If DRArray Is Nothing OrElse DRArray.Count = 0 Then
                    _Sezione.IDAutorizzazioneDocumento = _ModelloDocumento.IDAutorizzazioneDocumento
                    DR = DT.NewRow
                    DR = _Sezione.PutOggetto(DR)
                    DT.Rows.Add(DR)
                Else
                    DRArray(0) = _Sezione.PutOggetto(DRArray(0))
                End If
            Next
            For Each DR In DT.Rows
                Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDSezioneDocumento"))
                Dim index As Integer = _ModelloDocumento.Sezioni.FindIndex(Function(_Sezione) _Sezione.ID = ValoreDaCercare)
                If index = -1 Then
                    DR.Delete()
                End If
            Next
            DM.UpdateDataTable(DT, "SELECT * from AutorizzazioniSezioniDocumenti Where IDAutorizzazioneDocumento=" & _ModelloDocumento.IDAutorizzazioneDocumento)

            Return _ModelloDocumento
        End Function

        Public Shared Function AggiornaSezioni(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento, ByVal _Azione As AzioniModellDocumento) As Integer
            For Each _Sezione As Sezione In _ModelloDocumento.Sezioni
                If _Azione = AzioniModellDocumento.Elimina Then
                    SezioneController.Elimina(DM, _Sezione)
                Else
                    _Sezione.IdDocumeno = _ModelloDocumento.ID
                    _Sezione.IDUtente = _ModelloDocumento.ID
                    SezioneController.Aggiorna(DM, _Sezione)
                End If
            Next
            Return _ModelloDocumento.Sezioni.Count
        End Function
        Private Shared Function CaricaSezioni(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento) As ModelloDocumento
            _ModelloDocumento.Sezioni = SezioneController.GetSezioniDocumento(_ModelloDocumento.ID)
            Return _ModelloDocumento
        End Function
        Private Shared Function CaricaSezioni(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento, ByVal IDPasso As Integer?) As ModelloDocumento
            _ModelloDocumento.Sezioni = SezioneController.GetSezioniDocumento(_ModelloDocumento.ID, IDPasso)
            Return _ModelloDocumento
        End Function
        Private Shared Function CaricaSezioniAutorizzazioniUtente(ByVal DM As DataManager, ByVal _ModelloDocumento As ModelloDocumento, ByVal IDUtente As Integer?) As ModelloDocumento
            _ModelloDocumento.Sezioni = SezioneController.GetSezioniAutorizzazioniDocumento(_ModelloDocumento.ID, IDUtente)
            Return _ModelloDocumento
        End Function
        Private Shared Function CaricaDocumento(ByVal DM As DataManager, ByVal _StrSql As String, ByVal _ModelloDocumento As ModelloDocumento) As ModelloDocumento
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                If DT.Rows.Count > 0 Then
                    _ModelloDocumento.GetOggetto(DT.Rows(0))
                    _ModelloDocumento.Sicurezza = New Sicurezza()
                    _ModelloDocumento.Sicurezza.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If

            End If
            Return _ModelloDocumento
        End Function
        Public Shared Function getStati(ByVal _IdDocumento As Integer) As DataTable
            Dim dm As New DataManager
            Dim dt As DataTable = Nothing
            Try
                dt = getStati(dm, _IdDocumento)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function
        Public Shared Function getStato(ByVal _IdDocumento As Integer, ByVal _Codice As String) As Integer?
            Dim dm As New DataManager
            Dim IDStato As Integer?
            IDStato = dm.ExScalarSql("SELECT IdStatoDocumento FROM DocumentiStati where IDDocumento=" & _IdDocumento & " AND Codice='" & _Codice & "'")
            dm.Dispose()
            Return IDStato
        End Function
        Public Shared Function GetListaModelliDocumenti(ByVal _IdCategoria As Integer) As List(Of ModelloDocumento)
            Dim dm As New DataManager
            Dim Lista As List(Of ModelloDocumento) = Nothing
            Try
                Lista = GetListaModelliDocumenti(dm, _IdCategoria)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try


            Return Lista
        End Function
        Public Shared Function GetListaModelliDocumenti(ByVal DM As DataManager, ByVal _IdCategoria As Integer) As List(Of ModelloDocumento)

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim Lista As New List(Of ModelloDocumento)
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder
            _StrSql.Append("SELECT *")
            _StrSql.Append(" FROM Documenti D")
            _StrSql.Append(" INNER JOIN TipiDocumenti TD ON D.IDTipoDocumento=TD.IDTipoDocumento")
            _StrSql.Append(" Where TD.IDTipoDocumento=" & _IdCategoria.ToString)
            Dim Dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each Dr As DataRow In Dt.Rows
                Dim Modello As New ModelloDocumento
                Modello.GetOggetto(Dr)
                Modello.CategoriaModelloDocumento.GetOggetto(Dr)
                Lista.Add(Modello)
            Next

            Return Lista
        End Function

        Public Shared Function GetListaModelliDocumenti(ByVal _IDUtente As Integer, ByVal _IdCategoria As Integer) As List(Of ModelloDocumento)
            Dim dm As New DataManager
            Dim Lista As List(Of ModelloDocumento) = Nothing
            Try
                Lista = GetListaModelliDocumenti(dm, _IDUtente, _IdCategoria)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try


            Return Lista
        End Function
        Public Shared Function GetListaModelliDocumenti(ByVal DM As DataManager, ByVal _IDUtente As Integer, ByVal _IdCategoria As Integer) As List(Of ModelloDocumento)

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim Lista As New List(Of ModelloDocumento)
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder
            _StrSql.Append(" SELECT distinct D.* ,TD.*")
            _StrSql.Append(" FROM Documenti D ")
            _StrSql.Append(" INNER JOIN TipiDocumenti TD ON D.IDTipoDocumento=TD.IDTipoDocumento ")
            _StrSql.Append(" INNER JOIN ")
            _StrSql.Append(" (")
            _StrSql.Append("  Select SD.* from SicurezzaDocumenti SD ")
            _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD ON ")
            _StrSql.Append(" SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1  ")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and idutente=" & _IDUtente)
            _StrSql.Append(" LEFT OUTER JOIN ")
            _StrSql.Append(" (select ROR.* from")
            _StrSql.Append(" RuoliOrganizzativi_Ruoli ROR  ")
            _StrSql.Append("  INNER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _IDUtente & ") ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
            _StrSql.Append(" ")
            _StrSql.Append(" where (ROU.IDRuoloOrganizzativo is not null OR ROR.IDRuolo is not null)")
            _StrSql.Append("  )")
            _StrSql.Append(" SD ON D.IDDocumento=SD.IDDocumento ")
            _StrSql.Append(" Where TD.IDTipoDocumento=" & _IdCategoria.ToString)
            _StrSql.Append(" ORDER BY  D.Nome")
            Dim Dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each Dr As DataRow In Dt.Rows
                Dim Modello As New ModelloDocumento
                Modello.GetOggetto(Dr)
                Modello.CategoriaModelloDocumento.GetOggetto(Dr)
                Lista.Add(Modello)
            Next

            Return Lista
        End Function

        Public Shared Function GetListaModelliDocumenti(ByVal _Codice As String) As List(Of ModelloDocumento)
            Dim DM As New DataManager()
            Dim _ModelloDocumento As List(Of ModelloDocumento) = Nothing
            Try
                _ModelloDocumento = GetListaModelliDocumenti(_Codice, DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try


            Return _ModelloDocumento
        End Function
        Public Shared Function GetListaModelliDocumenti(ByVal _Codice As String, ByVal DM As DataManager) As List(Of ModelloDocumento)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT D.*,U.Cognome as NomeCommittente,C.Sigla FROM Documenti D")
            _StrSql.Append(" INNER JOIN Committenti C ON D.IDCommittente=C.IDCommittente")
            _StrSql.Append(" INNER JOIN Utenti U ON C.IDUtente=U.IDUtente")
            _StrSql.Append(" where Codice='" & _Codice & "'")
            Dim Lista As New List(Of ModelloDocumento)
            Dim Dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each Dr As DataRow In Dt.Rows
                Dim Modello As New ModelloDocumento
                Modello.GetOggetto(Dr)
                Modello.CategoriaModelloDocumento.GetOggetto(Dr)
                Lista.Add(Modello)
            Next

            Return Lista
        End Function
        Public Shared Function GetListaModelliDocumentiEseguiti(ByVal IdUtente As Integer?, ByVal IdCommittente As Integer?) As List(Of ModelloDocumento)
            Dim dm As New DataManager
            Dim l As New List(Of ModelloDocumento)
            Try
                l = GetListaModelliDocumentiEseguiti(dm, IdUtente, IdCommittente)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return l

        End Function
        Public Shared Function GetListaModelliDocumentiEseguiti(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IdCommittente As Integer?) As List(Of ModelloDocumento)
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim Lista As New List(Of ModelloDocumento)
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder
            _StrSql.Append("select distinct")
            _StrSql.Append(" VD.IDDocumento,VD.NomeDocumento,VD.CodiceDocumento,VD.DescrizioneDocumento,VD.TipoDocumento,VD.IdTipoDocumento")
            _StrSql.Append(" from VistaDestinatariNastro VDN")
            _StrSql.Append(" INNER JOIN Nastro N on VDN.IDNastro=N.IDNastro")
            _StrSql.Append(" INNER JOIN VistaDocumenti VD ON N.IDDatiDocumento=VD.IDDatiDocumento")
            _StrSql.Append(" Where")
            _StrSql.Append(" 1=1")
            If IdUtente.HasValue Then _StrSql.Append(" AND IDDestinatario=" & IdUtente)
            If IdCommittente.HasValue Then _StrSql.Append(" AND VD.IDCommittente=" & IdCommittente)
            _StrSql.Append(" Order by vd.TipoDocumento")

            Dim Dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each Dr As DataRow In Dt.Rows
                Dim Modello As New ModelloDocumento
                Modello.GetOggetto(Dr)
                Modello.CategoriaModelloDocumento.GetOggetto(Dr)
                Lista.Add(Modello)
            Next

            Return Lista
        End Function
        Public Shared Function RicercaModelliDocumenti(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of ModelloDocumento)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of ModelloDocumento)
            Dim _ModelloDocumento As ModelloDocumento

            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select D.*,")
            _StrSql.Append(" TD.TipoDocumento")
            _StrSql.Append(" from Documenti D")
            _StrSql.Append(" inner join TipiDocumenti TD on D.IDTipoDocumento = TD.IDTipoDocumento")
            _StrSql.Append(" where 1 =1 ")
            _StrSql.Append(" and D.IDCommittente = " & _IDCommittente)
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Codice".ToLower
                        _StrSql.Append(" AND D.Codice like '" & _HashTable(Prop).ToString & "%'")
                    Case "Nome".ToLower
                        _StrSql.Append(" AND D.Nome like '" & _HashTable(Prop).ToString & "%'")
                    Case "CategoriaModelloDocumento.ID".ToLower
                        _StrSql.Append(" AND D.IdTipoDocumento like '" & _HashTable(Prop).ToString & "%'")
                End Select
            Next
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _ModelloDocumento = New ModelloDocumento
                _ModelloDocumento.GetOggetto(dr)
                l.Add(_ModelloDocumento)
            Next
            Return l
        End Function
        Public Shared Function ListaTipoDocumento(ByVal _IdCommittente As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim DM As New DataManager
            Dim dt As DataTable = DM.GetDataTable("select IdTipoDocumento, TipoDocumento from TipiDocumenti where IdCommittente = " & _IdCommittente)
            DM.Dispose()
            Return dt
        End Function
#End Region

    End Class
End Namespace
