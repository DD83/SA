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
Partial Public Class RicercaPagamenti
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        
        rp_Pagamenti.Visible = False
        tbl_testa.Visible = False


        If Not IsPostBack Then
            Dim TipiFornitori As New List(Of TipoGenerico)
            Dim dm As New SAApplication.DataManager

            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "CLO", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Enti", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Com", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Sup", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Ref", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Agenzia", TipoGenerico.TipiGenerici.Fornitore))

            StrumentiControllo.RiempiListe(rbl_TipoFornitore.Items, TipiFornitori.ToArray, "ID", "DescrizioneTipo", False, True)


            Dim dtStati As DataTable = PagamentoController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            StrumentiControllo.RiempiListe(ddl_StatoPagamento.Items, dtStati, True)


        End If
    End Sub
    Protected Sub RicercaPagamenti(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Dm As New SAApplication.DataManager()
        rp_Pagamenti.Visible = True
        tbl_testa.Visible = True

        Dim ht As New List(Of SqlClient.SqlParameter)
        ht.Add(New SqlClient.SqlParameter("@Nominativo", IIf(String.IsNullOrEmpty(getxt_Nominativo.Text), DBNull.Value, getxt_Nominativo.Text)))
        ht.Add(New SqlClient.SqlParameter("@Regione", IIf(String.IsNullOrEmpty(getxt_regione.Text), DBNull.Value, getxt_regione.Text)))
        ht.Add(New SqlClient.SqlParameter("@Provincia", IIf(String.IsNullOrEmpty(getxt_provincia.Text), DBNull.Value, getxt_provincia.Text)))
        ht.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(getxt_comune.Text), DBNull.Value, getxt_comune.Text)))
        ht.Add(New SqlClient.SqlParameter("@Circoscrizione", IIf(String.IsNullOrEmpty(getxt_circoscrizione.Text), DBNull.Value, getxt_circoscrizione.Text)))
        ht.Add(New SqlClient.SqlParameter("@NumeroPagamento", IIf(String.IsNullOrEmpty(txt_numeroPagamento.Text), DBNull.Value, txt_numeroPagamento.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataPagamentoDal", IIf(Not IsDate(txt_DallaData.Text), DBNull.Value, txt_DallaData.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataPagamentoAl", IIf(Not IsDate(txt_AllaData.Text), DBNull.Value, txt_AllaData.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataRiferimentoDal", IIf(Not IsDate(txt_RiferimentoDal.Text), DBNull.Value, txt_RiferimentoDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataRiferimentoAl", IIf(Not IsDate(txt_RiferimentoAl.Text), DBNull.Value, txt_RiferimentoAl.Text)))
        ht.Add(New SqlClient.SqlParameter("@NumeroPratica", IIf(String.IsNullOrEmpty(txt_NumeroPratica.Text), DBNull.Value, txt_NumeroPratica.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(Not IsDate(txt_DataSinistroDal.Text), DBNull.Value, txt_DataSinistroDal.Text)))
        ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(Not IsDate(txt_DataSinistroAL.Text), DBNull.Value, txt_DataSinistroAL.Text)))
        ht.Add(New SqlClient.SqlParameter("@IDTipoFornitore", IIf(String.IsNullOrEmpty(rbl_TipoFornitore.SelectedValue), DBNull.Value, rbl_TipoFornitore.SelectedValue)))
        ht.Add(New SqlClient.SqlParameter("@IdStato", IIf(String.IsNullOrEmpty(ddl_StatoPagamento.SelectedValue), DBNull.Value, ddl_StatoPagamento.SelectedValue)))

        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaPagamenti", ht)
        Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
        Dim dtPagamenti As DataTable = DS.Tables(1) 'Pratica
        Dim DtExport As DataTable = DS.Tables(1) 'Export
        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)
        ViewState("DtExport") = IdViewState

        dtPagamenti.PrimaryKey = New DataColumn() {dtPagamenti.Columns("IDdatiDocumento")}

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = "Trovata 1 pratica"
        Else
            lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
            If ConteggioPratiche > dtPagamenti.Rows.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & dtPagamenti.Rows.Count & "</b>"
            End If
        End If

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        rp_Pagamenti.DataSource = dtPagamenti
        rp_Pagamenti.DataBind()

        Dm.Dispose()

    End Sub
End Class