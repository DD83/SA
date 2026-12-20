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
Imports SAApplication.DataUtility.Serializzazione
Imports System.Web
Imports SAWeb.Componenti

Partial Public Class GestioneFormulario
    Inherits ControlloDocumentoBase
    Const AltezzaCarattere As Integer = 14
    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.FormularioController,SAApplication, Version=1.0.0.0"
        End Get
    End Property

    Public Property Formulario() As SAApplication.Oggetti.Documenti.Formulario
        Get
            Return SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("Formulario"))
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Documenti.Formulario)
            ViewState("Formulario") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(Value)
        End Set
    End Property

    Dim IDRegione As Integer? = Nothing



    Public Property QtaAllegati() As Integer?
        Get
            If ViewState("QtaAllegati") Is Nothing Then ViewState("QtaAllegati") = 0
            Return ViewState("QtaAllegati")
        End Get
    	Set(ByVal Value As Integer?)
            ViewState("QtaAllegati") = Value
    	End Set
    End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()

            Dim IntestazioneDocumento1 As IntestazioneDocumento = DirectCast(Me.Parent.Parent.Parent.FindControl("intestazionedocumento1"), IntestazioneDocumento)
            Dim lbl_anno As GeLabel = DirectCast(IntestazioneDocumento1.FindControl("lbl_anno"), GeLabel)
            Dim txt_anno As GeTextBox = DirectCast(IntestazioneDocumento1.FindControl("txt_anno"), GeTextBox)
            Dim lbl_Numero As GeLabel = DirectCast(IntestazioneDocumento1.FindControl("lbl_Numero"), GeLabel)
            Dim txt_Numero As GeTextBox = DirectCast(IntestazioneDocumento1.FindControl("txt_Numero"), GeTextBox)

            lbl_anno.Visible = False
            txt_anno.Visible = False

            GeSezioneComandi.Visible = Me.IdentitaCorrente.CodRuolo = "Amm"
            ' AllegatoFormulario.Visible = Me.IdentitaCorrente.CodRuolo = "Amm"
            Try
                If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                    Me.Documento = FormularioController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                    Formulario = Me.Documento

                    If Formulario.DataSvuotamento.HasValue Then txt_DataSvuotamento.Text = Formulario.DataSvuotamento.Value.ToShortDateString

                    If Formulario.Zona.IdRegione.HasValue Then
                        AUT_Regione.Text = Formulario.Zona.Regione
                        AUT_Regione.ValoreDB = Formulario.Zona.IdRegione
                        StrumentiControllo.RiempiListe(DDL_CLO.Items, FornitoreController.GetFornitori(IDRegione, Nothing, Nothing, Nothing, Nothing, Nothing, TipoGenericoController.GetOggetto("CLO", TipoGenerico.TipiGenerici.Fornitore).ID, Nothing, Nothing).ToArray, "ID", "Persona.Denominazione", True, True)
                    End If

                    If Formulario.CLO IsNot Nothing AndAlso Not GestioneOgetti.NothingOrMinValue(Formulario.CLO) Then DDL_CLO.SelectedValue = Formulario.CLO.ID
                    Dim _Formulario As SAApplication.Oggetti.Documenti.Formulario = Me.Formulario
                    _Formulario.Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                    Me.QtaAllegati = _Formulario.Fascicolo.ElementiFascicolo.FindAll(Function(ele) ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato).Count
                    Me.Formulario = _Formulario
                Else
                    Me.Documento.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                    Me.Documento.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    Me.Documento.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
                    Formulario = Me.Documento
                End If


            Catch gex As GretaEasyEccezione
                Me.ManagerErrori.Errori.Push(New Errore("Errore Sistema", gex.Message, gex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Grave))
            Catch ex As Exception
                Me.ManagerErrori.Errori.Push(New Errore("Errore Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Grave))
            Finally
                Dm.Dispose()
            End Try
        End If

        If Me.Formulario.Risorsa.ID.HasValue Then
            Ris_Doc.ValoreDB = Me.Formulario.Risorsa.Risorsa
        End If

    End Sub

    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Formulario As SAApplication.Oggetti.Documenti.Formulario = Me.Formulario
        GestioneOgetti.ScriviProprieta(_Formulario, _control.CampoDB, _control.ValoreDB)
        Formulario = _Formulario
    End Sub

    Public Overrides Sub Elimina(ByVal dm As DataManager)

        MyBase.Elimina(dm)

        If ManagerErrori.InErrore Then
            MostraErrore()
            Return
        End If
        Formulario = Me.Documento
        Formulario.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        Formulario.IDUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        FormularioController.Aggiorna(dm, Formulario, False)

    End Sub


    Private Sub cmd_EliminaPagamento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_EliminaPagamento.Click
       CType(Me.Page, PaginaBase).Elimina()
    End Sub

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)


        MyBase.Salva(DM, _SalvaInBozza)
        Dim _Formulario As SAApplication.Oggetti.Documenti.Formulario = Me.Formulario

        _Formulario.ID = Me.IDDatiDocumento
        _Formulario.IDUtente = Me.IdentitaCorrente.ID
        _Formulario.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))


        For Each el As ElementoFascicolo In _Formulario.Fascicolo.ElementiFascicolo.FindAll(Function(a) Not a.Equals(_Formulario.Fascicolo.ElementiFascicolo.Last))
            el.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            el.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        Me.Formulario = FormularioController.Aggiorna(DM, _Formulario, _SalvaInBozza)
        Me.Documento = Formulario
    End Sub

    Private Sub cmd_Salva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Salva.Click
        Dim _Formulario As SAApplication.Oggetti.Documenti.Formulario = Me.Formulario

        If Me.QtaAllegati = 0 Then
            Dim Pop As GePopUp = DirectCast(Me.Page, PaginaBase).PopUp

            Pop.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Pop.Messaggio = "Attenzione! Occorre inserire la scannerizzazione del Formulario."
            Pop.Mostra()
            Return
        End If

        CType(Me.Page, PaginaBase).Salva(False)
    End Sub

   
    Public Overrides Sub ModificaFascicolo(ByVal sender As Object, ByVal Command As String, ByVal _ElementoFascicolo As SAApplication.Oggetti.Supporto.ElementoFascicolo)
        MyBase.ModificaFascicolo(sender, Command, _ElementoFascicolo)
        Select Case Command.ToUpper
            Case "ADD"
                If _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato Then _
                    Me.QtaAllegati += 1
            Case "DELETE"
                If _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato Then _
                   Me.QtaAllegati -= 1
        End Select
    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)

            Select Case _aut.ID.ToLower
                Case "AUT_Regione".ToLower

                    Dim _Formulario As SAApplication.Oggetti.Documenti.Formulario = Me.Formulario
                    If Not String.IsNullOrEmpty(_aut.ValoreDB) Then
                        IDRegione = Integer.Parse(_aut.ValoreDB)
                        GestioneOgetti.ScriviProprieta(_Formulario, "Zona.IdRegione", _aut.ValoreDB)
                        GestioneOgetti.ScriviProprieta(_Formulario, "Zona.Regione", _aut.Text)
                        Formulario = _Formulario
                        StrumentiControllo.RiempiListe(DDL_CLO.Items, FornitoreController.GetFornitori(IDRegione, Nothing, Nothing, Nothing, Nothing, Nothing, TipoGenericoController.GetOggetto("CLO", TipoGenerico.TipiGenerici.Fornitore).ID, Nothing, Nothing).ToArray, "ID", "Persona.Denominazione", True, True)
                    End If
            End Select


        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub

   
End Class