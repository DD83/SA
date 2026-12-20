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

Public Class GestioneSoft
    Inherits PaginaBase
#Region "Proprietà"
    Private Property IterLiquidativo() As SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo
        Get
            Return ViewState("IterLiquidativo")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo)
            ViewState("IterLiquidativo") = Value
        End Set
    End Property

    Private Property prevPage() As String
        Get
            Return ViewState("prevPage")
        End Get
        Set(ByVal Value As String)
            ViewState("prevPage") = Value
        End Set
    End Property



    Private Property AzioneIterLiquidativo() As SAApplication.Oggetti.Supporto.Pratiche.AzioneIterLiquidativo
        Get
            Dim _azione As AzioneIterLiquidativo = ViewState("AzioneIterLiquidativo")
            If _azione Is Nothing Then
                _azione = New AzioneIterLiquidativo
                _azione.IDIterLiquidativo = Me.IterLiquidativo.ID
                _azione.IDUtente = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
                _azione.UtenteInserimento = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.Persona.Denominazione
                _azione.Veicolo = Me.Veicolo
                _azione.TipoAzione = TipoGenericoController.GetOggetto("notifica", TipoGenerico.TipiGenerici.TipoAzione)
            End If

            Return _azione
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.AzioneIterLiquidativo)
            ViewState("AzioneIterLiquidativo") = Value
        End Set
    End Property

    Public Property Veicolo() As Veicolo
        Get
            Return ViewState("Veicolo")
        End Get
        Set(ByVal Value As Veicolo)
            ViewState("Veicolo") = Value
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

    Private Sub GestioneSoft_Init(sender As Object, e As EventArgs) Handles Me.Init
        'Dim s As HtmlTableCell = DirectCast(Me.Master.FindControl("td_Sinistra"), HtmlTableCell)
        'Dim c As HtmlTableCell = DirectCast(Me.Master.FindControl("td_Centrale"), HtmlTableCell)
        's.Style.Add("display", "none")
        'c.Style.Add("width", "100%")

        DirectCast(Risorsa_Azione.FindControl("cmd_edit"), GeLinkButton).Text = "Aggiungi un allegato..."
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        DirectCast(Me.Master, SAWeb.MasterPage).MostraPannelloDiSinistra = False

        Dim IdVeicolo As Integer?
        If Not Request("IdVeicolo") Is Nothing AndAlso IsNumeric(Request("IdVeicolo")) Then IdVeicolo = CInt(Request("IdVeicolo"))

        If Not IsPostBack Then
            prevPage = "~/SitoEsterno/Soft/ListeProforme.aspx?CodFun=SoftListProf"  'Request.UrlReferrer.ToString()
            StrumentiControllo.RiempiListe(ddl_StatoIter.Items, IterLiquidativoController.getStatiIter, False)

            Dim Dm As New SAApplication.DataManager()
            Try
                If Not Request("ID") Is Nothing Then
                    Dim IDIterLiquidativo As Integer? = CInt(Request("ID"))
                    Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo
                    _IterLiquidativo = IterLiquidativoController.getOggetto(IDIterLiquidativo)

                    lbl_NumeroPratica.Text = _IterLiquidativo.Pratica.Numero
                    lbl_DataSinistro.Text = _IterLiquidativo.Pratica.DataCreazione
                    If _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue Then lbl_DataAcquisizioneVerbale.Text = _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale
                    If _IterLiquidativo.Proforma.ID.HasValue Then
                        lbl_NumeroProforma.Text = _IterLiquidativo.Proforma.Numero
                        lbl_DataProforma.Text = _IterLiquidativo.Proforma.DataDocumento
                        If _IterLiquidativo.Proforma.ImportoTotale.HasValue AndAlso Not _IterLiquidativo.Proforma.CodiceStatoDocumento = "3" Then
                            lbl_importoProforma.Text = _IterLiquidativo.Proforma.ImportoTotale
                        Else
                            ltr_importoProforma.Visible = False
                            lbl_importoProforma.Visible = False
                        End If
                    End If

                    lbl_comune.Text = _IterLiquidativo.Pratica.Zona.Comune
                    lbl_Indirizzo.Text = _IterLiquidativo.Pratica.Zona.Indirizzo


                    If Not GestioneOgetti.NothingOrMinValue(_IterLiquidativo.Pratica.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_IterLiquidativo.Pratica.Longitudine) Then
                        'HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", _IterLiquidativo.Pratica.Latitudine.ToString, _IterLiquidativo.Pratica.Longitudine.ToString)
                        HL_apriMappa.NavigateUrl = String.Format("http://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:green%7Clabel:CL%7C{0},{1}&zoom=17&size=400x400&sensor=false", _IterLiquidativo.Pratica.Latitudine.ToString.Replace(",", "."), _IterLiquidativo.Pratica.Longitudine.ToString.Replace(",", "."))
                        HL_apriMappa.Visible = True
                    End If

                    StrumentiControllo.RiempiListe(ddl_causali.Items, IterLiquidativoController.getCausaliSoft(Nothing), True)

                    Me.IterLiquidativo = _IterLiquidativo

                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, _IterLiquidativo.Pratica.ID)
                    _IterLiquidativo.Pratica.Veicoli = Veicoli

                    rp_Veicoli.DataSource = _IterLiquidativo.Pratica.Veicoli
                    rp_Veicoli.DataBind()
                    Me.Veicolo = Veicoli.Find(Function(f) f.ID.HasValue AndAlso f.ID = IdVeicolo)
                    Dim _us As UtenteSoft = UtenteSoftController.GetOggetto(Me.IdentitaCorrente.ID, Me.Veicolo.IDAssicurazione)
                    If _us IsNot Nothing AndAlso _us.IDStatoIterPredefinito.HasValue AndAlso _us.IDStatoIterPredefinito = -1 Then
                        Sz_Azione.Visible = False
                        cmd_AddNotificaPersonale.Visible = False
                    End If

                    If Me.IterLiquidativo.Proforma.CodiceStatoDocumento = "3" OrElse Me.Veicolo.EscludiDaIter Then
                        Sz_Azione.Visible = False
                        cmd_AddNotificaPersonale.Visible = False
                        ddl_StatoIter.SolaLettura = True

                        Dim l As List(Of ImportoLiquidato) = ImportoLiquidatoController.GetImportiLiquidatiProForma(_IterLiquidativo.Proforma.ID, Nothing)
                        If l.Count > 0 Then
                            Rp_Liquidazioni.DataSource = l.FindAll(Function(f) f.ImportoLiquidato.HasValue AndAlso f.ImportoLiquidato > 0)
                            Rp_Liquidazioni.DataBind()
                        End If


                    End If

                    If Me.Veicolo.IDStatoIter.HasValue Then
                        ddl_StatoIter.SelectedValue = Me.Veicolo.IDStatoIter
                    End If

                    BindaAzioni()

                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = IterLiquidativoController.GetFascicolo(Dm, _IterLiquidativo)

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

        'pROVA DI DEBUG
        Try
            If Not String.IsNullOrWhiteSpace(Me.MpeAttivo) Then MPE_Azione.Show()
        Catch ex As Exception
        End Try

        If (Veicolo.Assicurazione.GestioneSoftInTest.HasValue AndAlso Veicolo.Assicurazione.GestioneSoftInTest) OrElse (Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest.HasValue AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest) Then
            cmd_salvaAzione.Text = "Gestione SOFT in test. Impossibile salvare."
            cmd_salvaAzionePop.Text = "Gestione SOFT in test. Impossibile salvare."

        End If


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
    Private Sub Risorsa_Notifica_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Notifica.RisorsaCaricata
        CaricaRisorse(Risorsa_Notifica, gv_AllegatiNotifica)
    End Sub

    Private Sub CaricaRisorse(ge As GeRisorsaManager, gv As GridView)
        Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo

        _azione.Risorse.Add(ge.ValoreDB)
        ge.ValoreDB = New Risorsa
        Me.AzioneIterLiquidativo = _azione
        BindaAllegati(gv)

    End Sub
    Private Sub BindaAllegati(gv As GridView)
        gv.DataSource = Me.AzioneIterLiquidativo.Risorse.FindAll(Function(All) All.Cancellato = False)
        gv.DataBind()
    End Sub

    Protected Sub gv_Allegati_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) ' Handles gv_AllegatiScadenza.RowCommand
        If e.CommandName = "Cancella" Then
            Dim _Allegati As List(Of Risorsa) = Me.AzioneIterLiquidativo.Risorse
            Dim IndiceRisorsa As Integer = _Allegati.FindIndex(Function(f) f.ID = e.CommandArgument)
            Dim r As Risorsa = _Allegati.Find(Function(f) f.ID = e.CommandArgument)
            r.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            r.IdUtenteCancellazione = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
            Me.AzioneIterLiquidativo.Risorse = _Allegati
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

        Dim _la As List(Of AzioneIterLiquidativo) = Me.IterLiquidativo.Azioni.FindAll(Function(f) f.Veicolo.ID.HasValue _
                                                                                          AndAlso f.Veicolo.ID = Me.Veicolo.ID _
                                                                                          AndAlso Not f.TipoAzione.Codice = "attivita" _
                                                                                          AndAlso (f.TipoAzione.Codice = "notifica" _
                                                                                                   OrElse f.TipoAzione.Codice = "notificaPersonale" _
                                                                                                   OrElse (f.Modello IsNot Nothing _
                                                                                                           AndAlso f.Modello.ID.HasValue _
                                                                                                           ) _
                                                                                                    ) _
                                                                                        )
        'Dim _la As List(Of AzioneIterLiquidativo) = Me.IterLiquidativo.Azioni.FindAll(Function(f) f.Veicolo.ID.HasValue AndAlso f.Veicolo.ID = Me.Veicolo.ID AndAlso Not f.TipoAzione.Codice = "attivita")

        '_la.AddRange(Me.IterLiquidativo.Azioni.FindAll(Function(f) f.Veicolo.ID <> Me.Veicolo.ID _
        '                                                   AndAlso _
        '                                                        (f.Modello.Entrata.HasValue AndAlso f.Modello.Entrata _
        '                                                            OrElse _
        '                                                            f.TipoAzione.Codice = "notifica" _
        '                                                        )
        '                                                   ) _
        '                                               )

        _la.AddRange(Me.IterLiquidativo.Azioni.FindAll(Function(f) f.Veicolo.ID <> Me.Veicolo.ID _
                                                   AndAlso _
                                                        (f.Modello.Entrata.HasValue AndAlso f.Modello.Entrata _
                                                        )
                                                   ) _
                                               )

        _la.ForEach(Sub(_v As AzioneIterLiquidativo) If _v.Veicolo.ID.HasValue Then _v.Veicolo = Me.IterLiquidativo.Pratica.Veicoli.Find(Function(f) f.ID.HasValue AndAlso f.ID = _v.Veicolo.ID))

        rp_Attività.DataSource = _la.OrderByDescending(Function(f) f.DataCreazione)
        rp_Attività.DataBind()
    End Sub
    Private Sub rp_Attività_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Attività.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.Item, ListItemType.AlternatingItem
                Dim hf_id As GeHidden = DirectCast(e.Item.FindControl("hf_id"), GeHidden)
                Dim _Az As AzioneIterLiquidativo = Me.IterLiquidativo.Azioni.Find(Function(f) f.ID = hf_id.Value)


                Dim cmd_AddNotificaPersonale As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddNotificaPersonale"), GeLinkButton)


                If (_Az.ScadenzaChiusa.HasValue AndAlso _Az.ScadenzaChiusa) Then
                    cmd_AddNotificaPersonale.Visible = False
                Else
                    cmd_AddNotificaPersonale.Visible = _Az.TipoAzione.Codice = "notificaPersonale"
                End If



                Dim r As List(Of Risorsa) = Me.IterLiquidativo.Azioni.Find(Function(f) f.ID = hf_id.Value).Risorse

                Dim gv_ListaAllegati As GeGridView = DirectCast(e.Item.FindControl("gv_ListaAllegati"), GeGridView)
                AddHandler gv_ListaAllegati.RowDataBound, New GridViewRowEventHandler(AddressOf gv_ItemDataBound)
                gv_ListaAllegati.DataSource = r
                gv_ListaAllegati.DataBind()

            Case ListItemType.Separator
                Dim tr_sep As HtmlTableRow = CType(e.Item.FindControl("tr_sep"), HtmlTableRow)
                Dim tr_sep1 As HtmlTableRow = CType(e.Item.FindControl("tr_sep1"), HtmlTableRow)
                tr_sep.Visible = Not Me.IterLiquidativo.Azioni(e.Item.ItemIndex + 1).IDScadenzaCollegata.HasValue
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

    Private Sub rp_Veicoli_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Veicoli.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim _Veicolo As Veicolo = DirectCast(e.Item.DataItem, Veicolo)
                Dim _la As List(Of AzioneIterLiquidativo) = Me.IterLiquidativo.Azioni.FindAll(Function(f) f.Veicolo.ID.HasValue AndAlso f.Veicolo.ID = _Veicolo.ID AndAlso f.Modello.ID.HasValue)
                If _la IsNot Nothing AndAlso _la.Count > 0 Then
                    'Dim _a As AzioneIterLiquidativo = _la.Find(Function(f) f.Modello.Entrata.HasValue AndAlso f.Modello.Entrata)
                    Dim _a As AzioneIterLiquidativo = _la.OrderByDescending(Function(f) f.DataCreazione).First
                    If _a IsNot Nothing Then
                        Dim lbl_UltimaComunicazione As GeLabel = DirectCast(e.Item.FindControl("lbl_UltimaComunicazione"), GeLabel)
                        lbl_UltimaComunicazione.Text = _a.Modello.Attività
                        lbl_UltimaComunicazione.ToolTip = _a.Modello.Attività
                    End If
                End If
        End Select

    End Sub
#End Region
#Region "Aggiunta azione"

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
        Dim _azione As New AzioneIterLiquidativo
        _azione.IDUtente = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
        _azione.UtenteInserimento = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.Persona.Denominazione
        _azione.IDIterLiquidativo = Me.IterLiquidativo.ID
        _azione.Veicolo = Veicolo
        If IDAzione.HasValue Then _azione.IDScadenzaCollegata = IDAzione
        _azione.TipoAzione = TipoGenericoController.GetOggetto(Tipo, TipoGenerico.TipiGenerici.TipoAzione)

        Select Case Tipo
            Case "notifica", "notificaPersonale"
                'sp_chekAttività.Visible = IDAzione.HasValue
                _azione.ChiudiScadenza = True

                _azione.DataScadenza = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                MpeAttivo = "MPE_Azione"
        End Select
        Me.AzioneIterLiquidativo = _azione

        MPE_Azione.Show()

    End Sub

#End Region

#Region "Salvataggi"

    Private Sub cmd_annullaAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_annullaAzione.Click
        PulisciPannello(pnl_popupAzione, Risorsa_Azione)
    End Sub
    Private Sub cmd_salvaAzionePop_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaAzionePop.Click
        SalvaAzione(pnl_popupAzione, Risorsa_Azione)
    End Sub


    Private Sub cmd_salvaAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaAzione.Click
        If (ddl_causali.SelectedValue <> "1" AndAlso ddl_causali.SelectedValue <> "5") AndAlso String.IsNullOrWhiteSpace(txt_azione.Text) Then
            cv_1.Visible = True
            cv_1.IsValid = False
            cv_1.Validate()
        ElseIf (Veicolo.Assicurazione.GestioneSoftInTest.HasValue AndAlso Veicolo.Assicurazione.GestioneSoftInTest) OrElse (Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest.HasValue AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest) Then
            cv_3.Visible = True
            cv_3.ValidateEmptyText = True
            cv_3.IsValid = False
            cv_3.Validate()
        Else

            SalvaAzione(Sz_Azione, Risorsa_Azione)
        End If

    End Sub

    Private Sub SalvaAzione(ByVal pannello As Control, Risorsa As GeRisorsaManager)
        Dim AzioneSalvata As Boolean = False
        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo = Me.IterLiquidativo
            Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo
            StrumentiControllo.RiempiOggetto(pannello, _azione)
            _azione.InIngresso = True

            Dim c As CausaleSoft
            If IsNumeric(ddl_causali.SelectedValue) Then
                c = ddl_causali.SelectedValue
                _azione.Attività = vbCrLf & ddl_causali.SelectedItem.Text
                If Not ddl_DettagliCausali.SelectedValue = "" Then _azione.Attività += " - " & ddl_DettagliCausali.SelectedItem.Text
            End If
            _azione.Attività += " - Riferimento SA " & _IterLiquidativo.Pratica.Numero & " sinistro del " & FormatDateTime(_IterLiquidativo.Pratica.DataCreazione.Value, DateFormat.ShortDate) & " veicolo targa " & _azione.Veicolo.Targa & vbCrLf
            If Not String.IsNullOrWhiteSpace(_azione.Veicolo.NumeroSinistro) Then _azione.Attività += " Vs. sinistro n. " & _azione.Veicolo.NumeroSinistro
            _azione.Attività += txt_azione.Text


            If IsNumeric(ddl_causali.SelectedValue) Then

                Select Case c
                    Case CausaleSoft.DispostoPagamento
                        _azione.Modello = ModelloIterLiquidativoController.getOggetto("S001", _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
                        _azione.DataScadenza = DateAdd(DateInterval.Day, 30, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                        For Each v As Veicolo In _IterLiquidativo.Pratica.Veicoli.FindAll(Function(f) f.ID <> _azione.Veicolo.ID)
                            v.EscludiDaIter = True
                            VeicoloController.Aggiorna(dm, v)
                        Next

                    Case CausaleSoft.MancataCopertura
                        _azione.Modello = ModelloIterLiquidativoController.getOggetto("S002", _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
                        _azione.DataScadenza = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                    Case CausaleSoft.DispostoPagamentoParziale
                        _azione.Modello = ModelloIterLiquidativoController.getOggetto("S003", _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
                        _azione.DataScadenza = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                    Case CausaleSoft.Reiezione
                        _azione.Modello = ModelloIterLiquidativoController.getOggetto("S004", _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
                        _azione.DataScadenza = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))


                    Case CausaleSoft.PendenzaIstruttoria
                        _azione.Modello = ModelloIterLiquidativoController.getOggetto("S005", _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
                        _azione.DataScadenza = DateAdd(DateInterval.Day, 120, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                        _azione.InIngresso = False

                End Select

                For Each _a As AzioneIterLiquidativo In _IterLiquidativo.Azioni.FindAll(Function(f) f.TipoAzione.Codice = "notifica" Or f.TipoAzione.Codice = "notificaPersonale")
                    _a.ScadenzaChiusa = True
                    _a = AzioneIterLiquidativoController.Aggiorna(dm, _a)
                Next
            End If

            If _azione.ChiudiScadenza AndAlso _azione.IDScadenzaCollegata.HasValue Then
                Dim _ScadColl As AzioneIterLiquidativo = _IterLiquidativo.Azioni.Find(Function(f) f.ID = _azione.IDScadenzaCollegata)
                _ScadColl.ScadenzaChiusa = True
                AzioneIterLiquidativoController.Aggiorna(dm, _ScadColl)
            End If

            _azione = AzioneIterLiquidativoController.Aggiorna(dm, _azione)

            Dim indice As Integer = 0
            _IterLiquidativo.Azioni.Insert(indice, _azione)

            Me.IterLiquidativo = _IterLiquidativo

            BindaAzioni()
            PulisciPannello(pannello, Risorsa)

            gv_AllegatiAttività.DataBind()

            dm.CommitTrans()

            AzioneSalvata = True

        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try
        If AzioneSalvata Then Response.Redirect(prevPage)
    End Sub

    Private Sub PulisciPannello(ByVal pannello As Control, Risorsa As GeRisorsaManager)
        MPE_Azione.Hide()
        Me.MpeAttivo = Nothing

        Me.AzioneIterLiquidativo = Nothing
        Risorsa.ValoreDB = New Risorsa
        StrumentiControllo.Bindatore(New AzioneIterLiquidativo, pannello)
        StrumentiControllo.PulisciCampi(pannello)
        gv_AllegatiAttività.DataBind()
    End Sub
#End Region

    Private Sub ddl_causali_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_causali.SelectedIndexChanged
        If IsNumeric(ddl_causali.SelectedValue) Then StrumentiControllo.RiempiListe(ddl_DettagliCausali.Items, IterLiquidativoController.getCausaliSoft(ddl_causali.SelectedValue), True)
        ddl_DettagliCausali.Visible = ddl_DettagliCausali.Items.Count > 1
    End Sub

    Private Sub ddl_StatoIter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_StatoIter.SelectedIndexChanged
        Dim _veicolo = Me.Veicolo
        Dim dm As New DataManager
        Try
            If IsNumeric(ddl_StatoIter.SelectedValue) Then
                _veicolo.IDStatoIter = ddl_StatoIter.SelectedValue
            Else
                _veicolo.IDStatoIter = Integer.MinValue
            End If

            _veicolo = VeicoloController.Aggiorna(dm, _veicolo)

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
        Me.Veicolo = _veicolo
    End Sub

    Private Sub cmd_TornaIndietro_Click(sender As Object, e As EventArgs) Handles cmd_TornaIndietro.Click
        Response.Redirect(prevPage)
    End Sub

End Class