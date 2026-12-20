Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Namespace Controller.Supporto.Anagrafica
    Public Class TipoRifiutoController

        Public Shared Function GetOggetto(ByVal IDTipologia As Integer) As TipoRifiuto
            Dim _Tipologia As TipoRifiuto = Nothing
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder("select * from TipiRifiuti WHERE IDTipoRifiuto=" & IDTipologia)
            Try
                _Tipologia = GetOggetto(DM, _StrSql.ToString)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Tipologia
        End Function
        Public Shared Function GetOggetto(ByVal Codice As String) As TipoRifiuto
            Dim _Tipologia As TipoRifiuto = Nothing
            Dim DM As New DataManager
            Dim _StrSql As New StringBuilder("select * from TipiRifiuti WHERE CodiceRifiuto='" & Codice.Replace("'", "''") & "'")
            Try
                _Tipologia = GetOggetto(DM, _StrSql.ToString)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Tipologia
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal sqlstr As String) As TipoRifiuto
            Dim _Tipologia As New TipoRifiuto
            Dim DT As DataTable = DM.GetDataTable(sqlstr)
            If DT.Rows.Count > 0 Then
                _Tipologia.GetOggetto(DT.Rows(0))
            End If

            Return _Tipologia
        End Function

        

        Public Shared Function ListaTipoRifiuti() As List(Of TipoRifiuto)
            Dim _ListaTipologia As List(Of TipoRifiuto) = Nothing
            Dim DM As New DataManager
            Try
                _ListaTipologia = ListaTipoRifiuti(DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListaTipologia
        End Function
        Public Shared Function ListaTipoRifiuti(ByVal DM As DataManager) As List(Of TipoRifiuto)
            Return ListaTipoRifiuti(DM, Nothing, Nothing, Nothing)
        End Function
        Public Shared Function ListaTipoRifiuti(ByVal Codice As String, ByVal Pericolosi As Boolean?) As List(Of TipoRifiuto)
            Return ListaTipoRifiuti(Codice, Pericolosi, Nothing)
        End Function
        Public Shared Function ListaTipoRifiuti(ByVal Codice As String, ByVal Pericolosi As Boolean?, ByVal count As Integer?) As List(Of TipoRifiuto)
            Dim _ListaTipologia As List(Of TipoRifiuto) = Nothing
            Dim DM As New DataManager
            Try
                _ListaTipologia = ListaTipoRifiuti(DM, Codice, Pericolosi, count)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListaTipologia
        End Function
        Public Shared Function ListaTipoRifiuti(ByVal DM As DataManager, ByVal Codice As String, ByVal Pericolosi As Boolean?, ByVal count As Integer?) As List(Of TipoRifiuto)
            Dim _ListaTipologia As New List(Of TipoRifiuto)
            Dim _StrSql As New StringBuilder("select ")
            If count.HasValue Then _StrSql.Append(" TOP " & count)
            _StrSql.Append(" *")
            _StrSql.Append(" from TipiRifiuti ")
            _StrSql.Append(" WHERE 1=1")
            If Not String.IsNullOrEmpty(Codice) Then _StrSql.Append(" AND CodiceRifiuto like '" & Codice.Replace("'", "''") & "%'")
            If Pericolosi.HasValue Then _StrSql.Append(" AND Pericoloso=" & IIf(Pericolosi.Value, "1", "0").ToString)

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _Tipologia As New TipoRifiuto
                _Tipologia.GetOggetto(DR)
                _ListaTipologia.Add(_Tipologia)
            Next
            Return _ListaTipologia
        End Function

        Public Shared Function RicercaTipiRifiuti(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of TipoRifiuto)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe)
            _StrSql.Append(" *")
            _StrSql.Append(" FROM TipiRifiuti")
            _StrSql.Append(" where 1=1")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Codice".ToLower
                        _StrSql.Append(" AND CodiceRifiuto ='" & _HashTable(Prop).ToString & "'")
                    Case "Descrizione".ToLower
                        _StrSql.Append(" AND DescrizioneRifiuto like '%" & _HashTable(Prop).ToString & "%'")
                End Select
            Next
            _StrSql.Append(" Order by Ordine,CodiceRifiuto,Pericoloso")

            Dim _TipiRifiuto As New List(Of TipoRifiuto)
            Dim _TipoRifiuto As TipoRifiuto

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                _TipoRifiuto = New TipoRifiuto
                _TipoRifiuto.GetOggetto(DR)
                _TipiRifiuto.Add(_TipoRifiuto)
            Next

            Return _TipiRifiuto
        End Function

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _TipoRifiuto As TipoRifiuto) As TipoRifiuto
            Dim _StrSql As StringBuilder
            If _TipoRifiuto.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM TipiRifiuti Where IDTipoRifiuto=" & _TipoRifiuto.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _TipoRifiuto.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _TipoRifiuto = Inserisci(DM, _TipoRifiuto)
            End If
            Return _TipoRifiuto
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _TipoRifiuto As TipoRifiuto) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _TipoRifiuto As TipoRifiuto) As TipoRifiuto
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM TipiRifiuti Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _TipoRifiuto.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                _TipoRifiuto.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _TipoRifiuto
        End Function



    End Class
End Namespace

