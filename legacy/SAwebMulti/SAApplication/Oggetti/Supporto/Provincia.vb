Imports System.ComponentModel
Namespace Oggetti.Supporto
    <Serializable()> _
Public Class Provincia
        Implements IOggetto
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

#End Region

        Private _Provincia As String        Private _SiglaProvincia As String        Private _Regione As Regione
        Public Property Regione() As Regione
        	Get
        		Return _Regione
        	End Get
        	Set(ByVal Value As Regione)
        		_Regione = Value
        	End Set
        End Property

        Public Property SiglaProvincia() As String
        	Get
        		Return _SiglaProvincia
        	End Get
        	Set(ByVal Value As String)
        		_SiglaProvincia = Value
        	End Set
        End Property


        Public Property Provincia() As String
        	Get
        		Return _Provincia
        	End Get
        	Set(ByVal Value As String)
        		_Provincia = Value
        	End Set
        End Property


        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDProvincia", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Provincia", "SiglaProvincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeProvincia", "Provincia")
        End Sub
        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            ' _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Indirizzo", "Indirizzo")
            Return _dr
        End Function
    End Class
End Namespace
