Imports SAApplication
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.DataUtility.Serializzazione
Imports SAWeb.Componenti
Imports SAControl.Controlli
Imports DocSA = SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAControl.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Oggetti
Imports System.Net
Imports System.Runtime.Serialization.Json
Imports System.IO
Imports System.Runtime.Serialization
Imports System.Xml

Public Class DocumentoTrasparenza
    Inherits ControlloDocumentoBase

    Private Property GeneraSversamento() As Boolean
        Get
            Return ViewState("GeneraSversamento")
        End Get
        Set(ByVal value As Boolean)
            ViewState("GeneraSversamento") = value
        End Set
    End Property
    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.TrasparenzaController,SAApplication, Version=1.0.0.0"
        End Get
    End Property
    Public Property ListaDocumentiAllegati() As List(Of ElementoFascicolo)
        Get
            If ViewState("ListaDocumentiAllegati") Is Nothing Then ViewState("ListaDocumentiAllegati") = SalvaDatiTemporanei(New List(Of ElementoFascicolo))
            Return LeggiDatiTemporanei(ViewState("ListaDocumentiAllegati"))
        End Get
        Set(ByVal Value As List(Of ElementoFascicolo))
            If ViewState("ListaDocumentiAllegati") Is Nothing Then
                If Value Is Nothing Then Value = New List(Of ElementoFascicolo)
            End If
            ViewState("ListaDocumentiAllegati") = SalvaDatiTemporanei(Value)

        End Set
    End Property
    Private Property Azione() As String
        Get
            Return ViewState("Azione")
        End Get
        Set(ByVal value As String)
            ViewState("Azione") = value
        End Set
    End Property
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Select Case _aut.ID.ToLower
                Case "AUT_Provincia".ToLower
                    If Not String.IsNullOrEmpty(_aut.ValoreDB) Then
                        Dim _TipoFornitore As TipoGenerico = TipoGenericoController.GetOggetto("CLO", TipoGenerico.TipiGenerici.Fornitore)
                        Dim _Fornitori As List(Of Fornitore) = FornitoreController.GetFornitori(Nothing, Integer.Parse(_aut.ValoreDB), Nothing, Nothing, Nothing, Nothing, _TipoFornitore.ID, Nothing, Nothing)
                        _Fornitori = _Fornitori.FindAll(Function(_Fo) _Fo.Trasparenza)
                        StrumentiControllo.RiempiListe(DDL_Operatore.Items, _Fornitori.ToArray, "ID", "Persona.Denominazione", True, True)
                    End If
            End Select
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub
    Private Property GeneraStampa() As Boolean
        Get
            Return ViewState("GeneraStampa")
        End Get
        Set(ByVal value As Boolean)
            ViewState("GeneraStampa") = value
        End Set
    End Property

#Region "Metodi Documento"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim fun As New Funzione
            Try
                fun = FunzioneController.getOggetto("AnnTra", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
            Catch ex As Exception

            End Try
            Dim _Trasparenza As DocSA.Trasparenza = Me.Documento
            cmd_Inserisci.Visible = Not _Trasparenza.ID.HasValue
            cmd_SavaInBozza.Visible = _Trasparenza.ID.HasValue
            cmd_CollegaPratica.Visible = _Trasparenza.ID.HasValue
            cmd_Annulla.Visible = fun.Sicurezza.Visualizza AndAlso (_Trasparenza.ID.HasValue AndAlso _Trasparenza.CodiceStatoDocumento <> "3")
            cmd_Chiudi.Visible = (_Trasparenza.ID.HasValue AndAlso (_Trasparenza.CodiceStatoDocumento = "1" OrElse _
                                                                    _Trasparenza.CodiceStatoDocumento = "7" OrElse _
                                                                    _Trasparenza.CodiceStatoDocumento = "4" OrElse _
                                                                    _Trasparenza.CodiceStatoDocumento = "8" OrElse _
                                                                   _Trasparenza.CodiceStatoDocumento = "5" OrElse _
                                                                   _Trasparenza.CodiceStatoDocumento = "6") AndAlso Request.Params("IDTraccia") IsNot Nothing)

            Select Case _Trasparenza.CodiceStatoDocumento
                Case "1", "4", "8", "7" : cmd_Chiudi.Text = "I Validazione Doc. Trasparenza"
                Case "5", "6" : cmd_Chiudi.Text = "Chiudi Doc. Trasparenza"
            End Select


            lis_Veicoli.ValoreDB = _Trasparenza.Veicoli

            'GecTrattaEvento.ValoreDB = _Trasparenza.Tratta
            If _Trasparenza.DataIncidente.HasValue Then
                txt_DataIncidente.ValoreDB = _Trasparenza.DataIncidente.Value.ToString("dd/MM/yyyy HH:mm:ss")
            Else
                txt_DataIncidente.ValoreDB = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString
            End If
            'ToShortDateString & " " & _Trasparenza.DataIncidente.Value.ToLongTimeString

            If _Trasparenza.DataImportazioneDigiWrite.HasValue Then lbl_DigiWrite.ValoreDB = _Trasparenza.DataImportazioneDigiWrite
            If _Trasparenza.DataOperazione.HasValue Then lbl_DataOperazione.ValoreDB = _Trasparenza.DataOperazione
            If _Trasparenza.DataChiusura.HasValue Then txt_DataChiusura.ValoreDB = _Trasparenza.DataChiusura
            If Not String.IsNullOrEmpty(_Trasparenza.UtenteOperazione) Then lbl_UtenteOperatore.ValoreDB = _Trasparenza.UtenteOperazione
            If Not String.IsNullOrEmpty(_Trasparenza.UtenteInserimento) Then lbl_UtenteInserimento.ValoreDB = _Trasparenza.UtenteInserimento
            If Not String.IsNullOrEmpty(_Trasparenza.UtenteChiusura) Then lbl_UtenteChiusura.ValoreDB = _Trasparenza.UtenteChiusura
            If _Trasparenza.PertinenzeDanneggiate.HasValue Then chk_PertDanneggiate.ValoreDB = _Trasparenza.PertinenzeDanneggiate
            If _Trasparenza.PresenzaFeriti.HasValue Then chk_PresenzaFeriti.ValoreDB = _Trasparenza.PresenzaFeriti
            If _Trasparenza.PresenzaTestimoni.HasValue Then chk_PresenzaTestimoni.ValoreDB = _Trasparenza.PresenzaTestimoni
            If _Trasparenza.NumeroFeriti.HasValue Then txt_NumeroFeriti.ValoreDB = _Trasparenza.NumeroFeriti
            If _Trasparenza.NumeroTestimoni.HasValue Then txt_NumeroTestimoni.ValoreDB = _Trasparenza.NumeroTestimoni
            If _Trasparenza.NumeroTestimoniRiferiti.HasValue Then chk_NumTestimoniRif.ValoreDB = _Trasparenza.NumeroTestimoniRiferiti
            If _Trasparenza.NumeroTestimoniVerificato.HasValue Then chk_NumTestimoniVer.ValoreDB = _Trasparenza.NumeroTestimoniVerificato
            If _Trasparenza.PresenzaPedoni.HasValue Then chk_Pedoni.ValoreDB = _Trasparenza.PresenzaPedoni
            If _Trasparenza.NumeroPedoni.HasValue Then txt_NumPedoni.ValoreDB = _Trasparenza.NumeroPedoni
            If _Trasparenza.CAI.HasValue Then chk_CAI.ValoreDB = _Trasparenza.CAI
            If _Trasparenza.PRA.HasValue Then chk_PRA.ValoreDB = _Trasparenza.PRA
            If _Trasparenza.LatitudineArrivoOperatore.HasValue Then txt_LatitudineArrivoOperatore.ValoreDB = _Trasparenza.LatitudineArrivoOperatore
            If _Trasparenza.LongitudineArrivoOperatore.HasValue Then txt_LongitudineArrivoOperatore.ValoreDB = _Trasparenza.LongitudineArrivoOperatore
            If _Trasparenza.LatitudineArrivoOperatore.HasValue AndAlso _Trasparenza.LongitudineArrivoOperatore.HasValue Then
                HL_apriMappa.NavigateUrl = String.Format("http://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:green%7Clabel:CL%7C{0},{1}&zoom=17&size=400x400&sensor=false", _Trasparenza.LatitudineArrivoOperatore.ToString.Replace(",", "."), _Trasparenza.LongitudineArrivoOperatore.ToString.Replace(",", "."))
                HL_apriMappa.Visible = True
            End If
            If _Trasparenza.DataPresaInCarico.HasValue Then txt_DataPresaInCarico.ValoreDB = _Trasparenza.DataPresaInCarico
            txt_NoteNotifica.ValoreDB = _Trasparenza.NoteNotifica
            txt_NoteGestore.ValoreDB = _Trasparenza.NoteGestore
            If _Trasparenza.Meteo IsNot Nothing AndAlso _Trasparenza.Meteo.ID.HasValue Then rdbl_Meteo.ValoreDB = _Trasparenza.Meteo.ID
            If _Trasparenza.FondoStradale IsNot Nothing AndAlso _Trasparenza.FondoStradale.ID.HasValue Then rdbl_FondoStradale.ValoreDB = _Trasparenza.FondoStradale.ID
            If _Trasparenza.Morti.HasValue Then chk_Morti.ValoreDB = _Trasparenza.Morti
            If _Trasparenza.NumeroMorti.HasValue Then txt_NumeroMorti.ValoreDB = _Trasparenza.NumeroMorti
            If _Trasparenza.GravitaIncidente IsNot Nothing AndAlso _Trasparenza.GravitaIncidente.ID.HasValue Then rdl_GravitaIncidente.ValoreDB = _Trasparenza.GravitaIncidente.ID
            txt_CompilatoreModulo.ValoreDB = _Trasparenza.Operatore.CompilatoreModulo
            If _Trasparenza.NoFotoCorpo.HasValue Then chk_NoFotoCorpo.ValoreDB = _Trasparenza.NoFotoCorpo
            If _Trasparenza.NoFotoCittadino.HasValue Then chk_NoFotoCittadino.ValoreDB = _Trasparenza.NoFotoCittadino
            txtCorpoIntervenuto.ValoreDB = _Trasparenza.CorpoInLoco

            If Not String.IsNullOrEmpty(_Trasparenza.Descrizione) Then txt_Note.ValoreDB = _Trasparenza.Descrizione
            ' If _Trasparenza.IndirizzoIncidente.ID.HasValue Then GeIndi_Indirizzo.ValoreDB = _Trasparenza.IndirizzoIncidente
            'If Not String.IsNullOrEmpty(_Trasparenza.Richiedente) Then txt_Richiedente.ValoreDB = _Trasparenza.Richiedente
            If _Trasparenza.ID.HasValue Then
                Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(Me.IdentitaCorrente.ID, _Trasparenza.ID)
                Dim Elem As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(El) Not String.IsNullOrEmpty(El.Chiave) AndAlso El.Chiave = "Sversamento Allegato")
                If Elem IsNot Nothing Then
                    tr_Pratica.Visible = True
                    lnk_Pra.Text = "<b>Numero " & Elem.DocumentoAllegato.Numero & "</b>"
                    lnk_Pra.NavigateUrl = "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Elem.DocumentoAllegato.ID
                    cmd_CollegaPratica.Visible = False
                End If

            End If

            If _Trasparenza.Tratta.IdTratta.HasValue OrElse _Trasparenza.Tratta.IdProvincia.HasValue OrElse (_Trasparenza.Tratta.Latitudine AndAlso _Trasparenza.Tratta.Longitudine) Then
                GeTrattaEvento1.DataIntervento = _Trasparenza.DataIncidente
                GeTrattaEvento1.ValoreDB = _Trasparenza.Tratta
            End If
            Dim IDProvincia As Integer? = _Trasparenza.Tratta.IdProvincia
            If _Trasparenza.IDProvinciaOperatore.HasValue Then
                AUT_Provincia.ValoreDB = _Trasparenza.IDProvinciaOperatore
                AUT_Provincia.Text = _Trasparenza.ProvinciaOperatore
                IDProvincia = _Trasparenza.IDProvinciaOperatore
            End If
            If IDProvincia.HasValue Then
                Dim _TipoFornitore As TipoGenerico = TipoGenericoController.GetOggetto("CLO", TipoGenerico.TipiGenerici.Fornitore)
                Dim _Fornitori As List(Of Fornitore) = FornitoreController.GetFornitori(Nothing, IDProvincia, Nothing, Nothing, If(_Trasparenza.Tratta.IdTratta.HasValue AndAlso _Trasparenza.Tratta.IdProvincia = IDProvincia, _Trasparenza.Tratta.IdTratta, Nothing), Nothing, _TipoFornitore.ID, Nothing, Nothing)
                If _Fornitori.Count = 0 Then _
                    _Fornitori = FornitoreController.GetFornitori(Nothing, IDProvincia, Nothing, Nothing, Nothing, Nothing, _TipoFornitore.ID, Nothing, Nothing)
                StrumentiControllo.RiempiListe(DDL_Operatore.Items, _Fornitori.ToArray, "ID", "Persona.Denominazione", True, True)
                If DDL_Operatore.Items.Count = 0 Then _
                     StrumentiControllo.RiempiListe(DDL_Operatore.Items, _Fornitori.ToArray, "ID", "Persona.Denominazione", True, True)

            End If
            If _Trasparenza.Chiamante.Zona.IdComune.HasValue Then
                Chiamante1.CambiaComune(_Trasparenza.Chiamante.Zona.IdComune)
            ElseIf _Trasparenza.Tratta.IdComune.HasValue Then
                Chiamante1.CambiaComune(_Trasparenza.Tratta.IdComune)
            ElseIf _Trasparenza.Tratta.IdTratta.HasValue Then
                Dim _Tratta As Zona = ZonaController.GetTratta(_Trasparenza.Tratta.IdTratta)
                Chiamante1.CambiaComune(_Tratta.IdComune)
            End If
            If _Trasparenza.Chiamante.TipoChiamante.ID.HasValue Then
                Chiamante1.SolaLettura = Sez_Chiamante.SolaLettura
                Chiamante1.ValoreDB = _Trasparenza.Chiamante
            End If

            If _Trasparenza.Operatore.ID.HasValue Then

                img_contatti.Visible = (True And Not Sez_Operatore.SolaLettura)
                hm_contatti.DynamicContextKey = _Trasparenza.Operatore.Fornitore.ID
                DDL_Operatore.ValoreDB = New ListItem(_Trasparenza.Operatore.Fornitore.Persona.Denominazione, _Trasparenza.Operatore.Fornitore.ID)
                Dim _Fornitore As Fornitore = FornitoreController.getOggetto(_Trasparenza.Operatore.Fornitore.ID)
                _Fornitore.ListaPenne = FornitoreController.ListaPenneFornitore(_Fornitore.ID)
                cmd_InvioNotifica.Visible = (_Fornitore.ListaPenne IsNot Nothing AndAlso _Fornitore.ListaPenne.Count > 0) AndAlso ((_Trasparenza.CodiceStatoDocumento = "1" OrElse _
                                                                  _Trasparenza.CodiceStatoDocumento = "4" OrElse _
                                                                  _Trasparenza.CodiceStatoDocumento = "7") AndAlso Not _Trasparenza.Operatore.DataChiamata.HasValue)
                ltr_NoteSalaOperativa.Text = "<b>Note sala operativa</b><hr />" & _Fornitore.NoteSalaOperativa
                img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(_Fornitore.NoteSalaOperativa)
                Dim DTForn As DataTable = FornitoreController.StatisticaMezziInterventoTrasparenza(Integer.Parse(DDL_Operatore.ValoreDB))
                rpt_ContatoreMezzi.DataSource = DTForn
                rpt_ContatoreMezzi.DataBind()
                If DTForn.Rows.Count = 0 Then rpt_ContatoreMezzi.Visible = False
                StrumentiControllo.RiempiListe(ddl_mezzo.Items, VeicoloController.GetVeicoliFornitore(Integer.Parse(DDL_Operatore.ValoreDB)).ToArray, "ID", "MatricolaConMezzo", True, True)
                If _Trasparenza.Operatore.Mezzo.ID.HasValue Then ddl_mezzo.ValoreDB = _Trasparenza.Operatore.Mezzo.ID
                If _Trasparenza.Operatore.DataArrivo.HasValue Then txt_DataArrivo.ValoreDB = _Trasparenza.Operatore.DataArrivo
                If _Trasparenza.Operatore.DataChiamata.HasValue Then txt_DataChiamata.ValoreDB = _Trasparenza.Operatore.DataChiamata
            End If
            If Sez_Allegati.Visible And _Trasparenza.ID.HasValue Then
                Try
                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(Me.IdentitaCorrente.ID, Me.Documento.ID)
                    Me.ListaDocumentiAllegati = _Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.Chiave = "Allegati Trasparenza" OrElse Ele.Chiave = "Stampa Trasparenza")
                    BindaAllegati()
                Catch ex As Exception
                    Throw ex
                End Try
            End If


            'If _Trasparenza.TipoSMSAPP.HasValue Then

            '    Using dm As New DataManager(ConfigurationManager.ConnectionStrings("SaMob").ConnectionString)
            'gv_ListaChiamate.Visible = False
            'Dim dt As DataTable
            'dt = dm.GetDataTable("SELECT * FROM MobTrasparenze WHERE IdDatiDocTrasparenza=" & _Trasparenza.ID)
            'Dim dr As DataRow = dt.Rows(0)

            'If Not IsDBNull(dr("Comune")) Then ltr_ComuneSPSAPP.Text = dr("Comune")
            'If Not IsDBNull(dr("Provincia")) Then ltr_ProvinciaSMSAPP.Text = dr("Provincia")
            'If Not IsDBNull(dr("Indirizzo")) Then ltr_IndirizzoSMSAPP.Text = dr("Indirizzo")
            'If Not IsDBNull(dr("Meteo")) Then ltr_MeteoSMSAPP.Text = dr("Meteo")
            'If Not IsDBNull(dr("FondoStradale")) Then ltr_FondoStradaleSMSAPP.Text = dr("FondoStradale").replace("Sole", "Asciutto")
            'If Not IsDBNull(dr("PresenzaTestimoni")) Then chk_PresenzaTestimoniSMSAPP.Checked = dr("PresenzaTestimoni")
            'If Not IsDBNull(dr("NumeroTestimoni")) Then ltr_NumeroTestimoniSMSAPP.Text = dr("NumeroTestimoni")
            'If Not IsDBNull(dr("PresenzaFeriti")) Then chk_PresenzaFeritiSMSAPP.Checked = dr("PresenzaFeriti")
            'If Not IsDBNull(dr("NumeroFeriti")) Then ltr_NumeroFeritiSMSAPP.Text = dr("NumeroFeriti")
            'If Not IsDBNull(dr("Note")) Then ltr_NoteSMSAPP.Text = dr("Note")
            'Select Case _Trasparenza.TipoSMSAPP.Value
            '    Case 1 : ltr_TipologiaSMSAPP.Text = "Chiamata"
            '    Case 2 : ltr_TipologiaSMSAPP.Text = "Messaggio"
            '    Case 3 : ltr_TipologiaSMSAPP.Text = "Autocertificazione"
            '    Case 4 : ltr_TipologiaSMSAPP.Text = "Recorder"
            'End Select
            'dt = dm.GetDataTable("SELECT * FROM MobTrasparenzeVeicoli WHERE IdDatiDocTrasparenza=" & _Trasparenza.ID)
            'gv_VeicoliSMSAPP.DataSource = dt
            'gv_VeicoliSMSAPP.DataBind()
            '        End Using
            'Else
            'pnl_DatiSMSApp.Visible = False
            'Using dm As New DataManager
            '    Dim dt As DataTable
            '    Try
            '        dt = dm.GetDataTable("SELECT * FROM VistaChiamateScatoleTrasparenza WHERE Protocollo='" & _Trasparenza.Numero & "'")
            '        gv_ListaChiamate.DataSource = dt
            '        gv_ListaChiamate.DataBind()
            '    Catch ex As Exception
            '    End Try
            'End Using
            'End If

        End If
    End Sub
    Private Function ScriviTrasparenza(ByVal DM As SAApplication.DataManager, _Trasparenza As DocSA.Trasparenza) As DocSA.Trasparenza
        GestioneOgetti.ScriviProprieta(_Trasparenza, "DataIncidente", txt_DataIncidente.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Operatore.Fornitore.ID", DDL_Operatore.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Operatore.IDFornitore", DDL_Operatore.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Operatore.Mezzo.ID", ddl_mezzo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Operatore.DataArrivo", txt_DataArrivo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Operatore.DataChiamata", txt_DataChiamata.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "PertinenzeDanneggiate", chk_PertDanneggiate.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Descrizione", txt_Note.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "PresenzaTestimoni", chk_PresenzaTestimoni.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NumeroTestimoni", txt_NumeroTestimoni.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NumeroTestimoniRiferiti", chk_NumTestimoniRif.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NumeroTestimoniVerificato", chk_NumTestimoniVer.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "PresenzaFeriti", chk_PresenzaFeriti.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NumeroFeriti", txt_NumeroFeriti.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "PresenzaPedoni", chk_Pedoni.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NumeroPedoni", txt_NumPedoni.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "IDProvinciaOperatore", AUT_Provincia.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "DataChiusura", txt_DataChiusura.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "CAI", chk_CAI.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "PRA", chk_PRA.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Meteo.ID", rdbl_Meteo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "FondoStradale.ID", rdbl_FondoStradale.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Morti", chk_Morti.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NumeroMorti", txt_NumeroMorti.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "Operatore.CompilatoreModulo", txt_CompilatoreModulo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NoFotoCorpo", chk_NoFotoCorpo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NoFotoCittadino", chk_NoFotoCittadino.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza.GravitaIncidente, "ID", rdl_GravitaIncidente.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "CorpoInLoco", txtCorpoIntervenuto.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "DataPresaInCarico", txt_DataPresaInCarico.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NoteNotifica", txt_NoteNotifica.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Trasparenza, "NoteGestore", txt_NoteGestore.ValoreDB)


        _Trasparenza.Veicoli = lis_Veicoli.ValoreDB
        _Trasparenza.Tratta = GeTrattaEvento1.ValoreDB
        _Trasparenza.Chiamante = Chiamante1.ValoreDB
        For Each _Veicolo As VeicoloTrasparenza In _Trasparenza.Veicoli
            If Not _Veicolo.Veicolo.Marca.ID.HasValue Then
                Select Case _Veicolo.Veicolo.TipoVeicolo.ID
                    Case 3 : _Veicolo.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("MOTOCICLO")
                    Case 2 : _Veicolo.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTOCARRO")
                    Case Else : _Veicolo.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTOVETTURA")
                End Select
            End If

            If Not _Veicolo.Veicolo.Modello.ID.HasValue Then _
            _Veicolo.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_Veicolo.Veicolo.IDMarca, "SCONOSCIUTA")
        Next

        _Trasparenza.IDUtente = Me.IdentitaCorrente.ID
        Return _Trasparenza
    End Function

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(DM, _SalvaInBozza)
        Dim _Trasparenza As DocSA.Trasparenza = Me.Documento
        ScriviTrasparenza(DM, _Trasparenza)
        Controlli(_Trasparenza)
        If Not Me.ManagerErrori.InErrore Then
            _Trasparenza = TrasparenzaController.Aggiorna(DM, _Trasparenza)
            If GeneraSversamento Then
                Dim _TipoWorkFlow As Oggetti.EntitaWorkFlow.TipoWorkFlow = SAApplication.Controller.EntitaWorkFlow.TipoWorkFlowController.GetOggetto(Me.IdentitaCorrente.ID, "InsPra", Me.IdentitaCorrente.IdCommittente)
                Dim _ModelloDoc As ModelloDocumento = _TipoWorkFlow.Passi.GetFirst().Documento
                Dim _WorkFlow As New Oggetti.WorkFlow
                _WorkFlow.IDUtente = Me.IdentitaCorrente.ID
                _WorkFlow.TipoWorkFlow = _TipoWorkFlow
                _WorkFlow = SAApplication.Controller.WorkFlowController.Aggiorna(DM, _WorkFlow)
                Dim _Sversamento As New DocSA.Pratica
                _Sversamento.ModelloDocumento = _ModelloDoc
                _Sversamento.IDUtente = Me.IdentitaCorrente.ID
                _Sversamento.Committente.ID = Me.IdentitaCorrente.IdCommittente
                _Sversamento.Chiamante = _Trasparenza.Chiamante.Clone
                _Sversamento.Zona = _Trasparenza.Tratta
                _Sversamento.IndirizzoIncidente = _Trasparenza.Tratta.Indirizzo
                _Sversamento.CLO = New List(Of InterventoPratica)
                Dim _Inter As InterventoPratica = _Trasparenza.Operatore.Clone
                _Sversamento.CLO.Add(_Inter)
                _Sversamento.Veicoli = New List(Of Veicolo)
                For Each _Ve As VeicoloTrasparenza In _Trasparenza.Veicoli
                    _Sversamento.Veicoli.Add(_Ve.Veicolo.Clone)
                Next
                Dim _Tariffario As Tariffario = TariffarioController.GetOggetto(Tariffario.Tipologie.TipoIncidente, "NOR")
                _Sversamento.IDTipoTariffarioTipoIncidente = _Tariffario.IDTipoTariffario
                Dim TipiFornitori As New List(Of TipoGenerico)
                TipiFornitori.Add(TipoGenericoController.GetOggetto(DM, "Enti", TipoGenerico.TipiGenerici.Fornitore))
                TipiFornitori.Add(TipoGenericoController.GetOggetto(DM, "Sup", TipoGenerico.TipiGenerici.Fornitore))
                TipiFornitori.Add(TipoGenericoController.GetOggetto(DM, "Ref", TipoGenerico.TipiGenerici.Fornitore))
                TipiFornitori.Add(TipoGenericoController.GetOggetto(DM, "Com", TipoGenerico.TipiGenerici.Fornitore))
                _Sversamento.Fornitori = (FornitoreController.GetFornitori(Nothing, _Trasparenza.Tratta.IdProvincia, _Trasparenza.Tratta.IdComune, _Trasparenza.Tratta.IDStrada, _Trasparenza.Tratta.IdTratta, Nothing, TipiFornitori, True))
                _Sversamento.IDUtente = Me.IdentitaCorrente.ID
                _Sversamento = PraticaController.Aggiorna(DM, _Sversamento)
                Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, _Trasparenza.ID)
                Dim _Elem As New ElementoFascicolo
                _Elem.DocumentoAllegato = _Sversamento
                _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Documento
                _Elem.Chiave = "Sversamento Allegato"
                _Fascicolo.ElementiFascicolo.Add(_Elem)
                FascicoloController.Aggiorna(DM, _Fascicolo)
                Dim _Nastro As New SAApplication.Controller.EntitaWorkFlow.NastroController(DM, Me.IdentitaCorrente.ID, _WorkFlow, _Sversamento)
                _Nastro.IniziaProcesso(Me.IdentitaCorrente.ID, False)
                _Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, _Sversamento.ID)
                _Elem = New ElementoFascicolo
                _Elem.DocumentoAllegato = _Trasparenza
                _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Documento
                _Elem.Chiave = "Trasparenza Allegata"
                _Fascicolo.ElementiFascicolo.Add(_Elem)
                FascicoloController.Aggiorna(DM, _Fascicolo)
            End If
        End If
    End Sub
    Private Sub Controlli(ByVal _Trasparenza As DocSA.Trasparenza)
        'If Sez_Veicoli.Visible = True AndAlso (_Trasparenza.Veicoli Is Nothing OrElse _Trasparenza.Veicoli.Count < 2) Then
        '    Me.ManagerErrori.Errori.Push(New Errore("", "Indicare almeno due veicoli!", "", Me.IdentitaCorrente, Errore.Severity.Info))
        '    Return
        'End If

        'If Sez_Generali.Visible = True AndAlso Not _Trasparenza.Operatore.ID.HasValue Then
        '    Me.ManagerErrori.Errori.Push(New Errore("", "Indicare l'operatore intervenuto!", "", Me.IdentitaCorrente, Errore.Severity.Info))
        '    Return
        'End If

        If Sez_Dove.Visible = True AndAlso Not _Trasparenza.Tratta.IdTratta.HasValue Then
            Me.ManagerErrori.Errori.Push(New Errore("", "Indicare la tratta dove è avvenuto l'incidente!", "", Me.IdentitaCorrente, Errore.Severity.Info))
            Return
        End If

        If Sez_Operatore.Visible = True AndAlso Not String.IsNullOrEmpty(_Trasparenza.Stato) AndAlso GestioneOgetti.NothingOrMinValue(_Trasparenza.Operatore.Fornitore.ID) Then
            Me.ManagerErrori.Errori.Push(New Errore("", "Indicare l'Operatore!", "", Me.IdentitaCorrente, Errore.Severity.Info))
            Return
        End If


        If Sez_Veicoli.Visible = True AndAlso _Trasparenza.Veicoli IsNot Nothing Then
            If _Trasparenza.Veicoli.FindIndex(Function(Ve) Ve.ElementiDanneggiati IsNot Nothing AndAlso _
                                               Ve.ElementiDanneggiati.FindIndex(Function(Ele) Ele.GradoDanno Is Nothing OrElse Not Ele.GradoDanno.ID.HasValue) > -1) > -1 Then
                Me.ManagerErrori.Errori.Push(New Errore("", "Valorizzare il grado del danno per tutti gli elementi inseriti!", "", Me.IdentitaCorrente, Errore.Severity.Info))
                Return
            End If
            If _Trasparenza.Veicoli.FindIndex(Function(Ve) Not Ve.Veicolo.Modello.ID.HasValue) > -1 Then
                Me.ManagerErrori.Errori.Push(New Errore("", "Valorizzare il modello del veicolo!", "", Me.IdentitaCorrente, Errore.Severity.Info))
            End If
        End If


    End Sub
    Public Overrides Sub PostCommit(ByVal DM As DataManager)
        MyBase.PostCommit(DM)
        Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo = Nothing
        If Not Sez_Allegati.SolaLettura Then
            Dim _Allegati As List(Of ElementoFascicolo) = Me.ListaDocumentiAllegati
            _Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, Me.Documento.ID)
            For Each _Ele As ElementoFascicolo In _Fascicolo.ElementiFascicolo
                Dim ElELambda As ElementoFascicolo = _Ele
                If _Ele.Chiave = "Allegati Trasparenza" Then
                    Dim index As Integer = _Allegati.FindIndex(Function(All) All.ID.HasValue AndAlso All.ID = ElELambda.ID)
                    If index <> -1 Then
                        _Ele = _Allegati(index)
                    ElseIf Not _Ele.Risorsa.NomeFile.Contains("ModuloDefinitivo") Then
                        _Ele.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Ele.IdUtenteCancellazione = Me.IdentitaCorrente.ID
                    End If
                End If
            Next

            For Each _Ele As ElementoFascicolo In _Allegati
                If Not _Ele.ID.HasValue Then
                    _Fascicolo.ElementiFascicolo.Add(_Ele)
                End If
            Next
            FascicoloController.Aggiorna(DM, _Fascicolo)
        End If
        If GeneraSversamento Then
            If _Fascicolo Is Nothing Then _Fascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, Me.Documento.ID)
            Dim _Ele As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(El) Not String.IsNullOrEmpty(El.Chiave) AndAlso El.Chiave = "Sversamento Allegato")
            Dim Doc As Oggetti.Documento = _Ele.DocumentoAllegato
            Doc.Inserito = True
            SAApplication.Controller.DocumentoController.Aggiorna(DM, Doc)
        End If
        If GeneraStampa Then
            ' GeneraStampa = False
            'StampaModulo(DM, "StampaTrasparenza.rdlc")
        End If
    End Sub

    Private Sub cmd_SavaInBozza_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_SavaInBozza.Click
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub
    Private Sub cmd_Inserisci_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Inserisci.Click
        CType(Me.Page, PaginaBase).Salva(False)
    End Sub
    Private Sub cmd_CollegaPratica_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_CollegaPratica.Click
        GeneraSversamento = True
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub

    Public Overrides Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As System.Collections.Generic.List(Of SAApplication.Oggetti.Supporto.Stampa)
        Return Nothing
    End Function
    Private Sub Stampe(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click
        MostraStampa(DirectCast(sender, GeLinkButton).CommandArgument)
    End Sub


    Private Function StampaModulo(dm As DataManager, ByVal NomeReport As String) As Stampa
        Dim _Stampa As New Stampa
        'Dim redirect As Boolean


        _Stampa.FileStampa = NomeReport
        _Stampa.Risorsa.NomeFile = "ModuloTrasparenza.pdf"
        _Stampa = TrasparenzaController.Stampa(dm, Me.Documento, _Stampa)
        Dim ef As ElementoFascicolo
        Try
            ef = ElementoFascicoloController.getOggetto(dm, IDDatiDocumento, "Stampa Trasparenza")
            RisorsaController.Elimina(ef.Risorsa.ID)

        Catch ex As Exception
            ef = New ElementoFascicolo
            With ef
                .IDDatiDocumento = IDDatiDocumento
                .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                .Descrizione = "Modulo Trasparenza"
                .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                .Chiave = "Stampa Trasparenza"
            End With
        End Try

        With ef
            .Risorsa = _Stampa.Risorsa
        End With
        ElementoFascicoloController.Aggiorna(dm, ef)
        Return _Stampa
    End Function


    Private Sub MostraStampa(ByVal NomeReport As String)





        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            Dim _Stampa As Stampa = StampaModulo(dm, NomeReport)




            ' My.Computer.FileSystem.WriteAllBytes("c:/temp/pippd.pdf", _Stampa.Risorsa.ByteData, False)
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

        'If redirect Then Response.Redirect(Request.RawUrl, False)

    End Sub
#End Region

#Region "Allegati"
    Private Sub lnk_AggiungiAllegato_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnk_AggiungiAllegato.Click
        Dim _Lista As List(Of ElementoFascicolo) = Me.ListaDocumentiAllegati
        Dim _Elemento As New ElementoFascicolo
        _Elemento.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
        _Elemento.Chiave = "Allegati Trasparenza"
        _Lista.Add(_Elemento)
        Me.ListaDocumentiAllegati = _Lista
        BindaAllegati()
    End Sub
    Private Sub BindaAllegati()
        gv_Allegati.DataSource = Me.ListaDocumentiAllegati
        gv_Allegati.DataBind()
    End Sub

    Private Sub gv_Allegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Allegati.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ris As GeRisorsaManager = e.Row.FindControl("Ris_Allegato")
            ris.ValoreDB = DirectCast(e.Row.DataItem, ElementoFascicolo).Risorsa
            Dim del As GeLinkButton = e.Row.FindControl("cmd_Delete")
            del.SolaLettura = Sez_Allegati.SolaLettura
            ' AddHandler ris.RisorsaCaricata, New GeRisorsaManager.RisorsaCaricataHandler(AddressOf UpdateRisorsa)
        End If
    End Sub
    Private Sub gv_Allegati_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_Allegati.RowDeleting
        Dim _Lista As List(Of ElementoFascicolo) = Me.ListaDocumentiAllegati
        _Lista.RemoveAt(e.RowIndex)
        Me.ListaDocumentiAllegati = _Lista
        BindaAllegati()
    End Sub
    Protected Sub UpdateRisorsa(ByVal sender As Object, ByVal _Risorsa As Risorsa)
        Dim row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
        Dim _Lista As List(Of ElementoFascicolo) = Me.ListaDocumentiAllegati
        Dim _Elemento As ElementoFascicolo = _Lista(row.RowIndex)
        _Elemento.Risorsa = _Risorsa
        Me.ListaDocumentiAllegati = _Lista

    End Sub

#End Region


    Private Sub GeTrattaEvento1_TrattaChange(ByVal _Tratta As SAApplication.Oggetti.Supporto.Anagrafica.Zona) Handles GeTrattaEvento1.TrattaChange
        If _Tratta.IdTratta.HasValue OrElse Not GestioneOgetti.NothingOrMinValue(_Tratta.IdProvincia) Then
            If GestioneOgetti.NothingOrMinValue(_Tratta.IdProvincia) Then _
                _Tratta = ZonaController.GetTratta(_Tratta.IdTratta)

            Dim _TipoFornitore As TipoGenerico = TipoGenericoController.GetOggetto("CLO", TipoGenerico.TipiGenerici.Fornitore)
            '(String.IsNullOrEmpty(AUT_Provincia.ValoreDB) OrElse _Tratta.IdProvincia <> AUT_Provincia.ValoreDB) AndAlso
            If DDL_Operatore.SelectedIndex < 1 Then
                AUT_Provincia.ValoreDB = ""
                AUT_Provincia.Text = ""
                Dim _Fornitori As List(Of Fornitore) = FornitoreController.GetFornitori(Nothing, _Tratta.IdProvincia, _Tratta.IdComune, _Tratta.IDStrada, _Tratta.IdTratta, Nothing, _TipoFornitore.ID, Nothing, Nothing)
                'If _Fornitori.Count = 0 Then _Fornitori = FornitoreController.GetFornitori(Nothing, _Tratta.IdProvincia, Nothing, Nothing, Nothing, Nothing, _TipoFornitore.ID, Nothing, Nothing)
                _Fornitori = _Fornitori.FindAll(Function(_Fo) _Fo.Trasparenza)
                StrumentiControllo.RiempiListe(DDL_Operatore.Items, _Fornitori.ToArray, "ID", "Persona.Denominazione", True, True)
                'If _Fornitori.Count > 0 AndAlso _Tratta.IdTratta.HasValue Then DDL_Operatore.ValoreDB = New ListItem(_Fornitori(0).Persona.Denominazione, _Fornitori(0).ID)
            End If

            Chiamante1.CambiaComune(_Tratta.IdComune)
        Else
            DDL_Operatore.SelectedIndex = -1
            DDL_Operatore.Items.Clear()
        End If
    End Sub

#Region "      ~*~*~*~*~* Annulla/Chiudi"

    Private Sub cmd_ChiudiPratica_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Chiudi.Click
        Dim Testo As String = ""
        Azione = "Prosegui"
        Select Case Me.Documento.CodiceStatoDocumento
            Case "1", "4" : Testo = "Sicuro di voler mandare avanti il processo di validazione?"
            Case "5", "6" : Testo = "Sicuro di voler chiudere?"
        End Select
        GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Conferma
        GePopUp1.Messaggio = Testo
        GePopUp1.Mostra()

    End Sub
    Private Sub cmd_Annulla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Annulla.Click
        Azione = "Annulla"
        GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Conferma
        GePopUp1.Messaggio = "Sicuro di voler Annullare?"
        GePopUp1.Mostra()
    End Sub

    Private Sub GePopUp1_No_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GePopUp1.No_Click
        Azione = ""
    End Sub
    Private Sub GePopUp1_Si_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GePopUp1.Si_Click


        CType(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=RicTra"
        If Azione = "Annulla" Then
            CType(Me.Page, PaginaBase).Elimina()
        ElseIf Azione = "Prosegui" Then
            Select Case Me.Documento.CodiceStatoDocumento
                Case "5", "6"
                    Dim _Trasparenza As Oggetti.Documenti.Trasparenza = Me.Documento
                    'Dim DM As New DataManager
                    'Try
                    '    DM.BeginTrans()
                    '    StampaModulo(DM, "StampaTrasparenza.rdlc")
                    '    DM.CommitTrans()
                    '    _Trasparenza.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    'Catch ex As Exception

                    'End Try
                    txt_DataChiusura.ValoreDB = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    GeneraStampa = True
                    _Trasparenza.IDUtenteChiusura = Me.IdentitaCorrente.ID
                    Me.Documento = _Trasparenza
            End Select

            CType(Me.Page, PaginaBase).Salva(False)
        End If
    End Sub
    Public Overrides Sub Elimina(ByVal DM As SAApplication.DataManager)
        MyBase.Elimina(DM)
        '  CType(Me.Page, PaginaBase).Salva(False)
        Dim _Trasparenza As Oggetti.Documenti.Trasparenza = DirectCast(Me.Documento, Oggetti.Documenti.Trasparenza)
        ScriviTrasparenza(DM, _Trasparenza)
        _Trasparenza.IDStato = ModelloDocumentoController.getStato(Me.Documento.ModelloDocumento.ID, "3")
        TrasparenzaController.Aggiorna(DM, _Trasparenza)
        WorkFlowController.EliminaProcessi(DM, Me.IdentitaCorrente.ID, _Trasparenza.ID)
    End Sub
#End Region

    Private Sub DDL_Operatore_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_Operatore.SelectedIndexChanged
        If DDL_Operatore.SelectedIndex > 0 Then
            img_contatti.Visible = (True And Not Sez_Operatore.SolaLettura)
            hm_contatti.DynamicContextKey = DDL_Operatore.ValoreDB
            Dim _Fornitore As Fornitore = FornitoreController.getOggetto(Integer.Parse(DDL_Operatore.ValoreDB))
            _Fornitore.ListaPenne = FornitoreController.ListaPenneFornitore(_Fornitore.ID)
            cmd_InvioNotifica.Visible = (_Fornitore.ListaPenne IsNot Nothing AndAlso _Fornitore.ListaPenne.Count > 0) AndAlso (Me.Documento.CodiceStatoDocumento = "1" OrElse _
                                                                  Me.Documento.CodiceStatoDocumento = "4" OrElse _
                                                                  Me.Documento.CodiceStatoDocumento = "7") AndAlso (String.IsNullOrEmpty(txt_DataChiamata.ValoreDB))
            ltr_NoteSalaOperativa.Text = "<b>Note sala operativa</b><hr />" & _Fornitore.NoteSalaOperativa
            img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(_Fornitore.NoteSalaOperativa)
            StrumentiControllo.RiempiListe(ddl_mezzo.Items, VeicoloController.GetVeicoliFornitore(Integer.Parse(DDL_Operatore.ValoreDB)).ToArray, "ID", "MatricolaConMezzo", True, True)
            Dim DT As DataTable = FornitoreController.StatisticaMezziInterventoTrasparenza(Integer.Parse(DDL_Operatore.ValoreDB))
            rpt_ContatoreMezzi.DataSource = DT
            rpt_ContatoreMezzi.DataBind()
            txt_DataChiamata.Text = ""
            If DT.Rows.Count = 0 Then
                rpt_ContatoreMezzi.Visible = False
            Else
                rpt_ContatoreMezzi.Visible = True
            End If

        Else
            img_contatti.Visible = False
        End If
    End Sub
    Protected Sub SetNow(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim _btn As GeLinkButton = DirectCast(sender, GeLinkButton)
            Dim _sez As GeSezione = DirectCast(_btn.Parent, GeSezione)
            Dim _txt As GeTextBox = DirectCast(_sez.FindControl(_btn.CommandArgument), GeTextBox)
            _txt.ValoreDB = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy HH:mm:ss")
        Catch ex As Exception
        End Try
    End Sub




    'Notifica Tablet
    Private Sub cmd_InvioNotifica_Click(sender As Object, e As System.EventArgs) Handles cmd_InvioNotifica.Click
        Dim DM As New DataManager

        Try
            DM.BeginTrans()
            txt_DataChiamata.ValoreDB = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy HH:mm:ss")
            Salva(DM, True)
            Dim _Trasparenza As DocSA.Trasparenza = Me.Documento
            Dim _Fornitore As Fornitore = FornitoreController.getOggetto(DM, _Trasparenza.Operatore.Fornitore.ID)
            Dim _Notifica As New Notifica
            _Notifica.IDUtenteNotifica = _Fornitore.Persona.ID
            _Notifica.Protocollo = _Trasparenza.Numero
            _Notifica.IDUtente = Me.IdentitaCorrente.ID
            _Notifica.TipoNotifica = "trasparenza"
            _Notifica.Descrizione = _Trasparenza.Tratta.Comune & "(" & _Trasparenza.Tratta.Provincia & ")" & _
                If(_Trasparenza.Tratta.IdCircoscrizione.HasValue, " " & _Trasparenza.Tratta.Circoscrizione, "") & " " & _Trasparenza.Tratta.Indirizzo
            _Notifica.IDOggetto = _Trasparenza.ID
            NotificaController.Aggiorna(DM, _Notifica)
            DM.CommitTrans()
            _Fornitore.ListaPenne = FornitoreController.ListaPenneFornitore(_Fornitore.ID)
            Dim url As String = "http://MOBSRV:8083/NotificationPusher/services/NotificationRegistrator/Register" '"http://2.228.12.74:8083/NotificationPusher/services/NotificationRegistrator/Register" '
            For Each _Penna As PennaFornitore In _Fornitore.ListaPenne
                If Not String.IsNullOrEmpty(_Penna.AlfanumericoPenna) Then
                    Dim xml As String = CreaSOAPNotifica(_Penna.AlfanumericoPenna, _Trasparenza.Numero)
                    Dim HTTPReq As System.Net.HttpWebRequest = CreateRHttpRequest(url)
                    Dim soapEnvelopeXml As New XmlDocument()
                    soapEnvelopeXml.LoadXml(xml)
                    Dim stream As IO.Stream = HTTPReq.GetRequestStream()
                    soapEnvelopeXml.Save(stream)
                    Dim _RisultatoXml As XDocument = GetResponseXML(HTTPReq)
                    Dim ns As XNamespace = "http://services.notifications.org.com"
                    Dim Token As XElement = _RisultatoXml.Descendants(ns + "RegisterResponse").First.Element("return")
                End If
            Next
            If String.IsNullOrEmpty(DirectCast(Me.Page, PaginaBase).PopUp.Redirect) Then DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/workflow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & _Trasparenza.ID.ToString
            DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = "Il documento <b>Trasparenza</b>"
            If Not String.IsNullOrEmpty(_Trasparenza.Numero) Then DirectCast(Me.Page, PaginaBase).PopUp.Messaggio &= " numero <b>" + _Trasparenza.Numero + "/" + _Trasparenza.Anno.ToString + "</b>"
            'Me.PopUp.Messaggio &= String.Format(" rif. <a href='{0}' title='Vai al riferimento' style='text-decoration:underline'>{1}</a>", SAApplication.Utility.Varie.RootApplicazione & "/workflow/Turing.aspx?codfun=turing&IdDatiDoc=" & Doc.ID.ToString, Doc.ID.ToString)
            DirectCast(Me.Page, PaginaBase).PopUp.Messaggio &= " rif. <b>" & _Trasparenza.ID.ToString & "</b>"
            DirectCast(Me.Page, PaginaBase).PopUp.Messaggio &= "<br /><br /> è stato <b>notificato</b> correttamente al CLO di competenza."
            DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            'Dim obj As New pushMessage("Prova", "Prova", New String() {"c501d2bdc24de6c4"})
            'SeddNotification(obj)
        Catch ex As Exception
            DM.RollbackTrans()
        Finally
            DM.Dispose()
        End Try
    End Sub


    Private Shared Function CreaSOAPNotifica(serialTablet As String, Protocollo As String) As String
        Dim _XML As New StringBuilder("")
        _XML.Append(" <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ser=""http://services.notifications.org.com"">")
        _XML.Append(" <soapenv:Header/>")
        _XML.Append("  <soapenv:Body>")
        _XML.Append("    <ser:Register>")
        _XML.Append("       <ser:serialTablet>" & serialTablet & "</ser:serialTablet>")
        _XML.Append("       <ser:subject>" & System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_NotificaPerTe").ToString & " </ser:subject>")
        _XML.Append("        <ser:text>" & System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_NotificaProtocolloTrasparenza").ToString & " " & Protocollo & "</ser:text>")
        _XML.Append("    </ser:Register>")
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

    Private Sub LogEvent(ByVal message As String)
        Try
            Dim stream As New IO.StreamWriter("C:\appfolder\NuovaSA\Inetpub\Trasparenza.log", True)
            stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
            stream.WriteLine(message)
            stream.WriteLine("")
            stream.Close()
        Catch ex As Exception

        End Try

    End Sub

    'Private Sub cmd_InviaProtocolloPerSMS_Click(sender As Object, e As EventArgs) Handles cmd_InviaProtocolloPerSMS.Click
    '    Dim _Trasparenza As DocSA.Trasparenza = Me.Documento
    '    Using dm As New DataManager
    '        dm.BeginTrans()
    '        Try
    '            SAApplication.Controller.Comunicazioni.MessaggioController.InviaMessaggioSMSConSpedizioni(dm, _Trasparenza.Chiamante.Persona.Denominazione, _Trasparenza.Chiamante.Telefono, "Protocollo SA: " & _Trasparenza.Numero)
    '            dm.CommitTrans()
    '            lbl_EsitoInviaProtocolloPerSMS.Text = "Invio eseguito"
    '            cmd_InviaProtocolloPerSMS.Enabled = False
    '        Catch ex As Exception
    '            dm.RollbackTrans()
    '            lbl_EsitoInviaProtocolloPerSMS.Text = "Invio in errore"
    '        End Try

    '    End Using



    'End Sub
End Class