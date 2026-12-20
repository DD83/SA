Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text

Namespace Oggetti.EntitaWorkFlow
    <Serializable()> _
    Public Class Traccia
        Implements IOggetto, ICloneable


        Dim _StrSql As StringBuilder

#Region "Costruttori"
        Public Sub New()
            Me.WorkFlow = New WorkFlow
            Me.Documento = New Documento
            Me.Esecutore = New Persona
            Me.Passo = New Passo
            Me.UtentePresaVisione = New Persona
        End Sub
#End Region

#Region "Proprietà"
        Private _DataInizio As Date?
        Private _DataFine As Date?
        Private _SegnalaLettura As Boolean?
        Private _Messaggio As String
        Private _Visibile As Boolean?
        Private _IDUtentiDestinatari As New List(Of Integer?)
        Private _IDRuoliOrganizzativiDestinatari As New List(Of Integer?)
        Private _Passo As Passo
        Private _IDPasso As Integer?
        Private _Documento As Documento
        Private _WorkFlow As WorkFlow
        Private _Star As Boolean?
        Private _Note As String
        Private _NotePersonali As String
        'Private _IDUtentePresaVisione As Integer?
        Private _TracciaPrecedente As Traccia
        Private _IDTracciaPrecedente As Integer?
        Private _AvvisaEseguito As Boolean?
        Private _MessaggioScadenzaInviato As Boolean?
        Private _MessaggioEseguitoInviato As Boolean?
        Private _NoteSuPagina As String
        Private _Urgente As Boolean?
        Private _RispostaConferma As Boolean?
        Private _DataPresaVisione As Date?
        Private _TipoTraccia As TipiTraccia = TipiTraccia.Normale
        Private _Esecutore As Persona
        Private _UtentePresaVisione As Persona

        Public Property UtentePresaVisione() As Persona
            Get
                Return _UtentePresaVisione
            End Get
            Set(ByVal Value As Persona)
                _UtentePresaVisione = Value
            End Set
        End Property


        Public Property Esecutore() As Persona
            Get
                Return _Esecutore
            End Get
            Set(ByVal value As Persona)
                _Esecutore = value
            End Set
        End Property


        Public Property TipoTraccia() As TipiTraccia
            Get
                Return _TipoTraccia
            End Get
            Set(ByVal Value As TipiTraccia)
                _TipoTraccia = Value
            End Set
        End Property

        Public ReadOnly Property Letta() As Boolean
            Get
                Return Me.DataPresaVisione.HasValue
            End Get

        End Property


        Public Property DataPresaVisione() As Date?
            Get
                Return _DataPresaVisione
            End Get
            Set(ByVal Value As Date?)
                _DataPresaVisione = Value
            End Set
        End Property


        Public Property RispostaConferma() As Boolean?
            Get
                Return _RispostaConferma
            End Get
            Set(ByVal Value As Boolean?)
                _RispostaConferma = Value
            End Set
        End Property
        Public Property Urgente() As Boolean?
            Get
                Return _Urgente
            End Get
            Set(ByVal Value As Boolean?)
                _Urgente = Value
            End Set
        End Property
        Public Property NoteSuPagina() As String
            Get
                Return _NoteSuPagina
            End Get
            Set(ByVal Value As String)
                _NoteSuPagina = Value
            End Set
        End Property
        Public Property MessaggioEseguitoInviato() As Boolean?
            Get
                Return _MessaggioEseguitoInviato
            End Get
            Set(ByVal Value As Boolean?)
                _MessaggioEseguitoInviato = Value
            End Set
        End Property
        Public Property MessaggioScadenzaInviato() As Boolean?
            Get
                Return _MessaggioScadenzaInviato
            End Get
            Set(ByVal Value As Boolean?)
                _MessaggioScadenzaInviato = Value
            End Set
        End Property
        Public Property AvvisaEseguito() As Boolean?
            Get
                Return _AvvisaEseguito
            End Get
            Set(ByVal Value As Boolean?)
                _AvvisaEseguito = Value
            End Set
        End Property

        Public Property TracciaPrecedente() As Traccia
            Get
                Return _TracciaPrecedente
            End Get
            Set(ByVal Value As Traccia)
                _TracciaPrecedente = Value
            End Set
        End Property
        Public Property IDTracciaPrecedente() As Integer?
            Get
                Return _IDTracciaPrecedente
            End Get
            Set(ByVal Value As Integer?)
                _IDTracciaPrecedente = Value
            End Set
        End Property
        'Public Property IDUtentePresaVisione() As Integer?
        '    Get
        '        Return _IDUtentePresaVisione
        '    End Get
        '    Set(ByVal Value As Integer?)
        '        _IDUtentePresaVisione = Value
        '    End Set
        'End Property
        Public Property NotePersonali() As String
            Get
                Return _NotePersonali
            End Get
            Set(ByVal Value As String)
                _NotePersonali = Value
            End Set
        End Property
        Public Property Note() As String
            Get
                Return _Note
            End Get
            Set(ByVal Value As String)
                _Note = Value
            End Set
        End Property
        Public Property Star() As Boolean?
            Get
                Return _Star
            End Get
            Set(ByVal Value As Boolean?)
                _Star = Value
            End Set
        End Property
        Public Property IDUtentiDestinatari() As List(Of Integer?)
            Get
                Return (Me._IDUtentiDestinatari)
            End Get
            Set(ByVal Value As List(Of Integer?))
                Me._IDUtentiDestinatari = Value
            End Set
        End Property
        Public Property IDRuoliOrganizzativiDestinatari() As List(Of Integer?)
            Get
                Return (Me._IDRuoliOrganizzativiDestinatari)
            End Get
            Set(ByVal Value As List(Of Integer?))
                Me._IDRuoliOrganizzativiDestinatari = Value
            End Set
        End Property
        Public Property Passo() As Passo
            Get
                Return (Me._Passo)
            End Get
            Set(ByVal Value As Passo)
                Me._Passo = Value
            End Set
        End Property
        Public Property IDPasso() As Integer?
            Get
                Return (Me._IDPasso)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDPasso = Value
            End Set
        End Property
        Public Property WorkFlow() As WorkFlow
            Get
                Return _WorkFlow
            End Get
            Set(ByVal Value As WorkFlow)
                _WorkFlow = Value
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
        Public Property DataInizio() As Date?
            Get
                Return (Me._DataInizio)
            End Get
            Set(ByVal Value As Date?)
                Me._DataInizio = Value
            End Set
        End Property
        Public Property DataFine() As Date?
            Get
                Return (Me._DataFine)
            End Get
            Set(ByVal Value As Date?)
                Me._DataFine = Value
            End Set
        End Property
        Public Property SegnalaLettura() As Boolean?
            Get
                Return (Me._SegnalaLettura)
            End Get
            Set(ByVal Value As Boolean?)
                Me._SegnalaLettura = Value
            End Set
        End Property
        Public Property Messaggio() As String
            Get
                Return (Me._Messaggio)
            End Get
            Set(ByVal Value As String)
                Me._Messaggio = Value
            End Set
        End Property
        Public Property Visibile() As Boolean?
            Get
                Return (Me._Visibile)
            End Get
            Set(ByVal Value As Boolean?)
                Me._Visibile = Value
            End Set
        End Property
#End Region

#Region "Interfaccia IOggetto"
        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
        Private _DM As DataManager
        Private _IDUtente As Integer?
        Private _IdUtenteCreazione As Integer?
        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return (Me._IDUtente)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDUtente = Value
            End Set
        End Property
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return Me._IdUtenteCreazione
            End Get
            Set(ByVal value As Integer?)
                Me._IdUtenteCreazione = value
            End Set
        End Property
        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDNastro", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStato", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me.Documento, _dr, "IDdatiDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStep", "IDPasso")
            DataUtility.PutCampoDBInProprieta(Me.Passo, _dr, "IDStep", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Passo, _dr, "NomeStep", "Nome")
            DataUtility.PutCampoDBInProprieta(Me.Passo, _dr, "WorkflowDescrizione", "WorkflowDescrizione")
            DataUtility.PutCampoDBInProprieta(Me.Passo, _dr, "WorkflowCodice", "WorkflowCodice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizio", "DataInizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Urgente", "Urgente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPresaVisione", "DataPresaVisione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Star", "Star")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NotePersonali", "NotePersonali")
            If Utility.Varie.CBoolean(_dr("InVerifica")) Then
                Me.Stato = Traccia.StatiTraccia.InVerifica
            ElseIf Utility.Varie.CBoolean(_dr("Inoltrata")) Then
                Me.Stato = Traccia.StatiTraccia.Inoltrata
            ElseIf Utility.Varie.CBoolean(_dr("Annullato")) Then
                Me.Stato = StatiTraccia.Annullata
            ElseIf Utility.Varie.CBoolean(_dr("Eseguito")) Then
                Me.Stato = StatiTraccia.Eseguita
            Else
                Me.Stato = StatiTraccia.Nuova
            End If
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Errore", "Errore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFine", "DataFine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IDUtenteCeazione")
            DataUtility.PutCampoDBInProprieta(Me.UtentePresaVisione, _dr, "IDUtentePresaVisione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.UtentePresaVisione, _dr, "UtentePresaVisioneCognome", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me.UtentePresaVisione, _dr, "UtentePresaVisioneNome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDNastroPrecedente", "IDTracciaPrecedente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SegnalaLettura", "SegnalaLettura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoTraccia", "TipoTraccia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Messaggio", "Messaggio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisaEseguito", "AvvisaEseguito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MessaggioEseguitoInviato", "MessaggioEseguitoInviato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisaSeScaduto", "AvvisaSeScaduto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MessaggioScadenzaInviato", "MessaggioScadenzaInviato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteSuPagina", "NoteSuPagina")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me.WorkFlow, _dr, "IdProcesso", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Esecutore, _dr, "IDUtenteEsecutore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Esecutore, _dr, "CognomeUtenteEsecutore", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me.Esecutore, _dr, "NomeUtenteEsecutore", "Nome")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDNastro", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStato", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Documento, _dr, "IDdatiDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStep", "IDPasso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizio", "DataInizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Urgente", "Urgente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataPresaVisione", "DataPresaVisione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Star", "Star")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NotePersonali", "NotePersonali")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Parziale", "Parziale")
            Select Case Me.Stato
                Case Traccia.StatiTraccia.InVerifica
                    _dr("InVerifica") = True
                    _dr("Annullato") = False
                    _dr("Eseguito") = False
                    _dr("Inoltrata") = False
                Case Traccia.StatiTraccia.Inoltrata
                    _dr("Inoltrata") = True
                    _dr("Annullato") = False
                    _dr("Eseguito") = False
                    _dr("InVerifica") = False
                Case Traccia.StatiTraccia.Eseguita
                    _dr("Eseguito") = True
                    _dr("Annullato") = False
                    _dr("InVerifica") = False
                    _dr("Inoltrata") = False
                Case Traccia.StatiTraccia.Annullata
                    _dr("Annullato") = True
                    _dr("Eseguito") = False
                    _dr("InVerifica") = False
                    _dr("Inoltrata") = False
                Case Else
                    _dr("Annullato") = False
                    _dr("Eseguito") = False
                    _dr("InVerifica") = False
                    _dr("Inoltrata") = False
            End Select
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Errore", "Errore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFine", "DataFine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IDUtenteCeazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.UtentePresaVisione, _dr, "IDUtentePresaVisione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Esecutore, _dr, "IDUtenteEsecutore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDNastroPrecedente", "IDTracciaPrecedente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SegnalaLettura", "SegnalaLettura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoTraccia", "TipoTraccia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Messaggio", "Messaggio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisaEseguito", "AvvisaEseguito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MessaggioEseguitoInviato", "MessaggioEseguitoInviato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisaSeScaduto", "AvvisaSeScaduto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MessaggioScadenzaInviato", "MessaggioScadenzaInviato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteSuPagina", "NoteSuPagina")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.WorkFlow, _dr, "IdProcesso", "ID")
            Return _dr
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public ReadOnly Property DaQuantiGiorni() As Long?

            Get
                If Me.DataCreazione.HasValue Then
                    Return DateDiff(DateInterval.Day, CDate(Me.DataCreazione.Value), Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                Else
                    Return Nothing
                End If
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return Me._DataCancellazione
            End Get
            Set(ByVal value As Date?)

            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return Me._DataCreazione
            End Get
            Set(ByVal value As Date?)
                Me._DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return Me._Descrizione
            End Get
            Set(ByVal value As String)
                Me._Descrizione = value
            End Set
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return Me._ID
            End Get
            Set(ByVal value As Integer?)
                Me._ID = value
            End Set
        End Property
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Me._IDStato
            End Get
            Set(ByVal value As Integer?)
                Me._IDStato = value
            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return Me._IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                Me._IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return Nothing
            End Get
            Set(ByVal value As Sicurezza)

            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Me._Stato
            End Get
            Set(ByVal value As String)
                Me._Stato = value
            End Set
        End Property
#End Region

#Region "Enum"
        Public Enum StatiTraccia
            Nuova = 0
            Parziale = 1
            Eseguita = 2
            Annullata = 3
            Inoltrata = 4
            InVerifica = 5
        End Enum
        Public Enum TipiTraccia
            Normale = 1
            InVisione = 2
            Inoltrata = 7
            InVerifica = 8
        End Enum
#End Region

#Region "Metodi"


#End Region

#Region "Metodi Shared"


#End Region

        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Traccia = DirectCast(Activator.CreateInstance(t), Traccia)
            newObject.WorkFlow = Me.WorkFlow
            newObject.Documento = Me.Documento
            newObject.IDPasso = Me.IDPasso
            Return newObject
        End Function


    End Class
End Namespace
