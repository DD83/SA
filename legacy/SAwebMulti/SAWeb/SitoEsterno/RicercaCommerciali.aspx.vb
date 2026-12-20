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
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Partial Public Class Commerciali
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_Provincia.Items, ZonaController.GetProvinciaCommerciale(IdentitaCorrente.ID).ToArray, "IDProvincia", "Provincia", True)
            StrumentiControllo.RiempiListe(ddl_Comune.Items, ZonaController.GetComuneCommerciale(IdentitaCorrente.ID, Nothing).ToArray, "IDComune", "Comune", True)
            StrumentiControllo.RiempiListe(ddl_Circoscrizione.Items, ZonaController.GetCircoscrizioneCommerciale(IdentitaCorrente.ID, Nothing, Nothing).ToArray, "IDCircoscrizione", "Circoscrizione", True)
        End If
        rp_Pratica.Visible = False
        tbl_testa.Visible = False

    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True
        Dim ht As New List(Of SqlClient.SqlParameter)

        ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.Text), DBNull.Value, getxt_DataSinistroDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.Text), DBNull.Value, getxt_DataSinistroAL.Text)))
        ht.Add(New SqlClient.SqlParameter("@IdUtenteCommerciale", SicurezzaUtente.IdentitaCorrente.ID))
        ht.Add(New SqlClient.SqlParameter("@IdProvincia", IIf(IsNumeric(ddl_Provincia.SelectedValue), ddl_Provincia.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@IdComune", IIf(IsNumeric(ddl_Comune.SelectedValue), ddl_Comune.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@IdCircoscrizione", IIf(IsNumeric(ddl_Circoscrizione.SelectedValue), ddl_Circoscrizione.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@CLO", IIf(Not String.IsNullOrEmpty(txt_CLO.ValoreDB), txt_CLO.ValoreDB, DBNull.Value)))

        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaCommerciali", ht)
        Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
        Dim dtPratiche As DataTable = DS.Tables(1) 'Pratica
        Dim dtClo As DataTable = DS.Tables(2) 'CLO
        Dim DtExport As DataTable = DS.Tables(3) 'Export
        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

        dtPratiche.PrimaryKey = New DataColumn() {dtPratiche.Columns("IDdatiDocumento")}
        DS.Relations.Add("FirstToSecond", dtPratiche.Columns("IDdatiDocumento"), dtClo.Columns("IdDatiDocPratica"), False)

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = "Trovata 1 pratica"
        Else
            lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
            If ConteggioPratiche > dtPratiche.Rows.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & dtPratiche.Rows.Count & "</b>"
            End If
        End If

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState


        rp_Pratica.DataSource = dtPratiche
        rp_Pratica.DataBind()

        Dm.Dispose()

    End Sub

    Private Sub rp_Pratica_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Pratica.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim rp As Repeater = e.Item.FindControl("rp_CLO")
                Dim dv As DataRowView = e.Item.DataItem
                Dim dr As DataRow() = dv.Row.GetChildRows("FirstToSecond")
                If dr.Length = 0 Then
                    Dim dt As New DataTable
                    dt.Columns.Add("CLO")
                    dt.Columns.Add("DataChiamata")
                    dt.Columns.Add("DataArrivo")
                    dt.Columns.Add("DataTermineLavori")
                    dt.Rows.Add(dt.NewRow)
                    'Dim drs As DataRow() = Nothing
                    'dt.Rows.CopyTo(drs, 0)
                    'rp.DataSource = drs
                    rp.DataSource = dt
                Else
                    rp.DataSource = dr
                End If
                rp.DataBind()

        End Select
    End Sub

    Private Sub ddl_Provincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Provincia.SelectedIndexChanged
        Dim IDProvincia As Integer?
        If IsNumeric(ddl_Provincia.SelectedValue) Then IDProvincia = ddl_Provincia.SelectedValue
        StrumentiControllo.RiempiListe(ddl_Comune.Items, ZonaController.GetComuneCommerciale(IdentitaCorrente.ID, IDProvincia).ToArray, "IDComune", "Comune", True, True)
        StrumentiControllo.RiempiListe(ddl_Circoscrizione.Items, ZonaController.GetCircoscrizioneCommerciale(IdentitaCorrente.ID, IDProvincia, Nothing).ToArray, "IDCircoscrizione", "Circoscrizione", True, True)

    End Sub

    Private Sub ddl_Comune_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Comune.SelectedIndexChanged

        Dim IDProvincia As Integer?
        Dim IDComune As Integer?
        If IsNumeric(ddl_Provincia.SelectedValue) Then IDProvincia = ddl_Provincia.SelectedValue
        If IsNumeric(ddl_Comune.SelectedValue) Then IDComune = ddl_Comune.SelectedValue
        StrumentiControllo.RiempiListe(ddl_Circoscrizione.Items, ZonaController.GetCircoscrizioneCommerciale(IdentitaCorrente.ID, IDProvincia, IDComune).ToArray, "IDCircoscrizione", "Circoscrizione", True, True)

    End Sub
End Class