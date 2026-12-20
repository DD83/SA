Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication

Partial Public Class RicercaConvenzioniInScadenza
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            RicercaConvenzioniInScadenza(sender, e)
        End If

    End Sub

    Protected Sub RicercaConvenzioniInScadenza(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()

        Dim ht As New List(Of SqlClient.SqlParameter)

        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaConvenzioniInScadenza", ht)

        Dim dtConvenzioni As DataTable = DS.Tables(0) 'Convenzioni
        Dim ConteggioConvenzioni As Integer = dtConvenzioni.Compute("Count(IDFornitore)", "")
        Dim ConteggioScadute As Integer = dtConvenzioni.Compute("Count(IDFornitore)", "Scaduta=1")
        Dim ConteggioInScadenza As Integer = dtConvenzioni.Compute("Count(IDFornitore)", "Scaduta=0")

        ViewState("dtConvenzioni") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dtConvenzioni)
        Dim IdViewState As Integer = ViewState("dtConvenzioni")



        If ConteggioConvenzioni = 1 Then
            lbl_msg.Text = "Trovata 1 convenzione"
        Else
            lbl_msg.Text = "Trovate <b>" & ConteggioConvenzioni & "</b> Convenzioni"
            If ConteggioConvenzioni > dtConvenzioni.Rows.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & dtConvenzioni.Rows.Count & "</b>"
            End If
        End If
        lbl_msg.Text += "<br />"
        lbl_msg.Text += "<br />"
        lbl_msg.Text += "Convenzioni scadute: <b>" & ConteggioScadute & "</b><br />"
        lbl_msg.Text += "Convenzioni in scadenza: <b>" & ConteggioInScadenza & "</b><br />"

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        gv_Convenzioni.DataSource = dtConvenzioni
        gv_Convenzioni.DataBind()

        Dm.Dispose()

    End Sub


    Private Sub gv_Convenzioni_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Convenzioni.PageIndexChanging
        gv_Convenzioni.PageIndex = e.NewPageIndex
        Dim dtConvenzioni As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("dtConvenzioni"))

        gv_Convenzioni.DataSource = dtConvenzioni
        gv_Convenzioni.DataBind()

    End Sub
End Class