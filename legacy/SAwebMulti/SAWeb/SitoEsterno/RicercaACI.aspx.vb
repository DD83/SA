Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports DocGreta = SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication
Imports SAApplication.DataUtility.Serializzazione


Partial Public Class RicercaACI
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
        If Not IsPostBack Then

            StrumentiControllo.RiempiListe(ddl_StatoPratica.Items, PraticaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente), True)
            StrumentiControllo.RiempiListe(ddl_StatoAmministrativo.Items, TipoGenericoController.GetStatiAmministrativi().ToArray, "ID", "DescrizioneTipo", True, True)

            tbl_testa.Visible = False
        End If
    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        tbl_testa.Visible = True
        Try

            Dim ht As New List(Of SqlClient.SqlParameter)

            ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.ValoreDB), DBNull.Value, getxt_DataSinistroDal.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.ValoreDB), DBNull.Value, getxt_DataSinistroAL.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@Targa", IIf(String.IsNullOrEmpty(txt_Targa.ValoreDB), DBNull.Value, txt_Targa.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@Numero", IIf(String.IsNullOrEmpty(txt_Numero.ValoreDB), DBNull.Value, txt_Numero.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@IdStatoDocumento", IIf(ddl_StatoPratica.SelectedValue = "", DBNull.Value, ddl_StatoPratica.SelectedValue)))
            ht.Add(New SqlClient.SqlParameter("@IdStatoAmministrativo", IIf(ddl_StatoAmministrativo.SelectedValue = "", DBNull.Value, ddl_StatoAmministrativo.SelectedValue)))
            ht.Add(New SqlClient.SqlParameter("@ConVeicoli", IIf(chk_ConVeicoli.ValoreDB = "1", 1, DBNull.Value)))
            ht.Add(New SqlClient.SqlParameter("@SenzaVeicoli", IIf(chk_ConVeicoli.ValoreDB = "0", 1, DBNull.Value)))


            dtPratiche = Dm.GetDataTableByProcedure("up_RicercaACI", ht)
            Dim ConteggioPratiche As Integer = dtPratiche.Rows.Count
            Dim IdViewState As Integer = ViewState("Pratiche")


            If ConteggioPratiche = 1 Then
                lbl_msg.Text = "Trovata 1 pratica"
            Else
                lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
                If ConteggioPratiche > dtPratiche.Rows.Count Then
                    lbl_msg.Text += "<br />Mostrate <b>" & dtPratiche.Rows.Count & "</b>"
                End If
            End If

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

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