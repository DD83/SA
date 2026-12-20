Imports SAApplication
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAWeb.Componenti
Imports CTRL = SAApplication.Controller
Imports Obj = SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Pratica
Imports Microsoft.Reporting.WinForms
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports AjaxControlToolkit
Imports SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo

Public Class GestioneRichiestaVerbale
    Inherits PaginaBase
#Region "Proprietà"


    Private Property prevPage() As String
        Get
            Return ViewState("prevPage")
        End Get
        Set(ByVal Value As String)
            ViewState("prevPage") = Value
        End Set
    End Property

    Private Property Azioni As List(Of AzioneRichiestaVerbale)
        Get
            Return ViewState("Azioni")
        End Get
        Set(ByVal Value As List(Of AzioneRichiestaVerbale))
            ViewState("Azioni") = Value
        End Set
    End Property

    Private Property AzioneRichiestaVerbale() As SAApplication.Oggetti.Supporto.Pratiche.AzioneRichiestaVerbale
        Get
            Dim _azione As AzioneRichiestaVerbale = ViewState("AzioneRichiestaVerbale")
            If _azione Is Nothing Then
                _azione = New AzioneRichiestaVerbale
                _azione.IDDatiDocPratica = Me.Pratica.ID
                _azione.IDUtente = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
                _azione.UtenteInserimento = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.Persona.Denominazione
                _azione.TipoAzione = TipoGenericoController.GetOggetto("notifica", TipoGenerico.TipiGenerici.TipoAzione)
            End If

            Return _azione
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.AzioneRichiestaVerbale)
            ViewState("AzioneRichiestaVerbale") = Value
        End Set
    End Property

    Public Property Pratica() As Oggetti.Documenti.Pratica
        Get
            Return ViewState("Pratica")
        End Get
        Set(ByVal Value As Oggetti.Documenti.Pratica)
            ViewState("Pratica") = Value
        End Set
    End Property
    Public Property MpeAttivo() As String
        Get
            Return ViewState("Mpe")
        End Get
        Set(ByVal Value As String)
            ViewState("Mpe") = Value
        End Set
    End Property

#End Region

    Private Sub GestioneRichiestaVerbale_Init(sender As Object, e As EventArgs) Handles Me.Init
        DirectCast(Risorsa_Causale.FindControl("cmd_edit"), GeLinkButton).Text = "Aggiungi un allegato..."
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Dim IdVeicolo As Integer?
        'If Not Request("IdVeicolo") Is Nothing AndAlso IsNumeric(Request("IdVeicolo")) Then IdVeicolo = CInt(Request("IdVeicolo"))

        If Not IsPostBack Then
            prevPage = "~/SitoEsterno/ListeRichiesteVerbale.aspx?CodFun=ListeRichVerb"  'Request.UrlReferrer.ToString()
            'StrumentiControllo.RiempiListe(ddl_StatoIter.Items, IterLiquidativoController.getStatiIter, False)

            Dim Dm As New SAApplication.DataManager()
            Try
                If Not Request("ID") Is Nothing Then
                    Dim IDDatiDocPratica As Integer? = CInt(Request("ID"))
                    Dim _Pratica As Oggetti.Documenti.Pratica
                    _Pratica = PraticaController.GetOggetto(Dm, -1, IDDatiDocPratica)
                    _Pratica.FornitoriIntervenuti = FornitoreController.GetFornitoriIntervenuti(_Pratica.ID)

                    AUT_Comune.ContextKey = _Pratica.Zona.IdProvincia
                    AUT_Fornitore.ContextKey = _Pratica.Zona.IdComune & ",PC|PS|PP|PM|VVFF|CFS|GF|CC"


                    lbl_NumeroPratica.Text = _Pratica.Numero
                    lbl_DataSinistro.Text = _Pratica.DataCreazione
                    lbl_comune.Text = _Pratica.Zona.Comune
                    lbl_Indirizzo.Text = _Pratica.Zona.Indirizzo
                    Dim _Corpo As Fornitore = _Pratica.FornitoriIntervenuti.Find(Function(f) f.TipoIntervento.ToLower = "Verbale Integrale".ToLower)
                    If _Corpo IsNot Nothing Then
                        If _Corpo.Persona.IndirizzoResidenza.ID.HasValue Then _Corpo.Persona.IndirizzoResidenza = IndirizzoController.getOggetto(_Corpo.Persona.IndirizzoResidenza.ID)

                        AUT_Comune.ValoreDB = _Corpo.Persona.IndirizzoResidenza.IDComune
                        AUT_Comune.Text = _Corpo.Persona.IndirizzoResidenza.Comune
                        AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",PC|PS|PP|PM|VVFF|CFS|GF|CC"

                        lbl_Corpo.Text = _Corpo.Persona.Denominazione
                        img_contatti.Visible = True
                        hm_contatti.DynamicContextKey = _Corpo.ID
                    End If


                    If Not GestioneOgetti.NothingOrMinValue(_Pratica.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_Pratica.Longitudine) Then
                        'HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", _Pratica.Latitudine.ToString, _Pratica.Longitudine.ToString)
                        HL_apriMappa.NavigateUrl = String.Format("http://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:green%7Clabel:CL%7C{0},{1}&zoom=17&size=400x400&sensor=false", _Pratica.Latitudine.ToString.Replace(",", "."), _Pratica.Longitudine.ToString.Replace(",", "."))
                        HL_apriMappa.Visible = True
                    End If

                    StrumentiControllo.RiempiListe(ddl_causali.Items, AzioneRichiestaVerbaleController.getCausaliRichiesteVerbali(Nothing), True)

                    Me.Pratica = _Pratica

                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, _Pratica.ID)
                    _Pratica.Veicoli = Veicoli

                    rp_Veicoli.DataSource = _Pratica.Veicoli
                    rp_Veicoli.DataBind()

                    Me.Azioni = AzioneRichiestaVerbaleController.GetAzioni(Me.Pratica.ID)

                    BindaAzioni()

                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = AzioneRichiestaVerbaleController.GetFascicolo(Dm, _Pratica)

                    gv_ListaAllegati.DataSource = _Elementi.FindAll(Function(f) (f.Risorsa.RisorsaGrafica AndAlso f.Evidenza.HasValue AndAlso f.Evidenza) Or Not f.Risorsa.RisorsaGrafica)
                    gv_ListaAllegati.DataBind()
                End If


            Catch ex As Exception
                ' Throw ex
                'My.Computer.FileSystem.WriteAllText("c:\temp\AnomaliaSof.log", ex.Message, True)
            Finally
                Dm.Dispose()
            End Try
        End If

        Try
            If Not String.IsNullOrWhiteSpace(Me.MpeAttivo) Then DirectCast(up_generale.FindControl(Me.MpeAttivo), ModalPopupExtender).Show()
        Catch ex As Exception

        End Try
        ''pROVA DI DEBUG
        'Try
        '    If Not String.IsNullOrWhiteSpace(Me.MpeAttivo) Then MPE_Azione.Show()
        'Catch ex As Exception
        'End Try

    End Sub

#Region "Allegati"


    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)
                Dim chk_Star As CheckBox = DirectCast(e.Row.FindControl("chk_Star"), CheckBox)
                If el.ID.HasValue Then chk_Star.Attributes.Add("onclick", "AggiornaStar(" & el.ID & ",this.checked,this)")
                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    Risorsa_Allegata.ValoreDB = el.Risorsa
                End If
        End Select
    End Sub



    Private Sub Risorsa_Causale_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Causale.RisorsaCaricata
        CaricaRisorse(Risorsa_Causale, gv_AllegatiCausale)
    End Sub

    Private Sub Risorsa_Azione_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Azione.RisorsaCaricata
        CaricaRisorse(Risorsa_Azione, gv_AllegatiAttività)
    End Sub
    Private Sub Risorsa_Scadenza_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Scadenza.RisorsaCaricata
        CaricaRisorse(Risorsa_Scadenza, gv_AllegatiScadenza)
    End Sub

    Private Sub Risorsa_Notifica_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Notifica.RisorsaCaricata
        CaricaRisorse(Risorsa_Notifica, gv_AllegatiNotifica)
    End Sub



    Private Sub CaricaRisorse(ge As GeRisorsaManager, gv As GridView)
        Dim _azione As AzioneRichiestaVerbale = Me.AzioneRichiestaVerbale

        _azione.Risorse.Add(ge.ValoreDB)
        ge.ValoreDB = New Risorsa
        Me.AzioneRichiestaVerbale = _azione
        BindaAllegati(gv)

    End Sub
    Private Sub BindaAllegati(gv As GridView)
        gv.DataSource = Me.AzioneRichiestaVerbale.Risorse.FindAll(Function(All) All.Cancellato = False)
        gv.DataBind()
    End Sub

    Protected Sub gv_Allegati_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) ' Handles gv_AllegatiScadenza.RowCommand
        If e.CommandName = "Cancella" Then
            Dim _Allegati As List(Of Risorsa) = Me.AzioneRichiestaVerbale.Risorse
            Dim IndiceRisorsa As Integer = _Allegati.FindIndex(Function(f) f.ID = e.CommandArgument)
            Dim r As Risorsa = _Allegati.Find(Function(f) f.ID = e.CommandArgument)
            r.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            r.IdUtenteCancellazione = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
            Me.AzioneRichiestaVerbale.Risorse = _Allegati
            BindaAllegati(sender)
        End If
    End Sub
    Protected Sub gv_Allegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) ' Handles gv_AllegatiScadenza.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim r As Risorsa = DirectCast(e.Row.DataItem, Risorsa)
                If r.DataCancellazione.HasValue Then
                    e.Row.Visible = False
                Else
                    Dim Risorsa_Allegata As GeRisorsaManager = e.Row.FindControl("Risorsa_Allegata")
                    Dim cmd_RimuoviAllegato As GeLinkButton = e.Row.FindControl("cmd_RimuoviAllegato")
                    Risorsa_Allegata.ValoreDB = r
                    cmd_RimuoviAllegato.CommandArgument = r.ID
                End If
        End Select
    End Sub

#End Region

#Region "Repeater"
    Private Sub BindaAzioni()
        rp_Attività.DataSource = Me.Azioni.OrderByDescending(Function(f) f.DataCreazione)
        rp_Attività.DataBind()
    End Sub
    Private Sub rp_Attività_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Attività.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.Item, ListItemType.AlternatingItem
                Dim hf_id As GeHidden = DirectCast(e.Item.FindControl("hf_id"), GeHidden)
                Dim _Az As AzioneRichiestaVerbale = Me.Azioni.Find(Function(f) f.ID = hf_id.Value)


                Dim cmd_AddNotificaPersonale As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddNotificaPersonale"), GeLinkButton)
                'Dim cmd_AddAzione As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddAzione"), GeLinkButton)

                If (_Az.ScadenzaChiusa.HasValue AndAlso _Az.ScadenzaChiusa) OrElse (_Az.InIngresso IsNot Nothing AndAlso _Az.InIngresso) Then
                    'cmd_AddAzione.Visible = False
                    cmd_AddNotificaPersonale.Visible = False
                Else
                    'cmd_AddAzione.Visible = _Az.TipoAzione.Codice = "scadenza"
                    cmd_AddNotificaPersonale.Visible = _Az.TipoAzione.Codice = "notificaPersonale"
                End If

                Dim r As List(Of Risorsa) = Me.Azioni.Find(Function(f) f.ID = hf_id.Value).Risorse

                Dim gv_ListaAllegati As GeGridView = DirectCast(e.Item.FindControl("gv_ListaAllegati"), GeGridView)
                AddHandler gv_ListaAllegati.RowDataBound, New GridViewRowEventHandler(AddressOf gv_ItemDataBound)
                gv_ListaAllegati.DataSource = r
                gv_ListaAllegati.DataBind()

            Case ListItemType.Separator
                Dim tr_sep As HtmlTableRow = CType(e.Item.FindControl("tr_sep"), HtmlTableRow)
                Dim tr_sep1 As HtmlTableRow = CType(e.Item.FindControl("tr_sep1"), HtmlTableRow)
                tr_sep.Visible = Not Me.Azioni(e.Item.ItemIndex + 1).IDScadenzaCollegata.HasValue
                tr_sep1.Visible = tr_sep.Visible
        End Select
    End Sub
    Protected Sub gv_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Select Case e.Row.RowType

            Case DataControlRowType.DataRow
                Dim r As Risorsa = DirectCast(e.Row.DataItem, Risorsa)
                If r Is Nothing OrElse r.DataCancellazione.HasValue Then
                    e.Row.Visible = False
                Else
                    Dim Risorsa_Allegata As GeRisorsaManager = e.Row.FindControl("Risorsa_Allegata")
                    Risorsa_Allegata.ValoreDB = r
                End If
        End Select
    End Sub

#End Region

#Region "Aggiunta azione"
    Private Sub cmd_AddScadenza_Click(sender As Object, e As System.EventArgs) Handles cmd_AddScadenza.Click
        AggiungiAzione(Nothing, Nothing, "scadenza")
    End Sub
    'Private Sub cmd_AddAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_AddAzione.Click
    '    AggiungiAzione(Nothing, Nothing, "attivita")
    'End Sub
    Private Sub cmd_AddNotificaPersonale_Click(sender As Object, e As EventArgs) Handles cmd_AddNotificaPersonale.Click
        AggiungiAzione(Nothing, Nothing, "notificaPersonale")
    End Sub

    Private Sub rp_Attività_ItemCommand(source As Object, e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rp_Attività.ItemCommand
        Dim Args() As String = e.CommandArgument.ToString.Split("_")
        Dim IDAzione As Integer? = CInt(Args(0))
        Dim IDModello As Integer? = Nothing
        If Args.Count = 2 AndAlso IsNumeric(Args(1)) Then IDModello = CInt(Args(1))

        AggiungiAzione(IDAzione, IDModello, e.CommandName)

    End Sub

    Private Sub AggiungiAzione(IDAzione As Integer?, IDModello As Integer?, Tipo As String)
        Dim _azione As New AzioneRichiestaVerbale
        _azione.IDUtente = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
        _azione.UtenteInserimento = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.Persona.Denominazione
        _azione.IDDatiDocPratica = Me.Pratica.ID
        If IDAzione.HasValue Then _azione.IDScadenzaCollegata = IDAzione
        _azione.TipoAzione = TipoGenericoController.GetOggetto(Tipo, TipoGenerico.TipiGenerici.TipoAzione)


        Select Case Tipo
            Case "attivita"
                MpeAttivo = "MPE_Azione"
                sp_chekAttività.Visible = IDAzione.HasValue
            Case "notifica", "notificaPersonale"
                MpeAttivo = "MPE_Notifica"
                _azione.DataScadenza = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _azione.ChiudiScadenza = True
            Case "scadenza"
                MpeAttivo = "MPE_Scadenza"
        End Select

        Me.AzioneRichiestaVerbale = _azione
        DirectCast(up_generale.FindControl(Me.MpeAttivo), ModalPopupExtender).Show()

    End Sub

#End Region

#Region "Salvataggi"


    Private Sub cmd_annullaAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_annullaAzione.Click
        PulisciPannello(pnl_popupAzione, Risorsa_Azione)
    End Sub
    Private Sub cmd_annullaScadenza_Click(sender As Object, e As System.EventArgs) Handles cmd_annullaScadenza.Click
        PulisciPannello(pnl_popupScadenza, Risorsa_Scadenza)
    End Sub
    Private Sub cmd_annullaNotifica_Click(sender As Object, e As System.EventArgs) Handles cmd_AnnullaNotifica.Click
        PulisciPannello(pnl_popupNotifica, Risorsa_Notifica)
    End Sub
    Private Sub cmd_salvaAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaAzione.Click
        SalvaAzione(pnl_popupAzione, Risorsa_Azione)
    End Sub
    Private Sub cmd_salvaScadenza_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaScadenza.Click
        SalvaAzione(pnl_popupScadenza, Risorsa_Scadenza)
    End Sub
    Private Sub cmd_salvaNotifica_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaNotifica.Click
        SalvaAzione(pnl_popupNotifica, Risorsa_Notifica)
    End Sub

    Private Sub cmd_salvaAzioneCausale_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaAzioneCausale.Click


        If ddl_causali.SelectedIndex = 0 Then

            cv_cau.Visible = True
            cv_cau.IsValid = False
            cv_cau.Validate()

        ElseIf ddl_causali.SelectedValue = "1" AndAlso (Me.AzioneRichiestaVerbale Is Nothing OrElse Me.AzioneRichiestaVerbale.Risorse Is Nothing OrElse Me.AzioneRichiestaVerbale.Risorse.FindAll(Function(All) All.Cancellato = False).Count = 0) Then

            Dim l As GeLinkButton = DirectCast(Risorsa_Causale.FindControl("cmd_edit"), GeLinkButton)
            l.Text = "Allegato obbligatorio..."
            l.ForeColor = Drawing.Color.Red

        ElseIf ddl_causali.SelectedValue = "3" AndAlso (AUT_Fornitore.ValoreDB Is Nothing OrElse Not IsNumeric(AUT_Fornitore.ValoreDB)) Then
            cv_corpo.Visible = True

        ElseIf ddl_causali.SelectedValue = "2" AndAlso String.IsNullOrWhiteSpace(txt_azioneCausale.Text) Then
            cv_1.Visible = True
            cv_1.IsValid = False
            cv_1.Validate()
        Else
            SalvaAzione(Sz_Azione, Risorsa_Azione)
        End If

    End Sub

    Private Sub SalvaAzione(ByVal pannello As Control, Risorsa As GeRisorsaManager)
        Dim AzioneSalvata As Boolean = False
        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            Dim _Pratica As Oggetti.Documenti.Pratica = Me.Pratica
            Dim _Azioni As List(Of AzioneRichiestaVerbale) = Me.Azioni
            Dim _azione As AzioneRichiestaVerbale = Me.AzioneRichiestaVerbale
            StrumentiControllo.RiempiOggetto(pannello, _azione)
            _azione.InIngresso = False

            If pannello.ID = "pnl_popupNotifica" Then
                _azione.InIngresso = True
            End If

            _azione.Attività += " - Riferimento SA " & _Pratica.Numero & " sinistro del " & FormatDateTime(_Pratica.DataCreazione.Value, DateFormat.ShortDate) & vbCrLf

            If pannello.ID = "Sz_Azione" Then

                Dim c As CausaleSoft
                If IsNumeric(ddl_causali.SelectedValue) Then
                    c = ddl_causali.SelectedValue
                    _azione.Attività = vbCrLf & ddl_causali.SelectedItem.Text & " " & vbCrLf
                    'If Not ddl_DettagliCausali.SelectedValue = "" Then _azione.Attività += " - " & ddl_DettagliCausali.SelectedItem.Text
                End If

                _azione.InIngresso = True
                _azione.Attività += txt_azioneCausale.Text


                If IsNumeric(ddl_causali.SelectedValue) Then
                    For Each _a As AzioneRichiestaVerbale In _Azioni.FindAll(Function(f) Not f.ScadenzaChiusa)
                        _a.ScadenzaChiusa = True
                        _a = AzioneRichiestaVerbaleController.Aggiorna(dm, _a)
                    Next
                End If
            End If

            If _azione.ChiudiScadenza AndAlso _azione.IDScadenzaCollegata.HasValue Then
                Dim _ScadColl As AzioneRichiestaVerbale = _Azioni.Find(Function(f) f.ID = _azione.IDScadenzaCollegata)
                _ScadColl.ScadenzaChiusa = True
                AzioneRichiestaVerbaleController.Aggiorna(dm, _ScadColl)
            End If

            _azione = AzioneRichiestaVerbaleController.Aggiorna(dm, _azione)

            Dim indice As Integer = 0
            _Azioni.Insert(indice, _azione)

            Me.Azioni = _Azioni

            BindaAzioni()
            PulisciPannello(pannello, Risorsa)

            gv_AllegatiCausale.DataBind()
            gv_AllegatiScadenza.DataBind()
            gv_AllegatiAttività.DataBind()
            gv_AllegatiNotifica.DataBind()

            dm.CommitTrans()

            AzioneSalvata = True

        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try
        If AzioneSalvata AndAlso pannello.ID = "Sz_Azione" Then Response.Redirect(prevPage)
    End Sub

    Private Sub PulisciPannello(ByVal pannello As Control, Risorsa As GeRisorsaManager)

        If Not String.IsNullOrEmpty(Me.MpeAttivo) Then DirectCast(up_generale.FindControl(Me.MpeAttivo), ModalPopupExtender).Hide()

        Me.MpeAttivo = Nothing

        Me.AzioneRichiestaVerbale = Nothing
        Risorsa.ValoreDB = New Risorsa
        StrumentiControllo.Bindatore(New AzioneRichiestaVerbale, pannello)
        StrumentiControllo.PulisciCampi(pannello)
        gv_AllegatiAttività.DataBind()
        gv_AllegatiScadenza.DataBind()
        gv_AllegatiNotifica.DataBind()

    End Sub

#End Region

    'Private Sub ddl_causali_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_causali.SelectedIndexChanged
    '    If IsNumeric(ddl_causali.SelectedValue) Then StrumentiControllo.RiempiListe(ddl_DettagliCausali.Items, IterLiquidativoController.getCausaliSoft(ddl_causali.SelectedValue), True)
    '    ddl_DettagliCausali.Visible = ddl_DettagliCausali.Items.Count > 1
    'End Sub


    Private Sub cmd_TornaIndietro_Click(sender As Object, e As EventArgs) Handles cmd_TornaIndietro.Click
        Response.Redirect(prevPage)
    End Sub

    Private Sub ddl_causali_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_causali.SelectedIndexChanged
        If ddl_causali.SelectedValue = "3" Then

            Div_CambioCorpo.Style("display") = "block"
            Dim _f As Fornitore = Me.Pratica.FornitoriIntervenuti.Find(Function(f) Not f.Cancellato And f.TipoIntervento = "Verbale Integrale")
            If _f IsNot Nothing Then
                AUT_Fornitore.ValoreDB = _f.ID
                AUT_Fornitore.Text = _f.Persona.Denominazione
                hm_NuovoCorpo.DynamicContextKey = _f.ID
                img_NuovoCorpo.Visible = True
            End If
        End If
    End Sub
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)

        Dim _az As AzioneRichiestaVerbale = Me.AzioneRichiestaVerbale
        Select Case sender.id
            Case "AUT_Comune"
                AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",PC|PS|PP|PM|VVFF|CFS|GF|CC"
                AUT_Fornitore.ValoreDB = Integer.MinValue
                AUT_Fornitore.Text = Nothing

            Case "AUT_Fornitore"

                If AUT_Fornitore.ValoreDB IsNot Nothing AndAlso IsNumeric(AUT_Fornitore.ValoreDB) Then
                    hm_NuovoCorpo.DynamicContextKey = AUT_Fornitore.ValoreDB
                    img_NuovoCorpo.Visible = True
                    cv_corpo.Visible = False
                Else
                    hm_NuovoCorpo.DynamicContextKey = -1
                    img_NuovoCorpo.Visible = False
                    cv_corpo.Visible = True
                    AUT_Fornitore.ValoreDB = Integer.MinValue
                End If
        End Select
        GestioneOgetti.ScriviProprieta(_az, "IDNuovoCorpo", AUT_Fornitore.ValoreDB)
        Me.AzioneRichiestaVerbale = _az

    End Sub
End Class