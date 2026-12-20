Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Property
    <Serializable()> _
    Public Class CapitoloSpesa
        Implements IOggetto

#Region "Prop"
        Private _Capitolo As String
        Private _Canoni As Boolean?
        Private _IDCommittente As Integer?

        Public Property Capitolo() As String
            Get
                Return _Capitolo
            End Get
            Set(ByVal value As String)
                _Capitolo = value
            End Set
        End Property

        Public Property Canoni() As Boolean?
            Get
                Return _Canoni
            End Get
            Set(ByVal value As Boolean?)
                _Canoni = value
            End Set
        End Property

        Public Property IDCommittente() As Integer?
            Get
                Return _IDCommittente
            End Get
            Set(ByVal value As Integer?)
                _IDCommittente = value
            End Set
        End Property
#End Region

#Region "Prop Ereditate"

        Private _DataCancellazione As Date?
        Private _DataCreazione As Date?
        Private _Descrizione As String
        Private _ID As Integer?
        Private _IdUtente As Integer?
        Private _IdUtenteCancellazione As Integer?
        Private _IdUtenteCreazione As Integer?
        Private _Sicurezza As Sicurezza

        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return DataCancellazione.HasValue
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
        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCapitolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Canoni", "Canoni")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Capitolo", "Capitolo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
          
        End Sub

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

        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return _IdUtente
            End Get
            Set(ByVal value As Integer?)
                _IdUtente = value
            End Set
        End Property

        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IdUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IdUtenteCancellazione = value
            End Set
        End Property

        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return _IdUtenteCreazione
            End Get
            Set(ByVal value As Integer?)
                _IdUtenteCreazione = value
            End Set
        End Property

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCapitolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Canoni", "Canoni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Capitolo", "Capitolo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            Return _dr
        End Function

        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return _Sicurezza
            End Get
            Set(ByVal value As Sicurezza)
                _Sicurezza = value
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

    End Class
End Namespace

