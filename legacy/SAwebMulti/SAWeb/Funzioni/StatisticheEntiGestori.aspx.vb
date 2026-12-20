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
Partial Public Class StatisticheEntiGestori
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(geaddl_StatoPratica.Items, PraticaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente), True)
            StrumentiControllo.RiempiListe(geaddl_StatoProforma.Items, ProFormaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente), True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String
        Report = "StatisticheEntiGestori"
        Dim _DS As DataSet = Statistiche.StatisticheEntiGestori(getxt_gestore.Text, _
                                                           getxt_DataSinistroDal.Text, _
                                                           getxt_DataSinistroAL.Text, _
                                                           geaddl_StatoPratica.SelectedValue, _
                                                           geaddl_StatoProforma.SelectedValue, _
                                                           geachk_ConVeicoli.Checked, _
                                                           geachk_SenzaVeicoli.Checked)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(4))
        ViewState("DtExport") = IdViewState

        DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        link_export.Visible = True

        _DS.Tables(0).TableName = "Totali"
        _DS.Tables(1).TableName = "Pratiche"
        _DS.Tables(2).TableName = "Liquidazioni"
        _DS.Tables(3).TableName = "Veicoli"
        _DS.Tables(5).TableName = "Parametri"
        _DS.Tables(6).TableName = "PraticheVeicoli"
        _DS.Tables(7).TableName = "Torta"
        _DS.Tables(8).TableName = "Andamento"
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