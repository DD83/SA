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
Partial Public Class StatistichePratiche
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then

            Dim dt As DataTable = PraticaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)

            StrumentiControllo.RiempiListe(geaddl_StatoPratica.Items, dt, True)
            StrumentiControllo.RiempiListe(rbl_TipoIncidente.Items, TariffarioController.GetTariffari(Tariffario.Tipologie.TipoIncidente).ToArray, "IDTipoTariffario", "TipoTariffario.Nome", False, True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String

        If Not String.IsNullOrEmpty(Request.QueryString("CodStampa")) Then
            Report = "StatistichePratiche" & Request.QueryString("CodStampa")

            Dim _DS As DataSet = Statistiche.StatistichePratiche(Report, _
                                                               getxt_circoscrizione.Text, _
                                                               getxt_operatore.Text, _
                                                               getxt_CLO.Text, _
                                                               getxt_FornitoreEsterno.Text, _
                                                               getxt_Commerciale.Text, _
                                                               getxt_referente.Text, _
                                                               getxt_superpartes.Text, _
                                                               getxt_enteconv.Text, _
                                                               getxt_gestore.Text, _
                                                               getxt_regione.Text, _
                                                               getxt_provincia.Text, _
                                                               getxt_comune.Text, _
                                                               getxt_NumeroPratica.Text, _
                                                               getxt_DataSinistroDal.Text, _
                                                               getxt_DataSinistroAL.Text, _
                                                               getxt_DataChiusuraDal.Text, _
                                                               getxt_DataChiusuraAl.Text, _
                                                               getxt_Chiamante.Text, _
                                                               getxt_ModuloSA.Text, _
                                                               getxt_Verbalizzante.Text, _
                                                               geaddl_StatoPratica.SelectedValue, _
                                                               Getxt_DataRichiestaVerbaleDal.Text, _
                                                               Getxt_DataRichiestaVerbaleAl.Text, _
                                                               chk_DataRichiestaVerbaleVuota.Checked, _
                                                               Getxt_DataAcquisizioneVerbaleDal.Text, _
                                                               Getxt_DataAcquisizioneVerbaleAl.Text, _
                                                               chk_DataAcquisizioneVerbaleVuota.Checked, _
                                                               txt_DataAcquisizioneFotoDal.Text, _
                                                               txt_DataAcquisizioneFotoAl.Text, _
                                                               chk_DataAcquisizioneFotoVuota.Checked, _
                                                               chk_ModuloFirmatoSulPosto2.ValoreDB, _
                                                               chk_ConVeicoli.ValoreDB, _
                                                               txt_targa.Text, _
                                                               txt_telaio.Text, _
                                                               chk_DM460.Checked, _
                                                               rbl_TipoIncidente.SelectedValue, _
                                                               Request.QueryString("CodStampa"))



            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(1))
            ViewState("DtExport") = IdViewState

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

            link_export.Visible = True

            _DS.Tables(0).TableName = "StatistichePratiche_Totali"
            _DS.Tables(1).TableName = "StatistichePratiche_Pratiche"
            '_DS.Tables(2).TableName = "StatistichePratiche_Fornitori"
            '_DS.Tables(3).TableName = "StatistichePratiche_FornitoriIntervenuti"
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