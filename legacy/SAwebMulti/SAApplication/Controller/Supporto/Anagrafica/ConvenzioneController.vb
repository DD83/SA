Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Imports System
Imports System.Linq
Imports System.Collections
Imports System.Collections.Generic
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Namespace Controller.Supporto.Anagrafica

    Public Class ConvenzioneController

#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdConvenzione As Integer?) As Convenzione
            Dim _Convenzione As Convenzione = Nothing
            Dim Dm As New DataManager
            Try
                _Convenzione = getOggetto(Dm, IdConvenzione)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _Convenzione
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdConvenzione As Integer?) As Convenzione
            Dim _StrSql As StringBuilder
            Dim _Convenzione As Convenzione = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select * ")
                _StrSql.Append(" from Convenzioni a")
                _StrSql.Append(" Where IdConvenzione=" & IdConvenzione.ToString)

                _Convenzione = New Convenzione
                _Convenzione.ID = IdConvenzione
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Convenzione.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("Convenzione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Convenzione
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Convenzione As Convenzione) As Convenzione
            Return _Convenzione
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Convenzione As Convenzione) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Convenzione As Convenzione) As Convenzione
            Return _Convenzione
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetConvenzioni() As List(Of Convenzione)
            Dim Dm As New DataManager
            Dim _List As List(Of Convenzione) = Nothing
            Try
                _List = ConvenzioneController.GetConvenzioni(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetConvenzioni(ByVal Dm As DataManager) As List(Of Convenzione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from Convenzioni ")
            _StrSql.Append(" Order by NumeroConvenzione")
            Return ConvenzioneController.GetLista(Dm, _StrSql.ToString)
        End Function
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of Convenzione)
            Dim _Convenzioni As New List(Of Convenzione)
            Dim _Convenzione As Convenzione

            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                _Convenzione = New Convenzione
                _Convenzione.GetOggetto(DR)
                _Convenzioni.Add(_Convenzione)
            Next

            Return _Convenzioni
        End Function
#End Region

        'Public GetConve As IEnumerable(Of Convenzione) = From conv In GetConvenzioni()

        Public Shared Function RicercaConvenzioni(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Convenzione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" * from Convenzioni ")
            _StrSql.Append(" where 1=1 ")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "NumeroConvenzione".ToLower
                        _StrSql.Append(" AND NumeroConvenzione like '%" & _HashTable(Prop).ToString & "%'")
                    Case "DescrizioneConvenzione".ToLower
                        _StrSql.Append(" AND DescrizioneConvenzione like '%" & _HashTable(Prop).ToString & "%'")
                    Case "DataScadenzaDal".ToLower
                        _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaDal AS FLOAT)) AS DATETIME) >= '" & _HashTable(Prop).ToString & "'")
                    Case "DataScadenzaAl".ToLower
                        _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaAl AS FLOAT)) AS DATETIME) <= '" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            _StrSql.Append(" Order by NumeroConvenzione")
            Return ConvenzioneController.GetLista(DM, _StrSql.ToString)
        End Function
    End Class
End Namespace
