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
Imports SAApplication
Partial Public Class StatisticheControlloTerritorio
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
            PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
            txt_DallaData.Text = PrimoGiornoDelMese
            txt_AllaData.Text = UltimoGiornoDelMese
            StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String
        Report = "StatisticheControlloTerritorio"
        Dim _DS As DataSet
        _DS = Statistiche.StatisticheControlloTerritorio(ddl_Regione.ValoreDB, _
                                                           txt_DallaData.Text, _
                                                           txt_AllaData.Text, _
                                                           chk_MostraImporti.Checked)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(0))

        DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        link_export.Visible = True

        _DS.Tables(0).TableName = "ControlloTerritorio"
        Dim _Stampa As New Stampa
        _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = Report
        _Stampa.Risorsa.Chiave4 = "pdf"
        Dim d As New Controller.DocumentoController
        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

        Dim Script As New StringBuilder
        Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

        System.Web.UI.ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)

    End Sub


End Class