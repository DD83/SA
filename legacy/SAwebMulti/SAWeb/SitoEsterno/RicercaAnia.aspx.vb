Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti

Imports SAApplication.Oggetti.Supporto
Imports SAApplication

Partial Public Class RicercaAnia
    Inherits PaginaBase
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        rp_Moduli.Visible = False
        tbl_testa.Visible = False
    End Sub

    Protected Sub RicercaAnia(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Moduli.Visible = True
        tbl_testa.Visible = True
        Dim ht As New List(Of SqlClient.SqlParameter)
        ht.Add(New SqlClient.SqlParameter("@TargaVeicolo", IIf(String.IsNullOrEmpty(GeTextBox_targa.Text), DBNull.Value, GeTextBox_targa.Text)))
        ht.Add(New SqlClient.SqlParameter("@Numero", DBNull.Value))
        ht.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
        ht.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))

        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaAnia", ht)

        Dim DtTotali As DataTable = DS.Tables(0) 'Totali
        Dim ConteggioModuli As Integer = Integer.Parse(DtTotali.Rows(0)("NumeroRighe")) 'Conteggio
        Dim dtModuli As DataTable = DS.Tables(1) 'Moduli
        Dim DtExport As DataTable = DS.Tables(2) 'Export ania


        If ConteggioModuli = 1 Then
            lbl_msg.Text = "Trovato 1 modulo"
        Else
            lbl_msg.Text = "Trovati <b>" & ConteggioModuli & "</b> moduli"
        End If

        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

        link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

        rp_Moduli.DataSource = dtModuli
        rp_Moduli.DataBind()

        Dm.Dispose()

    End Sub


End Class