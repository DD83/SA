Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni

Partial Public Class Turing
    Inherits PaginaBase

    Private ascx As ControlloDocumentoBase
    Private _MostraTab As Boolean = True
    Dim PremutoStampa As Boolean = False
    Dim _ManagerErrori As New ManagerErrori
    'Dim InInserimento As Boolean = False

    Public Property InInserimento() As Boolean
        Get
            Return ViewState("InInserimento")
        End Get
        Set(ByVal Value As Boolean)
            ViewState("InInserimento") = Value
        End Set
    End Property

    Public Property DataModifica() As Date?
        Get
            Return ViewState("DataModifica")
        End Get
        Set(ByVal Value As Date?)
            ViewState("DataModifica") = Value
        End Set
    End Property
    Public Property DocumentoSalvato() As Boolean
        Get
            Return ViewState("DocumentoSalvato")
        End Get
        Set(ByVal Value As Boolean)
            ViewState("DocumentoSalvato") = Value
        End Set
    End Property
    Public Property MostraTab() As Boolean
        Get
            Return _MostraTab
        End Get
        Set(ByVal Value As Boolean)
            _MostraTab = Value
        End Set
    End Property
    Public Property WorkFlowTuring() As WorkFlow
        Get
            Return LeggiDatiTemporanei(ViewState("WorkFlowTuring"))
        End Get
        Set(ByVal Value As WorkFlow)

            ViewState("WorkFlowTuring") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property TracciaTuring() As Traccia
        Get
            Return LeggiDatiTemporanei(ViewState("TracciaTuring"))
        End Get
        Set(ByVal Value As Traccia)

            ViewState("TracciaTuring") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ModelloDocumentoTuring() As ModelloDocumento
        Get
            Return LeggiDatiTemporanei(ViewState("ModelloDocumentoTuring"))
        End Get
        Set(ByVal Value As ModelloDocumento)

            ViewState("ModelloDocumentoTuring") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property DocumentoTuring() As Documento
        Get
            Return LeggiDatiTemporanei(ViewState("DocumentoTuring"))
            'Return ViewState("DocumentoTuring")
        End Get
        Set(ByVal Value As Documento)
            ViewState("DocumentoTuring") = SalvaDatiTemporanei(Value)
            'ViewState("DocumentoTuring") = Value
        End Set
    End Property
    'Public Property DocumentoTuring() As Documento
    '    Get
    '        Return DeCodificaOggetto(ViewState("DocumentoTuring"))
    '    End Get
    '    Set(ByVal Value As Documento)

    '        ViewState("DocumentoTuring") = CodificaOggetto(Value)
    '    End Set
    'End Property

    Private Property TipoIngresso() As TipiIngresso
        Get
            Return ViewState("TipoIngresso")
        End Get
        Set(ByVal value As TipiIngresso)
            ViewState("TipoIngresso") = value
        End Set
    End Property
    Enum TipiIngresso
        DaWorkFlow
        DaTraccia
        DaDocumento
    End Enum

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Me.TabTuring.Visible = Me.MostraTab
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load





        If Not Page.IsPostBack AndAlso Request.UrlReferrer IsNot Nothing Then
            ViewState("ReferrerUrl") = Request.UrlReferrer.ToString()
        End If


        Dim _IDDatiDocumento As Integer? = Nothing
        'If IsPostBack AndAlso Me.GetPostBackControl IsNot Nothing AndAlso Me.GetPostBackControl.ID = "cmd_Ok" Then Exit Sub
        If DocumentoSalvato Then Exit Sub

        Dim DM As New SAApplication.DataManager()
        Try
            If Not IsPostBack Then

                

                TabPercorsoDoc.Visible = False
                If Request.Params("IDDatiDoc") IsNot Nothing AndAlso IsNumeric(Request.Params("IDDatiDoc")) Then
                    _IDDatiDocumento = CInt(Request.Params("IDDatiDoc"))
                    Me.DocumentoTuring = DocumentoController.getOggetto(DM, Me.IdentitaCorrente.ID, _IDDatiDocumento)
                    Me.ModelloDocumentoTuring = Me.DocumentoTuring.ModelloDocumento
                    GePerDocumento.Tracce = TracciaController.GetListaTracceProcessiDocumento(_IDDatiDocumento)
                    TabPercorsoDoc.Visible = True
                End If
                If Request.Params("IDWF") IsNot Nothing AndAlso IsNumeric(Request.Params("IDWF")) Then
                    InInserimento = True
                    Dim IDTipoWorkFlow As Integer = CInt(Request.Params("IDWF"))
                    Me.WorkFlowTuring = WorkFlowController.getOggetto(Me.IdentitaCorrente.ID, IDTipoWorkFlow, DM)
                    If Me.DocumentoTuring Is Nothing Then
                        Me.DocumentoTuring = New Documento
                    End If
                    TipoIngresso = TipiIngresso.DaWorkFlow
                ElseIf (Request.Params("IDTraccia") IsNot Nothing AndAlso IsNumeric(Request.Params("IDTraccia"))) _
                        Or Request.Params("traccia") IsNot Nothing AndAlso IsNumeric(Request.Params("traccia")) Then
                    'Ricordarsi di togliere la ricerca del parametro traccia, che non viene più utilizzata
                    'nel greta 2.1 Ci sono solo vecchi link in giro....
                    ' A dicembre 2010 si può eliminare
                    Dim _IDTraccia As Integer
                    If Request.Params("IDTraccia") IsNot Nothing Then
                        _IDTraccia = Integer.Parse(Request.Params("IDTraccia"))
                    Else
                        _IDTraccia = Integer.Parse(Request.Params("traccia"))
                    End If


                    Me.TracciaTuring = TracciaController.GetOggetto(DM, Me.IdentitaCorrente.ID, _IDTraccia)
                    Me.WorkFlowTuring = WorkFlowController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.TracciaTuring.WorkFlow.ID)
                    Me.DocumentoTuring = DocumentoController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.TracciaTuring.Documento.ID)
                    Me.ModelloDocumentoTuring = Me.DocumentoTuring.ModelloDocumento
                    'Dim _Documento1 As Documento
                    '_Documento1 = New Documento
                    '_Documento1.ID = Me.TracciaTuring.Documento.ID
                    'Me.DocumentoTuring = _Documento1

                    TipoIngresso = TipiIngresso.DaTraccia

                    GePerDocumento.Tracce = Me.WorkFlowTuring.Tracce
                    TabPercorsoDoc.Visible = True
                Else
                    TipoIngresso = TipiIngresso.DaDocumento
                End If

                If Me.DocumentoTuring.ID.HasValue Then
                    Try
                        DM.BeginTrans()
                        Dim _Logger As New Logger
                        _Logger.IDUtente = Me.IdentitaCorrente.ID
                        _Logger.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Logger.IDOggetto = Me.DocumentoTuring.ID
                        _Logger.Oggetto = Me.ModelloDocumentoTuring.Nome
                        'Proxy
                        '_Logger.IndirizzoIP = HttpContext.Current.Request.UserHostAddress
                        If String.IsNullOrEmpty(Request.ServerVariables("HTTP_X_FORWARDED_FOR")) Then
                            _Logger.IndirizzoIP = Request.ServerVariables("REMOTE_ADDR")
                        Else
                            _Logger.IndirizzoIP = Request.ServerVariables("HTTP_X_FORWARDED_FOR")
                        End If


                        _Logger = LoggerController.Aggiorna(DM, _Logger)
                        DM.CommitTrans()
                    Catch ex As Exception
                        DM.RollbackTrans()
                    End Try
                    
                End If
               

            End If
            Dim _WorkFlow As WorkFlow = Me.WorkFlowTuring
            Dim _Traccia As Traccia = Me.TracciaTuring
            Dim _ModelloDocumento As ModelloDocumento = Me.ModelloDocumentoTuring
            Dim _Documento As Documento = Me.DocumentoTuring
            Dim _CaricaRicerca As Boolean = False
            Me.Sicurezza = New Sicurezza
            Dim _IDPasso As Integer?

            Select Case TipoIngresso
                '######################################
                '# Inizio del workflow
                '#######################################
                Case TipiIngresso.DaWorkFlow
                    Dim _Passo As Passo = _WorkFlow.TipoWorkFlow.Passi.GetFirst()
                    _ModelloDocumento = _Passo.Documento
                    _IDPasso = _Passo.ID
                    If (_Passo.DocumentoEsistente.HasValue AndAlso _Passo.DocumentoEsistente) AndAlso (Request.Params("IDDatiDoc") Is Nothing OrElse Not IsNumeric(Request.Params("IDDatiDoc"))) Then
                        _Documento = New Documento
                        If _Passo.DocumentoEsistente.HasValue AndAlso _Passo.DocumentoEsistente Then
                            _CaricaRicerca = True
                        End If
                    Else
                        _IDDatiDocumento = _Documento.ID
                    End If
                    _Documento.ModelloDocumento = _ModelloDocumento
                    If _ModelloDocumento.Codice <> _Documento.ModelloDocumento.Codice Then Throw New GretaEasyEccezione("Documento non apribile da questo workflow", GretaEasyEccezione.TipiErrore.GENERIC)

                    If _Documento.ID.HasValue Then Me.Stampe = StampaController.GetStampeGenerateStep(_Passo.ID, _Documento.ID, DM)
                    Me.Sicurezza.GenerazioneManuale = (StampaController.GetStampePasso(_Passo.ID, DM).Find(Function(stamp) stamp.Sicurezza.GenerazioneManuale = True) IsNot Nothing)


                    _ModelloDocumento.Sicurezza.Visualizza = True
                    _ModelloDocumento.Sicurezza.Modifica = True
                    Me.Sicurezza.Prosegui = True
                    Me.Sicurezza.SalvaInBozza = True
                    pnl_turing.Titolo = _WorkFlow.TipoWorkFlow.Nome & " - " & _Passo.Nome

                    '######################################
                    '# Continuazione del workflow
                    '#######################################
                Case TipiIngresso.DaTraccia
                    Dim _Passo As Passo = _WorkFlow.TipoWorkFlow.Passi.GetItem(_Traccia.IDPasso.Value)
                    _Traccia.Passo = _Passo
                    _IDPasso = _Passo.ID
                    _ModelloDocumento = _Passo.Documento
                    _Documento.ModelloDocumento = _ModelloDocumento
                    Me.Stampe = StampaController.GetStampeGenerateTraccia(DM, _Traccia.ID)
                    ''Se sono una traccia ancora non letta setto la data PresaVisione
                    If Not _Traccia.DataPresaVisione.HasValue Then
                        Try
                            DM.BeginTrans()
                            _Traccia.DataPresaVisione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Traccia.UtentePresaVisione.ID = Me.IdentitaCorrente.ID
                            _Traccia = TracciaController.Aggiorna(DM, _Traccia)
                            If _Traccia.SegnalaLettura Then
                                Dim _Nastro As New NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, _Documento)
                                Dim _Messaggio As New Messaggio
                                _Messaggio.IDOggettoInviante = _Traccia.ID
                                _Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.Nastro
                                _Messaggio.IDUtente = Me.IdentitaCorrente.ID
                                _Messaggio.Mittente.ID = Me.IdentitaCorrente.ID
                                _Messaggio.Committente.ID = Me.IdentitaCorrente.IdCommittente
                                _Messaggio.Spedizioni.Add(_Nastro.AggiungiSpedizione(_Traccia, _Traccia.IDUtente, Spedizione.TipiInvio.Pagina))
                                MessaggioController.Aggiorna(DM, _Messaggio)

                            End If
                            DM.CommitTrans()
                        Catch ex As Exception
                            DM.RollbackTrans()
                            Throw ex
                        End Try

                    End If
                    If _Passo.IdTipoStep = Passo.TipiPasso.Azione Or _Passo.IdTipoStep = Passo.TipiPasso.Conferma Then
                        '' Controllo se sono una traccia già eseguite e se sono una traccia In Visione
                        ''nel qual caso rendo le Sezioni non modificabili e spengo i pulsanti lasciando 
                        ''solamente accceso il pulsante Prosegui per la traccia In visione
                        Dim VisualizzaBottoni As Boolean = (_Traccia.Stato = Traccia.StatiTraccia.Nuova AndAlso _Traccia.TipoTraccia <> Traccia.TipiTraccia.InVisione)
                        _Documento.ModelloDocumento.Sicurezza.Modifica = VisualizzaBottoni
                        If _Passo.IdTipoStep = Passo.TipiPasso.Conferma AndAlso _Traccia.TipoTraccia <> Traccia.TipiTraccia.InVisione Then
                            Panel_conferma.Visible = VisualizzaBottoni
                            Label_conferma.Text = _Passo.Descrizione
                            Cmd_ConfSi.Text = If(String.IsNullOrEmpty(DirectCast(_Passo, Conferma).TestoBottoneSi), "Si", DirectCast(_Passo, Conferma).TestoBottoneSi)
                            Cmd_ConfNo.Text = If(String.IsNullOrEmpty(DirectCast(_Passo, Conferma).TestoBottoneNo), "No", DirectCast(_Passo, Conferma).TestoBottoneNo)
                            Me.Sicurezza.Prosegui = False
                            Me.Sicurezza.SalvaInBozza = False
                        Else
                            Me.Sicurezza.Prosegui = True
                            Me.Sicurezza.SalvaInBozza = VisualizzaBottoni
                        End If

                        If DirectCast(_Passo, Azione).RimandaInVerifica IsNot Nothing Then
                            Me.Sicurezza.Indietro = DirectCast(_Passo, Azione).RimandaInVerifica And VisualizzaBottoni
                        Else
                            Me.Sicurezza.Indietro = False
                        End If

                        Me.Sicurezza.Inoltra = VisualizzaBottoni
                        'Me.Sicurezza.GenerazioneManuale = (Me.Stampe.Find(Function(stamp) stamp.Sicurezza.GenerazioneManuale = True) IsNot Nothing)
                        Me.Sicurezza.GenerazioneManuale = (StampaController.GetStampePasso(_Passo.ID, DM).Find(Function(stamp) stamp.Sicurezza.GenerazioneManuale = True) IsNot Nothing)

                        Me.Sicurezza.Annulla = DirectCast(_Passo, Azione).Annullabile And VisualizzaBottoni
                        Me.Sicurezza.InVisione = VisualizzaBottoni

                    End If

                    pnl_turing.Titolo = _WorkFlow.TipoWorkFlow.Nome & " - " & _Passo.Nome
                    '######################################
                    '# Modifica Documento
                    '#######################################
                Case TipiIngresso.DaDocumento
                    _ModelloDocumento = _Documento.ModelloDocumento
                    Me.Stampe = StampaController.GetStampeGenerateDocumento(_Documento.ID)
                    Me.Sicurezza.GenerazioneManuale = _ModelloDocumento.Sicurezza.GenerazioneManuale
                    Me.Sicurezza.Modifica = _ModelloDocumento.Sicurezza.Modifica
                    Me.Sicurezza.Elimina = _ModelloDocumento.Sicurezza.Elimina
                    pnl_turing.Titolo = _ModelloDocumento.Nome
            End Select

            Me.Title = "Sa - Sicurezza & Ambiente spa &copy; - " & _Documento.ModelloDocumento.Descrizione

            Dim _URL As String = ""
            If _CaricaRicerca Then
                _URL = "../Ricerche/RicercaDocumentiTuring.ascx"
            Else
                _URL = "../Documenti/" & _ModelloDocumento.PathAscx
            End If

            ascx = DirectCast(Me.LoadControl(_URL), ControlloDocumentoBase)
            ascx.IdentitaCorrente = Me.IdentitaCorrente
            If Not IsPostBack AndAlso Not _CaricaRicerca Then
                _Documento = ascx.SettaIDDatiDocumento(_Documento.ID, _ModelloDocumento.Codice)
                _Documento.ModelloDocumento = _ModelloDocumento
                Me.DataModifica = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Documento.IDUtenteOperazione = Me.IdentitaCorrente.ID
            End If

            ascx.Documento = _Documento
            If _IDPasso.HasValue Then ascx.IDPasso = _IDPasso
            If _Traccia IsNot Nothing Then ascx.IDTraccia = _Traccia.ID
            ''Scateno il metodo LeggiSicurezza che lavora sulla sicurezza delle sezioni
            ''la sicurezza del documento è diversa in base a chi sta aprendo il documento
            ''ovvero se sto aprendo il documento in semplice modifica la sicurezza sarà
            ''quella di AutorizzazioniDocumentiSezioni se arriva da un traccia o workflow da AutorizzazioniSezioniDocumentiStep
            If Not _CaricaRicerca Then ascx.LeggiSicurezza(ascx)
            Fascicolo1.IDDatiDocumento = _Documento.ID
            Fascicolo1.StatoDocumento = _Documento.Stato
            Fascicolo1.IdentitaCorrente = Me.IdentitaCorrente
            If _Traccia IsNot Nothing Then
                Fascicolo1.IDTraccia = _Traccia.ID
            ElseIf TipoIngresso = TipiIngresso.DaWorkFlow Then
                Fascicolo1.IDStep = _IDPasso
            End If

            Select Case _ModelloDocumento.Codice
                Case "Trasparenza"
                    Fascicolo1.NascondiDocumenti = True
                    'Fascicolo1.NascondiNote = True
                    If Not _ModelloDocumento.Sicurezza.Modifica Then
                        TabFascicolo.Visible = False
                        TabPercorsoDoc.Visible = False
                    End If
            End Select

            ascx.Testata = IntestazioneDocumento1

            TabDocumento.Controls.Add(ascx)
            Me.DocumentoTuring = _Documento
            Me.TracciaTuring = _Traccia
            Me.WorkFlowTuring = _WorkFlow
            Me.ModelloDocumentoTuring = _ModelloDocumento

            'If Request.Params("IDDatiDoc") Is Nothing Then TabFascicolo.Visible = False

        Catch ex As Exception
            _ManagerErrori.Errori.Push(New Errore("Errore di Sistema", If(Me.DocumentoTuring Is Nothing, -1, Me.DocumentoTuring.ID), ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Messaggio = _ManagerErrori.SegnalaErrore()
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        Dim DM As New SAApplication.DataManager
        Dim _WorkFlow As WorkFlow = Me.WorkFlowTuring
        Dim _Traccia As Traccia = Me.TracciaTuring
        Dim _Documento As Documento = Me.DocumentoTuring
        Try
            DM.BeginTrans()
            Dim _DataUltimaOperazione As Date? = Nothing
            Dim Doc As Documento = _Documento
            If _Documento.ID.HasValue Then _DataUltimaOperazione = DocumentoController.getDataOperazione(DM, _Documento.ID)
            If Not _DataUltimaOperazione.HasValue OrElse Me.DataModifica >= _DataUltimaOperazione Then
                _Documento.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                MyBase.Salva(_SalvaInBozza)
                ascx.Salva(DM, _SalvaInBozza)
                Doc = ascx.Documento
            Else
                Me.ManagerErrori.Errori.Push(New Errore("Documento bloccato", "Attenzione! Questo documento è già stato salvato da un altro utente.", Errore.Severity.Info))
            End If

            If Not Me.ManagerErrori.InErrore Then
                Fascicolo1.IDDatiDocumento = ascx.Documento.ID
                Fascicolo1.Salva(DM, _SalvaInBozza)
                If _WorkFlow IsNot Nothing Then
                    Dim _Nastro As NastroController
                    If _Traccia IsNot Nothing Then
                        If Not _SalvaInBozza Then
                            _Nastro = New NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, ascx.Documento)
                            Try
                                _Nastro.ContinuaProcesso(_Traccia, True)
                            Catch gex As GretaEasyEccezione
                                If gex.Message.Contains("Passi Necessari non terminati") Then
                                    Throw New GretaEasyEccezione("Il Passo non potrà esere terminato finchè</br>non verrano terminati tutti i passi precedenti!", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                                Else
                                    Throw gex
                                End If
                            Catch ex As Exception
                                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
                            End Try
                            Doc = _Nastro.Documento
                        End If
                    Else

                        _WorkFlow.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        If _WorkFlow.TipoWorkFlow.TempoMassimo.HasValue AndAlso _WorkFlow.TipoWorkFlow.TempoMassimo > 0 Then
                            _WorkFlow.DataScadenza = DateAdd(DateInterval.Hour, CDbl(_WorkFlow.TipoWorkFlow.TempoMassimo), Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                        End If
                        _WorkFlow.IDUtente = Me.IdentitaCorrente.ID
                        _WorkFlow = WorkFlowController.Aggiorna(DM, _WorkFlow)
                        _Nastro = New NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, ascx.Documento)
                        Try
                            _Nastro.IniziaProcesso(Me.IdentitaCorrente.ID, _SalvaInBozza)
                        Catch gex As GretaEasyEccezione
                            Throw gex
                        Catch ex As Exception
                            Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
                        End Try

                        Doc = _Nastro.Documento
                    End If

                End If
                Doc.Inserito = True
                'Throw New Exception("Pippo")

                DocumentoController.Aggiorna(DM, Doc)

                ascx.PostCommit(DM)
                DM.CommitTrans()

                If Not PremutoStampa Then
                    If String.IsNullOrEmpty(Me.PopUp.Redirect) Then Me.PopUp.Redirect = "~/workflow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Doc.ID.ToString
                    Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                    Me.PopUp.Messaggio = Resources.Common.ltr_ilDocumento & " <b>" & Doc.ModelloDocumento.Nome & "</b>"
                    If Not String.IsNullOrEmpty(Doc.Numero) Then Me.PopUp.Messaggio &= " " & Resources.Common.ltr_numero & " <b>" + Doc.Numero + "/" + Doc.Anno.ToString + "</b>"
                    'Me.PopUp.Messaggio &= String.Format(" rif. <a href='{0}' title='Vai al riferimento' style='text-decoration:underline'>{1}</a>", SAApplication.Utility.Varie.RootApplicazione & "/workflow/Turing.aspx?codfun=turing&IdDatiDoc=" & Doc.ID.ToString, Doc.ID.ToString)
                    Me.PopUp.Messaggio &= " " & Resources.Common.ltl_rif & " <b>" & Doc.ID.ToString & "</b>"
                    Me.PopUp.Messaggio &= "<br /><br /> " & Resources.Common.ltr_salvatoCorrettamente
                    Me.PopUp.Mostra()
                    DocumentoSalvato = True
                    'ViewState("ReferrerUrl") = Me.PopUp.Redirect
                End If
            Else
                'Dim e As New GretaEasyEccezione
                Throw New GretaEasyEccezione(Nothing, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)

            End If


        Catch ex As Exception
            DM.RollbackTrans()
            DocumentoController.RollBackDatiDocumenti()

            If Me.InInserimento Then ascx.Documento.ID = Nothing

            If TypeOf ex Is GretaEasyEccezione AndAlso DirectCast(ex, GretaEasyEccezione).Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then

                If Me.ManagerErrori.InErrore Then
                    For Each _Errore As Errore In Me.ManagerErrori.Errori
                        _Errore.Gravita = Errore.Severity.Info
                    Next
                Else
                    Me.ManagerErrori.Errori.Push(New Errore("Errore", ex.Message, Errore.Severity.Info))
                End If

                Me.PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Else
                Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ascx.Documento.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
                Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            End If
            Me.PopUp.Redirect = ""
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
        Me.DocumentoTuring = _Documento
        Me.TracciaTuring = _Traccia
        Me.WorkFlowTuring = _WorkFlow

        ' Ok_Click(Me, Nothing)
    End Sub



    <System.Web.Services.WebMethod()> _
<System.Web.Script.Services.ScriptMethod()> _
    Public Shared Function AggiornaEvidenza(ByVal ID As Integer, ByVal Evidenza As Boolean) As String
        Dim DM As New SAApplication.DataManager
        Try
            Dim _el As ElementoFascicolo = ElementoFascicoloController.getOggetto(DM, ID)
            _el.Evidenza = Evidenza
            ElementoFascicoloController.Aggiorna(DM, _el)
        Catch ex As Exception
            Throw New Exception("Errore durante l'aggiornamento dell'evidenza")
        Finally
            DM.Dispose()
        End Try
        Return ""

    End Function


    Public Overrides Sub Elimina()
        Dim DM As New SAApplication.DataManager

        Try
            DM.BeginTrans()
            MyBase.Elimina()

            ascx.Elimina(DM)
            Fascicolo1.IDDatiDocumento = ascx.Documento.ID
            Fascicolo1.Salva(DM, False)

            If Not Me.ManagerErrori.InErrore Then
                DM.CommitTrans()
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Il documento <b>" + ascx.Documento.ModelloDocumento.Nome + "</b>"
                If Not String.IsNullOrEmpty(ascx.Documento.Numero) Then Me.PopUp.Messaggio += " numero <b>" + ascx.Documento.Numero + "/" + ascx.Documento.Anno.ToString + "</b> "
                Me.PopUp.Messaggio += " rif. " + ascx.Documento.ID.ToString + "<br /><br /> è stato eliminato."
                Me.PopUp.Mostra()

            Else
                Throw New GretaEasyEccezione(Nothing, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                'MostraErrore(ascx, Nothing)
            End If
        Catch ex As Exception
            DM.RollbackTrans()

            If TypeOf ex Is GretaEasyEccezione AndAlso DirectCast(ex, GretaEasyEccezione).Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                If Not Me.ManagerErrori.InErrore Then Me.ManagerErrori.Errori.Push(New Errore("Errore", ex.Message, Errore.Severity.Info))
                Me.PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Else
                Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ascx.Documento.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
                Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            End If
            Me.PopUp.Mostra()

        Finally
            DM.Dispose()
        End Try
    End Sub

    Public Overrides Function Stampa() As List(Of Stampa)
        Dim DM As New SAApplication.DataManager
        Dim _Stampe As List(Of Stampa) = Nothing
        Dim _Traccia As Traccia = Me.TracciaTuring
        MyBase.Stampa()
        Try
            DM.BeginTrans()
            ascx.Salva(DM, True)
            If _Traccia IsNot Nothing AndAlso (_Traccia.Passo.IdTipoStep = Passo.TipiPasso.Azione _
            OrElse _Traccia.Passo.IdTipoStep = Passo.TipiPasso.Conferma) Then
                _Stampe = StampaController.GetStampeTraccia(_Traccia.ID)
                Dim _StampeDaCreare As List(Of Stampa) = _Stampe.FindAll(Function(_Stm) _Stm.Sicurezza.GenerazioneManuale = True)
                _Stampe = ascx.Stampa(DM, _Stampe)
            ElseIf Me.WorkFlowTuring IsNot Nothing AndAlso Me.DocumentoTuring.ID.HasValue Then
                Dim _Passo As Passo = Me.WorkFlowTuring.TipoWorkFlow.Passi.GetFirst()
                _Stampe = StampaController.GetStampePasso(_Passo.ID)
                Dim _StampeDaCreare As List(Of Stampa) = _Stampe.FindAll(Function(_Stm) _Stm.Sicurezza.GenerazioneManuale = True)
                _Stampe = ascx.Stampa(DM, _Stampe)
            End If
            DM.CommitTrans()
        Catch ex As Exception
            If DM.GetTransazione IsNot Nothing Then DM.RollbackTrans()
            _ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Messaggio = _ManagerErrori.SegnalaErrore()
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
        Me.TracciaTuring = _Traccia
        Return _Stampe
    End Function
    Protected Overrides Sub On_OkClick(ByVal sender As Object, ByVal e As System.EventArgs)
        MyBase.On_OkClick(sender, e)
        If String.IsNullOrEmpty(Me.PopUp.Redirect) Then
            If ViewState("ReferrerUrl") IsNot Nothing Then
                Response.Redirect(ViewState("ReferrerUrl").ToString())
            End If
        Else
            Response.Redirect(Me.PopUp.Redirect)
        End If
    End Sub

    Public Overrides Sub Inoltra()
        MyBase.Inoltra()
        MPE_Destinatari.Show()
        HF_TipoInvio.Value = Traccia.TipiTraccia.Inoltrata
        chk_AvvisaEseguito.Visible = True
        RicercaDestinatari()
    End Sub
    Public Overrides Sub InviaInVisione()
        MyBase.InviaInVisione()
        MPE_Destinatari.Show()
        HF_TipoInvio.Value = Traccia.TipiTraccia.InVisione
        chk_AvvisaEseguito.Visible = False
        RicercaDestinatari()
    End Sub


    Private Sub Cmd_ConfSi_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_ConfSi.Click
        Dim _Traccia As Traccia = Me.TracciaTuring
        _Traccia.RispostaConferma = True
        Me.TracciaTuring = _Traccia
        Salva(False)
    End Sub

    Private Sub Cmd_ConfNo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_ConfNo.Click
        Dim _Traccia As Traccia = Me.TracciaTuring
        _Traccia.RispostaConferma = False
        Me.TracciaTuring = _Traccia
        Salva(False)
    End Sub
    Public Overrides Sub Indietro()
        MyBase.Indietro()

        MPE_Destinatari.Show()
        HF_TipoInvio.Value = Traccia.TipiTraccia.InVerifica
        chk_AvvisaEseguito.Visible = False
        GV_Destinatari.Visible = False
        lbl_Titolo.Text = "Rimanda indietro"
        txt_Denominazione.Visible = False
        chk_AvvisaEseguito.Visible = False
        ltr_Denominazione.Visible = False

    End Sub



#Region "Spedizione"
    Private IdUtenteDestinatario As Integer = -1
    Public Property ListaUtenti() As List(Of Utente)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaDestinatari"))
        End Get
        Set(ByVal value As List(Of Utente))
            ViewState("IdListaDestinatari") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Protected Sub RicercaDestinatari()
        BindaDestinatari(False)
    End Sub
    Private Sub BindaDestinatari(ByVal UsaListaCaricata As Boolean)
        If Not UsaListaCaricata Then Me.ListaUtenti = UtenteController.ListaUtenti(SicurezzaUtente.IdentitaCorrente.IdCommittente, True, txt_Denominazione.Text, Nothing)

        GV_Destinatari.DataSource = ListaUtenti.ToList
        GV_Destinatari.DataBind()
    End Sub
    Private Sub GV_Destinatari_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV_Destinatari.PageIndexChanging
        GV_Destinatari.PageIndex = e.NewPageIndex
        BindaDestinatari(True)
    End Sub

    Public Sub PulisciRicerca()
        txt_Denominazione.Text = ""
        'Me.Persona = Nothing
        'ViewState("IdListapersone") = Nothing
        'Me.ListaPersone = Nothing
    End Sub

    Private Sub cmd_DestinatariClose_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles cmd_DestinatariClose.Click
        IdUtenteDestinatario = -1
        MPE_Destinatari.Hide()
    End Sub
#End Region

    Private Sub cmd_DestinatariOk_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_DestinatariOk.Click
        'Fai qui qualcosa
        Dim Redirect As String = String.Empty
        Dim DM As SAApplication.DataManager = Nothing
        MPE_Destinatari.Hide()

        Dim _WorkFlow As WorkFlow = Me.WorkFlowTuring
        Dim _Traccia As Traccia = Me.TracciaTuring
        Try
            If GV_Destinatari.Visible Then
                If GV_Destinatari.SelectedRow Is Nothing Then
                    Throw New GretaEasyEccezione("Destinatario necessario", GretaEasyEccezione.TipiErrore.NULL)
                Else
                    IdUtenteDestinatario = CInt(DirectCast(GV_Destinatari.SelectedRow.FindControl("HF_IDUtente"), HiddenField).Value)
                End If
            End If

            DM = New SAApplication.DataManager
            DM.BeginTrans()
            ascx.Salva(DM, True)
            Dim Doc As Documento = ascx.Documento
            Dim Nastro As New NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, Doc)

            If IsNumeric(HF_TipoInvio.Value) Then
                Select Case CInt(HF_TipoInvio.Value)
                    Case Traccia.TipiTraccia.Inoltrata
                        Nastro.InoltraTraccia(IdUtenteDestinatario, _Traccia, chk_AvvisaEseguito.Checked, chk_ConfermaLettura.Checked, txt_NoteAlDestinatario.Text, chk_AggiungiNoteAlleInterne.Checked)
                        Redirect = "~/default.aspx?codfun=AttCorr"
                    Case Traccia.TipiTraccia.InVisione
                        Nastro.InviaInVisione(IdUtenteDestinatario, _Traccia, chk_ConfermaLettura.Checked, txt_NoteAlDestinatario.Text, chk_AggiungiNoteAlleInterne.Checked)
                    Case Traccia.TipiTraccia.InVerifica
                        Dim _Nastro As New NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, ascx.Documento)
                        _Nastro.RimandaInVerifica(DM, _Traccia, chk_ConfermaLettura.Checked, txt_NoteAlDestinatario.Text, chk_AggiungiNoteAlleInterne.Checked)
                        Redirect = "~/default.aspx?codfun=AttCorr"
                End Select
            End If
            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
        Finally
            DM.Dispose()
        End Try
        Me.WorkFlowTuring = _WorkFlow
        Me.TracciaTuring = _Traccia
        If Not String.IsNullOrEmpty(Redirect) Then Response.Redirect(Redirect)

    End Sub



    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        Dim p As SAControl.Componenti.GePannello = DirectCast(Me.Master.FindControl("GePannello_AzioniDisponibili"), SAControl.Componenti.GePannello)
        If p IsNot Nothing Then
            Dim l As SAControl.Controlli.GeLinkButton = p.FindControl("cmd_Prosegui")
            If l IsNot Nothing AndAlso ascx IsNot Nothing Then
                If Not String.IsNullOrEmpty(ascx.TestoConfermaSuProsegui) Then
                    Dim s As String = l.OnClientClick
                    l.OnClientClick = "if (confirm('" & ascx.TestoConfermaSuProsegui & "')){return SingoloClick(this);} else{return false;}"
                Else
                    l.OnClientClick = "return SingoloClick(this);"
                End If
            End If

        End If
    End Sub

    Private Sub Fascicolo1_AddElementoFascicolo(ByVal sender As Object, ByVal Value As SAApplication.Oggetti.Supporto.ElementoFascicolo) Handles Fascicolo1.AddElementoFascicolo
        ascx.ModificaFascicolo(sender, "Add", Value)
    End Sub

    Private Sub Fascicolo1_DeleteElementoFascicolo(ByVal sender As Object, ByVal Value As SAApplication.Oggetti.Supporto.ElementoFascicolo) Handles Fascicolo1.DeleteElementoFascicolo
        ascx.ModificaFascicolo(sender, "Delete", Value)
    End Sub
End Class