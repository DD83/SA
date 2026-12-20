Imports System.Collections.Generic
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti
    <Serializable()> _
    Public MustInherit Class OggettoPadre
        Implements ICloneable, IOggetto, IDinamica


#Region "Costruttore"
       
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
        Private _IDUtente As Integer?
        Private _IdUtenteCreazione As Integer?
        Protected Friend _ListaTipologiaCampi As List(Of Supporto.Campo)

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
     
        Property ID() As Integer? Implements IOggetto.ID
            Get
                Return Me._ID
            End Get
            Set(ByVal value As Integer?)
                Me._ID = value
            End Set
        End Property
        Public Property IDStato() As Integer? Implements IOggetto.IdStato
            Get
                Return (Me._IDStato)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDStato = Value
            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return (Me._Stato)
            End Get
            Set(ByVal Value As String)
                Me._Stato = Value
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
        Public Property IDUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return (Me._IDUtenteCancellazione)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDUtenteCancellazione = Value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return (Me._DataCreazione)
            End Get
            Set(ByVal Value As Date?)
                Me._DataCreazione = Value
            End Set
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return (Me._DataCancellazione)
            End Get
            Set(ByVal Value As Date?)
                Me._DataCancellazione = Value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return (Me._Descrizione)
            End Get
            Set(ByVal Value As String)
                Me._Descrizione = Value
            End Set
        End Property
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get

        End Property
        Public Overridable ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, True, False))
                Me._ListaTipologiaCampi.Add(New Campo("IDUtente", "IDUtente", "Intero", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Return Me._ListaTipologiaCampi
            End Get
        End Property

#End Region

#Region "Interfaccia IOggetto Metodi MustOverride"
        Public MustOverride Function Clone() As Object Implements System.ICloneable.Clone
        Public MustOverride Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
        Public MustOverride Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
#End Region


#Region "Propietà"
        Private _Fascicolo As Fascicolo
        Public Property Fascicolo() As Fascicolo
            Get
                Return Me._Fascicolo
            End Get
            Set(ByVal value As Fascicolo)
                Me._Fascicolo = value
            End Set
        End Property
#End Region

        Public Sub Storicizza()
        End Sub





    End Class
End Namespace
