Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti
Imports System.Text
Imports System.Configuration

Namespace Controller.Documenti.Componenti
    Public Class TariffarioController
#Region "GetOggetto"
        Public Shared Function GetOggetto(ByVal _TipoTariffario As Tariffario.Tipologie, ByVal _CodTariffario As String) As Tariffario
            Dim DM As New DataManager
            Dim _Tariffario As Tariffario = Nothing
            Try
                _Tariffario = GetOggetto(DM, _TipoTariffario, _CodTariffario)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Tariffario
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal Tipologia As Tariffario.Tipologie, ByVal _CodTariffario As String) As Tariffario
            Dim _StrSql As New StringBuilder
            Dim _Tariffario As New Tariffario(Tipologia)

            Try
                Select Case Tipologia
                    Case Tariffario.Tipologie.Pratica
                        _StrSql.Append("select distinct TT.*")
                        _StrSql.Append(" from ")
                        _StrSql.Append(" TipiTariffari TT ")
                        _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                        _StrSql.Append(" Left outer join Tariffari T on DT.IDTariffario=T.IDTariffario ")
                        _StrSql.Append(" and (T.DataFine is null or T.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                        _StrSql.Append(" AND T.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                        _StrSql.Append(" where")
                        _StrSql.Append(" Pratica=1")
                        _StrSql.Append(" and Visibile=1")
                        _StrSql.Append(" and Codice='" & _CodTariffario & "'")
                        _StrSql.Append(" order by ordine")

                    Case Tariffario.Tipologie.Fornitore
                        _StrSql.Append("select distinct TT.*")
                        _StrSql.Append(" from ")
                        _StrSql.Append(" TipiTariffari TT ")
                        _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                        _StrSql.Append(" Left outer join Tariffari T on DT.IDTariffario=T.IDTariffario ")
                        _StrSql.Append(" and (T.DataFine is null or T.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                        _StrSql.Append(" AND T.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                        _StrSql.Append(" where")
                        _StrSql.Append(" Fornitore=1")
                        _StrSql.Append(" and Visibile=1")
                        _StrSql.Append(" and Codice='" & _CodTariffario & "'")
                        _StrSql.Append(" order by ordine")

                    Case Tariffario.Tipologie.TipoIncidente
                        _StrSql.Append("select TT.*")
                        _StrSql.Append(" from ")
                        _StrSql.Append(" TipiTariffari TT ")
                        _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                        _StrSql.Append(" Left outer join Tariffari T on DT.IDTariffario=T.IDTariffario ")
                        _StrSql.Append(" and (T.DataFine is null or T.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                        _StrSql.Append(" AND T.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                        _StrSql.Append(" where")
                        _StrSql.Append(" TipoIncidente=1")
                        _StrSql.Append(" and Visibile=1")
                        _StrSql.Append(" and Codice='" & _CodTariffario & "'")
                        _StrSql.Append(" order by ordine")

                    Case Tariffario.Tipologie.Proforma
                        _StrSql.Append(" select * ")
                        _StrSql.Append(" from TipiTariffari tt  ")
                        _StrSql.Append(" where")
                        _StrSql.Append(" Proforma=1")
                        _StrSql.Append(" and Visibile=1")
                        _StrSql.Append(" and Visibile=1")
                    Case Tariffario.Tipologie.Pagamento
                        _StrSql.Append(" select * ")
                        _StrSql.Append(" from DettagliPagamenti dp")
                        _StrSql.Append(" inner join TipiTariffari tt on dp.idtipotariffario=tt.idtipotariffario")
                        _StrSql.Append(" Where Codice='" & _CodTariffario & "'")

                    Case Tariffario.Tipologie.Tariffario
                        _StrSql.Append(" select ")
                        _StrSql.Append(" t.* ")
                        _StrSql.Append(" from  ")
                        _StrSql.Append(" Tariffari T  ")
                        _StrSql.Append(" where ")
                        _StrSql.Append(" t.DescrizioneTariffario= '" & _CodTariffario & "'")
                        _StrSql.Append(" and (T.DataFine is null or T.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                        _StrSql.Append(" AND T.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")

                End Select

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Tariffario.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Tariffario non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Tariffario
        End Function


#End Region
#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Tariffario As Tariffario) As Tariffario
            Dim _StrSql As New StringBuilder
            If _Tariffario.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    Select Case _Tariffario.Tipologia
                        Case Tariffario.Tipologie.Pratica
                            _StrSql = New StringBuilder("SELECT * FROM DettaglioPratica Where IDDettaglioPratica=" & _Tariffario.ID)
                        Case Tariffario.Tipologie.Fornitore
                            _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheDettagliFornitori Where IDCollegamentoPraticaDettaglioFornitore=" & _Tariffario.ID)
                        Case Tariffario.Tipologie.Proforma
                            _StrSql = New StringBuilder("SELECT * FROM ImportiProforme Where IDImportoProforma=" & _Tariffario.ID)
                        Case Tariffario.Tipologie.Pagamento
                            _StrSql = New StringBuilder("SELECT * FROM DettagliPagamenti Where IDDettaglioPagamento=" & _Tariffario.ID)
                        Case Tariffario.Tipologie.DettaglioTariffario
                            _StrSql = New StringBuilder("SELECT * FROM DettagliTariffari Where IDDettaglioTariffario=" & _Tariffario.ID)
                        Case Tariffario.Tipologie.Tariffario
                            _StrSql = New StringBuilder("SELECT * FROM Tariffari Where IDTariffario=" & _Tariffario.ID)

                    End Select


                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Tariffario.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Tariffario = Inserisci(DM, _Tariffario)
            End If
            Return _Tariffario
        End Function

        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Tariffario As Tariffario) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Tariffario As Tariffario) As Tariffario
            Dim _StrSql As New StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Tariffario.IdUtenteCreazione.HasValue Then _Tariffario.IdUtenteCreazione = _Tariffario.IdUtente
                If Not _Tariffario.DataCreazione.HasValue Then _Tariffario.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Select Case _Tariffario.Tipologia
                    Case Tariffario.Tipologie.Pratica
                        _StrSql = New StringBuilder("SELECT * FROM DettaglioPratica Where 1=2")
                    Case Tariffario.Tipologie.Fornitore
                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheDettagliFornitori Where 1=2")
                    Case Tariffario.Tipologie.Proforma
                        _StrSql = New StringBuilder("SELECT * FROM ImportiProforme Where 1=2")
                    Case Tariffario.Tipologie.Pagamento
                        _StrSql = New StringBuilder("SELECT * FROM DettagliPagamenti Where 1=2")
                    Case Tariffario.Tipologie.DettaglioTariffario
                        _StrSql = New StringBuilder("SELECT * FROM DettagliTariffari Where 1=2")
                    Case Tariffario.Tipologie.Tariffario
                        _StrSql = New StringBuilder("SELECT * FROM Tariffari Where 1=2")
                End Select


                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Tariffario.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Tariffario.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Tariffario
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
#Region "liste"

        'aggiunti da luigi 30/06/2009

        Public Shared Function GetDetTariffari() As List(Of Tariffario)
            Dim Dm As New DataManager
            Dim _List As List(Of Tariffario) = Nothing
            Try
                _List = TariffarioController.GetDetTariffari(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function


        Public Shared Function GetDetTariffari(ByVal Dm As DataManager) As List(Of Tariffario)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select * ")
            _StrSql.Append(" from DettagliTariffari ")
            _StrSql.Append(" inner join TipiTariffari  on DettagliTariffari.IDTipoTariffario = TipiTariffari.IDtipotariffario")
            _StrSql.Append(" WHERE TipiTariffari.Codice in(")
            _StrSql.Append("'DC'")
            _StrSql.Append(",'Acc'")
            _StrSql.Append(",'OLOA'")
            _StrSql.Append(",'OL'")
            _StrSql.Append(",'Enti'")
            _StrSql.Append(",'Sup'")
            _StrSql.Append(",'Ref'")
            _StrSql.Append(",'Com'")
            _StrSql.Append(",'Enti'")
            _StrSql.Append(",'Sup'")
            _StrSql.Append(",'Ref'")
            _StrSql.Append(",'Com'")
            _StrSql.Append(")")
            _StrSql.Append(" AND (DettagliTariffari.DataFine is null or DettagliTariffari.DataFine>dbo.PT_getdate())")
            _StrSql.Append(" Order by TipoTariffario,Principale,SenzaVeicoli,ConFornitoreEsterno")
            Return TariffarioController.GetLista(Dm, _StrSql.ToString, Tariffario.Tipologie.DettaglioTariffario)
        End Function

        'fine aggiunti da luigi

        Public Shared Function GetTariffari(ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal IDPratica As Integer?, ByVal IDFornitore As Integer?, ByVal Tipologia As Tariffario.Tipologie) As List(Of Tariffario)
            Dim _TariffariPratica As New List(Of Tariffario)
            Dim DM As New DataManager
            Try

                _TariffariPratica = TariffarioController.GetTariffari(DM, IDCollegamentoPraticaFornitore, IDPratica, IDFornitore, Tipologia)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _TariffariPratica
        End Function

        Public Shared Function GetTariffari(ByVal DM As DataManager, ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal IDPratica As Integer?, ByVal IDFornitore As Integer?, ByVal Tipologia As Tariffario.Tipologie) As List(Of Tariffario)
            Dim _TariffariPratica As New List(Of Tariffario)
            _TariffariPratica = TariffarioController.GetTariffari(DM, IDPratica, IDFornitore, Nothing, Nothing, Nothing, Tipologia, IDCollegamentoPraticaFornitore, Nothing)
            Return _TariffariPratica
        End Function

        Public Shared Function GetTariffaProforma(ByVal IDPratica As Integer?, DataProforma As Date?) As Decimal?
            Dim _Tariffa As Decimal?
            Dim DM As New DataManager
            Try

                _Tariffa = TariffarioController.GetTariffaProforma(DM, IDPratica, DataProforma)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Tariffa
        End Function
        Public Shared Function GetTariffaProforma(ByVal DM As DataManager, ByVal IDPratica As Integer?, DataProforma As Date?) As Decimal?
            Dim _Tariffa As Decimal?
            Dim _par As New List(Of SqlClient.SqlParameter)
            _par.Add(New SqlClient.SqlParameter("@IDDatiDocPratica", IDPratica.Value))
            _par.Add(New SqlClient.SqlParameter("@Stampa", DBNull.Value))
            _par.Add(New SqlClient.SqlParameter("@DataProforma", If(DataProforma, Today)))
            Try
                _Tariffa = DM.ExScalarByProcedure("up_GetTariffaProforma", _par)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Tariffa
        End Function


        Public Shared Function GetTariffari(ByVal ID As Integer?, ByVal Tipologia As Tariffario.Tipologie) As List(Of Tariffario)
            Dim _TariffariPratica As New List(Of Tariffario)
            Dim DM As New DataManager
            Try
                _TariffariPratica = TariffarioController.GetTariffari(DM, ID, Tipologia)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _TariffariPratica
        End Function

        Public Shared Function GetTariffari(ByVal DM As DataManager, ByVal ID As Integer?, ByVal Tipologia As Tariffario.Tipologie) As List(Of Tariffario)
            Dim _TariffariPratica As New List(Of Tariffario)
            Dim IDPratica As Integer?
            Dim IDProforma As Integer?
            Dim IDPagamento As Integer?
            Dim IDDettaglioTariffario As Integer?
            Dim IDTariffario As Integer?

            Select Case Tipologia
                Case Tariffario.Tipologie.Pratica
                    IDPratica = ID
                Case Tariffario.Tipologie.Proforma
                    IDProforma = ID
                Case Tariffario.Tipologie.Pagamento
                    IDPagamento = ID
                Case Tariffario.Tipologie.DettaglioTariffario
                    IDDettaglioTariffario = ID
                Case Tariffario.Tipologie.Tariffario
                    IDTariffario = ID
            End Select
            _TariffariPratica = TariffarioController.GetTariffari(DM, IDPratica, Nothing, IDProforma, IDPagamento, IDDettaglioTariffario, Tipologia, Nothing, IDTariffario)

            Return _TariffariPratica
        End Function


        Public Shared Function GetTariffariTipoIncidente() As DataTable
            Dim _TariffariPratica As DataTable = Nothing
            Dim DM As New DataManager
            Try

                _TariffariPratica = GetTariffariTipoIncidente(DM)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _TariffariPratica
        End Function
        Public Shared Function GetTariffariTipoIncidente(ByVal DM As DataManager) As DataTable
            Dim _TariffariPratica As DataTable = Nothing

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select TT.*")
            _StrSql.Append(" from ")
            _StrSql.Append(" TipiTariffari TT ")
            _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
            _StrSql.Append(" and (DT.DataFine is null or DT.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
            _StrSql.Append(" AND DT.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
            _StrSql.Append(" where")
            _StrSql.Append(" TipoIncidente=1")
            _StrSql.Append(" and Visibile=1")
            _StrSql.Append(" order by ordine")
            _TariffariPratica = DM.GetDataTable(_StrSql.ToString)

            Return _TariffariPratica
        End Function

        Public Shared Function GetTariffariTipiMezzi() As DataTable
            Dim _TariffariTipiMezzi As DataTable = Nothing
            Dim DM As New DataManager
            Try

                _TariffariTipiMezzi = GetTariffariTipiMezzi(DM)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _TariffariTipiMezzi
        End Function

        Public Shared Function GetTariffariTipiMezzi(ByVal DM As DataManager) As DataTable
            Dim _TariffariTipiMezzi As DataTable = Nothing

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select TT.*")
            _StrSql.Append(" from ")
            _StrSql.Append(" TipiTariffari TT ")
            _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
            _StrSql.Append(" and (DT.DataFine is null or DT.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
            _StrSql.Append(" AND DT.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
            _StrSql.Append(" where")
            _StrSql.Append(" TipoMezzo=1")
            _StrSql.Append(" and Visibile=1")
            _StrSql.Append(" order by ordine")
            _TariffariTipiMezzi = DM.GetDataTable(_StrSql.ToString)

            Return _TariffariTipiMezzi
        End Function


        Public Shared Function GetTariffari(ByVal Tipologia As Tariffario.Tipologie) As List(Of Tariffario)
            Dim _TariffariPratica As New List(Of Tariffario)
            Dim DM As New DataManager
            Try
                _TariffariPratica = TariffarioController.GetTariffari(DM, Nothing, Nothing, Nothing, Nothing, Nothing, Tipologia, Nothing, Nothing)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _TariffariPratica
        End Function

        Private Shared Function GetTariffari(
ByVal DM As DataManager,
ByVal IDPratica As Integer?,
ByVal IDFornitore As Integer?,
ByVal IDProforma As Integer?,
ByVal IDPagamento As Integer?,
ByVal IDDettaglioTariffario As Integer?,
ByVal Tipologia As Tariffario.Tipologie,
ByVal IDCollegamentoPraticaFornitore As Integer?,
ByVal IDTariffario As Integer?
) As List(Of Tariffario)


            Dim _StrSql As New StringBuilder

            Select Case Tipologia
                Case Tariffario.Tipologie.Pratica

                    _StrSql.Append("select distinct TT.*")
                    If IDPratica.HasValue Then
                        _StrSql.Append(",DP.Valore,DP.IDDettaglioPratica")
                    End If
                    _StrSql.Append(" from ")
                    _StrSql.Append(" TipiTariffari TT ")
                    If IDPratica.HasValue Then
                        _StrSql.Append(" LEFT OUTER JOIN DettaglioPratica DP ON TT.IDTipoTariffario=DP.IDTipoTariffario")
                        _StrSql.Append(" AND DP.IDDatiDocPratica=" & IDPratica.ToString)
                    End If
                    _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                    _StrSql.Append(" and (DT.DataFine is null or DT.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                    _StrSql.Append(" AND DT.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                    _StrSql.Append(" where")
                    _StrSql.Append(" Pratica=1")
                    _StrSql.Append(" and Visibile=1")
                    _StrSql.Append(" order by ordine")

                Case Tariffario.Tipologie.Fornitore


                    _StrSql.Append("select distinct TT.*")
                    If IDFornitore.HasValue Then
                        _StrSql.Append(",CPDF.Valore,CPDF.IDCollegamentoPraticaDettaglioFornitore")
                    End If
                    _StrSql.Append(" from ")
                    _StrSql.Append(" TipiTariffari TT ")
                    If IDPratica.HasValue Then
                        _StrSql.Append(" LEFT OUTER JOIN CollegamentiPraticheDettagliFornitori CPDF ON TT.IDTipoTariffario=CPDF.IDTipoTariffario")
                        _StrSql.Append(" AND CPDF.IDDatiDocPratica=" & IDPratica.ToString)
                        _StrSql.Append(" AND CPDF.IDFornitore=" & IDFornitore.ToString)
                        _StrSql.Append(" AND CPDF.IDCollegamentoPraticaFornitore=" & IDCollegamentoPraticaFornitore.ToString)

                    End If
                    _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                    _StrSql.Append(" and (DT.DataFine is null or DT.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                    _StrSql.Append(" AND DT.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                    _StrSql.Append(" where")
                    _StrSql.Append(" Fornitore=1")
                    _StrSql.Append(" and Visibile=1")
                    _StrSql.Append(" order by ordine")

                Case Tariffario.Tipologie.TipoIncidente
                    _StrSql.Append("select TT.*")
                    _StrSql.Append(" from ")
                    _StrSql.Append(" TipiTariffari TT ")
                    _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                    _StrSql.Append(" and (DT.DataFine is null or DT.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                    _StrSql.Append(" AND DT.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                    _StrSql.Append(" where")
                    _StrSql.Append(" TipoIncidente=1")
                    _StrSql.Append(" and Visibile=1")
                    _StrSql.Append(" order by ordine")

                Case Tariffario.Tipologie.Proforma
                    _StrSql.Append(" select * ")
                    _StrSql.Append(" from TipiTariffari tt  ")
                    If IDProforma.HasValue Then
                        _StrSql.Append(" left outer join ImportiProforme ip on tt.idtipotariffario=ip.idtipotariffario and IDDatiDocProforma=" & IDProforma)
                    End If
                    _StrSql.Append(" where")
                    _StrSql.Append(" Proforma=1")
                    _StrSql.Append(" and Visibile=1")

                Case Tariffario.Tipologie.Pagamento

                    _StrSql.Append(" select ")
                    _StrSql.Append(" Dp.* ")
                    _StrSql.Append(" ,tt.* ")
                    _StrSql.Append(" ,VDP.Numero AS NumeroPratica ")
                    _StrSql.Append(" ,VDP.DataCreazione as DataPratica   ")
                    _StrSql.Append(" ,f.CIG ")
                    _StrSql.Append(" ,tT.Trasparenza ")

                    _StrSql.Append(" ,Descrizione=case ")
                    _StrSql.Append(" 				when tt.Codice IN ('RinConv','NewCon') then ' '+f1.Nominativo+ ' (popolazione: '+CONVERT(varchar(20), CONVERT(int,dp.valore))+')' ")
                    _StrSql.Append(" 				when tt.Codice IN ('MagConv') then ' '+f1.Nominativo+ ' (durata: '+CONVERT(varchar(20), CONVERT(int,dp.valore))+' mesi)' ")
                    _StrSql.Append(" 				else '' ")
                    _StrSql.Append("            end ")


                    _StrSql.Append(" from DettagliPagamenti dp  ")
                    _StrSql.Append(" inner join TipiTariffari tt on dp.idtipotariffario=tt.idtipotariffario  ")
                    _StrSql.Append(" left outer join DatiDocumenti VDP ON DP.IDDatiDocPratica=VDP.IDDatiDocumento  ")
                    _StrSql.Append(" left outer join VistaFornitoriPratiche f ON DP.IDDatiDocPratica=f.IDDatiDocPratica and f.Codice='Enti' and CodiceTipoIntervento is null ")
                    _StrSql.Append(" left outer join VistaFornitori f1 ON f1.CodiceTipoFornitore='Enti' and left(dp.CodiceConvenzione,charindex('_', dp.CodiceConvenzione)-1)=f1.IDFornitore ")
                    _StrSql.Append(" where iddatidocPagamento=" & IDPagamento)


                Case Tariffario.Tipologie.DettaglioTariffario
                    _StrSql.Append("Select * ")
                    _StrSql.Append(" from DettagliTariffari ")
                    _StrSql.Append(" inner join TipiTariffari  on DettagliTariffari.IDTipoTariffario = TipiTariffari.IDtipotariffario")
                    _StrSql.Append(" where DettagliTariffari.IDDettaglioTariffario=" & IDDettaglioTariffario)

                Case Tariffario.Tipologie.TipoMezzo
                    _StrSql.Append("select TT.*")
                    _StrSql.Append(" from ")
                    _StrSql.Append(" TipiTariffari TT ")
                    _StrSql.Append(" left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario")
                    _StrSql.Append(" and (DT.DataFine is null or DT.DataFine>='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "')")
                    _StrSql.Append(" AND DT.DataInizio <='" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd") & "'")
                    _StrSql.Append(" where")
                    _StrSql.Append(" TipoMezzo=1")
                    _StrSql.Append(" and Visibile=1")
                    _StrSql.Append(" order by ordine")

                Case Tariffario.Tipologie.Tariffario

                    _StrSql.Append(" select t.IDTariffario ")
                    _StrSql.Append(" ,t.DescrizioneTariffario ")
                    _StrSql.Append(" ,tt.IDTipoTariffario ")
                    _StrSql.Append(" ,tt.Codice ")
                    _StrSql.Append(" ,tt.TipoTariffario ")
                    _StrSql.Append(" ,dt.IDDettaglioTariffario ")
                    _StrSql.Append(" ,dt.RangeDa ")
                    _StrSql.Append(" ,dt.RangeA ")
                    _StrSql.Append(" ,dt.StepDa ")
                    _StrSql.Append(" ,Dt.ValoreMinimo ")
                    _StrSql.Append(" ,dt.Valore ")
                    _StrSql.Append(" ,dt.DataInizio ")
                    _StrSql.Append(" from  ")
                    _StrSql.Append(" Tariffari T  ")
                    _StrSql.Append(" inner join DettagliTariffari DT ON  T.IDTariffario =DT.IDTariffario ")
                    _StrSql.Append(" inner join TipiTariffari TT on DT.IDTipoTariffario=TT.IDTipoTariffario ")
                    _StrSql.Append(" where ")
                    _StrSql.Append(" t.IDTariffario=" & IDTariffario)
                    _StrSql.Append(" order by ordine ")

            End Select

            Return TariffarioController.GetLista(DM, _StrSql.ToString, Tipologia)


        End Function


        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String, ByVal Tipologia As Tariffario.Tipologie) As List(Of Tariffario)
            Dim _TariffariPratica As New List(Of Tariffario)
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    Dim _Tariffario As New Tariffario(Tipologia)
                    _Tariffario.GetOggetto(DR)
                    Dim _TipoTariffario As New TipoTariffario
                    _TipoTariffario.GetOggetto(DR)
                    _Tariffario.TipoTariffario = _TipoTariffario
                    _TariffariPratica.Add(_Tariffario)
                Next
            End If
            Return _TariffariPratica
        End Function

        Public Shared Function FillDDLTipi(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder

            _StrSql.Append("Select distinct TipiTariffari.IdTipoTariffario, TipiTariffari.TipoTariffario ")
            _StrSql.Append(" from DettagliTariffari ")
            _StrSql.Append(" inner join TipiTariffari  on DettagliTariffari.IDTipoTariffario = TipiTariffari.IDtipotariffario")
            _StrSql.Append(" WHERE TipiTariffari.Codice in(")
            _StrSql.Append("'DC'")
            _StrSql.Append(",'Acc'")
            _StrSql.Append(",'OLOA'")
            _StrSql.Append(",'OL'")
            _StrSql.Append(",'Enti'")
            _StrSql.Append(",'Sup'")
            _StrSql.Append(",'Ref'")
            _StrSql.Append(",'Com'")
            _StrSql.Append(",'Enti'")
            _StrSql.Append(",'Sup'")
            _StrSql.Append(",'Ref'")
            _StrSql.Append(",'Com'")
            _StrSql.Append(")")
            _StrSql.Append(" AND (DettagliTariffari.DataFine is null or DettagliTariffari.DataFine>dbo.PT_getdate())")
            _StrSql.Append(" Order by TipiTariffari.TipoTariffario")
            dt = DM.GetDataTable(_StrSql.ToString)
            DM.Dispose()
            Return dt
        End Function
#End Region


        'Public GetTari As IEnumerable(Of Tariffario) = From tari In GetDetTariffari()
        Public Shared Function RicercaTariffari(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Tariffario)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" * from DettagliTariffari ")
            _StrSql.Append(" inner join TipiTariffari  on DettagliTariffari.IDTipoTariffario = TipiTariffari.IDtipotariffario")
            _StrSql.Append(" where 1=1 ")
            _StrSql.Append(" and TipiTariffari.Codice in(")
            _StrSql.Append(" 'DC'")
            _StrSql.Append(",'Acc'")
            _StrSql.Append(",'OLOA'")
            _StrSql.Append(",'OL'")
            _StrSql.Append(",'Enti'")
            _StrSql.Append(",'Sup'")
            _StrSql.Append(",'Ref'")
            _StrSql.Append(",'Com'")
            _StrSql.Append(",'Enti'")
            _StrSql.Append(",'Sup'")
            _StrSql.Append(",'Ref'")
            _StrSql.Append(",'Com'")
            _StrSql.Append(")")
            _StrSql.Append(" and (DettagliTariffari.DataFine is null or DettagliTariffari.DataFine>dbo.PT_getdate())")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "IDTipoTariffario".ToLower
                        _StrSql.Append(" AND DettagliTariffari.IDTipoTariffario like '%" & _HashTable(Prop).ToString & "%'")
                End Select
            Next
            _StrSql.Append(" Order by TipoTariffario,Principale,SenzaVeicoli,ConFornitoreEsterno")
            Return TariffarioController.GetLista(DM, _StrSql.ToString, Tariffario.Tipologie.DettaglioTariffario)
        End Function


    End Class
End Namespace
