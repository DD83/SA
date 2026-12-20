Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Oggetti.EntitaWorkFlow
    <Serializable()> _
    Public Class Nastro
        Implements IOggetto

#Region "Costruttori"


#End Region

#Region "Proprietà"
        Private _IDProcesso As Integer?
        Private _WorkFlow As WorkFlow
        Private _IDDatiDocumento As Integer?
        Private _Documento As Documento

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
       
        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

        End Sub
        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            Return Nothing
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get

            End Get
            Set(ByVal value As Date?)

            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get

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

            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get

            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get

            End Get
            Set(ByVal value As Integer?)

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
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property

#End Region

#Region "Metodi Oggetto"
        

#End Region

    End Class
End Namespace
