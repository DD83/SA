Imports SAApplication.Controller.Documenti
Imports DocSA = SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication

Partial Public Class RicercheProforme1
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        

        rp_Proforma.Visible = False
        tbl_testa.Visible = False

        If Not IsPostBack Then
            Dim dm As New DataManager


            Dim dt As DataTable = ProFormaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)

            StrumentiControllo.RiempiListe(geaddl_StatoProforma.Items, dt, True)

            StrumentiControllo.RiempiListe(geaddl_tipologia.Items, TariffarioController.GetTariffari(Oggetti.Documenti.Componenti.Tariffario.Tipologie.TipoIncidente).ToArray, "IdTipoTariffario", "TipoTariffario.Nome", True, False)
            StrumentiControllo.RiempiListe(ddl_Banca.Items, dm.GetDataTable("Select iban,descrizione from conticorrenti order by predefinito desc"), True)
            dm.Dispose()
        End If

    End Sub

    Protected Sub RicercaProforme(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Proforma.Visible = True
        tbl_testa.Visible = True
       Dim ht As New Hashtable
        StrumentiControllo.RaccogliParametriWhere(Sez_Ricerca, ht)

        Dim _arr As Array = ProFormaController.RicercaProforme(Dm, Me.IdentitaCorrente.IdCommittente, Me.IdentitaCorrente.ID, ht, 1000)
        Dim _Lista As List(Of DocSA.Proforma) = _arr(0)

        Dim ConteggioPratiche As Integer = _arr(2)
        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_arr(1))

        Dim ConteggioProforme As Integer = _arr(2)


        If ConteggioProforme = 1 Then
            lbl_msg.Text = Resources.Common.ltl_Trovata & " 1 " & Resources.Common.ltl_Proforma.ToLower
        Else
            lbl_msg.Text = Resources.Common.ltl_Trovate & " <b>" & ConteggioProforme & "</b> " & Resources.Common.ltl_Proforme.ToLower
            If ConteggioProforme > _Lista.Count Then
                lbl_msg.Text += "<br />" & Resources.Common.ltl_Mostrate & " <b>" & _Lista.Count & "</b>"
            End If
        End If


     

        lbl_msg.Text += "<br />"
        lbl_msg.Text += "<br />"
        lbl_msg.Text += Resources.Common.ltl_TotaleImportiProforma & ": <b>" & String.Format("{0:c}", _arr(3)) & "</b><br />"
        lbl_msg.Text += Resources.Common.ltl_TotaleImportiLiquidati & ": <b>" & String.Format("{0:c}", _arr(4)) & "</b><br />"
        lbl_msg.Text += Resources.Common.ltl_TotaleImportiNonLiquidati & ": <b>" & String.Format("{0:c}", _arr(5)) & "</b>"


        link_export.NavigateUrl = "~/Handler/EsportaExcel.ashx?Id=" & IdViewState

        rp_Proforma.DataSource = _Lista
        rp_Proforma.DataBind()

        Dm.Dispose()

    End Sub
    Private Sub rp_Proforma_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Proforma.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim rp As Repeater = e.Item.FindControl("rp_Veicoli")
                Dim _Proforma As DocSA.Proforma = e.Item.DataItem
                If _Proforma.Pratica.Veicoli.Count = 0 Then
                    _Proforma.Pratica.Veicoli.Add(New Veicolo)
                End If
                rp.DataSource = _Proforma.Pratica.Veicoli
                rp.DataBind()
                Dim rp_Liqui As Repeater = e.Item.FindControl("rp_Liqui")

                If _Proforma.Importi.Count = 0 Then
                    _Proforma.Importi.Add(New ImportoLiquidato)
                End If
                rp_Liqui.DataSource = _Proforma.Importi
                rp_Liqui.DataBind()
        End Select
    End Sub
    Private Sub ddl_Banca_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Banca.SelectedIndexChanged
        txt_IBAN.Text = ddl_Banca.SelectedValue
    End Sub
End Class