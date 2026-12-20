Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Namespace Controller
    Public Class RuoloController
#Region "GetOggetto"
        Public Shared Function getOggetto(ByVal IdRuolo As Integer?) As Ruolo
            Dim Dm As New DataManager
            Dim _Ruolo As Ruolo = Nothing
            Try

                _Ruolo = getOggetto(Dm, IdRuolo)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Ruolo
        End Function
        Public Shared Function getOggetto(ByVal CodRuolo As String, ByVal IDCommittente As Integer?) As Ruolo
            Dim Dm As New DataManager
            Dim _Ruolo As Ruolo = Nothing
            Try

                _Ruolo = getOggetto(Dm, CodRuolo, IDCommittente)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Ruolo
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdRuolo As Integer?) As Ruolo
            Dim _StrSql As StringBuilder
            Dim _Ruolo As Ruolo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select *")
                _StrSql.Append(" from Ruoli ")
                _StrSql.Append(" Where IDRuolo=" & IdRuolo)
                _Ruolo = New Ruolo
                _Ruolo.ID = IdRuolo
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count < 1 Then
                    Throw New GretaEasyEccezione("Ruolo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim DR As DataRow = DT.Rows(0)
                    _Ruolo.GetOggetto(DR)
                End If
            End If
            Return _Ruolo
        End Function
     
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal CodRuolo As String, ByVal IDCommittente As Integer?) As Ruolo
            Dim _StrSql As StringBuilder
            Dim _Ruolo As Ruolo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select *")
                _StrSql.Append(" from Ruoli ")
                _StrSql.Append(" Where CodRuolo=" & CodRuolo & " AND IDCommittente=" & IDCommittente)
                _Ruolo = New Ruolo
                _Ruolo.Codice = CodRuolo
                _Ruolo.IDCommittente = IDCommittente
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count < 1 Then
                    Throw New GretaEasyEccezione("Ruolo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim DR As DataRow = DT.Rows(0)
                    _Ruolo.GetOggetto(DR)
                End If
            End If
            Return _Ruolo
        End Function
#End Region

#Region "Liste"
        Public Shared Function ListaRuoli(ByVal IDCommittente As Integer?) As List(Of Ruolo)
            Dim Dm As New DataManager
            Dim _Ruoli As List(Of Ruolo) = Nothing
            Try
                _Ruoli = ListaRuoli(Dm, IDCommittente)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Ruoli
        End Function
        Public Shared Function ListaRuoli(ByVal Dm As DataManager, ByVal IDCommittente As Integer) As List(Of Ruolo)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select *")
            _StrSql.Append(" from Ruoli ")
            _StrSql.Append(" Where IDCommittente=" & IDCommittente)
            _StrSql.Append(" ORDER BY Ruolo")
            Return GetLista(_StrSql.ToString)
        End Function
        Public Shared Function ListaRuoli(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As List(Of Ruolo)
            Dim Dm As New DataManager
            Dim _Ruoli As List(Of Ruolo) = Nothing
            Try
                _Ruoli = ListaRuoli(Dm, IDUtente, IDCommittente)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Ruoli
        End Function
        Public Shared Function ListaRuoli(ByVal Dm As DataManager, ByVal IDUtente As Integer?, ByVal IDCommittente As Integer) As List(Of Ruolo)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select * ")
            _StrSql.Append(" from Ruoli R with(nolock) ")
            _StrSql.Append(" INNER JOIN UtentiCommittenti UC  with(nolock) ON R.IDRuolo=UC.IDRuolo")
            _StrSql.Append(" Where R.IDCommittente=" & IDCommittente & " AND UC.IDUtente=" & IDUtente)
            Return GetLista(_StrSql.ToString)
        End Function
        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of Ruolo)
            Dim _Ruoli As New List(Of Ruolo)
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    Dim _Ruolo As New Ruolo
                    _Ruolo.GetOggetto(DR)
                    _Ruoli.Add(_Ruolo)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Ruoli
        End Function

#End Region
    End Class
End Namespace
