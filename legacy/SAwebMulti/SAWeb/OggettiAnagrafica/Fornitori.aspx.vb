Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.DataUtility.Serializzazione
Imports SAWeb.Componenti

Partial Public Class Fornitori
    Inherits PaginaBase
    Public Property AllegatiDeleghe() As List(Of Risorsa)
        Get
            Return LeggiDatiTemporanei(ViewState("AllegatiDeleghe"))
        End Get
        Set(ByVal Value As List(Of Risorsa))
            ViewState("AllegatiDeleghe") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property Tariffari() As List(Of Tariffario)
        Get
            Return LeggiDatiTemporanei(ViewState("Tariffari"))
        End Get
        Set(ByVal Value As List(Of Tariffario))
            ViewState("Tariffari") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property AllegatiFornitori() As List(Of Risorsa)
        Get
            Return LeggiDatiTemporanei(ViewState("AllegatiFornitori"))
        End Get
        Set(ByVal Value As List(Of Risorsa))
            ViewState("AllegatiFornitori") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property Comune() As String
        Get
            Return ViewState("Comune")
        End Get
        Set(ByVal Value As String)
            ViewState("Comune") = Value
        End Set
    End Property
    Public Property IDComune() As Integer?
        Get
            Return ViewState("IDComune")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDComune") = Value
        End Set
    End Property
    Public Property Fornitore() As Fornitore
        Get
            Return ViewState("Fornitore")
        End Get
        Set(ByVal Value As Fornitore)
            ViewState("Fornitore") = Value
        End Set
    End Property

    Public Property ListaDotazioni() As List(Of Dotazione)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaDotazioni"))
        End Get
        Set(ByVal Value As List(Of Dotazione))
            ViewState("IdListaDotazioni") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property ListaRichiamiFornitore() As List(Of RichiamoFornitore)
        Get
            Return LeggiDatiTemporanei(ViewState("ListaRichiamiFornitore"))
        End Get
        Set(ByVal Value As List(Of RichiamoFornitore))
            ViewState("ListaRichiamiFornitore") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property ListaRateizzazioniFornitore() As List(Of RateizzazioneFornitore)
        Get
            Return LeggiDatiTemporanei(ViewState("ListaRateizzazioniFornitore"))
        End Get
        Set(ByVal Value As List(Of RateizzazioneFornitore))
            ViewState("ListaRateizzazioniFornitore") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property ListaLiquidatori() As List(Of Liquidatore)
        Get
            Return LeggiDatiTemporanei(ViewState("ListaLiquidatori"))
        End Get
        Set(ByVal Value As List(Of Liquidatore))
            ViewState("ListaLiquidatori") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property ListaTratte() As List(Of Zona)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaTratte"))
        End Get
        Set(ByVal Value As List(Of Zona))
            ViewState("IdListaTratte") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaServiziAggiuntivi() As List(Of ServizioAggiuntivo)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaServiziAggiuntivi"))
        End Get
        Set(ByVal Value As List(Of ServizioAggiuntivo))
            ViewState("IdListaServiziAggiuntivi") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaDeleghe() As List(Of DelegaIncasso)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaDeleghe"))
        End Get
        Set(ByVal Value As List(Of DelegaIncasso))
            ViewState("IdListaDeleghe") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaContratti() As List(Of ContrattoFornitore)
        Get
            Return LeggiDatiTemporanei(ViewState("ListaContratti"))
        End Get
        Set(ByVal Value As List(Of ContrattoFornitore))
            ViewState("ListaContratti") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaDocumentazione() As List(Of DocumentazioneAggiuntiva)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaDocumentazione"))
        End Get
        Set(ByVal Value As List(Of DocumentazioneAggiuntiva))
            ViewState("IdListaDocumentazione") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaMateriali() As List(Of Materiale)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaMateriali"))
        End Get
        Set(ByVal Value As List(Of Materiale))
            ViewState("IdListaMateriali") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaAcconti() As List(Of Acconto)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaAcconti"))
        End Get
        Set(ByVal Value As List(Of Acconto))
            ViewState("IdListaAcconti") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaVeicoli() As List(Of Veicolo)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaVeicoli"))
        End Get
        Set(ByVal Value As List(Of Veicolo))
            ViewState("IdListaVeicoli") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property ListaPenne() As List(Of PennaFornitore)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaPenne"))
        End Get
        Set(ByVal Value As List(Of PennaFornitore))
            ViewState("IdListaPenne") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim CodTipoForn As String = Nothing
            Select Case Request.Params("CodFun").ToLower
                Case "ModForExt".ToLower
                    GePannello1.Titolo = "Fornitore esterno"
                    CodTipoForn = "Fe"
                    GeSezioneAcconti.Visible = False
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False

                Case "ModCLO".ToLower
                    GePannello1.Titolo = "CLO"
                    CodTipoForn = "CLO"
                    GeSezioneAcconti.Visible = False
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = True
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = True
                    Sez_InvioRiepilogo.Visible = False
                    Chk_Trasparenza.Visible = True
                    Chk_NonOperativo.Visible = True
                    ChK_BonusAutoattivazioni.Visible = True
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModComm".ToLower
                    GePannello1.Titolo = "Commerciale"
                    CodTipoForn = "Com"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModEnte".ToLower
                    GePannello1.Titolo = "Ente Gestore"
                    CodTipoForn = "Enti"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneTratte.Visible = False
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneConvenzione.Visible = True
                    Chk_Trasparenza.Visible = True
                    GeSezioneTipo.Visible = False
                    GeSezioneInfo.Visible = False
                    sez_cig.Visible = True
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = True
                    Sez_Nuovi_Allegati_Deleghe.Visible = True
                    GeSezioneAgenzie.Visible = False
                Case "ModRef".ToLower
                    GePannello1.Titolo = "Regional"
                    CodTipoForn = "Ref"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModEntConv".ToLower
                    GePannello1.Titolo = "Enti Convenzionati"
                    CodTipoForn = "EntConv"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneTratte.Visible = True
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneConvenzione.Visible = True
                    GeSezioneTipo.Visible = False
                    GeSezioneInfo.Visible = False
                    sez_cig.Visible = True
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModSuperP".ToLower
                    GePannello1.Titolo = "Super partes"
                    CodTipoForn = "Sup"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModLiq".ToLower
                    GePannello1.Titolo = "Liquidatore"
                    CodTipoForn = "Liq"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneTratte.Visible = False
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModCenLiq".ToLower
                    GePannello1.Titolo = "Centro liquidazione"
                    CodTipoForn = "CeLi"


                    GeSezioneTipo.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    GeSezionePersona.Visible = True
                    GeSezioneInfo.Visible = False
                    sez_Coordinate.Visible = False
                    Sez_Liquidatori.Visible = True
                    sez_Richiami.Visible = False
                    GeSezioneConvenzione.Visible = False
                    sez_cig.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneNote.Visible = False
                    GeSezioneTratte.Visible = False
                    GeSezioneAcconti.Visible = False
                    Sez_Allegati_Fornitore.Visible = False
                    Sez_Nuovi_Allegati_Assicurazione.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Penne.Visible = False
                    GeSezioneAgenzie.Visible = False

                Case "ModPerito".ToLower
                    GePannello1.Titolo = "Perito"
                    CodTipoForn = "Per"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneTratte.Visible = False
                    GeSezioneAcconti.Visible = (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    GeSezioneAgenzie.Visible = False
                Case "ModCorpo".ToLower
                    GePannello1.Titolo = "Corpo"
                    CodTipoForn = "Corpo"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = True
                    GeSezioneTratte.Visible = True
                    GeSezioneAcconti.Visible = False
                    GeSezioneTipo.Visible = True
                    GeSezioneConvenzione.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = True
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                Case "ModAgenzia".ToLower
                    GePannello1.Titolo = "Agenzia"
                    CodTipoForn = "Agenzia"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneTratte.Visible = False
                    GeSezioneAcconti.Visible = False ' (SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneConvenzione.Visible = False
                    GeSezioneTipo.Visible = False
                    GeSezioneInfo.Visible = False
                    sez_cig.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    sez_Coordinate.Visible = False
                    Sez_Liquidatori.Visible = False
                    sez_Richiami.Visible = False
                    GeSezioneNote.Visible = False
                    Sez_Allegati_Fornitore.Visible = False
                    Sez_Nuovi_Allegati_Assicurazione.Visible = False
                    GeSezioneTariffario.Visible = True
                    GeSezioneAgenzie.Visible = True

                Case "ModVendCS".ToLower
                    GePannello1.Titolo = "Modifica Venditore Carta Servizi"
                    CodTipoForn = "VendCS"
                    GeSezioneDotazioni.Visible = False
                    GeSezioneMateriali.Visible = False
                    GeSezioneVeicoli.Visible = False
                    GeSezioneTratte.Visible = False
                    GeSezioneAcconti.Visible = False '(SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm")
                    GeSezioneTipo.Visible = False
                    GeSezioneConvenzione.Visible = False
                    GeSezioneInfo.Visible = False
                    Sez_Penne.Visible = False
                    Sez_InvioRiepilogo.Visible = False
                    Sez_Allegati_Deleghe.Visible = False
                    Sez_Nuovi_Allegati_Deleghe.Visible = False
                    'sez_Coordinate.Visible = False
                    Sez_Liquidatori.Visible = False
                    sez_Richiami.Visible = False
                    Sez_Allegati_Fornitore.Visible = False
                    Sez_Nuovi_Allegati_Assicurazione.Visible = False
                    GeSezioneTariffario.Visible = False
                    GeSezioneAgenzie.Visible = False
            End Select
            If Request.Params("ID") IsNot Nothing AndAlso IsNumeric(Request.Params("ID")) Then
                Fornitore = FornitoreController.getOggetto(CInt(Request.Params("ID")))
                'If Fornitore.Persona.IDRappresentanteLegale.HasValue Then Fornitore.Persona.RappresentanteLegale = PersonaController.getOggetto(Fornitore.Persona.IDRappresentanteLegale)
            Else
                Fornitore = New Fornitore
                Fornitore.Persona = New Persona
                If Not CodTipoForn = "Corpo" Then Fornitore.TipoFornitore = TipoGenericoController.GetOggetto(CodTipoForn, TipoGenerico.TipiGenerici.Fornitore)
            End If

            GePersona1.ValoreDB = Fornitore.Persona
            If Fornitore.NumeroIscrizioneREA.HasValue Then TXT_NumeroRea.Text = Fornitore.NumeroIscrizioneREA
            If Not String.IsNullOrEmpty(Fornitore.NumeroIscrizioneAlbo) Then txt_NumeroIscrizioneAlbo.Text = Fornitore.NumeroIscrizioneAlbo
            If Fornitore.NumeroIscrizioneCC.HasValue Then TXT_IscrizioneCC.Text = Fornitore.NumeroIscrizioneCC
            If Fornitore.DataScadenzaIscrizioneAlbo.HasValue Then txt_DataScadenzaIscrizioneAlbo.Text = Fornitore.DataScadenzaIscrizioneAlbo.Value
            If Fornitore.CodiciAteco.HasValue Then txt_CodiciAteco.Text = Fornitore.CodiciAteco
            If Not String.IsNullOrEmpty(Fornitore.CartellaFTP) Then txt_CartellaFTP.Text = Fornitore.CartellaFTP
            If Fornitore.Abilitato.HasValue Then Chk_Abilitato.Checked = Fornitore.Abilitato
            If Fornitore.Trasparenza.HasValue Then Chk_Trasparenza.Checked = Fornitore.Trasparenza
            If Fornitore.NonOperativo.HasValue Then Chk_NonOperativo.Checked = Fornitore.NonOperativo
            If Fornitore.BonusAutoattivazioni.HasValue Then ChK_BonusAutoattivazioni.Checked = Fornitore.BonusAutoattivazioni
            If Fornitore.CreditoDiServizio.HasValue Then chk_CreditoServizio.Checked = Fornitore.CreditoDiServizio
            If Fornitore.DataConvenzione.HasValue Then txt_DataSottoscrizione.Text = Fornitore.DataConvenzione.Value
            If Fornitore.DataScadConvenzione.HasValue Then txt_ScadenzaConvenzione.Text = Fornitore.DataScadConvenzione.Value

            If Fornitore.DataRinnovo.HasValue Then txt_DataRinnovo.Text = Fornitore.DataRinnovo.Value
            If Fornitore.Rinnovo.HasValue Then chk_Rinnovo.Checked = Fornitore.Rinnovo
            If Fornitore.TipoFornitore.Codice = "Enti" Then txt_CIG.Text = Fornitore.CIG
            If Fornitore.CONSIP.HasValue Then chk_Consip.Checked = Fornitore.CONSIP
            If Not String.IsNullOrEmpty(Fornitore.FirmatarioConvenzione) Then txt_FirmatarioConvenzione.Text = Fornitore.FirmatarioConvenzione
            If Not String.IsNullOrEmpty(Fornitore.RuoloFirmatarioConvenzione) Then txt_RuoloFirmatarioConvenzione.Text = Fornitore.RuoloFirmatarioConvenzione
            If Not String.IsNullOrEmpty(Fornitore.NoteSalaOperativa) Then txt_NoteSalaOperativa.Text = Fornitore.NoteSalaOperativa
            If Not String.IsNullOrEmpty(Fornitore.Note) Then txt_Note.Text = Fornitore.Note
            chk_Bonifica.Checked = Fornitore.Bonifica
            chk_Infrastruttura.Checked = Fornitore.Infrastruttura


            txt_IntestazioneCC.Text = Fornitore.IntestazioneCC
            txt_CodiceFiscaleCC.Text = Fornitore.CodiceFiscaleCC
            txt_IBAN.Text = Fornitore.IBAN
            'If Fornitore.DataPrimaRata.HasValue Then txt_DataPrimaRata.Text = Fornitore.DataPrimaRata
            'If Fornitore.DataUltimaRata.HasValue Then txt_DataUltimaRata.Text = Fornitore.DataUltimaRata
            'If Fornitore.NumeroRate.HasValue Then txt_NumeroRate.Text = Fornitore.NumeroRate
            'If Fornitore.ImportoTotale.HasValue Then txt_ImportoTotale.Text = Fornitore.ImportoTotale
            'If Fornitore.ImportoRata.HasValue Then txt_ImportoRata.Text = Fornitore.ImportoRata
            'If Fornitore.AllineamentoRidInviato.HasValue Then chk_AllineamentoRidInviato.Checked = Fornitore.AllineamentoRidInviato




            Me.Tariffari = Fornitore.Tariffari
            If GeSezioneTariffario.Visible Then bindaTariffari()

            If GeSezioneConvenzione.Visible Then
                StrumentiControllo.RiempiListe(rbl_TipoConvenzione.Items, TipoGenericoController.GetTipiConvenzioni.ToArray, "ID", "DescrizioneTipo", False)
                If Fornitore.TipoConvenzione.ID.HasValue Then
                    rbl_TipoConvenzione.SelectedValue = Fornitore.TipoConvenzione.ID
                Else
                    rbl_TipoConvenzione.SelectedValue = 1
                End If

                Dim Servizi As List(Of ServizioAggiuntivo) = ServizioAggiuntivoController.GetServiziAggiuntivi(Nothing, Fornitore.ID)
                Me.ListaServiziAggiuntivi = Servizi
                lv_servizi.DataSource = Servizi
                lv_servizi.DataBind()

                Dim Deleghe As List(Of DelegaIncasso) = DelegaIncassoController.GetDelegheIncassi(Nothing, Fornitore.ID)
                Me.ListaDeleghe = Deleghe
                lv_deleghe.DataSource = Deleghe
                lv_deleghe.DataBind()



                Dim DocumentazioniAggiuntive As List(Of DocumentazioneAggiuntiva) = DocumentazioneAggiuntivaController.GetDocumentazioniAggiuntive(Nothing, Fornitore.ID)
                Me.ListaDocumentazione = DocumentazioniAggiuntive
                lv_DocumentazioniAggiuntive.DataSource = DocumentazioniAggiuntive
                lv_DocumentazioniAggiuntive.DataBind()

            End If

            Select Case CodTipoForn.ToLower
                Case "CLO".ToLower, "Fe".ToLower
                    Dim listDotazione As List(Of Dotazione) = DotazioneController.GetDotazioni(Fornitore.ID)
                    Me.ListaDotazioni = listDotazione
                    dg_Dotazioni.DataSource = listDotazione
                    dg_Dotazioni.DataBind()

                    'If Fornitore.TipoFornitore.Codice = "CLO" Then
                    Dim listMateriali As List(Of Materiale) = MaterialeController.GetMateriali(If(Fornitore.ID.HasValue, Fornitore.ID.Value, -1))
                    Me.ListaMateriali = listMateriali
                    dg_Materiali.DataSource = listMateriali
                    dg_Materiali.DataBind()

                    'End If
                    If Fornitore.ID.HasValue Then
                        Dim TipiContratto As List(Of ContrattoFornitore) = ContrattoFornitoreController.GetContrattiFornitore(Fornitore.ID)
                        Me.ListaContratti = TipiContratto
                        rp_TipiContratto.DataSource = TipiContratto
                        rp_TipiContratto.DataBind()

                        Dim _ListaRichiamoFornitore As List(Of RichiamoFornitore) = RichiamoFornitoreController.GetRichiamiFornitore(Fornitore.ID)
                        Me.ListaRichiamiFornitore = _ListaRichiamoFornitore
                        gv_richiami.DataSource = _ListaRichiamoFornitore
                        gv_richiami.DataBind()

                        Dim _ListaRateizzazioniFornitore As List(Of RateizzazioneFornitore) = RateizzazioneFornitoreController.GetRateizzazioniFornitore(Fornitore.ID, Nothing)
                        Me.ListaRateizzazioniFornitore = _ListaRateizzazioniFornitore
                        gv_Rateizzazioni.DataSource = _ListaRateizzazioniFornitore
                        gv_Rateizzazioni.DataBind()


                    End If
                Case "CeLi".ToLower
                    Me.ListaLiquidatori = Fornitore.Liquidatori
                    If Fornitore.ID.HasValue Then
                        Dim _ListaLiquidatori As List(Of Liquidatore) = LiquidatoreController.GetLiquidatoriCentro(Fornitore.ID)
                        Me.ListaLiquidatori = _ListaLiquidatori
                        gv_liquidatori.DataSource = _ListaLiquidatori
                        gv_liquidatori.DataBind()
                    End If


                Case "Corpo".ToLower
                    GeRicercaFornitori1.Titolo = "Ricerca Comando"
                    StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, FornitoreController.FillDDLTipiFornitoriIntervenuti(Nothing, Nothing, New Hashtable), False)
                    chk_InvioMail.ValoreDB = Fornitore.Riepilogo
                    If Fornitore.TipoFornitore.ID.HasValue Then
                        ddl_TipoFornitore.SelectedValue = Fornitore.TipoFornitore.ID
                        Fornitore.TipoFornitore = TipoGenericoController.GetOggetto(Fornitore.TipoFornitore.ID.Value, TipoGenerico.TipiGenerici.Fornitore)
                        GeRicercaFornitori1.CodiceCorpo = Fornitore.TipoFornitore.Codice
                        If Fornitore.IDComando.HasValue Then
                            Dim Comando As Fornitore = FornitoreController.getOggetto(Fornitore.IDComando)
                            ltr_Comando.ValoreDB = Comando.Persona.Denominazione & " - " & Comando.Persona.IndirizzoResidenza.Comune
                        End If
                    Else
                        Fornitore.TipoFornitore = TipoGenericoController.GetOggetto(CInt(ddl_TipoFornitore.SelectedValue), TipoGenerico.TipiGenerici.Fornitore)
                    End If

                Case "Agenzia".ToLower
                    StrumentiControllo.RiempiListe(ddl_TipoAgenzia.Items, TipoGenericoController.GetTipiAgenzie.ToArray, "ID", "DescrizioneTipo", True)
                    If Fornitore.TipoAgenzia.ID.HasValue Then ddl_TipoAgenzia.SelectedValue = Fornitore.TipoAgenzia.ID
                    ddl_VenditoreCollegato.DataSource = FornitoreController.GetFornitori("VendCS")
                    ddl_VenditoreCollegato.DataBind()
                    If Fornitore.IdFornitoreCollegato.HasValue Then ddl_VenditoreCollegato.SelectedValue = Fornitore.IdFornitoreCollegato.Value

            End Select

            If Fornitore.ID.HasValue Then Fornitore.Acconti = AccontoController.GetAccontiFornitoriPagamento(Fornitore.ID, Nothing)
            Me.ListaAcconti = Fornitore.Acconti
            BindaAcconti()

            If GeSezioneVeicoli.Visible AndAlso Not GestioneOgetti.NothingOrMinValue(Fornitore.ID) Then
                Dim listVeicoli As List(Of Veicolo) = VeicoloController.GetVeicoliFornitore(Fornitore.ID)
                Me.ListaVeicoli = listVeicoli
                dg_Veicoli.DataSource = listVeicoli
                dg_Veicoli.DataBind()
            End If

            If Sez_Penne.Visible AndAlso Fornitore.ID.HasValue Then
                Dim _ListaPenne As List(Of PennaFornitore) = FornitoreController.ListaPenneFornitore(Fornitore.ID)
                Me.ListaPenne = _ListaPenne
                BindaPenne()
            End If


            If Sez_Allegati_Fornitore.Visible Then
                Me.AllegatiFornitori = Me.Fornitore.Allegati
                BindaAllegatiFornitore()
            End If

            If Sez_Allegati_Deleghe.Visible Then
                Me.AllegatiDeleghe = Me.Fornitore.AllegatiDeleghe
                BindaAllegatiDeleghe()
            End If

            Dim _ListaTratte As List(Of Zona) = ZonaController.GetTratte(Fornitore.ID, Fornitore.TipoFornitore)
            If GeSezioneTratte.Visible And _ListaTratte IsNot Nothing Then
                If Fornitore.TipoFornitore.Codice = "CLO" Then
                    For Each z As Zona In _ListaTratte
                        Dim f As List(Of Fornitore) = FornitoreController.GetFornitori(z.IdTratta.Value, Nothing, "CLO")
                        For Each fo As Fornitore In f
                            fo.Zone.Add(ZonaController.GetTratta(z.IdTratta, fo.ID))
                        Next
                        z.Fornitori = f
                    Next
                End If

                Me.ListaTratte = _ListaTratte
                ListViewTratte.DataSource = _ListaTratte
                ListViewTratte.DataBind()
            End If
        End If
        If Me.Sicurezza.Modifica Then BTN_Salva.Visible = True
    End Sub

    Protected Sub SetItemCompleter(ByVal _Comando As Fornitore)

        Dim _Fornitore As Fornitore = Fornitore
        GestioneOgetti.ScriviProprieta(_Fornitore, "IDComando", _Comando.ID)
        ltr_Comando.ValoreDB = _Comando.Persona.Denominazione & " - " & _Comando.Persona.IndirizzoResidenza.Comune
        Fornitore = _Fornitore
        GeRicercaFornitori1.Hide()
    End Sub
    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Fornitore As Fornitore = Fornitore
        GestioneOgetti.ScriviProprieta(_Fornitore, _control.CampoDB, _control.ValoreDB)
        Select Case DirectCast(sender, Control).ID.ToLower
            Case "ddl_TipoFornitore".ToLower
                If GestioneOgetti.NothingOrMinValue(_Fornitore) Then
                    ltr_Comando.ValoreDB = "Nessun Comando selezionato"
                    GestioneOgetti.ScriviProprieta(_Fornitore, "IDComando", Nothing)
                Else
                    _Fornitore.TipoFornitore = TipoGenericoController.GetOggetto(_Fornitore.TipoFornitore.ID.Value, TipoGenerico.TipiGenerici.Fornitore)

                    GeRicercaFornitori1.CodiceCorpo = _Fornitore.TipoFornitore.Codice
                End If


        End Select
        Fornitore = _Fornitore
    End Sub

#Region "Dotazioni"
    Private Sub dg_Dotazioni_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Dotazioni.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim _ddl As GeDropDownList = DirectCast(e.Row.FindControl("ddl_Dotazione"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddl.Items, DotazioneController.GetDotazioni().ToArray, "ID", "Dotazione", True, True)
                Dim Dotaz As Dotazione = DirectCast(e.Row.DataItem, Dotazione)
                If Dotaz.ID.HasValue Then _ddl.SelectedValue = Dotaz.ID
        End Select
    End Sub
    Protected Sub ValueChangedDotazioni(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim listaDotazioni As List(Of Dotazione) = Me.ListaDotazioni
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            Dim _Dotazione As Dotazione = listaDotazioni(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Dotazione, _control.CampoDB, _control.ValoreDB)
            listaDotazioni(_DgItemIndex) = _Dotazione
            Me.ListaDotazioni = listaDotazioni
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub EliminaDotazione(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)

        Dim listaDotazioni As List(Of Dotazione) = Me.ListaDotazioni
        Dim _DgItemIndex As Integer = Riga.RowIndex
        listaDotazioni.RemoveAt(_DgItemIndex)
        Me.ListaDotazioni = listaDotazioni
        dg_Dotazioni.DataSource = listaDotazioni
        dg_Dotazioni.DataBind()
    End Sub
    Protected Sub AggiungiDotazione(ByVal sender As Object, ByVal e As EventArgs)
        Dim listaDotazioni As List(Of Dotazione) = Me.ListaDotazioni
        listaDotazioni.Add(New Dotazione)
        Me.ListaDotazioni = listaDotazioni
        dg_Dotazioni.DataSource = listaDotazioni
        dg_Dotazioni.DataBind()
    End Sub
#End Region

#Region "Richiami"
    Private Sub gv_richiami_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_richiami.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim _ddl As GeDropDownList = DirectCast(e.Row.FindControl("ddl_TipoRichiamo"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddl.Items, TipoGenericoController.GetTipiRichiami().ToArray, "ID", "DescrizioneTipo", True, True)
                Dim Ric As RichiamoFornitore = DirectCast(e.Row.DataItem, RichiamoFornitore)
                If Ric.TipoRichiamo.ID.HasValue Then _ddl.SelectedValue = Ric.TipoRichiamo.ID
        End Select
    End Sub
    Protected Sub ValueChangedRichiami(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim listaRichiami As List(Of RichiamoFornitore) = Me.ListaRichiamiFornitore
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            Dim Ric As RichiamoFornitore = listaRichiami(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(Ric, _control.CampoDB, _control.ValoreDB)
            listaRichiami(_DgItemIndex) = Ric
            Me.ListaRichiamiFornitore = listaRichiami
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub EliminaRichiamo(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)

        Dim listaRichiami As List(Of RichiamoFornitore) = Me.ListaRichiamiFornitore
        Dim _DgItemIndex As Integer = Riga.RowIndex
        listaRichiami.RemoveAt(_DgItemIndex)
        Me.ListaRichiamiFornitore = listaRichiami
        gv_richiami.DataSource = listaRichiami
        gv_richiami.DataBind()
    End Sub
    Protected Sub AggiungiRichiamo(ByVal sender As Object, ByVal e As EventArgs)
        Dim listaRichiami As List(Of RichiamoFornitore) = Me.ListaRichiamiFornitore
        listaRichiami.Add(New RichiamoFornitore)
        Me.ListaRichiamiFornitore = listaRichiami
        gv_richiami.DataSource = listaRichiami
        gv_richiami.DataBind()
    End Sub
#End Region

#Region "Rateizzazioni"

    Protected Sub ValueChangedRateizzazioni(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim listaRateizzazioni As List(Of RateizzazioneFornitore) = Me.ListaRateizzazioniFornitore
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            Dim Ric As RateizzazioneFornitore = listaRateizzazioni(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(Ric, _control.CampoDB, _control.ValoreDB)
            listaRateizzazioni(_DgItemIndex) = Ric

            Select Case DirectCast(sender, Control).ID.ToLower

                Case "txt_DataPrimaRata".ToLower, "txt_ImportoTotale".ToLower, "txt_NumeroRate".ToLower
                    Dim txt_DataPrimaRata As GeTextBox = DirectCast(Riga.FindControl("txt_DataPrimaRata"), GeTextBox)
                    Dim txt_DataUltimaRata As GeTextBox = DirectCast(Riga.FindControl("txt_DataUltimaRata"), GeTextBox)
                    Dim txt_ImportoTotale As GeTextBox = DirectCast(Riga.FindControl("txt_ImportoTotale"), GeTextBox)
                    Dim txt_NumeroRate As GeTextBox = DirectCast(Riga.FindControl("txt_NumeroRate"), GeTextBox)
                    Dim txt_ImportoRata As GeTextBox = DirectCast(Riga.FindControl("txt_ImportoRata"), GeTextBox)

                    If IsDate(txt_DataPrimaRata.Text) AndAlso IsNumeric(txt_ImportoTotale.Text) AndAlso IsNumeric(txt_NumeroRate.Text) Then

                        txt_ImportoRata.Text = CDec(txt_ImportoTotale.Text) / CInt(txt_NumeroRate.Text)
                        txt_DataUltimaRata.Text = DateAdd(DateInterval.Month, CInt(txt_NumeroRate.Text) - 1, CDate(txt_DataPrimaRata.Text))

                    Else
                        txt_ImportoRata.Text = 0
                        txt_DataUltimaRata.Text = ""
                    End If
                    GestioneOgetti.ScriviProprieta(Ric, txt_ImportoRata.CampoDB, txt_ImportoRata.ValoreDB)
                    GestioneOgetti.ScriviProprieta(Ric, txt_DataUltimaRata.CampoDB, txt_DataUltimaRata.ValoreDB)
            End Select

            Me.ListaRateizzazioniFornitore = listaRateizzazioni
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub EliminaRateizzazione(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)

        Dim _listaRateizzazioni As List(Of RateizzazioneFornitore) = Me.ListaRateizzazioniFornitore
        Dim _rata As RateizzazioneFornitore = _listaRateizzazioni(Riga.RowIndex)
        If _rata.ID.HasValue Then
            _rata.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _rata.IdUtenteCancellazione = Me.IdentitaCorrente.ID
        Else
            _listaRateizzazioni.RemoveAt(Riga.RowIndex)
        End If

        Me.ListaRateizzazioniFornitore = _listaRateizzazioni
        gv_Rateizzazioni.DataSource = _listaRateizzazioni
        gv_Rateizzazioni.DataBind()
    End Sub
    Protected Sub AggiungiRateizzazione(ByVal sender As Object, ByVal e As EventArgs)
        Dim listaRateizzazioni As List(Of RateizzazioneFornitore) = Me.ListaRateizzazioniFornitore
        listaRateizzazioni.Add(New RateizzazioneFornitore)
        Me.ListaRateizzazioniFornitore = listaRateizzazioni
        gv_Rateizzazioni.DataSource = listaRateizzazioni
        gv_Rateizzazioni.DataBind()
    End Sub
#End Region

#Region "Liquidatori"

    Protected Sub ValueChangedLiquidatori(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim listaLiquidatori As List(Of Liquidatore) = Me.ListaLiquidatori
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            Dim lic As Liquidatore = listaLiquidatori(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(lic, _control.CampoDB, _control.ValoreDB)
            listaLiquidatori(_DgItemIndex) = lic

            Me.ListaLiquidatori = listaLiquidatori
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub EliminaLiquidatore(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim k As DataKey = gv_liquidatori.DataKeys(Riga.RowIndex)

        Dim listaLiquidatori As List(Of Liquidatore) = Me.ListaLiquidatori
        If k.Value Is Nothing Then
            listaLiquidatori.RemoveAt(Riga.RowIndex)
        Else
            Dim li As Liquidatore = listaLiquidatori.Find(Function(f) f.ID = k.Value)

            li.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            li.IdUtenteCancellazione = IdentitaCorrente.ID
        End If

        Me.ListaLiquidatori = listaLiquidatori
        gv_Liquidatori.DataSource = listaLiquidatori
        gv_Liquidatori.DataBind()
    End Sub
    Protected Sub AggiungiLiquidatore(ByVal sender As Object, ByVal e As EventArgs)
        Dim listaLiquidatori As List(Of Liquidatore) = Me.ListaLiquidatori
        listaLiquidatori.Add(New Liquidatore)
        Me.ListaLiquidatori = listaLiquidatori
        gv_Liquidatori.DataSource = listaLiquidatori
        gv_Liquidatori.DataBind()
    End Sub

#End Region



#Region "Penne"
    Protected Sub BindaPenne()
        gv_Penne.DataSource = Me.ListaPenne
        gv_Penne.DataBind()
    End Sub
    Protected Sub ValueChangedPenne(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim _ListaPenne As List(Of PennaFornitore) = Me.ListaPenne
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            GestioneOgetti.ScriviProprieta(_ListaPenne(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
            Me.ListaPenne = _ListaPenne
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub EliminaPenna(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)

        Dim _ListaPenne As List(Of PennaFornitore) = Me.ListaPenne
        Dim _DgItemIndex As Integer = Riga.RowIndex
        _ListaPenne.RemoveAt(_DgItemIndex)
        Me.ListaPenne = _ListaPenne
        BindaPenne()
    End Sub
    Protected Sub AggiungiPenna(ByVal sender As Object, ByVal e As EventArgs)
        Dim _ListaPenne As List(Of PennaFornitore) = Me.ListaPenne
        _ListaPenne.Add(New PennaFornitore)
        Me.ListaPenne = _ListaPenne
        BindaPenne()
    End Sub
#End Region

#Region "Acconti"
    Protected Sub AggiungiAcconto(ByVal sender As Object, ByVal e As EventArgs)
        Try
            LV_Acconti.EditIndex = -1
            LV_Acconti.InsertItemPosition = InsertItemPosition.LastItem
            BindaAcconti()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub LV_Acconti_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles LV_Acconti.ItemCanceling
        LV_Acconti.EditIndex = -1
        LV_Acconti.InsertItemPosition = InsertItemPosition.None
        BindaAcconti()
    End Sub
    Private Sub LV_Acconti_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles LV_Acconti.ItemDataBound
        Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        Dim _Acconto As Acconto = DirectCast(_dataItem.DataItem, Acconto)
        If _dataItem.ItemType = ListViewItemType.DataItem Then
            If _Acconto.Cancellato Then
                _dataItem.Visible = False
            Else
                Dim Bt_Edit As GeLinkButton = DirectCast(_dataItem.FindControl("cmd_Edit"), GeLinkButton)
                Dim Bt_Delete As GeLinkButton = DirectCast(_dataItem.FindControl("cmd_Delete"), GeLinkButton)
                If _Acconto.IdDatiDocGenerante.HasValue Then
                    Bt_Delete.Visible = False
                    Bt_Edit.Visible = False
                End If
            End If
        End If

    End Sub
    Private Sub LV_Acconti_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles LV_Acconti.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim _Acconti As List(Of Acconto) = Me.ListaAcconti

        If _Acconti(index).ID.HasValue Then
            _Acconti(index).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Acconti(index).IdUtenteCancellazione = Me.IdentitaCorrente.ID
        Else
            _Acconti.RemoveAt(index)
        End If
        Me.ListaAcconti = _Acconti
        BindaAcconti()
    End Sub
    Private Sub LV_Acconti_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles LV_Acconti.ItemEditing
        LV_Acconti.EditIndex = e.NewEditIndex
        LV_Acconti.InsertItemPosition = InsertItemPosition.None
        BindaAcconti()
    End Sub
    Private Sub LV_Acconti_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles LV_Acconti.ItemInserting
        Dim _Data As GeTextBox = DirectCast(e.Item.FindControl("txt_Data"), GeTextBox)
        Dim _Importo As GeTextBox = DirectCast(e.Item.FindControl("txt_Importo"), GeTextBox)
        Dim _Acconti As List(Of Acconto) = Me.ListaAcconti

        If _Acconti Is Nothing Then
            _Acconti = New List(Of Acconto)
            Me.ListaAcconti = _Acconti
        End If
        Dim _Acconto As New Acconto
        GestioneOgetti.ScriviProprieta(_Acconto, "DataAcconto", _Data.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Acconto, "Importo", _Importo.ValoreDB)
        _Acconti.Add(_Acconto)
        Me.ListaAcconti = _Acconti
        LV_Acconti.EditIndex = -1
        LV_Acconti.InsertItemPosition = InsertItemPosition.None
        BindaAcconti()
    End Sub
    Private Sub LV_Acconti_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles LV_Acconti.ItemUpdating
        Dim index As Integer = e.ItemIndex

        Dim _Data As GeTextBox = DirectCast(LV_Acconti.Items(index).FindControl("txt_Data"), GeTextBox)
        Dim _Importo As GeTextBox = DirectCast(LV_Acconti.Items(index).FindControl("txt_Importo"), GeTextBox)
        Dim _Acconti As List(Of Acconto) = Me.ListaAcconti

        GestioneOgetti.ScriviProprieta(_Acconti(index), "DataAcconto", _Data.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Acconti(index), "Importo", _Importo.ValoreDB)
        Me.ListaAcconti = _Acconti
        LV_Acconti.EditIndex = -1
        LV_Acconti.InsertItemPosition = InsertItemPosition.None
        BindaAcconti()

    End Sub
    Private Sub BindaAcconti()
        LV_Acconti.DataSource = Me.ListaAcconti
        LV_Acconti.DataBind()
    End Sub
#End Region

#Region "Veicoli"
    Protected Sub EliminaVeicolo(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _listaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        Dim _DgItemIndex As Integer = CType(sender.Parent.Parent, GridViewRow).RowIndex
        _listaVeicoli.RemoveAt(_DgItemIndex)
        Me.ListaVeicoli = _listaVeicoli
        dg_Veicoli.DataSource = _listaVeicoli
        dg_Veicoli.DataBind()
    End Sub
    Protected Sub AggiungiVeicolo(ByVal sender As Object, ByVal e As EventArgs)
        Dim _listaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        _listaVeicoli.Add(New Veicolo)
        Me.ListaVeicoli = _listaVeicoli
        dg_Veicoli.DataSource = _listaVeicoli
        dg_Veicoli.DataBind()
    End Sub
    Protected Sub ValueChangedVeicoli(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _listaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            Dim _Veicolo As Veicolo = _listaVeicoli(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Veicolo, _control.CampoDB, _control.ValoreDB)
            _listaVeicoli(_DgItemIndex) = _Veicolo
            Me.ListaVeicoli = _listaVeicoli
            dg_Veicoli.DataSource = _listaVeicoli
            dg_Veicoli.DataBind()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub dg_Veicoli_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Veicoli.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim _Veicolo As Veicolo = DirectCast(e.Row.DataItem, Veicolo)
                Dim _ddlMarca As GeDropDownList = CType(e.Row.FindControl("ddl_Marca"), GeDropDownList)

                StrumentiControllo.RiempiListe(_ddlMarca.Items, TipoGenericoController.GetMarcheVeicoli().ToArray, "ID", "DescrizioneTipo", True, True)
                Dim _ddlTipoMezzo As GeDropDownList = DirectCast(e.Row.FindControl("ddl_TipoMezzo"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddlTipoMezzo.Items, TariffarioController.GetTariffari(Tariffario.Tipologie.TipoMezzo).ToArray, "TipoTariffario.ID", "TipoTariffario.Nome", True, True)
                If Not GestioneOgetti.NothingOrMinValue(_Veicolo.TipoMezzo.IDTipoTariffario.HasValue) Then _ddlTipoMezzo.SelectedValue = _Veicolo.TipoMezzo.IDTipoTariffario.ToString
                If _Veicolo.IDMarca.HasValue Then
                    _ddlMarca.SelectedValue = _Veicolo.IDMarca
                    Dim _ddlModello As GeDropDownList = DirectCast(e.Row.FindControl("ddl_Modello"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddlModello.Items, TipoGenericoController.GetModelliVeicoli(_Veicolo.IDMarca).ToArray, "ID", "DescrizioneTipo", True, True)
                    If _Veicolo.IDModello.HasValue Then _ddlModello.SelectedValue = _Veicolo.IDModello.ToString
                End If
        End Select
    End Sub

#End Region

#Region "Materiali"
    Protected Sub ValueChangedMateriale(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)

        Dim _listaMateriali As List(Of Materiale) = Me.ListaMateriali
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            Dim lbl_ValoreResiduo As GeLabel = DirectCast(Riga.FindControl("lbl_ValoreResiduo"), GeLabel)
            Dim _Materiale As Materiale = _listaMateriali(_DgItemIndex)

            '_Materiale.ValoreResiduo = If(_Materiale.ValoreResiduo.HasValue, _Materiale.ValoreResiduo, 0) + If(IsNumeric(txt_Valore.ValoreDB), CDec(_control.ValoreDB), 0)
            _Materiale.ValoreResiduo = If(_Materiale.ValoreResiduo.HasValue, _Materiale.ValoreResiduo, 0) + Decimal.Parse(_control.ValoreDB)
            lbl_ValoreResiduo.Text = _Materiale.ValoreResiduo
            GestioneOgetti.ScriviProprieta(_Materiale, _control.CampoDB, _control.ValoreDB)
            _listaMateriali(_DgItemIndex) = _Materiale
            Me.ListaMateriali = _listaMateriali
        Catch ex As Exception
        End Try
    End Sub
#End Region

#Region "Servizi"
    Protected Sub ValueChangedServizi(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As RepeaterItem = DirectCast(sender.Parent, RepeaterItem)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim Servizi As List(Of ServizioAggiuntivo) = Me.ListaServiziAggiuntivi
        Try
            Dim _DgItemIndex As Integer = Riga.ItemIndex
            Dim _Servizio As ServizioAggiuntivo = Servizi(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Servizio, _control.CampoDB, _control.ValoreDB)
            Servizi(_DgItemIndex) = _Servizio
            Me.ListaServiziAggiuntivi = Servizi
        Catch ex As Exception
        End Try
    End Sub
#End Region

#Region "Deleghe"
    Protected Sub ValueChangedDeleghe(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim Riga As RepeaterItem = DirectCast(sender.Parent, RepeaterItem)
        Dim Deleghe As List(Of DelegaIncasso) = Me.ListaDeleghe
        Try
            Dim _DgItemIndex As Integer = Riga.ItemIndex
            Dim _Delega As DelegaIncasso = Deleghe(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Delega, _control.CampoDB, _control.ValoreDB)
            Deleghe(_DgItemIndex) = _Delega
            Me.ListaDeleghe = Deleghe
        Catch ex As Exception
        End Try
    End Sub
#End Region
#Region "TipiContratto"
    Protected Sub ValueChangedTipiContratto(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim Riga As RepeaterItem = DirectCast(sender.Parent, RepeaterItem)
        Dim Contratti As List(Of ContrattoFornitore) = Me.ListaContratti
        Try
            Dim _DgItemIndex As Integer = Riga.ItemIndex
            Dim _Contratto As ContrattoFornitore = Contratti(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_Contratto, _control.CampoDB, _control.ValoreDB)
            Contratti(_DgItemIndex) = _Contratto
            Me.ListaContratti = Contratti
        Catch ex As Exception
        End Try
    End Sub
#End Region

#Region "Documentazioni aggiuntive"
    Protected Sub ValueChangedDocumentazioneAggiuntiva(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim Riga As RepeaterItem = DirectCast(sender.Parent, RepeaterItem)
        Dim DocumentazioniAggiuntive As List(Of DocumentazioneAggiuntiva) = Me.ListaDocumentazione
        Try
            Dim _DgItemIndex As Integer = Riga.ItemIndex
            Dim _DocumentazioneAggiuntiva As DocumentazioneAggiuntiva = DocumentazioniAggiuntive(_DgItemIndex)
            GestioneOgetti.ScriviProprieta(_DocumentazioneAggiuntiva, _control.CampoDB, _control.ValoreDB)
            DocumentazioniAggiuntive(_DgItemIndex) = _DocumentazioneAggiuntiva
            Me.ListaDocumentazione = DocumentazioniAggiuntive
        Catch ex As Exception
        End Try
    End Sub
#End Region

#Region "Tratte"
    Protected Sub AggiungiTratta(ByVal sender As Object, ByVal e As EventArgs)

        Try
            ListViewTratte.EditIndex = -1
            ListViewTratte.InsertItemPosition = InsertItemPosition.LastItem
            ListViewTratte.DataSource = Me.ListaTratte
            ListViewTratte.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub ListViewTratte_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles ListViewTratte.ItemCanceling

        ListViewTratte.EditIndex = -1
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        ListViewTratte.DataSource = Me.ListaTratte
        ListViewTratte.DataBind()
    End Sub
    Private Sub ListViewTratte_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles ListViewTratte.ItemCreated
        If e.Item.ItemType = ListViewItemType.InsertItem Then
            Fornitore.Persona = GePersona1.ValoreDB

            Dim TrattaContr As GeRicercaTratte = DirectCast(e.Item.FindControl("GeRicercaTratte2"), GeRicercaTratte)
            'TrattaContr.Fornitore = Fornitore
            'TrattaContr.IDComune = IDComune
            'TrattaContr.Comune = Comune

            'Dim Tratta As New Zona
            'Tratta.Fornitori = New List(Of Fornitore)
            'Tratta.Fornitori.Add(Fornitore)
            TrattaContr.Fornitore = Fornitore
            Select Case Fornitore.TipoFornitore.Codice.ToLower
                Case "Enti".ToLower, "Liq".ToLower, "CeLi".ToLower, "Per".ToLower
                Case "CLO".ToLower
                    TrattaContr.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Tratta

                Case "Sup".ToLower
                    TrattaContr.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Regione
                Case "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                    'Porcata per gestire il Commerciale Di Benedetto Ermanno che ha la provincia di Roma ma non Roma e quindi deve essere gestito per Comune
                    ' e per il commerciale Di somma Giovanni che gestisce la provincia di Napoli ma non il comune di Napoli
                    If Fornitore.ID = 1363 OrElse Fornitore.ID = 1710 Then
                        TrattaContr.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Comune
                    Else
                        TrattaContr.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Provincia
                    End If
                Case Else
                    TrattaContr.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Comune
            End Select
            'If TrattaContr.ValoreDB Is Nothing Then TrattaContr.ValoreDB = Tratta
            ' TrattaContr.LeggiTratta()
        End If
    End Sub
    Private Sub ListViewTratte_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles ListViewTratte.ItemDataBound
        Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        Dim _Tratta As Zona = DirectCast(_dataItem.DataItem, Zona)
        If _dataItem.DisplayIndex = ListViewTratte.EditIndex Then
            Dim Tratta As GeRicercaTratte = DirectCast(_dataItem.FindControl("GeRicercaTratte1"), GeRicercaTratte)
            If Tratta IsNot Nothing Then
                Tratta.ValoreDB = _Tratta
                Tratta.Fornitore = Me.Fornitore
                Select Case Fornitore.TipoFornitore.Codice.ToLower
                    Case "Enti".ToLower, "Liq".ToLower, "CeLi".ToLower, "Per".ToLower
                    Case "CLO".ToLower
                        Tratta.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Tratta
                    Case "Sup".ToLower
                        Tratta.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Regione
                    Case "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                        'Porcata per gestire il Commerciale Di Benedetto Ermanno che ha la provincia di Roma ma non Roma e quindi deve essere gestito per Comune
                        ' e per il commerciale Di somma Giovanni che gestisce la provincia di Napoli ma non il comune di Napoli
                        If Fornitore.ID = 1363 OrElse Fornitore.ID = 1710 Then
                            Tratta.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Comune
                        Else
                            Tratta.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Provincia
                        End If
                    Case Else
                        Tratta.TipoVisualizzazione = GeRicercaTratte.TipiVisualizzazione.Comune
                End Select

                Tratta.LeggiTratta()
            End If
        ElseIf _dataItem.ItemType = ListViewItemType.DataItem Then
            Dim Tratta As GeLabel = DirectCast(_dataItem.FindControl("lbl_Desc"), GeLabel)
            If Tratta IsNot Nothing Then
                Select Case Fornitore.TipoFornitore.Codice.ToLower
                    Case "Ente".ToLower
                    Case "CLO".ToLower
                        Tratta.Text = _Tratta.Tratta
                    Case "Sup".ToLower
                        Tratta.Text = _Tratta.Regione
                    Case "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                        'Porcata per gestire il Commerciale Di Benedetto Ermanno che ha la provincia di Roma ma non Roma e quindi deve essere gestito per Comune
                        ' e per il commerciale Di somma Giovanni che gestisce la provincia di Napoli ma non il comune di Napoli
                        If Fornitore.ID = 1363 OrElse Fornitore.ID = 1710 Then
                            Tratta.Text = _Tratta.Comune
                        Else
                            Tratta.Text = _Tratta.Provincia
                        End If
                    Case Else
                        Tratta.Text = _Tratta.Comune
                End Select
            End If
        End If


    End Sub
    Private Sub ListViewTratte_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles ListViewTratte.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim Tratte As List(Of Zona) = Me.ListaTratte
        Tratte.RemoveAt(index)
        Me.ListaTratte = Tratte
        ListViewTratte.DataSource = Tratte
        ListViewTratte.DataBind()
    End Sub
    Private Sub ListViewTratte_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles ListViewTratte.ItemEditing
        ListViewTratte.EditIndex = e.NewEditIndex
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        Dim Tratta As GeRicercaTratte = DirectCast(ListViewTratte.EditItem.FindControl("GeRicercaTratte1"), GeRicercaTratte)
        'Dim lbl_Tratta As GeLabel = DirectCast(ListViewTratte.EditItem.FindControl("lbl_Tratta"), GeLabel)
        ListViewTratte.DataSource = Me.ListaTratte
        ListViewTratte.DataBind()
    End Sub
    Private Sub ListViewTratte_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles ListViewTratte.ItemInserting
        Dim TrattaContr As GeRicercaTratte = DirectCast(e.Item.FindControl("GeRicercaTratte2"), GeRicercaTratte)
        Dim Tratte As List(Of Zona) = Me.ListaTratte
        If Tratte Is Nothing Then
            Tratte = New List(Of Zona)
            Me.ListaTratte = Tratte
        End If
        IDComune = DirectCast(TrattaContr.ValoreDB, Zona).IdComune
        Comune = DirectCast(TrattaContr.ValoreDB, Zona).Comune
        Tratte.Add(TrattaContr.ValoreDB)
        Me.ListaTratte = Tratte
        ListViewTratte.DataSource = Tratte
        ListViewTratte.EditIndex = -1
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        ListViewTratte.DataBind()
    End Sub
    Private Sub ListViewTratte_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles ListViewTratte.ItemUpdating
        Dim index As Integer = e.ItemIndex
        Dim TrattaContr As GeRicercaTratte = DirectCast(ListViewTratte.Items(index).FindControl("GeRicercaTratte1"), GeRicercaTratte)
        Dim Tratte As List(Of Zona) = Me.ListaTratte
        IDComune = DirectCast(TrattaContr.ValoreDB, Zona).IdComune
        Comune = DirectCast(TrattaContr.ValoreDB, Zona).Comune
        Tratte(index) = TrattaContr.ValoreDB
        Me.ListaTratte = Tratte
        ListViewTratte.DataSource = Tratte
        ListViewTratte.EditIndex = -1
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        ListViewTratte.DataBind()
    End Sub

#End Region

#Region "Allegati Fornitori"

    Private Sub BindaAllegatiFornitore()
        gv_ListaAllegati.DataSource = Me.AllegatiFornitori.FindAll(Function(All) All.Cancellato = False)
        gv_ListaAllegati.DataBind()
    End Sub

    Private Sub gv_ListaAllegati_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_ListaAllegati.RowCommand
        If e.CommandName = "Cancella" Then
            Dim _AllegatiFornitori As List(Of Risorsa) = Me.AllegatiFornitori
            Dim IndiceRisorsa As Integer = _AllegatiFornitori.FindIndex(Function(f) f.ID = e.CommandArgument)
            Dim r As Risorsa = _AllegatiFornitori.Find(Function(f) f.ID = e.CommandArgument)
            r.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            r.IdUtenteCancellazione = Me.IdentitaCorrente.ID
            Me.AllegatiFornitori = _AllegatiFornitori
            BindaAllegatiFornitore()
        End If
    End Sub

    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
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

    Private Sub cmd_AggAllegato_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggAllegato.Click
        Dim _AllegatiFornitori As List(Of Risorsa) = Me.AllegatiFornitori
        Try
            If Agg_Allegato.ValoreDB IsNot Nothing AndAlso DirectCast(Agg_Allegato.ValoreDB, Risorsa).ID.HasValue Then
                Dim r As Risorsa = Agg_Allegato.ValoreDB
                _AllegatiFornitori.Add(r)
                Agg_Allegato.ValoreDB = New Risorsa
            End If
            Me.AllegatiFornitori = _AllegatiFornitori
            BindaAllegatiFornitore()
        Catch ex As Exception
        End Try
    End Sub

#End Region

#Region "Allegati Deleghe"

    Private Sub BindaAllegatiDeleghe()
        gv_ListaAllegatiDeleghe.DataSource = Me.AllegatiDeleghe.FindAll(Function(All) All.Cancellato = False)
        gv_ListaAllegatiDeleghe.DataBind()
    End Sub

    Private Sub gv_ListaAllegatiDeleghe_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_ListaAllegatiDeleghe.RowCommand
        If e.CommandName = "Cancella" Then
            Dim _AllegatiDeleghe As List(Of Risorsa) = Me.AllegatiDeleghe
            Dim IndiceRisorsa As Integer = _AllegatiDeleghe.FindIndex(Function(f) f.ID = e.CommandArgument)
            Dim r As Risorsa = _AllegatiDeleghe.Find(Function(f) f.ID = e.CommandArgument)
            r.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            r.IdUtenteCancellazione = Me.IdentitaCorrente.ID
            Me.AllegatiDeleghe = _AllegatiDeleghe
            BindaAllegatiDeleghe()
        End If
    End Sub

    Private Sub gv_ListaAllegatiDeleghe_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegatiDeleghe.RowDataBound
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

    Private Sub cmd_AggDelega_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggDelega.Click
        Dim _AllegatiDeleghe As List(Of Risorsa) = Me.AllegatiDeleghe
        Try
            If Agg_Delega.ValoreDB IsNot Nothing AndAlso DirectCast(Agg_Delega.ValoreDB, Risorsa).ID.HasValue Then
                Dim r As Risorsa = Agg_Delega.ValoreDB
                _AllegatiDeleghe.Add(r)
                Agg_Delega.ValoreDB = New Risorsa
            End If
            Me.AllegatiDeleghe = _AllegatiDeleghe
            BindaAllegatiDeleghe()
        Catch ex As Exception
        End Try
    End Sub

#End Region

    Protected Sub SalvaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Salva(False)
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        Dim _Fornitore As Fornitore = Me.Fornitore

        MyBase.Salva(_SalvaInBozza)
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            _Fornitore.Persona = GePersona1.ValoreDB
            _Fornitore.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Fornitore.IDUtente = Me.IdentitaCorrente.ID
            _Fornitore.Allegati = Me.AllegatiFornitori
            _Fornitore.Tariffari = Me.Tariffari

            If Me.AllegatiDeleghe IsNot Nothing Then _Fornitore.AllegatiDeleghe = Me.AllegatiDeleghe

            If _Fornitore.TipoFornitore.Codice = "CLO" OrElse _Fornitore.TipoFornitore.Codice = "Fe" Then
                _Fornitore.Dotazioni = Me.ListaDotazioni
                _Fornitore.Richiami = Me.ListaRichiamiFornitore
                _Fornitore.Rateizzazioni = Me.ListaRateizzazioniFornitore

                If _Fornitore.TipoFornitore.Codice = "CLO" Then _Fornitore.Materiali = Me.ListaMateriali
            Else
                _Fornitore.Acconti = Me.ListaAcconti
            End If
            If _Fornitore.TipoFornitore.Codice.ToLower = "CeLI".ToLower Then
                _Fornitore.Liquidatori = Me.ListaLiquidatori
            End If
            If _Fornitore.TipoFornitore.Codice = "Enti" Then
                _Fornitore.CIG = txt_CIG.Text
            End If
            _Fornitore.CONSIP = Me.chk_Consip.ValoreDB
            _Fornitore.Veicoli = Me.ListaVeicoli
            _Fornitore.Zone = Me.ListaTratte
            _Fornitore.ListaPenne = Me.ListaPenne
            If Me.ListaServiziAggiuntivi IsNot Nothing Then _Fornitore.ServiziAggiuntivi = Me.ListaServiziAggiuntivi
            If Me.ListaDeleghe IsNot Nothing Then _Fornitore.DelegheIncasso = Me.ListaDeleghe
            If Me.ListaContratti IsNot Nothing Then _Fornitore.Contratti = Me.ListaContratti
            If Me.ListaDocumentazione IsNot Nothing Then _Fornitore.DocumentazioniAggiuntive = Me.ListaDocumentazione

            _Fornitore.IntestazioneCC = txt_IntestazioneCC.Text
            _Fornitore.CodiceFiscaleCC = txt_CodiceFiscaleCC.Text
            _Fornitore.IBAN = txt_IBAN.Text
            'If IsDate(txt_DataPrimaRata.Text) Then Fornitore.DataPrimaRata = txt_DataPrimaRata.Text
            'If IsDate(txt_DataUltimaRata.Text) Then Fornitore.DataUltimaRata = txt_DataUltimaRata.Text
            'If IsNumeric(txt_NumeroRate.Text) Then Fornitore.NumeroRate = txt_NumeroRate.Text
            'If IsNumeric(txt_ImportoTotale.Text) Then Fornitore.ImportoTotale = txt_ImportoTotale.Text
            'If IsNumeric(txt_ImportoRata.Text) Then Fornitore.ImportoRata = txt_ImportoRata.Text
            'Fornitore.AllineamentoRidInviato = chk_AllineamentoRidInviato.Checked

            Me.Fornitore = FornitoreController.Aggiorna(DM, _Fornitore)

            If _Fornitore.IdFornitoreCollegato.HasValue Then
                Dim param As New List(Of SqlClient.SqlParameter)
                param.Add(New SqlClient.SqlParameter("@idFornitore", _Fornitore.ID))
                param.Add(New SqlClient.SqlParameter("@idFornitoreCollegato", _Fornitore.IdFornitoreCollegato.Value))
                param.Add(New SqlClient.SqlParameter("@idUtenteOperazione", _Fornitore.IDUtente))
                '@idFornitore integer					--qui va specificato l'idFornitore dell'Agenzia	(FYI tipo 36)
                ',@idFornitoreCollegato integer		--qui va specificato l'idFornitore del Venditore Carta Servizi	(FYI tipo 37)
                ',@idUtenteOperazione integer		--qui va indicata l'identità corrente dell'utente che sta lavorando sul gestionale
                DM.ExNonQueryByProcedure("pAgenziaVenditoreCollegato", param)
            End If

            DM.CommitTrans()


            Select Case Fornitore.TipoFornitore.Codice.ToLower
                Case "CLO".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=CLO"
                Case "Enti".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Ente"
                Case "Sup".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=SuperP"
                Case "Ref".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Referente"
                Case "Com".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Commercial"
                Case "CeLi".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=CentroLiq"
                Case "Liq".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Liquidator"
                Case "Per".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Perito"
                Case "Fe".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=ForniExt"
                Case "EntConv".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=EntiConv"
                Case "Agenzia".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Agenzia"
                Case "VendCS".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=AnaVendCS"
                    'Case "Corpo".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Corpo"
                    'Case Else : Me.PopUp.Redirect = "~/default.aspx"
                Case Else : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Corpo"
            End Select

            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = Fornitore.TipoFornitore.DescrizioneTipo & _
                                   " <b>" + Fornitore.Persona.Denominazione + "</b> correttamente salvato."
            Me.PopUp.Mostra()
        Catch ex As Exception

            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Fornitore.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()

        Finally
            DM.Dispose()
        End Try
    End Sub


   
    Private Sub cmd_CercaEsistente_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_CercaEsistente.Click
        GeRicercaFornitori1.Show()
    End Sub

    Private Sub gv_liquidatori_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_liquidatori.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim _Liq As Liquidatore = DirectCast(e.Row.DataItem, Liquidatore)
                e.Row.Visible = Not _Liq.Cancellato
        End Select
    End Sub

    Private Sub gv_Rateizzazioni_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gv_Rateizzazioni.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim _Rat As RateizzazioneFornitore = DirectCast(e.Row.DataItem, RateizzazioneFornitore)
                e.Row.Visible = Not _Rat.Cancellato
        End Select
    End Sub

#Region "Tariffari"
    Protected Sub AggiungiTariffario(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim t As Tariffario = TariffarioController.GetOggetto(Tariffario.Tipologie.Tariffario, "Tariffario Agenzie")

            Dim lt As List(Of Tariffario) = TariffarioController.GetTariffari(t.ID, Tariffario.Tipologie.Tariffario)
            For Each dt As Tariffario In lt
                dt.ID = Nothing
                dt.IDTariffario = Nothing
            Next
            Me.Tariffari = lt
            bindaTariffari()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub bindaTariffari()
        dg_Tariffario.DataSource = Me.Tariffari
        dg_Tariffario.DataBind()
        'lnk_AggiungiTariffa.Visible = Not Me.Assicurazione.IDTariffario.HasValue
    End Sub

    Protected Sub AggiornaTariffario(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Tariffari As List(Of Tariffario) = Me.Tariffari

        Try
            Dim _Index As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
            Dim _tariffario As Tariffario = _Tariffari(_Index)

            GestioneOgetti.ScriviProprieta(_tariffario, _control.CampoDB, _control.ValoreDB)

            Me.Tariffari = _Tariffari

        Catch ex As Exception
        End Try
    End Sub
#End Region
End Class