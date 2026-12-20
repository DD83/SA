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

Public Class MessaInMora
    Inherits PaginaBase
#Region "Proprietà"
    Private Property MessaInMora() As SAApplication.Oggetti.Supporto.Pratiche.MessaInMora
        Get
            Return ViewState("MessaInMora")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.MessaInMora)
            ViewState("MessaInMora") = Value
        End Set
    End Property

    Public Property LetteraMessaInMora() As Risorsa
        Get
            Return LeggiDatiTemporanei(ViewState("LetteraMessaInMora"))
        End Get
        Set(ByVal Value As Risorsa)
            ViewState("LetteraMessaInMora") = SalvaDatiTemporanei(Value)
        End Set
    End Property
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim Dm As New SAApplication.DataManager()
            Try

                If Not Request("ID") Is Nothing Then
                    Dim IDMessaInMora As Integer? = CInt(Request("ID"))

                    Dim _MessaInMora As Oggetti.Supporto.Pratiche.MessaInMora
                    _MessaInMora = MessaInMoraController.getOggetto(IDMessaInMora)

                    StrumentiControllo.Bindatore(_MessaInMora, GeSezione3)
                    'lbl_NumeroPratica.Text = _MessaInMora.Pratica.Numero
                    'lbl_DataSinistro.Text = _MessaInMora.Pratica.DataCreazione
                    'lbl_NumeroProforma.Text = _MessaInMora.Proforma.Numero
                    'lbl_DataProforma.Text = _MessaInMora.Proforma.DataDocumentob
                    'lbl_StatoProforma.Text = _MessaInMora.Proforma.Stato


                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, _MessaInMora.Pratica.ID)
                    _MessaInMora.Pratica.Veicoli = Veicoli
                    rp_Veicoli.DataSource = _MessaInMora.Pratica.Veicoli
                    rp_Veicoli.DataBind()

                    AggiornaTesti(_MessaInMora, False)


                    If _MessaInMora.GiorniSollecito = 0 Then _MessaInMora.GiorniSollecito = 60
                    txt_GiorniSollecito.ValoreDB = _MessaInMora.GiorniSollecito

                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _MessaInMora.Pratica.ID)

                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato).FindAll(Function(f) Not f.Cancellato)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _MessaInMora.Proforma.ID)
                    Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato).FindAll(Function(f) Not f.Cancellato)

                    _Elementi.AddRange(_Elementi2)


                    Dim _Fornitore As Fornitore = FornitoreController.GetFornitori(_MessaInMora.Pratica.Zona.IdTratta.Value).Find(Function(f) f.TipoFornitore.Codice = "Enti" And f.Cancellato = False)
                    If _Fornitore IsNot Nothing Then
                        Dim deleghe As List(Of Risorsa) = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                        For Each r As Risorsa In deleghe
                            Dim _ef As New ElementoFascicolo
                            _ef.Descrizione = "Delega incasso"
                            _ef.Risorsa = r
                            _Elementi.Add(_ef)
                        Next
                    End If

                    gv_ListaAllegati.DataSource = _Elementi
                    gv_ListaAllegati.DataBind()
                    Me.MessaInMora = _MessaInMora
                End If

            Catch ex As Exception
                'Throw ex
            Finally
                Dm.Dispose()
            End Try
        End If


    End Sub

    Private Sub AggiornaTesti(_MessaInMora As Oggetti.Supporto.Pratiche.MessaInMora, Forza As Boolean)

        'Preimposto il testo variabile della lettera
        Dim Oggetto As New StringBuilder
        Dim testo As New StringBuilder
        Dim Comune As String = _MessaInMora.Pratica.Zona.Comune
        Dim Indirizzo As String = _MessaInMora.Pratica.IndirizzoIncidente
        Dim DataSinistro As Date = FormatDateTime(_MessaInMora.Pratica.DataCreazione, DateFormat.ShortDate)
        Dim OraSinistro As Date = FormatDateTime(_MessaInMora.Pratica.DataCreazione, DateFormat.ShortTime)
        Dim Ente As String = _MessaInMora.Pratica.Ente.Persona.Denominazione


        Dim v As List(Of Veicolo) = _MessaInMora.Pratica.Veicoli.FindAll(Function(f) f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile)

        If String.IsNullOrEmpty(_MessaInMora.OggettoMessaInMora) Or Forza Then

            Select Case _MessaInMora.Pratica.TipoTariffarioTipoIncidente

                Case "Rilevante", "Rilevante+Infrastruttura"
                    Oggetto.Append("<b>OGGETTO:</b> Richiesta risarcimento danni ai sensi e per gli effetti dell’art. 148 del Decreto Legislativo del 7 settembre 2005, n. 209 e del regolamento di attuazione approvato con D.P.R. n. 254 del 18 luglio 2006 e s.m.i.<br />")
                    Oggetto.Append("<b>Sinistro</b> del " & DataSinistro & " alle ore " & OraSinistro & " circa verificatosi in " & Comune & " in " & Indirizzo & "<br />")
                    For Each ve As Veicolo In v
                        Oggetto.Append("<b>responsabile civile:</b> veicolo targato " & ve.Targa)
                    Next


                Case "Infrastruttura", "Normale+Infrastruttura"

                    Oggetto.Append("<b>OGGETTO:</b> Richiesta risarcimento danni ai sensi e per gli effetti dell’art. 148 del Decreto Legislativo del 7 settembre 2005, n. 209 e del regolamento di attuazione approvato con D.P.R. n. 254 del 18 luglio 2006 e s.m.i.<br />")
                    Oggetto.Append("<b>Sinistro</b> del " & DataSinistro & " alle ore " & OraSinistro & " circa verificatosi in " & Comune & " in " & Indirizzo & " – Vs. sx. n. _______________.<br />")
                    For Each ve As Veicolo In v
                        Oggetto.Append(" <b>responsabile civile:</b> veicolo targato " & ve.Targa & ", assicurato con la Compagnia " & ve.Assicurazione.Persona.Denominazione & ", polizza n. " & ve.NumeroPolizza & ".<br />")
                    Next
                    Oggetto.Append("<b>Pertinenza stradale danneggiata:</b> guardrail di proprietà del " & Ente & ".")

            End Select

            _MessaInMora.OggettoMessaInMora = Oggetto.ToString

        End If
        If String.IsNullOrEmpty(_MessaInMora.TestoMessaInMora) Or Forza Then


            Select Case _MessaInMora.Pratica.TipoTariffarioTipoIncidente

                Case "Rilevante", "Rilevante+Infrastruttura"

                    testo.Append("<ul><li>l’Ente proprietario/gestore della strada in oggetto è tenuto a garantire la sicurezza e la fluidità della circolazione, così come previsto dal Codice della Strada e, in particolare: <u>I.</u> dall’art. 14 comma I lettera a), che disciplina i poteri e i compiti degli Enti proprietari delle strade, <u>II.</u> dall’art. 211 che impone l’obbligo del ripristino dello stato dei luoghi e <u>III.</u> dall’art. 192 comma 1° del Decreto Legislativo del 3 aprile 2006 n. 152, Testo Unico in materia ambientale, che sancisce il divieto di abbandono e il deposito incontrollato di rifiuti sul suolo e nel suolo.<br /><br /></li>")
                    testo.Append("<li>Sicurezza e Ambiente S.p.A. effettua il servizio di ripristino in emergenza delle condizioni di sicurezza stradale e post incidente mediante pulitura della piattaforma stradale e delle sue pertinenze, provvedendo all’espletamento delle attività necessarie a riparare i danni cagionati dall’incidente stradale (<i>ascrivibili alla responsabilità civile auto</i>) e scongiurando, inoltre, gli ulteriori effetti pregiudizievoli derivanti dal mancato o intempestivo ripristino;<br /><br /></li>")
                    testo.Append("<li>Sicurezza e Ambiente S.p.A. è stata investita dall’Ente proprietario/gestore della strada, al  recupero delle indennità risarcitorie dalle compagnie assicurative garanti per la responsabilità da circolazione stradale;<br /><br /></li>")
                    testo.Append("<li>in data _______________________ l’Ente ha richiesto a Sicurezza e Ambiente S.p.A. di intervenire in emergenza per ripristinare/bonificare i luoghi interessati dal sinistro in oggetto;<br /><br /></li>")
                    testo.Append("<li>l’intervento in emergenza Vi è stato immediatamente comunicato in corso d’opera a mezzo posta elettronica certificata, con contestuale richiesta di apertura del sinistro.</li></ul>")

                    Select Case v.Count
                        Case 0
                            testo.Append("<b><p>Invero, in data " & DataSinistro & " in " & Comune & " " & Indirizzo & ", alle ore " & OraSinistro & " circa, il carico trasportato ")
                        Case 1
                            testo.Append("<b><p>Invero, in data " & DataSinistro & " il veicolo targato " & v(0).Targa & " di proprietà del sig. ______________________________ transitava in " & Comune & " " & Indirizzo & ", quando, alle ore " & OraSinistro & " circa, perdeva il carico trasportato ")
                        Case Is > 1
                            testo.Append("<b><p>Invero, in data " & DataSinistro & " i veicoli targati ")
                            For Each ve As Veicolo In v
                                testo.Append(ve.Targa & " di proprietà del sig. ______________________________,")
                            Next
                            testo.Append(" transitavano in " & Comune & " " & Indirizzo & ", quando, alle ore " & OraSinistro & " circa, perdevano il carico trasportato ")

                    End Select

                    testo.Append(" _________________________________________________<br />")
                    testo.Append(" _________________________________________________.<br />")
                    testo.Append(" Nella specie trattasi di __ Kg. di_________<br />")
                    testo.Append("</p></b>")

                    testo.Append("<p>In condizioni di emergenza si provvedeva ad inviare sul posto una squadra operativa per la messa in sicurezza preliminare. Contestualmente veniva attivata la struttura di ""secondo livello"" competente per territorio, per mezzo della quale venivano completate le operazioni di ripristino dello status quo ante, nonché la raccolta, il trasporto, il deposito e il successivo smaltimento dei rifiuti prodotti <br />")
                    testo.Append(" _________________________________________________<br />")
                    testo.Append(" _________________________________________________.<br /></p>")

                    testo.Append("<p>Si allega dettaglio dei costi sostenuti per il completamento delle operazioni di ripristino/bonifica.</p>")
                    testo.Append("<p>Il report fotografico dell’intervento effettuato e la documentazione relativa al trattamento dei rifiuti è visionabile anche nell’area riservata del sito <u>www.sicurezzaeambientespa.com</u>, alla quale è possibile accedere utilizzando le chiavi di accesso (username e password) già in Vostro possesso.</p>")
                    testo.Append("<p>Gli agenti delle Forze dell’Ordine presenti sul luogo del sinistro, redigevano una relazione dell’incidente.</p>")
                    testo.Append("<p>In seguito l’Amministrazione proprietaria della strada danneggiata dall’evento rilasciava un’attestazione di regolare esecuzione dell’intervento di ripristino eseguito</p>")


                Case "Infrastruttura", "Normale+Infrastruttura"

                    testo.Append("<ul><li>l’Ente proprietario/gestore della strada in oggetto è responsabile della gestione e manutenzione delle strade di loro competenza e delle pertinenze stradali ivi collocate;<br /><br /></li>")
                    testo.Append("<li>al verificarsi di incidenti stradali sovente risulta compromessa l’integrità delle pertinenze stradali stesse, per effetto dell’impatto veicolare;<br /><br /></li>")
                    testo.Append("<li>Sicurezza e Ambiente S.p.A. provvede all’espletamento delle attività necessarie a riparare i danni cagionati dall’incidente stradale (ascrivibile alla responsabilità civile auto), scongiurando, inoltre, gli ulteriori effetti pregiudizievoli derivanti dal mancato o intempestivo ripristino;<br /><br /></li>")
                    testo.Append("<li>Sicurezza e Ambiente S.p.A. è stata formalmente investita dall’Ente evidenziato in oggetto al recupero delle indennità risarcitorie dalle compagnie assicurative garanti per la responsabilità da circolazione stradale;<br /><br /></li>")
                    testo.Append("<li>in data ___________ l’Amministrazione ha inviato a Sicurezza e Ambiente S.p.A. la richiesta di ripristino dell’infrastruttura danneggiata in occasione del medesimo evento sinistroso.<br /><br /></li>")
                    testo.Append("</ul>")

                    Select Case v.Count
                        Case 0
                            testo.Append("<b><p>Invero, in data " & DataSinistro & " in " & Comune & " " & Indirizzo & ", alle ore " & OraSinistro & " circa, all’altezza del km")
                        Case 1
                            testo.Append("<b><p>Invero, in data " & DataSinistro & " il veicolo targato " & v(0).Targa & " di proprietà del sig. ______________________________, assicurato per la r.c.a. con la Compagnia " & v(0).Assicurazione.Persona.Denominazione & ", polizza n. " & v(0).NumeroPolizza & ", transitava in " & Comune & " " & Indirizzo & ", quando, alle ore " & OraSinistro & " circa, all’altezza del km")
                        Case Is > 1
                            testo.Append("<b><p>Invero, in data " & DataSinistro & " i veicoli targati ")
                            For Each ve As Veicolo In v
                                testo.Append(v(0).Targa & " di proprietà del sig. ______________________________, assicurato per la r.c.a. con la Compagnia " & ve.Assicurazione.Persona.Denominazione & ", polizza n. " & ve.NumeroPolizza & ",")
                            Next
                            testo.Append(" transitava in " & Comune & " " & Indirizzo & ", quando, alle ore " & OraSinistro & " circa, all’altezza del km")
                    End Select

                    testo.Append(" _________________________________________________<br />")
                    testo.Append(" _________________________________________________<br />")
                    testo.Append(" _________________________________________________.<br /></p></b>")

                    testo.Append("<p>Sul luogo del sinistro giungeva una pattuglia del _________________________  i cui agenti constatavano l’accaduto e redigevano, apposito verbale dal quale risulta la dinamica sopra descritta.</p>")
                    testo.Append(" _________________________________________________<br />")
                    testo.Append(" _________________________________________________.<br />")

                    testo.Append("<p>Tutto quanto sopra premesso e rappresentato, si riportano di seguito le seguenti richieste:")
                    testo.Append("<ul><li>Vogliate provvedere alla corresponsione del risarcimento dei danni, ai sensi ed entro i termini di liquidazione prescritti dal Codice delle Assicurazioni Private;</li>")
                    testo.Append("<li>Vogliate provvedere, entro i termini di legge, agli adempimenti previsti dalla normativa vigente, cioè alla congrua e motivata offerta, al fine di poter dare corso ai lavori di ripristino;</li>")
                    testo.Append("<li>Vogliate visionare lo stato dei luoghi e più specificamente le pertinenze stradali danneggiate (_______________), ubicate precisamente in ______________ (__) sulla _________ all’altezza del ___________, che resterà a disposizione per 8 giorni dal ricevimento della presente;</li>")
                    testo.Append("<li>Vogliate, pertanto, prendere contatto con i nostri uffici ai seguenti recapiti: Geom. Marco Pulsoni, tel. 06/20077 int. 4, fax 06/20630663, e-mail infrastrutture@pec.sicurezzaeambientespa.com, al fine di consentire la celere e bonaria definizione del sinistro de quo.</li></ul></p>")

            End Select

            _MessaInMora.TestoMessaInMora = testo.ToString

        End If
        txt_OggettoMessaInMora.ValoreDB = _MessaInMora.OggettoMessaInMora
        txt_testoMessaInMora.ValoreDB = _MessaInMora.TestoMessaInMora

    End Sub

    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)

                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    Risorsa_Allegata.ValoreDB = el.Risorsa
                End If

        End Select
    End Sub
 
    Private Sub cmd_GeneraStampa_Click(sender As Object, e As System.EventArgs) Handles cmd_GeneraStampa.Click
        Dim _MessaInMora As Oggetti.Supporto.Pratiche.MessaInMora = Me.MessaInMora
        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            _MessaInMora.OggettoMessaInMora = txt_OggettoMessaInMora.ValoreDB
            _MessaInMora.TestoMessaInMora = txt_testoMessaInMora.ValoreDB
            If IsNumeric(txt_GiorniSollecito.ValoreDB) Then _MessaInMora.GiorniSollecito = CInt(txt_GiorniSollecito.ValoreDB)
            _MessaInMora = MessaInMoraController.Aggiorna(DM, _MessaInMora)

            Dim b As New List(Of Byte())
            'Dim Foto As New List(Of Byte())

            'preparo la lista delle fotografie
            Dim Report As String = "LetteraMessaInMora"

            Select Case _MessaInMora.Pratica.TipoTariffarioTipoIncidente
                Case "Rilevante", "Rilevante+Infrastruttura"
                    Report = "LetteraMessaInMoraRilevante"
                Case "Infrastruttura", "Normale+Infrastruttura"
                    Report = "LetteraMessaInMoraInfrastruttura"
            End Select


            Dim _Stampa As New Oggetti.Supporto.Stampa
            _Stampa.Risorsa.NomeFile = Report & "_" & _MessaInMora.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = Report
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999

            Dim _par As New List(Of SqlClient.SqlParameter)
            _par.Add(New SqlClient.SqlParameter("@IDMessaInMora", _MessaInMora.ID))
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaMessaInMora", _par)
            _DS.Tables(0).TableName = "LetteraMessaInMora"
            _DS.Tables(1).TableName = "Allegati"

            'Aggiorno gli indirizzi per l'eventuale spedizione
            If _DS.Tables(0).Rows.Count = 0 Then
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Non esistono veicoli con responsabilità civile per la presente pratica."
                Me.PopUp.Mostra()
                Return
            End If

            '_MessaInMora.IntestazioneAssicurazione = _DS.Tables("LetteraMessaInMora").Rows(0)("Assicurazione")
            _MessaInMora.EnteGestore = _DS.Tables("LetteraMessaInMora").Rows(0)("EnteGestore")
            _MessaInMora.IndirizzoPecEnteGestore = _DS.Tables("LetteraMessaInMora").Rows(0)("IndirizzoPecEnteGestore")


            Dim d As New Controller.DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, False, True)

            b.Add(_Stampa.Risorsa.ByteData)
            For Each r As GridViewRow In gv_ListaAllegati.Rows
                If DirectCast(r.FindControl("chk_sel"), GeCheckBox).Checked Then
                    Dim Risorsa_Allegata As Risorsa = DirectCast(r.FindControl("Risorsa_Allegata"), GeRisorsaManager).ValoreDB
                    Risorsa_Allegata = RisorsaController.GetOggetto(Risorsa_Allegata.ID)
                    If Risorsa_Allegata.Estensione.ToLower = "pdf" Then
                        b.Add(Risorsa_Allegata.ByteData)

                    Else
                        Dim dr As DataRow = _DS.Tables(1).NewRow
                        Dim i As Drawing.Image = Risorsa_Allegata.Immagine
                        Dim i2 As Drawing.Image = Utility.Immagini.RidimensionaImmagine(i, 600, 600)
                        dr("Allegato") = Utility.Immagini.ConverteImmagineInArrayDiByte(i2)
                        _DS.Tables(1).Rows.Add(dr)
                    End If
                End If
            Next

            If _DS.Tables(1).Rows.Count > 0 Then
                d = New Controller.DocumentoController
                Try
                    _Stampa = New Oggetti.Supporto.Stampa
                    _Stampa.Risorsa.NomeFile = "AllegatiMessaInMora_" & _MessaInMora.ID.ToString & ".pdf"
                    _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                    _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                    _Stampa.Risorsa.Chiave3 = "AllegatiMessaInMora"
                    _Stampa.Risorsa.Chiave4 = "pdf"
                    _Stampa.Risorsa.Versione = 999
                    _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "AllegatiMessaInMora.rdlc", _DS, False, True)
                    b.Add(_Stampa.Risorsa.ByteData)
                Catch ex As Exception
                    Throw ex
                End Try

            End If


            Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, IdentitaCorrente.ID, If(_MessaInMora.Proforma.ID, _MessaInMora.Pratica.ID))

            Dim _Elem As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(f) f.Chiave = "MessaInMora" And Not f.Cancellato)
            If _Elem Is Nothing Then
                _Elem = New ElementoFascicolo
                _Elem.Chiave = "MessaInMora"
                _Elem.Descrizione = "messa in mora "
                _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Elem.Risorsa = New Risorsa
                _Elem.Risorsa.NomeFile = Report & "_" & _MessaInMora.ID.ToString & ".pdf"
                _Elem.IDDatiDocumento = If(_MessaInMora.Proforma.ID, _MessaInMora.Pratica.ID)
                _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                _Fascicolo.ElementiFascicolo.Add(_Elem)
            End If



            _Elem.Risorsa.ByteData = Utility.PdfUtility.MergePdf(b)

            _Fascicolo = FascicoloController.Aggiorna(DM, _Fascicolo)

            _Elem = _Fascicolo.ElementiFascicolo.Find(Function(f) f.Chiave = "MessaInMora" And Not f.Cancellato)

            grm_file.ValoreDB = _Elem.Risorsa
            Me.LetteraMessaInMora = _Elem.Risorsa


            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "La lettera di messa in mora è stata correttamente generata ed è pronta per essere inviata tramite PEC."
            Me.PopUp.Mostra()
            cmd_GeneraStampa.Text = "Rigenera la stampa della messa in mora"
            cmd_InviaMessaInMora.Visible = True

            DM.CommitTrans()
            Me.MessaInMora = _MessaInMora
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try

    End Sub

    Private Sub cmd_InviaMessaInMora_Click(sender As Object, e As System.EventArgs) Handles cmd_InviaMessaInMora.Click
        Dim _MessaInMora As Oggetti.Supporto.Pratiche.MessaInMora = Me.MessaInMora
        If IsNumeric(txt_GiorniSollecito.ValoreDB) Then _MessaInMora.GiorniSollecito = CInt(txt_GiorniSollecito.ValoreDB)

        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, IdentitaCorrente.ID, If(_MessaInMora.Proforma.ID, _MessaInMora.Pratica.ID))
            Dim _Elem As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(f) f.Chiave = "MessaInMora" And Not f.Cancellato)


            Dim vrc As List(Of Veicolo) = _MessaInMora.Pratica.Veicoli.FindAll(Function(f) f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile)


            'Accodo le PEC
            Dim TestoEmail As StringBuilder = New StringBuilder
            Dim Allegati As New List(Of Risorsa)
            Dim indirizziPec As New List(Of String)

            'Ciclo per le assicurazioni RC

            TestoEmail.Append("Spett.le")
            TestoEmail.Append(vbCrLf)

            For Each v As Veicolo In vrc
                TestoEmail.Append(v.Assicurazione.Persona.Denominazione & "")
                TestoEmail.Append(vbCrLf)
                TestoEmail.Append(vbCrLf)


                Dim IndirizziAssicurazione As List(Of String) = PraticaController.GetPecPratica("", _MessaInMora.Pratica.ID, v.ID, Nothing)
                'Controllo indirizzi Pec Assenti
                If IndirizziAssicurazione Is Nothing Then
                    Throw New GretaEasyEccezione("Pec non censita per la compagnia assicurativa: " & v.Assicurazione.Persona.Denominazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                    Return
                Else
                    indirizziPec.AddRange(IndirizziAssicurazione)
                End If

            Next

            Select Case _MessaInMora.Pratica.TipoTariffarioTipoIncidente
                
                Case "Infrastruttura", "Normale+Infrastruttura"
                    If Not String.IsNullOrEmpty(_MessaInMora.IndirizzoPecEnteGestore) Then

                        TestoEmail.Append(" e p.c. " & _MessaInMora.EnteGestore & "")
                        TestoEmail.Append(vbCrLf)
                        TestoEmail.Append(vbCrLf)
                        indirizziPec.Add(_MessaInMora.IndirizzoPecEnteGestore)
                    End If
            End Select


            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("In allegato la richiesta di risarcimento relativo alla pratica " & _MessaInMora.Pratica.Numero & ".")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("Cordiali saluti")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("Sicurezza e Ambiente s.p.a.")





            'Aggingo le pec agli indirizzi della spedizione
            Dim ListaPec As New List(Of Net.Mail.MailAddress)
            For Each i As String In indirizziPec
                ListaPec.Add(New Net.Mail.MailAddress(i))
            Next

            Allegati.Add(_Elem.Risorsa)

            Dim oggetto As String
            If _MessaInMora.Proforma.ID.HasValue Then
                oggetto = "Richiesta risarcimento Proforma numero: " & _MessaInMora.Proforma.Numero & "/" & _MessaInMora.Proforma.Anno.ToString
            Else
                oggetto = "Richiesta risarcimento Pratica numero: " & _MessaInMora.Pratica.Numero & "/" & _MessaInMora.Pratica.Anno.ToString
            End If



            CTRL.Comunicazioni.MessaggioController.InviaMessaggioPecConSpedizioni(DM:=DM,
                                   Destinatari:=ListaPec,
                                    Oggetto:=oggetto,
                                    TipoOggettoInviante:=Obj.Comunicazioni.Messaggio.TipiOggettiInvianti.MessaInMora,
                                    IDOggettoInviante:=_MessaInMora.ID,
                                    Testo:=TestoEmail.ToString,
                                    Allegati:=Allegati)
            _MessaInMora.IDSpedizione = CInt(DM.ExScalarSql("select IDENT_CURRENT('spedizioni')"))
            _MessaInMora.IDRisorsaAllegata = _Elem.Risorsa.ID
            _MessaInMora.DaElaborare = False
            _MessaInMora.DataElaborazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _MessaInMora = MessaInMoraController.Aggiorna(DM, _MessaInMora)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))
            ht.Add(New SqlClient.SqlParameter("@IDMessaInMora", _MessaInMora.ID))
            ht.Add(New SqlClient.SqlParameter("@IDDatiDocPratica", _MessaInMora.Pratica.ID))

            If _MessaInMora.Proforma.ID.HasValue Then
                ht.Add(New SqlClient.SqlParameter("@IDDatiDocProforma", _MessaInMora.Proforma.ID))
            Else
                ht.Add(New SqlClient.SqlParameter("@IDDatiDocProforma", -1))
            End If
            DM.ExNonQueryByProcedure("up_GeneraIterLiquidativo", ht)


            Me.PopUp.Redirect = "~/blank.aspx?codfun=IterLiq"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "La lettera di messa in mora è stata messa in coda per l'invio tramite PEC."
            Me.PopUp.Mostra()
            cmd_GeneraStampa.Text = False
            cmd_InviaMessaInMora.Visible = True

            DM.CommitTrans()
            Me.MessaInMora = _MessaInMora

        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try

    End Sub

End Class