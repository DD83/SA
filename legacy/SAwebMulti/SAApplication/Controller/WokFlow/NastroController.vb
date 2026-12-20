Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Controller.Supporto
Imports SAApplication.Eccezioni
Imports System.Reflection
Imports System.Text
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni
Imports System.Configuration

Namespace Controller.EntitaWorkFlow
    Public Class NastroController

#Region "Costruttori"
        Private Sub New(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _Documento As Documento)
            Me.DM = DM
            Me.Documento = _Documento
            Me.IDUtente = _IDUtente
        End Sub
        Public Sub New(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _WorkFlow As WorkFlow, ByVal _Documento As Documento)
            Me.DM = DM
            If Me.DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Me.WorkFlow = _WorkFlow
                Me.IDProcesso = Me.WorkFlow.ID
                Me.Documento = _Documento
                Me.IDUtente = _IDUtente

            End If
        End Sub

#End Region

#Region "Proprietà"
        Private _IDProcesso As Integer?
        Private _WorkFlow As WorkFlow
        Private _IDDatiDocumento As Integer?
        Private _Documento As Documento
        Private _DM As DataManager
        Private _IDUtente As Integer?



        Public Property IDUtente() As Integer?
            Get
                Return _IDUtente
            End Get
            Set(ByVal Value As Integer?)
                _IDUtente = Value
            End Set
        End Property

        Public Property DM() As DataManager
            Get
                Return _DM
            End Get
            Set(ByVal Value As DataManager)
                _DM = Value
            End Set
        End Property
        Public Property Documento() As Documento
            Get
                Return (Me._Documento)
            End Get
            Set(ByVal Value As Documento)
                Me._Documento = Value
            End Set
        End Property

        Public Property IDDatiDocumento() As Integer?
            Get
                Return (Me._IDDatiDocumento)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDDatiDocumento = Value
            End Set
        End Property

        Public Property WorkFlow() As WorkFlow
            Get
                Return (Me._WorkFlow)
            End Get
            Set(ByVal Value As WorkFlow)
                Me._WorkFlow = Value
            End Set
        End Property

        Public Property IDProcesso() As Integer?
            Get
                Return (Me._IDProcesso)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDProcesso = Value
            End Set
        End Property
#End Region


#Region "Metodi Oggetto"
        Private Function StepPrecedentiNecessariTerminati(ByVal _Traccia As Traccia) As Boolean
            Dim Necessari As Boolean = False
            Select Case _Traccia.Passo.IdTipoStep
                Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                    Necessari = DirectCast(_Traccia.Passo, Azione).StepsPrecedentiNecessari
                Case Passo.TipiPasso.SottoProcesso
                    Necessari = DirectCast(_Traccia.Passo, Azione).StepsPrecedentiNecessari
            End Select
            If Necessari Then
                While _Traccia.IDTracciaPrecedente.HasValue AndAlso _Traccia.IDTracciaPrecedente > 0
                    _Traccia = Me.WorkFlow.Tracce.GetTraccia(_Traccia.IDTracciaPrecedente)
                    If _Traccia.Stato = Traccia.StatiTraccia.Nuova OrElse _Traccia.Stato = Traccia.StatiTraccia.Parziale Then
                        Return False
                    End If
                End While
            End If
            Return True
        End Function


        Private Function GetUtentiDestinatariPasso(ByVal _Passo As Passo) As List(Of Integer?)
            Dim _ListaDestinatari As New List(Of Integer?)
            If Me.DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _PassoAzione As Azione = TryCast(_Passo, Azione)
                If _PassoAzione IsNot Nothing Then
                    If _PassoAzione.IDPassoSorgenteDestinatario.HasValue Then
                        Dim _PassoPrecedente As Passo = PassoController.GetOggetto(Me.DM, _PassoAzione.IDPassoSorgenteDestinatario)
                        Dim _TracciaPerDestinatario As Traccia = Me.WorkFlow.Tracce.GetTraccia(_PassoPrecedente)
                        _ListaDestinatari.Add(_TracciaPerDestinatario.IDUtente)
                    End If
                    If Not String.IsNullOrEmpty(_PassoAzione.CampoDestinatario) Then
                        _ListaDestinatari.Add(Utility.GestioneOgetti.LeggiProprieta(Me.Documento, _PassoAzione.CampoDestinatario))
                    End If
                    '_ListaDestinatari = _ListaDestinatari.Distinct()
                Else
                    Throw New GretaEasyEccezione("Il Primo passo del workflow deve essere di tipo Azione", GretaEasyEccezione.TipiErrore.CAST)
                End If
            End If
            Return _ListaDestinatari
        End Function

        Private Function GetRuoliOrganizzativiDestinatariPasso(ByVal _Passo As Passo) As List(Of Integer?)
            Dim _ListaDestinatari As New List(Of Integer?)
            If Me.DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _PassoAzione As Azione = TryCast(_Passo, Azione)
                If _PassoAzione IsNot Nothing Then
                    _PassoAzione.StepRuoliOrganizzativi = AzioneController.CaricaDestinatari(_PassoAzione.ID)
                    _ListaDestinatari.AddRange(_PassoAzione.StepRuoliOrganizzativi())
                    ' _ListaDestinatari = _ListaDestinatari.Distinct()
                    If Not String.IsNullOrEmpty(_PassoAzione.CampoRuoloOrg) Then
                        _ListaDestinatari.Add(Utility.GestioneOgetti.LeggiProprieta(Me.Documento, _PassoAzione.CampoRuoloOrg))
                    End If
                Else
                    Throw New GretaEasyEccezione("Il Primo passo del workflow deve essere di tipo Azione", GretaEasyEccezione.TipiErrore.CAST)
                End If
            End If
            Return _ListaDestinatari
        End Function
        Private Function EseguiClassiProcedure(ByVal Metodo As String, ByVal _Traccia As Traccia) As Object
            Try
                Dim _TipoCtr As Type = Type.GetType(Me.Documento.ModelloDocumento.Controller)
                Dim mi As MethodInfo = _TipoCtr.GetMethod(Metodo, New Type() {GetType(DataManager), GetType(Integer?), GetType(Integer), GetType(Integer), GetType(Integer)})
                Return mi.Invoke(Nothing, New Object() {DM, _Traccia.ID, Me.Documento.ID, Me.IDUtente, Me.WorkFlow.TipoWorkFlow.IDCommittente})
            Catch ex As Exception
                If ex.InnerException IsNot Nothing Then
                    Throw ex.InnerException
                Else
                    Throw ex
                End If
            End Try
        End Function


        Public Function BindaTesto(ByVal _Testo As String, ByVal _Traccia As Traccia, ByVal _Destinatario As Persona) As String
            _Testo = _Testo.Replace("[mittente]", SicurezzaUtente.IdentitaCorrente.Persona.Denominazione)
            '_Testo = _Testo.Replace("[linkProcesso]", "<a href='" & GretaEasyApplication.Utility.Varie.RootApplicazione & "/default.aspx?CodFun=turing&IDTraccia=" & _Traccia.ID & "'>Qui</a>")
            _Testo = _Testo.Replace("[linkProcesso]", "<a href='" & SAApplication.Utility.Varie.BaseUrl & "/default.aspx?CodFun=turing&IDTraccia=" & _Traccia.ID & "'>Qui</a>")
            _Testo = _Testo.Replace("[destinatarioDiretto]", _Destinatario.Denominazione)
            _Testo = _Testo.Replace("[step]", _Traccia.Passo.Descrizione)
            _Testo = Utility.GestioneOgetti.BindaTesto(_Testo, Me.Documento)
            Return _Testo
        End Function

#Region "Invio Messaggi"
        Public Function AggiungiSpedizione(ByVal _Traccia As Traccia, ByVal _IDUtenteDestinatario As Integer, ByVal _TipoInvio As Oggetti.Comunicazioni.Spedizione.TipiInvio) As Oggetti.Comunicazioni.Spedizione
            Dim _Spedizione As New Oggetti.Comunicazioni.Spedizione
            _Spedizione.TipoInvio = _TipoInvio
            Dim _Destinatario As Persona = PersonaController.getOggetto(_IDUtenteDestinatario)
            Select Case _TipoInvio
                Case Oggetti.Comunicazioni.Spedizione.TipiInvio.Email
                    Dim _Oggetto As String = DirectCast(_Traccia.Passo, Azione).testoOggetto
                    _Oggetto = BindaTesto(_Oggetto, _Traccia, _Destinatario)
                    Dim _Testo As String = DirectCast(_Traccia.Passo, Azione).testoEmail
                    _Testo = BindaTesto(_Testo, _Traccia, _Destinatario)
                    _Spedizione = New Spedizione(_TipoInvio, _Oggetto,
                                               _Testo, _Destinatario, Nothing)
                    Dim _StampeTraccia As List(Of Stampa) = StampaController.GetStampeTraccia(_Traccia.ID, DM)
                    Dim _Stampe As List(Of Stampa) = _StampeTraccia.FindAll(Function(Stamp) Stamp.Sicurezza.Visualizza = True)
                    For Each _Stampa As Stampa In _Stampe
                        _Spedizione.Allegati.Add(_Stampa.Risorsa)
                    Next
                Case Spedizione.TipiInvio.Ctesibio
                    _Spedizione = New Spedizione(_TipoInvio, DirectCast(_Traccia.Passo, Azione).Nome,
                                              DirectCast(_Traccia.Passo, Azione).Nome & ": " & Me.WorkFlow.TipoWorkFlow.Nome & " " & Me.Documento.ID, _Destinatario, Nothing)
                    _Spedizione.Link = SAApplication.Utility.Varie.RootApplicazione & "/default.aspx?CodFun=turing&IDTraccia=" & _Traccia.ID
                Case Spedizione.TipiInvio.Sms
                    Dim _Testo As String = DirectCast(_Traccia.Passo, Azione).testoSms
                    _Testo = BindaTesto(_Testo, _Traccia, _Destinatario)
                    _Spedizione = New Spedizione(_TipoInvio, Nothing,
                                            _Testo, _Destinatario, Nothing)

                Case Spedizione.TipiInvio.PostaPrioritariaCityPost, Spedizione.TipiInvio.PostaRaccomandataARCityPost


                    'CityPostUtility.CreaStampeIstat(DM, idDatiDoc)


                Case Spedizione.TipiInvio.Fax

                Case Spedizione.TipiInvio.Pagina
                    Dim _Oggetto As String = Nothing
                    If _Traccia.TipoTraccia = Traccia.TipiTraccia.Inoltrata Then
                        If _Traccia.Stato = Traccia.StatiTraccia.Eseguita Then
                            _Oggetto = "Il passo " & _Traccia.Passo.Nome & " del processo " & Me.WorkFlow.TipoWorkFlow.Nome &
                            " relativo al documento rif. " & Me.Documento.ID & " inoltrato è stato eseguito"
                        ElseIf _Traccia.DataPresaVisione.HasValue Then
                            _Oggetto = "Il passo " & _Traccia.Passo.Nome & " del processo " & Me.WorkFlow.TipoWorkFlow.Nome &
                            " relativo al documento rif. " & Me.Documento.ID & " inoltrato è stato letto"
                        End If
                    ElseIf _Traccia.TipoTraccia = Traccia.TipiTraccia.InVisione Then
                        If _Traccia.DataPresaVisione.HasValue Then
                            _Oggetto = "Il passo " & _Traccia.Passo.Nome & " del processo " & Me.WorkFlow.TipoWorkFlow.Nome &
                            " relativo al documento rif. " & Me.Documento.ID & " inviato in visione è stato letto"
                        End If
                    ElseIf _Traccia.TipoTraccia = Traccia.TipiTraccia.Normale Then
                        _Oggetto = DirectCast(_Traccia.Passo, Azione).testoOggetto
                        _Oggetto = BindaTesto(_Oggetto, _Traccia, _Destinatario)
                    ElseIf _Traccia.TipoTraccia = Traccia.TipiTraccia.InVerifica Then
                        If _Traccia.DataPresaVisione.HasValue Then
                            _Oggetto = "Il passo " & _Traccia.Passo.Nome & " del processo " & Me.WorkFlow.TipoWorkFlow.Nome &
                            " relativo al documento rif. " & Me.Documento.ID & " rimandato in verifica è stato letto"
                        End If
                    End If
                    _Spedizione = New Spedizione(_TipoInvio, _Oggetto,
                                           _Traccia.Note, _Destinatario, Nothing)
                    _Spedizione.Link = SAApplication.Utility.Varie.RootApplicazione & "/default.aspx?CodFun=turing&IDDatiDoc=" & Me.Documento.ID
            End Select

            Return _Spedizione
        End Function
        Public Sub InvioMessagistica(ByVal _Traccia As Traccia)
            Select Case _Traccia.Passo.IdTipoStep
                Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                    If DirectCast(_Traccia.Passo, Azione).AvvisoPerCtesibio Or
                    DirectCast(_Traccia.Passo, Azione).AvvisoPerEmail Or
                    DirectCast(_Traccia.Passo, Azione).AvvisoPerPosta Or
                    DirectCast(_Traccia.Passo, Azione).AvvisoPerSms Then
                        '_Traccia.IDUtentiDestinatari = TracciaController.CaricaDestinatari(_Traccia.ID)
                        Dim _Messaggio As New Oggetti.Comunicazioni.Messaggio
                        _Messaggio.IDOggettoInviante = _Traccia.ID
                        _Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.Nastro
                        _Messaggio.Committente.ID = Me.WorkFlow.TipoWorkFlow.IDCommittente
                        _Messaggio.Mittente.ID = _IDUtente
                        Dim _ListaUtentiInvio As New List(Of Integer?)
                        If _Traccia.IDUtentiDestinatari IsNot Nothing AndAlso _Traccia.IDUtentiDestinatari.Count > 0 Then _ListaUtentiInvio = _Traccia.IDUtentiDestinatari
                        For Each _IDRuoloOrganizzativo As Integer In _Traccia.IDRuoliOrganizzativiDestinatari
                            Dim _RuoloOrg As RuoloOrganizzativo = RuoloOrganizzativoController.getOggetto(_IDRuoloOrganizzativo)
                            _ListaUtentiInvio.AddRange(_RuoloOrg.Utenti.Select(Function(u) u.ID))
                            For Each _Ruolo As Ruolo In _RuoloOrg.Ruoli
                                _ListaUtentiInvio.AddRange(_Ruolo.Utenti.Select(Function(u) u.ID))
                            Next
                        Next

                        For Each _IDUtenteDestinario As Integer In _ListaUtentiInvio.Distinct
                            If _IDUtenteDestinario <> -1 Then
                                If DirectCast(_Traccia.Passo, Azione).AvvisoPerCtesibio Then _Messaggio.Spedizioni.Add(AggiungiSpedizione(_Traccia, _IDUtenteDestinario, Oggetti.Comunicazioni.Spedizione.TipiInvio.Ctesibio))
                                If DirectCast(_Traccia.Passo, Azione).AvvisoPerEmail Then _Messaggio.Spedizioni.Add(AggiungiSpedizione(_Traccia, _IDUtenteDestinario, Oggetti.Comunicazioni.Spedizione.TipiInvio.Email))
                                If DirectCast(_Traccia.Passo, Azione).AvvisoPerPosta Then _Messaggio.Spedizioni.Add(AggiungiSpedizione(_Traccia, _IDUtenteDestinario, Oggetti.Comunicazioni.Spedizione.TipiInvio.PostaPrioritariaCityPost))
                                If DirectCast(_Traccia.Passo, Azione).AvvisoPerSms Then _Messaggio.Spedizioni.Add(AggiungiSpedizione(_Traccia, _IDUtenteDestinario, Oggetti.Comunicazioni.Spedizione.TipiInvio.Sms))
                                If DirectCast(_Traccia.Passo, Azione).AvvisoPerPagina Then _Messaggio.Spedizioni.Add(AggiungiSpedizione(_Traccia, _IDUtenteDestinario, Oggetti.Comunicazioni.Spedizione.TipiInvio.Pagina))
                            End If
                        Next
                        _Messaggio = MessaggioController.Aggiorna(DM, _Messaggio)

                    End If
            End Select
        End Sub

        Public Sub InvioMessaggio(ByVal _Traccia As Traccia, ByVal Testo As String, ByVal Url As String)
            Dim _Messaggio As New Oggetti.Comunicazioni.Messaggio
            _Messaggio.IDOggettoInviante = _Traccia.ID
            _Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.Nastro
            _Messaggio.Committente.ID = Me.WorkFlow.TipoWorkFlow.IDCommittente
            _Messaggio.Mittente.ID = Me.IDUtente
            Dim _Dest As Persona = PersonaController.getOggetto(_Traccia.IDUtentiDestinatari(0))
            Dim _Spedizione As New Spedizione(Oggetti.Comunicazioni.Spedizione.TipiInvio.Ctesibio, _Traccia.Passo.Nome,
                                       Testo, _Dest, Nothing)
            If Not String.IsNullOrEmpty(Url) Then _Spedizione.Link = Url
            _Messaggio.Spedizioni.Add(_Spedizione)
            _Messaggio = MessaggioController.Aggiorna(DM, _Messaggio)
        End Sub
#End Region

        Public Sub IniziaProcesso(ByVal IDUtente As Integer?, ByVal _SalvaParziale As Boolean)
            Dim _Passo As Passo = Me.WorkFlow.TipoWorkFlow.Passi.GetItem("Inizio")
            Dim _TracciaInizio As Traccia = Me.CreazioneNuovaTraccia(_Passo, Nothing, True)
            _TracciaInizio = Me.CompletaTraccia(_TracciaInizio)
            _Passo = Me.WorkFlow.TipoWorkFlow.Passi.GetFirst
            Dim _Traccia As Traccia = Me.CreazioneNuovaTraccia(_Passo, _TracciaInizio.ID, True)
            If Not _SalvaParziale Then
                InvioMessagistica(_Traccia)
                Me.ContinuaProcesso(_Traccia, True)
            End If

        End Sub

        Private Sub IniziaSottoProcesso(ByVal _IDWorkFlow As Integer?, ByVal _IDStep As Integer?, ByVal _IDTracciaPrecedente As Integer?)
            Me.WorkFlow = WorkFlowController.getOggetto(_IDWorkFlow)
            Me.WorkFlow.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            If Me.WorkFlow.TipoWorkFlow.TempoMassimo.HasValue AndAlso Me.WorkFlow.TipoWorkFlow.TempoMassimo > 0 Then
                Me.WorkFlow.DataScadenza = DateAdd(DateInterval.Hour, CDbl(Me.WorkFlow.TipoWorkFlow.TempoMassimo), Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
            End If
            Me.WorkFlow.IDUtente = Me.IDUtente
            Me.WorkFlow = WorkFlowController.Aggiorna(DM, Me.WorkFlow)

            Dim _Passo As Passo = Nothing
            If _IDStep.HasValue Then
                _Passo = Me.WorkFlow.TipoWorkFlow.Passi.GetItem(_IDStep.Value)
                Dim _Traccia As Traccia = Me.CreazioneNuovaTraccia(_Passo, _IDTracciaPrecedente, False)
            Else
                IniziaProcesso(Me.IDUtente, True)
            End If


        End Sub

        Public Sub ContinuaProcesso(ByVal _Traccia As Traccia, ByVal Completa As Boolean?)
            ' If Not StepPrecedentiNecessariTerminati(_Traccia) Then Throw New GretaEasyEccezione("Passi Necessari non terminati", GretaEasyEccezione.TipiErrore.GENERIC)
            If Completa.HasValue AndAlso Completa.Value Then _Traccia = Me.CompletaTraccia(_Traccia)
            If _Traccia.TipoTraccia <> Traccia.TipiTraccia.InVisione Then
                Dim _Passo As Passo = Me.WorkFlow.TipoWorkFlow.Passi.GetItem(_Traccia.IDPasso.Value)
                Dim _PassiSeguenti As IEnumerable(Of Passo) = DirectCast(Me.WorkFlow.TipoWorkFlow.Passi.GetChildren(_Passo), IEnumerable)
                Select Case _Passo.IdTipoStep
                    Case Passo.TipiPasso.Azione, Passo.TipiPasso.SottoProcesso

                        If _Passo.IdTipoStep = Passo.TipiPasso.SottoProcesso OrElse DirectCast(_Passo, Azione).StepNecessario OrElse (Not DirectCast(_Passo, Azione).StepNecessario AndAlso (_Traccia.Stato = Traccia.StatiTraccia.Nuova)) Then
                            For Each _PassoSeguente As Passo In _PassiSeguenti
                                ContinuaProcesso(_PassoSeguente, _Traccia.ID)
                            Next
                        End If
                    Case Passo.TipiPasso.Alternativa
                        Dim result As Boolean = AlternativaController.VerificaCondizioni(_Passo, Me.Documento, Me.WorkFlow)
                        Dim _PassoSeguente As Passo = Nothing
                        For Each key As Integer? In _Passo.PassiFigli.Keys
                            If (_Passo.PassiFigli(key) = "D" And result) Or (_Passo.PassiFigli(key) = "S" And Not result) Then
                                _PassoSeguente = Me.WorkFlow.TipoWorkFlow.Passi.GetItem(key.Value)
                                ContinuaProcesso(_PassoSeguente, _Traccia.ID)
                            End If
                        Next
                    Case Passo.TipiPasso.Conferma
                        Dim _PassoSeguente As Passo = Nothing
                        For Each key As Integer? In _Passo.PassiFigli.Keys
                            If (_Passo.PassiFigli(key) = "D" And _Traccia.RispostaConferma) Or (_Passo.PassiFigli(key) = "S" And Not _Traccia.RispostaConferma) Then
                                _PassoSeguente = Me.WorkFlow.TipoWorkFlow.Passi.GetItem(key.Value)
                                ContinuaProcesso(_PassoSeguente, _Traccia.ID)
                            End If
                        Next
                End Select
            End If
        End Sub
        Private Sub ContinuaProcesso(ByVal _PassoSeguente As Passo, ByVal IDTracciaPadre As Integer?)
            Dim _NuovaTraccia As Traccia = CreazioneNuovaTraccia(_PassoSeguente, IDTracciaPadre, False)
            InvioMessagistica(_NuovaTraccia)
            Dim Continua_Processo As Boolean = False
            If _PassoSeguente.Nome = "Fine" Then
                Me.CompletaTraccia(_NuovaTraccia)
                Me.WorkFlow.DataFine = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Me.WorkFlow.IDUtente = Me.IDUtente
                Me.WorkFlow = WorkFlowController.Aggiorna(DM, _WorkFlow)
            Else
                Select Case _PassoSeguente.IdTipoStep
                    Case Passo.TipiPasso.Alternativa
                        ContinuaProcesso(_NuovaTraccia, True)
                    Case Passo.TipiPasso.Azione
                        If Not DirectCast(_PassoSeguente, Azione).StepNecessario Or DirectCast(_PassoSeguente, Azione).Automatico Then
                            ContinuaProcesso(_NuovaTraccia, DirectCast(_PassoSeguente, Azione).Automatico)
                        End If
                    Case Passo.TipiPasso.SottoProcesso
                        ContinuaProcesso(_NuovaTraccia, True)
                End Select
            End If
        End Sub

        Private Function CompletaTraccia(ByVal _TracciadaCompletare As Traccia) As Traccia
            Dim _Traccia As Traccia = Nothing
            If Me.WorkFlow.Tracce.GetTraccia(_TracciadaCompletare) IsNot Nothing Then
                _Traccia = Me.WorkFlow.Tracce.GetTraccia(_TracciadaCompletare)
                _Traccia.RispostaConferma = _TracciadaCompletare.RispostaConferma
            Else
                _Traccia = _TracciadaCompletare
            End If
            _Traccia.Passo = PassoController.GetOggetto(_Traccia.IDPasso)
            _Traccia.Stato = Traccia.StatiTraccia.Eseguita
            _Traccia.DataFine = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Traccia.IDUtente = Me.IDUtente
            _Traccia.Esecutore.ID = Me.IDUtente
            _Traccia = TracciaController.Aggiorna(Me.DM, _Traccia)
            If _Traccia.AvvisaEseguito Then
                Dim _Messaggio As New Messaggio
                _Messaggio.IDOggettoInviante = _Traccia.ID
                _Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.Nastro
                _Messaggio.IDUtente = IDUtente
                _Messaggio.Committente.ID = _WorkFlow.TipoWorkFlow.IDCommittente
                _Messaggio.Mittente.ID = _IDUtente
                Dim TracciaPrec As New Traccia
                TracciaPrec.ID = _Traccia.IDTracciaPrecedente
                TracciaPrec = Me.WorkFlow.Tracce.GetTraccia(TracciaPrec)
                _Messaggio.Spedizioni.Add(AggiungiSpedizione(_Traccia, TracciaPrec.IDUtente, Spedizione.TipiInvio.Pagina))
                MessaggioController.Aggiorna(DM, _Messaggio)
            End If
            'Me.WorkFlow.Tracce.GetTraccia(_Traccia.IDPasso).IDUtente = _Traccia.IDUtente
            Dim _Passo As Passo = Me.WorkFlow.TipoWorkFlow.Passi.GetItem(_Traccia.IDPasso.Value)

            Dim result As Integer? = Nothing
            If Not String.IsNullOrEmpty(_Passo.MetodoProcedura) Then
                result = EseguiClassiProcedure(_Passo.MetodoProcedura, _Traccia)
            Else
                result = Me.Documento.ID
            End If
            Select Case _Passo.IdTipoStep
                Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                    Me.Documento.IDUtente = IDUtente
                    If _Passo.IdTipoStep = Passo.TipiPasso.Azione OrElse _Traccia.RispostaConferma Then
                        Me.Documento.IDStato = DirectCast(_Passo, Azione).IDStatoDocumentoSi
                    Else
                        Me.Documento.IDStato = DirectCast(_Passo, Conferma).IDStatoDocumentoNo
                    End If
                    If String.IsNullOrEmpty(Me.Documento.Numero) Then
                        If Me.Documento.ModelloDocumento.NumeroAutomatico AndAlso
                        (
                                (_Passo.IdTipoStep = Passo.TipiPasso.Azione AndAlso DirectCast(_Passo, Azione).IniziaNumerazioneSi) _
                                OrElse
                                  (_Passo.IdTipoStep = Passo.TipiPasso.Conferma AndAlso (
                                                                                         (DirectCast(_Passo, Conferma).IniziaNumerazioneNo AndAlso Not _Traccia.RispostaConferma) _
                                                                                         OrElse
                                                                                         (DirectCast(_Passo, Conferma).IniziaNumerazioneSi AndAlso _Traccia.RispostaConferma)
                                                                                        )
                                    )
                        ) Then
                            If Not _Documento.Anno.HasValue Then
                                _Documento.Anno = Year(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                            End If

                            If Not _Documento.DataDocumento.HasValue AndAlso _Documento.ModelloDocumento.DataAutomatica Then
                                _Documento.DataDocumento = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            End If

                            Dim param As New List(Of SqlClient.SqlParameter)
                            param.Add(New SqlClient.SqlParameter("@IDDocumento", Me.Documento.ModelloDocumento.ID))
                            param.Add(New SqlClient.SqlParameter("@Anno", _Documento.Anno))
                            param.Add(New SqlClient.SqlParameter("@IdDatiDoc", _Documento.ID))
                            Me.Documento.Numero = TryCast(DM.ExScalarByProcedure("up_GetProgressivoNastro_ae", param), String)

                        End If
                    End If
                    Me.Documento = DocumentoController.Aggiorna(DM, Me.Documento)
                    Dim _StampeTraccia As List(Of Stampa) = StampaController.GetStampeTraccia(_Traccia.ID, DM)
                    Dim _Stampe As List(Of Stampa) = _StampeTraccia.FindAll(Function(Stamp) Stamp.Sicurezza.GenerazioneAutomatica = True)
                    If _Stampe IsNot Nothing AndAlso _Stampe.Count > 0 Then
                        Dim _TypeController As Type = Type.GetType(Me.Documento.ModelloDocumento.Controller, True, True)
                        Dim _Method As MethodInfo = _TypeController.GetMethod("Stampa", New Type() {GetType(DataManager), Documento.GetType, _Stampe.GetType()})
                        If _Method IsNot Nothing Then
                            _Method.Invoke(Nothing, New Object() {DM, Documento, _Stampe})
                        End If
                    End If


                Case Passo.TipiPasso.SottoProcesso
                    If result.HasValue Then
                        Dim i As Integer? = Nothing
                        Dim _DocumnetoSottoProcesso As Documento = DocumentoController.getOggetto(DM, i, CInt(result))
                        Dim _NastroSottoProcesso As New NastroController(DM, IDUtente, _DocumnetoSottoProcesso)
                        _NastroSottoProcesso.IniziaSottoProcesso(DirectCast(_Passo, SottoProcesso).IDWorkFlowDestinazione, DirectCast(_Passo, SottoProcesso).IDStepDestinazione, _Traccia.ID)
                    Else
                        Throw New GretaEasyEccezione("Errore in creazione sotto processo", GretaEasyEccezione.TipiErrore.GENERIC)
                    End If
            End Select
            Return _Traccia
        End Function

        Private Function LavoraTraccia(ByVal _Passo As Passo, ByVal _IDTraccia As Integer?) As Traccia
            Dim _NuovaTraccia As New Traccia
            _NuovaTraccia.IDUtente = Me.IDUtente
            _NuovaTraccia.IdUtenteCreazione = Me.IDUtente
            _NuovaTraccia.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _NuovaTraccia.Stato = Traccia.StatiTraccia.Nuova
            _NuovaTraccia.IDPasso = _Passo.ID
            _NuovaTraccia.Passo = _Passo
            _NuovaTraccia.DataInizio = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _NuovaTraccia.Documento = Me.Documento
            _NuovaTraccia.WorkFlow = Me.WorkFlow
            _NuovaTraccia.Visibile = _Passo.Visibile
            If _IDTraccia.HasValue Then
                _NuovaTraccia.IDTracciaPrecedente = _IDTraccia.Value
            End If
            Return _NuovaTraccia
        End Function
        Private Function CreazioneNuovaTraccia(ByVal _Passo As Passo, ByVal _IDTraccia As Integer?, ByVal PrimoPasso As Boolean) As Traccia
            Dim _NuovaTraccia As Traccia = LavoraTraccia(_Passo, _IDTraccia)
            _NuovaTraccia.TipoTraccia = Traccia.TipiTraccia.Normale
            Select Case _Passo.IdTipoStep
                Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                    If Not PrimoPasso Then
                        _NuovaTraccia.IDUtentiDestinatari = Me.GetUtentiDestinatariPasso(_Passo)
                        _NuovaTraccia.IDRuoliOrganizzativiDestinatari = Me.GetRuoliOrganizzativiDestinatariPasso(_Passo)
                    Else
                        _NuovaTraccia.IDUtentiDestinatari.Add(Me.IDUtente)
                    End If
            End Select
            _NuovaTraccia = TracciaController.Aggiorna(DM, _NuovaTraccia)
            Me.WorkFlow.Tracce.Push(_NuovaTraccia)
            Return _NuovaTraccia
        End Function
        Private Function RicercaTracciaUtilePerRimandaInVerifica(ByVal DM As DataManager, ByVal _Traccia As Traccia, ByVal _Passi As List(Of Passo)) As Traccia
            Dim _TracciaPrecendente As New Traccia
            _TracciaPrecendente.ID = If(_Traccia.IDTracciaPrecedente.HasValue, _Traccia.IDTracciaPrecedente, -1)
            _TracciaPrecendente = WorkFlow.Tracce.GetTraccia(_TracciaPrecendente)
            If _TracciaPrecendente IsNot Nothing Then
                _TracciaPrecendente.Passo = WorkFlow.TipoWorkFlow.Passi.GetItem(_TracciaPrecendente.IDPasso.Value)
                If (_TracciaPrecendente.Stato = Traccia.StatiTraccia.InVerifica) OrElse
                (_TracciaPrecendente.Stato = Traccia.StatiTraccia.Inoltrata) OrElse
                (_Passi.Find(Function(_Pas) _Pas.ID = _TracciaPrecendente.IDPasso) Is Nothing) OrElse
                (((_TracciaPrecendente.Passo.IdTipoStep <> Passo.TipiPasso.Azione And
                    _TracciaPrecendente.Passo.IdTipoStep <> Passo.TipiPasso.Conferma) OrElse
                    (Not DirectCast(_TracciaPrecendente.Passo, Azione).StepNecessario) OrElse
                    (DirectCast(_TracciaPrecendente.Passo, Azione).Automatico)) And
                    (_TracciaPrecendente.Passo.Nome <> "Inizio")) Then

                    If TryCast(_TracciaPrecendente.Passo, Azione) IsNot Nothing AndAlso Not DirectCast(_TracciaPrecendente.Passo, Azione).StepNecessario Then
                        _TracciaPrecendente.Stato = Traccia.StatiTraccia.Annullata
                        _TracciaPrecendente.IDUtente = Me.IDUtente
                        TracciaController.Aggiorna(DM, _TracciaPrecendente)
                    End If
                    _TracciaPrecendente = RicercaTracciaUtilePerRimandaInVerifica(DM, _TracciaPrecendente, _Passi)
                End If
            End If
            Return _TracciaPrecendente
        End Function


        Private Function RicercaStatoUtilePerRimandaInVerifica(ByVal DM As DataManager, ByVal _Traccia As Traccia) As Integer
            Dim IDStato As Integer? = Nothing
            Dim _TracciaPrecendente As Traccia = _Traccia
            While Not IDStato.HasValue
                _TracciaPrecendente = TracciaController.GetOggetto(DM, _TracciaPrecendente.ID)
                _TracciaPrecendente = RicercaTracciaUtilePerRimandaInVerifica(DM, _TracciaPrecendente, Me.WorkFlow.TipoWorkFlow.Passi.GetFathers(_TracciaPrecendente.IDPasso).ToList)
                If _TracciaPrecendente IsNot Nothing Then
                    _TracciaPrecendente.Passo = WorkFlow.TipoWorkFlow.Passi.GetItem(_TracciaPrecendente.IDPasso.Value)
                    Select Case _TracciaPrecendente.Passo.IdTipoStep
                        Case Passo.TipiPasso.Azione
                            If DirectCast(_TracciaPrecendente.Passo, Azione).IDStatoDocumentoSi.HasValue Then
                                IDStato = DirectCast(_TracciaPrecendente.Passo, Azione).IDStatoDocumentoSi
                                Exit While
                            End If
                        Case Passo.TipiPasso.Conferma
                            Dim _Tracks As List(Of Traccia) = WorkFlow.Tracce.GetTracciaFiglie(_TracciaPrecendente.ID)
                            Dim d As String = _TracciaPrecendente.Passo.PassiFigli.Item(_Tracks(0).IDPasso)
                            If d = "D" AndAlso DirectCast(_TracciaPrecendente.Passo, Conferma).IDStatoDocumentoSi.HasValue Then
                                IDStato = DirectCast(_TracciaPrecendente.Passo, Conferma).IDStatoDocumentoSi
                                Exit While
                            ElseIf d = "S" AndAlso DirectCast(_TracciaPrecendente.Passo, Conferma).IDStatoDocumentoNo.HasValue Then
                                IDStato = DirectCast(_TracciaPrecendente.Passo, Conferma).IDStatoDocumentoNo
                                Exit While
                            End If
                        Case Passo.TipiPasso.InizioFine
                            IDStato = -1
                            Exit While
                    End Select
                Else
                    IDStato = -1
                    Exit While
                End If
            End While

            Return IDStato.Value
        End Function

        Public Sub RimandaInVerifica(ByVal DM As DataManager, ByVal _Traccia As Traccia, ByVal SegnalaLettura As Boolean, ByVal Note As String, ByVal AllegaNoteAlleInterne As Boolean)
            'Dim Fathers As IEnumerator(Of Passo) = WorkFlow.TipoWorkFlow.Passi.GetFathers(_Traccia.Passo)
            If _Traccia.Stato <> Traccia.StatiTraccia.InVerifica And _Traccia.Stato <> Traccia.StatiTraccia.Inoltrata Then
                _Traccia.Stato = Traccia.StatiTraccia.InVerifica
                _Traccia.DataFine = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Traccia.Esecutore.ID = Me.IDUtente
                TracciaController.Aggiorna(DM, _Traccia)
            End If


            Dim _TracciaPrecendente As Traccia = RicercaTracciaUtilePerRimandaInVerifica(DM, _Traccia, Me.WorkFlow.TipoWorkFlow.Passi.GetFathers(_Traccia.IDPasso).ToList)
            If _TracciaPrecendente IsNot Nothing Then
                Dim IDStato As Integer? = Nothing
                Dim _PassoPrec = WorkFlow.TipoWorkFlow.Passi.GetItem(_TracciaPrecendente.IDPasso.Value)
                If DirectCast(_PassoPrec, Azione).IDStatoDocumentoSi.HasValue OrElse (TryCast(_PassoPrec, Conferma) IsNot Nothing _
                                                                                     AndAlso DirectCast(_PassoPrec, Conferma).IDStatoDocumentoNo.HasValue) Then
                    IDStato = RicercaStatoUtilePerRimandaInVerifica(DM, _TracciaPrecendente)
                    Me.Documento.IDStato = IDStato
                    Me.Documento = DocumentoController.Aggiorna(DM, Me.Documento)
                End If
                Dim _NuovaTraccia As Traccia = _TracciaPrecendente.Clone
                With _NuovaTraccia
                    .IDUtente = Me.IDUtente
                    .IDTracciaPrecedente = _Traccia.ID
                    .TipoTraccia = Traccia.TipiTraccia.InVerifica
                    .DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    .Stato = Traccia.StatiTraccia.Nuova
                    .Visibile = _TracciaPrecendente.Passo.Visibile
                    .SegnalaLettura = SegnalaLettura
                    .Note = Note
                    .IDUtentiDestinatari.Add(_TracciaPrecendente.Esecutore.ID)
                    '.IDRuoliOrganizzativiDestinatari = Me.GetRuoliOrganizzativiDestinatariPasso(_TracciaPrecendente.Passo)
                End With
                If AllegaNoteAlleInterne Then AggiungiNoteAlFascicolo(Note)
                _NuovaTraccia = TracciaController.Aggiorna(DM, _NuovaTraccia)
                InvioMessaggio(_NuovaTraccia, "In Verifica/" & _NuovaTraccia.Passo.Nome & ": " & Me.WorkFlow.TipoWorkFlow.Nome & " " & Me.Documento.ID, SAApplication.Utility.Varie.RootApplicazione & "/default.aspx?CodFun=turing&IDTraccia=" & _NuovaTraccia.ID)
            End If
            Dim _TraccieFiglie As List(Of Traccia) = WorkFlow.Tracce.GetTracciaFiglie(_TracciaPrecendente.ID)
            For Each _TracciaFiglia As Traccia In _TraccieFiglie
                If _TracciaFiglia.Stato = Traccia.StatiTraccia.Nuova And _TracciaFiglia.ID <> _Traccia.ID Then
                    _TracciaFiglia.Esecutore.ID = Me.IDUtente
                    _TracciaFiglia.Stato = Traccia.StatiTraccia.Annullata
                    TracciaController.Aggiorna(DM, _TracciaFiglia)

                End If
            Next
        End Sub

        Public Sub InoltraTraccia(ByVal IDUtenteRicevente As Integer?, ByVal _Traccia As Traccia, ByVal AvvisaLettura As Boolean, ByVal AvvisaEseguito As Boolean, ByVal Note As String, ByVal AllegaNoteAlleInterne As Boolean)
            _Traccia.Stato = Traccia.StatiTraccia.Inoltrata
            _Traccia.IDUtente = Me.IDUtente
            _Traccia = TracciaController.Aggiorna(DM, _Traccia)
            Dim _NuovaTraccia As Traccia = LavoraTraccia(_Traccia.Passo, _Traccia.ID)
            With _NuovaTraccia
                .TipoTraccia = Traccia.TipiTraccia.Inoltrata
                .AvvisaEseguito = AvvisaEseguito
                .SegnalaLettura = AvvisaLettura
                .Note = Note
                .IDUtentiDestinatari.Add(IDUtenteRicevente)
            End With
            If AllegaNoteAlleInterne Then AggiungiNoteAlFascicolo(Note)
            _NuovaTraccia = TracciaController.Aggiorna(DM, _NuovaTraccia)
            InvioMessaggio(_NuovaTraccia,
                                       "Inoltrata/" & DirectCast(_NuovaTraccia.Passo, Azione).Nome & ": " & Me.WorkFlow.TipoWorkFlow.Nome & " " & Me.Documento.ID, SAApplication.Utility.Varie.RootApplicazione & "/default.aspx?CodFun=turing&IDTraccia=" & _NuovaTraccia.ID)
            Me.WorkFlow.Tracce.Push(_NuovaTraccia)
        End Sub

        Public Sub InviaInVisione(ByVal IDUtenteRicevente As Integer?, ByVal _Traccia As Traccia, ByVal AvvisaLettura As Boolean, ByVal Note As String, ByVal AllegaNoteAlleInterne As Boolean)
            Dim _NuovaTraccia As Traccia = LavoraTraccia(_Traccia.Passo, _Traccia.ID)
            With _NuovaTraccia
                .TipoTraccia = Traccia.TipiTraccia.InVisione
                .IDUtentiDestinatari.Add(IDUtenteRicevente)
                .SegnalaLettura = AvvisaLettura
                .Note = Note
            End With
            If AllegaNoteAlleInterne Then AggiungiNoteAlFascicolo(Note)
            _NuovaTraccia = TracciaController.Aggiorna(DM, _NuovaTraccia)
            InvioMessaggio(_NuovaTraccia, "In Visione/" & DirectCast(_Traccia.Passo, Azione).Nome & ": " & Me.WorkFlow.TipoWorkFlow.Nome & " " & Me.Documento.ID, SAApplication.Utility.Varie.RootApplicazione & "/default.aspx?CodFun=turing&IDTraccia=" & _Traccia.ID)
            Me.WorkFlow.Tracce.Push(_NuovaTraccia)
        End Sub
        Private Sub AggiungiNoteAlFascicolo(ByVal Note As String)
            Dim _Fascicolo As New Fascicolo
            _Fascicolo.IDDatiDocumento = Documento.ID
            '_Fascicolo.ModelloDocumento = Documento.ModelloDocumento
            _Fascicolo.IDUtente = IDUtente
            Dim _ElementoFascicolo As New ElementoFascicolo
            _ElementoFascicolo.Descrizione = Note
            _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Nota
            _Fascicolo.ElementiFascicolo.Add(_ElementoFascicolo)
            FascicoloController.Aggiorna(DM, _Fascicolo)
        End Sub


#End Region

    End Class
End Namespace

