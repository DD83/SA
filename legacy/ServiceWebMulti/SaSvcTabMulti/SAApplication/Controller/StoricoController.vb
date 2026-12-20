Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller
    Public Class StoricoController
#Region "Liste"

        Public Shared Function RicercaStorico(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Storico)
            Dim _ListaStorico As New List(Of Storico)
            Dim _Oggetto As Storico.OggettiStorico
            _Oggetto = CType([Enum].Parse(GetType(Storico.OggettiStorico), _HashTable("Parametro1")), Storico.OggettiStorico)
            Dim _StrSql As New StringBuilder
            Select Case _Oggetto
                Case Storico.OggettiStorico.Albero
                    If _HashTable("Parametro2") IsNot Nothing Then
                        _StrSql = New StringBuilder("SELECT * FROM VistaStoricoAlbero Where IDOggetto=" & _HashTable("Parametro2").ToString)

                        For Each Prop As String In _HashTable.Keys
                            Select Case Prop.ToLower
                                Case "DataCreazione".ToLower
                                    _StrSql.Append(" AND CAST(FLOOR(CAST(Data AS FLOAT)) AS DATETIME)='" & _HashTable(Prop).ToString & "'")
                                Case "Utente.Denominazione".ToLower
                                    _StrSql.Append(" AND Cognome+isnull(', '+Nome,'') like '" & _HashTable(Prop).ToString & "%'")
                                Case "Descrizione".ToLower
                                    _StrSql.Append(" AND Movimento like '%" & _HashTable(Prop).ToString & "%'")
                            End Select
                        Next
                        _StrSql.Append(" ORDER BY Data asc")
                        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                        For Each DR As DataRow In DT.Rows
                            Dim _Storico As New Storico(_Oggetto)
                            _Storico.GetOggetto(DR)
                            _ListaStorico.Add(_Storico)
                        Next


                    End If
            End Select
            Return _ListaStorico
        End Function
#End Region
    End Class
End Namespace
