Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Namespace Controller.Supporto.Anagrafica
    Public Class TipologiaProtocolloController
        Public Shared Function GetOggetto(ByVal _IDTipologia As Integer) As TipologiaProtocollo
            Dim _Tipologia As TipologiaProtocollo = Nothing
            Dim DM As New DataManager
            Try
                _Tipologia = GetOggetto(DM, _IDTipologia, Nothing, Nothing)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Tipologia
        End Function

        Public Shared Function GetOggetto(ByVal _Codice As String, ByVal _IDDominio As Integer?) As TipologiaProtocollo
            Dim _Tipologia As TipologiaProtocollo = Nothing
            Dim DM As New DataManager
            Try
                _Tipologia = GetOggetto(DM, Nothing, _Codice, _IDDominio)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Tipologia
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal _IDTipologia As Integer?, ByVal _Codice As String, ByVal _IDDominio As Integer?) As TipologiaProtocollo
            Dim _Tipologia As New TipologiaProtocollo
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select *")
            _StrSql.Append(" from")
            _StrSql.Append(" TipiProtocolli TP")
            _StrSql.Append(" Where 1=1")
            If _IDDominio.HasValue Then _StrSql.Append(" and  IDDominio=" & _IDDominio)
            If _IDTipologia.HasValue Then _StrSql.Append(" and IDTipoProtocollo=" & _IDTipologia)
            If Not String.IsNullOrEmpty(_Codice) Then _StrSql.Append(" and TipoProtocollo='" & _Codice & "'")


            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _Tipologia.GetOggetto(DT.Rows(0))
            End If

            Return _Tipologia
        End Function
        Public Shared Function ListaTipologiaProtocollo(ByVal _IDCommittente As Integer, ByVal Entrata As Boolean) As List(Of TipologiaProtocollo)
            Dim _ListaTipologia As List(Of TipologiaProtocollo) = Nothing
            Dim DM As New DataManager
            Try
                _ListaTipologia = ListaTipologiaProtocollo(DM, _IDCommittente, Entrata)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListaTipologia
        End Function

        Public Shared Function ListaTipologiaProtocollo(ByVal DM As DataManager, ByVal _IDCommittente As Integer, ByVal Entrata As Boolean) As List(Of TipologiaProtocollo)
            Dim _ListaTipologia As New List(Of TipologiaProtocollo)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select *")
            _StrSql.Append(" from")
            _StrSql.Append(" TipiProtocolli TP")
            _StrSql.Append(" INNER JOIN CollegamentiCommesseTipiProtocolli CCTP ON TP.IDTipoProtocollo=CCTP.IDTipoProtocollo")
            _StrSql.Append(" Where")
            _StrSql.Append(" IDCommittente=" & _IDCommittente)
            If Entrata Then
                _StrSql.Append(" AND Entrata=1")
            Else
                _StrSql.Append(" AND Uscita=1")
            End If
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _TipologiaProto As New TipologiaProtocollo
                _TipologiaProto.GetOggetto(DR)
                _ListaTipologia.Add(_TipologiaProto)
            Next
            Return _ListaTipologia
        End Function
    End Class
End Namespace
