Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Partial Public Class StatisticheVerbaliRichiesti
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            txt_dallaData.Text = Date.Today
            txt_allaData.Text = Date.Today
            StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True)
            'StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, FornitoreController.FillDDLTipi(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.ID, New Hashtable), True)
            'ddl_TipoFornitore.DataTextField = "TipoFornitore"
            'ddl_TipoFornitore.DataValueField = "IdTipoFornitore"
            'ddl_TipoFornitore.DataBind()
        End If
    End Sub


    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_stampa.Click

        Dim IDRegione As Integer? = Nothing
        Dim IdProvincia As Integer? = Nothing
        Dim IDComune As Integer? = Nothing
        Dim IDTipoFornitore As Integer? = Nothing

        If IsNumeric(ddl_Regione.SelectedValue) Then IDRegione = ddl_Regione.SelectedValue
        If IsNumeric(ddl_Provincia.SelectedValue) Then IdProvincia = ddl_Provincia.SelectedValue
        If IsNumeric(ddl_Comune.SelectedValue) Then IDComune = ddl_Comune.SelectedValue
        'If IsNumeric(ddl_TipoFornitore.SelectedValue) Then IDTipoFornitore = ddl_TipoFornitore.SelectedValue
        Dim _DS As DataSet = Statistiche.StatisticheVerbaliRichiesti(IDRegione, IdProvincia, IDComune, txt_dallaData.ValoreDB, txt_allaData.ValoreDB, IDTipoFornitore)
        'Dim _ds As DataSet = _Array(1)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(1))
        ViewState("DtExport") = IdViewState
        link_export.NavigateUrl = "~/Handler/EsportaExcel.ashx?Id=" & IdViewState
        link_export.Visible = True

        Dim _Stampa As New Stampa
        _Stampa.FileStampa = "StatisticheVerbaliRichiesti.rdlc"
        _Stampa.Risorsa.NomeFile = "StatisticheVerbaliRichiesti_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = "VerbRich"
        _Stampa.Risorsa.Chiave4 = "pdf"
        _Stampa.Risorsa.Versione = 999
        Dim d As New Controller.DocumentoController
        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "StatisticheVerbaliRichiesti.rdlc", _DS, True)


        Dim Script As New StringBuilder
        Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

        ScriptManager.RegisterClientScriptBlock(UPdatep, Me.GetType(), "SCRIPT", Script.ToString, True)

    End Sub

    Private Sub ddl_Regione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Regione.SelectedIndexChanged
        Dim IdRegione As Integer? = Nothing
        ddl_Provincia.Items.Clear()
        If IsNumeric(ddl_Regione.SelectedValue) Then
            IdRegione = CInt(ddl_Regione.SelectedValue)
            StrumentiControllo.RiempiListe(ddl_Provincia.Items, ZonaController.GetProvince(IdRegione, "", Nothing).ToArray, "IDProvincia", "Provincia", True)
        End If
    End Sub

    Private Sub ddl_Provincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Provincia.SelectedIndexChanged
        Dim IdProvincia As Integer? = Nothing
        ddl_Comune.Items.Clear()
        If IsNumeric(ddl_Provincia.SelectedValue) Then
            IdProvincia = CInt(ddl_Provincia.SelectedValue)
            StrumentiControllo.RiempiListe(ddl_Comune.Items, ZonaController.GetComuni(IdProvincia, "", Nothing).ToArray, "IDComune", "Comune", True)
        End If
    End Sub
End Class