Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports System.Text
Imports System.Reflection
Imports System.Configuration

Namespace Controller.EntitaWorkFlow
    Public Class TipoWorkFlowController


        'Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal _IDTipoWorkFlow As Integer?) As TipoWorkFlow
        '    Return GetOggetto(New DataManager, _IDTipoWorkFlow)
        'End Function
        'Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal _IDTipoWorkFlow As Integer?) As TipoWorkFlow
        '    If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
        '    Dim _TipoWorkFlow As New TipoWorkFlow
        '    'Da Guardare!!!!

        '    _TipoWorkFlow.ID = _IDTipoWorkFlow
        '    _TipoWorkFlow.Passi = PassoController.CaricaPassi(_TipoWorkFlow.ID)

        '    Return _TipoWorkFlow
        'End Function
        Public Shared Function GetOggetto(ByVal _IDUtente As Integer?, ByVal _IDTipoWorkFlow As Integer?) As TipoWorkFlow
            Dim DM As New DataManager
            Try
                Return GetOggetto(DM, _IDUtente, _IDTipoWorkFlow)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
        End Function
        Public Shared Function GetOggetto(ByVal _IDTipoWorkFlow As Integer?, Optional ByVal CaricaTutto As Boolean = True) As TipoWorkFlow
            Dim DM As New DataManager
            Try
                Return GetOggetto(DM, _IDTipoWorkFlow, CaricaTutto)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try

        End Function
        Public Shared Function getOggetto(ByVal IDUtente As Integer, ByVal _CodiceTipoWrokFlow As String, ByVal idcommittente As Integer) As TipoWorkFlow
            Dim dm As New DataManager
            Try
                ' Dim obj As Object = dm.ExScalarSql("Select idworkflow from workflow where codice='" & _CodiceTipoWrokFlow & "' and idcommittente=" & idcommittente)
                Return getOggetto(dm, IDUtente, _CodiceTipoWrokFlow, idcommittente)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return Nothing
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer, ByVal CodiceTipoWrokFlow As String, ByVal idcommittente As Integer) As TipoWorkFlow
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            Dim _TipoWorkFlow As New TipoWorkFlow
            _TipoWorkFlow.IDUtente = IDUtente
            _StrSql.Append("select distinct W.*")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDWorkFlow=W.IDWorkFlow")
            _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON CS.IDStepA=S.IDStep")
            _StrSql.Append(" INNER JOIN Step SB  with(nolock) ON SB.IDStep=CS.IDStepDa ") 'and SB.Nome='Inizio'
            _StrSql.Append(" INNER JOIN StepRuoliOrganizzativi SRO  with(nolock) on SRO.IDStep=S.IDStep")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON SRO.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON SRO.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo")
            _StrSql.Append(" where")
            _StrSql.Append(" W.Codice='" & CodiceTipoWrokFlow & "' AND W.IDCommittente=" & idcommittente.ToString)
            _StrSql.Append(" AND (" & IDUtente.ToString & "=-1 OR UC.IDUtente=" & IDUtente.ToString & " OR ROU.IDUtente=" & IDUtente.ToString & ")")

            ' _StrSql.Append(" AND W.Visibile=1  ") 'AND SB.IDTipoStep=1
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count < 1 Then
                Throw New GretaEasyEccezione("WorkFlow non accessibile per questo utente", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoWorkFlow.GetOggetto(DT.Rows(0))
                _TipoWorkFlow.Passi = PassoController.CaricaPassi(IDUtente, _TipoWorkFlow.ID)
            End If
            Return _TipoWorkFlow
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _IDTipoWorkFlow As Integer?) As TipoWorkFlow
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _TipoWorkFlow As New TipoWorkFlow
            _TipoWorkFlow.IDUtente = _IDUtente
            _TipoWorkFlow.ID = _IDTipoWorkFlow
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct W.*")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDWorkFlow=W.IDWorkFlow")
            _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON CS.IDStepA=S.IDStep")
            _StrSql.Append(" INNER JOIN Step SB  with(nolock) ON SB.IDStep=CS.IDStepDa ") 'and SB.Nome='Inizio'
            _StrSql.Append(" INNER JOIN StepRuoliOrganizzativi SRO  with(nolock) on SRO.IDStep=S.IDStep")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON SRO.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON SRO.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo")
            _StrSql.Append(" where")
            _StrSql.Append(" W.IDWorkFlow=" & _TipoWorkFlow.ID.ToString)
            _StrSql.Append(" AND (UC.IDUtente=" & _IDUtente.ToString & " OR ROU.IDUtente=" & _IDUtente.ToString & ")")
            '_StrSql.Append(" AND W.Visibile=1 ") 'AND  SB.IDTipoStep=1
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count < 1 Then
                Throw New GretaEasyEccezione("WorkFlow non accessibile per questo utente", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoWorkFlow.GetOggetto(DT.Rows(0))
                _TipoWorkFlow.Passi = PassoController.CaricaPassi(_IDUtente, _TipoWorkFlow.ID)
            End If

            Return _TipoWorkFlow
        End Function

        ''' <summary>
        ''' Metodo Get Oggetto x Configurazione
        ''' </summary>
        ''' <param name="DM"></param>
        ''' <param name="_IDTipoWorkFlow"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal _IDTipoWorkFlow As Integer?, Optional ByVal CaricaTutto As Boolean = True) As TipoWorkFlow
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _TipoWorkFlow As New TipoWorkFlow
            _TipoWorkFlow.ID = _IDTipoWorkFlow
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct W.*")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDWorkFlow=W.IDWorkFlow")
            _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON CS.IDStepA=S.IDStep")
            _StrSql.Append(" INNER JOIN Step SB  with(nolock) ON SB.IDStep=CS.IDStepDa ") 'and SB.Nome='Inizio'
            If CaricaTutto Then
                _StrSql.Append(" INNER JOIN StepRuoliOrganizzativi SRO  with(nolock) on SRO.IDStep=S.IDStep")
                _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON SRO.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo")
                _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON SRO.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo")
            End If
            _StrSql.Append(" where")
            _StrSql.Append(" W.IDWorkFlow=" & _TipoWorkFlow.ID.ToString)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count < 1 Then
                Throw New GretaEasyEccezione("WorkFlow non accessibile per questo utente", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoWorkFlow.GetOggetto(DT.Rows(0))
                _TipoWorkFlow.Passi = PassoController.CaricaPassi(DM, _TipoWorkFlow.ID)
            End If

            Return _TipoWorkFlow
        End Function

#Region "Enumeratori"
        Public Enum Azioni
            Inserisci
            Aggiorna
            Elimina
        End Enum
#End Region

#Region "Metodi Shared"

        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _TipoWorkFlow As TipoWorkFlow) As TipoWorkFlow
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _TipoWorkFlow.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM WorkFlow  with(nolock) where IDWorkFlow=" & _TipoWorkFlow.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _TipoWorkFlow.PutOggetto(DR)
                    _DM.UpdateDataTable(DT, _StrSql.ToString)
                    AggiornaPassi(_DM, _TipoWorkFlow, Azioni.Aggiorna)
                End If
            Else
                _TipoWorkFlow = Inserisci(_DM, _TipoWorkFlow)
            End If
            Return _TipoWorkFlow
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _TipoWorkFlow As TipoWorkFlow) As Boolean
            Try
                _TipoWorkFlow.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _TipoWorkFlow = Aggiorna(_DM, _TipoWorkFlow)
                If _TipoWorkFlow.Passi.Count = 0 Then _TipoWorkFlow.Passi = PassoController.CaricaPassi(_TipoWorkFlow.ID)
                AggiornaPassi(_DM, _TipoWorkFlow, Azioni.Elimina)
                Return True
            Catch
                Return False
            End Try
        End Function

        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _TipoWorkFlow As TipoWorkFlow) As TipoWorkFlow
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            If Not _TipoWorkFlow.IdUtenteCreazione.HasValue Then _TipoWorkFlow.IdUtenteCreazione = _TipoWorkFlow.IDUtente
            If Not _TipoWorkFlow.DataCreazione.HasValue Then _TipoWorkFlow.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

            Dim _StrSql As New StringBuilder("SELECT * FROM WorkFlow where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _TipoWorkFlow.PutOggetto(DR)
            DT.Rows.Add(DR)
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            _TipoWorkFlow.ID = CInt(_DM.ExScalarSql("select @@identity"))
            AggiornaPassi(_DM, _TipoWorkFlow, Azioni.Inserisci)

            Return _TipoWorkFlow
        End Function




        Private Shared Sub AggiornaPassi(ByVal _DM As DataManager, ByVal _TipoWorkFlow As TipoWorkFlow, ByVal _Azione As Azioni)
            If _TipoWorkFlow.Passi IsNot Nothing Then
                For Each _Passo As Passo In _TipoWorkFlow.Passi
                    _Passo.IDWorkflow = _TipoWorkFlow.ID
                    _Passo.IDUtente = _TipoWorkFlow.IDUtente
                    Select Case _Azione
                        Case Azioni.Aggiorna : PassoController.Aggiorna(_DM, _Passo)
                        Case Azioni.Elimina : PassoController.Elimina(_DM, _Passo)
                        Case Azioni.Inserisci : PassoController.Inserisci(_DM, _Passo)
                    End Select
                Next
            End If
        End Sub


        Public Shared Function GetNuoveAttivita(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As List(Of TipoWorkFlow)
            Dim DM As New DataManager
            Dim _ListTipiWorkFlow As New List(Of TipoWorkFlow)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct W.*,CW.CategoriaWorkflow")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN CategorieWorkflow CW  with(nolock) ON W.IDCategoriaWorkFlow=CW.IDCategoriaWorkFlow")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDWorkFlow=W.IDWorkFlow")
            _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON CS.IDStepA=S.IDStep")
            _StrSql.Append(" INNER JOIN Step SB  with(nolock) ON SB.IDStep=CS.IDStepDa and SB.Nome='Inizio'")
            _StrSql.Append(" INNER JOIN StepRuoliOrganizzativi SRO  with(nolock) on SRO.IDStep=S.IDStep")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON SRO.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON SRO.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo")
            _StrSql.Append(" where")
            _StrSql.Append(" W.IDCommittente=" & IDCommittente.ToString)
            _StrSql.Append(" AND (UC.IDUtente=" & IDUtente.ToString & " OR ROU.IDUtente=" & IDUtente.ToString & ")")
            _StrSql.Append(" AND W.Visibile=1")
            _StrSql.Append(" AND SB.IDTipoStep=1")
            _StrSql.Append(" Order By W.Nome")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _TipoWorkFlow As New TipoWorkFlow
                _TipoWorkFlow.GetOggetto(DR)
                _ListTipiWorkFlow.Add(_TipoWorkFlow)
            Next
            Return _ListTipiWorkFlow
        End Function

#End Region



        Public Shared Function GetLista(ByVal _IDUtente As Integer?, ByVal _IdCommittente As Integer?) As List(Of TipoWorkFlow)
            Dim dm As New DataManager
            Dim r As List(Of TipoWorkFlow) = GetLista(dm, _IDUtente, _IdCommittente, Nothing)
            dm.Dispose()
            Return r
        End Function
        Public Shared Function GetLista(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _IdCommittente As Integer?) As List(Of TipoWorkFlow)
            Dim r As List(Of TipoWorkFlow) = GetLista(DM, _IDUtente, _IdCommittente, Nothing)
            Return r
        End Function
        Public Shared Function GetLista(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _IdCommittente As Integer?, ByVal IDCategoriaTipoWorkFlow As Integer?) As List(Of TipoWorkFlow)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim l As New List(Of TipoWorkFlow)
            Dim _TipoWorkFlow As TipoWorkFlow

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct W.*,CW.CategoriaWorkFlow")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN CategorieWorkFlow CW  with(nolock) ON W.IDCategoriaWorkflow=CW.IDCategoriaWorkflow")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDWorkFlow=W.IDWorkFlow")
            _StrSql.Append(" INNER JOIN CollegamentiStep CS  with(nolock) ON CS.IDStepA=S.IDStep")
            _StrSql.Append(" INNER JOIN Step SB  with(nolock) ON SB.IDStep=CS.IDStepDa ")
            _StrSql.Append(" INNER JOIN StepRuoliOrganizzativi SRO  with(nolock) on SRO.IDStep=S.IDStep")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU  with(nolock) ON SRO.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR  with(nolock) ON SRO.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
            _StrSql.Append(" LEFT OUTER JOIN UtentiCommittenti UC  with(nolock) ON ROR.IDRuolo=UC.IDRuolo")
            _StrSql.Append(" where")
            _StrSql.Append(" W.IdCommittente=" & _IdCommittente.Value.ToString)
            _StrSql.Append(" AND (UC.IDUtente=" & _IDUtente.ToString & " OR ROU.IDUtente=" & _IDUtente.ToString & ")")
            _StrSql.Append(" AND W.Visibile=1")

            If IDCategoriaTipoWorkFlow.HasValue Then _StrSql.Append(" AND W.IDCategoriaWorkflow=" & IDCategoriaTipoWorkFlow)

            _StrSql.Append(" Order By W.Nome")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _TipoWorkFlow = New TipoWorkFlow
                _TipoWorkFlow.GetOggetto(dr)
                _TipoWorkFlow.Categoria.ID = dr("IDCategoriaWorkflow")
                _TipoWorkFlow.Categoria.DescrizioneTipo = dr("CategoriaWorkFlow")
                '_TipoWorkFlow.IDUtente = _IDUtente
                l.Add(_TipoWorkFlow)
            Next

            Return l
        End Function


        Public Shared Function GetTipologieWorkflowInCorso(ByVal _IDUtente As Integer?, ByVal _IdCommittente As Integer?) As List(Of TipoWorkFlow)
            Dim DM As New DataManager
            Dim Lista As List(Of TipoWorkFlow) = Nothing
            Try
                Lista = GetTipologieWorkflowInCorso(DM, _IDUtente, _IdCommittente)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return Lista
        End Function
        Public Shared Function GetTipologieWorkflowInCorso(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _IdCommittente As Integer?) As List(Of TipoWorkFlow)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of TipoWorkFlow)
            Dim _TipoWorkFlow As TipoWorkFlow
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder
            _StrSql.Append(" select distinct W.*")
            _StrSql.Append(" from Nastro N with(nolock) ")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN VistaDestinatariNastro V ON V.IDNAstro=N.IDNAstro")
            _StrSql.Append(" INNER JOIN WorkFlow w  with(nolock) ON s.IDWorkflow=w.IDWorkflow")
            _StrSql.Append(" INNER JOIN Processi P with(nolock) ON N.IDProcesso=P.IDProcesso")
            _StrSql.Append(" Where")
            _StrSql.Append(" S.Nome<>'Inizio'")
            _StrSql.Append(" AND S.Nome<>'Fine'")
            _StrSql.Append(" AND (Eseguito is null OR Eseguito=0) And (Annullato is null OR Annullato=0) AND (InVerifica is null or InVerifica=0)")
            _StrSql.Append(" AND V.IDDestinatario=" & _IDUtente)
            _StrSql.Append(" AND w.IDCommittente=" & _IdCommittente)
            _StrSql.Append(" ORDER BY W.Nome")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _TipoWorkFlow = New TipoWorkFlow
                _TipoWorkFlow.GetOggetto(dr)
                '_TipoWorkFlow.IDUtente = _IDUtente
                l.Add(_TipoWorkFlow)
            Next

            Return l
        End Function

        Public Shared Function ListaCatWorkFlow(ByVal IDCommittente As Integer, ByVal IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim DT As DataTable
            Dim DM As New DataManager
            Try
                DT = DM.GetDataTable("SELECT IDCategoriaWorkFlow,CategoriaWorkFlow from CategorieWorkFlow Where IDCommittente=" & IDCommittente)

            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return DT
        End Function

        Public Shared Function RicercaTipiWorkFlow(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of TipoWorkFlow)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of TipoWorkFlow)
            Dim _TipoWorkFlow As TipoWorkFlow

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select  *")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN CategorieWorkflow CW  with(nolock) ON W.IDCategoriaWorkflow=CW.IDCategoriaWorkflow")
            _StrSql.Append(" where")
            _StrSql.Append(" W.IdCommittente=" & _IDCommittente.Value.ToString)

            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Codice".ToLower
                        _StrSql.Append(" AND W.Codice='" & _HashTable(Prop).ToString & "'")
                    Case "Nome".ToLower
                        _StrSql.Append(" AND W.Nome='" & _HashTable(Prop).ToString & "'")
                    Case "Categoria.ID".ToLower
                        _StrSql.Append(" AND W.IDCategoriaWorkFlow=" & _HashTable(Prop).ToString)
                End Select
            Next

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _TipoWorkFlow = New TipoWorkFlow
                _TipoWorkFlow.GetOggetto(dr)
                '_TipoWorkFlow.IDUtente = _IDUtente
                l.Add(_TipoWorkFlow)
            Next

            Return l
        End Function

        Public Shared Function GetLista(ByVal _IdCommittente As Integer?) As List(Of TipoWorkFlow)
            Dim dm As New DataManager
            Dim r As List(Of TipoWorkFlow) = GetLista(dm, _IdCommittente)
            dm.Dispose()
            Return r
        End Function

        Public Shared Function GetLista(ByVal DM As DataManager, ByVal _IdCommittente As Integer?) As List(Of TipoWorkFlow)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim l As New List(Of TipoWorkFlow)
            Dim _TipoWorkFlow As TipoWorkFlow

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct W.*,CW.CategoriaWorkFlow")
            _StrSql.Append(" from WorkFlow W with(nolock) ")
            _StrSql.Append(" INNER JOIN CategorieWorkFlow CW  with(nolock) ON W.IDCategoriaWorkflow=CW.IDCategoriaWorkflow")
            _StrSql.Append(" where")
            _StrSql.Append(" W.IdCommittente=" & _IdCommittente.Value.ToString)
            _StrSql.Append(" Order By W.Nome")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _TipoWorkFlow = New TipoWorkFlow
                _TipoWorkFlow.GetOggetto(dr)
                _TipoWorkFlow.Categoria.ID = dr("IDCategoriaWorkflow")
                _TipoWorkFlow.Categoria.DescrizioneTipo = dr("CategoriaWorkFlow")
                '_TipoWorkFlow.IDUtente = _IDUtente
                l.Add(_TipoWorkFlow)
            Next

            Return l
        End Function

    End Class


End Namespace