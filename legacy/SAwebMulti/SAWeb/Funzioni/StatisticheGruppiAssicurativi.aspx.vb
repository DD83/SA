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
Partial Public Class StatisticheGruppiAssicurativi
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_Gruppi.Items, AssicurazioneController.GetAssicurazioni("GrupAss").ToArray, "ID", "Persona.Denominazione", True)
            StrumentiControllo.RiempiListe(ddl_Assicurazioni.Items, AssicurazioneController.GetAssicurazioni("Ass").ToArray, "ID", "Persona.Denominazione", True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String
        Dim _DS As DataSet
        If chk_LiquidazioniPerCompetenza.Checked Then
            Report = "StatisticheGruppiAssicurativiPerCompetenza"
            _DS = Statistiche.StatisticheGruppiAssicurativiPerCompetenza(ddl_Gruppi.ValoreDB, _
                                                               ddl_Assicurazioni.ValoreDB, _
                                                               txt_DallaData.Text, _
                                                               txt_AllaData.Text, _
                                                               chk_MostraImporti.Checked, _
                                                               chk_UsaTariffarioStandard.Checked)
        Else

            Report = "StatisticheGruppiAssicurativi"
            _DS = Statistiche.StatisticheGruppiAssicurativi(ddl_Gruppi.ValoreDB, _
                                                               ddl_Assicurazioni.ValoreDB, _
                                                               txt_DallaData.Text, _
                                                               txt_AllaData.Text, _
                                                               chk_MostraImporti.Checked, _
                                                               chk_UsaTariffarioStandard.Checked)

        End If

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(0))

        DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        link_export.Visible = True

        _DS.Tables(0).TableName = "StatisticheGruppi"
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