Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Controller.Supporto
    Public Class RegioneController
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IdRegione As Integer?) As Regione
            If DM Is Nothing Then
                Throw New Eccezioni.GretaEasyEccezione("DataManager non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Return GetRegioni(DM, _IdRegione).First
            End If
        End Function
        Public Shared Function GetRegione(ByVal _IdRegione As Integer?) As Regione
            Dim DM As New DataManager()
            Dim r As Regione = GetRegioni(DM, _IdRegione).First
            DM.Dispose()
            Return r
        End Function

        Public Shared Function GetRegioni() As List(Of Regione)
            Dim DM As New DataManager()
            Dim l As List(Of Regione) = GetRegioni(DM, Nothing)
            DM.Dispose()
            Return l
        End Function
        Public Shared Function GetRegioni(ByVal DM As DataManager, ByVal _IdRegione As Integer?) As List(Of Regione)
            Dim _StrSql As New StringBuilder
            Dim _Regioni As New List(Of Regione)

            _StrSql.Append("SELECT * FROM Regioni")
            If _IdRegione.HasValue Then _StrSql.Append(" WHERE IdRegione=" & _IdRegione.Value)

            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Regione As New Regione
                    _Regione.GetOggetto(DR)
                    _Regioni.Add(_Regione)
                Next
            Catch ex As Exception

            End Try
            Return _Regioni
        End Function
    End Class
End Namespace
