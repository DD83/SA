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
Partial Public Class ResocontoCompensiCLO
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
            PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
            txt_dallaData.Text = PrimoGiornoDelMese
            txt_allaData.Text = UltimoGiornoDelMese
            StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True)
        End If
    End Sub


    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_stampa.Click
        Dim IDRegione As Integer? = Nothing
        Dim IdProvincia As Integer? = Nothing
        Dim IDComune As Integer? = Nothing

        If IsNumeric(ddl_Regione.SelectedValue) Then IDRegione = ddl_Regione.SelectedValue
        If IsNumeric(ddl_Provincia.SelectedValue) Then IdProvincia = ddl_Provincia.SelectedValue
        If IsNumeric(ddl_Comune.SelectedValue) Then IDComune = ddl_Comune.SelectedValue

        Dim _DS As DataSet = Statistiche.ResocontoCompensiCLO(txt_dallaData.Text, txt_allaData.Text, IDRegione, IdProvincia, IDComune)
        Dim _Stampa As New Stampa
        _Stampa.Risorsa.NomeFile = "Resoconto_CompensiCLO_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = "ResComClo"
        _Stampa.Risorsa.Chiave4 = "pdf"
        _Stampa.Risorsa.Versione = 999
        Dim d As New Controller.DocumentoController
        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "ResocontoCompensiCLO.rdlc", _DS, True)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(1))
        ViewState("DtExport") = IdViewState

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState
        link_export.Visible = True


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