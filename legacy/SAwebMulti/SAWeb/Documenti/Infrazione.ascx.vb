Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni

Partial Public Class Infrazione
    Inherits ControlloDocumentoBase

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.InfrazioneController,SAApplication, Version=1.0.0.0"
        End Get
    End Property

    Public Property Infrazione As SAApplication.Oggetti.Documenti.Infrazione
        Get
            Return LeggiDatiTemporanei(ViewState("Infrazione"))
        End Get
        Private Set(ByVal value As SAApplication.Oggetti.Documenti.Infrazione)
            ViewState("Infrazione") = SalvaDatiTemporanei(value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim Dm As New SAApplication.DataManager()
        Try

            If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                Me.Documento = InfrazioneController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
            End If

            Infrazione = Me.Documento

            StrumentiControllo.Bindatore(Infrazione, Div_fornitore)

            rp_infrazioni.DataSource = Infrazione.DettagliInfrazione
            rp_infrazioni.DataBind()


            cmd_ConfermaInfrazione.Visible = Infrazione.CodiceStatoDocumento = "1"
            cmd_stampa.Visible = Infrazione.CodiceStatoDocumento = "2"
            cmd_Inviastampa.Visible = Infrazione.CodiceStatoDocumento = "2"
            cmd_EliminaInfrazione.Visible = Infrazione.CodiceStatoDocumento <> "3" AndAlso SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm"
            cmd_SavaInBozza.Visible = Infrazione.CodiceStatoDocumento <> "3"

        Catch ex As Exception

        Finally
            Dm.Dispose()
        End Try

    End Sub

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        Dim _Infrazione As Oggetti.Documenti.Infrazione = Me.Infrazione
        _Infrazione.ID = Me.IDDatiDocumento
        MyBase.Salva(DM, _SalvaInBozza)
        _Infrazione.IDUtente = Me.IdentitaCorrente.ID
        _Infrazione.Nota = txt_nota.ValoreDB
        _Infrazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _Infrazione = InfrazioneController.Aggiorna(DM, _Infrazione, _SalvaInBozza)

        Me.Documento = _Infrazione
        Me.Infrazione = _Infrazione
    End Sub
    Private Sub cmd_SavaInBozza_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_SavaInBozza.Click
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub
    Private Sub cmd_ConfermaInfrazione_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_ConfermaInfrazione.Click
        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=ConfInfr&NomeStep=Conferma"
        CType(Me.Page, PaginaBase).Salva(False)
    End Sub

    Public Overrides Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa)
        Return Nothing
    End Function


    Public Overrides Sub Elimina(ByVal dm As DataManager)

        MyBase.Elimina(dm)

        If ManagerErrori.InErrore Then
            MostraErrore()
            Return
        End If
        Dim _Infrazione As Oggetti.Documenti.Infrazione = Me.Infrazione
        _Infrazione = Me.Infrazione

        _Infrazione.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _Infrazione.IDUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID

        For Each t As DettaglioInfrazione In _Infrazione.DettagliInfrazione
            t.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            t.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        _Infrazione = InfrazioneController.Aggiorna(dm, _Infrazione, True)
        WorkFlowController.EliminaProcessi(dm, SicurezzaUtente.IdentitaCorrente.ID, _Infrazione.ID)

        Dim CodFun As String
        Dim NomeStep As String
        Select Case _Infrazione.CodiceStatoDocumento
            Case "1" : CodFun = "ConfInfr" : NomeStep = "Conferma"
            Case Else : CodFun = "GestInfr" : NomeStep = "Lavorazione"
        End Select
        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=" & CodFun & "&NomeStep=" & NomeStep

    End Sub


    Private Sub cmd_EliminaInfrazione_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_EliminaInfrazione.Click
        CType(Me.Page, PaginaBase).Elimina()
    End Sub


    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Infrazione As Oggetti.Documenti.Infrazione = Me.Infrazione
        Dim _DettagliInfrazione As List(Of DettaglioInfrazione) = _Infrazione.DettagliInfrazione
        Try
            Dim _RpItemIndex As Integer = CType(CType(sender, Control).Parent, RepeaterItem).ItemIndex
            Dim _DettaglioInfrazione As DettaglioInfrazione = _DettagliInfrazione(_RpItemIndex)

            GestioneOgetti.ScriviProprieta(_DettaglioInfrazione, _control.CampoDB, _control.ValoreDB)

            Me.Infrazione = _Infrazione

        Catch ex As Exception
        End Try
    End Sub

    Private Sub rp_infrazioni_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_infrazioni.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim _DettaglioInfrazione As DettaglioInfrazione = DirectCast(e.Item.DataItem, DettaglioInfrazione)
                If _DettaglioInfrazione.Cancellato Then
                    e.Item.Visible = False
                Else
                    If _DettaglioInfrazione.DataScadenza < Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))) Then
                        For Each _Control As Control In e.Item.Controls
                            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                                DirectCast(_Control, IGeControllo).SolaLettura = True
                            End If
                        Next
                    End If
                End If

        End Select

    End Sub

    Private Sub cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Script As New StringBuilder
        Dim dm As New DataManager
        Try

            Dim _Stampa As Stampa = StampaRichiamo(dm)
            If ManagerErrori.InErrore Then
                lbl_errore.Text = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
                lbl_errore.Visible = True
                Return
            End If

            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            If Script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", Script.ToString, True)

        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try




    End Sub

    Private Sub cmd_Inviastampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Inviastampa.Click
        Dim dm As New DataManager
        Try
            Dim _Stampa As Stampa = stampaRichiamo(dm)

            If ManagerErrori.InErrore Then
                MostraErrore()
                Return
            End If

            Dim _infrazione As Oggetti.Documenti.Infrazione = Me.Infrazione


            Dim _Destinatario As Persona
            _Destinatario = FornitoreController.getOggetto(_infrazione.Fornitore.ID).Persona

            Dim _Messaggio As New Messaggio
            '_Messaggio.IDOggettoInviante = -1
            '_Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.FascicoloAllegati
            _Messaggio.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
            _Messaggio.Mittente.ID = SicurezzaUtente.IdentitaCorrente.ID
            _Messaggio.Committente.ID = 1

            Dim _Testo As String = ""
            _Testo += "Egr.<br />"
            _Testo += _Destinatario.Cognome & "<br />"
            _Testo += " " & "<br />"
            _Testo += "Le trasmettiamo in allegato il richiamo relativo alle infrazioni riscontrate nell'ambite delle attività svolte.."
            _Testo += "" & "<br /> "
            _Testo += "" & "<br /> "
            _Testo += "Cordiali Saluti<br />"
            _Testo += " " & "<br />"
            _Testo += " " & "<br />"
            _Testo += "Sicurezza e Ambiente S.p.a.<br />"
            _Testo += " " & "<br />"
            _Testo += " " & "<br />"
            _Testo += " " & "<br />"

            Dim Allegati As New List(Of Risorsa)
            Allegati.Add(_Stampa.Risorsa)

            Dim _Spedizione As Spedizione = New Spedizione(SAApplication.Oggetti.Comunicazioni.Spedizione.TipiInvio.Email, "Richiamo infrazioni", _Testo, _Destinatario, Allegati)

            _Messaggio.Spedizioni.Add(_Spedizione)
            dm.BeginTrans()
            MessaggioController.Aggiorna(dm, _Messaggio)
            dm.CommitTrans()

        Catch ex As Exception
            dm.RollbackTrans()
            Throw ex
        Finally
            dm.Dispose()
        End Try

    End Sub


    Private Function StampaRichiamo(ByVal dm As DataManager) As Stampa


        Dim _Stampa As New Stampa

        Dim _infrazione As Oggetti.Documenti.Infrazione = Me.Infrazione

        If Not _infrazione.DettagliInfrazione.FindAll(Function(f) Not f.Cancellato AndAlso GestioneOgetti.NothingOrMinValue(f.DataRichiamo)).Count > 0 Then

            Me.ManagerErrori.Errori.Push(New Errore("", "Tutte le infrazioni sono state oggetto di richiamo.", "", Me.IdentitaCorrente, Errore.Severity.Info))
            Return _Stampa
        End If

        _Stampa.FileStampa = "RichiamoInfrazione.rdlc"

        dm.BeginTrans()
        _Stampa = InfrazioneController.Stampa(dm, _infrazione, _Stampa)
        _Stampa.Risorsa.NomeFile = "Richiamo infrazione rif " & _infrazione.ID.ToString & ".pdf"

        Dim ef As New ElementoFascicolo
        With ef
            .Risorsa = _Stampa.Risorsa
            .IDDatiDocumento = _infrazione.ID
            .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
            .Descrizione = "Richiamo infrazione " & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToLongDateString
            .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
        End With
        ElementoFascicoloController.Aggiorna(dm, ef)

        For Each d As DettaglioInfrazione In _infrazione.DettagliInfrazione
            d.DataRichiamo = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        Next

        _infrazione = InfrazioneController.Aggiorna(dm, _infrazione, True)
        Me.Infrazione = _infrazione

        dm.CommitTrans()

        'ricarico per non ricalcolarmi le scadenze
        Me.Infrazione = InfrazioneController.GetOggetto(dm, SicurezzaUtente.IdentitaCorrente.ID, _infrazione.ID)
        rp_infrazioni.DataSource = Infrazione.DettagliInfrazione
        rp_infrazioni.DataBind()

        Return _Stampa
    End Function


End Class