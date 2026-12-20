Imports System.Collections.Generic
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Fascicolo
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
      
        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")
        End Sub
        
        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            Return Nothing
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return Nothing
            End Get
            Set(ByVal value As Date?)

            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return Nothing
            End Get
            Set(ByVal value As Date?)

            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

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
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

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

#Region "Proprietà"
        Private _IDDatiDocumento As Integer?
        Private _Modificato As Boolean

        Public Property IDDatiDocumento() As Integer?
            Get
                Return _IDDatiDocumento
            End Get
            Set(ByVal Value As Integer?)
                _IDDatiDocumento = Value
            End Set
        End Property

        Private _ElementiFascicolo As List(Of ElementoFascicolo)

        Public Property Modificato() As Boolean
            Get
                Return Me._Modificato


            End Get
            Set(ByVal value As Boolean)
                Me._Modificato = value
            End Set
        End Property

        Public Property ElementiFascicolo() As List(Of ElementoFascicolo)
            Get
                If Me._ElementiFascicolo Is Nothing Then Me._ElementiFascicolo = New List(Of ElementoFascicolo)
                Return Me._ElementiFascicolo

            End Get
            Set(ByVal value As List(Of ElementoFascicolo))
                Me._ElementiFascicolo = value
            End Set
        End Property

#End Region

        Public Sub New()
            Me.Sicurezza = New Sicurezza
            Me.ElementiFascicolo = New List(Of ElementoFascicolo)
        End Sub
    End Class
End Namespace
