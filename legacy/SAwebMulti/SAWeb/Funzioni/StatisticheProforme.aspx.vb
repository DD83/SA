Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication
Partial Public Class StatisticheProforme
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then

            Dim dt As DataTable = ProFormaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            StrumentiControllo.RiempiListe(geaddl_StatoProforma.Items, dt, True)
            StrumentiControllo.RiempiListe(geaddl_tipologia.Items, TariffarioController.GetTariffari(Oggetti.Documenti.Componenti.Tariffario.Tipologie.TipoIncidente).ToArray, "IdTipoTariffario", "TipoTariffario.Nome", True, False)
        End If

    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String

        If Not String.IsNullOrEmpty(Request.QueryString("CodStampa")) Then
            Report = "StatisticheProforme" & Request.QueryString("CodStampa")

            Dim _DS As DataSet = Statistiche.StatisticheProforme(Report, _
                     getxt_NumeroPratica.Text, _
                     getxt_datasinistroDal.Text, _
                     getxt_datasinistroAl.Text, _
                     getxt_CLO.Text, _
                     getxt_regione.Text, _
                     getxt_provincia.Text, _
                     getxt_comune.Text, _
                     getxt_assicurazione.Text, _
                     geaddl_tipologia.SelectedValue, _
                     getxt_numeroproforma.Text, _
                     getxt_dataproformaDal.Text, _
                     getxt_dataproformaAl.Text, _
                     getxt_importoDa.Text, _
                     getxt_importoA.Text, _
                     geaddl_StatoProforma.SelectedValue, _
                     getxt_numerofattura.Text, _
                     getxt_datafattura.Text, _
                     getxt_assicurazioneliquidato.Text, _
                     GeTextBox_targa.Text, _
                     GeTextBox_telaio.Text, _
                     Chk_RespCivile.Checked, _
                     Chk_NoRespCivile.Checked, _
                     txt_gruppo.Text, _
                     Chk_Infragruppo.Checked, _
                     txt_gestore.Text, _
                     txt_Chiamante.Text)

            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(4))
            ViewState("DtExport") = IdViewState

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState
            link_export.Visible = True

            _DS.Tables(0).TableName = "StatisticheProforme_Totali"
            _DS.Tables(1).TableName = "StatisticheProforme_Proforme"
            _DS.Tables(2).TableName = "StatisticheProforme_Liquidazioni"
            _DS.Tables(3).TableName = "StatisticheProforme_Veicoli"
            _DS.Tables(5).TableName = "StatisticheProforme_Parametri"
            _DS.Tables(6).TableName = "StatisticheProforme_ProformeVeicoli"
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

        End If
    End Sub


End Class