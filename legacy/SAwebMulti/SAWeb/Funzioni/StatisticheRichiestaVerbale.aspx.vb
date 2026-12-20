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
Imports SAApplication.Controller.Supporto

Partial Public Class StatisticheRichiestaVerbale
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_StatoProforma.Items, ModelloDocumentoController.getStati(2), True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String = "StatisticheRichiestaVerbale"

        Dim _DS As DataSet = Statistiche.StatisticheRichiestaVerbale(Report, _
                                                             getxt_DataSinistroDal.Text, _
                                                             getxt_DataSinistroAL.Text, _
                                                             txt_Comune.ValoreDB,
                                                             getxt_TipoFornitore.ValoreDB,
                                                             ddl_StatoProforma.ValoreDB,
                                                             getxt_Verbalizzante.Text, _
                                                             Chk_RespCivile.Checked, _
                                                             Chk_NoRespCivile.Checked, _
                                                             Chk_Infragruppo.Checked)

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(0))

        DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        link_export.Visible = True

        '_DS.Tables(0).TableName = "StatisticheRichiestaVerbale_Totali"
        _DS.Tables(0).TableName = "Pratiche"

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

        ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)


    End Sub


End Class