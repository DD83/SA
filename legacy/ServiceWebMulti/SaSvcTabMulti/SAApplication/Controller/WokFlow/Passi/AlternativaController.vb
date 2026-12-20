Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Utility
Imports System.Text
Imports System.Reflection
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.EntitaWorkFlow
Namespace Controller.EntitaWorkFlow.Passi
    Public Class AlternativaController
#Region "Costruttori"
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDPasso As Integer?) As Alternativa
            Dim _Alternativa As New Alternativa
            _Alternativa.ID = IDPasso
            _Alternativa = PassoController.GetOggetto(DM, _Alternativa)
            _Alternativa = CaricaCondizioni(DM, _Alternativa)
            Return _Alternativa
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDPasso As Integer?) As Alternativa
            Dim _Alternativa As New Alternativa
            _Alternativa.ID = IDPasso
            _Alternativa.IDUtente = IDUtente
            _Alternativa = PassoController.GetOggetto(DM, _Alternativa)
            _Alternativa = CaricaCondizioni(DM, _Alternativa)
            Return _Alternativa
        End Function
#End Region

#Region "Metodi Shared"
        Public Shared Function VerificaCondizioni(ByVal _Passo As Alternativa, ByVal _Documento As Documento, ByVal _WorkFlow As WorkFlow) As Boolean
            Dim Dm As New DataManager
            Dim result As Boolean = False
            Try
                _Passo = CaricaCondizioni(Dm, _Passo)
                If _Passo.Condizioni.Count > 0 Then
                    Dim OperatoreLogico As Integer = _Passo.Condizioni(0).OperatoreLogico
                    result = (OperatoreLogico = CondizioneAlternativa.OperatoriLogici.AND)
                    For Each _Condizione As CondizioneAlternativa In _Passo.Condizioni
                        If OperatoreLogico = CondizioneAlternativa.OperatoriLogici.AND Then
                            Select Case True
                                Case _Condizione.IDStepEseguito.HasValue Or _Condizione.IDStepEseguitaDa.HasValue
                                    result = result And VerificaCondizione(_Condizione, _WorkFlow)
                                Case Not _Condizione.IDStepEseguito.HasValue And Not _Condizione.IDStepEseguitaDa.HasValue
                                    result = result And VerificaCondizione(_Condizione, _Documento)
                            End Select
                        Else
                            Select Case True
                                Case _Condizione.IDStepEseguito.HasValue Or _Condizione.IDStepEseguitaDa.HasValue
                                    result = result Or VerificaCondizione(_Condizione, _WorkFlow)
                                Case Not _Condizione.IDStepEseguito.HasValue And Not _Condizione.IDStepEseguitaDa.HasValue
                                    result = result Or VerificaCondizione(_Condizione, _Documento)
                            End Select
                        End If
                    Next
                End If
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return result
        End Function
        Private Shared Function VerificaCondizione(ByVal _Condizione As CondizioneAlternativa, ByVal _Documento As Documento) As Boolean
            Dim result As Boolean = False
            Select Case _Condizione.CondizioneCampo
                Case CondizioneAlternativa.CondizioniCampo.Contiene
                    result = GenericLogicalConditional.Contiene(_Documento, _Condizione.Proprieta, _Condizione.Valore)
                Case CondizioneAlternativa.CondizioniCampo.Diverso
                    result = Not GenericLogicalConditional.Uguaglianza(_Documento, _Condizione.Proprieta, _Condizione.Valore)
                Case CondizioneAlternativa.CondizioniCampo.Maggiore
                    result = GenericLogicalConditional.MaggioreUguale(_Documento, _Condizione.Proprieta, _Condizione.Valore, False)
                Case CondizioneAlternativa.CondizioniCampo.MaggioreUguale
                    result = GenericLogicalConditional.MaggioreUguale(_Documento, _Condizione.Proprieta, _Condizione.Valore, True)
                Case CondizioneAlternativa.CondizioniCampo.Minore
                    result = GenericLogicalConditional.MinoreUguale(_Documento, _Condizione.Proprieta, _Condizione.Valore, False)
                Case CondizioneAlternativa.CondizioniCampo.MinoreUguale
                    result = GenericLogicalConditional.MinoreUguale(_Documento, _Condizione.Proprieta, _Condizione.Valore, True)
                Case CondizioneAlternativa.CondizioniCampo.NonNullo
                    result = Not GenericLogicalConditional.Nullo(_Documento, _Condizione.Proprieta)
                Case CondizioneAlternativa.CondizioniCampo.Nullo
                    result = GenericLogicalConditional.Nullo(_Documento, _Condizione.Proprieta)
                Case CondizioneAlternativa.CondizioniCampo.Uguale
                    result = GenericLogicalConditional.Uguaglianza(_Documento, _Condizione.Proprieta, _Condizione.Valore)
                Case CondizioneAlternativa.CondizioniCampo.ListaContiene
                    result = GenericLogicalConditional.ListaContiene(_Documento, _Condizione.Proprieta, CInt(_Condizione.Valore))
                Case CondizioneAlternativa.CondizioniCampo.ListaNonContiene
                    result = Not GenericLogicalConditional.ListaContiene(_Documento, _Condizione.Proprieta, CInt(_Condizione.Valore))
            End Select

            Return result
        End Function
        Private Shared Function VerificaCondizione(ByVal _Condizione As CondizioneAlternativa, ByVal _WorkFlow As WorkFlow) As Boolean
            Dim result As Boolean = False
            If _Condizione.IDStepEseguito.HasValue Then
                Dim _Traccia As Traccia = _WorkFlow.Tracce.GetTraccia(_Condizione.IDStepEseguito)
                If (_Traccia IsNot Nothing AndAlso _Traccia.Stato = Traccia.StatiTraccia.Eseguita And _Condizione.StepEseguito) Or ((_Traccia Is Nothing OrElse _Traccia.Stato <> Traccia.StatiTraccia.Eseguita) And Not _Condizione.StepEseguito) Then
                    result = True
                End If
            Else
                Dim _Traccia As Traccia = _WorkFlow.Tracce.GetTraccia(_Condizione.IDStepEseguitaDa)
                If _Traccia.IDUtente.HasValue Then
                    Dim _Utente As Utente = UtenteController.getOggetto(_Traccia.IDUtente, _WorkFlow.TipoWorkFlow.IDCommittente)
                    Dim index As Integer = _Utente.Ruoli.FindLastIndex(Function(Ruo) Ruo.ID = _Condizione.IDRuoloStepEseguitaDa)
                    If index > -1 Then
                        result = True
                    End If
                End If
            End If
            Return result
        End Function
        Public Shared Function CaricaCondizioni(ByVal DM As DataManager, ByVal _Passo As Alternativa) As Alternativa
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder("select * from CondizioniAlternative Where IDstep=" & _Passo.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _CondizioneAlternativa As New CondizioneAlternativa
                    _CondizioneAlternativa.GetOggetto(DR)
                    _Passo.Condizioni.Add(_CondizioneAlternativa)
                Next
            Catch ex As Exception
                Throw ex
            End Try
            Return _Passo
        End Function
        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _Passo As Passo) As Passo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _Passo.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM CondizioniAlternative where IDStep=" & _Passo.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = Nothing
                For Each _Condizione As CondizioneAlternativa In DirectCast(_Passo, Alternativa).Condizioni
                    If _Condizione.ID.HasValue Then
                        Dim DRArray() As DataRow = DT.Select("IDCondizioniAlternativa=" & _Condizione.ID)
                        _Condizione.PutOggetto(DRArray(0))
                    Else
                        _Condizione.IDStep = _Passo.ID
                        DR = DT.NewRow
                        DR = _Condizione.PutOggetto(DR)
                        DT.Rows.Add(DR)
                    End If
                Next
                For Each DR In DT.Rows
                    If DR("IDCondizioniAlternativa") IsNot DBNull.Value Then
                        Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDCondizioniAlternativa"))
                        Dim index As Integer = DirectCast(_Passo, Alternativa).Condizioni.FindIndex(Function(_Condizione) _Condizione.ID.HasValue AndAlso _Condizione.ID = ValoreDaCercare)
                        If index = -1 Then
                            DR.Delete()
                        End If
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

            Dim _StrSql As New StringBuilder("SELECT * FROM CondizioniAlternative where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = Nothing
            For Each _Condizione As CondizioneAlternativa In DirectCast(_Passo, Alternativa).Condizioni
                _Condizione.IDStep = _Passo.ID
                DR = DT.NewRow
                DR = _Condizione.PutOggetto(DR)
                DT.Rows.Add(DR)
            Next
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            Return _Passo
        End Function
#End Region
    End Class
End Namespace
