Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni
Imports SAControl.Controlli
Imports SAApplication

Public Class MonitorSpedizioni
    Inherits PaginaBase

    Public Property ListaSpedizioni() As List(Of Spedizione)
        Get
            Return ViewState("ListaSpedizioni")
        End Get
        Set(ByVal Value As List(Of Spedizione))
            ViewState("ListaSpedizioni") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If Not IsPostBack Then

        'End If
    End Sub

    Private Sub cmd_mostra_Click(sender As Object, e As System.EventArgs) Handles cmd_mostra.Click
        Dim ht As New Hashtable
        If Not String.IsNullOrEmpty(txt_dataCreazioneDal.Text) Then ht.Add("DataCreazioneDal", txt_dataCreazioneDal.Text)
        If Not String.IsNullOrEmpty(txt_dataCreazioneAl.Text) Then ht.Add("DataCreazioneAl", txt_dataCreazioneAl.Text)
        If Not String.IsNullOrEmpty(txt_Oggetto.Text) Then ht.Add("Oggetto", txt_Oggetto.Text)
        If Not String.IsNullOrEmpty(txt_destinatario.Text) Then ht.Add("Destinatario", txt_destinatario.Text)
        If Not String.IsNullOrEmpty(ddl_TipoInvio.SelectedValue) Then ht.Add("TipoInvio", ddl_TipoInvio.SelectedValue)
        If Not String.IsNullOrEmpty(chk_Spedito.ValoreDB) Then ht.Add("Spedito", Boolean.Parse(chk_Spedito.ValoreDB))

        Dim dm As New SAApplication.DataManager
        Dim Esito As SpedizioneController.EsitoRicercaSpedizioni
        Dim IdViewState As Integer
        Try
            Esito = SpedizioneController.RicercaSpedizioni(dm, ht, 100)
            Me.ListaSpedizioni = Esito.ListaSpedizioni
            Dim DtExport As DataTable = Esito.Datatable
            DtExport.Columns("IDSpedizione").ColumnName = "IdSpedizione" 'For sykl --> csv
            DtExport.Columns.Remove("IDMessaggio")
            DtExport.Columns.Remove("Tentativi")
            DtExport.Columns.Remove("Testo")
            DtExport.Columns.Remove("InviaAllegati")
            DtExport.Columns.Remove("Letto")
            DtExport.Columns.Remove("Link")
            DtExport.Columns.Remove("NomeLottoCityPost")
            DtExport.Columns.Remove("DataInvioACityPost")
            DtExport.Columns.Remove("DataElaborazioneCityPost")
            DtExport.Columns.Remove("VettoreCityPost")
            DtExport.Columns.Remove("ArticoloCityPost")
            DtExport.Columns.Remove("TracerCityPost")
            DtExport.Columns.Remove("MotivoScartoCityPost")
            DtExport.Columns.Remove("DataPostalizzazioneCityPost")
            DtExport.Columns.Remove("ScatolaCityPost")
            DtExport.Columns.Remove("PosizioneNellaScatolaCityPost")
            DtExport.Columns.Remove("StatoSpedizioneCityPost")
            DtExport.Columns.Remove("DataConsegnaCityPost")
            DtExport.Columns.Remove("IDUtenteDestinatario")
            DtExport.Columns.Remove("Manuale")
            DtExport.Columns.Remove("IDTipoOggettoInviante")
            DtExport.Columns.Remove("idRisorsaImmagine")

            'IDSpedizione;
            'Spedito;
            'IDMezzoTrasmissione;
            'DataSpedizione;
            'NumeroSMS;
            'NumeroFax;
            'Errore;
            'Oggetto;
            'UltimoErrore;
            'Titolo;
            'Denominazione;
            'Email;
            'indirizzo;
            'Civico;
            'Cap;
            'Comune;
            'Provincia;
            'DataInserimento;

            IdViewState = DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)
            link_export.Visible = True
            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try

        Binda()
    End Sub

    Private Sub Binda()
        gv_Spedizioni.DataSource = Me.ListaSpedizioni
        gv_Spedizioni.DataBind()
        gv_Spedizioni.PageIndex = 0


    End Sub

    Private Sub gv_Spedizioni_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Spedizioni.PageIndexChanging
        gv_Spedizioni.PageIndex = e.NewPageIndex
        Binda()
    End Sub

    Private Sub gv_Spedizioni_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_Spedizioni.RowCommand
        Dim s As Spedizione = Me.ListaSpedizioni.Find(Function(sp) sp.ID = e.CommandArgument)
        Select Case e.CommandName
            Case "Visualizza"

                Select Case s.TipoInvio
                    Case Spedizione.TipiInvio.Email, _
                        Spedizione.TipiInvio.Sms
                        DirectCast(Me, PaginaBase).PopUp.Mostra("<b>Testo</b><br/><br/>" & s.Testo.Replace(vbCrLf, "<br/>"), Componenti.GePopUp.Tipo.Messaggio)
                    Case Spedizione.TipiInvio.PostaCorriere, _
                         Spedizione.TipiInvio.PostaOrdinaria, _
                         Spedizione.TipiInvio.PostaPrioritaria, _
                         Spedizione.TipiInvio.PostaRaccomandataAR, _
                         Spedizione.TipiInvio.RaccomandataAMano

                    Case Spedizione.TipiInvio.PostaPrioritariaCityPost, _
                         Spedizione.TipiInvio.PostaRaccomandataARCityPost

                    Case Spedizione.TipiInvio.Fax

                End Select
            Case "MostraErrore"
                If Not String.IsNullOrEmpty(s.MotivoScartoCityPost) Then
                    DirectCast(Me, PaginaBase).PopUp.Mostra("<b>Motivo di scarto CityPost</b><br/><br/>" & s.MotivoScartoCityPost, Componenti.GePopUp.Tipo.Errore)
                ElseIf s.Errore AndAlso Not String.IsNullOrEmpty(s.UltimoErrore) Then
                    DirectCast(Me, PaginaBase).PopUp.Mostra(s.UltimoErrore, Componenti.GePopUp.Tipo.Errore)
                End If


        End Select

    End Sub

    Private Sub gv_Spedizioni_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Spedizioni.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim s As Spedizione = e.Row.DataItem
                Dim ltr_indirizzo As GeLiteral = DirectCast(e.Row.FindControl("ltr_indirizzo"), GeLiteral)
                Dim ltr_mezzo As GeLiteral = DirectCast(e.Row.FindControl("ltr_mezzo"), GeLiteral)
                Dim ltr_CityPost As GeLiteral = DirectCast(e.Row.FindControl("ltr_CityPost"), GeLiteral)
                Dim cmd_Visualizza As GeLinkButton = DirectCast(e.Row.FindControl("cmd_Visualizza"), GeLinkButton)
                Dim cmd_MostraErrore As GeLinkButton = DirectCast(e.Row.FindControl("cmd_MostraErrore"), GeLinkButton)
                Dim chk_spedito As GeCheckBox = DirectCast(e.Row.FindControl("chk_spedito"), GeCheckBox)

                Dim cmd_Apri As GeHyperLink = DirectCast(e.Row.FindControl("cmd_Apri"), GeHyperLink)

                Select Case s.TipoInvio
                    Case Spedizione.TipiInvio.Email
                        ltr_indirizzo.Text = s.Email
                    Case Spedizione.TipiInvio.PostaCorriere, _
                         Spedizione.TipiInvio.PostaOrdinaria, _
                         Spedizione.TipiInvio.PostaPrioritaria, _
                         Spedizione.TipiInvio.PostaPrioritariaCityPost, _
                         Spedizione.TipiInvio.PostaRaccomandataAR, _
                         Spedizione.TipiInvio.PostaRaccomandataARCityPost, _
                         Spedizione.TipiInvio.RaccomandataAMano
                        ltr_indirizzo.Text = s.Indirizzo.Testuale
                    Case Spedizione.TipiInvio.Sms
                        ltr_indirizzo.Text = s.NumeroSMS
                    Case Spedizione.TipiInvio.Fax
                        ltr_indirizzo.Text = s.NumeroFax
                End Select

                Select Case s.TipoInvio
                    Case Spedizione.TipiInvio.PostaPrioritariaCityPost
                        ltr_CityPost.Text = String.Format("Invio: {0:d}<br/>Elaborazione: {1:d}",
                                                          s.DataInvioACityPost,
                                                          s.DataElaborazioneCityPost)
                    Case Spedizione.TipiInvio.PostaRaccomandataARCityPost
                        ltr_CityPost.Text = String.Format("Invio: {0:d}<br/>Elaborazione: {1:d}<br/>Tracer: {2}<br/>Consegna: {3:d}",
                                                          s.DataInvioACityPost,
                                                          s.DataElaborazioneCityPost,
                                                          s.TracerCityPost,
                                                          s.DataConsegnaCityPost)

                End Select

                Select Case s.TipoInvio
                    Case Spedizione.TipiInvio.Email : ltr_mezzo.Text = "Email"
                    Case Spedizione.TipiInvio.PostaCorriere : ltr_mezzo.Text = "Corriere"
                    Case Spedizione.TipiInvio.PostaOrdinaria : ltr_mezzo.Text = "Posta ordinaria"
                    Case Spedizione.TipiInvio.PostaPrioritaria : ltr_mezzo.Text = "Posta Prioritaria"
                    Case Spedizione.TipiInvio.PostaPrioritariaCityPost : ltr_mezzo.Text = "Posta Prioritaria CityPost"
                    Case Spedizione.TipiInvio.PostaRaccomandataAR : ltr_mezzo.Text = "Raccomandata AR"
                    Case Spedizione.TipiInvio.PostaRaccomandataARCityPost : ltr_mezzo.Text = "Raccomandata AR CityPost"
                    Case Spedizione.TipiInvio.RaccomandataAMano : ltr_mezzo.Text = "Raccomandata a mano"
                    Case Spedizione.TipiInvio.Sms : ltr_mezzo.Text = "Sms"
                    Case Spedizione.TipiInvio.Fax : ltr_mezzo.Text = "Fax"
                End Select

                cmd_Apri.Visible = False
                cmd_Visualizza.Visible = False
                cmd_MostraErrore.Visible = False

                If s.Allegati.Count > 0 Then
                    cmd_Apri.NavigateUrl = s.Allegati.First.GetUrl
                    cmd_Apri.Visible = True
                End If

                If Not String.IsNullOrEmpty(s.Testo) Then cmd_Visualizza.Visible = True

                If (Not String.IsNullOrEmpty(s.MotivoScartoCityPost)) Or _
                    ((s.Errore.HasValue AndAlso s.Errore.Value) AndAlso Not String.IsNullOrEmpty(s.UltimoErrore)) Then
                    cmd_MostraErrore.Visible = True
                    e.Row.Font.Strikeout = True
                End If

                chk_spedito.Visible = Not cmd_MostraErrore.Visible

        End Select
    End Sub
End Class