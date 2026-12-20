Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti

Imports SAApplication.Oggetti.Supporto
Imports SAApplication
Imports SAApplication.DataUtility.Serializzazione

Partial Public Class PraticheConVeicoliDaIndividuare
    Inherits PaginaBase
    Public Property dtPratiche As DataTable
        Get
            Return LeggiDatiTemporanei(ViewState("Pratiche"))
        End Get
        Set(ByVal Value As DataTable)
            ViewState("Pratiche") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        tbl_testa.Visible = False

    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        tbl_testa.Visible = True
        Try

            Dim ht As New List(Of SqlClient.SqlParameter)

            ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.ValoreDB), DBNull.Value, getxt_DataSinistroDal.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.ValoreDB), DBNull.Value, getxt_DataSinistroAL.ValoreDB)))
 

            dtPratiche = Dm.GetDataTableByProcedure("up_RicercaPraticheConVeicoliDaIndividuare", ht)
            Dim ConteggioPratiche As Integer = dtPratiche.Rows.Count


            If ConteggioPratiche = 1 Then
                lbl_msg.Text = "Trovata 1 pratica"
            Else
                lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
                If ConteggioPratiche > dtPratiche.Rows.Count Then
                    lbl_msg.Text += "<br />Mostrate <b>" & dtPratiche.Rows.Count & "</b>"
                End If
            End If

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & ViewState("Pratiche")

            binda()

        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try

    End Sub

    Private Sub binda()
        dg_Pratiche.DataSource = dtPratiche
        dg_Pratiche.DataBind()
    End Sub

    Private Sub dg_Pratiche_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dg_Pratiche.PageIndexChanging
        dg_Pratiche.PageIndex = e.NewPageIndex
        binda()
    End Sub
End Class