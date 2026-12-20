Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports DocSA = SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports Config = System.Configuration.ConfigurationManager
Imports SAApplication.DataUtility.Serializzazione
Partial Public Class AttivazioneEnte
    Inherits ControlloDocumentoBase

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.AttivazioneEnteController,SAApplication, Version=1.0.0.0"
        End Get
    End Property

    Public Property _AttivazioneEnte() As DocSA.AttivazioneEnte
        Get
            Return LeggiDatiTemporanei(ViewState("_AttivazioneEnte"))
        End Get
        Set(ByVal Value As DocSA.AttivazioneEnte)
            ViewState("_AttivazioneEnte") = SalvaDatiTemporanei(Value)
        End Set
    End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Me.Documento.CodiceStatoDocumento = "1" Then Cmd_Invia.Text = "Attiva ente"

        If Not IsPostBack Then
            Dim IntestazioneDocumento1 As IntestazioneDocumento = DirectCast(Me.Parent.Parent.Parent.FindControl("intestazionedocumento1"), IntestazioneDocumento)
            Dim lbl_anno As GeLabel = DirectCast(IntestazioneDocumento1.FindControl("lbl_anno"), GeLabel)
            Dim txt_anno As GeTextBox = DirectCast(IntestazioneDocumento1.FindControl("txt_anno"), GeTextBox)

            lbl_anno.Visible = False
            txt_anno.Visible = False

            Dim Dm As New SAApplication.DataManager()
            Try
                If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                    Me.Documento = AttivazioneEnteController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                    _AttivazioneEnte = Me.Documento
                Else
                    Me.Documento.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                    Me.Documento.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    Me.Documento.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                    _AttivazioneEnte = Me.Documento
                    _AttivazioneEnte.Persona = New Persona
                End If

                GePersona1.ValoreDB = _AttivazioneEnte.Persona
                If _AttivazioneEnte.CreditoDiServizio.HasValue Then chk_CreditoServizio.Checked = _AttivazioneEnte.CreditoDiServizio
                If _AttivazioneEnte.DataConvenzione.HasValue Then txt_DataConvenzione.Text = _AttivazioneEnte.DataConvenzione.Value.ToShortDateString
                If _AttivazioneEnte.DurataConvenzione.HasValue Then txt_DurataConvenzione.Text = _AttivazioneEnte.DurataConvenzione
                If _AttivazioneEnte.DataScadConvenzione.HasValue Then txt_ScadenzaConvenzione.Text = _AttivazioneEnte.DataScadConvenzione.Value.ToShortDateString
                If _AttivazioneEnte.DataRinnovo.HasValue Then txt_DataRinnovo.Text = _AttivazioneEnte.DataRinnovo.Value.ToShortDateString
                If _AttivazioneEnte.Rinnovo.HasValue Then chk_Rinnovo.Checked = _AttivazioneEnte.Rinnovo


                If Not String.IsNullOrEmpty(_AttivazioneEnte.FirmatarioConvenzione) Then txt_FirmatarioConvenzione.Text = _AttivazioneEnte.FirmatarioConvenzione
                If Not String.IsNullOrEmpty(_AttivazioneEnte.RuoloFirmatarioConvenzione) Then txt_RuoloFirmatarioConvenzione.Text = _AttivazioneEnte.RuoloFirmatarioConvenzione
                If GeSezioneConvenzione.Visible Then
                    StrumentiControllo.RiempiListe(rbl_TipoConvenzione.Items, TipoGenericoController.GetTipiConvenzioni.ToArray, "ID", "DescrizioneTipo", False)
                    If _AttivazioneEnte.TipoConvenzione.ID.HasValue Then
                        rbl_TipoConvenzione.SelectedValue = _AttivazioneEnte.TipoConvenzione.ID
                    Else
                        rbl_TipoConvenzione.SelectedValue = 1
                    End If

                    Dim Servizi As List(Of ServizioAggiuntivo) = ServizioAggiuntivoController.GetServiziAggiuntivi(_AttivazioneEnte.ID, Nothing)
                    ViewState("Servizi") = SalvaDatiTemporanei(Servizi)
                    lv_servizi.DataSource = Servizi
                    lv_servizi.DataBind()

                    Dim Deleghe As List(Of DelegaIncasso) = DelegaIncassoController.GetDelegheIncassi(_AttivazioneEnte.ID, Nothing)
                    ViewState("Deleghe") = SalvaDatiTemporanei(Deleghe)
                    lv_deleghe.DataSource = Deleghe
                    lv_deleghe.DataBind()

                    Dim DocumentazioniAggiuntive As List(Of DocumentazioneAggiuntiva) = DocumentazioneAggiuntivaController.GetDocumentazioniAggiuntive(_AttivazioneEnte.ID, Nothing)
                    ViewState("DocumentazioniAggiuntive") = SalvaDatiTemporanei(DocumentazioniAggiuntive)
                    lv_DocumentazioniAggiuntive.DataSource = DocumentazioniAggiuntive
                    lv_DocumentazioniAggiuntive.DataBind()

                End If

            Catch gex As GretaEasyEccezione
                Me.ManagerErrori.Errori.Push(New Errore("Errore Sistema", gex.Message, gex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Grave))
            Catch ex As Exception
                Me.ManagerErrori.Errori.Push(New Errore("Errore Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Grave))
            Finally
                Dm.Dispose()
            End Try
        End If

    End Sub

    'Public Overrides Sub Elimina(ByVal dm As DataManager)

    '    MyBase.Elimina(dm)

    '    If ManagerErrori.InErrore Then
    '        ScatenaErrore(Nothing)
    '        Return
    '    End If
    '    AttivazioneEnte = Me._Documento

    '    AttivazioneEnte.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
    '    AttivazioneEnte.IDUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID

    '    AttivazioneEnteController.Aggiorna(dm, AttivazioneEnte, False)

    '    For Each S As ServizioAggiuntivo In AttivazioneEnte.ServiziAggiuntivi
    '        S.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
    '        S.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
    '        ServizioAggiuntivoController.Aggiorna(dm, S)
    '    Next
    '    For Each d As DelegaIncasso In AttivazioneEnte.DelegheIncasso
    '        d.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
    '        d.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
    '        DelegaIncassoController.Aggiorna(dm, d)
    '    Next

    'End Sub

    'Private Sub GePopUp1_Si_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GePopUp1.Si_Click
    '    CType(Me.Page, PaginaBase).Elimina()
    'End Sub

    'Private Sub cmd_EliminaPagamento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_EliminaPagamento.Click
    '    GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Conferma
    '    GePopUp1.Messaggio = "Sicuro di voler eliminare il modulo?"
    '    GePopUp1.Mostra()
    'End Sub

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(DM, _SalvaInBozza)

        Dim _A As DocSA.AttivazioneEnte = Me._AttivazioneEnte

        _A.ID = Me.IDDatiDocumento

        _A.Persona = GePersona1.ValoreDB
        _A.IDUtente = Me.IdentitaCorrente.ID

        If ViewState("Servizi") IsNot Nothing Then _A.ServiziAggiuntivi = LeggiDatiTemporanei(ViewState("Servizi"))
        If ViewState("Deleghe") IsNot Nothing Then _A.DelegheIncasso = LeggiDatiTemporanei(ViewState("Deleghe"))
        If ViewState("DocumentazioniAggiuntive") IsNot Nothing Then _A.DocumentazioniAggiuntive = LeggiDatiTemporanei(ViewState("DocumentazioniAggiuntive"))

        _A = AttivazioneEnteController.Aggiorna(DM, _A, _SalvaInBozza)

        If Not _SalvaInBozza AndAlso Me.Documento.CodiceStatoDocumento = "1" Then
            _A = AttivazioneEnteController.AttivaEnte(DM, _A)
        End If

        Me._AttivazioneEnte = _A

        Me.Documento = _AttivazioneEnte
    End Sub

    Private Sub cmd_Salva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Salva.Click
        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=SitEstRic2"
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub

    Protected Sub ValueChangedServizi(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim Servizi As List(Of ServizioAggiuntivo) = LeggiDatiTemporanei(ViewState("Servizi"))
        Try
            Dim _DgItemIndex As Integer = CType(sender.Parent, RepeaterItem).ItemIndex
            Dim _Servizio As ServizioAggiuntivo = Servizi(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Servizio, _control.CampoDB, _control.ValoreDB)
            Servizi(_DgItemIndex) = _Servizio
            ViewState("Servizi") = SalvaDatiTemporanei(Servizi)
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub ValueChangedDeleghe(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim Deleghe As List(Of DelegaIncasso) = LeggiDatiTemporanei(ViewState("Deleghe"))
        Try
            Dim _DgItemIndex As Integer = CType(sender.Parent, RepeaterItem).ItemIndex
            Dim _Delega As DelegaIncasso = Deleghe(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Delega, _control.CampoDB, _control.ValoreDB)
            Deleghe(_DgItemIndex) = _Delega
            ViewState("Deleghe") = SalvaDatiTemporanei(Deleghe)
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub ValueChangedDocumentazioneAggiuntiva(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim DocumentazioniAggiuntive As List(Of DocumentazioneAggiuntiva) = LeggiDatiTemporanei(ViewState("DocumentazioniAggiuntive"))
        Try
            Dim _DgItemIndex As Integer = CType(sender.Parent, RepeaterItem).ItemIndex
            Dim _DocumentazioneAggiuntiva As DocumentazioneAggiuntiva = DocumentazioniAggiuntive(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_DocumentazioneAggiuntiva, _control.CampoDB, _control.ValoreDB)
            DocumentazioniAggiuntive(_DgItemIndex) = _DocumentazioneAggiuntiva
            ViewState("DocumentazioniAggiuntive") = SalvaDatiTemporanei(DocumentazioniAggiuntive)
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _A As DocSA.AttivazioneEnte = Me._AttivazioneEnte
        GestioneOgetti.ScriviProprieta(_A, _control.CampoDB, _control.ValoreDB)
        _AttivazioneEnte = _A
    End Sub


    Private Sub Cmd_Invia_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_Invia.Click
        If Me.IdentitaCorrente.CodRuolo = "Amm" Then
            DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/funzioni/ConfermaAttivazioniEnti.aspx?CodStato=1&CodFun=AttEnte"
        Else
            DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=SitEstRic2"
        End If

        CType(Me.Page, PaginaBase).Salva(False)
    End Sub

End Class