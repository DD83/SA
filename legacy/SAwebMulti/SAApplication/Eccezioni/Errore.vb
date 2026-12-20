Imports System.Configuration

Namespace Eccezioni
    Public Class Errore
        Public Sub New(ByVal _Codice As String, ByVal _Testo As String, ByVal _StackChiamata As String, ByVal _Utente As Oggetti.Utente, ByVal _Gravita As Severity)
            Me.Codice = _Codice
            Me.Testo = _Testo
            Me.StackChiamate = _StackChiamata
            Me.IDUtente = _Utente.ID
            Me.Utente = _Utente.Persona.Denominazione
            Me.Gravita = _Gravita
        End Sub
        Public Sub New(ByVal _Codice As String, ByVal IDObject As Integer?, ByVal _Testo As String, ByVal _StackChiamata As String, ByVal _Utente As Oggetti.Utente, ByVal _Gravita As Severity)
            Me.Codice = _Codice
            Me.Testo = _Testo
            Me.StackChiamate = _StackChiamata
            Me.IDUtente = _Utente.ID
            Me.Utente = _Utente.Persona.Denominazione
            Me.Gravita = _Gravita
            Me.IDObject = IDObject
        End Sub
        Public Sub New(ByVal _Codice As String, ByVal _Testo As String, ByVal _Gravita As Severity)
            Me.Codice = _Codice
            Me.Testo = _Testo
            Me.Gravita = _Gravita
        End Sub
        'Public Sub New(ByVal _Codice As String, ByVal _Testo As String, ByVal _tipo As GretaEasyEccezione.TipiErrore)
        '    Me.Codice = _Codice
        '    Me.Testo = _Testo
        '    If _tipo = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then Me.Gravita = Severity.Info
        'End Sub
        Public Sub New(ByVal _Testo As String)
            Me.Codice = "Info"
            Me.Testo = _Testo
            Me.Gravita = Severity.Info
        End Sub

        Public Enum Severity
            Grave
            Alert
            Info
            Sistema
        End Enum

        Private _Gravita As Severity
        Private _Testo As String
        Private _Codice As String
        Private _StackChiamate As String
        Private _IDUtente As Integer
        Private _Utente As String
        Private _IDObject As Integer?

        Public Property IDObject() As Integer?
            Get
                Return _IDObject
            End Get
            Set(ByVal Value As Integer?)
                _IDObject = Value
            End Set
        End Property

        Public Property Gravita() As Severity
            Get
                Return _Gravita
            End Get
            Set(ByVal Value As Severity)
                _Gravita = Value
            End Set
        End Property
        Public Property Testo() As String
            Get
                Return _Testo
            End Get
            Set(ByVal Value As String)
                _Testo = Value
            End Set
        End Property
        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
            End Set
        End Property
        Public Property StackChiamate() As String
            Get
                Return _StackChiamate
            End Get
            Set(ByVal Value As String)
                _StackChiamate = Value
            End Set
        End Property
        Public Property Utente() As String
            Get
                Return _Utente
            End Get
            Set(ByVal Value As String)
                _Utente = Value
            End Set
        End Property
        Public Property IDUtente() As Integer
            Get
                Return _IDUtente
            End Get
            Set(ByVal Value As Integer)
                _IDUtente = Value
            End Set
        End Property

        Public ReadOnly Property Data() As Date
            Get
                Return Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            End Get
        End Property
    End Class
End Namespace
