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
Imports SAApplication.Controller.Comunicazioni

Public Class DettaglioIterLiquidativo
    Inherits ControlloDocumentoBase

#Region "Proprietà"

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Supporto.Pratica.IterLiquidativoController,SAApplication, Version=1.0.0.0"
        End Get
    End Property

    Private Property IterLiquidativo() As SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo
        Get
            Return ViewState("IterLiquidativo")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo)
            ViewState("IterLiquidativo") = Value
        End Set
    End Property
    Private Property AzioneIterLiquidativo() As SAApplication.Oggetti.Supporto.Pratiche.AzioneIterLiquidativo
        Get
            Return ViewState("AzioneIterLiquidativo")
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

#Region "Load"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not Request("ID") Is Nothing Then
                Dim IDIterLiquidativo As Integer? = CInt(Request("ID"))
                Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo
                _IterLiquidativo = IterLiquidativoController.getOggetto(IDIterLiquidativo)
                AUT_IndirizzoPEC.ContextKey = _IterLiquidativo.Pratica.ID & "_" & Veicolo.ID
                Me.IterLiquidativo = _IterLiquidativo

                cmd_AddNotificaPersonale.Visible = (Veicolo.Assicurazione.GestioneSoft.HasValue AndAlso Veicolo.Assicurazione.GestioneSoft AndAlso (Not Veicolo.Assicurazione.GestioneSoftInTest.HasValue OrElse Not Veicolo.Assicurazione.GestioneSoftInTest)) OrElse (Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft.HasValue AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft AndAlso (Not Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest.HasValue OrElse Not Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest))
                'cmd_AddNotifica.Visible = cmd_AddNotificaPersonale.Visible
                'cmd_AddPEC.Visible = Not cmd_AddNotificaPersonale.Visible
                'cmd_AddAzione.Visible = Not cmd_AddNotificaPersonale.Visible


                BindaAzioni()
            End If
        End If

        Try
            If Not String.IsNullOrWhiteSpace(Me.MpeAttivo) Then DirectCast(Me.FindControl(Me.MpeAttivo), ModalPopupExtender).Show()
        Catch ex As Exception

        End Try

    End Sub
#End Region

#Region "Repeater"
    Private Sub BindaAzioni()
        rp_Attività.DataSource = Me.IterLiquidativo.Azioni.FindAll(Function(f) Not f.Veicolo.ID.HasValue OrElse f.Veicolo.ID = Veicolo.ID)
        rp_Attività.DataBind()
    End Sub
    Private Sub rp_Attività_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Attività.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.Item, ListItemType.AlternatingItem
                Dim hf_id As GeHidden = DirectCast(e.Item.FindControl("hf_id"), GeHidden)
                Dim _Az As AzioneIterLiquidativo = Me.IterLiquidativo.Azioni.Find(Function(f) f.ID = hf_id.Value)


                Dim cmd_AddPEC As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddPEC"), GeLinkButton)
                Dim cmd_AddAzione As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddAzione"), GeLinkButton)
                Dim cmd_AddNotifica As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddNotifica"), GeLinkButton)
                Dim cmd_AddNotificaPersonale As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AddNotificaPersonale"), GeLinkButton)
                Dim cmd_AccettaNotifica As GeLinkButton = DirectCast(e.Item.FindControl("cmd_AccettaNotifica"), GeLinkButton)
                Dim cmd_RifiutaNotifica As GeLinkButton = DirectCast(e.Item.FindControl("cmd_RifiutaNotifica"), GeLinkButton)



                If (_Az.ScadenzaChiusa.HasValue AndAlso _Az.ScadenzaChiusa) Then
                    cmd_AddPEC.Visible = False
                    cmd_AddAzione.Visible = False
                    cmd_AddNotifica.Visible = False
                    cmd_AccettaNotifica.Visible = False
                    cmd_RifiutaNotifica.Visible = False
                    cmd_AddNotificaPersonale.Visible = False
                ElseIf (Veicolo.Assicurazione.GestioneSoft.HasValue AndAlso Veicolo.Assicurazione.GestioneSoft AndAlso (Not Veicolo.Assicurazione.GestioneSoftInTest.HasValue OrElse Not Veicolo.Assicurazione.GestioneSoftInTest)) OrElse (Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft.HasValue AndAlso Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft AndAlso (Not Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest.HasValue OrElse Not Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest)) Then
                    cmd_AddPEC.Visible = False
                    cmd_AddAzione.Visible = _Az.TipoAzione.Codice = "scadenza"
                    cmd_AddNotifica.Visible = Not _Az.IDScadenzaCollegata.HasValue AndAlso (Not _Az.NotificaApprovata.HasValue OrElse Not _Az.NotificaApprovata.Value) AndAlso Not _Az.TipoAzione.Codice = "notificaPersonale"
                    cmd_AccettaNotifica.Visible = cmd_AddNotifica.Visible AndAlso _Az.Modello.ID.HasValue
                    cmd_RifiutaNotifica.Visible = cmd_AddNotifica.Visible AndAlso _Az.Modello.ID.HasValue AndAlso (_Az.Modello.CodiceModello = "S003" OrElse _Az.Modello.CodiceModello = "S004")
                    cmd_AddNotificaPersonale.Visible = _Az.TipoAzione.Codice = "notificaPersonale"
                Else
                    cmd_AddPEC.Visible = _Az.TipoAzione.Codice = "scadenza"
                    cmd_AddAzione.Visible = _Az.TipoAzione.Codice = "scadenza"
                    cmd_AddNotifica.Visible = False
                    cmd_AccettaNotifica.Visible = False
                    cmd_RifiutaNotifica.Visible = False
                    cmd_AddNotificaPersonale.Visible = False
                End If


                Dim r As List(Of Risorsa) = _Az.Risorse

                Dim gv_ListaAllegati As GeGridView = DirectCast(e.Item.FindControl("gv_ListaAllegati"), GeGridView)
                AddHandler gv_ListaAllegati.RowDataBound, New GridViewRowEventHandler(AddressOf gv_ItemDataBound)
                gv_ListaAllegati.DataSource = r
                gv_ListaAllegati.DataBind()


            Case ListItemType.Separator
                Try
                    Dim tr_sep As HtmlTableRow = CType(e.Item.FindControl("tr_sep"), HtmlTableRow)
                    Dim tr_sep1 As HtmlTableRow = CType(e.Item.FindControl("tr_sep1"), HtmlTableRow)
                    tr_sep.Visible = Not Me.IterLiquidativo.Azioni(e.Item.ItemIndex + 1).IDScadenzaCollegata.HasValue
                    tr_sep1.Visible = tr_sep.Visible

                Catch ex As Exception

                End Try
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
    Private Sub cmd_AddAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_AddAzione.Click
        AggiungiAzione(Nothing, Nothing, "attivita")
    End Sub
    Private Sub cmd_AddPEC_Click(sender As Object, e As System.EventArgs) Handles cmd_AddPEC.Click
        AggiungiAzione(Nothing, Nothing, "mailPEC")
    End Sub
    'Private Sub cmd_AddNotifica_Click(sender As Object, e As EventArgs) Handles cmd_AddNotifica.Click
    '    AggiungiAzione(Nothing, Nothing, "notifica")
    'End Sub
    Private Sub cmd_AddNotificaPersonale_Click(sender As Object, e As EventArgs) Handles cmd_AddNotificaPersonale.Click
        AggiungiAzione(Nothing, Nothing, "notificaPersonale")
    End Sub
    Private Sub rp_Attività_ItemCommand(source As Object, e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rp_Attività.ItemCommand
        Dim Args() As String = e.CommandArgument.ToString.Split("_")
        Dim IDAzione As Integer? = CInt(Args(0))
        Dim IDModello As Integer? = Nothing
        If Args.Count = 2 AndAlso IsNumeric(Args(1)) Then IDModello = CInt(Args(1))

        If e.CommandName = "AccettaNotifica" Then
            Dim dm As New DataManager
            Try
                Dim _az As AzioneIterLiquidativo = AzioneIterLiquidativoController.getOggetto(IDAzione)
                _az.Risorse = AzioneIterLiquidativoController.GetRisorse(_az.ID)
                _az.Veicolo = VeicoloController.GetVeicoloPratica(_az.Veicolo.ID, Me.IterLiquidativo.Pratica.ID)
                Dim _mod As ModelloIterLiquidativo = ModelloIterLiquidativoController.getOggetto(IDModello, Nothing)


                Select Case _mod.CodiceModello.ToLower
                    Case "S003".ToLower
                        'Disposto pagamento parziale
                        _az.Veicolo.EscludiDaIter = True
                        VeicoloController.Aggiorna(dm, _az.Veicolo)

                    Case "S002".ToLower
                        'Mancata copertura
                        Try

                            'Il controllo sottostante è stato tolto come richiesto da Alessio e Alfonso in data 30/04/2013


                            ''Verifico che non sia già stata ricevuta un'attestazione ISVAP
                            'Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                            'Dim _Attestato As ElementoFascicolo

                            '_Fascicolo = FascicoloController.GetOggetto(dm, -1, Me.IterLiquidativo.Pratica.ID)
                            '_Attestato = _Fascicolo.ElementiFascicolo.Find(Function(f) Not f.DataCancellazione.HasValue And f.Chiave = "RicevutaIsvap")
                            'If _Attestato Is Nothing OrElse Not _Attestato.ID.HasValue Then


                            dm.BeginTrans()
                            Dim _RichiestaISVAP As New RichiestaISVAP
                            _RichiestaISVAP.IDUtente = -1
                            _RichiestaISVAP.Pratica = Me.IterLiquidativo.Pratica
                            _RichiestaISVAP.Veicolo = Veicolo
                            _RichiestaISVAP.DataRichiesta = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _RichiestaISVAP.GiorniSollecito = 30
                            _RichiestaISVAP = RichiestaISVAPController.Aggiorna(dm, _RichiestaISVAP)

                            'Ricarico per riempire l'oggetto con tutte le proprietà
                            _RichiestaISVAP = RichiestaISVAPController.getOggetto(dm, _RichiestaISVAP.ID)
                            _RichiestaISVAP.Pratica = Me.IterLiquidativo.Pratica

                            Dim r As Risorsa = RichiestaISVAPController.CreaESpedisciRichiestaIsvap(dm, _RichiestaISVAP)

                            dm.CommitTrans()

                            AzioneIterLiquidativoController.InserisciSuIter(dm, Me.IterLiquidativo.Proforma, Me.Veicolo, "E003", "scadenza", "La richiesta alla CONSAP S.p.A. - Centro di Informazioni Italiano - inviata il " & _RichiestaISVAP.DataRichiesta & ", non è ancora stata acquisita. Contattare l'ufficio competente.", False, Nothing, DateAdd(DateInterval.Day, _RichiestaISVAP.GiorniSollecito.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))))
                            'Else
                            'Throw New Exception("Attestazione già acquisita!")
                            'End If
                        Catch ex As Exception

                            If dm.GetTransazione IsNot Nothing Then dm.RollbackTrans()
                            Throw ex
                        End Try
                        _az.ChiudiScadenza = True
                    Case "S004".ToLower
                        'Reiezione di responsabilità
                        Try
                            dm.BeginTrans()

                            ' Controllo che il veicolo non sia stato escluso da iter o non sia in sosta
                            Dim VeicoloEscluso As Boolean = (
                            (_az.Veicolo.EscludiDaIter.HasValue AndAlso _az.Veicolo.EscludiDaIter) _
                            OrElse
                            (_az.Veicolo.InParcheggio.HasValue AndAlso _az.Veicolo.InParcheggio)
                            )
                            Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(dm, Me.IterLiquidativo.Pratica.ID).FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso f.ID <> _az.Veicolo.ID)
                            Dim ResponsabiliPresuntiPresenti As Boolean = Veicoli.FindAll(Function(f) f.ResponsabilePresunto.HasValue AndAlso f.ResponsabilePresunto.Value).Count > 0
                            Dim ResponsabiliCiviliPresenti As Boolean = Veicoli.FindAll(Function(f) f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile.Value).Count > 0


                            If VeicoloEscluso Then
                                _az.Veicolo.EscludiDaIter = True
                                _az.Veicolo = VeicoloController.Aggiorna(dm, _az.Veicolo)
                            ElseIf Not ResponsabiliPresuntiPresenti AndAlso Not ResponsabiliCiviliPresenti Then
                                Throw New Exception("Non sono stati selezionati nè responsabili civili nè responsabili presunti, inoltre il veicolo in oggetto non è stato escluso da iter e nemmeno segnalato come in sosta.")

                            ElseIf ResponsabiliPresuntiPresenti Then
                                AzioneIterLiquidativoController.InserisciSuIter(dm, Me.IterLiquidativo.Proforma, Veicolo, "E008", "scadenza", "Reiezione della responsabilità semisatisfattiva.", False, Nothing, DateAdd(DateInterval.Day, 1, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))))
                                For Each _v As Veicolo In Veicoli.FindAll(Function(f) f.ResponsabilePresunto.HasValue AndAlso f.ResponsabilePresunto.Value)
                                    AzioneIterLiquidativoController.InserisciSuIter(dm, Me.IterLiquidativo.Proforma, _v, "E010", "scadenza", "Reiezione della responsabilità controparte.", False, Nothing, DateAdd(DateInterval.Day, 1, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))))
                                Next
                            ElseIf Not ResponsabiliCiviliPresenti Then
                                Throw New Exception("Responsabili civili assenti. ")
                            ElseIf _az.Risorse.Count = 0 Then
                                Throw New Exception("Nessun documento è stato allegato dalla compagnia.")
                            Else
                                For Each r As Risorsa In _az.Risorse
                                    Dim _ef As New ElementoFascicolo
                                    With _ef
                                        .Risorsa = r
                                        .IDDatiDocumento = Me.IterLiquidativo.Pratica.ID
                                        .IdUtenteCreazione = -1
                                        .Descrizione = "Verbale integrale"
                                        .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                                        .Chiave = "VerbaleIntegrale"
                                        .Evidenza = True
                                    End With
                                    ElementoFascicoloController.Aggiorna(dm, _ef)

                                Next
                                Dim SqlStr As New StringBuilder
                                SqlStr.Append("UPDATE Pratiche")
                                SqlStr.Append(" SET DataAcquisizioneVerbaleIntegrale=isnull(DataAcquisizioneVerbaleIntegrale, dbo.PT_getdate() )")
                                SqlStr.Append(" WHERE IDDatiDocumento=" & Me.IterLiquidativo.Pratica.ID.Value)

                                dm.ExSql(SqlStr.ToString)


                                Dim ef As List(Of ElementoFascicolo) = FascicoloController.GetElementi(dm, Me.IterLiquidativo.Proforma.IDUtente, Me.IterLiquidativo.Proforma.ID)
                                For Each _e As ElementoFascicolo In ef.FindAll(Function(f) Not f.DataCancellazione.HasValue And f.Chiave = "FatturaProforma")
                                    _e.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                    _e.IdUtenteCancellazione = -1
                                    ElementoFascicoloController.Aggiorna(dm, _e)
                                Next

                                Dim _stampe As New List(Of Stampa)
                                Dim s As Stampa

                                s = New Stampa
                                s.FileStampa = "FatturaProforma.rdlc"
                                s.Risorsa.NomeFile = "Fattura proforma "
                                s.Stato = "StampaFattura" 'StampaFattura passa nello stato
                                _stampe.Add(s)

                                StampaFattura(dm, Me.IterLiquidativo.Proforma, _stampe, -1)

                                If Not (Me.IterLiquidativo.Pratica.NascondiModuloAllaCompagnia.HasValue AndAlso Me.IterLiquidativo.Pratica.NascondiModuloAllaCompagnia) Then
                                    For Each _v As Veicolo In Veicoli.FindAll(Function(f) f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile.Value AndAlso f.ID.HasValue AndAlso f.ID <> _az.Veicolo.ID)
                                        AzioneIterLiquidativoController.InserisciSuIter(dm, Me.IterLiquidativo.Proforma, _v, "E011", "scadenza", "Documentazione attestante la responsabilità.", False, Nothing, DateAdd(DateInterval.Day, 1, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))))
                                    Next

                                End If


                            End If

                            dm.CommitTrans()
                        Catch ex As Exception
                            If dm.GetTransazione IsNot Nothing Then dm.RollbackTrans()
                            dm.RollbackTrans()
                            Throw ex
                        End Try

                        _az.ChiudiScadenza = True
                End Select

                _az.NotificaApprovata = True
                _az = AzioneIterLiquidativoController.Aggiorna(dm, _az)

                DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/Funzioni/IterLiquidativo.aspx?CodFun=IterLiq"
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
        ElseIf e.CommandName = "RifiutaNotifica" Then
            Dim dm As New DataManager
            Try
                dm.BeginTrans()
                Dim _az As AzioneIterLiquidativo = AzioneIterLiquidativoController.getOggetto(IDAzione)
                _az.Risorse = AzioneIterLiquidativoController.GetRisorse(_az.ID)
                _az.Veicolo = VeicoloController.GetVeicoloPratica(_az.Veicolo.ID, Me.IterLiquidativo.Pratica.ID)
                Dim _mod As ModelloIterLiquidativo = ModelloIterLiquidativoController.getOggetto(IDModello, Nothing)
                Dim m As ModelloIterLiquidativo = Nothing

                Select Case _mod.CodiceModello.ToLower
                    Case "S003".ToLower
                        'Disposto pagamento parziale
                        m = ModelloIterLiquidativoController.getOggetto("MOD8", Me.IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
                    Case "S004".ToLower
                        'Reiezione di responsabilità
                        m = ModelloIterLiquidativoController.getOggetto("MOD3", Nothing)
                End Select
                Dim az1 As AzioneIterLiquidativo = AzioneIterLiquidativoController.InserisciSuIter(dm, Me.IterLiquidativo.Proforma, Me.Veicolo, m.CodiceModello, "notifica", m.Attività, False, Nothing, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                _az.IDScadenzaCollegata = az1.ID
                _az.ScadenzaChiusa = True
                _az.NotificaApprovata = False
                _az = AzioneIterLiquidativoController.Aggiorna(dm, _az)

                dm.CommitTrans()
                DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/Funzioni/IterLiquidativo.aspx?CodFun=IterLiq"
                DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = "L'azione è stata salvata correttamente."
                DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            Catch ex As Exception
                dm.RollbackTrans()
                DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = ex.Message
                DirectCast(Me.Page, PaginaBase).PopUp.Mostra()

            Finally
                dm.Dispose()
            End Try
        Else
            AggiungiAzione(IDAzione, IDModello, e.CommandName)
        End If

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

    Private Sub AggiungiAzione(IDAzione As Integer?, IDModello As Integer?, Tipo As String)
        Dim _azione As New AzioneIterLiquidativo
        _azione.IDUtente = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
        _azione.UtenteInserimento = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.Persona.Denominazione
        _azione.IDIterLiquidativo = Me.IterLiquidativo.ID
        _azione.Veicolo = Veicolo
        If IDAzione.HasValue Then _azione.IDScadenzaCollegata = IDAzione
        If IDModello.HasValue Then
            Dim modelli As List(Of ModelloIterLiquidativo) = ModelloIterLiquidativoController.GetModelliCollegati(IDModello, Me.IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)
            If modelli.Count > 0 Then
                Dim _Parametri As New Hashtable
                _Parametri.Add("[DataProforma]", Me.IterLiquidativo.Proforma.DataDocumento)
                _azione.Modello = modelli(0)

                txt_AttivitàPEC.Text = AzioneIterLiquidativoController.CompilaTesto(_azione.Modello.Attività, _Parametri)
                txt_OggettoPEC.Text = AzioneIterLiquidativoController.CompilaTesto(_azione.Modello.OggettoPEC, _Parametri)
                txt_TestoPEC.Text = AzioneIterLiquidativoController.CompilaTesto(_azione.Modello.TestoPEC, _Parametri)
                If Not String.IsNullOrWhiteSpace(_azione.Modello.CodaPEC) Then txt_TestoPEC.Text += AzioneIterLiquidativoController.CompilaTesto(_azione.Modello.CodaPEC, _Parametri)
                chk_chiudiConPEC.Checked = True
                gv_modelli.DataSource = _azione.Modello.ModelliCollegati
                gv_modelli.DataBind()
            End If
        End If

        _azione.TipoAzione = TipoGenericoController.GetOggetto(Tipo, TipoGenerico.TipiGenerici.TipoAzione)

        Select Case Tipo
            Case "mailPEC"
                MpeAttivo = "MPE_PEC"
                sp_chekPec.Visible = IDAzione.HasValue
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
        Me.AzioneIterLiquidativo = _azione

        DirectCast(Me.FindControl(Me.MpeAttivo), ModalPopupExtender).Show()

    End Sub
    Public Sub GeneraTestoEAllegaFile()
        Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo
        Dim _testo As New StringBuilder
        _testo.Append(_azione.Modello.TestoPEC)
        For Each dr As GridViewRow In gv_modelli.Rows
            If DirectCast(dr.FindControl("chk_ModSeleziotato"), GeCheckBox).Checked Then
                Dim _k As DataKey = gv_modelli.DataKeys(dr.RowIndex)
                Dim _mod As ModelloIterLiquidativo = _azione.Modello.ModelliCollegati.Find(Function(f) f.ID = _k.Value)
                _testo.Append(_mod.TestoPEC)
                If Not String.IsNullOrWhiteSpace(_mod.ChiaviAllegati) Then AggiungiAllegati(_mod.ChiaviAllegati.Split(";"))
            End If
        Next
        _testo.Append(_azione.Modello.CodaPEC)
        Dim _Parametri As New Hashtable
        _Parametri.Add("[DataProforma]", Me.IterLiquidativo.Proforma.DataDocumento)
        txt_TestoPEC.Text = AzioneIterLiquidativoController.CompilaTesto(_testo.ToString, _Parametri)
    End Sub


#End Region

#Region "Salvataggi"

    Private Sub cmd_annullaAzione_Click(sender As Object, e As System.EventArgs) Handles cmd_annullaAzione.Click
        PulisciPannello(pnl_popupAzione, Risorsa_Azione)
    End Sub
    Private Sub cmd_annullaScadenza_Click(sender As Object, e As System.EventArgs) Handles cmd_annullaScadenza.Click
        PulisciPannello(pnl_popupScadenza, Risorsa_Scadenza)
    End Sub
    Private Sub cmd_annullaPEC_Click(sender As Object, e As System.EventArgs) Handles cmd_annullaPEC.Click
        PulisciPannello(pnl_popupPEC, Risorsa_PEC)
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
    Private Sub cmd_salvaPEC_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaPEC.Click
        SalvaAzione(pnl_popupPEC, Risorsa_PEC)
    End Sub
    Private Sub cmd_salvaNotifica_Click(sender As Object, e As System.EventArgs) Handles cmd_salvaNotifica.Click
        SalvaAzione(pnl_popupNotifica, Risorsa_Notifica)
    End Sub
    Private Sub SalvaAzione(ByVal pannello As Control, Risorsa As GeRisorsaManager)
        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo = Me.IterLiquidativo
            Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo

            StrumentiControllo.RiempiOggetto(pannello, _azione)
            _azione.InIngresso = False

            If (_azione.ChiudiScadenza OrElse _azione.TipoAzione.Codice = "notificaPersonale") AndAlso _azione.IDScadenzaCollegata.HasValue Then
                Dim _ScadColl As AzioneIterLiquidativo = _IterLiquidativo.Azioni.Find(Function(f) f.ID = _azione.IDScadenzaCollegata)
                _ScadColl.ScadenzaChiusa = True
                AzioneIterLiquidativoController.Aggiorna(dm, _ScadColl)
            End If

            _azione.OggettoPEC += " - Riferimento SA " & _IterLiquidativo.Pratica.Numero & " sinistro del " & FormatDateTime(_IterLiquidativo.Pratica.DataCreazione.Value, DateFormat.ShortDate) & " veicolo targa " & _azione.Veicolo.Targa
            If Not String.IsNullOrWhiteSpace(_azione.Veicolo.NumeroSinistro) Then _azione.OggettoPEC += " Vs. sinistro n. " & _azione.Veicolo.NumeroSinistro

            _azione = AzioneIterLiquidativoController.Aggiorna(dm, _azione)

            If _azione.TipoAzione.Codice = "mailPEC" Then
                'Accodo le PEC
                Dim Allegati As New List(Of Risorsa)

                Dim ListaPec As New List(Of Net.Mail.MailAddress)

                Dim indirizzi() As String = _azione.IndirizzoPEC.Split(";")
                For Each i As String In indirizzi
                    ListaPec.Add(New Net.Mail.MailAddress(i))
                Next

                Allegati.AddRange(_azione.Risorse.FindAll(Function(f) Not f.Cancellato AndAlso Not String.IsNullOrEmpty(f.NomeFile)))

                AzioneIterLiquidativoController.InviaPEC(dm, _IterLiquidativo, _azione)
            End If

            Dim indice As Integer = 0
            If _azione.IDScadenzaCollegata.HasValue Then
                indice = _IterLiquidativo.Azioni.FindIndex(Function(f) f.ID = _azione.IDScadenzaCollegata) + 1
            End If

            _IterLiquidativo.Azioni.Insert(indice, _azione)

            Me.IterLiquidativo = _IterLiquidativo

            BindaAzioni()
            PulisciPannello(pannello, Risorsa)

            gv_AllegatiScadenza.DataBind()
            gv_AllegatiAttività.DataBind()
            gv_AllegatiPec.DataBind()

            dm.CommitTrans()

        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub PulisciPannello(ByVal pannello As Control, Risorsa As GeRisorsaManager)

        DirectCast(Me.FindControl(Me.MpeAttivo), ModalPopupExtender).Hide()
        Me.MpeAttivo = Nothing
        Me.AzioneIterLiquidativo = Nothing
        Risorsa.ValoreDB = New Risorsa
        StrumentiControllo.Bindatore(New AzioneIterLiquidativo, pannello)
        StrumentiControllo.PulisciCampi(pannello)
        AUT_IndirizzoPEC.Text = ""
        gv_AllegatiAttività.DataBind()
        gv_AllegatiPec.DataBind()
        gv_AllegatiScadenza.DataBind()
        gv_modelli.DataBind()
    End Sub
#End Region

#Region "Completer"
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo = Me.IterLiquidativo
            Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo
            Select Case _aut.ID.ToLower
                Case "AUT_IndirizzoPEC".ToLower
                    GestioneOgetti.ScriviProprieta(_azione, "IndirizzoPEC", _aut.ValoreDB)
                    MPE_PEC.Show()
            End Select
            Me.AzioneIterLiquidativo = _azione
        Catch ex As Exception
        Finally
        End Try
    End Sub


    Protected Sub SetItemNonSelezionatoCompleter(ByVal sender As Object, ByVal e As Object)
        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            _aut.ValoreDB = e
            _aut.Text = e

            Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo = Me.IterLiquidativo
            Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo
            Select Case _aut.ID.ToLower
                Case "AUT_IndirizzoPEC".ToLower
                    GestioneOgetti.ScriviProprieta(_azione, "IndirizzoPEC", _aut.ValoreDB)
                    MPE_PEC.Show()
            End Select
            Me.AzioneIterLiquidativo = _azione
        Catch ex As Exception
        Finally
        End Try
    End Sub
#End Region

#Region "Allegati"
    Protected Sub AllegaDocumentiSelezionati(sender As Object, e As System.EventArgs)
        Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo
        Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = IterLiquidativoController.GetFascicolo(Me.IterLiquidativo)
        For Each _el As ElementoFascicolo In _Elementi.FindAll(Function(f) f.Evidenza.HasValue AndAlso f.Evidenza)
            If _azione.Risorse.Find(Function(f) f.ID = _el.Risorsa.ID) Is Nothing Then
                Dim _r As New Risorsa
                _r = RisorsaController.GetOggetto(_el.Risorsa.ID)
                If _r.RisorsaGrafica Then _r = RisorsaController.RidimensionaRisorsa(_r, 600, 600)
                _azione.Risorse.Add(_r)
            End If
        Next
        Me.AzioneIterLiquidativo = _azione
        Select Case DirectCast(sender, GeLinkButton).CommandArgument.ToLower
            Case "Pec".ToLower
                BindaAllegati(gv_AllegatiPec)
            Case "Azione".ToLower
                BindaAllegati(gv_AllegatiAttività)
            Case "Scadenza".ToLower
                BindaAllegati(gv_AllegatiScadenza)
            Case "notifica".ToLower
                BindaAllegati(gv_AllegatiNotifica)
        End Select
    End Sub
    Private Sub AggiungiAllegati(_Chiavi() As String)
        Dim _azione As AzioneIterLiquidativo = Me.AzioneIterLiquidativo
        _azione = AzioneIterLiquidativoController.AggiungiAllegatiAzione(Me.IterLiquidativo, _azione, _Chiavi)
        Me.AzioneIterLiquidativo = _azione
        BindaAllegati(gv_AllegatiPec)
    End Sub

    Private Sub Risorsa_Azione_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Azione.RisorsaCaricata
        CaricaRisorse(Risorsa_Azione, gv_AllegatiAttività)
    End Sub
    Private Sub Risorsa_Scadenza_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_Scadenza.RisorsaCaricata
        CaricaRisorse(Risorsa_Scadenza, gv_AllegatiScadenza)
    End Sub
    Private Sub Risorsa_PEC_RisorsaCaricata(sender As Object, _Risorsa As SAApplication.Oggetti.Supporto.Risorsa) Handles Risorsa_PEC.RisorsaCaricata
        CaricaRisorse(Risorsa_PEC, gv_AllegatiPec)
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



End Class