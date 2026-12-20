Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class RataFornitoreController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RataFornitore As RataFornitore) As RataFornitore
            Dim _StrSql As StringBuilder
            If _RataFornitore.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM RateFornitori Where IDRataFornitore=" & _RataFornitore.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _RataFornitore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _RataFornitore = Inserisci(DM, _RataFornitore)
            End If
            Return _RataFornitore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _RataFornitore As RataFornitore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _RataFornitore As RataFornitore) As RataFornitore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _RataFornitore.IdUtenteCreazione.HasValue Then _RataFornitore.IdUtenteCreazione = _RataFornitore.IDUtente
                If Not _RataFornitore.DataCreazione.HasValue Then _RataFornitore.DataCreazione = Now

                _StrSql = New StringBuilder("SELECT * FROM RateFornitori Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _RataFornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _RataFornitore.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _RataFornitore
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetRateFornitore(ByVal IDRateizzazioneFornitore As Integer?, Stornata As Boolean?, DataScadenza As Date?) As List(Of RataFornitore)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select * from RateFornitori rf where 1=1")
            If IDRateizzazioneFornitore.HasValue Then _StrSql.Append(" and rf.IdRateizzazioneFornitore=" & IDRateizzazioneFornitore.ToString)
            If Stornata.HasValue Then _StrSql.Append(" and rf.Stornata=" & (Stornata).ToBit)
            If DataScadenza.HasValue Then _StrSql.Append(" and rf.DataScadenza ='" & CDate(DataScadenza) & "'")

            Return RataFornitoreController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetNumeroFattura(dm As DataManager) As String
            Dim _StrSql As New StringBuilder

            _StrSql.Append("exec up_GetNumeroFatturaCLO")

            Return dm.ExScalarSql(_StrSql.ToString)
        End Function

        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of RataFornitore)
            Dim _RichiamiFornitore As New List(Of RataFornitore)
            Dim _RataFornitore As RataFornitore
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _RataFornitore = New RataFornitore
                    _RataFornitore.GetOggetto(DR)
                    _RataFornitore.RateizzazioneFornitore = RateizzazioneFornitoreController.getOggetto(_RataFornitore.RateizzazioneFornitore.ID)
                    _RichiamiFornitore.Add(_RataFornitore)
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
