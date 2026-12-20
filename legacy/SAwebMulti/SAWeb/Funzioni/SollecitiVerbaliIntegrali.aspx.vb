Imports SAApplication.Utility
Imports SAControl.Componenti
Imports System.Drawing
Imports SAControl.Controlli
Imports SAApplication
Imports AjaxControlToolkit
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Eccezioni

Public Class SollecitiVerbaliIntegrali
    Inherits PaginaBase

    Private Sub RichiestaVerbaliIntegrali_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            Dim s As ScriptManager = DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager)
            s.AsyncPostBackTimeout = 300
            s.EnablePartialRendering = True
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim _Lista As List(Of TipoGenerico) = TipoGenericoController.GetTipiFornitori(Nothing)
            StrumentiControllo.RiempiListe(ddl_StatoProforma.Items, ModelloDocumentoController.getStati(2), True)
            StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "PC" OrElse TF.Codice = "PS" OrElse _
                                                                                                       TF.Codice = "PP" OrElse TF.Codice = "PM" OrElse TF.Codice = "VVFF" OrElse _
                                                                                                       TF.Codice = "CFS" OrElse TF.Codice = "GF" OrElse TF.Codice = "CC").ToArray, "DescrizioneTipo", "DescrizioneTipo", True, True)

            cmd_Ricerca_Click(Nothing, Nothing)

        End If
    End Sub
    Private Property Lista As Integer?
        Get
            Return ViewState("IDLista")
        End Get
        Set(value As Integer?)
            ViewState("IDLista") = value
        End Set
    End Property
    Private Sub cmd_stampa_Click(sender As Object, e As System.EventArgs) Handles cmd_stampa.Click
        Dim DM As New DataManager
        Try

            DM.BeginTrans()
            Dim Report As String = "SollecitoRichiestaVerbale"
            Dim _DS As DataSet
            'Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(0))

            'DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300
            Dim DT As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(Lista)
            Dim DTEnte As DataTable = DT.DefaultView.ToTable(True, {"Ente", "IDEnte", "Penale"})
            _DS = New DataSet
            Dim ListaRisorse As New List(Of Risorsa)
            For Each DR As DataRow In DTEnte.Rows
                If _DS.Tables.Count > 0 Then _DS.Tables.Clear()
                Dim DV As DataView = DT.DefaultView
                DV.RowFilter = "IDEnte=" & DR("IDEnte") & " and penale=" & DR("penale")
                Dim DTP As DataTable = DV.ToTable
                _DS.Tables.Add(DTP)
                _DS.Tables(0).TableName = "Pratiche"
                Dim _Stampa As New Oggetti.Supporto.Stampa
                _Stampa.Risorsa.NomeFile = Report & "_" & DR("Ente").ToString.Replace("""", "").Replace("'", "") & "_" & DR("IDEnte").ToString & "_" & DR("Penale").ToString & ".pdf"
                _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _Stampa.Risorsa.Chiave3 = Report
                _Stampa.Risorsa.Chiave4 = "pdf"
                _Stampa.Risorsa.Versione = 999
                Dim d As New Controller.DocumentoController
                _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)
                Dim _RichiestaVerbaleIntegrale As New RichiestaVerbaleIntegrale
                _RichiestaVerbaleIntegrale.IDUtente = Me.IdentitaCorrente.ID
                _RichiestaVerbaleIntegrale.Ente.ID = DR("IDEnte")
                _RichiestaVerbaleIntegrale.Risorsa = _Stampa.Risorsa
                _RichiestaVerbaleIntegrale.Sollecito = True
                _RichiestaVerbaleIntegrale.penale = DR("penale")


                For Each DRRiga As DataRow In DTP.Rows
                    Dim _RigaRichiestaVerbaleIntegrale As New RigaRichiestaVerbaleIntegrale
                    If DRRiga("IDVeicolo") IsNot DBNull.Value Then _RigaRichiestaVerbaleIntegrale.Veicolo.ID = DRRiga("IDVeicolo")
                    _RigaRichiestaVerbaleIntegrale.Pratica.ID = DRRiga("IdDatiDocumento")
                    _RichiestaVerbaleIntegrale.ListaRighe.Add(_RigaRichiestaVerbaleIntegrale)
                    Dim _sql As New StringBuilder
                    _sql.Append("UPDATE RigheRichiesteInviate Set Sollecitata= 1 ")
                    _sql.Append(" WHERE IDRichiestaInviata=" & DRRiga("IDRichietaInviata"))
                    _sql.Append(" and IDDatiDocPratica =" & DRRiga("IDDatiDocumento"))
                    If DRRiga("IDVeicolo") IsNot DBNull.Value Then _sql.Append(" and IDVeicoloPratica =" & DRRiga("IDVeicolo"))
                    DM.ExSql(_sql.ToString)
                Next


                _RichiestaVerbaleIntegrale = RichiestaVerbaleIntegraleController.Aggiorna(DM, _RichiestaVerbaleIntegrale)

            Next
            'Dim DTPra As DataTable = DT.DefaultView.ToTable(True, {"IdDatiDocumento"})
            'For Each DR As DataRow In DTPra.Rows
            '    DM.ExSql("UPDATE Pratiche Set DataRichiestaVerbaleIntegrale=dbo.PT_getdate() WHERE IDDatiDocumento=" & DR("IdDatiDocumento"))
            'Next

            DM.CommitTrans()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "Richieste Verbali create con successo!"
            Me.PopUp.Redirect = "~/default.aspx?CodFun=RicRichVerbInt"
            Me.PopUp.Mostra()
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub


    Dim AppProtocollo As String = ""
    Private Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            'Dim imgPenale As System.Web.UI.WebControls.Image = DirectCast(e.Row.FindControl("imgPenale"), System.Web.UI.WebControls.Image)
            'imgPenale.Visible = False
            'AddHandler link_export.Click, New EventHandler(AddressOf EliminaElemento)
            If AppProtocollo = e.Row.DataItem("NumeroPratica") Then
                e.Row.Cells(1).HorizontalAlign = HorizontalAlign.Center
                'e.Row.Cells(2).HorizontalAlign = HorizontalAlign.Center
                e.Row.Cells(3).HorizontalAlign = HorizontalAlign.Center
                e.Row.Cells(4).HorizontalAlign = HorizontalAlign.Center
                e.Row.Cells(5).HorizontalAlign = HorizontalAlign.Center
                e.Row.Cells(1).Text = "//"
                e.Row.Cells(2).Controls.RemoveAt(0)
                e.Row.Cells(2).Text = "//"

                e.Row.Cells(3).Text = "//"
                e.Row.Cells(4).Text = "//"
                e.Row.Cells(5).Text = "//"
            Else
                AppProtocollo = e.Row.DataItem("NumeroPratica")
                'imgPenale.Visible = e.Row.DataItem("Penale")
            End If

        End If
    End Sub
    Protected Sub BindAccordion()

        Dim DT As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(Lista)
        Dim DV As DataView = DT.DefaultView
        Accordion_RichiestaVerbali.DataSource = DV.ToTable(True, {"Ente", "IDEnte"}).DefaultView
        Accordion_RichiestaVerbali.DataBind()

    End Sub
    Public Sub EliminaElemento(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Dim DT As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(Lista)
        Dim GV As GeGridView = StrumentiControllo.GetParent(sender, GetType(GeGridView))
        Dim AccItem As AccordionContentPanel = StrumentiControllo.GetParent(sender, GetType(AccordionContentPanel))
        Dim DR() As DataRow = DT.Select("NumeroPratica='" & GV.DataKeys(e.RowIndex)(0) & "' AND Targa='" & GV.DataKeys(e.RowIndex)(1) & "'")
        If DR.Count > 0 Then DR(0).Delete()
        Lista = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DT)
        Dim HF As HiddenField = DirectCast(AccItem.FindControl("HF_Ente"), HiddenField)
        Dim DV As DataView = DT.DefaultView
        DV.RowFilter = "IDEnte=" & HF.Value
        GV.DataSource = DV
        GV.DataBind()
    End Sub

    Private Sub Accordion_RichiestaVerbali_ItemCommand(sender As Object, e As System.Web.UI.WebControls.CommandEventArgs) Handles Accordion_RichiestaVerbali.ItemCommand

        Dim Command As String = e.CommandName
        If Command = "Delete" Then
            Dim DT As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(Lista)
            Dim DR() As DataRow = DT.Select("IDEnte=" & e.CommandArgument)
            For Each Drr In DR
                Drr.Delete()
            Next
            Lista = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DT)
            BindAccordion()
        End If
    End Sub

    Private Sub Accordion_RichiestaVerbali_ItemDataBound(sender As Object, e As AjaxControlToolkit.AccordionItemEventArgs) Handles Accordion_RichiestaVerbali.ItemDataBound
        Select Case e.ItemType
            Case AjaxControlToolkit.AccordionItemType.Content
                Dim DT As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(Lista)
                Dim gv As GeGridView = e.AccordionItem.FindControl("GridView1")
                AddHandler gv.RowDataBound, New GridViewRowEventHandler(AddressOf GridView1_RowDataBound)
                Dim HF As HiddenField = DirectCast(e.AccordionItem.FindControl("HF_Ente"), HiddenField)
                Dim DV As DataView = DT.DefaultView
                DV.RowFilter = "IDEnte=" & HF.Value
                gv.DataSource = DV
                gv.DataBind()
        End Select

    End Sub

    Protected Sub EliminaVeicolo(sender As Object, e As CommandEventArgs)
        Dim Command As String = e.CommandName
        If Command = "Delete" Then
            Dim DRV() As String = e.CommandArgument.ToString().Split(",")
            Dim DT As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(Lista)
            Dim GV As GeGridView = StrumentiControllo.GetParent(sender, GetType(GeGridView))
            Dim AccItem As AccordionContentPanel = StrumentiControllo.GetParent(sender, GetType(AccordionContentPanel))
            Dim DR() As DataRow = DT.Select("NumeroPratica='" & DRV(0) & "' AND Targa='" & DRV(1) & "'")
            If DR.Count > 0 Then DR(0).Delete()
            Lista = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DT)
            Dim HF As HiddenField = DirectCast(AccItem.FindControl("HF_Ente"), HiddenField)
            Dim DV As DataView = DT.DefaultView
            DV.RowFilter = "Ente='" & HF.Value & "'"
            GV.DataSource = DV
            GV.DataBind()
        End If
    End Sub

    Private Sub cmd_Ricerca_Click(sender As Object, e As System.EventArgs) Handles cmd_Ricerca.Click
        Dim _DS As DataSet = RichiestaVerbaleIntegraleController.GetSollecitiVerbaleIntegrale("", _
                                                            getxt_DataSinistroDal.Text, _
                                                            getxt_DataSinistroAL.Text, _
                                                            txt_Regione.ValoreDB, _
                                                            txt_Provincia.ValoreDB, _
                                                            txt_Comune.ValoreDB, _
                                                            ddl_TipoFornitore.ValoreDB, _
                                                            ddl_StatoProforma.ValoreDB, _
                                                            getxt_Verbalizzante.Text, _
                                                            Chk_RespCivile.Checked, _
                                                            Chk_NoRespCivile.Checked, _
                                                            Chk_Infragruppo.Checked, _
                                                            chk_NonFatturate.Checked)

        Lista = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(0))


        BindAccordion()

    End Sub


End Class