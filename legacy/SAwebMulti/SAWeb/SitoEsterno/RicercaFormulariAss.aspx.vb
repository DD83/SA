Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti

Imports SAApplication.Oggetti.Supporto
Imports SAApplication
Imports SAControl.Controlli

Partial Public Class RicercaFormulariAss
    Inherits PaginaBase
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True, True)

        rp_Formulari.Visible = False
        tbl_testa.Visible = False
    End Sub
    Protected Sub RicercaFormulari(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Formulari.Visible = True
        tbl_testa.Visible = True
        Dim ht As New List(Of SqlClient.SqlParameter)
        ht.Add(New SqlClient.SqlParameter("@CLO", IIf(String.IsNullOrEmpty(txt_CLO.Text), DBNull.Value, txt_CLO.Text)))
        ht.Add(New SqlClient.SqlParameter("@IdRegione", IIf(IsNumeric(ddl_Regione.SelectedValue), ddl_Regione.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@DallaData", IIf(IsDate(txt_DallaData.Text), txt_DallaData.Text, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@AllaData", IIf(IsDate(txt_AllaData.Text), txt_AllaData.Text, DBNull.Value)))

        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaFormulari", ht)

        Dim DtTotali As DataTable = DS.Tables(0) 'Totali
        Dim ConteggioModuli As Integer = Integer.Parse(DtTotali.Rows(0)("NumeroRighe")) 'Conteggio
        Dim dtFormulari As DataTable = DS.Tables(1) 'formulari
        Dim DtExport As DataTable = DS.Tables(2) 'Export formulari


        If ConteggioModuli = 1 Then
            lbl_msg.Text = "Trovato 1 modulo"
        Else
            lbl_msg.Text = "Trovati <b>" & ConteggioModuli & "</b> moduli"
        End If

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        rp_Formulari.DataSource = dtFormulari
        rp_Formulari.DataBind()

        Dm.Dispose()

    End Sub


End Class