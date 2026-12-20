Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Documenti.Componenti

    Public Class AdempimentoPagamentoController
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AdempimentoPagamento As AdempimentoPagamento) As AdempimentoPagamento
            Dim _StrSql As StringBuilder
            If _AdempimentoPagamento.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM AdempimentiPagamenti Where IDAdempimentoPagamento=" & _AdempimentoPagamento.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _AdempimentoPagamento.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _AdempimentoPagamento = Inserisci(DM, _AdempimentoPagamento)
            End If
            Return _AdempimentoPagamento
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _AdempimentoPagamento As AdempimentoPagamento) As AdempimentoPagamento
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _AdempimentoPagamento.IdUtenteCreazione.HasValue Then _AdempimentoPagamento.IdUtenteCreazione = _AdempimentoPagamento.IdUtente
                If Not _AdempimentoPagamento.DataCreazione.HasValue Then _AdempimentoPagamento.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM AdempimentiPagamenti Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AdempimentoPagamento.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _AdempimentoPagamento.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _AdempimentoPagamento
        End Function

        Public Shared Function GetAdempimentiPagamento(ByVal IDPagamento As Integer?) As List(Of AdempimentoPagamento)
            Dim dm As New DataManager
            Try
                Return GetAdempimentiPagamento(dm, IDPagamento)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
        End Function

        Public Shared Function GetAdempimentiPagamento(ByVal dm As DataManager, ByVal IDPagamento As Integer?) As List(Of AdempimentoPagamento)
            Dim _StrSql As StringBuilder = New StringBuilder
            Dim _AdempimentiPagamenti As New List(Of AdempimentoPagamento)


            _StrSql.Append(" Select  ")
            _StrSql.Append(" ap.* ")
            _StrSql.Append(" from  ")
            _StrSql.Append(" AdempimentiPagamenti ap ")
            _StrSql.Append(" where ap.IDDatiDocPagamento=" & IDPagamento)

            Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
            For Each dr As DataRow In DT.Rows
                Dim _AdempimentoPagamento As New AdempimentoPagamento
                _AdempimentoPagamento.GetOggetto(dr)
                _AdempimentiPagamenti.Add(_AdempimentoPagamento)
            Next

            Return _AdempimentiPagamenti

        End Function
    End Class
End Namespace
