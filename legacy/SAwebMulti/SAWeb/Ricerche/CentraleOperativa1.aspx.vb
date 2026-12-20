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

Partial Public Class CentraleOperativa1
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        rp_Pratica.Visible = False
        tbl_testa.Visible = False

        'chk_SegnalazioneFoto.Visible = Not SicurezzaUtente.IdentitaCorrente.CodRuolo = "Op"
        chk_SIC.Visible = Not SicurezzaUtente.IdentitaCorrente.CodRuolo = "Op"

        tr_fatturazione.Visible = Not SicurezzaUtente.IdentitaCorrente.CodRuolo = "Op"


        If Not IsPostBack Then

            Dim dtStati As DataTable = PraticaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            If Not String.IsNullOrEmpty(Request.QueryString("CodStato")) Then
                'Dim dv As DataView = dtStati.DefaultView
                'dv.RowFilter = "Codice='" & Request.QueryString("CodStato") & "'"

                'geaddl_StatoPratica.DataSource = dv
                'geaddl_StatoPratica.DataTextField = "Stato"
                'geaddl_StatoPratica.DataValueField = "IdStatoDocumento"
                'geaddl_StatoPratica.DataBind()

            Else
                StrumentiControllo.RiempiListe(geaddl_StatoPratica.Items, dtStati, True)
            End If

            Dim t As List(Of Tariffario) = TariffarioController.GetTariffari(Tariffario.Tipologie.TipoIncidente)
            StrumentiControllo.RiempiListe(rbl_TipoIncidente.Items, t.ToArray, "IDTipoTariffario", "TipoTariffario.Nome", False, True)
            StrumentiControllo.RiempiListe(ddl_TipiChiamanti.Items, TipoGenericoController.GeListaTipiChiamanti().ToArray, "ID", "DescrizioneTipo", True, True)
            If Not String.IsNullOrEmpty(Request.QueryString("CodStato")) Then
                geaddl_StatoPratica.SelectedIndex = 0
                geaddl_StatoPratica.SolaLettura = True
                If Request.QueryString("CodStato") = "1" Then
                    For Each ta As Tariffario In t
                        If ta.TipoTariffario.Codice = "Nor" Then
                            rbl_TipoIncidente.SelectedValue = ta.IDTipoTariffario
                        End If
                    Next
                End If

                'ALESSIO INIZIO 16/02/2013: serve ad evitare una lista infinita di pratiche chiuse
                If Request.Params("CodFun") = "PraChiuse" Then
                    Dim aetmpDate = DateAdd(DateInterval.Month, -1, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                    Me.getxt_DataSinistroDal.Testo = Day(aetmpDate) & "/" & Month(aetmpDate) & "/" & Year(aetmpDate)
                End If
                'ALESSIO FINE

                RicercaPratica(sender, e)
            End If

            StrumentiControllo.RiempiListe(ddl_StatoAmministrativo.Items, TipoGenericoController.GetStatiAmministrativi().ToArray, "ID", "DescrizioneTipo", True, True)
        End If



    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True
        Dim ht As New Hashtable
        StrumentiControllo.RaccogliParametriWhere(Sez_Pulsanti, ht)
        If Request.Params("CodFun") = "PraAperte" Then
            ht.Add("CodiceStatoIn", "'1','7'")
        ElseIf Request.Params("CodFun") = "PraChiuse" Then
            ht.Add("CodiceStatoIn", "'2'")
        Else

        End If
        Dim _arr As Array = PraticaController.RicercaPratiche(Dm, Me.IdentitaCorrente.IdCommittente, Me.IdentitaCorrente.ID, ht, 1000)
        Dim _Lista As List(Of DocGreta.Pratica) = _arr(0)

        Dim ConteggioPratiche As Integer = _arr(2)

        Try
            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_arr(1))
            link_export.NavigateUrl = "~/Handler/EsportaExcel.ashx?Id=" & IdViewState

        Catch ex As Exception

        End Try

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = Resources.Common.ltl_Trovata & " 1 " & Resources.Common.ltl_Pratica.ToLower
        Else
            lbl_msg.Text = Resources.Common.ltl_Trovate & " <b>" & ConteggioPratiche & "</b> " & Resources.Common.ltl_Pratiche.ToLower
            If ConteggioPratiche > _Lista.Count Then
                lbl_msg.Text += "<br />" & Resources.Common.ltl_Mostrate & " <b>" & _Lista.Count & "</b>"
            End If
        End If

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