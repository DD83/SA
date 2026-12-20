Imports SAApplication.Utility
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Eccezioni
Imports SAApplication.Controller
Namespace Oggetti.Comunicazioni
    <Serializable()> _
    Public Class Spedizione
        Implements IOggetto

#Region "Proprietà"
       

        Public Property Manuale() As Boolean?
        Public Property Titolo() As String
        Public Property Conoscenza() As Boolean?
        Public Property NumeroSMS() As String
        Public Property NumeroFax() As String
        Public Property UltimoErrore() As String
        Public Property Letto() As Boolean?
        Public Property NomeLottoCityPost() As String
        Public Property DataInvioACityPost() As String
        Public Property DataElaborazioneCityPost() As String
        Public Property VettoreCityPost() As String
        Public Property ArticoloCityPost() As String
        Public Property TracerCityPost() As String
        Public Property MotivoScartoCityPost() As String
        Public Property DataPostalizzazioneCityPost() As String
        Public Property ScatolaCityPost() As String
        Public Property PosizioneNellaScatolaCityPost() As String
        Public Property Email() As String
        Public Property Indirizzo() As Indirizzo
        Public Property Denominazione() As String
        Public Property DataConsegnaCityPost() As String
        Public Property StatoSpedizioneCityPost() As String
        Public Property Testo() As String
        Public Property DataSpedizione() As Date?
        Public Property Spedito() As Boolean?
        Public Property IDMessaggio() As Integer?
        Public Property Oggetto() As String
        Public Property Link() As String
        Public Property Allegati() As List(Of Risorsa)
        Public Property Errore() As Boolean?
        'Public Property TestoErrore() As Boolean?
        Public Property Tentativi() As Integer?
        Public Property Destinatario() As Persona
        Public Property TipoInvio() As TipiInvio?
        Public Property IDTipoOggettoInviante() As Integer?

        Public ReadOnly Property InviaAllegati() As Boolean
            Get
                Return Me.Allegati.Count > 0
            End Get
        End Property
#End Region
        Public Sub New()
            Me.Allegati = New List(Of Risorsa)
            Me.Destinatario = New Persona
            Me.Indirizzo = New Indirizzo
        End Sub
        Public Sub New(ByVal _dr As DataRow)
            MyClass.New()
            'Me.Allegati = New List(Of Risorsa)
            'Me.Destinatario = New Persona
            GetOggetto(_dr)
            If Not Me.ID.HasValue Then Throw New Exception("ID non presente nel DR")
        End Sub
       
        Public Sub New(
             ByVal _TipoInvio As Spedizione.TipiInvio, _
             ByVal _Oggetto As String, _
             ByVal _Testo As String, _
             ByVal _Destinatario As Persona, _
             ByVal _Allegati As List(Of Risorsa))
            MyClass.New(Nothing, _TipoInvio, _Oggetto, _Testo, _Destinatario, _Allegati)
        End Sub

        Public Sub New(ByVal Dm As DataManager, _
                       ByVal _TipoInvio As Spedizione.TipiInvio, _
                       ByVal _Oggetto As String, _
                       ByVal _Testo As String, _
                       ByVal _Destinatario As Persona, _
                       ByVal _Allegati As List(Of Risorsa))
            MyClass.New()
            Dim disponi As Boolean = False
            If Dm Is Nothing Then
                Dm = New DataManager
                disponi = True
            End If
            Try
                Me.Allegati = New List(Of Risorsa)
                Me.Destinatario = New Persona
                Me.Indirizzo = New Indirizzo
                Me.TipoInvio = _TipoInvio
                Me.Oggetto = _Oggetto
                Me.Testo = _Testo
                If _Destinatario IsNot Nothing Then
                    Me.Destinatario = _Destinatario
                End If
                If _Allegati IsNot Nothing Then
                    Me.Allegati = _Allegati
                End If
                Select Case _TipoInvio
                    Case Oggetti.Comunicazioni.Spedizione.TipiInvio.Email
                        Dim index As Integer = Destinatario.Contatti.FindIndex(Function(Cont) (Cont.TipoContatto.Codice = "Email" Or Cont.TipoContatto.DescrizioneTipo = "Email") And Cont.Predefinito = True)
                        If index < 0 Then Throw New GretaEasyEccezione("Impossibile inviare email il destinatario " & _
                        Destinatario.Denominazione & " non ha l'indirizzo e-mail nei contatti", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        Me.Email = Destinatario.Contatti(index).Valore
                        Me.Denominazione = Destinatario.Denominazione
                        Me.Titolo = Destinatario.Titolo.DescrizioneTipo

                    Case Oggetti.Comunicazioni.Spedizione.TipiInvio.PEC
                        Dim index As Integer = Destinatario.Contatti.FindIndex(Function(Cont) (Cont.TipoContatto.Codice = "PEC" Or Cont.TipoContatto.DescrizioneTipo = "PEC") And Cont.Predefinito = True)
                        If index < 0 Then Throw New GretaEasyEccezione("Impossibile inviare PEC il destinatario " & _
                        Destinatario.Denominazione & " non ha l'indirizzo PEC nei contatti", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        Me.Email = Destinatario.Contatti(index).Valore
                        Me.Denominazione = Destinatario.Denominazione
                        Me.Titolo = Destinatario.Titolo.DescrizioneTipo

                    Case Spedizione.TipiInvio.Ctesibio
                        Try
                            Dim _Utente As Utente = UtenteController.getOggetto(Dm, Destinatario.ID)
                        Catch ex As Exception
                            Throw New GretaEasyEccezione("Impossibile inviare messaggio ctesibio il destinatario " & _
                        Destinatario.Denominazione & " non ha utenza in greta", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        End Try
                    Case Spedizione.TipiInvio.Sms
                        Dim index As Integer = Destinatario.Contatti.FindIndex(Function(Cont) Cont.TipoContatto.Codice = "Sms" Or Cont.TipoContatto.DescrizioneTipo = "Sms")
                        If index < 0 Then Throw New GretaEasyEccezione("Impossibile inviare sms il destinatario " & _
                        Destinatario.Denominazione & " non ha un numero di cellulare nei contatti", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        Me.NumeroSMS = Destinatario.Contatti(index).Valore

                    Case Spedizione.TipiInvio.Fax
                        Dim index As Integer = Destinatario.Contatti.FindIndex(Function(Cont) Cont.TipoContatto.Codice = "Fax" Or Cont.TipoContatto.DescrizioneTipo = "Fax")
                        If index < 0 Then Throw New GretaEasyEccezione("Impossibile inviare fax il destinatario " & _
                        Destinatario.Denominazione & " non ha un numero di fax nei contatti", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        Me.NumeroFax = Destinatario.Contatti(index).Valore

                    Case TipiInvio.PostaPrioritariaCityPost, TipiInvio.PostaRaccomandataARCityPost, TipiInvio.PostaPrioritaria, TipiInvio.PostaRaccomandataAR
                        If Destinatario.IndirizzoRecapito Is Nothing Then Throw New GretaEasyEccezione("Impossibile inviare la Posta Prioritaria il destinatario " & _
                                    Destinatario.Denominazione & " non ha l'indirizzo recapito valorizzato", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        Me.Indirizzo = Destinatario.IndirizzoRecapito
                        Me.Denominazione = Destinatario.Denominazione
                        Me.Titolo = Destinatario.Titolo.DescrizioneTipo

                    Case Spedizione.TipiInvio.Pagina
                        Try
                            Dim _Utente As Utente = UtenteController.getOggetto(Dm, Me.Destinatario.ID)
                        Catch ex As Exception
                            Throw New GretaEasyEccezione("Impossibile inviare messaggio per pagina il destinatario " & _
                        Destinatario.Denominazione & " non ha utenza nel sistema", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        End Try
                        Me.Spedito = True
                End Select
            Catch ex As Exception
                Throw ex
            Finally
                If disponi Then Dm.Dispose()
            End Try

        End Sub


        Public Sub New(ByVal Dm As DataManager,
               ByVal _Oggetto As String, _
               ByVal _Testo As String, _
               ByVal _Titolo As String, _
               ByVal _DestinatarioNome As String, _
               ByVal _Email As String, _
               ByVal _Allegati As List(Of Risorsa))
            MyClass.New()

            Me.Allegati = New List(Of Risorsa)
            Me.TipoInvio = TipiInvio.Email
            Me.Oggetto = _Oggetto
            Me.Testo = _Testo
            If _Destinatario IsNot Nothing Then
                Me.Destinatario = _Destinatario
            End If
            If _Allegati IsNot Nothing Then
                Me.Allegati = _Allegati
            End If

            If String.IsNullOrEmpty(_Email) OrElse Not _Email.Contains("@") Then Throw New GretaEasyEccezione("Impossibile inviare email l'indirizzo scelto non è valido " _
            , GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
            Me.Email = _Email
            Me.Denominazione = _DestinatarioNome
            Me.Titolo = _Titolo
        End Sub



        Public Sub New(_TipoInvio As TipiInvio,
              ByVal _Oggetto As String, _
              ByVal _Testo As String, _
              ByVal _Titolo As String, _
              ByVal _DestinatarioNome As String, _
              ByVal _Contatto As String, _
              ByVal _Allegati As List(Of Risorsa))
            Me.Allegati = New List(Of Risorsa)
            Me.TipoInvio = _TipoInvio
            Me.Oggetto = _Oggetto
            Me.Testo = _Testo
            If _Allegati IsNot Nothing Then
                Me.Allegati = _Allegati
            End If
            Me.Denominazione = _DestinatarioNome
            Me.Titolo = _Titolo
            Select Case _TipoInvio
                Case Oggetti.Comunicazioni.Spedizione.TipiInvio.Email, Oggetti.Comunicazioni.Spedizione.TipiInvio.PEC
                    Me.Email = _Contatto
                Case Oggetti.Comunicazioni.Spedizione.TipiInvio.Fax
                    Me.NumeroFax = _Contatto
            End Select
        End Sub

        Public Enum TipiInvio
            Email = 0
            Sms = 1
            PostaOrdinaria = 2
            Fax = 3
            PostaPrioritaria = 4
            PostaRaccomandataAR = 5
            PostaCorriere = 6
            Ctesibio = 7
            RaccomandataAMano = 8
            PostaPrioritariaCityPost = 9
            PostaRaccomandataARCityPost = 10
            Pagina = 11
            PEC = 12
        End Enum

#Region "Interfaccia IOggetto"

        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato

        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDSpedizione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroSMS", "NumeroSMS")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroFax", "NumeroFax")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UltimoErrore", "UltimoErrore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Letto", "Letto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Manuale", "Manuale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Spedito", "Spedito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeLottoCityPost", "NomeLottoCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInvioACityPost", "DataInvioACityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataElaborazioneCityPost", "DataElaborazioneCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VettoreCityPost", "VettoreCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ArticoloCityPost", "ArticoloCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TracerCityPost", "TracerCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MotivoScartoCityPost", "MotivoScartoCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPostalizzazioneCityPost", "DataPostalizzazioneCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ScatolaCityPost", "ScatolaCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PosizioneNellaScatolaCityPost", "PosizioneNellaScatolaCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StatoSpedizioneCityPost", "StatoSpedizioneCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataConsegnaCityPost", "DataConsegnaCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Denominazione", "Denominazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Titolo", "Titolo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Email", "Email")
            DataUtility.PutCampoDBInProprieta(Me.Indirizzo, _dr, "Indirizzo", "Indirizzo")
            DataUtility.PutCampoDBInProprieta(Me.Indirizzo, _dr, "Civico", "Civico")
            DataUtility.PutCampoDBInProprieta(Me.Indirizzo, _dr, "Cap", "Cap")
            DataUtility.PutCampoDBInProprieta(Me.Indirizzo, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me.Indirizzo, _dr, "Provincia", "SiglaProvincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMessaggio", "IDMessaggio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Oggetto", "Oggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Testo", "Testo")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "InviaAllegati", "InviaAllegati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Link", "Link")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Errore", "Errore")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "UltimoErrore", "TestoErrore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Tentativi", "Tentativi")
            DataUtility.PutCampoDBInProprieta(Me.Destinatario, _dr, "IDUtenteDestinatario", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMezzoTrasmissione", "TipoInvio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Conoscenza", "Conoscenza")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDSpedizione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroSMS", "NumeroSMS")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroFax", "NumeroFax")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "UltimoErrore", "UltimoErrore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Letto", "Letto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Manuale", "Manuale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Spedito", "Spedito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeLottoCityPost", "NomeLottoCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInvioACityPost", "DataInvioACityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataElaborazioneCityPost", "DataElaborazioneCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VettoreCityPost", "VettoreCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ArticoloCityPost", "ArticoloCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TracerCityPost", "TracerCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MotivoScartoCityPost", "MotivoScartoCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataPostalizzazioneCityPost", "DataPostalizzazioneCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ScatolaCityPost", "ScatolaCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PosizioneNellaScatolaCityPost", "PosizioneNellaScatolaCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StatoSpedizioneCityPost", "StatoSpedizioneCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataConsegnaCityPost", "DataConsegnaCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Denominazione", "Denominazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Titolo", "Titolo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Email", "Email")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Indirizzo, _dr, "Indirizzo", "Indirizzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Indirizzo, _dr, "Civico", "Civico")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Indirizzo, _dr, "Cap", "Cap")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Indirizzo, _dr, "Comune", "Comune")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Indirizzo, _dr, "Provincia", "SiglaProvincia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMessaggio", "IDMessaggio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Oggetto", "Oggetto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Testo", "Testo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InviaAllegati", "InviaAllegati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Link", "Link")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Errore", "Errore")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "UltimoErrore", "TestoErrore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Tentativi", "Tentativi")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Destinatario, _dr, "IDUtenteDestinatario", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMezzoTrasmissione", "TipoInvio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Conoscenza", "Conoscenza")
            Return _dr
        End Function

#End Region

    End Class
End Namespace