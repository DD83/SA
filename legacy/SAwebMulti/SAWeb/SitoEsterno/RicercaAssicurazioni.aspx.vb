Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti

Imports SAApplication.Oggetti.Supporto
Imports SAApplication

Partial Public Class RicercaAssicurazioni
    Inherits PaginaBase



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        
        If Not IsPostBack Then StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True, True)

        rp_Proforma.Visible = False
        tbl_testa.Visible = False

    End Sub

    Protected Sub RicercaProforme(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Proforma.Visible = True
        tbl_testa.Visible = True
        Dim ht As New List(Of SqlClient.SqlParameter)
        ht.Add(New SqlClient.SqlParameter("@NumeroProforma", IIf(String.IsNullOrEmpty(getxt_numeroproforma.Text), DBNull.Value, getxt_numeroproforma.Text)))
        ht.Add(New SqlClient.SqlParameter("@TargaVeicolo", IIf(String.IsNullOrEmpty(GeTextBox_targa.Text), DBNull.Value, GeTextBox_targa.Text)))
        ht.Add(New SqlClient.SqlParameter("@NumeroSinistro", IIf(String.IsNullOrEmpty(txt_NumeroSinistro.Text), DBNull.Value, txt_NumeroSinistro.Text)))
        ht.Add(New SqlClient.SqlParameter("@IdUtenteAssicurazione", SicurezzaUtente.IdentitaCorrente.ID))
        ht.Add(New SqlClient.SqlParameter("@IdRegione", IIf(IsNumeric(ddl_Regione.SelectedValue), ddl_Regione.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@IdProvincia", IIf(IsNumeric(ddl_Provincia.SelectedValue), ddl_Provincia.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@IdComune", IIf(IsNumeric(ddl_Comune.SelectedValue), ddl_Comune.SelectedValue, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@DallaData", IIf(IsDate(txt_DallaData.Text), txt_DallaData.Text, DBNull.Value)))
        ht.Add(New SqlClient.SqlParameter("@AllaData", IIf(IsDate(txt_AllaData.Text), txt_AllaData.Text, DBNull.Value)))


        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaAssicurazioni", ht)

        Dim DtTotali As DataTable = DS.Tables(0) 'Totali
        Dim ConteggioProforme As Integer = Integer.Parse(DtTotali.Rows(0)("NumeroRighe")) 'Conteggio
        Dim dtProforme As DataTable = DS.Tables(1) 'Proforme
        Dim DtExport As DataTable = DS.Tables(2) 'Export
        Dim DtVeicoli As DataTable = DS.Tables(3) 'veicoli
        'Dim DtLiquidazioni As DataTable = DS.Tables(4) 'liquidazioni

        dtProforme.PrimaryKey = New DataColumn() {dtProforme.Columns("IdDatiDocPratica")}
        DS.Relations.Add("PraticheVeicoli", dtProforme.Columns("IdDatiDocPratica"), DtVeicoli.Columns("IdDatiDocPratica"), False)
        'DS.Relations.Add("PraticheLiquidazioni", dtProforme.Columns("IdDatiDocPratica"), DtLiquidazioni.Columns("IdDatiDocPratica"), False)



        


        If ConteggioProforme = 1 Then
            lbl_msg.Text = Resources.Common.ltl_Trovata & " 1 " & Resources.Common.ltl_Proforma.ToLower
        Else
            lbl_msg.Text = Resources.Common.ltl_Trovate & " <b>" & ConteggioProforme & "</b> " & Resources.Common.ltl_Proforme.ToLower
        End If

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        rp_Proforma.DataSource = dtProforme
        rp_Proforma.DataBind()

        Dm.Dispose()

    End Sub


    Private Sub ddl_Regione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Regione.SelectedIndexChanged
        If IsNumeric(ddl_Regione.SelectedValue) Then
            StrumentiControllo.RiempiListe(ddl_Provincia.Items, ZonaController.GetProvince(ddl_Regione.SelectedValue, "", Nothing).ToArray, "IDProvincia", "Provincia", True, True)
        Else
            ddl_Provincia.Items.Clear()
        End If
        ddl_Comune.Items.Clear()
    End Sub

    Private Sub ddl_Provincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Provincia.SelectedIndexChanged
        If IsNumeric(ddl_Provincia.SelectedValue) Then
            StrumentiControllo.RiempiListe(ddl_Comune.Items, ZonaController.GetComuni(ddl_Provincia.SelectedValue, "", Nothing).ToArray, "IDComune", "Comune", True, True)
        Else
            ddl_Comune.Items.Clear()
        End If
    End Sub


End Class