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
Imports SAApplication.Oggetti.Supporto.Pratiche.AzioneRichiestaVerbale
Imports SAApplication.Controller.Supporto.Pratica.RichiestaVerbaleIntegraleController

Public Class GestioneRichiestaVerbaleInterna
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


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Dim IdVeicolo As Integer?
        'If Not Request("IdVeicolo") Is Nothing AndAlso IsNumeric(Request("IdVeicolo")) Then IdVeicolo = CInt(Request("IdVeicolo"))

        If Not IsPostBack Then
            prevPage = "~/default.aspx?CodFun=ListeRicVerbInt"  'Request.UrlReferrer.ToString()
            'StrumentiControllo.RiempiListe(ddl_StatoIter.Items, IterLiquidativoController.getStatiIter, False)

            Dim Dm As New SAApplication.DataManager()
            Try
                If Not Request("ID") Is Nothing Then
                    Dim IDDatiDocPratica As Integer? = CInt(Request("ID"))
                    Dim _Pratica As Oggetti.Documenti.Pratica
                    Dim _Proforma As Oggetti.Documenti.Proforma
                    _Pratica = PraticaController.GetOggetto(Dm, -1, IDDatiDocPratica)
                    _Pratica.FornitoriIntervenuti = FornitoreController.GetFornitoriIntervenuti(_Pratica.ID)


                    lbl_NumeroPratica.Text = _Pratica.Numero
                    lbl_DataSinistro.Text = _Pratica.DataCreazione

                    lbl_costoPratica.Text = 0
                    lbl_importoProforma.Text = 0
                    lbl_Totale.Text = 0
                    If _Pratica.IDProforma.HasValue Then
                        _Proforma = ProFormaController.GetOggetto(Dm, -1, _Pratica.IDProforma)
                        lbl_NumeroProforma.Text = _Proforma.Numero
                        lbl_DataProforma.Text = _Proforma.DataDocumento
                        If _Proforma.ImportoTotale.HasValue Then lbl_importoProforma.Text = _Proforma.ImportoTotale
                        lbl_StatoProforma.Text = _Proforma.Stato
                        Dim l As List(Of ImportoLiquidato) = ImportoLiquidatoController.GetImportiLiquidatiProForma(_Proforma.ID, Nothing)
                        If l.Count > 0 Then
                            lbl_Totale.Text = l.FindAll(Function(f) f.ImportoLiquidato.HasValue).Sum(Function(f) f.ImportoLiquidato)
                            Rp_Liquidazioni.DataSource = l.FindAll(Function(f) f.ImportoLiquidato.HasValue AndAlso f.ImportoLiquidato > 0)
                            Rp_Liquidazioni.DataBind()
                        End If
                    End If

                    lbl_comune.Text = _Pratica.Zona.Comune
                    lbl_Indirizzo.Text = _Pratica.Zona.Indirizzo

                    If _Pratica.Costo.HasValue Then lbl_costoPratica.Text += _Pratica.Costo
                    If _Pratica.CostoFornitoriEsterni.HasValue Then lbl_costoPratica.Text += _Pratica.CostoFornitoriEsterni

                    Dim _Corpo As Fornitore = _Pratica.FornitoriIntervenuti.Find(Function(f) f.TipoIntervento.ToLower = "Verbale Integrale".ToLower)
                    If _Corpo IsNot Nothing Then
                        lbl_Corpo.Text = _Corpo.Persona.Denominazione
                        img_contatti.Visible = True
                        hm_contatti.DynamicContextKey = _Corpo.ID
                    End If


                    If Not GestioneOgetti.NothingOrMinValue(_Pratica.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_Pratica.Longitudine) Then
                        'HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", _Pratica.Latitudine.ToString, _Pratica.Longitudine.ToString)
                        HL_apriMappa.NavigateUrl = String.Format("http://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:green%7Clabel:CL%7C{0},{1}&zoom=17&size=400x400&sensor=false", _Pratica.Latitudine.ToString.Replace(",", "."), _Pratica.Longitudine.ToString.Replace(",", "."))
                        HL_apriMappa.Visible = True
                    End If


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


                Dim cmd_RispondiNotificaPersonale As GeLinkButton = DirectCast(e.Item.FindControl("cmd_RispondiNotificaPersonale"), GeLinkButton)
                Dim cmd_ChiudiNotificaPersonale As GeLinkButton = DirectCast(e.Item.FindControl("cmd_ChiudiNotificaPersonale"), GeLinkButton)

                'Dim cmd_AddAzione As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddAzione"), GeLinkButton)
                Dim cmd_AccettaNotifica As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AccettaNotifica"), GeLinkButton)

                Dim img_contatti As Image = DirectCast(e.Item.FindControl("img_contatti"), Image)
                Dim hm_contatti As HoverMenuExtender = DirectCast(e.Item.FindControl("hm_contatti"), HoverMenuExtender)
                Dim lbl_NuovoCorpo As GeLabel = DirectCast(e.Item.FindControl("lbl_NuovoCorpo"), GeLabel)


                'If (_Az.ScadenzaChiusa.HasValue AndAlso _Az.ScadenzaChiusa) OrElse (_Az.InIngresso Is Nothing OrElse Not _Az.InIngresso) Then
                '    cmd_AddAzione.Visible = False
                '    cmd_RispondiNotificaPersonale.Visible = False
                'Else
                '    cmd_AddAzione.Visible = _Az.TipoAzione.Codice = "scadenza"
                '    cmd_RispondiNotificaPersonale.Visible = _Az.TipoAzione.Codice = "notificaPersonale"
                'End If

                If _Az.IDNuovoCorpo.HasValue Then

                    img_contatti.Visible = True
                    hm_contatti.DynamicContextKey = _Az.IDNuovoCorpo
                    Dim _f As Fornitore = FornitoreController.getOggetto(_Az.IDNuovoCorpo)
                    lbl_NuovoCorpo.Text = _f.Persona.Denominazione
                    If _f.Persona.IndirizzoResidenza.ID.HasValue Then
                        _f.Persona.IndirizzoResidenza = IndirizzoController.getOggetto(_f.Persona.IndirizzoResidenza.ID)
                        lbl_NuovoCorpo.Text += " (" & _f.Persona.IndirizzoResidenza.Comune & ")"
                    End If
                End If


                If (_Az.ScadenzaChiusa.HasValue AndAlso _Az.ScadenzaChiusa) OrElse (_Az.InIngresso Is Nothing OrElse Not _Az.InIngresso) Then
                    cmd_AccettaNotifica.Visible = False
                    cmd_RispondiNotificaPersonale.Visible = False
                    cmd_ChiudiNotificaPersonale.Visible = False
                Else
                    cmd_AccettaNotifica.Visible = _Az.IDCausaleRichiestaVerbale.HasValue
                    cmd_RispondiNotificaPersonale.Visible = _Az.TipoAzione.Codice = "notificaPersonale"
                    cmd_ChiudiNotificaPersonale.Visible = _Az.TipoAzione.Codice = "notificaPersonale"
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
    Private Sub rp_Attività_ItemCommand(source As Object, e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rp_Attività.ItemCommand
        Dim Args() As String = e.CommandArgument.ToString.Split("_")
        Dim IDAzione As Integer? = CInt(Args(0))
        Dim _CausaleRichiestaVerbale As CausaleRichiestaVerbale? = Nothing
        If Args.Count = 2 AndAlso IsNumeric(Args(1)) Then _CausaleRichiestaVerbale = CInt(Args(1))

        If e.CommandName = "AccettaNotifica" Then
            Dim dm As New DataManager
            Try
                Dim _az As AzioneRichiestaVerbale = AzioneRichiestaVerbaleController.getOggetto(IDAzione)
                _az.Risorse = AzioneRichiestaVerbaleController.GetRisorse(_az.ID)
                Dim _pratica As Oggetti.Documenti.Pratica = Me.Pratica
                Select Case _CausaleRichiestaVerbale

                    Case CausaleRichiestaVerbale.VerbaleInviato

                        'Cancellato in data 23/04/2012
                        'come di email di Alessio su richiesta di Fabio:
                        'in caso di verbale inviato accettando la notifica non succede nulla!


                        'Try
                        '    dm.BeginTrans()



                        '    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(dm, _pratica.ID).FindAll(Function(f) Not f.DataCancellazione.HasValue)
                        '    Dim ResponsabiliPresuntiPresenti As Boolean = Veicoli.FindAll(Function(f) f.ResponsabilePresunto.HasValue AndAlso f.ResponsabilePresunto.Value).Count > 0
                        '    Dim ResponsabiliCiviliPresenti As Boolean = Veicoli.FindAll(Function(f) f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile.Value).Count > 0

                        '    If Not ResponsabiliPresuntiPresenti AndAlso Not ResponsabiliCiviliPresenti Then
                        '        Throw New Exception("Non sono stati selezionati nè responsabili civili nè responsabili presunti.")
                        '    ElseIf _az.Risorse.Count = 0 Then
                        '        Throw New Exception("Nessun documento è stato allegato dal commerciale.")
                        '    Else
                        '        For Each r As Risorsa In _az.Risorse
                        '            Dim _ef As New ElementoFascicolo
                        '            With _ef
                        '                .Risorsa = r
                        '                .IDDatiDocumento = _pratica.ID
                        '                .IdUtenteCreazione = -1
                        '                .Descrizione = "Verbale integrale"
                        '                .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                        '                .Chiave = "VerbaleIntegrale"
                        '                .Evidenza = True
                        '            End With
                        '            ElementoFascicoloController.Aggiorna(dm, _ef)

                        '        Next
                        '        If Not _pratica.DataAcquisizioneVerbaleIntegrale.HasValue Then
                        '            _pratica.DataAcquisizioneVerbaleIntegrale = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        '            _pratica.IDUtente = Me.IdentitaCorrente.ID
                        '            _pratica = PraticaController.Aggiorna(dm, _pratica)
                        '        End If

                        '        If _pratica.IDProforma.HasValue Then
                        '            Dim _proforma As Oggetti.Documenti.Proforma = ProFormaController.GetOggetto(dm, -1, _pratica.IDProforma)

                        '            Dim ef As List(Of ElementoFascicolo) = FascicoloController.GetElementi(dm, _proforma.IDUtente, _proforma.ID)
                        '            For Each _e As ElementoFascicolo In ef.FindAll(Function(f) Not f.DataCancellazione.HasValue And f.Chiave = "FatturaProforma")
                        '                _e.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        '                _e.IdUtenteCancellazione = -1
                        '                ElementoFascicoloController.Aggiorna(dm, _e)
                        '            Next

                        '            Dim _stampe As New List(Of Stampa)
                        '            Dim s As Stampa

                        '            s = New Stampa
                        '            s.FileStampa = "FatturaProforma.rdlc"
                        '            s.Risorsa.NomeFile = "Fattura proforma "
                        '            s.Stato = "StampaFattura" 'StampaFattura passa nello stato
                        '            _stampe.Add(s)

                        '            StampaFattura(dm, _proforma, _stampe, -1)

                        '            If Not (_pratica.NascondiModuloAllaCompagnia.HasValue AndAlso _pratica.NascondiModuloAllaCompagnia) Then
                        '                For Each _v As Veicolo In Veicoli.FindAll(Function(f) f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile.Value)
                        '                    AzioneIterLiquidativoController.InserisciSuIter(dm, _proforma, _v, "E011", "scadenza", "Documentazione attestante la responsabilità.", False, Nothing, DateAdd(DateInterval.Day, 1, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))))
                        '                Next
                        '            End If

                        '        End If
                        '    End If

                        '    dm.CommitTrans()
                        'Catch ex As Exception
                        '    dm.RollbackTrans()
                        '    Throw ex
                        'End Try


                    Case CausaleRichiestaVerbale.SinistroNonRilevato

                        Dim _v As Oggetti.Supporto.Anagrafica.Fornitore = _pratica.FornitoriIntervenuti.Find(Function(f) Not f.Cancellato AndAlso f.TipoIntervento.ToLower = "Verbale Integrale".ToLower)
                        If _v IsNot Nothing Then
                            _v.CancellaCollegamentoPraticaFornitore = True
                            _v.IdUtenteCancellazione = Me.IdentitaCorrente.ID
                        End If
                        _pratica.SinistroNonRilevato = True
                        _pratica.IDUtente = Me.IdentitaCorrente.ID
                        _pratica = PraticaController.Aggiorna(dm, _pratica)

                    Case CausaleRichiestaVerbale.CorpoErrato

                        Try
                            dm.BeginTrans()
                            Dim _v As Oggetti.Supporto.Anagrafica.Fornitore = _pratica.FornitoriIntervenuti.Find(Function(f) Not f.Cancellato AndAlso f.TipoIntervento.ToLower = "Verbale Integrale".ToLower)
                            If _v IsNot Nothing Then
                                _v.CancellaCollegamentoPraticaFornitore = True
                                _v.IdUtenteCancellazione = Me.IdentitaCorrente.ID
                            End If

                            If _az.IDNuovoCorpo.HasValue Then
                                Dim _f As Oggetti.Supporto.Anagrafica.Fornitore = FornitoreController.getOggetto(_az.IDNuovoCorpo)
                                _f.IDTipoIntervento = 2
                                _f.IDUtente = Me.IdentitaCorrente.ID
                                _pratica.FornitoriIntervenuti.Add(_f)
                                _pratica.DataRichiestaVerbaleIntegrale = Date.MinValue
                                _pratica.IDUtente = Me.IdentitaCorrente.ID
                                _pratica = PraticaController.Aggiorna(dm, _pratica)
                            Else
                                Throw New Exception("Non è stato selezionato il corpo che ha redatto il verbale in sostituzione di quello attuale. Contattare il commerciale.")
                            End If
                            dm.CommitTrans()
                        Catch ex As Exception
                            dm.RollbackTrans()
                        End Try

                    Case CausaleRichiestaVerbale.Penale
                        _pratica.Penale = True
                        _pratica.IDUtente = Me.IdentitaCorrente.ID
                        _pratica = PraticaController.Aggiorna(dm, _pratica)

                End Select
                _az.ChiudiScadenza = True
                _az.ScadenzaChiusa = True
                _az.NotificaApprovata = True
                _az = AzioneRichiestaVerbaleController.Aggiorna(dm, _az)
                Me.Pratica = _pratica

                DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/Funzioni/ListeRichiesteVerbaleInterna.aspx?CodFun=ListeRicVerbInt"
                DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = "L'azione è stata salvata correttamente."
                DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            Catch ex As Exception
                DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = ex.Message
                DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            Finally
                dm.Dispose()
            End Try
        ElseIf e.CommandName = "ChiudinotificaPersonale" Then

            Dim dm As New DataManager
            Try
                Dim _az As AzioneRichiestaVerbale = AzioneRichiestaVerbaleController.getOggetto(IDAzione)
                _az.ChiudiScadenza = True
                _az.ScadenzaChiusa = True
                _az.NotificaApprovata = True
                _az = AzioneRichiestaVerbaleController.Aggiorna(dm, _az)

                DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/Funzioni/ListeRichiesteVerbaleInterna.aspx?CodFun=ListeRicVerbInt"
                DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = "L'azione è stata salvata correttamente."
                DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            Catch ex As Exception
                DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = ex.Message
                DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            Finally
                dm.Dispose()
            End Try

        Else
            AggiungiAzione(IDAzione, e.CommandName)
        End If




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
    'Private Sub cmd_AddScadenza_Click(sender As Object, e As System.EventArgs) Handles cmd_AddScadenza.Click
    '    AggiungiAzione(Nothing, Nothing, "scadenza")
    'End Sub
    'Private Sub cmd_AddAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_AddAzione.Click
    '    AggiungiAzione(Nothing, Nothing, "attivita")
    'End Sub
    Private Sub cmd_AddNotificaPersonale_Click(sender As Object, e As EventArgs) Handles cmd_AddNotificaPersonale.Click
        AggiungiAzione(Nothing, "notificaPersonale")
    End Sub
    Private Sub AggiungiAzione(IDAzione As Integer?, Tipo As String)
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

            _azione.Attività += " - Riferimento SA " & _Pratica.Numero & " sinistro del " & FormatDateTime(_Pratica.DataCreazione.Value, DateFormat.ShortDate) & vbCrLf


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

    Private Sub StampaFattura(ByVal dm As DataManager, ByVal _ProForma As Oggetti.Documenti.Proforma, ByVal _Lista As List(Of Stampa), ByVal idutenteinserimento As Integer)

        _Lista = ProFormaController.Stampa(dm, _ProForma, _Lista)
        For Each _stampa As Stampa In _Lista
            Try
                _stampa.Risorsa.NomeFile = _stampa.Risorsa.NomeFileSenzaEstensione & _ProForma.Numero.Trim.Replace("/", "_") & "." & _stampa.Risorsa.Estensione
            Catch ex As Exception
                _stampa.Risorsa.NomeFile = _stampa.Risorsa.NomeFileSenzaEstensione & _ProForma.ID & "." & _stampa.Risorsa.Estensione
            End Try
            If _stampa.FileStampa = "FatturaProforma.rdlc" OrElse _
                _stampa.FileStampa = "StimaProforma.rdlc" OrElse _
                _stampa.FileStampa = "LetteraControlloRifiuti.rdlc" Then

                Dim ef As New ElementoFascicolo
                With ef
                    .Chiave = System.IO.Path.GetFileNameWithoutExtension(_stampa.FileStampa)
                    .Risorsa = _stampa.Risorsa
                    .IDDatiDocumento = _ProForma.ID
                    .IdUtenteCreazione = idutenteinserimento
                    .IDUtente = idutenteinserimento
                    .Descrizione = _stampa.Risorsa.NomeFile
                    .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                End With
                ElementoFascicoloController.Aggiorna(dm, ef)
            End If
        Next
    End Sub

End Class