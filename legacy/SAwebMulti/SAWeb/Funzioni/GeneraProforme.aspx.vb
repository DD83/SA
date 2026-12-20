Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.DataUtility.Serializzazione
Imports SAControl.Controlli


Partial Public Class GeneraProforme
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try
                StrumentiControllo.RiempiListe(ddl_Banca.Items, ContoCorrenteController.GetListaContiCorrenti().ToArray, "id", "Descrizione", True)
            Catch ex As Exception
            Finally
            End Try
        End If
    End Sub

    Protected Sub Cmd_Cerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Cerca.Click

        Dim Dm As New SAApplication.DataManager()
        Try
            Dim Aggiorna As Boolean = (cmd_Cerca.Text = Resources.Common.ltl_AggiornaLista)
            If Aggiorna Then AggiornaDT(False)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@ImportoLimite", Decimal.Parse(txt_Importo.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@DataProforma", txt_data.ValoreDB))
            ht.Add(New SqlClient.SqlParameter("@IDUtente", SicurezzaUtente.IdentitaCorrente.ID))
            ht.Add(New SqlClient.SqlParameter("@Ricalcola", Aggiorna.ToBit))
            ht.Add(New SqlClient.SqlParameter("@idcontocorrente", ddl_Banca.SelectedValue))

            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetPraticheDaFatturare", ht)
            dt.PrimaryKey = New DataColumn() {dt.Columns("IDPraticaDaFatturare")}

            ltr_messaggio.Text = Resources.Common.ltl_Trovate & " " & dt.Rows.Count & " " & Resources.Common.ltl_Pratiche.ToLower & " " & Resources.Common.ltl_PerUnImporto & " " & dt.Compute("sum(Importo)", "esclusione=0") & ". <br> " & Resources.Common.ltl_MsgGeneraProforme

            Dim IdViewState As Integer = SalvaDatiTemporanei(dt)
            ViewState("dt") = IdViewState

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState
            link_export.Visible = True

            cmd_Cerca.Text = Resources.Common.ltl_AggiornaLista
            cmd_Genera.Visible = True
            link_export.Visible = cmd_Genera.Visible

            dg_Pratiche.DataSource = dt
            dg_Pratiche.DataBind()

        Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try

    End Sub

    Private Sub cmd_Genera_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Genera.Click
        AggiornaDT(True)
        dg_Pratiche.DataSource = Nothing
        dg_Pratiche.DataBind()

        ltr_messaggio.Text = Resources.Common.ltl_ProceduraAvviataCorrettamente

        cmd_Cerca.Text = Resources.Common.ltl_Cerca
        cmd_Genera.Visible = False
        link_export.Visible = cmd_Genera.Visible

    End Sub

    Private Sub AggiornaDT(ByVal Contabilizza As Boolean)
        Dim Dm As New DataManager
        Try
            Dim dt As DataTable = LeggiDatiTemporanei(CInt(ViewState("dt")))
            For Each i As GridViewRow In dg_Pratiche.Rows
                Dim chk As GeCheckBox = DirectCast(i.FindControl("chk_Selezione"), GeCheckBox)
                Dim lbl_IdFornitore As GeLabel = DirectCast(i.FindControl("lbl_IDPraticaDaFatturare"), GeLabel)
                If chk.Checked Then dt.Rows.Find(lbl_IdFornitore.Text)("esclusione") = True
                If Contabilizza Then dt.Rows.Find(lbl_IdFornitore.Text)("DaElaborare") = True
            Next
            Dm.UpdateDataTable(dt, "Select * from PraticheDaFatturare where 1=2")
        Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try
    End Sub

    Private Sub dg_Pratiche_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Pratiche.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                If CBool(e.Row.DataItem("ExSIC")) Then
                    Dim ltr_controllo As Literal = CType(e.Row.FindControl("ltr_controllo"), Literal)
                    ltr_controllo.Text = "<img src='" & Utility.Varie.RootApplicazione & "/images/simboli/attenzione1_16x16.png' alt='' title='ex SIC'>"
                End If
        End Select
    End Sub
End Class