Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports System.Text

Namespace Controller.Supporto
    Public Class FunzioneController

#Region "Enumeratori"
        Public Enum Azioni
            Inserisci
            Aggiorna
            Elimina
        End Enum
#End Region

#Region "Costruttori"
        Public Shared Function getOggetto( ByVal CodFunzione As String, ByVal IDUtente As Integer?, ByVal IDcommittente As Integer?) As Funzione
            Dim _Funzione As New Funzione
            Dim Dm As New DataManager
            Try
                _Funzione = getOggetto(Dm, CodFunzione, IDUtente, IDcommittente)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Funzione
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal CodFunzione As String, ByVal IDUtente As Integer?, ByVal IDcommittente As Integer?) As Funzione
            Dim _Funzione As New Funzione
            _Funzione.IDUtente = IDUtente
            _Funzione.Codice = CodFunzione
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" SELECT F.*,Visualizza,Modifica,Inserisci,Elimina")
            _StrSql.Append(" FROM")
            _StrSql.Append(" Funzioni F")
            _StrSql.Append(" INNER JOIN (SELECT F.IDFunzione,Cast(Max(Cast(Visualizza AS Int)) AS Bit) Visualizza,")
            _StrSql.Append(" CAST(Max(CAST(Modifica AS Int)) AS Bit) Modifica,CAST(Max(CAST(Inserisci AS INT)) AS Bit) Inserisci,CAST(Max(CAST(Elimina AS INT)) AS Bit) Elimina FROM ")
            _StrSql.Append(" Funzioni F")
            _StrSql.Append(" INNER JOIN RuoliFunzioni RF ON RF.IDFunzione=F.IDFunzione")
            _StrSql.Append(" INNER JOIN UtentiCommittenti UC ON UC.IDRuolo=RF.IDRuolo")
            _StrSql.Append(" WHERE")
            _StrSql.Append(" UC.IDUtente=" & IDUtente.ToString)
            _StrSql.Append(" and UC.IDCommittente=" & IDcommittente.ToString)
            _StrSql.Append(" group by f.IDFunzione) SIC ON SIC.IDFunzione=F.IDFunzione")
            _StrSql.Append(" where Visualizza=1 AND")
            _StrSql.Append(" F.CodFunzione = '" & CodFunzione.ToString & "'")
            _StrSql.Append(" and f.DataCancellazione is null ")
            _Funzione = GetFunzione(DM, _Funzione, _StrSql)
            Return _Funzione
        End Function
        Public Shared Function getListaFunzioni(ByVal _CodFunzione As String, ByVal _NomeFunzione As String, ByVal _IDFunzionePadre As String, ByVal _cancellato As Boolean) As List(Of Funzione)
            Dim _Funzioni As New List(Of Funzione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select * ")
            _StrSql.Append(" FROM")
            _StrSql.Append(" Funzioni ")
            _StrSql.Append(" where 1=1 ")
            If Not String.IsNullOrEmpty(_CodFunzione) Then _StrSql.Append(" and CodFunzione like '%" & _CodFunzione.ToString & "%'")
            If Not String.IsNullOrEmpty(_NomeFunzione) Then _StrSql.Append(" and Funzione like '%" & _NomeFunzione.ToString & "%'")
            If Not String.IsNullOrEmpty(_IDFunzionePadre) Then _StrSql.Append(" and IDFunzionePadre = " & CInt(_IDFunzionePadre.ToString))
            If _cancellato = "false" Then
                _StrSql.Append(" and DataCancellazione is null ")
            Else
                _StrSql.Append(" and DataCancellazione is not null ")
            End If
            Dim dm As New DataManager
            Dim dt As DataTable
            Try
                dt = dm.GetDataTable(_StrSql.ToString)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Dim _Funzione As Funzione
            For Each dr As DataRow In dt.Rows
                _Funzione = New Funzione
                _Funzione.GetOggetto(dr)
                _Funzioni.Add(_Funzione)
            Next
            Return _Funzioni
        End Function
        Public Shared Function getOggetto(ByVal CodFunzione As String) As Funzione
            Dim _Funzione As New Funzione
            _Funzione.Codice = CodFunzione
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" SELECT F.*")
            _StrSql.Append(" FROM")
            _StrSql.Append(" Funzioni F")
            _StrSql.Append(" WHERE")
            _StrSql.Append(" F.CodFunzione = '" & CodFunzione.ToString & "'")
            _StrSql.Append(" and f.DataCancellazione is null ")
            Dim dm As New DataManager
            Try
                _Funzione = GetFunzione(dm, _Funzione, _StrSql)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Return _Funzione
        End Function
        Public Shared Function getOggetto(ByVal _idfunzione As Integer) As Funzione
            Dim _Funzione As New Funzione
            _Funzione.ID = _idfunzione
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" SELECT F.*")
            _StrSql.Append(" FROM")
            _StrSql.Append(" Funzioni F")
            _StrSql.Append(" WHERE")
            _StrSql.Append(" F.idfunzione = '" & _idfunzione & "'")
            _StrSql.Append(" and f.DataCancellazione is null ")
            Dim dm As New DataManager
            Try
                _Funzione = GetFunzione(dm, _Funzione, _StrSql)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Return _Funzione
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDFunzione As Integer?, ByVal IDUtente As Integer?, ByVal IDcommittente As Integer?) As Funzione
            Dim _Funzione As Funzione = Nothing
            _Funzione = New Funzione
            _Funzione.ID = IDFunzione
            _Funzione.IDUtente = IDUtente
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" SELECT F.*,Visualizza,Modifica,Inserisci,Elimina")
            _StrSql.Append(" FROM")
            _StrSql.Append(" Funzioni F")
            _StrSql.Append(" INNER JOIN (SELECT F.IDFunzione,Cast(Max(Cast(Visualizza AS Int)) AS Bit) Visualizza,")
            _StrSql.Append(" Cast(Max(CAST(Modifica AS Int)) AS Bit) Modifica,Cast(Max(CAST(Inserisci AS INT)) AS Bit) Inserisci,Cast(Max(CAST(Elimina AS INT)) AS Bit) Elimina FROM ")
            _StrSql.Append(" Funzioni F")
            _StrSql.Append(" INNER JOIN RuoliFunzioni RF ON RF.IDFunzione=F.IDFunzione")
            _StrSql.Append(" INNER JOIN UtentiCommittenti UC ON UC.IDRuolo=RF.IDRuolo")
            _StrSql.Append(" WHERE")
            _StrSql.Append(" UC.IDUtente=" & _Funzione.IDUtente.ToString)
            _StrSql.Append(" and UC.IDCommittente=" & IDcommittente.ToString)
            _StrSql.Append(" group by f.IDFunzione) SIC ON SIC.IDFunzione=F.IDFunzione")
            _StrSql.Append(" where Visualizza=1 AND")
            _StrSql.Append(" F.IDFunzione = '" & _Funzione.ID.ToString & "'")
            _StrSql.Append(" and f.DataCancellazione is null ")
            _Funzione = GetFunzione(DM, _Funzione, _StrSql)
            Return _Funzione
        End Function
        Private Shared Function GetFunzione(ByVal _DM As DataManager, ByVal _Funzione As Funzione, ByVal _StrSql As StringBuilder) As Funzione
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                Dim DR As DataRow = DT.Rows(0)
                _Funzione.GetOggetto(DR)
                _Funzione.Sicurezza = CaricaSicurezza(DR)
            Else
                Throw New GretaEasyEccezione("Funzione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Funzione
        End Function
#End Region
#Region "Metodi Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Funzione As Funzione) As Funzione
            Dim _StrSql As StringBuilder
            If _Funzione.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM Funzioni where IDFunzione=" & _Funzione.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Funzione.PutOggetto(DR)
                        '                        DT.Rows.Add(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Funzione = FunzioneController.Inserisci(DM, _Funzione)
            End If
            Return _Funzione
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Funzione As Funzione) As Boolean
            _Funzione.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Funzione.FunzioniFiglie = FunzioneController.CaricaFunzioniFiglie(_Funzione.ID)
            _Funzione = FunzioneController.Aggiorna(DM, _Funzione)
            FunzioneController.AggiornaFunzioni(DM, _Funzione, Azioni.Elimina)
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Funzione As Funzione) As Funzione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM Funzioni where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Funzione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Funzione.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Funzione
        End Function
#End Region
#Region "RuoliFunzioni"
        Public Shared Function AggiornaRuoliFunzione(ByVal DM As DataManager, ByVal _IDRuolo As Integer, ByVal _ListaFunzioni As List(Of Funzione)) As List(Of Funzione)
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder("SELECT * FROM RuoliFunzioni where IDRuolo=" & _IDRuolo)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each _Funzione As Funzione In _ListaFunzioni
                Dim dr As DataRow
                If _Funzione.ID.HasValue Then
                    Dim _dr As DataRow() = DT.Select("idfunzione = " & _Funzione.ID)
                    If _dr.Length > 0 Then
                        dr = _dr(0)
                        _Funzione.PutOggetto(dr)
                    Else
                        dr = DT.NewRow
                        dr("IDRuolo") = _IDRuolo
                        _Funzione.PutOggetto(dr)
                        DT.Rows.Add(dr)
                    End If
                End If
            Next
            DM.UpdateDataTable(DT, _StrSql.ToString)
            Return _ListaFunzioni
        End Function
#End Region
#Region "Metodi Oggetto"
        Public Shared Function AggiornaFunzioni(ByVal DM As DataManager, ByVal _Funzione As Funzione, ByVal _Azione As Azioni) As Integer
            For Each _FunzioneFiglia As Funzione In _Funzione.FunzioniFiglie
                If _Azione = Azioni.Elimina Then
                    FunzioneController.Elimina(DM, _FunzioneFiglia)
                Else
                    FunzioneController.Aggiorna(DM, _FunzioneFiglia)
                End If
            Next
            Return _Funzione.FunzioniFiglie.Count
        End Function

        Public Shared Sub CancellaFunzioni(ByVal _funzioni As List(Of Funzione), ByVal dm As DataManager)
            If _funzioni.Count > 0 Then
                For Each _funzione As Funzione In _funzioni
                    Dim _funzionifiglie As List(Of Funzione) = CaricaFunzioniFiglie(_funzione.ID)
                    If _funzionifiglie.Count > 0 Then
                        CancellaFunzioni(_funzionifiglie, dm)
                    End If
                    _funzione.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    Try
                        dm.BeginTrans()
                        Aggiorna(dm, _funzione)
                        dm.CommitTrans()
                    Catch ex As Exception
                        dm.RollbackTrans()
                    Finally
                    End Try
                Next
            End If
        End Sub


        'Public Shared Sub CancellaFunzioni(ByVal dt As DataTable, ByVal dm As DataManager)
        '    Dim SQLStr As StringBuilder
        '    If dt.Rows.Count > 0 Then
        '        For Each dr As DataRow In dt.Rows
        '            SQLStr = New StringBuilder
        '            SQLStr.Append(" select idfunzione, idfunzionepadre FROM ")
        '            SQLStr.Append(" Funzioni ")
        '            SQLStr.Append(" WHERE idfunzionepadre= " & dr("idfunzione").ToString)
        '            SQLStr.Append(" and DataCancellazione is null ")
        '            dm = New DataManager
        '            Dim _dt As New DataTable
        '            Try
        '                _dt = dm.GetDataTable(SQLStr.ToString)
        '            Catch ex As Exception
        '                Throw ex
        '            End Try
        '            If _dt.Rows.Count > 0 Then
        '                CancellaFunzioni(_dt, dm)
        '            End If
        '            SQLStr = New StringBuilder
        '            SQLStr.Append(" update Funzioni")
        '            SQLStr.Append(" set DataCancellazione = '" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))) & "'")
        '            SQLStr.Append(" WHERE 1=1 ")
        '            SQLStr.Append(" AND IDFunzione = " & dr("idfunzione").ToString)
        '            Try
        '                dm.ExSql(SQLStr.ToString)
        '            Catch ex As Exception
        '                Throw ex
        '            End Try
        '        Next
        '    End If
        'End Sub

#End Region
#Region "Metodi Shared"
        Public Shared Function CaricaFunzioniFiglie(ByVal IDFunzione As Integer?) As List(Of Funzione)
            Dim DM As New DataManager
            Dim _Funzioni As New List(Of Funzione)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder("SELECT * FROM Funzioni Where IdFunzionePadre=" & IDFunzione.ToString)
                _StrSql.Append(" and DataCancellazione is null ")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Funzione As New Funzione()
                    _Funzione.GetOggetto(DR)
                    _Funzione.FunzioniFiglie = FunzioneController.CaricaFunzioniFiglie(_Funzione.ID)
                    _Funzioni.Add(_Funzione)
                Next
            Catch
            Finally
                DM.Dispose()
            End Try
            Return _Funzioni
        End Function
        Public Shared Function CaricaFunzioniFiglieAutorizzate(ByVal IDFunzione As Integer?, ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As List(Of Funzione)
            Dim DM As New DataManager
            Dim _Funzioni As New List(Of Funzione)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT F.*,Visualizza,Modifica,Inserisci,Elimina")
                _StrSql.Append(" FROM")
                _StrSql.Append(" Funzioni F")
                _StrSql.Append(" INNER JOIN (SELECT F.IDFunzione,CAST(Max(Cast(Visualizza AS Int)) AS Bit) Visualizza,")
                _StrSql.Append(" CAST(Max(CAST(Modifica AS Int)) AS Bit) Modifica,CAST(Max(CAST(Inserisci AS INT)) AS Bit) Inserisci,CAST(Max(CAST(Elimina AS INT)) AS Bit) Elimina FROM ")
                _StrSql.Append(" Funzioni F")
                _StrSql.Append(" INNER JOIN RuoliFunzioni RF ON RF.IDFunzione=F.IDFunzione")
                _StrSql.Append(" INNER JOIN UtentiCommittenti UC ON UC.IDRuolo=RF.IDRuolo")
                _StrSql.Append(" WHERE")
                _StrSql.Append(" UC.IDUtente=" & IDUtente.ToString)
                _StrSql.Append(" and UC.IDCommittente=" & IDCommittente.ToString)
                _StrSql.Append(" group by f.IDFunzione) SIC ON SIC.IDFunzione=F.IDFunzione")
                _StrSql.Append(" where Visualizza=1 AND")
                _StrSql.Append(" F.IdFunzionePadre=" & IDFunzione.ToString)
                _StrSql.Append(" and f.DataCancellazione is null ")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Funzione As New Funzione()
                    _Funzione.GetOggetto(DR)
                    _Funzione.Sicurezza = FunzioneController.CaricaSicurezza(DR)
                    _Funzione.FunzioniFiglie = FunzioneController.CaricaFunzioniFiglie(_Funzione.ID)
                    _Funzioni.Add(_Funzione)
                Next
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _Funzioni
        End Function
        Private Shared Function CaricaSicurezza(ByVal DR As DataRow) As Sicurezza
            Dim _Sicurezza As New Sicurezza
            _Sicurezza.GetOggetto(DR)
            Return _Sicurezza
        End Function
#End Region
    End Class
End Namespace
