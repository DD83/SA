Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Documenti.Componenti

    Public Class DettaglioInfrazioneController
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _DettaglioInfrazione As DettaglioInfrazione) As DettaglioInfrazione
            Dim _StrSql As StringBuilder
            If _DettaglioInfrazione.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM DettagliInfrazioni Where IDDettaglioInfrazione=" & _DettaglioInfrazione.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _DettaglioInfrazione.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _DettaglioInfrazione = Inserisci(DM, _DettaglioInfrazione)
            End If
            Return _DettaglioInfrazione
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _DettaglioInfrazione As DettaglioInfrazione) As DettaglioInfrazione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _DettaglioInfrazione.IdUtenteCreazione.HasValue Then _DettaglioInfrazione.IdUtenteCreazione = _DettaglioInfrazione.IdUtente
                If Not _DettaglioInfrazione.DataCreazione.HasValue Then _DettaglioInfrazione.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM DettagliInfrazioni Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _DettaglioInfrazione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _DettaglioInfrazione.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _DettaglioInfrazione
        End Function

        Public Shared Function GetDettaglioInfrazione(ByVal IDFornitore As Integer?, ByVal CodiceTipoTariffario As String) As DettaglioInfrazione
            Dim dm As New DataManager
            Try
                Return GetDettaglioInfrazione(dm, IDFornitore, CodiceTipoTariffario)
            Catch ex As Exception
                Throw ex

            Finally
                dm.Dispose()
            End Try
        End Function
        Public Shared Function GetDettaglioInfrazione(ByVal dm As DataManager, ByVal IDFornitore As Integer?, ByVal CodiceTipoTariffario As String) As DettaglioInfrazione
            Dim _StrSql As StringBuilder = New StringBuilder
            Dim _DettaglioInfrazione As New DettaglioInfrazione

            _StrSql.Append(" Select  ")
            _StrSql.Append(" tt.* ")
            _StrSql.Append(" ,isnull(vs.Conteggio,0)+1 as NumeroRichiamo ")
            _StrSql.Append(" ,case when dt.stepda=0 then dt.valore ")
            _StrSql.Append(" else ")
            _StrSql.Append(" (convert(int,((isnull(vs.Conteggio,0)+1 )-dt.RangeDA)/dt.StePDa)+1) ")
            _StrSql.Append(" *dt.Valore ")
            _StrSql.Append(" end +dt.ValoreMinimo as ImportoSanzione ")
            _StrSql.Append(" from  ")
            _StrSql.Append(" TipiTariffari tt ")
            _StrSql.Append(" left outer join VistaStoricoDettagliInfrazioni vs on tt.IDTipoTariffario=vs.IDTipoTariffario and vs.idfornitore= " & IDFornitore)
            _StrSql.Append(" inner join DettagliTariffari dt on tt.idtipotariffario=dt.idtipotariffario and isnull(vs.Conteggio,0)+1 between dt.RangeDa and isnull(dt.RangeA,isnull(vs.Conteggio,0)+1) ")
            _StrSql.Append(" where tt.Codice='" & CodiceTipoTariffario & "'")


            Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
            Dim dr As DataRow = DT.Rows(0)
            _DettaglioInfrazione.GetOggetto(dr)
            _DettaglioInfrazione.Pratica.GetOggetto(dr)
            Dim _TipoTariffario As New TipoTariffario
            _TipoTariffario.GetOggetto(dr)

            _DettaglioInfrazione.TipoTariffario = _TipoTariffario
            Return _DettaglioInfrazione

        End Function

        Public Shared Function GetDettagliInfrazione(ByVal IDInfrazione As Integer?, ByVal IDPratica As Integer?) As List(Of DettaglioInfrazione)
            Dim _DettagliInfrazione As New List(Of DettaglioInfrazione)
            Dim _StrSql As StringBuilder = Nothing


            _StrSql = New StringBuilder

            If IDInfrazione.HasValue Then
                _StrSql.Append(" select TT.*  ")
                _StrSql.Append(" ,di.IDDettaglioInfrazione  ")
                _StrSql.Append(" ,di.IDDatiDocInfrazione  ")
                _StrSql.Append(" ,di.IDDatiDocPratica  ")
                _StrSql.Append(" ,di.IDTipoTariffario  ")
                _StrSql.Append(" ,di.NumeroRichiamo  ")
                _StrSql.Append(" ,di.ImportoSanzione  ")
                _StrSql.Append(" ,di.DataRichiamo  ")
                _StrSql.Append(" ,di.NotaRichiamo  ")
                _StrSql.Append(" ,di.DataGiustificazione  ")
                _StrSql.Append(" ,di.NotaGiustificazione  ")
                _StrSql.Append(" ,di.AccettazioneGiustificazione  ")
                _StrSql.Append(" ,di.IDUtenteInserimento  ")
                _StrSql.Append(" ,di.DataInserimento  ")
                _StrSql.Append(" ,di.IDUtenteOperatore  ")
                _StrSql.Append(" ,di.DataOperazione  ")
                _StrSql.Append(" ,di.Cancellato  ")
                _StrSql.Append(" ,di.IDUtenteCancellazione  ")
                _StrSql.Append(" ,di.DataCancellazione  ")
                _StrSql.Append(" ,di.idfornitore  ")
                _StrSql.Append(" ,p.numero  ")
                _StrSql.Append(" ,p.dataCreazione  ")
                _StrSql.Append(" ,p.iddatidocumento    ")
                _StrSql.Append(" ,di.DataScadenza    ")
                _StrSql.Append(" ,di.IDDatiDocPagamento    ")
                _StrSql.Append(" from  TipiTariffari TT    ")
                _StrSql.Append(" left outer join VistaDettagliInfrazioni di on tt.idtipotariffario=di.idtipotariffario and cancellato=0 and IDDatiDocInfrazione=" & IDInfrazione)
                If IDPratica.HasValue Then _StrSql.Append(" and di.iddatidocPratica=" & IDPratica)
                _StrSql.Append(" left outer join vistaPratiche p on di.IDDatiDocPratica=p.IDDatiDocumento")
                _StrSql.Append(" where")
                _StrSql.Append(" TipoInfrazione=1")

                _StrSql.Append(" order by ordine")

            Else
                _StrSql.Append("select TT.*")
                _StrSql.Append(" from ")
                _StrSql.Append(" TipiTariffari TT ")
                _StrSql.Append(" where")
                _StrSql.Append(" TipoInfrazione=1")
                _StrSql.Append(" order by ordine")
            End If


            If _StrSql IsNot Nothing Then
                Dim dm As New DataManager
                Try

              
                Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
                Dim _DettaglioInfrazione As DettaglioInfrazione
                For Each DR As DataRow In DT.Rows
                    _DettaglioInfrazione = New DettaglioInfrazione
                    _DettaglioInfrazione.GetOggetto(DR)
                    _DettaglioInfrazione.Pratica.GetOggetto(DR)
                    Dim _TipoTariffario As New TipoTariffario
                    _TipoTariffario.GetOggetto(DR)
                    _DettaglioInfrazione.TipoTariffario = _TipoTariffario

                    _DettagliInfrazione.Add(_DettaglioInfrazione)
                Next

                Catch ex As Exception
                    Throw ex
                Finally
                    dm.Dispose()
                End Try


            End If

            Return _DettagliInfrazione
        End Function


        Public Shared Function GetDettagliInfrazionePagamento(ByVal IDFornitore As Integer?, ByVal IDPagamento As Integer?) As List(Of DettaglioInfrazione)
            Dim _DettagliInfrazione As New List(Of DettaglioInfrazione)
            Dim _StrSql As StringBuilder = Nothing


            _StrSql = New StringBuilder


            _StrSql.Append(" select di.*  ")
            _StrSql.Append(" from  VistaDettagliInfrazioni di")
            _StrSql.Append(" where")
            _StrSql.Append(" DI.IDFornitore=" & IDFornitore)
            If IDPagamento.HasValue Then _StrSql.Append(" and DI.IDDatiDocPagamento=" & IDPagamento)
            _StrSql.Append(" order by di.datarichiamo,di.tipotariffario")


            Dim dm As New DataManager

            Try


                Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
                Dim _DettaglioInfrazione As DettaglioInfrazione
                For Each DR As DataRow In DT.Rows
                    _DettaglioInfrazione = New DettaglioInfrazione
                    _DettaglioInfrazione.GetOggetto(DR)
                    _DettaglioInfrazione.Pratica.GetOggetto(DR)
                    Dim _TipoTariffario As New TipoTariffario
                    _TipoTariffario.GetOggetto(DR)
                    _DettaglioInfrazione.TipoTariffario = _TipoTariffario

                    _DettagliInfrazione.Add(_DettaglioInfrazione)
                Next

            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try

            Return _DettagliInfrazione
        End Function
    End Class
End Namespace
