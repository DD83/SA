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
Imports SAApplication.Estensioni


Partial Public Class RapportiDiServizio
    Inherits PaginaBase
    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load    
        rp_Pratica.Visible = False
        tbl_testa.Visible = False

        chk_SIC.Visible = Not SicurezzaUtente.IdentitaCorrente.CodRuolo = "Op"

        If Not IsPostBack Then

            StrumentiControllo.RiempiListe(rbl_TipoIncidente.Items, TariffarioController.GetTariffari(Tariffario.Tipologie.TipoIncidente).ToArray, "IDTipoTariffario", "TipoTariffario.Nome", False, True)
            StrumentiControllo.RiempiListe(ddl_StatoAmministrativo.Items, TipoGenericoController.GetStatiAmministrativi().ToArray, "ID", "DescrizioneTipo", True, True)

            Dim dt As DataTable = PraticaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            StrumentiControllo.RiempiListe(geaddl_StatoPratica.Items, dt, True)

        End If

    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True
        Dim ht As New List(Of SqlClient.SqlParameter)
        ht.Add(New SqlClient.SqlParameter("@Circoscrizione", IIf(String.IsNullOrEmpty(getxt_circoscrizione.Text), DBNull.Value, getxt_circoscrizione.Text)))
        ht.Add(New SqlClient.SqlParameter("@Operatore", IIf(String.IsNullOrEmpty(getxt_operatore.Text), DBNull.Value, getxt_operatore.Text)))
        ht.Add(New SqlClient.SqlParameter("@CLO", IIf(String.IsNullOrEmpty(getxt_CLO.Text), DBNull.Value, getxt_CLO.Text)))
        ht.Add(New SqlClient.SqlParameter("@FornitoreEsterno", IIf(String.IsNullOrEmpty(getxt_FornitoreEsterno.Text), DBNull.Value, getxt_FornitoreEsterno.Text)))
        ht.Add(New SqlClient.SqlParameter("@Commerciale", IIf(String.IsNullOrEmpty(getxt_Commerciale.Text), DBNull.Value, getxt_Commerciale.Text)))
        ht.Add(New SqlClient.SqlParameter("@Referente", IIf(String.IsNullOrEmpty(getxt_referente.Text), DBNull.Value, getxt_referente.Text)))
        ht.Add(New SqlClient.SqlParameter("@Superpartes", IIf(String.IsNullOrEmpty(getxt_superpartes.Text), DBNull.Value, getxt_superpartes.Text)))
        ht.Add(New SqlClient.SqlParameter("@EnteConvenzionato", IIf(String.IsNullOrEmpty(getxt_enteconv.Text), DBNull.Value, getxt_enteconv.Text)))
        ht.Add(New SqlClient.SqlParameter("@Gestore", IIf(String.IsNullOrEmpty(getxt_gestore.Text), DBNull.Value, getxt_gestore.Text)))
        ht.Add(New SqlClient.SqlParameter("@Regione", IIf(String.IsNullOrEmpty(getxt_regione.Text), DBNull.Value, getxt_regione.Text)))
        ht.Add(New SqlClient.SqlParameter("@Provincia", IIf(String.IsNullOrEmpty(getxt_provincia.Text), DBNull.Value, getxt_provincia.Text)))
        ht.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(getxt_comune.Text), DBNull.Value, getxt_comune.Text)))
        ht.Add(New SqlClient.SqlParameter("@NumeroPratica", IIf(String.IsNullOrEmpty(getxt_NumeroPratica.Text), DBNull.Value, getxt_NumeroPratica.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.Text), DBNull.Value, getxt_DataSinistroDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.Text), DBNull.Value, getxt_DataSinistroAL.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataChiusuraDal", IIf(String.IsNullOrEmpty(getxt_DataChiusuraDal.Text), DBNull.Value, getxt_DataChiusuraDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataChiusuraAl", IIf(String.IsNullOrEmpty(getxt_DataChiusuraAl.Text), DBNull.Value, getxt_DataChiusuraAl.Text)))
        ht.Add(New SqlClient.SqlParameter("@Chiamante", IIf(String.IsNullOrEmpty(getxt_Chiamante.Text), DBNull.Value, getxt_Chiamante.Text)))
        ht.Add(New SqlClient.SqlParameter("@ModuloSA", IIf(String.IsNullOrEmpty(getxt_ModuloSA.Text), DBNull.Value, getxt_ModuloSA.Text)))
        ht.Add(New SqlClient.SqlParameter("@Verbalizzante", IIf(String.IsNullOrEmpty(getxt_Verbalizzante.Text), DBNull.Value, getxt_Verbalizzante.Text)))
        ht.Add(New SqlClient.SqlParameter("@IdStatoDocumento", IIf(geaddl_StatoPratica.SelectedValue = "", DBNull.Value, geaddl_StatoPratica.SelectedValue)))
        ht.Add(New SqlClient.SqlParameter("@DataAcquisizioneVerbaleDal", IIf(String.IsNullOrEmpty(txt_DataAcquisizioneVerbaleDal.Text), DBNull.Value, txt_DataAcquisizioneVerbaleDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataAcquisizioneVerbaleAl", IIf(String.IsNullOrEmpty(txt_DataAcquisizioneVerbaleAl.Text), DBNull.Value, txt_DataAcquisizioneVerbaleAl.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataRichiestaVerbaleDal", IIf(String.IsNullOrEmpty(txt_DataRichiestaVerbaleDal.Text), DBNull.Value, txt_DataRichiestaVerbaleDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataRichiestaVerbaleAl", IIf(String.IsNullOrEmpty(txt_DataRichiestaVerbaleAl.Text), DBNull.Value, txt_DataRichiestaVerbaleAl.Text)))
        ht.Add(New SqlClient.SqlParameter("@ModuloFirmatoSulPosto", If(IsNothing(chk_ModuloFirmatoSulPosto.ValoreDB), DBNull.Value, chk_ModuloFirmatoSulPosto.ValoreDB.ToBit)))
        ht.Add(New SqlClient.SqlParameter("@DataAcquisizioneFotoDal", IIf(String.IsNullOrEmpty(txt_DataAcquisizioneFotoDal.Text), DBNull.Value, txt_DataAcquisizioneFotoDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataAcquisizioneFotoAl", IIf(String.IsNullOrEmpty(txt_DataAcquisizioneFotoAl.Text), DBNull.Value, txt_DataAcquisizioneFotoAl.Text)))
        ht.Add(New SqlClient.SqlParameter("@ConVeicoli", If(IsNothing(chk_ConVeicoli.ValoreDB), DBNull.Value, chk_ConVeicoli.ValoreDB.tobit)))
        ht.Add(New SqlClient.SqlParameter("@TargaVeicolo", IIf(String.IsNullOrEmpty(txt_targa.Text), DBNull.Value, txt_targa.Text)))
        ht.Add(New SqlClient.SqlParameter("@TelaioVeicolo", IIf(String.IsNullOrEmpty(txt_telaio.Text), DBNull.Value, txt_telaio.Text)))
        ht.Add(New SqlClient.SqlParameter("@DM460", IIf(Not chk_DM460.Checked, DBNull.Value, 1)))
        ht.Add(New SqlClient.SqlParameter("@IDTipoTariffarioTipoIncidente", IIf(rbl_TipoIncidente.SelectedValue = "", DBNull.Value, rbl_TipoIncidente.SelectedValue)))
        ht.Add(New SqlClient.SqlParameter("@SIC", IIf(chk_SIC.ValoreDB = "1", 1, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@NoSic", IIf(chk_SIC.ValoreDB = "0", 1, DBNull.Value)))


        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaRapportiDiServizio", ht)
        Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
        Dim dtPratiche As DataTable = DS.Tables(1) 'Pratica
        Dim dtClo As DataTable = DS.Tables(2) 'CLO
        Dim dtFe As DataTable = DS.Tables(3) 'CLO
        Dim DtExport As DataTable = DS.Tables(4) 'Export
        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)
        ViewState("DtExport") = IdViewState


        dtPratiche.PrimaryKey = New DataColumn() {dtPratiche.Columns("IDdatiDocumento")}
        DS.Relations.Add("FirstToSecond", dtPratiche.Columns("IDdatiDocumento"), dtClo.Columns("IdDatiDocPratica"), False)
        DS.Relations.Add("FirstToForni", dtPratiche.Columns("IDdatiDocumento"), dtFe.Columns("IdDatiDocPratica"), False)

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
End Class