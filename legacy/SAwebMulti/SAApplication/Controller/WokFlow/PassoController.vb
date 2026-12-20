Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports System.Text
Imports System.Reflection
Imports System.Configuration

Namespace Controller.EntitaWorkFlow
    Public Class PassoController
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDPasso As Integer?) As Passo
            Dim _Passo As New Passo
            Dim DM As New DataManager
            Try
                _Passo.ID = IDPasso
                _Passo.IDUtente = IDUtente
                _Passo = GetOggetto(DM, _Passo)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return _Passo
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDPasso As Integer?) As Passo
            Dim _Passo As New Passo
            _Passo.ID = IDPasso
            _Passo.IDUtente = IDUtente
            Return GetOggetto(DM, _Passo)
        End Function

        Public Shared Function GetOggetto(ByVal IDPasso As Integer?) As Passo
            Dim _Passo As New Passo
            Dim DM As New DataManager
            Try
                _Passo.ID = IDPasso
                _Passo = GetOggetto(DM, _Passo)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return _Passo
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDPasso As Integer?) As Passo
            Dim _Passo As New Passo
            _Passo.ID = IDPasso
            Return GetOggetto(DM, _Passo)
        End Function
        Public Shared Function GetOggetto(ByVal _Passo As Passo) As Passo
            Return GetOggetto(New DataManager, _Passo)
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal _Passo As Passo) As Passo
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager nullo", GretaEasyEccezione.TipiErrore.NULL)

            Dim _StrSql As New StringBuilder("Select * from Step S  with(nolock) ")
            _StrSql.Append(" INNER JOIN TipiStep TS  with(nolock) on S.IDTipoStep=TS.IDTipoStep")
            _StrSql.Append(" LEFT OUTER JOIN ModelliMessaggi MM  with(nolock) ON S.IDStep=MM.IDStep ")
            _StrSql.Append(" where S.IDStep = " & _Passo.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _Passo = InstancePasso(DT.Rows(0)("TipoStep").ToString)
                _Passo.GetOggetto(DT.Rows(0))
                Select Case _Passo.IdTipoStep
                    Case Passo.TipiPasso.Alternativa
                        _Passo = AlternativaController.CaricaCondizioni(DM, _Passo)
                    Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                End Select

                If _Passo.Documento.ID.HasValue Then _Passo.Documento = ModelloDocumentoController.getOggetto(_Passo.Documento.ID, _Passo.IDUtente, _Passo.ID, DM)
            Else
                Throw New GretaEasyEccezione("Passo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Passo
        End Function
        Public Shared Function InstancePasso(ByVal IDTipoPasso As Integer) As Passo
            Dim DM As New DataManager
            Dim _Passo As Passo = Nothing
            Try
                Dim _StrSql As New StringBuilder("Select * from TipiStep  with(nolock) where IDTipoStep = " & IDTipoPasso)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count = 0 Then
                    Throw New GretaEasyEccezione("Tipo Passo non trovato", GretaEasyEccezione.TipiErrore.GENERIC)
                Else
                    Dim DR As DataRow = DT.Rows(0)
                    Dim _NomeTipoStep As String = DR("TipoStep").ToString
                    _Passo = InstancePasso(_NomeTipoStep)
                End If
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Passo
        End Function

        Public Shared Function InstancePasso(ByVal TipoStep As String) As Passo

            Dim _Passo As Passo = Nothing
            Try
                Dim _NomeTipoStep As String = TipoStep
                _NomeTipoStep = _NomeTipoStep.Replace(" "c, "")
                Dim _TipoPasso As Type = Type.GetType("SAApplication.Oggetti.EntitaWorkFlow.Passi." & _NomeTipoStep)
                If _TipoPasso Is Nothing Then _TipoPasso = Type.GetType("SAApplication.Oggetti.EntitaWorkFlow.Passo")
                _Passo = DirectCast(Activator.CreateInstance(_TipoPasso), Passo)

            Catch ex As Exception
                Throw ex
            End Try
            Return _Passo
        End Function


#Region "Shared"

        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _Passo As Passo) As Passo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _Passo.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM Step  with(nolock) where IDStep=" & _Passo.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Passo.PutOggetto(DR)
                    _DM.UpdateDataTable(DT, _StrSql.ToString)
                    If _Passo.SalvataggioTotale Then
                        Select Case _Passo.IdTipoStep

                            Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                                AzioneController.Aggiorna(_DM, _Passo)
                            Case Passo.TipiPasso.Alternativa
                                AlternativaController.Aggiorna(_DM, _Passo)
                            Case Passo.TipiPasso.SottoProcesso
                        End Select
                    End If
                End If
            Else
                _Passo = Inserisci(_DM, _Passo)
            End If
            Return _Passo
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _Passo As Passo) As Boolean
            Try
                _Passo.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Aggiorna(_DM, _Passo)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _Passo As Passo) As Passo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder("SELECT * FROM Step where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _Passo.PutOggetto(DR)
            DT.Rows.Add(DR)
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            _Passo.ID = CInt(_DM.ExScalarSql("select @@identity"))
            If (_Passo.IdTipoStep = Passo.TipiPasso.Azione Or _Passo.IdTipoStep = Passo.TipiPasso.Conferma) _
            AndAlso DirectCast(_Passo, Azione).Stampe.Count > 0 Then
                _StrSql = New StringBuilder("SELECT * FROM StampeSteps where 1=2")
                DT = _DM.GetDataTable(_StrSql.ToString)
                For Each _Stampa As Stampa In DirectCast(_Passo, Azione).Stampe
                    _Stampa.IDPasso = _Passo.ID
                    DR = DT.NewRow
                    DR = _Stampa.PutOggetto(DR)
                    DT.Rows.Add(DR)
                Next
                DT = _DM.GetDataTable(_StrSql.ToString)
            End If


            Return _Passo
        End Function
        Public Shared Function AggiornaCollegamenti(ByVal DM As DataManager, ByVal _IDWorkFlow As Integer, ByVal ListaPassi As List(Of Passo)) As List(Of Passo)
            Dim _StrSql As New StringBuilder("select CS.*  from CollegamentiStep CS with(nolock) ")
            _StrSql.Append(" where CS.IDWorkFlow=" & _IDWorkFlow)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim IdStepDa As Integer = CInt(DR("IDStepDa"))
                Dim IdStepA As Integer = CInt(DR("IDStepA"))
                Dim index As Integer = ListaPassi.FindIndex(Function(P) P.ID = IdStepDa)
                Dim indexFiglio As Integer = ListaPassi.FindIndex(Function(P) P.ID = IdStepA)
                If index = -1 Then
                    DR.Delete()
                Else
                    If ListaPassi(index).PassiFigli.ContainsKey(CInt(DR("IDStepA"))) Then
                        DR("LatoInizio") = ListaPassi(index).PassiFigli(CInt(DR("IDStepA")))
                        DR("LatoFine") = ListaPassi(indexFiglio).PassiPadri(CInt(DR("IDStepDa")))
                    Else
                        DR.Delete()
                    End If
                End If

            Next
            For Each _Passo As Passo In ListaPassi
                For Each _IDPassoFiglio As Integer In _Passo.PassiFigli.Keys
                    Dim DRArr() As DataRow = DT.Select(" IDStePDa=" & _Passo.ID & " AND IDStepA=" & _IDPassoFiglio)
                    If DRArr.Length = 0 Then
                        Dim pIdPassoFiglio As Integer = _IDPassoFiglio
                        Dim _PassoFiglio As Passo = ListaPassi.Find(Function(P) P.ID = pIdPassoFiglio)
                        Dim DR As DataRow = DT.NewRow
                        DR("IDStePDa") = _Passo.ID
                        DR("IDStepA") = _IDPassoFiglio
                        DR("LatoInizio") = _Passo.PassiFigli(_IDPassoFiglio)
                        DR("LatoFine") = _PassoFiglio.PassiPadri(_Passo.ID)
                        DR("IDWorkflow") = _IDWorkFlow
                        DT.Rows.Add(DR)
                    End If
                Next
            Next
            DM.UpdateDataTable(DT, _StrSql.ToString)
            Return ListaPassi
        End Function

        Public Shared Function CaricaPassi(ByVal IDWorkFlow As Integer?) As CollezionePassi(Of Passo)
            Dim DM As New DataManager
            Dim _Passi As New CollezionePassi(Of Passo)
            Try
                _Passi = CaricaPassi(DM, IDWorkFlow)

            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _Passi
        End Function



        Public Shared Function CaricaPassi(ByVal Dm As DataManager, ByVal IDWorkFlow As Integer?) As CollezionePassi(Of Passo)
            If IsNothing(Dm) Then Throw New GretaEasyEccezione("DataManager nullo", GretaEasyEccezione.TipiErrore.NULL)
            Dim _Passi As New CollezionePassi(Of Passo)
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder("select TS.TipoStep,S.IDTipoStep, IDStep")
            _StrSql.Append(" from Step S with(nolock) ")
            _StrSql.Append(" INNER JOIN TipiStep TS  with(nolock) on S.IDTipoStep=TS.IDTipoStep")
            _StrSql.Append(" where IDWorkFlow=" & IDWorkFlow.ToString)
            _StrSql.Append(" AND DataCancellazione is null")
            Dim DT As DataTable = Dm.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _ID As Integer = CInt(DR("IDStep"))
                Dim _TipoStep As String = DR("TipoStep").ToString
                _TipoStep = _TipoStep.Replace(" "c, "")
                Dim _TipoPassoCtr As Type = Type.GetType("SAApplication.Controller.EntitaWorkFlow.Passi." & _TipoStep & "Controller")
                If _TipoPassoCtr Is Nothing Then _TipoPassoCtr = Type.GetType("SAApplication.Controller.EntitaWorkFlow.PassoController")
                Dim mi As MethodInfo = _TipoPassoCtr.GetMethod("GetOggetto", New Type() {Dm.GetType(), _ID.GetType()})
                Dim _Passo As Passo = DirectCast(mi.Invoke(Nothing, New Object() {Dm, _ID}), Passo)
                _Passi.Add(_Passo)
            Next
            _StrSql = New StringBuilder("select *  from CollegamentiStep  with(nolock) where IDWorkFlow=" & IDWorkFlow.ToString)
            DT = Dm.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                _Passi.AddRelations(CInt(DR("IDStepDa")), CInt(DR("IDStepA")), DR("LatoInizio"), DR("LatoFine"))
            Next
            Return _Passi
        End Function

        Public Shared Function CaricaPassi(ByVal IDUtente As Integer?, ByVal IDWorkFlow As Integer?) As CollezionePassi(Of Passo)
            Dim DM As New DataManager
            Dim _Passi As New CollezionePassi(Of Passo)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder("select TS.TipoStep,S.IDTipoStep, IDStep")
                _StrSql.Append(" from Step S with(nolock) ")
                _StrSql.Append(" INNER JOIN TipiStep TS  with(nolock) on S.IDTipoStep=TS.IDTipoStep")
                _StrSql.Append(" where IDWorkFlow=" & IDWorkFlow.ToString)
                _StrSql.Append(" AND DataCancellazione is null")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _ID As Integer = CInt(DR("IDStep"))
                    Dim _TipoStep As String = DR("TipoStep").ToString
                    _TipoStep = _TipoStep.Replace(" "c, "")
                    Dim _TipoPassoCtr As Type = Type.GetType("SAApplication.Controller.EntitaWorkFlow.Passi." & _TipoStep & "Controller")
                    If _TipoPassoCtr Is Nothing Then _TipoPassoCtr = Type.GetType("SAApplication.Controller.EntitaWorkFlow.PassoController")
                    Dim mi As MethodInfo = _TipoPassoCtr.GetMethod("GetOggetto", New Type() {DM.GetType(), IDUtente.GetType, _ID.GetType()})
                    Dim _Passo As Passo = DirectCast(mi.Invoke(Nothing, New Object() {DM, IDUtente, _ID}), Passo)
                    _Passi.Add(_Passo)
                Next
                _StrSql = New StringBuilder("select *  from CollegamentiStep  with(nolock) where IDWorkFlow=" & IDWorkFlow.ToString)
                DT = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    _Passi.AddRelations(CInt(DR("IDStepDa")), CInt(DR("IDStepA")), DR("LatoInizio"), DR("LatoFine"))
                Next

            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _Passi
        End Function

        Public Shared Function ListaPassiPadri(ByVal _IDPasso As Integer?) As List(Of Passo)
            Dim DM As New DataManager
            Dim _Passi As New List(Of Passo)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder("")
                _StrSql.Append(" WITH EmpPassi(id,IDStep,  IDPassoPadre, Massimo) AS ")
                _StrSql.Append(" (  ")
                _StrSql.Append(" select 1,S.IDStep,CS.IDStepDa as IDPassoPadre ,(select count(*) from CollegamentiStep CS inner join Step s on CS.IDStepDA=s.idstep where s.idworkflow=12)")
                _StrSql.Append(" from Step S  with(nolock) ")
                _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON S.IDStep=CS.IDStepA ")
                _StrSql.Append(" where S.IDStep=" & _IDPasso)
                _StrSql.Append(" UNION ALL  ")
                _StrSql.Append(" SELECT id+1,S.IDStep,CS.IDStepDa as IDPassoPadre,Massimo")
                _StrSql.Append(" FROM Step S  with(nolock)       ")
                _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON S.IDStep=CS.IDStepA     ")
                _StrSql.Append(" inner JOIN EmpPassi AS M  ON CS.IDStepA = M.IDPassoPadre")
                _StrSql.Append(" inner join tally t  with(nolock) on id+1=t.n")
                _StrSql.Append(" where t.n< m.massimo")
                _StrSql.Append(" and       CS.IDStepDa<>" & _IDPasso)
                _StrSql.Append(" ) ")
                _StrSql.Append(" ")
                _StrSql.Append(" select distinct s.* from ")
                _StrSql.Append(" EmpPassi EP ")
                _StrSql.Append(" INNER JOIN Step S  with(nolock) ON EP.IDStep=S.IDSTep")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Passo As New Passo
                    _Passo.GetOggetto(DR)
                    _Passi.Add(_Passo)
                Next
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _Passi
        End Function

#End Region
    End Class
End Namespace
