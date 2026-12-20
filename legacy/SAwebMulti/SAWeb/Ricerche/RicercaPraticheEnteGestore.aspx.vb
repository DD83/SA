Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports DocGreta = SAApplication.Oggetti.Documenti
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
Partial Public Class RicercaPraticheEnteGestore
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        rp_Pratica.Visible = False
        tbl_testa.Visible = False



        If Not IsPostBack Then

            Dim dtStati As DataTable = PraticaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            Dim _EnteGestore As Fornitore = FornitoreController.getOggettoDaUtente(Me.IdentitaCorrente.ID)
            getxt_gestore.ValoreDB = _EnteGestore.Persona.Denominazione
            hf_IDEnte.ValoreDB = _EnteGestore.ID
            StrumentiControllo.RiempiListe(geaddl_StatoPratica.Items, dtStati, True)
            '    RicercaPratica(sender, e)
        End If
    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True
        Dim ht As New Hashtable
        StrumentiControllo.RaccogliParametriWhere(Sez_Pulsanti, ht)
        Dim _arr As Array = PraticaController.RicercaPratiche(Dm, Me.IdentitaCorrente.IdCommittente, Me.IdentitaCorrente.ID, ht, 100)
        Dim _Lista As List(Of DocGreta.Pratica) = _arr(0)

        Dim ConteggioPratiche As Integer = _arr(2)
        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_arr(1))

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = "Trovata 1 pratica"
        Else
            lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
            If ConteggioPratiche > _Lista.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & _Lista.Count & "</b>"
            End If
        End If

        link_export.NavigateUrl = "~/Handler/EsportaExcel.ashx?Id=" & IdViewState


        rp_Pratica.DataSource = _Lista
        rp_Pratica.DataBind()

        Dm.Dispose()

    End Sub

    Private Sub rp_Pratica_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Pratica.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim rp As Repeater = e.Item.FindControl("rp_CLO")
                Dim _Pratica As DocGreta.Pratica = e.Item.DataItem
                If _Pratica.CLO.Count = 0 Then
                    _Pratica.CLO.Add(New InterventoPratica)
                End If
                rp.DataSource = _Pratica.CLO
                rp.DataBind()

        End Select
    End Sub
    Protected Sub rp_CLO_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs)
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item



                Dim _InterventoPratica As InterventoPratica = TryCast(e.Item.DataItem, InterventoPratica)
                If _InterventoPratica IsNot Nothing Then

                    If _InterventoPratica.DataChiamata.HasValue Then
                        If Not _InterventoPratica.DataArrivo.HasValue Then
                            If DateDiff(DateInterval.Minute, _InterventoPratica.DataChiamata.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) >= 30 Then
                                DirectCast(e.Item.FindControl("lbl_CLO2"), System.Web.UI.WebControls.Label).ForeColor = Drawing.Color.Red
                                DirectCast(e.Item.FindControl("lbl_DataChiamata2"), System.Web.UI.WebControls.Label).ForeColor = Drawing.Color.Red
                            End If
                        End If
                    End If
                End If

        End Select

    End Sub


End Class