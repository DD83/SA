
Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Controller
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAControl.Controlli
Imports SAWeb.Componenti


Partial Public Class CreaPagamenti
    Inherits PaginaBase

    Dim Procedura As String = ""
    Dim CodWF As String
    Dim CodFunDest As String = ""
   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        CodWF = Request("CodWF")
        If Not IsPostBack Then

            Select Case CodWF
                Case "InsPagCLO", "InsPagACI", "InsPagCLOTra"
                    Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
                    Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
                    PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
                    txt_dallaData.Text = PrimoGiornoDelMese
                    txt_allaData.Text = UltimoGiornoDelMese
                    Tr_Comune.Visible = False
                Case "InsPagCom", "InsPagACI", "InsPagCLOTra", "InsPag118"
                    Tr_Comune.Visible = False
            End Select
            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300
        End If

    End Sub


    Private Sub Cmd_cerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_cerca.Click

        Dim dm As New DataManager
        Dim ds As DataSet
        Dim dt As DataTable
        Dim par As New List(Of SqlClient.SqlParameter)
        Try
            Select Case CodWF
                Case "InsPagCLO"
                    Procedura = "up_GetCompensiCLO"
                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@IDDatiDocPratica", DBNull.Value))
                Case "InsPagCom"
                    Procedura = "up_GetCompensiCommerciali"
                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))
                    'If Not String.IsNullOrEmpty(AUT_Comune.ValoreDB) Then
                    '    par.Add(New SqlClient.SqlParameter("@IDComune", Integer.Parse(AUT_Comune.ValoreDB)))
                    'Else
                    '    par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
                    'End If
                Case "InsPagEnti"
                    Procedura = "up_GetCompensiEntiGestori"
                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))
                    If Not String.IsNullOrEmpty(AUT_Comune.ValoreDB) Then
                        par.Add(New SqlClient.SqlParameter("@IDComune", Integer.Parse(AUT_Comune.ValoreDB)))
                    Else
                        par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
                    End If
                Case "InsPagCorpi"
                    Procedura = "up_GetCompensiCorpi"
                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))
                    If Not String.IsNullOrEmpty(AUT_Comune.ValoreDB) Then
                        par.Add(New SqlClient.SqlParameter("@IDComune", Integer.Parse(AUT_Comune.ValoreDB)))
                    Else
                        par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
                    End If

                Case "InsPagACI"
                    Procedura = "up_GetCompensiACI"
                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))

                Case "InsPagCLOTra"
                    Procedura = "up_GetCompensiTrasparenzaCLO"

                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))

                Case "InsPag118"
                    Procedura = "up_GetCompensi118"

                    par.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
                    par.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))

            End Select



            ds = dm.GetDataSetByProcedure(Procedura, par, 300)
            dt = ds.Tables(0)
            If Not dt.Columns.Contains("IDFornitore") Then dt.Columns.Add("IDFornitore")

            dg_Beneficiari.DataSource = dt
            dg_Beneficiari.DataBind()

            cmd_CreaPagamenti.Visible = dt.Rows.Count > 0

            ViewState("ds") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(ds)
        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try


    End Sub

    Private Sub cmd_CreaPagamenti_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_CreaPagamenti.Click
        If IsNumeric(ViewState("ds")) Then

            Dim TipoWorkflow As TipoWorkFlow = TipoWorkFlowController.GetOggetto(Me.IdentitaCorrente.ID, CodWF, Me.IdentitaCorrente.IdCommittente)
            Dim Idutente As Integer = Me.IdentitaCorrente.ID

            Dim Ds As DataSet = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("ds")))

            Dim DtPagamenti As DataTable
            Dim DtDettaglio As DataTable
            Dim DtAcconto As DataTable = Nothing
            Dim DtInfrazione As DataTable = Nothing

            DtPagamenti = Ds.Tables(0)
            DtDettaglio = Ds.Tables(1)
            If Ds.Tables.Count > 2 Then DtAcconto = Ds.Tables(2)
            If Ds.Tables.Count > 3 Then DtInfrazione = Ds.Tables(3)

            For Each i As GridViewRow In dg_Beneficiari.Rows
                Dim dm As New DataManager
                Dim _Tariffario As New Tariffario(Tariffario.Tipologie.Pagamento)
                Dim _Pagamento As New Oggetti.Documenti.Pagamento
                Dim _ModelloDocumento As New ModelloDocumento
                Dim _ListaTariffari As New List(Of Tariffario)
                Dim _ListaAcconti As New List(Of Acconto)
                Dim _ListaInfrazioni As New List(Of DettaglioInfrazione)

                Dim _Acconto As New Acconto
                Dim _DettaglioInfrazione As New DettaglioInfrazione

                Try
                    dm.BeginTrans()
                    Dim chk As GeCheckBox = CType(i.FindControl("chk_Selezione"), GeCheckBox)
                    If chk.Checked Then
                        Dim lbl_IdFornitore As GeLabel = CType(i.FindControl("lbl_IdFornitore"), GeLabel)
                        Dim Sel As String = ""

                        If IsNumeric(lbl_IdFornitore.Text) AndAlso lbl_IdFornitore.Text > -1 Then
                            _Pagamento.Fornitore = FornitoreController.getOggetto(CInt(lbl_IdFornitore.Text))
                            Sel = "IDFornitore =" & lbl_IdFornitore.Text
                        End If

                        Dim dr As DataRow = DtPagamenti.Select(Sel)(0)
                        Dim drs As DataRow() = DtDettaglio.Select(Sel)

                        _ModelloDocumento = New ModelloDocumento
                        _Pagamento = New Oggetti.Documenti.Pagamento

                        _Pagamento.GetOggetto(dr)
                        _Pagamento.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Pagamento.IdUtenteCreazione = Idutente
                        _Pagamento.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Pagamento.IDUtente = Idutente

                        _ListaTariffari = New List(Of Tariffario)
                        For Each drd As DataRow In drs
                            _Tariffario = New Tariffario(Tariffario.Tipologie.Pagamento)
                            _Tariffario.GetOggetto(drd)
                            _ListaTariffari.Add(_Tariffario)
                        Next
                        _Pagamento.Tariffari = _ListaTariffari

                        If Not DtAcconto Is Nothing Then
                            _ListaAcconti = New List(Of Acconto)
                            For Each drd As DataRow In DtAcconto.Select(Sel)
                                _Acconto = New Acconto
                                _Acconto.GetOggetto(drd)
                                _ListaAcconti.Add(_Acconto)
                            Next
                            _Pagamento.Acconti = _ListaAcconti
                        End If

                        If Not DtInfrazione Is Nothing Then
                            _ListaInfrazioni = New List(Of DettaglioInfrazione)
                            For Each drd As DataRow In DtInfrazione.Select(Sel)
                                _DettaglioInfrazione = New DettaglioInfrazione
                                _DettaglioInfrazione.GetOggetto(drd)
                                _ListaInfrazioni.Add(_DettaglioInfrazione)
                            Next
                            _Pagamento.DettagliInfrazioni = _ListaInfrazioni
                        End If


                        CreaPagamento(dm, TipoWorkflow, _Pagamento)

                    End If

                    dm.CommitTrans()


                Catch ex As Exception
                    dm.RollbackTrans()
                    Return
                Finally
                    dm.Dispose()
                End Try
            Next


            Select Case Request("CodFun").ToLower
                Case "PagClo".ToLower : CodFunDest = "ConfPagClo"
                Case "PagComm".ToLower : CodFunDest = "ConfPagCom"
                Case "PagCorpi".ToLower : CodFunDest = "ConfPagCor"
                Case "PagEnti".ToLower : CodFunDest = "ConfPagEnt"
                Case "PagACI".ToLower : CodFunDest = "ConfPagACI"
                Case "PagCLOTra".ToLower : CodFunDest = "ConfPagCLOTra"
                Case "PagCLOTra".ToLower : CodFunDest = "ConfPagCLOTra"
                Case "Pag118".ToLower : CodFunDest = "ConfPag118"

            End Select
            'CodWF=InsPagCLO&CodFun=ConfPagCLO
            Response.Redirect("~/Funzioni/ConfermaPagamenti.aspx?CodFun=" & CodFunDest & "&CodWF=" & CodWF)
        End If

    End Sub
    Private Sub CreaPagamento(ByVal dm As DataManager, ByVal _TipoWorkFlow As TipoWorkFlow, ByVal _Pagamento As Oggetti.Documenti.Pagamento)

        Dim _WorkFlow As New WorkFlow
        Dim _Nastro As NastroController


        _WorkFlow.TipoWorkFlow = _TipoWorkFlow
        _WorkFlow.IDTipoWorkFlow = _TipoWorkFlow.ID
        _WorkFlow.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

        _Pagamento.ModelloDocumento = ModelloDocumentoController.getOggetto(dm, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, "Pag")
        _Pagamento = PagamentoController.Aggiorna(dm, _Pagamento, False)

        For Each a As Acconto In _Pagamento.Acconti
            a.IdDatiDocPagamento = _Pagamento.ID
            AccontoController.Aggiorna(dm, a)
        Next
        For Each d As DettaglioInfrazione In _Pagamento.DettagliInfrazioni
            d.IDDatiDocPagamento = _Pagamento.ID
            DettaglioInfrazioneController.Aggiorna(dm, d)
        Next

        If _WorkFlow.TipoWorkFlow.TempoMassimo.HasValue AndAlso _WorkFlow.TipoWorkFlow.TempoMassimo > 0 Then
            _WorkFlow.DataScadenza = DateAdd(DateInterval.Hour, CDbl(_WorkFlow.TipoWorkFlow.TempoMassimo), Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
        End If
        _WorkFlow.IDUtente = Me.IdentitaCorrente.ID
        _WorkFlow = WorkFlowController.Aggiorna(dm, _WorkFlow)

        _Nastro = New NastroController(dm, Me.IdentitaCorrente.ID, _WorkFlow, _Pagamento)
        _Nastro.IniziaProcesso(Me.IdentitaCorrente.ID, False)

        _Pagamento.Inserito = True
        _Pagamento = PagamentoController.Aggiorna(dm, _Pagamento, True)

    End Sub

   
    Private Sub dg_Beneficiari_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Beneficiari.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim lbl_totaleMaturato As GeLabel = DirectCast(e.Row.FindControl("lbl_totaleMaturato"), GeLabel)
                lbl_totaleMaturato.Text = DirectCast(dg_Beneficiari.DataSource, DataTable).Compute("sum(ImportoPagamento)", "")
        End Select
    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        '    Dim Dm As New SAApplication.DataManager()
        '    Try

        '        Dim _aut As GeAutoCompleter = CType(sender, GeAutoCompleter)
        '    Catch ex As Exception
        '    Finally
        '        Dm.Dispose()
        '    End Try
    End Sub

End Class