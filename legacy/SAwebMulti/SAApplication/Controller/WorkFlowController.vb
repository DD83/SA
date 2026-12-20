Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Oggetti
Imports System.Text
Imports System.Configuration

Namespace Controller
    Public Class WorkFlowController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDUtente As Integer?, ByVal _IDTipoWrokFlow As Integer?, ByVal Fake As Boolean) As WorkFlow
            Dim Dm As New DataManager
            Try
                Return getOggetto(IDUtente, _IDTipoWrokFlow, Dm)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal IDUtente As Integer?, ByVal _IDTipoWrokFlow As Integer?, ByVal DM As DataManager) As WorkFlow
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _WorkFlow As WorkFlow = Nothing
            _WorkFlow = New WorkFlow
            _WorkFlow.TipoWorkFlow = TipoWorkFlowController.GetOggetto(DM, IDUtente, _IDTipoWrokFlow)
            _WorkFlow.IDTipoWorkFlow = _IDTipoWrokFlow
            _WorkFlow.IDUtente = IDUtente
            Return _WorkFlow
        End Function
        Public Shared Function getOggetto(ByVal IDUtente As Integer?, ByVal IDProcesso As Integer?) As WorkFlow
            Dim Dm As New DataManager
            Try
                Return getOggetto(Dm, IDUtente, IDProcesso)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal CaricaTracce As Boolean, ByVal IDUtente As Integer?, ByVal IDProcesso As Integer?) As WorkFlow
            Dim Dm As New DataManager
            Try
                Return getOggetto(CaricaTracce, Dm, IDUtente, IDProcesso)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDProcesso As Integer?) As WorkFlow
            Return getOggetto(True, DM, IDUtente, IDProcesso)
        End Function

        Public Shared Function getOggetto(ByVal CaricaTracce As Boolean, ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDProcesso As Integer?) As WorkFlow
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _WorkFlow As New WorkFlow

            _WorkFlow.ID = IDProcesso
            _WorkFlow.IDUtente = IDUtente
            Dim _StrSql As New StringBuilder("SELECT * FROM Processi with(nolock) Where IDProcesso=" & IDProcesso)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count() > 0 Then
                _WorkFlow.GetOggetto(DT.Rows(0))
                _WorkFlow.TipoWorkFlow = TipoWorkFlowController.GetOggetto(DM, _WorkFlow.IDTipoWorkFlow)
                If CaricaTracce Then _WorkFlow = WorkFlowController.CaricaTracce(DM, _WorkFlow)
            Else
                Throw New GretaEasyEccezione("Processo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If

            Return _WorkFlow
        End Function

        '#######
        '# Da utilizzare solo da nastro
        '#####
        Public Shared Function getOggetto(ByVal _IDTipoWrokFlow As Integer?) As WorkFlow
            Dim Dm As New DataManager
            Try
                Return getOggetto(_IDTipoWrokFlow, Dm)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal _IDTipoWrokFlow As Integer?, ByVal DM As DataManager) As WorkFlow
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _WorkFlow As WorkFlow = Nothing
            _WorkFlow = New WorkFlow
            _WorkFlow.TipoWorkFlow = TipoWorkFlowController.GetOggetto(DM, _IDTipoWrokFlow)
            _WorkFlow.IDTipoWorkFlow = _IDTipoWrokFlow
            Return _WorkFlow
        End Function
#End Region



#Region "Metodi Shared"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _WorkFlow As WorkFlow) As WorkFlow
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NULL)

            If _WorkFlow.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM Processi with(nolock) Where IDProcesso=" & _WorkFlow.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _WorkFlow.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New GretaEasyEccezione("WorkFlow non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _WorkFlow = Inserisci(DM, _WorkFlow)
            End If
            Return _WorkFlow
        End Function

        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _WorkFlow As WorkFlow) As Boolean
            Return False
        End Function

        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _WorkFlow As WorkFlow) As WorkFlow
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            If Not _WorkFlow.DataCreazione.HasValue Then _WorkFlow.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Dim _StrSql As New StringBuilder("SELECT * FROM Processi where 1=2")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _WorkFlow.PutOggetto(DR)
            DT.Rows.Add(DR)
            DM.UpdateDataTable(DT, _StrSql.ToString)
            _WorkFlow.ID = CInt(DM.ExScalarSql("select @@identity"))

            Return _WorkFlow
        End Function


        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _WorkFlow As WorkFlow) As Byte()

            Return Nothing
        End Function


        Public Shared Function Ricerca(ByVal DM As DataManager, ByVal _Documento As WorkFlow) As System.Collections.Generic.List(Of IOggetto)
            Return Nothing
        End Function


        Private Shared Function CaricaTracce(ByVal DM As DataManager, ByVal _WorkFlow As WorkFlow) As WorkFlow
            _WorkFlow.Tracce = TracciaController.GetListaTracceProcesso(DM, _WorkFlow.ID)
            Return _WorkFlow
        End Function

        Public Shared Sub EliminaProcessi(ByVal Dm As DataManager, ByVal IdUtente As Integer, ByVal IdDatiDocumento As Integer)
            Dim dt As DataTable
            Dim _StrSql As New StringBuilder()
            Dim _lista As New List(Of WorkFlow)

            _StrSql.Append("Select distinct ")
            _StrSql.Append(" p.idprocesso ")
            _StrSql.Append(" from nastro n with(nolock) ")
            _StrSql.Append(" inner join processi p with(nolock) on n.idprocesso=p.idprocesso ")
            _StrSql.Append(" inner join workflow w  with(nolock) on p.idworkflow=w.idworkflow and w.codice<>'EliRicRiac' ")
            _StrSql.Append(" where iddatidocumento=" & IdDatiDocumento)
            _StrSql.Append(" and Eseguito =0  ")
            _StrSql.Append(" And Annullato=0  ")
            _StrSql.Append(" and Inoltrata=0  ")
            _StrSql.Append(" and InVerifica=0 ")

            dt = Dm.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In dt.Rows
                Dim W As WorkFlow = WorkFlowController.getOggetto(Dm, IdUtente, CInt(dr("idprocesso")))
                For Each t As Traccia In W.Tracce.ToList()
                    If t.Stato = Traccia.StatiTraccia.Nuova Or t.Stato = Traccia.StatiTraccia.Parziale Then
                        t.Stato = Traccia.StatiTraccia.Annullata
                        t.IDUtente = IdUtente
                        TracciaController.Aggiorna(Dm, t)
                    End If
                Next

                W.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                W.IDUtenteCancellazione = IdUtente
                WorkFlowController.Aggiorna(Dm, W)

            Next

        End Sub


#End Region

    End Class
End Namespace
