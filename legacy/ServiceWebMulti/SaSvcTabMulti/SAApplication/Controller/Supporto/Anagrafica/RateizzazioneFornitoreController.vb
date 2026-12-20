Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto.Anagrafica.RateizzazioneFornitore
Imports System.Data.SqlClient

Namespace Controller.Supporto.Anagrafica

    Public Class RateizzazioneFornitoreController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RateizzazioneFornitore As RateizzazioneFornitore) As RateizzazioneFornitore
            Dim _StrSql As StringBuilder
            If _RateizzazioneFornitore.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM RateizzazioniFornitori Where IDRateizzazioneFornitore=" & _RateizzazioneFornitore.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _RateizzazioneFornitore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _RateizzazioneFornitore = Inserisci(DM, _RateizzazioneFornitore)
            End If
            Return _RateizzazioneFornitore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _RateizzazioneFornitore As RateizzazioneFornitore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _RateizzazioneFornitore As RateizzazioneFornitore) As RateizzazioneFornitore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _RateizzazioneFornitore.IdUtenteCreazione.HasValue Then _RateizzazioneFornitore.IdUtenteCreazione = _RateizzazioneFornitore.IDUtente
                If Not _RateizzazioneFornitore.DataCreazione.HasValue Then _RateizzazioneFornitore.DataCreazione = Now

                _StrSql = New StringBuilder("SELECT * FROM RateizzazioniFornitori Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _RateizzazioneFornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _RateizzazioneFornitore.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _RateizzazioneFornitore
        End Function

        Public Shared Function getOggetto(ByVal _IDRateizzazioneFornitore As Integer?) As RateizzazioneFornitore
            Dim DM As New DataManager
            Dim _RateizzazioneFornitore As RateizzazioneFornitore = Nothing
            Try
                _RateizzazioneFornitore = getOggetto(DM, _IDRateizzazioneFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _RateizzazioneFornitore
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDRateizzazioneFornitore As Integer?) As RateizzazioneFornitore
            Dim _StrSql As StringBuilder
            Dim _RateizzazioneFornitore As RateizzazioneFornitore
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM RateizzazioniFornitori  with(nolock) Where IDRateizzazioneFornitore=" & _IDRateizzazioneFornitore)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _RateizzazioneFornitore = New RateizzazioneFornitore
                    _RateizzazioneFornitore.GetOggetto(DT.Rows(0))
                    _RateizzazioneFornitore.Fornitore = FornitoreController.getOggetto(_RateizzazioneFornitore.Fornitore.ID)
                Else
                    Throw New GretaEasyEccezione("Oggetto non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _RateizzazioneFornitore
        End Function
#End Region
#Region "Shared"
        Public Shared Function GetRateizzazioniFornitore(ByVal IDFornitore As Integer?, AllineamentiDaInviare As Boolean?) As List(Of RateizzazioneFornitore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from RateizzazioniFornitori rf where 1=1")
            If IDFornitore.HasValue Then _StrSql.Append(" and rf.IdFornitore=" & IDFornitore.ToString)
            If AllineamentiDaInviare.HasValue Then _StrSql.Append(" and rf.AllineamentoRidInviato=" & (Not AllineamentiDaInviare).ToBit & " and rf.DataUltimaRata>getdate()")

            Return RateizzazioneFornitoreController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Sub CreaBonus(dm As DataManager, _DataRata As Date, ByVal IDFornitore As Integer?)
            Dim par As New List(Of SqlParameter)
            par.Add(New SqlClient.SqlParameter("@Date", _DataRata))
            If IDFornitore.HasValue Then par.Add(New SqlClient.SqlParameter("@IDFornitore", IDFornitore))
            dm.ExNonQueryByProcedure("up_CreaRateizzazioniBonusCLO", par, 300)

        End Sub
        Public Shared Function GetRateFornitori(_DataRata As Date) As List(Of RateizzazioneFornitore)
            Return GetRateFornitori(_DataRata, TipoRateizzazione.Attrezzature, Nothing)
        End Function
        Public Shared Function GetRateFornitori(_DataRata As Date, _tipo As TipoRateizzazione, _IDFornitore As Integer?) As List(Of RateizzazioneFornitore)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("Declare @Date as date")
            _StrSql.Append(" set @Date='" & CDate(_DataRata) & "'")
            _StrSql.Append("")

            _StrSql.Append(" select * from RateizzazioniFornitori rf ")
            _StrSql.Append(" left outer join RateFornitori r on rf.IDRateizzazioneFornitore=r.IDRateizzazioneFornitore and isnull(Stornata,0)=0 and month(r.DataScadenza)=month(@Date) and year(r.DataScadenza)=year(@Date)  and r.Cancellato=0")
            _StrSql.Append(" where  rf.Cancellato=0")
            _StrSql.Append(" and rf.DataPrimaRata<=@Date ")
            _StrSql.Append(" and isnull(dateadd(month,1,rf.DataUltimaRataEmessa),@Date)<=@Date ")
            _StrSql.Append(" and rf.NumeroRateEmesse<NumeroRate ")
            _StrSql.Append(" and r.IDRataFornitore is null")
            _StrSql.Append(" and rf.IDTipoRateizzazione=" & _tipo)
            If _IDFornitore.HasValue Then _StrSql.Append(" and rf.IDFornitore=" & _IDFornitore)


            Return RateizzazioneFornitoreController.GetLista(_StrSql.ToString)
        End Function

        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of RateizzazioneFornitore)
            Dim _RichiamiFornitore As New List(Of RateizzazioneFornitore)
            Dim _RateizzazioneFornitore As RateizzazioneFornitore
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _RateizzazioneFornitore = New RateizzazioneFornitore
                    _RateizzazioneFornitore.GetOggetto(DR)
                    _RateizzazioneFornitore.Fornitore = FornitoreController.getOggetto(_RateizzazioneFornitore.Fornitore.ID)
                    _RichiamiFornitore.Add(_RateizzazioneFornitore)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _RichiamiFornitore
        End Function


#End Region

    End Class
End Namespace
