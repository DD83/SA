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

Partial Public Class PagamentiFattureEnti
    Inherits PaginaBase
    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        
        rp_Pagamenti.Visible = False
        tbl_testa.Visible = False
        If Not IsPostBack Then
            Dim dm As New DataManager
            Dim dt As DataTable = ProFormaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            StrumentiControllo.RiempiListe(geaddl_StatoProforma.Items, dt, True)

            geaddl_StatoProforma.SelectedValue = dt.Select("Stato='Liquidata'")(0)("IDStatodocumento")
            dm.Dispose()
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, DateAdd(DateInterval.Month, 1, PrimoGiornoDelMese))
            txt_DallaData.Text = PrimoGiornoDelMese
            txt_AllaData.Text = UltimoGiornoDelMese
        End If
    End Sub

    Protected Sub RicercaPagamenti(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Dm As New SAApplication.DataManager()
        Try
            rp_Pagamenti.Visible = True
            tbl_testa.Visible = True

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@DataLiquidazioneDal", IIf(Not IsDate(txt_DallaData.Text), DBNull.Value, CDate(txt_DallaData.Text))))
            ht.Add(New SqlClient.SqlParameter("@DataLiquidazioneAl", IIf(Not IsDate(txt_AllaData.Text), DBNull.Value, CDate(txt_AllaData.Text))))
            ht.Add(New SqlClient.SqlParameter("@IdStato", IIf(Not IsNumeric(geaddl_StatoProforma.SelectedValue), DBNull.Value, geaddl_StatoProforma.SelectedValue)))
            ht.Add(New SqlClient.SqlParameter("@Nominativo", IIf(String.IsNullOrEmpty(getxt_Nominativo.Text), DBNull.Value, getxt_Nominativo.Text)))

            Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaPagamentiEnti", ht)
            Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
            Dim dtPagamenti As DataTable = DS.Tables(1) 'Pratica
            Dim DtExport As DataTable = DS.Tables(1) 'Export
            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)
            ViewState("DtExport") = IdViewState


            If ConteggioPratiche = 1 Then
                lbl_msg.Text = "Trovata 1 pratica"
            Else
                lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
                If ConteggioPratiche > dtPagamenti.Rows.Count Then
                    lbl_msg.Text += "<br />Mostrate <b>" & dtPagamenti.Rows.Count & "</b>"
                End If
            End If

            lbl_msg.Text += "<br />"
            lbl_msg.Text += "<br />"
            lbl_msg.Text += "Totale Importi Liquidati: <b>" & String.Format("{0:c}", DS.Tables(0).Rows(0)("TotaleLiquidato")) & "</b><br />"
            lbl_msg.Text += "Totale Importi Maturati: <b>" & String.Format("{0:c}", DS.Tables(0).Rows(0)("TotaleMaturato")) & "</b>"


            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

            rp_Pagamenti.DataSource = dtPagamenti
            rp_Pagamenti.DataBind()
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try


    End Sub
End Class