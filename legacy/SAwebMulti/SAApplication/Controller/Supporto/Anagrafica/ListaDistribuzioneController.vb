Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Namespace Controller.Supporto.Anagrafica
    Public Class ListaDistribuzioneController
        Public Shared Function GetOggetto(ByVal _IDListaDistribuzione As Integer) As ListaDistribuzione
            Dim _ListaDistribuzione As ListaDistribuzione
            Dim DM As New DataManager
            Try
                _ListaDistribuzione = GetOggetto(DM, _IDListaDistribuzione)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListaDistribuzione
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal _IDListaDistribuzione As Integer) As ListaDistribuzione
            Dim _ListaDistribuzione As New ListaDistribuzione
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select *")
            _StrSql.Append(" from")
            _StrSql.Append(" ListeDistribuzione LD")
            _StrSql.Append(" Where")
            _StrSql.Append(" LD.IDListaDistribuzione=" & _IDListaDistribuzione)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _ListaDistribuzione.GetOggetto(DT.Rows(0))
                _ListaDistribuzione.ListaUtenti = CaricaUtenti(DM, _IDListaDistribuzione)
            End If
            Return _ListaDistribuzione
        End Function

        Private Shared Function CaricaUtenti(ByVal DM As DataManager, ByVal _IDListaDistribuzione As Integer) As Dictionary(Of Persona, Boolean?)
            Dim _ListaPersone As New Dictionary(Of Persona, Boolean?)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select *")
            _StrSql.Append(" from")
            _StrSql.Append(" ListeDistribuzione LD")
            _StrSql.Append(" INNER JOIN CollegamentiListeDistribuzioneUtenti CLDU ON LD.IDListaDistribuzione=CLDU.IDListaDistribuzione")
            _StrSql.Append(" INNER JOIN Utenti U ON CLDU.IDUtente=U.IDUtente")
            _StrSql.Append(" Where")
            _StrSql.Append(" LD.IDListaDistribuzione=" & _IDListaDistribuzione)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _Persona As New Persona
                _Persona.GetOggetto(DR)
                Dim Attivita As Boolean = False
                If DR("Attivita") IsNot DBNull.Value Then Attivita = DR("Attivita")
                _ListaPersone.Add(_Persona, Attivita)

            Next
            Return _ListaPersone
        End Function
        Public Shared Function ListaListeDistribuzione(ByVal _IDCommittente As Integer, ByVal _IDTipoProtocollo As Integer) As List(Of ListaDistribuzione)
            Dim _ListaLisDistribuzione As List(Of ListaDistribuzione) = Nothing
            Dim DM As New DataManager
            Try
                _ListaLisDistribuzione = ListaListeDistribuzione(DM, _IDCommittente, _IDTipoProtocollo)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListaLisDistribuzione
        End Function

        Public Shared Function ListaListeDistribuzione(ByVal DM As DataManager, ByVal _IDCommittente As Integer, ByVal _IDTipoProtocollo As Integer) As List(Of ListaDistribuzione)
            Dim _ListaLisDistribuzione As New List(Of ListaDistribuzione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select *")
            _StrSql.Append(" from")
            _StrSql.Append(" ListeDistribuzione LD")
            _StrSql.Append(" INNER JOIN CollegamentiListaDistribuzioneTipiProtocolli CLDTP ON LD.IDListaDistribuzione=CLDTP.IDListaDistribuzione")
            _StrSql.Append(" INNER JOIN CollegamentiCommesseTipiProtocolli CCTP ON CLDTP.IDCollegamentoComTipoProt=CCTP.IDCollegamentoComTipoProt")
            _StrSql.Append(" Where")
            _StrSql.Append(" IDCommittente=" & _IDCommittente)
            _StrSql.Append(" AND IDTipoProtocollo=" & _IDTipoProtocollo)

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _ListaDstrib As New ListaDistribuzione
                _ListaDstrib.GetOggetto(DR)
                _ListaLisDistribuzione.Add(_ListaDstrib)
            Next
            Return _ListaLisDistribuzione
        End Function
    End Class
End Namespace
