Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication

Partial Public Class RicercheProforme2
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    
        If Not IsPostBack Then
            RicercaProforme(sender, e)
        End If

    End Sub

    Protected Sub RicercaProforme(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()

        Dim ht As New List(Of SqlClient.SqlParameter)
        ht.Add(New SqlClient.SqlParameter("@ResponsabileCivile", IIf(Not Chk_RespCivile.Checked, DBNull.Value, 1)))
        ht.Add(New SqlClient.SqlParameter("@NoResponsabileCivile", IIf(Not Chk_NoRespCivile.Checked, DBNull.Value, 1)))

        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaProforme2", ht)

        Dim DtTotali As DataTable = DS.Tables(0) 'Totali
        Dim ConteggioProforme As Integer = Integer.Parse(DtTotali.Rows(0)("NumeroRighe")) 'Conteggio
        Dim dtProforme As DataTable = DS.Tables(1) 'Proforme
        Dim DtExport As DataTable = DS.Tables(2) 'Export

        ViewState("dtProforme") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dtProforme)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

        If ConteggioProforme = 1 Then
            lbl_msg.Text = "Trovata 1 proforma"
        Else
            lbl_msg.Text = "Trovate <b>" & ConteggioProforme & "</b> proforme"
            If ConteggioProforme > dtProforme.Rows.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & dtProforme.Rows.Count & "</b>"
            End If
        End If

        lbl_msg.Text += "<br />"
        lbl_msg.Text += "<br />"
        lbl_msg.Text += "Totale Importi Proforma: <b>" & String.Format("{0:c}", DtTotali.Rows(0)("TotaleProforme")) & "</b><br />"
        lbl_msg.Text += "Totale Importi Liquidati: <b>" & String.Format("{0:c}", DtTotali.Rows(0)("TotaleLiquidato")) & "</b><br />"
        lbl_msg.Text += "Totale Importi non Liquidati: <b>" & String.Format("{0:c}", DtTotali.Rows(0)("TotaleNonLiquidato")) & "</b>"


        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        gv_Proforme.DataSource = dtProforme
        gv_Proforme.DataBind()

        Dm.Dispose()

    End Sub


    Private Sub gv_Proforme_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Proforme.PageIndexChanging
        gv_Proforme.PageIndex = e.NewPageIndex
        Dim dtProforme As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("dtProforme"))

        gv_Proforme.DataSource = dtProforme
        gv_Proforme.DataBind()

    End Sub
End Class