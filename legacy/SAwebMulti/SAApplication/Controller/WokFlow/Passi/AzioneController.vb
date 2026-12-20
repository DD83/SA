Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports System.Text
Imports System.Reflection
Imports SAApplication.Oggetti.EntitaWorkFlow
Namespace Controller.EntitaWorkFlow.Passi
    Public Class AzioneController

#Region "Costruttori"
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDPasso As Integer?) As Passo
            Dim _Azione As New Azione
            _Azione.ID = IDPasso
            _Azione.Stampe = StampaController.GetStampePasso(IDPasso, DM)
            Return PassoController.GetOggetto(DM, _Azione)
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDPasso As Integer?) As Passo
            Dim _Azione As New Azione
            _Azione.ID = IDPasso
            _Azione.IDUtente = IDUtente
            _Azione.Stampe = StampaController.GetStampePasso(IDPasso, DM)
            Return PassoController.GetOggetto(DM, _Azione)
        End Function
#End Region

#Region "Metodi Shared"
        Public Shared Function CaricaDestinatari(ByVal _IDPasso As Integer?) As List(Of Integer?)
            Dim Dm As New DataManager
            Dim _StrSql As StringBuilder
            Dim _ListRuoliOrganizzativi As New List(Of Integer?)
            Try
                _StrSql = New StringBuilder("select * from StepRuoliOrganizzativi  with(nolock) Where IDstep=" & _IDPasso)
                Dim DT As DataTable = Dm.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    _ListRuoliOrganizzativi.Add(CInt(DR("IDRuoloOrganizzativo")))
                Next

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _ListRuoliOrganizzativi
        End Function
        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _Passo As Passo) As Passo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _Passo.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM StampeSteps  with(nolock) where IDStep=" & _Passo.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = Nothing
                For Each _Stampa As Stampa In DirectCast(_Passo, Azione).Stampe
                    Dim DRArray() As DataRow = DT.Select("IDStampa=" & _Stampa.ID)
                    If DRArray Is Nothing OrElse DRArray.Count = 0 Then
                        _Stampa.IDPasso = _Passo.ID
                        DR = DT.NewRow
                        DR = _Stampa.PutOggetto(DR)
                        DT.Rows.Add(DR)
                    Else
                        DRArray(0) = _Stampa.PutOggetto(DRArray(0))
                    End If
                Next
                For Each DR In DT.Rows
                    Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDStampa"))
                    Dim index As Integer = DirectCast(_Passo, Azione).Stampe.FindIndex(Function(_Stampa) _Stampa.ID = ValoreDaCercare)
                    If index = -1 Then
                        DR.Delete()
                    End If
                Next
                _DM.UpdateDataTable(DT, _StrSql.ToString)

                _StrSql = New StringBuilder("SELECT * FROM AutorizzazioniSezioniDocumentiStep  with(nolock) where IDStep=" & _Passo.ID)
                DT = _DM.GetDataTable(_StrSql.ToString)
                DR = Nothing
                For Each _Sezione As Sezione In DirectCast(_Passo, Azione).Sezioni
                    Dim DRArray() As DataRow = DT.Select("IDSezioneDocumento=" & _Sezione.ID)
                    If DRArray Is Nothing OrElse DRArray.Count = 0 Then
                        _Sezione.IDPasso = _Passo.ID
                        DR = DT.NewRow
                        DR = _Sezione.PutOggetto(DR)
                        DT.Rows.Add(DR)
                    Else
                        DRArray(0) = _Sezione.PutOggetto(DRArray(0))
                    End If
                Next
                For Each DR In DT.Rows
                    Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDSezioneDocumento"))
                    Dim index As Integer = DirectCast(_Passo, Azione).Sezioni.FindIndex(Function(_Sezione) _Sezione.ID = ValoreDaCercare)
                    If index = -1 Then
                        DR.Delete()
                    End If
                Next
                _DM.UpdateDataTable(DT, _StrSql.ToString)

                _StrSql = New StringBuilder("SELECT * FROM StepRuoliOrganizzativi  with(nolock) where IDStep=" & _Passo.ID)
                DT = _DM.GetDataTable(_StrSql.ToString)
                DR = Nothing
                For Each _IDRuoloOrg As Integer? In DirectCast(_Passo, Azione).StepRuoliOrganizzativi
                    Dim DRArray() As DataRow = DT.Select("IDRuoloOrganizzativo=" & _IDRuoloOrg)
                    If DRArray Is Nothing OrElse DRArray.Count = 0 Then
                        DR = DT.NewRow
                        DR("IDRuoloOrganizzativo") = _IDRuoloOrg
                        DR("IDStep") = _Passo.ID
                        DT.Rows.Add(DR)
                    End If
                Next
                For Each DR In DT.Rows
                    Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDRuoloOrganizzativo"))
                    If Not DirectCast(_Passo, Azione).StepRuoliOrganizzativi.Contains(ValoreDaCercare) Then
                        DR.Delete()
                    End If
                Next
                _DM.UpdateDataTable(DT, _StrSql.ToString)
            Else
                _Passo = Inserisci(_DM, _Passo)
            End If
            Return _Passo
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _Passo As Passo) As Boolean
            Try
                'Dim _StrSql As New StringBuilder("SELECT * FROM StampeSteps where IDStep=" & _Passo.ID)
                'Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                'For Each DR As DataRow In DT.Rows
                '    DR.Delete()
                'Next
                '_DM.UpdateDataTable(DT, _StrSql.ToString)
                '_StrSql = New StringBuilder("SELECT * FROM StampeSteps where IDStep=" & _Passo.ID)

                'DT = _DM.GetDataTable(_StrSql.ToString)
                'For Each DR As DataRow In DT.Rows
                '    DR.Delete()
                'Next
                '_DM.UpdateDataTable(DT, _StrSql.ToString)
               
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _Passo As Passo) As Passo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder("SELECT * FROM StampeSteps where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = Nothing
            For Each _Stampa As Stampa In DirectCast(_Passo, Azione).Stampe
                _Stampa.IDPasso = _Passo.ID
                DR = DT.NewRow
                DR = _Stampa.PutOggetto(DR)
                DT.Rows.Add(DR)
            Next
            _DM.UpdateDataTable(DT, _StrSql.ToString)

            _StrSql = New StringBuilder("SELECT * FROM AutorizzazioniSezioniDocumentiStep where 1=2")
            DT = _DM.GetDataTable(_StrSql.ToString)
            DR = Nothing
            For Each _Sezione As Sezione In DirectCast(_Passo, Azione).Sezioni
                _Sezione.IDPasso = _Passo.ID
                DR = DT.NewRow
                DR = _Sezione.PutOggetto(DR)
                DT.Rows.Add(DR)
            Next
            _DM.UpdateDataTable(DT, _StrSql.ToString)

            _StrSql = New StringBuilder("SELECT * FROM StepRuoliOrganizzativi where 1=2")
            DT = _DM.GetDataTable(_StrSql.ToString)
            DR = Nothing
            For Each _IDRuoloOrg As Integer? In DirectCast(_Passo, Azione).StepRuoliOrganizzativi
                DR = DT.NewRow
                DR("IDRuoloOrganizzativo") = _IDRuoloOrg
                DR("IDStep") = _Passo.ID
                DT.Rows.Add(DR)
            Next
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            Return _Passo
        End Function
#End Region
    End Class
End Namespace
