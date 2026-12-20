Imports SAApplication.Utility
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports System.Configuration

Namespace Controller.Comunicazioni
    Public Class SpedizioneController
        Public Shared Function getOggetto(ByVal _IDSpedizione As Integer) As Spedizione
            Dim Dm As New DataManager
            Dim _Spedizione As Spedizione = Nothing
            Try
                _Spedizione = getOggetto(Dm, _IDSpedizione)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                Dm.Dispose()
            End Try
            Return _Spedizione
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDSpedizione As Integer) As Spedizione

            Dim _StrSql As StringBuilder
            Dim _Spedizione As Spedizione
            Try
                _StrSql = New StringBuilder
                _StrSql.Append("Select * from Spedizioni  with(nolock) ")
                _StrSql.Append(" Where IDSpedizione = " & _IDSpedizione)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Spedizione = New Spedizione
                    _Spedizione.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Protocollo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Spedizione
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Spedizione As SAApplication.Oggetti.Comunicazioni.Spedizione) As SAApplication.Oggetti.Comunicazioni.Spedizione

            If _Spedizione.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim _StrSql As StringBuilder
                    _StrSql = New StringBuilder("SELECT * FROM Spedizioni  with(nolock) Where IDSpedizione=" & _Spedizione.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        If Not _Spedizione.DataCancellazione.HasValue Then
                            DR = _Spedizione.PutOggetto(DR)
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                            If _Spedizione.Allegati.Count > 0 Then
                                _StrSql = New StringBuilder("SELECT * FROM AllegatiSpedizioni  with(nolock) Where IDSpedizione=" & _Spedizione.ID)
                                DT = DM.GetDataTable(_StrSql.ToString)
                                'Dim Chiave1, Chiave2, Chiave3, Chiave4 As String
                                For Each DR2 As DataRow In DT.Rows
                                    'If _Spedizione.Allegati IsNot Nothing Then
                                    '    Chiave1 = If(DR2("Chiave1") Is DBNull.Value, Nothing, DR2("Chiave1"))
                                    '    Chiave2 = If(DR2("Chiave2") Is DBNull.Value, Nothing, DR2("Chiave2"))
                                    '    Chiave3 = If(DR2("Chiave3") Is DBNull.Value, Nothing, DR2("Chiave3"))
                                    '    Chiave4 = If(DR2("Chiave4") Is DBNull.Value, Nothing, DR2("Chiave4"))

                                    '    Dim index As Integer = _Spedizione.Allegati.FindIndex(Function(AL) _
                                    '                                                                AL.Chiave1 = Chiave1 AndAlso _
                                    '                                                                AL.Chiave2 = Chiave2 AndAlso _
                                    '                                                                AL.Chiave3 = Chiave3 AndAlso _
                                    '                                                                AL.Chiave4 = Chiave4)
                                    '    If index = -1 Then
                                    '        DR2.Delete()
                                    '    End If
                                    'End If
                                    DR2.Delete()
                                Next
                                For Each _All As Risorsa In _Spedizione.Allegati
                                    'Dim DRArr() As DataRow = DT.Select("Chiave1='" & _All.Chiave1 & "'" & _
                                    '                                   "AND Chiave2='" & _All.Chiave2 & "'" & _
                                    '                                   "AND Chiave3='" & _All.Chiave3 & "'" & _
                                    '                                   "AND Chiave4='" & _All.Chiave4 & "'")
                                    'If DRArr Is Nothing OrElse DRArr.Count = 0 Then
                                    DR = DT.NewRow
                                    DR("IDSpedizione") = _Spedizione.ID
                                    With _All
                                        If .Chiave1 IsNot Nothing Then DR("Chiave1") = .Chiave1
                                        If .Chiave2 IsNot Nothing Then DR("Chiave2") = .Chiave2
                                        If .Chiave3 IsNot Nothing Then DR("Chiave3") = .Chiave3
                                        If .Chiave4 IsNot Nothing Then DR("Chiave4") = .Chiave4
                                        If .ID IsNot Nothing Then DR("IDRisorsaImmagine") = .ID
                                    End With
                                    DT.Rows.Add(DR)
                                    'End If
                                Next
                                DM.UpdateDataTable(DT, _StrSql.ToString)
                            End If
                        Else
                            DR.Delete()
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                            DM.ExSql("DELETE from AllegatiSpedizioni Where IDSpedizione=" & _Spedizione.ID)
                        End If
                    End If
                End If
            Else
                _Spedizione = Inserisci(DM, _Spedizione)
            End If
            Return _Spedizione
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Spedizione As SAApplication.Oggetti.Comunicazioni.Spedizione) As SAApplication.Oggetti.Comunicazioni.Spedizione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Spedizione.IdUtenteCreazione.HasValue Then _Spedizione.IdUtenteCreazione = _Spedizione.IDUtente
                If Not _Spedizione.DataCreazione.HasValue Then _Spedizione.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Spedizione.Tentativi = 0
                _StrSql = New StringBuilder("SELECT * FROM Spedizioni Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Spedizione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Spedizione.ID = CInt(DM.ExScalarSql("select @@identity"))

                If _Spedizione.Allegati IsNot Nothing AndAlso _Spedizione.Allegati.Count > 0 Then
                    _StrSql = New StringBuilder("SELECT * FROM AllegatiSpedizioni Where 1=2")
                    DT = DM.GetDataTable(_StrSql.ToString)
                    For Each _Risorsa As Risorsa In _Spedizione.Allegati
                        DR = DT.NewRow
                        DR("IDSpedizione") = _Spedizione.ID
                        With _Risorsa
                            If .Chiave1 IsNot Nothing Then DR("Chiave1") = .Chiave1
                            If .Chiave2 IsNot Nothing Then DR("Chiave2") = .Chiave2
                            If .Chiave3 IsNot Nothing Then DR("Chiave3") = .Chiave3
                            If .Chiave4 IsNot Nothing Then DR("Chiave4") = .Chiave4
                            If .ID IsNot Nothing Then DR("IDRisorsaImmagine") = .ID
                        End With
                        DT.Rows.Add(DR)
                    Next
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                End If
            End If
            Return _Spedizione
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Spedizione As SAApplication.Oggetti.Comunicazioni.Spedizione) As Boolean
            Return False
        End Function
        Public Shared Function GetLista(ByVal IdUtenteDestinatario As Integer?) As List(Of Spedizione)
            Return GetLista(IdUtenteDestinatario, False)
        End Function
        Public Shared Function GetLista(ByVal IdUtenteDestinatario As Integer?, ByVal SoloDaLeggere As Boolean) As List(Of Spedizione)
            Dim DM As New DataManager
            Dim l As List(Of Spedizione)

            Try
                l = GetLista(DM, IdUtenteDestinatario, Nothing, SoloDaLeggere)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return l
        End Function
        Public Shared Function GetListaSpedizioniMessaggio(ByVal IDMessaggio As Integer) As List(Of Spedizione)
            Dim DM As New DataManager
            Dim l As List(Of Spedizione)

            Try
                l = GetListaSpedizioniMessaggio(DM, IDMessaggio)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return l
        End Function
        Public Shared Function GetListaSpedizioniMessaggio(ByVal DM As DataManager, ByVal IDMessaggio As Integer) As List(Of Spedizione)
            Dim SQLStr As New StringBuilder
            Dim l As New List(Of Spedizione)

            Dim s As Spedizione = Nothing

            SQLStr.Append("SELECT * ")
            SQLStr.Append(" FROM Spedizioni S with(nolock) ")
            SQLStr.Append(" WHERE ")
            SQLStr.Append(" S.IDMessaggio=" & IDMessaggio)

            Dim dt As DataTable = DM.GetDataTable(SQLStr.ToString)
            For Each DR As DataRow In dt.Rows
                s = New Spedizione(DR)
                l.Add(s)
            Next
            Return l

        End Function

        Public Shared Function GetAllegatiSpedizione(ByVal IdSpedizione As Integer) As List(Of Risorsa)
            Dim DM As New DataManager
            Dim l As New List(Of Risorsa)

            Try
                l = GetAllegatiSpedizione(DM, IdSpedizione)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return l
        End Function

        Public Shared Function GetAllegatiSpedizione(dm As DataManager, ByVal IdSpedizione As Integer) As List(Of Risorsa)

            Dim l As New List(Of Risorsa)

            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT IDRisorsaImmagine ")
            SQLStr.Append(" FROM AllegatiSpedizioni  with(nolock) ")
            SQLStr.Append(" WHERE ")
            SQLStr.Append(" IdSpedizione=" & IdSpedizione)
            Dim dt As DataTable = dm.GetDataTable(SQLStr.ToString)
            For Each DR As DataRow In dt.Rows
                Dim r As Risorsa = RisorsaController.GetOggetto(DR("IDRisorsaImmagine"))
                l.Add(r)
            Next

            Return l
        End Function

        Public Shared Function GetLista(ByVal IdUtenteDestinatario As Integer, ByVal Tipo As Spedizione.TipiInvio?, ByVal SoloDaLeggere As Boolean) As List(Of Spedizione)
            Dim DM As New DataManager
            Dim l As List(Of Spedizione)

            Try
                l = GetLista(DM, IdUtenteDestinatario, Tipo, SoloDaLeggere)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return l
        End Function
        Public Shared Function GetLista(ByVal DM As DataManager, ByVal IdUtenteDestinatario As Integer?, ByVal Tipo As Spedizione.TipiInvio?, ByVal SoloDaLeggere As Boolean) As List(Of Spedizione)
            Dim SQLStr As New StringBuilder
            Dim l As New List(Of Spedizione)

            Dim s As Spedizione = Nothing

            SQLStr.Append("SELECT S.*,M.DataInserimento as DataCreazione,M.IDTipoOggettoInviante")
            SQLStr.Append(" FROM Spedizioni S with(nolock) ")
            SQLStr.Append(" INNER JOIN Messaggi M  with(nolock) On S.IdMessaggio=M.Idmessaggio")
            SQLStr.Append(" WHERE 1=1")
            If IdUtenteDestinatario.HasValue Then SQLStr.Append(" AND S.IDUtenteDestinatario=" & IdUtenteDestinatario)
            If Tipo.HasValue Then SQLStr.Append(" AND S.IDMezzoTrasmissione=" & Tipo.Value)
            If SoloDaLeggere Then SQLStr.Append(" AND coalesce(S.Letto,0)=0")

            Dim dt As DataTable = DM.GetDataTable(SQLStr.ToString)
            For Each DR As DataRow In dt.Rows
                s = New Spedizione(DR)
                s.DataCreazione = DR("DataCreazione")
                s.IDTipoOggettoInviante = DR("IDTipoOggettoInviante")
                l.Add(s)
            Next
            Return l

        End Function
        Public Shared Function GetArticoliCityPost() As List(Of String)
            Dim DM As New DataManager
            Dim dt As New DataTable
            Dim l As New List(Of String)
            Try
                dt = DM.GetDataTable(" SELECT DISTINCT ArticoloCityPost FROM Spedizioni  with(nolock) WHERE ArticoloCityPost is not null AND ArticoloCityPost <>'' ORDER By 1")
                If dt.Rows.Count > 0 Then
                    For Each dr As DataRow In dt.Rows
                        l.Add(dr.Item("ArticoloCityPost").ToString)
                    Next
                End If
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return l
        End Function

        Public Shared Function GetVettoriCityPost() As List(Of String)
            Dim DM As New DataManager
            Dim dt As New DataTable
            Dim l As New List(Of String)
            Try
                dt = DM.GetDataTable(" SELECT DISTINCT VettoreCityPost FROM Spedizioni  with(nolock) WHERE VettoreCityPost is not null AND VettoreCityPost <>'' ORDER By 1")
                If dt.Rows.Count > 0 Then
                    For Each dr As DataRow In dt.Rows
                        l.Add(dr.Item("VettoreCityPost").ToString)
                    Next
                End If
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return l
        End Function

        Public Shared Function RicercaSpedizioni(ByVal DM As DataManager, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As EsitoRicercaSpedizioni
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Spedizione)
            Dim _Spedizione As Spedizione
            Dim Esito As New EsitoRicercaSpedizioni
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" S.*,M.DataInserimento,M.IDTipoOggettoInviante,Al.idRisorsaImmagine")
            _StrSql.Append(" FROM Spedizioni S with(nolock)")
            _StrSql.Append(" INNER JOIN Messaggi M with(nolock) On S.IdMessaggio=M.Idmessaggio")
            _StrSql.Append(" LEFT OUTER JOIN AllegatiSpedizioni Al with(nolock) On S.IdSpedizione=Al.IdSpedizione")
            _StrSql.Append(" WHERE 1=1")

            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "DataCreazioneDal".ToLower
                        _StrSql.Append(" AND CAST(FLOOR(CAST(M.DataInserimento AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataCreazioneAl".ToLower
                        _StrSql.Append(" AND CAST(FLOOR(CAST(M.DataInserimento AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & "'")
                    Case "Oggetto".ToLower
                        _StrSql.Append(" AND S.Oggetto like '%" & _HashTable(Prop).ToString & "%'")
                    Case "Destinatario".ToLower
                        _StrSql.Append(" AND")
                        _StrSql.Append(" (S.Denominazione like '%" & _HashTable(Prop).ToString & "%'")
                        _StrSql.Append("    OR S.Email like '%" & _HashTable(Prop).ToString & "%'")
                        _StrSql.Append(" )")
                    Case "TipoInvio".ToLower
                        _StrSql.Append(" AND S.IdMezzoTrasmissione=" & _HashTable(Prop).ToString & "")
                    Case "Spedito".ToLower
                        _StrSql.Append(" AND isnull(S.Spedito,0)=" & Varie.CBoolean(_HashTable(Prop)).ToBit)
                End Select
            Next
            _StrSql.Append(" ORDER BY M.DataInserimento DESC")

            Dim Dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each dr As DataRow In Dt.Rows
                _Spedizione = New Spedizione
                _Spedizione.GetOggetto(dr)
                _Spedizione.DataCreazione = dr("DataInserimento")
                _Spedizione.IDTipoOggettoInviante = dr("IDTipoOggettoInviante")
                If Not IsDBNull(dr("idRisorsaImmagine")) Then
                    Dim r As New Risorsa
                    r.ID = dr("idRisorsaImmagine")
                    _Spedizione.Allegati.Add(r)
                End If
                l.Add(_Spedizione)
            Next

            Esito.ListaSpedizioni = l
            Esito.Datatable = Dt
            Return Esito

        End Function

        Public Structure EsitoRicercaSpedizioni
            Dim ListaSpedizioni As List(Of Spedizione)
            Dim Datatable As DataTable
        End Structure
    End Class
End Namespace