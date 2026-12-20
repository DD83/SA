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
Partial Public Class StatisticheCorpi
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String = "StatisticheCorpi"

        Dim _DS As DataSet = Statistiche.StatisticheCorpi(Report, _
                                                             txt_DataSinistroDal.Text, _
                                                             txt_DataSinistroAL.Text, _
                                                             txt_Corpo.Text, _
                                                             chk_NascondiCorpiSenzaInterventi.Checked)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(1))


        'DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        link_export.Visible = True

        '_DS.Tables(0).TableName = "StatisticheRichiestaVerbale_Totali"
        _DS.Tables(0).TableName = "Titolo"
        _DS.Tables(1).TableName = "Pratiche"

        Dim _Stampa As New Stampa
        _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = Report
        _Stampa.Risorsa.Chiave4 = "pdf"
        _Stampa.Risorsa.Versione = 999
        Dim d As New Controller.DocumentoController
        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

        Dim Script As New StringBuilder
        Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

        ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "StatisticheCorpo", Script.ToString, True)


    End Sub


End Class