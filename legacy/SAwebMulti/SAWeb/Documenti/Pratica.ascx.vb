Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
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
Imports SAWeb.Componenti
Imports SAApplication.DataUtility.Serializzazione
Imports System.Data.SqlClient
Imports System.IO
Imports System.Xml
Imports SAApplication.Controller.Supporto.Pratica

Partial Public Class Pratica
    Inherits ControlloDocumentoBase

    Dim IDRegione As Integer? = Nothing
    Dim IDProvincia As Integer? = Nothing
    Dim IDComune As Integer? = Nothing
    Dim IDCircoscrizione As Integer? = Nothing
    Dim IDTipoStrada As Integer? = Nothing
    Dim IDStrada As Integer? = Nothing
    Dim IDTratta As Integer? = Nothing
    Dim Direzione As String = ""
    Dim Chilometro As Decimal? = Nothing
    Dim ChiaveMaps As String = Config.AppSettings("Maps")
    Public _Pratica As SAApplication.Oggetti.Documenti.Pratica


    Private Property GeneraStampa() As Boolean
        Get
            Return ViewState("GeneraStampa")
        End Get
        Set(ByVal value As Boolean)
            ViewState("GeneraStampa") = value
        End Set
    End Property

    Private Property GeneraTrasparenza() As Boolean
        Get
            Return ViewState("GeneraTrasparenza")
        End Get
        Set(ByVal value As Boolean)
            ViewState("GeneraTrasparenza") = value
        End Set
    End Property

    Private Property NuovoStato As Dictionary(Of Integer, String)
        Get
            If ViewState("NuovoStato") Is Nothing Then ViewState("NuovoStato") = New Dictionary(Of Integer, String)
            Return ViewState("NuovoStato")
        End Get
        Set(ByVal value As Dictionary(Of Integer, String))
            ViewState("NuovoStato") = value
        End Set
    End Property

    Private Property DataCreazione As Date?
        Get
            Return ViewState("DataCreazione")
        End Get
        Set(ByVal value As Date?)
            ViewState("DataCreazione") = value
        End Set
    End Property

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.PraticaController,SAApplication, Version=1.0.0.0"
        End Get
    End Property

    Public Property ListaTarriffariPratica() As List(Of Tariffario)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaTarriffariPratica"))
        End Get
        Set(ByVal Value As List(Of Tariffario))
            ViewState("IdListaTarriffariPratica") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property ListaFornitoriPratica() As List(Of Fornitore)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaFornitoriPratica"))
        End Get
        Set(ByVal Value As List(Of Fornitore))
            ViewState("IdListaFornitoriPratica") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                    'Me.Documento = PraticaController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                    _Pratica = Me.Documento
                    'FascicoloAnteprima1.IDDatidocumento = Me.IDDatiDocumento
                Else
                    _Pratica = Me.Documento
                    _Pratica.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                    _Pratica.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Pratica.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                    _Pratica.UtenteInserimento = SicurezzaUtente.IdentitaCorrente.Persona.Denominazione
                    DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    Me.Documento = _Pratica

                    'Marco *~*~*~*~*~*~
                    If Request.QueryString("IdVeicoloSaMob") <> "" Then GestioneVeicoliPratica.IdVeicoloSaMob = Request.QueryString("IdVeicoloSaMob")
                    '*~*~*~*~*~*~*~*~*~*~

                End If
                StrumentiControllo.RiempiListe(rbl_TipoIncidente.Items, TariffarioController.GetTariffari(Tariffario.Tipologie.TipoIncidente).ToArray, "IDTipoTariffario", "TipoTariffario.Nome", False, True)
                If _Pratica.IDTipoTariffarioTipoIncidente.HasValue Then rbl_TipoIncidente.SelectedValue = _Pratica.IDTipoTariffarioTipoIncidente

                StrumentiControllo.RiempiListe(rbl_Casualita.Items, TipoGenericoController.GetCasualitaIncidenti().ToArray, "ID", "DescrizioneTipo", False, True)
                If _Pratica.IDCasualitaIncidente.HasValue Then rbl_Casualita.SelectedValue = _Pratica.IDCasualitaIncidente

                StrumentiControllo.RiempiListe(ddl_StatoAmministrativo.Items, TipoGenericoController.GetStatiAmministrativi().ToArray, "ID", "DescrizioneTipo", False, True)
                If _Pratica.IDStatoAmministrativo.HasValue Then ddl_StatoAmministrativo.SelectedValue = _Pratica.IDStatoAmministrativo
                ddl_StatoAmministrativo.SolaLettura = _Pratica.IDStatoAmministrativo.HasValue AndAlso _Pratica.IDStatoAmministrativo = 2

                StrumentiControllo.RiempiListe(ddl_DettaglioStatoAmministrativo.Items, TipoGenericoController.GetDettagliStatiAmministrativi().ToArray, "ID", "DescrizioneTipo", True, True)
                If _Pratica.IDDettaglioStatoAmministrativo.HasValue Then ddl_DettaglioStatoAmministrativo.SelectedValue = _Pratica.IDDettaglioStatoAmministrativo

                If _Pratica.DataRicezioneAttestazioneServizio.HasValue Then Txt_DataRicezioneAttestazioneServizio.Text = _Pratica.DataRicezioneAttestazioneServizio
                If _Pratica.DataRichiestaAttestazioneServizio.HasValue Then Txt_DataRichiestaAttestazioneServizio.Text = _Pratica.DataRichiestaAttestazioneServizio
                chk_InterventoComplesso.Checked = (_Pratica.InterventoComplesso.HasValue AndAlso _Pratica.InterventoComplesso)

                lbl_CorpoInLoco.ValoreDB = If(String.IsNullOrEmpty(_Pratica.TestoCorpoInLoco), "", _Pratica.TestoCorpoInLoco & " ") & If(String.IsNullOrEmpty(_Pratica.TestoComuneCorpoInLoco), "", _Pratica.TestoComuneCorpoInLoco)
                lbl_CorpoVerbInt.ValoreDB = If(String.IsNullOrEmpty(_Pratica.TestoCorpoVerbale), "", _Pratica.TestoCorpoVerbale & " ") & If(String.IsNullOrEmpty(_Pratica.TestoComuneCorpoVerbale), "", _Pratica.TestoComuneCorpoVerbale)
                chk_VeicoliIgnoti.ValoreDB = _Pratica.VeicoliIgnoti
                chk_VeicoliDaRichiedereFFOO.ValoreDB = _Pratica.VeicoliNonPresentiFFOO

                chk_BloccaPagamenti.ValoreDB = _Pratica.BloccaPagamenti
                chk_NascondiModuloAllaCompagnia.ValoreDB = _Pratica.NascondiModuloAllaCompagnia
                chk_SinistroNonRilevato.ValoreDB = _Pratica.SinistroNonRilevato

                With _Pratica.Zona
                    If .IdRegione.HasValue Then
                        AUT_Regione.Text = .Regione
                        AUT_Regione.ValoreDB = .IdRegione
                        AUT_Provincia.ContextKey = .IdRegione
                    End If

                    If .IdProvincia.HasValue Then
                        AUT_Provincia.ValoreDB = .IdProvincia
                        AUT_Provincia.Text = .Provincia
                        AUT_Comune.ContextKey = .IdProvincia
                        GestioneFornitoriCLO.IDRegione = .IdRegione
                        GestioneFornitoriCLO.IDProvincia = .IdProvincia
                        GestioneFornitoriEsterni.IDRegione = .IdRegione
                        GestioneFornitoriEsterni.IDProvincia = .IdProvincia
                    End If
                    If .IdComune.HasValue Then
                        AUT_Comune.ValoreDB = .IdComune
                        AUT_Comune.Text = .Comune
                        StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, ZonaController.GetCircoscizioni(.IdComune).ToArray, "IdCircoscrizione", "Circoscrizione", True, True)
                        DDL_Circoscrizione.SolaLettura = Not (DDL_Circoscrizione.Items.Count > 1)
                        StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(.IdRegione, .IdProvincia, .IdComune, .IdCircoscrizione, False).ToArray, "IDTipoStrada", "TipoStrada", True, True)
                        If .IDTipoStrada.HasValue Then
                            If Not String.IsNullOrEmpty(.CodiceTipoStrada) AndAlso .CodiceTipoStrada = "A" Then
                                chk_Autostrada.Checked = True
                                'Autostrade(Autostrada, Nothing)
                            Else
                                DDL_TipoStrada.SelectedValue = .IDTipoStrada
                            End If
                        End If
                        GestioneFornitoriIntervenuti.IdComune = .IdComune
                    End If
                    If .IdCircoscrizione.HasValue Then DDL_Circoscrizione.SelectedValue = .IdCircoscrizione
                    If .IDStrada.HasValue Then
                        AUT_NumeroStrada.ValoreDB = .IDStrada
                        If Not String.IsNullOrEmpty(.NumeroStrada) Then AUT_NumeroStrada.Text = .NumeroStrada
                        StrumentiControllo.RiempiListe(DDL_Direzione.Items, ZonaController.GetDirezioni(.IDStrada).ToArray, "Direzione", "Direzione", True, True)
                    End If
                    If .KM.HasValue Then txt_Chilometro.Text = .KM.ToString
                    If Not String.IsNullOrEmpty(.Direzione) Then DDL_Direzione.SelectedValue = .Direzione
                    If .IdTratta.HasValue Then HD_IDTratta.Value = .IdTratta
                    VisualizzaZona(chk_Autostrada.Checked)
                End With
                If Not GestioneOgetti.NothingOrMinValue(_Pratica.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_Pratica.Longitudine) Then
                    HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", _Pratica.Latitudine.ToString, _Pratica.Longitudine.ToString)
                    HL_apriMappa.Visible = True
                    HD_Latitudine.ValoreDB = _Pratica.Latitudine
                    HD_Longitudine.ValoreDB = _Pratica.Longitudine
                End If
                GestioneFornitoriIntervenuti.IDPratica = _Pratica.ID
                If _Pratica.Chiamante.TipoChiamante.ID.HasValue Then
                    Chiamante1.ValoreDB = _Pratica.Chiamante
                ElseIf _Pratica.Zona.IdComune.HasValue Then
                    Chiamante1.CambiaComune(_Pratica.Zona.IdComune)
                End If

                Dim _TipiGen As New List(Of TipoGenerico)
                _TipiGen.Add(TipoGenericoController.GetOggetto(Dm, "EntConv", TipoGenerico.TipiGenerici.Fornitore))
                StrumentiControllo.RiempiListe(ddl_entiConvenzionati.Items, FornitoreController.GetFornitori(Nothing, _TipiGen).ToArray, "ID", "Persona.Denominazione", True, True)
                If _Pratica.EnteConvenzionato.ID.HasValue Then ddl_entiConvenzionati.ValoreDB = New ListItem(_Pratica.EnteConvenzionato.Persona.Denominazione, _Pratica.EnteConvenzionato.ID)
                GestioneFornitoriCLO.IDPratica = _Pratica.ID
                GestioneFornitoriCLO.TipoFornitore = TipoGenericoController.GetOggetto(Dm, "CLO", TipoGenerico.TipiGenerici.Fornitore)
                GestioneFornitoriEsterni.IDPratica = _Pratica.ID
                GestioneFornitoriEsterni.TipoFornitore = TipoGenericoController.GetOggetto(Dm, "Fe", TipoGenerico.TipiGenerici.Fornitore)
                Dim _ListaTarriffari As List(Of Tariffario) = TariffarioController.GetTariffari(_Pratica.ID, Tariffario.Tipologie.Pratica)
                Me.ListaTarriffariPratica = _ListaTarriffari
                GeGridViewInformazioniAggiuntive.DataSource = _ListaTarriffari
                GeGridViewInformazioniAggiuntive.DataBind()
                GestioneVeicoliPratica.IDPratica = _Pratica.ID
                If _Pratica.DataCreazione.HasValue Then
                    lbl_DataAperturaPratica.Text = _Pratica.DataCreazione
                    txt_DataSinistro.Text = _Pratica.DataCreazione
                End If

                '~* Marco *~

                GestioneVeicoliPratica.DataSinistro = If(_Pratica.DataCreazione, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).Subtract(TimeSpan.FromHours(1)))
                '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~

                If Not String.IsNullOrEmpty(_Pratica.UtenteInserimento) Then lbl_UtenteInserimento.Text = _Pratica.UtenteInserimento
                If _Pratica.DataChiusura.HasValue Then lbl_DataChiusura.Text = _Pratica.DataChiusura
                If Not String.IsNullOrEmpty(_Pratica.UtenteChiusura) Then lbl_UtenteChiusura.Text = _Pratica.UtenteChiusura
                If _Pratica.DataOperazione.HasValue Then lbl_DataOperazione.Text = _Pratica.DataOperazione
                If Not String.IsNullOrEmpty(_Pratica.UtenteOperatore) Then lbl_UtenteOperatore.Text = _Pratica.UtenteOperatore
                If Not String.IsNullOrEmpty(_Pratica.Note) Then txt_Note.Text = _Pratica.Note
                If Not String.IsNullOrEmpty(_Pratica.DescrizioneIncidente) Then txt_Descrizione.Text = _Pratica.DescrizioneIncidente
                'ae: aggiunta NoteGestore 17/5/2013   txt_NoteGestore
                If Not String.IsNullOrEmpty(_Pratica.NoteGestore) Then txt_NoteGestore.Text = _Pratica.NoteGestore

                If _Pratica.DataRichiestaVerbale.HasValue Then txt_DataRichiestaVerbale.Text = _Pratica.DataRichiestaVerbale
                If _Pratica.DataAcquisizioneVerbale.HasValue Then txt_DataAcquisizioneVerbale.Text = _Pratica.DataAcquisizioneVerbale

                If _Pratica.DataRichiestaVerbaleIntegrale.HasValue Then txt_DataRichiestaVerbaleIntegrale.Text = _Pratica.DataRichiestaVerbaleIntegrale
                If _Pratica.DataAcquisizioneVerbaleIntegrale.HasValue Then txt_DataAcquisizioneVerbaleIntegrale.Text = _Pratica.DataAcquisizioneVerbaleIntegrale
                If _Pratica.ScadenzaRichiestaVerbale.HasValue Then txt_Scadenza.ValoreDB = _Pratica.ScadenzaRichiestaVerbale
                If _Pratica.Penale.HasValue Then chk_penale.Checked = _Pratica.Penale

                If _Pratica.VerbaleIntegraleLetto.HasValue Then chk_VerbaleIntegraleLetto.Checked = _Pratica.VerbaleIntegraleLetto

                If _Pratica.Meteo.ID.HasValue Then rdbl_Meteo.ValoreDB = _Pratica.Meteo.ID
                If _Pratica.FondoStradale.ID.HasValue Then rdbl_FondoStradale.ValoreDB = _Pratica.FondoStradale.ID
                If _Pratica.FotoNonPermesse.HasValue Then chk_FotoNonPermesse.ValoreDB = _Pratica.FotoNonPermesse

                If Not String.IsNullOrEmpty(_Pratica.IndirizzoIncidente) Then txt_Indirizzo.Text = _Pratica.IndirizzoIncidente
                chk_ModuloFirmatoSulPosto.Checked = _Pratica.ModuloFirmatoSulPosto.HasValue AndAlso _Pratica.ModuloFirmatoSulPosto
                chk_InviatoFax.Checked = _Pratica.FaxRichiestaVerbaleInviato.HasValue AndAlso _Pratica.FaxRichiestaVerbaleInviato
                'chk_VerbaleSospeso.Checked = _Pratica.VerbaleSospeso.HasValue AndAlso _Pratica.VerbaleSospeso

                If Not GestioneOgetti.NothingOrMinValue(_Pratica.DataAcquisizioneFoto) Then txt_DataAcquisizioneFoto.ValoreDB = _Pratica.DataAcquisizioneFoto
                If _Pratica.Costo.HasValue Then lbl_Costo.Text = _Pratica.Costo
                If _Pratica.CostoFornitoriEsterni.HasValue Then lbl_CostoFE.Text = _Pratica.CostoFornitoriEsterni
                If _Pratica.ImportoProforma.HasValue Then lbl_ImportoProforma.Text = _Pratica.ImportoProforma
                If _Pratica.LiquidatiProforma.HasValue Then lbl_LiquidatiProforma.Text = _Pratica.LiquidatiProforma
                CaricaFornitori(Dm, _Pratica.ID, _Pratica.Zona.IdProvincia, _Pratica.Zona.IdComune, _Pratica.Zona.IDStrada, _Pratica.Zona.IdTratta)
                'Sicurezza/Visibilità

                'If Me.Documento.CodiceStatoDocumento = "7" Then
                '    cmd_stampaModulo.Visible = True
                'Else
                '    cmd_stampaModulo.Visible = False
                'End If
                Tr_DateVerbale.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Con" OrElse SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Ver")
                Tr_DateVerbaleIntegrale.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Con" OrElse SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Ver" OrElse Me.IdentitaCorrente.CodRuolo = "TecCon")
                Tr_DateVerbaleIntegrale1.Visible = Tr_DateVerbaleIntegrale.Visible
                Tr_DateFoto.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Con" OrElse SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Ver")


                Tr_InterventoComplesso.Visible = (Me.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Mark")
                Tr_StatoAmministrativo.Visible = (Me.IdentitaCorrente.CodRuolo = "Amm" OrElse SicurezzaUtente.IdentitaCorrente.CodRuolo = "Con" OrElse Me.IdentitaCorrente.CodRuolo = "Ver")
                Tr_StatoAmministrativo1.Visible = (Me.IdentitaCorrente.CodRuolo = "Amm")

                Dim fun As New Funzione
                Try
                    fun = FunzioneController.getOggetto(Dm, "DataSin", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                Catch ex As Exception
                End Try

                tr_DataSinistro.Visible = fun.Sicurezza IsNot Nothing AndAlso fun.Sicurezza.Visualizza

                Try
                    fun = FunzioneController.getOggetto(Dm, "BlokCom", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                Catch ex As Exception

                End Try

                chk_BloccaPagamenti.Visible = fun.Sicurezza IsNot Nothing AndAlso fun.Sicurezza.Visualizza
                Try
                    fun = New Funzione
                    fun = FunzioneController.getOggetto(Dm, "HideVerb", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                Catch ex As Exception

                End Try

                chk_NascondiModuloAllaCompagnia.Visible = fun.Sicurezza IsNot Nothing AndAlso fun.Sicurezza.Visualizza
                Try
                    fun = New Funzione
                    fun = FunzioneController.getOggetto(Dm, "AnnSve", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                Catch ex As Exception

                End Try

                If (_Pratica.Stato = "Chiusa" OrElse _Pratica.Stato = "Annullata") Then

                    'chk_InterventoComplesso.SolaLettura = Not (Me.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Mark")
                    AbilitaSezioniProtette()

                    'ae !! !!! CORREGGERE QUESTA COSA, NON FUNZIONA SE L'UTENTE HA PIU' RUOLI !!!!
                    cmd_SavaInBozza.Visible = Me.IdentitaCorrente.CodRuolo = "Con" Or Me.IdentitaCorrente.CodRuolo = "TecCon" OrElse Me.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Ver" OrElse Me.IdentitaCorrente.CodRuolo = "Mark"
                    cmd_ChiudiPratica.Visible = False

                    cmd_Annulla.Visible = fun.Sicurezza IsNot Nothing AndAlso fun.Sicurezza.Visualizza AndAlso _Pratica.Stato <> "Annullata"
                Else
                    If _Pratica.ID.HasValue Then
                        Dim _Interventi As List(Of InterventoPratica) = InterventoPraticaController.GetInterventiPratica(Dm, _Pratica.ID, GestioneFornitoriCLO.TipoFornitore.ID)
                        Dim _Intervento As InterventoPratica = _Interventi.Find(Function(Int) Int.Principale IsNot Nothing AndAlso Int.Principale = True)
                        Dim _Fornitore As Fornitore = _Intervento.Fornitore
                        _Fornitore.ListaPenne = FornitoreController.ListaPenneFornitore(_Fornitore.ID)
                        cmd_InvioNotifica.Visible = (_Fornitore.ListaPenne IsNot Nothing AndAlso _Fornitore.ListaPenne.Count > 0) AndAlso (_Pratica.CodiceStatoDocumento = "1" _
                                                                                                                                             AndAlso Not _Intervento.DataChiamata.HasValue)
                        Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(Me.IdentitaCorrente.ID, _Pratica.ID)
                        Dim Elem As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(El) Not String.IsNullOrEmpty(El.Chiave) AndAlso El.Chiave = "Trasparenza Allegata")
                        If Elem IsNot Nothing Then
                            tr_Trasparenza.Visible = True
                            lnk_Tra.Text = "<b>Numero " & Elem.DocumentoAllegato.Numero & "</b>"
                            lnk_Tra.NavigateUrl = "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Elem.DocumentoAllegato.ID
                            'cmd_CollegaTrasparenza.Visible = False
                        Else
                            'cmd_CollegaTrasparenza.Visible = True
                        End If

                    End If
                    Me.Sicurezza.Modifica = Not (Me.IdentitaCorrente.CodRuolo = "Pres" OrElse Me.IdentitaCorrente.CodRuolo = "Vis" OrElse Me.IdentitaCorrente.CodRuolo = "DirCom")
                    cmd_SavaInBozza.Visible = Me.Sicurezza.Modifica And _Pratica.Stato <> ""
                    cmd_ChiudiPratica.Visible = Me.Sicurezza.Modifica And _Pratica.ID.HasValue And _Pratica.Stato <> "Chiusa"
                    cmd_Annulla.Visible = fun.Sicurezza IsNot Nothing AndAlso fun.Sicurezza.Visualizza And _Pratica.ID.HasValue And _Pratica.Stato <> "Annullata"
                End If

                Dim fun1 As New Funzione
                Dim fun2 As New Funzione
                'txt_NoteGestore.SolaLettura = True

                Try
                    fun1 = FunzioneController.getOggetto("Verb1", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                Catch ex As Exception
                End Try
                Try
                    fun2 = FunzioneController.getOggetto("Verb2", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                Catch ex As Exception
                End Try
                txt_NoteGestore.SolaLettura = (fun1.Sicurezza Is Nothing OrElse Not fun1.Sicurezza.Visualizza) And (fun2.Sicurezza Is Nothing OrElse Not fun2.Sicurezza.Visualizza)
                fun1 = Nothing
                fun2 = Nothing

                cmd_Inserisci.Visible = (Not (Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0)) And Me.Sicurezza.Modifica And _Pratica.Stato = ""
                cmd_stampa.Visible = cmd_SavaInBozza.Visible
                cmd_stampaRichiestaVerbale.Visible = cmd_SavaInBozza.Visible

            Catch gex As GretaEasyEccezione
                Me.ManagerErrori.Errori.Push(New Errore("Errore Sistema", gex.Message, gex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Grave))
            Catch ex As Exception
                Me.ManagerErrori.Errori.Push(New Errore("Errore Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Grave))
            Finally
                Dm.Dispose()
            End Try
        End If
        cmd_stampa.Visible = False
        cmd_stampaRichiestaVerbale.Visible = False
        cmd_CollegaTrasparenza.Visible = False
    End Sub

    Private Sub CaricaFornitori(ByVal dm As SAApplication.DataManager, ByVal IDDatiDocPratica As Integer?, ByVal IDProvincia As Integer?, ByVal IDComune As Integer?, ByVal IDStrada As Integer?, ByVal IDTratta As Integer?)
        If IDDatiDocPratica.HasValue Or IDProvincia.HasValue Or IDComune.HasValue Or IDStrada.HasValue Or IDTratta.HasValue Then
            Dim TipiFornitori As New List(Of TipoGenerico)
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Enti", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Sup", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Ref", TipoGenerico.TipiGenerici.Fornitore))
            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Com", TipoGenerico.TipiGenerici.Fornitore))
            Dim _FornitoriPratica As List(Of Fornitore) = FornitoreController.GetFornitori(IDDatiDocPratica, IDProvincia, IDComune, IDStrada, IDTratta, Nothing, TipiFornitori, True)
            Dim ListaVecchi As New List(Of Fornitore)
            If Me.ListaFornitoriPratica IsNot Nothing Then ListaVecchi = Me.ListaFornitoriPratica
            For Each _Forn As Fornitore In ListaVecchi
                If _Forn.IDCollegamentoPraticaFornitore.HasValue Then
                    Dim IDForn As Integer = _Forn.ID
                    Dim index As Integer = _FornitoriPratica.FindIndex(Function(f) f.ID = IDForn)
                    If index > -1 Then
                        _FornitoriPratica(index) = _Forn
                    Else
                        If Not _Forn.DataCancellazione.HasValue Then
                            _Forn.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Forn.IdUtenteCancellazione = Me.IdentitaCorrente.ID
                        End If
                        _FornitoriPratica.Add(_Forn)
                    End If
                End If
            Next
            Me.ListaFornitoriPratica = _FornitoriPratica
            BindaFornitori()
        End If
    End Sub

    Protected Sub CancellaFornitori(ByVal _Fornitore As Fornitore)
        _Fornitore.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _Fornitore.IdUtenteCancellazione = Me.IdentitaCorrente.ID
    End Sub
    Protected Sub BindaFornitori()
        Dim scadenzaConvenzione As String = ""
        If Me.ListaFornitoriPratica IsNot Nothing Then
            rp_FornitoriPratica.DataSource = Me.ListaFornitoriPratica.FindAll(Function(f) f.Cancellato = False)
        Else
            rp_FornitoriPratica.DataSource = Nothing
        End If
        rp_FornitoriPratica.DataBind()
    End Sub

#Region "Overrides"
    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        _Pratica = Me.Documento
        _Pratica.ID = Me.IDDatiDocumento
        MyBase.Salva(DM, _SalvaInBozza)
        _Pratica.IDUtente = Me.IdentitaCorrente.ID

        If NuovoStato.Count > 0 Then
            _Pratica.IDStato = NuovoStato.First.Key
            _Pratica.CodiceStatoDocumento = NuovoStato.First.Value
            NuovoStato.Clear()
        End If

        If _Pratica.CompilataDaModulo.HasValue AndAlso _Pratica.CompilataDaModulo AndAlso _Pratica.CodiceStatoDocumento = "2" Then GeneraStampa = True

        If Not _Pratica.DataCreazione.HasValue Then _Pratica.DataCreazione = DataCreazione

        If IsDate(txt_DataSinistro.Text) Then
            GestioneOgetti.ScriviProprieta(_Pratica, "DataCreazione", txt_DataSinistro.ValoreDB)
        End If
        GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDProvincia", AUT_Provincia.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDRegione", AUT_Regione.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDComune", AUT_Comune.ValoreDB)
        If Not chk_Autostrada.Checked Then
            GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDTipoStrada", DDL_TipoStrada.ValoreDB)
        Else
            Dim tipoStrada As Zona = ZonaController.GetTipoStrada("A")
            GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDTipoStrada", tipoStrada.IDTipoStrada)
        End If
        GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDCircoscrizione", DDL_Circoscrizione.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "IndirizzoIncidente", txt_Indirizzo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDTratta", HD_IDTratta.ValoreDB)
        If Not _Pratica.Zona.IdTratta.HasValue OrElse _Pratica.Zona.IdTratta = Integer.MinValue Then
            Me.ManagerErrori.Errori.Push(New Errore("Dato Necessario", "Tratta non valorizzata", Errore.Severity.Info))
            Return
        End If
        GestioneOgetti.ScriviProprieta(_Pratica, "Zona.IDStrada", AUT_NumeroStrada.ValoreDB)
        If IsNumeric(txt_Chilometro.Text) Then GestioneOgetti.ScriviProprieta(_Pratica, "Zona.KM", txt_Chilometro.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "DescrizioneIncidente", txt_Descrizione.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "Note", txt_Note.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "NoteGestore", txt_NoteGestore.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "DataRichiestaVerbale", txt_DataRichiestaVerbale.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "DataAcquisizioneVerbale", txt_DataAcquisizioneVerbale.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "DataRichiestaVerbaleIntegrale", txt_DataRichiestaVerbaleIntegrale.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "DataAcquisizioneVerbaleIntegrale", txt_DataAcquisizioneVerbaleIntegrale.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "ScadenzaRichiestaVerbale", txt_Scadenza.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "Penale", chk_penale.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "VerbaleIntegraleLetto", chk_VerbaleIntegraleLetto.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "ModuloFirmatoSulPosto", chk_ModuloFirmatoSulPosto.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "FaxRichiestaVerbaleInviato", chk_InviatoFax.ValoreDB)
        'GestioneOgetti.ScriviProprieta(_Pratica, "VerbaleSospeso", chk_VerbaleSospeso.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "DataAcquisizioneFoto", txt_DataAcquisizioneFoto.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "IDTipoTariffarioTipoIncidente", rbl_TipoIncidente.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "IDCasualitaIncidente", rbl_Casualita.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "IDStatoAmministrativo", ddl_StatoAmministrativo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "IDDettaglioStatoAmministrativo", ddl_DettaglioStatoAmministrativo.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "InterventoComplesso", chk_InterventoComplesso.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "DataRichiestaAttestazioneServizio", Txt_DataRichiestaAttestazioneServizio.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "DataRicezioneAttestazioneServizio", Txt_DataRicezioneAttestazioneServizio.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "Longitudine", HD_Longitudine.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "Latitudine", HD_Latitudine.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "FornitoriIntervenuti", GestioneFornitoriIntervenuti.Fornitori)
        GestioneOgetti.ScriviProprieta(_Pratica, "Chiamante", Chiamante1.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "EnteConvenzionato.ID", ddl_entiConvenzionati.ValoreDB)


        GestioneOgetti.ScriviProprieta(_Pratica, "Meteo.ID", rdbl_Meteo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "FondoStradale.ID", rdbl_FondoStradale.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "FotoNonPermesse", chk_FotoNonPermesse.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "VeicoliIgnoti", chk_VeicoliIgnoti.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "VeicoliNonPresentiFFOO", chk_VeicoliDaRichiedereFFOO.ValoreDB)

        GestioneOgetti.ScriviProprieta(_Pratica, "BloccaPagamenti", chk_BloccaPagamenti.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "NascondiModuloAllaCompagnia", chk_NascondiModuloAllaCompagnia.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Pratica, "SinistroNonRilevato", chk_SinistroNonRilevato.ValoreDB)



        Dim _FornitoriPratica As List(Of Fornitore) = Me.ListaFornitoriPratica
        GestioneOgetti.ScriviProprieta(_Pratica, "Fornitori", _FornitoriPratica)

        Dim ListaTariffari As List(Of Tariffario) = Me.ListaTarriffariPratica
        GestioneOgetti.ScriviProprieta(_Pratica, "Tariffari", ListaTariffari)
        For Each intervento As InterventoPratica In GestioneFornitoriCLO.ListaInterventiPratica
            GestioneOgetti.ScriviProprieta(intervento, "Longitudine", HD_Longitudine.ValoreDB)
            GestioneOgetti.ScriviProprieta(intervento, "Latitudine", HD_Latitudine.ValoreDB)
            Dim index As Integer = intervento.DotazioniUsate.FindIndex(Function(DTU) Not DTU.ID.HasValue)
            If index > -1 Then
                Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoDotazione, Errore.Severity.Info))
                Return
            End If
        Next
        GestioneOgetti.ScriviProprieta(_Pratica, "CLO", GestioneFornitoriCLO.ListaInterventiPratica)
        If _Pratica.CodiceStatoDocumento = "2" AndAlso _Pratica.CLO.Count > 0 AndAlso _Pratica.CLO.FindIndex(Function(Int) (Not GestioneOgetti.NothingOrMinValue(Int.DataArrivo)) And (Not GestioneOgetti.NothingOrMinValue(Int.DataTermineLavori))) = -1 Then
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoDataCLO, Errore.Severity.Info))
            Return
        End If
        If _Pratica.CodiceStatoDocumento = "2" AndAlso _Pratica.CLO.Count > 0 AndAlso _Pratica.CLO.FindAll(Function(Int) Not Int.Cancellato AndAlso GestioneOgetti.NothingOrMinValue(Int.Mezzo.ID)).Count > 0 Then
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoMezzoCLO, Errore.Severity.Info))
            Return
        End If

        Dim ciccio As Boolean = _Pratica.CLO.FindIndex(Function(Int) Int.Tariffari.FindIndex(Function(Tar) Tar.TipoTariffario.Codice = "Oa" AndAlso Tar.Valore.HasValue AndAlso Tar.Valore > 0) > -1 And (Not Int.DataTermineLavoriOperatoriAggiuntivi.HasValue Or Not Int.DataArrivoOperatoriAggiuntivi.HasValue)) > -1 ' _Pratica.CLO(0).Tariffari.FindIndex(Function(Tar) Tar.TipoTariffario.Codice = "Oa" And Tar.Valore > 0) > -1 And (Not _Pratica.CLO(0).DataTermineLavoriOperatoriAggiuntivi.HasValue Or Not _Pratica.CLO(0).DataArrivoOperatoriAggiuntivi.HasValue)
        If _Pratica.CodiceStatoDocumento = "2" AndAlso _Pratica.CLO.FindIndex(Function(Int) Int.Tariffari.FindIndex(Function(Tar) Tar.TipoTariffario.Codice = "Oa" AndAlso Tar.Valore.HasValue AndAlso Tar.Valore > 0) > -1 And (GestioneOgetti.NothingOrMinValue(Int.DataTermineLavoriOperatoriAggiuntivi) Or GestioneOgetti.NothingOrMinValue(Int.DataArrivoOperatoriAggiuntivi))) > -1 Then
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoDataOperatore, Errore.Severity.Info))
            Return
        End If
        If _Pratica.CodiceStatoDocumento = "2" AndAlso _Pratica.CLO.FindIndex(Function(Int) Int.Tariffari.FindIndex(Function(Tar) Tar.TipoTariffario.Codice = "Oa" AndAlso Tar.Valore.HasValue AndAlso Tar.Valore > 0) = -1 And (Not GestioneOgetti.NothingOrMinValue(Int.DataTermineLavoriOperatoriAggiuntivi) Or Not GestioneOgetti.NothingOrMinValue(Int.DataArrivoOperatoriAggiuntivi))) > -1 Then
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoNumeroOperatori, Errore.Severity.Info))
            Return
        End If
        Dim listaVeicoli As List(Of Veicolo) = GestioneVeicoliPratica.ListaVeicoli

        If listaVeicoli IsNot Nothing Then
            For Each v As Veicolo In listaVeicoli
                If String.IsNullOrEmpty(v.Targa) OrElse Not v.Modello.ID.HasValue Then
                    Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoTaragaModelloVeicolo & " " & listaVeicoli.IndexOf(v) + 1 & "° " & Resources.Common.ltl_Veicolo.ToLower, Errore.Severity.Info))
                    Return
                End If
            Next
        End If

        GestioneOgetti.ScriviProprieta(_Pratica, "Veicoli", listaVeicoli)
        If _Pratica.CodiceStatoDocumento = "2" AndAlso _Pratica.Veicoli IsNot Nothing AndAlso _Pratica.Veicoli.Count > 0 AndAlso _Pratica.Veicoli.FindIndex(Function(Int) Int.SIC.HasValue AndAlso Int.SIC = True) > -1 Then
            _Pratica.ExSIC = True
        End If
        ' _Pratica.Tariffari As List(Of Tariffario)
        GestioneOgetti.ScriviProprieta(_Pratica, "FornitoriEsterni", GestioneFornitoriEsterni.ListaInterventiPratica)
        If _Pratica.FornitoriEsterni.FindIndex(Function(Int) Not Int.Fornitore.ID.HasValue) > -1 Then
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoFornitoreEsterno, Errore.Severity.Info))
            Return
        End If

        If rbl_TipoIncidente.ValoreDB = "" OrElse rbl_TipoIncidente.SelectedValue = TariffarioController.GetOggetto(Tariffario.Tipologie.TipoIncidente, "Nor").IDTipoTariffario Then
            Dim _TipoIncidente As Tariffario = Nothing
            If _Pratica.FornitoriEsterni IsNot Nothing AndAlso _Pratica.FornitoriEsterni.Count > 0 Then
                _TipoIncidente = TariffarioController.GetOggetto(Tariffario.Tipologie.TipoIncidente, "Ril")
            Else
                _TipoIncidente = TariffarioController.GetOggetto(Tariffario.Tipologie.TipoIncidente, "Nor")
            End If
            _Pratica.TipoTariffarioTipoIncidente = _TipoIncidente.Descrizione
            _Pratica.IDTipoTariffarioTipoIncidente = _TipoIncidente.IDTipoTariffario
        End If

        If _Pratica.CodiceStatoDocumento = "2" AndAlso rbl_TipoIncidente.SelectedValue <> "9" AndAlso _Pratica.FornitoriEsterni.Count > 0 AndAlso _Pratica.FornitoriEsterni.FindIndex(Function(Int) (Not GestioneOgetti.NothingOrMinValue(Int.DataArrivo)) And (Not GestioneOgetti.NothingOrMinValue(Int.DataTermineLavori))) = -1 Then
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_DatoNecessario, Resources.Common.ltl_ErroreNoDataFornitoreEsterno, Errore.Severity.Info))
            Return
        End If

        If Not _Pratica.IDUtenteChiusura.HasValue AndAlso _Pratica.CodiceStatoDocumento = "2" Then
            _Pratica.IDUtenteChiusura = Me.IdentitaCorrente.ID
            _Pratica.DataChiusura = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        End If

        If Not _Pratica.DataAcquisizioneFoto.HasValue AndAlso _Pratica.Fascicolo.ElementiFascicolo IsNot Nothing AndAlso _Pratica.Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato).Count > 0 Then
            For Each e As ElementoFascicolo In _Pratica.Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
                If System.IO.Path.GetExtension(e.Risorsa.NomeFile) = ".jpg" Then
                    _Pratica.DataAcquisizioneFoto = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    Exit For
                End If
            Next
        End If
        _Pratica = PraticaController.Aggiorna(DM, _Pratica)
        If GeneraTrasparenza Then
            LogEvent("Inizio")
            Dim _TipoWorkFlow As Oggetti.EntitaWorkFlow.TipoWorkFlow = SAApplication.Controller.EntitaWorkFlow.TipoWorkFlowController.getOggetto(Me.IdentitaCorrente.ID, "Trasparenza", Me.IdentitaCorrente.IdCommittente)
            LogEvent("Get TipoWorkFlow Superato")
            Dim _ModelloDoc As ModelloDocumento = _TipoWorkFlow.Passi.GetFirst().Documento
            LogEvent("ModlloDocumento trovato")
            Dim _WorkFlow As New Oggetti.WorkFlow
            _WorkFlow.IDUtente = Me.IdentitaCorrente.ID
            _WorkFlow.TipoWorkFlow = _TipoWorkFlow
            _WorkFlow = SAApplication.Controller.WorkFlowController.Aggiorna(DM, _WorkFlow)
            LogEvent("Workflow creato")
            Dim _Trasp As New Oggetti.Documenti.Trasparenza
            _Trasp.DataIncidente = _Pratica.DataCreazione
            _Trasp.ModelloDocumento = _ModelloDoc
            _Trasp.IDUtente = Me.IdentitaCorrente.ID
            _Trasp.Committente.ID = Me.IdentitaCorrente.IdCommittente
            _Trasp.Chiamante = _Pratica.Chiamante.Clone
            LogEvent("Chiamante Clonato")
            _Trasp.Tratta = _Pratica.Zona
            '_Sversamento.CLO = New List(Of InterventoPratica)
            Dim _Inter As InterventoPratica = _Pratica.CLO.Find(Function(C) C.Principale.HasValue AndAlso C.Principale = True)
            _Trasp.Operatore = _Inter.Clone
            _Trasp.Operatore.DataArrivo = Nothing
            _Trasp.Operatore.DataChiamata = Nothing
            _Trasp.Veicoli = New List(Of VeicoloTrasparenza)
            If _Pratica.Veicoli IsNot Nothing Then
                For Each _Ve As Veicolo In _Pratica.Veicoli
                    Dim _veicolo As New VeicoloTrasparenza
                    _veicolo.Veicolo = _Ve.Clone
                    _Trasp.Veicoli.Add(_veicolo)
                Next
            End If
            _Trasp.IDUtente = Me.IdentitaCorrente.ID
            _Trasp = TrasparenzaController.Aggiorna(DM, _Trasp)
            Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, _Pratica.ID)
            Dim _Elem As New ElementoFascicolo
            _Elem.DocumentoAllegato = _Trasp
            _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Documento
            _Elem.Chiave = "Trasparenza Allegata"
            _Fascicolo.ElementiFascicolo.Add(_Elem)
            FascicoloController.Aggiorna(DM, _Fascicolo)
            Dim _Nastro As New SAApplication.Controller.EntitaWorkFlow.NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, _Trasp)
            _Nastro.IniziaProcesso(Me.IdentitaCorrente.ID, False)
            _Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, _Trasp.ID)
            _Elem = New ElementoFascicolo
            _Elem.DocumentoAllegato = _Pratica
            _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Documento
            _Elem.Chiave = "Sversamento Allegato"
            _Fascicolo.ElementiFascicolo.Add(_Elem)
            FascicoloController.Aggiorna(DM, _Fascicolo)
        End If

        If _Pratica.CodiceStatoDocumento = "5" Then
            Dim iter As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.CercaIter(_Pratica.ID, Nothing)
            If iter.ID.HasValue Then
                iter.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                IterLiquidativoController.Elimina(DM, iter)
            End If

        End If

        Me.Documento = _Pratica

        ' Throw New Exception("Prova")
    End Sub
    Private Sub cmd_Inserisci_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Inserisci.Click
        CType(Me.Page, PaginaBase).Salva(False)
    End Sub
    Public Overrides Sub PostCommit(ByVal DM As DataManager)
        MyBase.PostCommit(DM)
        If GeneraTrasparenza Then
            Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, Me.Documento.ID)
            Dim _Ele As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(El) Not String.IsNullOrEmpty(El.Chiave) AndAlso El.Chiave = "Trasparenza Allegata")
            Dim Doc As Oggetti.Documento = _Ele.DocumentoAllegato
            Doc.Inserito = True
            SAApplication.Controller.DocumentoController.Aggiorna(DM, Doc)
        End If
        Dim _Hash As New List(Of SqlParameter)
        _Hash.Add(New SqlParameter("@IDDatiDocPratica", Me.Documento.ID))
        _Hash.Add(New SqlParameter("@IDUtente", Me.IdentitaCorrente.ID))
        DM.ExNonQueryByProcedure("up_GestioneProcataMusumeci", _Hash)
        If GeneraStampa Then
            StampaModulo(DM, "StampaSversamento.rdlc")
            GeneraStampa = False
        End If
    End Sub
#End Region

    Private Sub CaricaValoriZona()
        If AUT_Regione.ValoreDB IsNot Nothing AndAlso IsNumeric(AUT_Regione.ValoreDB) Then IDRegione = CInt(AUT_Regione.ValoreDB) Else IDRegione = Nothing
        If AUT_Provincia.ValoreDB IsNot Nothing AndAlso IsNumeric(AUT_Provincia.ValoreDB) Then IDProvincia = CInt(AUT_Provincia.ValoreDB) Else IDProvincia = Nothing
        If AUT_Comune.ValoreDB IsNot Nothing AndAlso IsNumeric(AUT_Comune.ValoreDB) Then IDComune = CInt(AUT_Comune.ValoreDB) Else IDComune = Nothing
        If DDL_Circoscrizione.ValoreDB IsNot Nothing AndAlso IsNumeric(DDL_Circoscrizione.ValoreDB) Then IDCircoscrizione = CInt(DDL_Circoscrizione.ValoreDB) Else IDCircoscrizione = Nothing
        If DDL_TipoStrada.ValoreDB IsNot Nothing AndAlso IsNumeric(DDL_TipoStrada.ValoreDB) Then IDTipoStrada = CInt(DDL_TipoStrada.ValoreDB) Else IDTipoStrada = Nothing
        If DDL_Direzione.ValoreDB IsNot Nothing Then Direzione = DDL_Direzione.ValoreDB
        If AUT_NumeroStrada.ValoreDB IsNot Nothing AndAlso IsNumeric(AUT_NumeroStrada.ValoreDB) Then IDStrada = CInt(AUT_NumeroStrada.ValoreDB) Else IDStrada = Nothing
        If HD_IDTratta.ValoreDB IsNot Nothing AndAlso IsNumeric(HD_IDTratta.ValoreDB) Then IDTratta = CInt(HD_IDTratta.ValoreDB) Else IDTratta = Nothing
        If IsNumeric(txt_Chilometro.ValoreDB) Then Chilometro = CDec(txt_Chilometro.ValoreDB) Else Chilometro = Nothing
    End Sub

    Private Sub CaricaValoriZona(ByVal z As Zona)
        IDRegione = z.IdRegione
        IDProvincia = z.IdProvincia
        IDComune = z.IdComune
        IDCircoscrizione = z.IdCircoscrizione
        IDTipoStrada = z.IDTipoStrada
        IDStrada = z.IDStrada
        Direzione = z.Direzione
        IDTratta = z.IdTratta
        AUT_Regione.Text = z.Regione
        If IDRegione.HasValue Then
            AUT_Regione.ValoreDB = IDRegione
        Else
            AUT_Regione.ValoreDB = ""
        End If
        AUT_Provincia.Text = z.Provincia
        If IDProvincia.HasValue Then
            AUT_Provincia.ValoreDB = IDProvincia
        Else
            AUT_Provincia.ValoreDB = ""
        End If
        AUT_Comune.Text = z.Comune
        If IDComune.HasValue Then
            AUT_Comune.ValoreDB = IDComune
        Else
            AUT_Comune.ValoreDB = ""
        End If
        GestioneFornitoriIntervenuti.IdComune = IDComune
        GestioneFornitoriIntervenuti.PulisciFornitori()
        Chiamante1.CambiaComune(IDComune)
        If IsNumeric(IDCircoscrizione) Then
            DDL_Circoscrizione.ValoreDB = IDCircoscrizione
        Else
            DDL_Circoscrizione.SelectedIndex = -1
        End If
        If IDTipoStrada.HasValue AndAlso DDL_TipoStrada.Visible Then
            DDL_TipoStrada.ValoreDB = z.IDTipoStrada
        Else
            DDL_TipoStrada.SelectedIndex = -1
        End If
        AUT_NumeroStrada.Text = z.NumeroStrada
        If IDStrada.HasValue Then
            AUT_NumeroStrada.ValoreDB = IDStrada
        Else
            AUT_NumeroStrada.ValoreDB = ""
        End If
        If Not String.IsNullOrEmpty(z.Direzione) Then
            DDL_Direzione.ValoreDB = z.Direzione.Trim()
        Else
            DDL_Direzione.SelectedIndex = -1
        End If
        lbl_Tratta.ValoreDB = z.Tratta
        If IDTratta.HasValue Then
            HD_IDTratta.ValoreDB = z.IdTratta
        Else
            HD_IDTratta.ValoreDB = ""
        End If
        txt_Indirizzo.ValoreDB = ""
        'By Marco per Mappa google (rende invisibile il link)*-*-*-
        HL_apriMappa.Visible = False
        '*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-
        GestioneFornitoriCLO.IDRegione = IDRegione
        GestioneFornitoriCLO.IDProvincia = IDProvincia
        GestioneFornitoriCLO.Provincia = z.Provincia
        GestioneFornitoriEsterni.IDRegione = IDRegione
        GestioneFornitoriEsterni.IDProvincia = IDProvincia
        GestioneFornitoriEsterni.Provincia = z.Provincia
    End Sub


    Private Sub DDL_Circoscrizione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_Circoscrizione.SelectedIndexChanged
        CaricaValoriZona()

        StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(IDRegione, IDProvincia, IDComune, IDCircoscrizione, False).ToArray, "IDTipoStrada", "TipoStrada", True, True)
        AUT_NumeroStrada.Text = ""
        AUT_NumeroStrada.ValoreDB = ""
        txt_Chilometro.ValoreDB = ""

        DDL_Direzione.Items.Clear()

        'lbl_Tratta.ValoreDB = ""
        HD_IDTratta.ValoreDB = ""
        txt_Indirizzo.ValoreDB = ""

        CercaTratta(Nothing, Nothing)
    End Sub
    Private Sub DDL_TipoStrada_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_TipoStrada.SelectedIndexChanged
        CaricaValoriZona()
        AUT_NumeroStrada.Text = ""

        AUT_NumeroStrada.ValoreDB = ""
        txt_Chilometro.ValoreDB = ""

        DDL_Direzione.Items.Clear()

        'lbl_Tratta.ValoreDB = ""
        HD_IDTratta.ValoreDB = ""
        txt_Indirizzo.ValoreDB = ""

        CercaTratta(Nothing, Nothing)
    End Sub
    Private Sub DDL_Direzione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_Direzione.SelectedIndexChanged
        CaricaValoriZona()
        CercaTratta(sender, Nothing)
    End Sub

    Private Sub chk_Autostrada_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chk_Autostrada.CheckedChanged
        VisualizzaZona(chk_Autostrada.Checked)
        AUT_Comune.ValoreDB = ""
        AUT_Comune.Text = ""
        AUT_Provincia.ValoreDB = ""
        AUT_Provincia.Text = ""
        AUT_Regione.ValoreDB = ""
        AUT_Regione.Text = ""
        AUT_NumeroStrada.ValoreDB = ""
        AUT_NumeroStrada.Text = ""
        txt_Chilometro.Text = ""
        DDL_Direzione.SelectedIndex = -1
        DDL_Direzione.Items.Clear()
        DDL_Circoscrizione.SelectedIndex = -1
        DDL_Circoscrizione.Items.Clear()
        DDL_TipoStrada.SelectedIndex = -1
        DDL_TipoStrada.Items.Clear()
        'Dim dm As New DataManager
        'CaricaFornitori(dm, Me.IDDatiDocumento, IDProvincia, IDComune, IDStrada, Nothing)
        HD_IDTratta.ValoreDB = ""
        Me.ListaFornitoriPratica = Nothing
        'rp_FornitoriPratica.DataSource = Nothing
        'rp_FornitoriPratica.DataBind()
        BindaFornitori()

    End Sub
    Private Sub VisualizzaZona(ByVal _AutoStrada As Boolean)
        Autostradale.Visible = _AutoStrada
        'lbl_Tratta.Visible = Autostradale.Visible
        NoAutostradale.Visible = Not Autostradale.Visible

    End Sub


    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)

            Select Case _aut.ID.ToLower
                Case "AUT_Regione".ToLower
                    Dim z As New Zona
                    GestioneOgetti.ScriviProprieta(z, "IDRegione", _aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(z, "Regione", _aut.Text)
                    AUT_Provincia.ContextKey = _aut.ValoreDB
                    CaricaValoriZona(z)
                    If GestioneOgetti.NothingOrMinValue(IDComune) Then
                        Dim lis As List(Of Fornitore) = Me.ListaFornitoriPratica
                        lis.ForEach(AddressOf CancellaFornitori)
                        Me.ListaFornitoriPratica = lis
                        BindaFornitori()
                    End If
                Case "AUT_Provincia".ToLower
                    IDProvincia = Integer.Parse(AUT_Provincia.ValoreDB)
                    Dim z As Zona = ZonaController.GetProvincia(IDProvincia)
                    AUT_Comune.ContextKey = AUT_Provincia.ValoreDB
                    CaricaValoriZona(z)
                    If GestioneOgetti.NothingOrMinValue(IDComune) Then
                        Dim lis As List(Of Fornitore) = Me.ListaFornitoriPratica
                        lis.ForEach(AddressOf CancellaFornitori)
                        Me.ListaFornitoriPratica = lis
                        BindaFornitori()
                    End If
                Case "AUT_Comune".ToLower
                    IDComune = Integer.Parse(AUT_Comune.ValoreDB)
                    Dim z As Zona = ZonaController.GetComune(IDComune)
                    StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, ZonaController.GetCircoscizioni(IDComune).ToArray, "IdCircoscrizione", "Circoscrizione", True, True)
                    StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(z.IdRegione, z.IdProvincia, IDComune, IDCircoscrizione, False).ToArray, "IDTipoStrada", "TipoStrada", True, True)
                    DDL_Circoscrizione.SolaLettura = Not (DDL_Circoscrizione.Items.Count > 1)
                    CaricaValoriZona(z)
                    CaricaFornitori(Dm, Nothing, IDProvincia, IDComune, Nothing, Nothing)
                Case "AUT_NumeroStrada".ToLower
                    IDStrada = Integer.Parse(AUT_NumeroStrada.ValoreDB)
                    Dim z As Zona = ZonaController.GetStrada(IDStrada)
                    StrumentiControllo.RiempiListe(DDL_Direzione.Items, ZonaController.GetDirezioni(IDStrada).ToArray, "Direzione", "Direzione", True, True)
                    CercaTratta(Nothing, Nothing)
                    CaricaFornitori(Dm, Nothing, IDProvincia, IDComune, IDStrada, Nothing)
            End Select

        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub

    Private Sub CercaFornitori(ByVal dm As SAApplication.DataManager)

        Dim Clos As List(Of Fornitore) = FornitoreController.GetFornitori(IDRegione, IDProvincia, IDComune, IDStrada, IDTratta, Nothing, TipoGenericoController.GetOggetto(dm, "CLO", TipoGenerico.TipiGenerici.Fornitore).ID, Nothing, Nothing)
        If Clos.Count > 0 Then
            Dim _Intervento As New InterventoPratica
            _Intervento.IDFornitore = Clos(0).ID
            _Intervento.Fornitore = Clos(0)
            If Not IDDatiDocumento.HasValue Then _Intervento.Principale = True

            Dim _Zona As New Zona
            With _Zona
                .IdRegione = IDRegione
                .IdProvincia = IDProvincia
                .Provincia = AUT_Provincia.Text
                .IdComune = IDComune
                .IDStrada = IDStrada
                .IdTratta = IDTratta
            End With
            _Intervento.Zona = _Zona
            _Intervento.Tariffari = TariffarioController.GetTariffari(Tariffario.Tipologie.Fornitore)
            _Intervento.Materiali = MaterialeController.GetMateriali(Nothing, Nothing, Nothing)
            _Intervento.RifiutiNonPericolosi = RifiutoController.GetRifiuti(_Intervento.IDFornitore.Value, _Intervento.ID, False)
            _Intervento.RifiutiPericolosi = RifiutoController.GetRifiuti(_Intervento.IDFornitore.Value, _Intervento.ID, True)

            GestioneFornitoriCLO.CaricaInterventi(_Intervento, 0)
        End If

    End Sub

#Region "tariffari"

    Private Sub GeGridViewInformazioniAggiuntive_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GeGridViewInformazioniAggiuntive.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim Tp As Tariffario = DirectCast(e.Row.DataItem, Tariffario)

                Dim chk_Tariffario_Valore As GeCheckBox = DirectCast(e.Row.FindControl("chk_Tariffario_Valore"), GeCheckBox)
                Dim txt_Tariffario_Valore As GeTextBox = DirectCast(e.Row.FindControl("txt_Tariffario_Valore"), GeTextBox)


                If Tp.TipoTariffario.Codice = "DM460" Then
                    e.Row.Enabled = SicurezzaUtente.IdentitaCorrente.CodRuolo = "Con" OrElse SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm"
                End If

                txt_Tariffario_Valore.ValoreDB = Tp.Valore
                chk_Tariffario_Valore.ValoreDB = (Tp.Valore > 0)
                txt_Tariffario_Valore.Visible = Tp.TipoTariffario.Numerico
                chk_Tariffario_Valore.Visible = Not txt_Tariffario_Valore.Visible

        End Select
    End Sub
    Protected Sub ValueChangeTariffario(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim ListaTariffari As List(Of Tariffario) = Me.ListaTarriffariPratica
        Dim _DgGridViewRow As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)

        Select Case CType(_control, Control).ID.ToLower
            Case "chk_Tariffario_Valore".ToLower
                GestioneOgetti.ScriviProprieta(ListaTariffari(_DgGridViewRow.RowIndex), _control.CampoDB, Varie.CBoolean(_control.ValoreDB).ToBit)
            Case Else
                GestioneOgetti.ScriviProprieta(ListaTariffari(_DgGridViewRow.RowIndex), _control.CampoDB, _control.ValoreDB)
        End Select
        Me.ListaTarriffariPratica = ListaTariffari

    End Sub

#End Region

    Protected Sub CercaTratta(ByVal sender As Object, ByVal e As EventArgs)
        Dim dm As New SAApplication.DataManager
        Try
            If sender IsNot Nothing AndAlso (DirectCast(sender, Control).ID = "AUT_NumeroStrada" OrElse DirectCast(sender, Control).ID = "txt_Chilometro" OrElse DirectCast(sender, Control).ID = "DDL_Direzione") Then
                AUT_Comune.ValoreDB = ""
                AUT_Comune.ValoreDB = ""
                AUT_Provincia.ValoreDB = ""
                AUT_Provincia.ValoreDB = ""
                AUT_Regione.ValoreDB = ""
                AUT_Regione.ValoreDB = ""
            End If
            CaricaValoriZona()
            Dim z As List(Of Zona) = ZonaController.GetTratte(IDComune, IDCircoscrizione, IDTipoStrada, IDStrada, Direzione, Chilometro, "", 2)
            If z.Count > 0 Then

                Try
                    z(0) = ZonaController.GetTratta(z(0).IdTratta)

                    CaricaValoriZona(z(0))
                    CaricaFornitori(dm, Nothing, IDProvincia, IDComune, IDStrada, IDTratta)
                    CercaFornitori(dm)

                Catch ex As Exception
                    'lbl_Tratta.ValoreDB = ""
                    HD_IDTratta.ValoreDB = ""
                    txt_Indirizzo.ValoreDB = ""
                Finally
                    dm.Dispose()
                End Try
            Else
                'lbl_Tratta.ValoreDB = ""
                HD_IDTratta.ValoreDB = ""
                txt_Indirizzo.ValoreDB = ""
            End If
        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub rp_FornitoriPratica_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_FornitoriPratica.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim f As Fornitore = e.Item.DataItem
                If f.Cancellato Then
                    e.Item.Visible = False
                Else

                    Dim img_NoteSalaOperativa As Image = CType(e.Item.FindControl("img_NoteSalaOperativa"), Image)
                    Dim lbl_ScadenzaConvenzione As GeLabel = CType(e.Item.FindControl("lbl_ScadenzaConvenzione"), GeLabel)
                    img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(f.NoteSalaOperativa)
                    If f.TipoFornitore IsNot Nothing AndAlso f.TipoFornitore.Codice = "Enti" Then
                        If f.DataScadConvenzione.HasValue Then
                            lbl_ScadenzaConvenzione.Text = Resources.Common.ltl_ScadenzaConvenzione & ": <b>" & f.DataScadConvenzione & "</b>"
                        Else
                            lbl_ScadenzaConvenzione.Text = "<b>" & Resources.Common.ltl_DataConvenzioneNonVal & "</b>"
                        End If

                    End If
                End If
        End Select

    End Sub


    Protected Sub SetNow(ByVal sender As Object, ByVal e As EventArgs)
        Dim _btn As GeLinkButton = DirectCast(sender, GeLinkButton)
        Dim _txt As GeTextBox = DirectCast(_btn.Parent.FindControl(_btn.CommandArgument), GeTextBox)
        _txt.ValoreDB = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy HH:mm:ss")
    End Sub


    Public Overrides Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As System.Collections.Generic.List(Of SAApplication.Oggetti.Supporto.Stampa)
        Return Nothing
    End Function
    Private Sub Stampe(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampaRichiestaVerbale.Click,
                                                                                    cmd_stampa.Click, cmd_stampaModulo.Click
        MostraStampa(DirectCast(sender, GeLinkButton).CommandArgument)
    End Sub

    Private Sub MostraStampa(ByVal NomeReport As String)

        Dim _Stampa As New Stampa
        Dim AllegaNelFascicolo As Boolean = False
        ' Dim redirect As Boolean


        _Stampa.FileStampa = NomeReport

        Select Case NomeReport
            Case "RichiestaVerbale.rdlc"
                _Stampa.Risorsa.NomeFile = "Richiesta verbale "
                AllegaNelFascicolo = True
            Case "Pratica.rdlc"
                _Stampa.Risorsa.NomeFile = "Riepilogo Pratica "
            Case "StampaSversamento.rdlc"
                AllegaNelFascicolo = True
                _Stampa.Risorsa.NomeFile = "Modulo Sversamento"
        End Select

        Try
            _Stampa.Risorsa.NomeFile += Me.Documento.Numero.Trim.Replace("/", "_")
        Catch ex As Exception
            _Stampa.Risorsa.NomeFile += IDDatiDocumento
        End Try


        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            _Stampa = PraticaController.Stampa(dm, Me.Documento, _Stampa)
            If AllegaNelFascicolo Then
                Dim ef As ElementoFascicolo
                If NomeReport = "StampaSversamento.rdlc" Then
                    Try
                        ef = ElementoFascicoloController.getOggetto(dm, IDDatiDocumento, "Verbale")
                        RisorsaController.Elimina(ef.Risorsa.ID)
                    Catch ex As Exception
                        ef = New ElementoFascicolo
                    End Try
                Else
                    ef = New ElementoFascicolo
                End If

                With ef
                    .Risorsa = _Stampa.Risorsa
                    .IDDatiDocumento = IDDatiDocumento
                    .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                    If NomeReport = "StampaSversamento.rdlc" Then
                        .Descrizione = "Modulo Sversamento"
                        .Chiave = "Verbale"
                        ' redirect = True
                    Else
                        .Descrizione = "Richiesta verbale"
                    End If

                    .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                End With
                ElementoFascicoloController.Aggiorna(dm, ef)

            End If
            dm.CommitTrans()
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Dim Script As String = "PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');"
            ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", Script, True)
            'redirect = True
        Catch ex As Exception
            dm.RollbackTrans()
            Throw ex
        Finally
            dm.Dispose()
        End Try

        '  If redirect Then Response.Redirect(Request.RawUrl, False)

    End Sub

    Private Function StampaModulo(dm As DataManager, ByVal NomeReport As String) As Stampa
        Dim _Stampa As New Stampa
        'Dim redirect As Boolean


        _Stampa.FileStampa = NomeReport
        _Stampa.Risorsa.NomeFile = "ModuloSversamento.pdf"
        _Stampa = PraticaController.Stampa(dm, Me.Documento, _Stampa)
        Dim ef As ElementoFascicolo
        Try
            ef = ElementoFascicoloController.getOggetto(dm, IDDatiDocumento, "Verbale")
            RisorsaController.Elimina(ef.Risorsa.ID)
        Catch ex As Exception
            ef = New ElementoFascicolo
            With ef
                .IDDatiDocumento = IDDatiDocumento
                .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                .Descrizione = "Modulo Sversamento"
                .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                .Chiave = "Verbale"
            End With
        End Try

        With ef
            .Risorsa = _Stampa.Risorsa
        End With
        ElementoFascicoloController.Aggiorna(dm, ef)
        Return _Stampa
    End Function

    Private Sub cmd_SavaInBozza_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_SavaInBozza.Click
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub
    Private Sub cmd_CollegaTrasparenza_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_CollegaTrasparenza.Click
        GeneraTrasparenza = True
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub

#Region "      ~*~*~*~*~* Annulla/Chiudi"

    Private Sub cmd_ChiudiPratica_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_ChiudiPratica.Click

        SettaStato("2")
        GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Conferma
        GePopUp1.Messaggio = Resources.Common.ltl_ConfermaChiusura
        GePopUp1.Mostra()

    End Sub
    Private Sub cmd_Annulla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Annulla.Click
        SettaStato("5")
        GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Conferma
        GePopUp1.Messaggio = Resources.Common.ltl_ConfermaAnnulla
        GePopUp1.Mostra()
    End Sub
    Private Sub SettaStato(ByVal CodiceStato As String)

        Dim IDStato As Integer? = ModelloDocumentoController.getStato(Me.Documento.ModelloDocumento.ID, CodiceStato)

        NuovoStato.Clear()
        NuovoStato.Add(IDStato, CodiceStato)

    End Sub
    Private Sub GePopUp1_No_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GePopUp1.No_Click
        NuovoStato.Clear()
    End Sub
    Private Sub GePopUp1_Si_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GePopUp1.Si_Click

        CType(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodStato=1&CodFun=PraAperte"
        CType(Me.Page, PaginaBase).Salva(True)
        If Me.ManagerErrori.InErrore Then GeneraStampa = False

    End Sub

#End Region

#Region "Notifica"

    Private Sub cmd_InvioNotifica_Click(sender As Object, e As System.EventArgs) Handles cmd_InvioNotifica.Click
        Dim DM As New DataManager

        Try
            DM.BeginTrans()

            Salva(DM, True)
            _Pratica = Me.Documento
            Dim _Intervento As InterventoPratica = _Pratica.CLO.Find(Function(Int) Int.Principale IsNot Nothing AndAlso Int.Principale = True)
            _Intervento.DataChiamata = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Dim _Fornitore As Fornitore = FornitoreController.getOggetto(DM, _Intervento.Fornitore.ID)
            Dim _Notifica As New Notifica
            _Notifica.IDUtenteNotifica = _Fornitore.Persona.ID
            _Notifica.Protocollo = _Pratica.Numero
            _Notifica.IDUtente = Me.IdentitaCorrente.ID
            _Notifica.TipoNotifica = "sversamento"
            _Notifica.Descrizione = _Pratica.Zona.Comune & "(" & _Pratica.Zona.Provincia & ")" &
                If(_Pratica.Zona.IdCircoscrizione.HasValue, " " & _Pratica.Zona.Circoscrizione, "") & " " & _Pratica.Zona.Indirizzo
            _Notifica.IDOggetto = _Pratica.ID
            NotificaController.Aggiorna(DM, _Notifica)
            DM.CommitTrans()
            _Fornitore.ListaPenne = FornitoreController.ListaPenneFornitore(_Fornitore.ID)
            'Dim url As String = "http://coiftp.cloudapp.net:88/NotificationPusher/NotificationService" '"http://2.228.12.74:8083/NotificationPusher/services/NotificationRegistrator/Register" '
            'For Each _Penna As PennaFornitore In _Fornitore.ListaPenne
            '    If Not String.IsNullOrEmpty(_Penna.AlfanumericoPenna) Then
            '        Dim xml As String = CreaSOAPNotifica(_Penna.AlfanumericoPenna, _Pratica.Numero)
            '        Dim HTTPReq As System.Net.HttpWebRequest = CreateRHttpRequest(url)
            '        Dim soapEnvelopeXml As New XmlDocument()
            '        soapEnvelopeXml.LoadXml(xml)
            '        Dim stream As IO.Stream = HTTPReq.GetRequestStream()
            '        soapEnvelopeXml.Save(stream)
            '        Dim _RisultatoXml As XDocument = GetResponseXML(HTTPReq)
            '        Dim ns As XNamespace = "http://services.notifications.org.com"
            '        ' Dim Token As XElement = _RisultatoXml.Descendants(ns + "RegistraNotificaResponse").First.Element("return")
            '    End If
            'Next
            If String.IsNullOrEmpty(DirectCast(Me.Page, PaginaBase).PopUp.Redirect) Then DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/workflow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & _Pratica.ID.ToString
            DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = "Il documento <b>Sversamento</b>"
            If Not String.IsNullOrEmpty(_Pratica.Numero) Then DirectCast(Me.Page, PaginaBase).PopUp.Messaggio &= " numero <b>" + _Pratica.Numero + "/" + _Pratica.Anno.ToString + "</b>"
            'Me.PopUp.Messaggio &= String.Format(" rif. <a href='{0}' title='Vai al riferimento' style='text-decoration:underline'>{1}</a>", SAApplication.Utility.Varie.RootApplicazione & "/workflow/Turing.aspx?codfun=turing&IdDatiDoc=" & Doc.ID.ToString, Doc.ID.ToString)
            DirectCast(Me.Page, PaginaBase).PopUp.Messaggio &= " rif. <b>" & _Pratica.ID.ToString & "</b>"
            DirectCast(Me.Page, PaginaBase).PopUp.Messaggio &= "<br /><br /> è stato <b>notificato</b> correttamente al CLO di competenza."
            DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            'Dim obj As New pushMessage("Prova", "Prova", New String() {"c501d2bdc24de6c4"})
            'SeddNotification(obj)
            PraticaController.Aggiorna(DM, _Pratica)
        Catch ex As Exception
            DM.RollbackTrans()
        Finally
            DM.Dispose()
        End Try
    End Sub

    Private Shared Function CreaSOAPNotifica(serialTablet As String, Protocollo As String) As String
        Dim _XML As New StringBuilder("")
        _XML.Append(" <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ser=""http://services.notifications.org.com/"">")
        _XML.Append(" <soapenv:Header/>")
        _XML.Append("  <soapenv:Body>")
        _XML.Append("    <ser:RegistraNotifica>")
        _XML.Append("       <serial>" & serialTablet & "</serial>")
        _XML.Append("       <oggetto>" & System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_NotificaPerTe").ToString & " </oggetto>")
        _XML.Append("        <testo>Notifica Protocollo Sversamento num " & Protocollo & "</testo>")
        _XML.Append("    </ser:RegistraNotifica>")
        _XML.Append("  </soapenv:Body>")
        _XML.Append(" </soapenv:Envelope>")
        Return _XML.ToString
    End Function

    Private Shared Function CreateRHttpRequest(ByVal url As String) As System.Net.HttpWebRequest
        Dim HTTPReq As System.Net.HttpWebRequest
        HTTPReq = CType(System.Net.WebRequest.CreateDefault(New System.Uri(url)), Net.HttpWebRequest)
        HTTPReq.Headers.Add("SOAP:Action")
        HTTPReq.ContentType = "text/xml;charset=""utf-8"""
        HTTPReq.Accept = "text/xml"
        HTTPReq.Method = "POST"
        Return HTTPReq
    End Function
    Public Shared Function GetResponseXML(ByVal HTTPReq As Net.HttpWebRequest) As XDocument

        Dim RispostaXML As New XDocument 'Xml.XmlDocument()

        Try
            Dim HTTPRes As Net.HttpWebResponse = HTTPReq.GetResponse()
            Dim path As System.IO.Stream = HTTPRes.GetResponseStream()
            Dim data As String = New StreamReader(path).ReadToEnd()
            RispostaXML = XDocument.Parse(data)
        Catch e As Net.WebException
            'HTTPRes = e.Response
            'objXML.Load(HTTPRes.GetResponseStream())
            'GetResponse = objXML.OuterXml.ToString
        End Try

        Return RispostaXML

    End Function

#End Region

    Private Sub GestioneFornitoriCLO_OnScatenaErrore(ByVal sender As Object, ByVal e As System.EventArgs) Handles GestioneFornitoriCLO.OnScatenaErrore
        Me.MostraErrore()
    End Sub


    Private Sub txt_Indirizzo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Indirizzo.TextChanged


        If String.IsNullOrEmpty(txt_Indirizzo.Text) Then Return
        Try


            Dim GP As New GooglePoint
            Dim TestoPerGoogle As String = AUT_Provincia.Text & " " & AUT_Comune.Text & " " & txt_Indirizzo.Text
            GP.Address = TestoPerGoogle

            'GeocodeAddress() function will geocode address and set Latitude and Longitude of GP(GooglePoint) to it's respected value.
            If GP.GeocodeAddress(ChiaveMaps) Then
                'Once GP is geocoded, you can add it to google map.
                'GP.InfoHTML = GP.Address ' & "   " & GP.Latitude & "||" & GP.Longitude
                'Set GP as center point.
                'GM.GoogleMapObject.CenterPoint = GP
                'GM.GoogleMapObject.Points.Add(GP)
                'GM.GoogleMapObject.ZoomLevel = 15
                'GP.
                'GM.GoogleMapObject.MapType = GoogleMapType.NORMAL_MAP
                ' GM.GoogleMapObject.APIVersion = "2"

                ' GM.GoogleMapObject.AutomaticBoundaryAndZoom = True

                'GM.GoogleMapObject.ShowMapTypesControl = True
                'GM.GoogleMapObject.Points.Clear();
                'Add geocoded GP to GoogleMapObject
                'Recenter map to GP.
                'GM.GoogleMapObject.RecenterMap = True


                'DisegnaMappa(Nothing, GP, True)
                HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", GP.Latitude, GP.Longitude)
                HL_apriMappa.Visible = True
                HD_Latitudine.ValoreDB = GP.Latitude
                HD_Longitudine.ValoreDB = GP.Longitude
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub AbilitaSezioniProtette()
        For Each s As Sezione In Me.Documento.ModelloDocumento.Sezioni
            s.Sicurezza.Modifica =
                (s.Codice = "IntComp" And Me.IdentitaCorrente.CodRuolo = "Mark") OrElse
            (s.Codice = "VERBALE" And Me.IdentitaCorrente.CodRuolo = "Con") OrElse
            (s.Codice = "VECOI" And (Me.IdentitaCorrente.CodRuolo = "Con" OrElse Me.IdentitaCorrente.CodRuolo = "TecCon")) OrElse
            (s.Codice = "TIPO" And (Me.IdentitaCorrente.CodRuolo = "Con" OrElse Me.IdentitaCorrente.CodRuolo = "TecCon")) OrElse
            (s.Codice = "FORN" And Me.IdentitaCorrente.CodRuolo = "TecCon") OrElse
            (s.Codice = "INFOAGG" And Me.IdentitaCorrente.CodRuolo = "Con") OrElse
            (s.Codice = "Gen" And (Me.IdentitaCorrente.CodRuolo = "Con" OrElse Me.IdentitaCorrente.CodRuolo = "TecCon")) OrElse
            Me.IdentitaCorrente.CodRuolo = "Amm"
        Next
    End Sub
    Private Sub LogEvent(ByVal message As String)
        Try
            'Dim stream As New IO.StreamWriter("C:\appfolder\NuovaSA\Inetpub\ServizioTrasparenza.log", True)
            'stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
            'stream.WriteLine(message)
            'stream.WriteLine("")
            'stream.Close()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub GestioneVeicoliPratica_EliminaVeicolo(_Veicolo As Veicolo) Handles GestioneVeicoliPratica.EliminaVeicolo
        If Me.ManagerErrori.Errori.Count > 0 Then
            MostraErrore()
            Exit Sub
        End If
    End Sub
End Class