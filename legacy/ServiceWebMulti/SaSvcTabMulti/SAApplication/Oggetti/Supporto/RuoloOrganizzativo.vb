Imports System.ComponentModel
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti
Namespace Oggetti.Supporto
    <Serializable()> _
Public Class RuoloOrganizzativo
        Implements IOggetto
        Public Sub New()
            Me.Ruoli = New List(Of Ruolo)
            Me.Utenti = New List(Of Utente)
            Me.RuoliOrganizzativiFigli = New List(Of Integer)
        End Sub
#Region "Interfaccia IOggetto"

        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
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
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return (Me._Sicurezza)
            End Get
            Set(ByVal Value As Sicurezza)
                Me._Sicurezza = Value
            End Set
        End Property

        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return _DataCancellazione
            End Get
            Set(ByVal value As Date?)
                _DataCancellazione = value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return _DataCreazione
            End Get
            Set(ByVal value As Date?)
                _DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return _Descrizione
            End Get
            Set(ByVal value As String)
                _Descrizione = value
            End Set
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return _ID
            End Get
            Set(ByVal value As Integer?)
                _ID = value
            End Set
        End Property
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property

        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRuoloOrganizzativo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RuoloOrganizzativo", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDOrganigramma", "IDOrganigramma")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipo", "IDTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataX", "CoordinataX")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataY", "CoordinataY")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Esterno", "Esterno")
        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            ' _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Indirizzo", "Indirizzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRuoloOrganizzativo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RuoloOrganizzativo", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDOrganigramma", "IDOrganigramma")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipo", "IDTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataX", "CoordinataX")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataY", "CoordinataY")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Esterno", "Esterno")
            Return _dr
        End Function
#End Region
        Private _IDOrganigramma As Integer?        Private _Nome As String        Private _Esterno As Boolean?        Private _Ruoli As List(Of Ruolo)        Private _Utenti As List(Of Utente)        Private _CoordinataX As Decimal?
        Private _CoordinataY As Decimal?
        Private _IDTipo As Integer?        Private _RuoliOrganizzativiFigli As List(Of Integer)        Private _SalvataggioCompleto As Boolean?
        Public Property SalvataggioCompleto() As Boolean?
        	Get
        		Return _SalvataggioCompleto
        	End Get
        	Set(ByVal Value As Boolean?)
        		_SalvataggioCompleto = Value
        	End Set
        End Property

        Public Property RuoliOrganizzativiFigli() As List(Of Integer)
            Get
                Return _RuoliOrganizzativiFigli
            End Get
        	Set(ByVal Value As List(Of Integer))
                _RuoliOrganizzativiFigli = Value
            End Set
        End Property

        Public Property IDTipo() As Integer?
        	Get
        		Return _IDTipo
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDTipo = Value
        	End Set
        End Property

        Public Property CoordinataX() As Decimal?
            Get
                Return _CoordinataX
            End Get
            Set(ByVal Value As Decimal?)
                _CoordinataX = Value
            End Set
        End Property

        Public Property CoordinataY() As Decimal?
            Get
                Return _CoordinataY
            End Get
            Set(ByVal Value As Decimal?)
                _CoordinataY = Value
            End Set
        End Property
        Public Property Utenti() As List(Of Utente)
            Get
                Return _Utenti
            End Get
            Set(ByVal Value As List(Of Utente))
                _Utenti = Value
            End Set
        End Property

        Public Property Ruoli() As List(Of Ruolo)
            Get
                Return _Ruoli
            End Get
            Set(ByVal Value As List(Of Ruolo))
                _Ruoli = Value
            End Set
        End Property

        Public Property Esterno() As Boolean?
        	Get
        		Return _Esterno
        	End Get
        	Set(ByVal Value As Boolean?)
        		_Esterno = Value
        	End Set
        End Property

        Public Property Nome() As String
        	Get
        		Return _Nome
        	End Get
        	Set(ByVal Value As String)
        		_Nome = Value
        	End Set
        End Property

        Public Property IDOrganigramma() As Integer?
        	Get
        		Return _IDOrganigramma
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDOrganigramma = Value
        	End Set
        End Property



    End Class
End Namespace
