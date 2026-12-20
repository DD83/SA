Imports GretaEasyApplication.Oggetti.Supporto
Imports GretaEasyApplication.Oggetti.Supporto.Elementi
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class DatoPregresso
        Implements IOggetto

#Region "Proprietà"

        Private _IDDatiDocumento As Integer?        Public Property IDDatiDocumento() As Integer?
            Get
                Return _IDDatiDocumento
            End Get
            Set(ByVal Value As Integer?)
                _IDDatiDocumento = Value
            End Set
        End Property
#End Region


#Region "Ereditati"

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
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return Me._DataCancellazione
            End Get
            Set(ByVal value As Date?)
                Me._DataCancellazione = value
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
        Public Property IDStato() As Integer? Implements IOggetto.IdStato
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

#Region "Metodi Ereditati"


        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "Principale", "Principale")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Principale", "Principale")
            Return _dr
        End Function

#End Region


    End Class
End Namespace
