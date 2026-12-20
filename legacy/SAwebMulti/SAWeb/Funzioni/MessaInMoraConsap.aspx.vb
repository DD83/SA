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

Public Class MessaInMoraConsap
    Inherits PaginaBase
    Private Property MessaInMora() As SAApplication.Oggetti.Supporto.Pratiche.MessaInMoraCONSAP
        Get
            Return ViewState("MessaInMora")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.MessaInMoraCONSAP)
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim Dm As New SAApplication.DataManager()
            StrumentiControllo.RiempiListe(ddl_Ipotesi, MessaInMoraConsapController.GetListaIpotesiRisarcimento, False)
            Try

                If Not Request("ID") Is Nothing Then
                    Dim IDMessaInMoraConsap As Integer? = CInt(Request("ID"))
           
                    Dim _MessaInMoraConsap As Oggetti.Supporto.Pratiche.MessaInMoraCONSAP
                    _MessaInMoraConsap = MessaInMoraConsapController.getOggetto(IDMessaInMoraConsap)

                    StrumentiControllo.Bindatore(_MessaInMoraConsap, GeSezione3)

                    'lbl_NumeroPratica.Text = _MessaInMoraConsap.Proforma.Pratica.Numero
                    'lbl_DataSinistro.Text = _MessaInMoraConsap.Proforma.Pratica.DataCreazione
                    'lbl_NumeroProforma.Text = _MessaInMoraConsap.Proforma.Numero
                    'lbl_DataProforma.Text = _MessaInMoraConsap.Proforma.DataDocumento


           
                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, _MessaInMoraConsap.Proforma.Pratica.ID)
                    _MessaInMoraConsap.Proforma.Pratica.Veicoli = Veicoli
                    rp_Veicoli.DataSource = _MessaInMoraConsap.Proforma.Pratica.Veicoli
                    rp_Veicoli.DataBind()

                    AggiornaTesti(_MessaInMoraConsap, False)


                    If _MessaInMoraConsap.GiorniSollecito = 0 Then _MessaInMoraConsap.GiorniSollecito = 60
                    txt_GiorniSollecito.ValoreDB = _MessaInMoraConsap.GiorniSollecito

                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _MessaInMoraConsap.Proforma.Pratica.ID)

                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato).FindAll(Function(f) Not f.Cancellato)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _MessaInMoraConsap.Proforma.ID)
                    Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato).FindAll(Function(f) Not f.Cancellato)

                    _Elementi.AddRange(_Elementi2)
                    'For Each el As SAApplication.Oggetti.Supporto.ElementoFascicolo In _Elementi2
                    ' _Elementi.Add(el)
                    ' Next


                    Dim _Fornitore As Fornitore = FornitoreController.GetFornitori(_MessaInMoraConsap.Proforma.Pratica.Zona.IdTratta.Value).Find(Function(f) f.TipoFornitore.Codice = "Enti" And f.Cancellato = False)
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
                    Me.MessaInMora = _MessaInMoraConsap
                End If

            Catch ex As Exception
                'Throw ex
            Finally
                Dm.Dispose()
            End Try
        End If


    End Sub

    Private Sub AggiornaTesti(_MessaInMoraConsap As Oggetti.Supporto.Pratiche.MessaInMoraCONSAP, Forza As Boolean)


        'Preimposto il testo variabile della lettera
        Dim Oggetto As New StringBuilder
        Dim testo As New StringBuilder
        Dim Comune As String = _MessaInMoraConsap.Proforma.Pratica.Zona.Comune
        Dim Indirizzo As String = _MessaInMoraConsap.Proforma.Pratica.IndirizzoIncidente
        Dim DataSinistro As Date = FormatDateTime(_MessaInMoraConsap.Proforma.Pratica.DataCreazione, DateFormat.ShortDate)
        Dim OraSinistro As Date = FormatDateTime(_MessaInMoraConsap.Proforma.Pratica.DataCreazione, DateFormat.ShortTime)


        Dim CodiceIpotesi As String = ddl_Ipotesi.SelectedItem.Text.Substring(0, 1)

        Dim Ipotesi As String = ddl_Ipotesi.SelectedItem.Text.Substring(4, ddl_Ipotesi.SelectedItem.Text.Length - 4)

        Dim v As Veicolo = _MessaInMoraConsap.Proforma.Pratica.Veicoli.Find(Function(f) f.CONSAP.HasValue AndAlso
                                                                                f.CONSAP AndAlso
                                                                                f.ResponsabileCivile.HasValue AndAlso
                                                                                f.ResponsabileCivile)
        If String.IsNullOrEmpty(_MessaInMoraConsap.OggettoMessaInMora) Or Forza Then
            Oggetto.Append("<b>OGGETTO:</b> Richiesta risarcimento danni relativi all'ipotesi <b>" & CodiceIpotesi & "</b> dell'art. 283 del Decreto Legislativo del 7 settembre 2005 n. 209.<br />")
            Oggetto.Append("<b>Sinistro</b> del " & DataSinistro & " alle ore " & OraSinistro & " circa verificatosi in " & Comune & " in " & Indirizzo & "<br />")
            Oggetto.Append("<b>responsabile civile:</b> veicolo targato " & v.Targa & ", <u>" & Ipotesi & "</u>.")

            _MessaInMoraConsap.OggettoMessaInMora = Oggetto.ToString

        End If
        If String.IsNullOrEmpty(_MessaInMoraConsap.TestoMessaInMora) Or Forza Then

            testo.Append("<b><p>Invero, in data " & DataSinistro & " il veicolo targato " & v.Targa & " transitava in " & Comune & " " & Indirizzo & ", quando, alle ore " & OraSinistro & " circa, ")
            testo.Append(" _________________________________________________<br />")
            testo.Append(" _________________________________________________<br />")
            testo.Append(" _________________________________________________<br />")
            testo.Append(", come risulta dal verbale redatto dalle Forze dell’Ordine che si allega.</p>")

            testo.Append("<p>Per effetto dell’impatto, si verificava la dispersione di liquidi inquinanti di dotazione funzionale del veicolo e di detriti solidi, non biodegradabili, relativi all’equipaggiamento dello stesso sulla carreggiata.</p></b>")

            testo.Append("<p>La struttura operativa di Sicurezza e Ambiente S.p.A., attivata dalle Forze dell’Ordine, interveniva in emergenza per ripulire la carreggiata ed eliminare ogni possibile fonte di pericolo per gli altri utenti della strada.</p>")

            If CodiceIpotesi = "D" Then
                testo.Append("<p>Dal verbale redatto dalle Forze dell’Ordine risulta in maniera inequivocabile che il veicolo targato " & v.Targa & " è stato oggetto di furto con denuncia presentata dal proprietario.</p>")
            Else
                If _MessaInMoraConsap.RicevutaISVAP Then
                    testo.Append("<p>Da successivi controlli effettuati, il veicolo targato " & v.Targa & " risultava sprovvisto di copertura assicurativa come certificato dall’attestazione rilasciata dal Centro Informazioni italiano dell’ISVAP.</p>")
                Else
                    testo.Append("<p>Dal verbale redatto dalle Forze dell’Ordine risulta in maniera inequivocabile che il veicolo targato " & v.Targa & " è sprovvisto di copertura assicurativa.</p>")
                End If
            End If

            _MessaInMoraConsap.TestoMessaInMora = testo.ToString

        End If
        txt_OggettoMessaInMora.ValoreDB = _MessaInMoraConsap.OggettoMessaInMora
        txt_testoMessaInMora.ValoreDB = _MessaInMoraConsap.TestoMessaInMora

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
        Dim _MessaInMoraConsap As Oggetti.Supporto.Pratiche.MessaInMoraCONSAP = Me.MessaInMora
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            _MessaInMoraConsap.OggettoMessaInMora = txt_OggettoMessaInMora.ValoreDB
            _MessaInMoraConsap.TestoMessaInMora = txt_testoMessaInMora.ValoreDB
            _MessaInMoraConsap.IDIpotesiRisarcimento = ddl_Ipotesi.SelectedValue
            If IsNumeric(txt_GiorniSollecito.ValoreDB) Then _MessaInMoraConsap.GiorniSollecito = CInt(txt_GiorniSollecito.ValoreDB)
            _MessaInMoraConsap = MessaInMoraConsapController.Aggiorna(DM, _MessaInMoraConsap)

            Dim b As New List(Of Byte())
            'Dim Foto As New List(Of Byte())

            'preparo la lista delle fotografie

            Dim Report As String = "LetteraMessaInMoraConsap"
            Dim _Stampa As New Oggetti.Supporto.Stampa
            _Stampa.Risorsa.NomeFile = Report & "_" & _MessaInMoraConsap.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = Report
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999

            Dim _par As New List(Of SqlClient.SqlParameter)
            _par.Add(New SqlClient.SqlParameter("@IDMessaInMoraConsap", _MessaInMoraConsap.ID))
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaMessaInMoraCONSAP", _par)
            _DS.Tables(0).TableName = "LetteraMessaInMoraCONSAP"
            _DS.Tables(1).TableName = "Allegati"

            'Aggiorno gli indirizzi per l'eventuale spedizione

            _MessaInMoraConsap.IntestazioneConsap = _DS.Tables("LetteraMessaInMoraCONSAP").Rows(0)("IntestazioneConsap")
            _MessaInMoraConsap.IntestazioneConsap2 = _DS.Tables("LetteraMessaInMoraCONSAP").Rows(0)("TestoCONSAP")
            _MessaInMoraConsap.IndirizzoPecCONSAP = _DS.Tables("LetteraMessaInMoraCONSAP").Rows(0)("IndirizzoPecCONSAP")
            _MessaInMoraConsap.IntestazioneAssicurazione = _DS.Tables("LetteraMessaInMoraCONSAP").Rows(0)("Assicurazione")
            _MessaInMoraConsap.IntestazioneAssicurazione2 = _DS.Tables("LetteraMessaInMoraCONSAP").Rows(0)("TestoAssicurazione")
            _MessaInMoraConsap.IndirizzoPecAssicurazione = _DS.Tables("LetteraMessaInMoraCONSAP").Rows(0)("IndirizzoPecAssicurazione")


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
                    _Stampa.Risorsa.NomeFile = "AllegatiMessaInMora_" & _MessaInMoraConsap.ID.ToString & ".pdf"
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


            Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, IdentitaCorrente.ID, _MessaInMoraConsap.Proforma.ID)

            Dim _Elem As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(f) f.Chiave = "MessaInMoraConsap" And Not f.Cancellato)
            If _Elem Is Nothing Then
                _Elem = New ElementoFascicolo
                _Elem.Chiave = "MessaInMoraConsap"
                _Elem.Descrizione = "messa in mora CONSAP"
                _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Elem.Risorsa = New Risorsa
                _Elem.Risorsa.NomeFile = Report & "_" & _MessaInMoraConsap.ID.ToString & ".pdf"
                _Elem.IDDatiDocumento = _MessaInMoraConsap.Proforma.ID
                _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                _Fascicolo.ElementiFascicolo.Add(_Elem)
            End If



            _Elem.Risorsa.ByteData = Utility.PdfUtility.MergePdf(b)

            _Fascicolo = FascicoloController.Aggiorna(DM, _Fascicolo)

            _Elem = _Fascicolo.ElementiFascicolo.Find(Function(f) f.Chiave = "MessaInMoraConsap" And Not f.Cancellato)

            grm_file.ValoreDB = _Elem.Risorsa
            Me.LetteraMessaInMora = _Elem.Risorsa


            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "La lettera di messa in mora è stata correttamente generata ed è pronta per essere inviata tramite PEC."
            Me.PopUp.Mostra()
            cmd_GeneraStampa.Text = "Rigenera la stampa della messa in mora"
            cmd_InviaMessaInMora.Visible = True

            DM.CommitTrans()
            Me.MessaInMora = _MessaInMoraConsap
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
        Dim _MessaInMoraConsap As Oggetti.Supporto.Pratiche.MessaInMoraCONSAP = Me.MessaInMora
        If IsNumeric(txt_GiorniSollecito.ValoreDB) Then _MessaInMoraConsap.GiorniSollecito = CInt(txt_GiorniSollecito.ValoreDB)

        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            Dim _Fascicolo As Oggetti.Supporto.Fascicolo = FascicoloController.GetOggetto(DM, IdentitaCorrente.ID, _MessaInMoraConsap.Proforma.ID)
            Dim _Elem As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(f) f.Chiave = "MessaInMoraConsap" And Not f.Cancellato)


            'Accodo le PEC
            Dim TestoEmail As StringBuilder = New StringBuilder
            Dim Allegati As New List(Of Risorsa)



            TestoEmail.Append("Spett.le")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(_MessaInMoraConsap.IntestazioneConsap & "")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(_MessaInMoraConsap.IntestazioneConsap2 & "")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("Spett.le")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(_MessaInMoraConsap.IntestazioneAssicurazione & "")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(_MessaInMoraConsap.IntestazioneAssicurazione2 & "")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("In allegato la richiesta di risarcimento relativo alla pratica " & _MessaInMoraConsap.Proforma.Pratica.Numero & " del " & _MessaInMoraConsap.Proforma.Pratica.DataCreazione)
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("Cordiali saluti")
            TestoEmail.Append(vbCrLf)
            TestoEmail.Append("Sicurezza e Ambiente s.p.a.")

            If String.IsNullOrEmpty(_MessaInMoraConsap.IndirizzoPecCONSAP) Then
                Throw New GretaEasyEccezione("Pec non censita per " & _MessaInMoraConsap.IntestazioneConsap, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                Return
            End If
            If String.IsNullOrEmpty(_MessaInMoraConsap.IndirizzoPecAssicurazione) Then
                Throw New GretaEasyEccezione("Pec non censita per la compagnia assicurativa: " & _MessaInMoraConsap.IntestazioneAssicurazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                Return
            End If

            Dim ListaPec As New List(Of Net.Mail.MailAddress)
            ListaPec.Add(New Net.Mail.MailAddress(_MessaInMoraConsap.IndirizzoPecCONSAP))
            ListaPec.Add(New Net.Mail.MailAddress(_MessaInMoraConsap.IndirizzoPecAssicurazione))

            Allegati.Add(_Elem.Risorsa)


            CTRL.Comunicazioni.MessaggioController.InviaMessaggioPecConSpedizioni(DM:=DM,
                                   Destinatari:=ListaPec,
                                    Oggetto:="Richiesta risarcimento Proforma numero: " & _MessaInMoraConsap.Proforma.Numero & "/" & _MessaInMoraConsap.Proforma.Anno.ToString,
                                    TipoOggettoInviante:=Obj.Comunicazioni.Messaggio.TipiOggettiInvianti.MessaInMoraConsap,
                                    IDOggettoInviante:=_MessaInMoraConsap.ID,
                                    Testo:=TestoEmail.ToString,
                                    Allegati:=Allegati)

            _MessaInMoraConsap.IDSpedizione = CInt(DM.ExScalarSql("select IDENT_CURRENT('spedizioni')"))
            _MessaInMoraConsap.IDRisorsaAllegata = _Elem.Risorsa.ID
            _MessaInMoraConsap.DaElaborare = False
            _MessaInMoraConsap.DataElaborazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _MessaInMoraConsap = MessaInMoraConsapController.Aggiorna(DM, _MessaInMoraConsap)


            If _MessaInMoraConsap.Proforma.ID.HasValue Then
                Dim ht As New List(Of SqlClient.SqlParameter)
                ht.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))
                ht.Add(New SqlClient.SqlParameter("@IDMessaInMoraConsap", _MessaInMoraConsap.ID))
                ht.Add(New SqlClient.SqlParameter("@IDDatiDocPratica", _MessaInMoraConsap.Proforma.Pratica.ID))
                ht.Add(New SqlClient.SqlParameter("@IDDatiDocProforma", _MessaInMoraConsap.Proforma.ID))
                DM.ExNonQueryByProcedure("up_GeneraIterLiquidativoCONSAP", ht)
            End If



            Me.PopUp.Redirect = "~/blank.aspx?codfun=IterLiq"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "La lettera di messa in mora è stata messa in coda per l'invio tramite PEC."
            Me.PopUp.Mostra()
            cmd_GeneraStampa.Text = False
            cmd_InviaMessaInMora.Visible = True




            DM.CommitTrans()
            Me.MessaInMora = _MessaInMoraConsap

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

    Private Sub ddl_Ipotesi_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddl_Ipotesi.SelectedIndexChanged
        Dim _MessaInMoraConsap As Oggetti.Supporto.Pratiche.MessaInMoraCONSAP = Me.MessaInMora
        AggiornaTesti(_MessaInMoraConsap, True)
        Me.MessaInMora = _MessaInMoraConsap
    End Sub
End Class