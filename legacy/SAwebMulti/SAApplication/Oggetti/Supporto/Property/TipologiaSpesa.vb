Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Property
    <Serializable()> _
    Public Class TipologiaSpesa

        Implements IOggetto

#Region "Prop"
        Private _Codice As String
        Private _TipoSpesa As String
        Private _IDCommittente As Integer?
        Private _IDCapitoloEntrata As Integer?
        Private _IDCapitoloUscita As Integer?
        Private _SpesaFissa As Boolean?
        Private _BMav As Boolean?
        Private _CodiceArretrato As String
        Private _CodiceConguaglio As String
        Private _IDAliquota As Integer?
        Private _CapitoloEntrata As String
        Private _CapitoloUscita As String
        Private _Arretrato As String
        Private _Conguaglio As String
        Private _Aliquota As String


        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal value As String)
                _Codice = value
            End Set
        End Property

        Public Property TipoSpesa() As String
            Get
                Return _TipoSpesa
            End Get
            Set(ByVal value As String)
                _TipoSpesa = value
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

        Public Property IDCapitoloEntrata() As Integer?
            Get
                Return _IDCapitoloEntrata
            End Get
            Set(ByVal value As Integer?)
                _IDCapitoloEntrata = value
            End Set
        End Property

        Public Property CapitoloEntrata() As String
            Get
                Return _CapitoloEntrata
            End Get
            Set(ByVal value As String)
                _CapitoloEntrata = value
            End Set
        End Property

        Public Property IDCapitoloUscita() As Integer?
            Get
                Return _IDCapitoloUscita
            End Get
            Set(ByVal value As Integer?)
                _IDCapitoloUscita = value
            End Set
        End Property

        Public Property CapitoloUscita() As String
            Get
                Return _CapitoloUscita
            End Get
            Set(ByVal value As String)
                _CapitoloUscita = value
            End Set
        End Property

        Public Property SpesaFissa() As Boolean?
            Get
                Return _SpesaFissa
            End Get
            Set(ByVal value As Boolean?)
                _SpesaFissa = value
            End Set
        End Property

        Public Property BMav() As Boolean?
            Get
                Return _BMav
            End Get
            Set(ByVal value As Boolean?)
                _BMav = value
            End Set
        End Property

        Public Property CodiceArretrato() As String
            Get
                Return _CodiceArretrato
            End Get
            Set(ByVal value As String)
                _CodiceArretrato = value
            End Set
        End Property

        Public Property Arretrato() As String
            Get
                Return _Arretrato
            End Get
            Set(ByVal value As String)
                _Arretrato = value
            End Set
        End Property

        Public Property CodiceConguaglio() As String
            Get
                Return _CodiceConguaglio
            End Get
            Set(ByVal value As String)
                _CodiceConguaglio = value
            End Set
        End Property

        Public Property Conguaglio() As String
            Get
                Return _Conguaglio
            End Get
            Set(ByVal value As String)
                _Conguaglio = value
            End Set
        End Property

        Public Property IDAliquota() As Integer?
            Get
                Return _IDAliquota
            End Get
            Set(ByVal value As Integer?)
                _IDAliquota = value
            End Set
        End Property

        Public Property Aliquota() As String
            Get
                Return _Aliquota
            End Get
            Set(ByVal value As String)
                _Aliquota = value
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoSpesa", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoSpesa", "TipoSpesa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCapitoloEntrata", "IDCapitoloEntrata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCapitoloUscita", "IDCapitoloUscita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SpesaFissa", "SpesaFissa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "BMav", "BMav")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceArretrato", "CodiceArretrato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceConguaglio", "CodiceConguaglio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAliquota", "IDAliquota")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CapitoloEntrata", "CapitoloEntrata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CapitoloUscita", "CapitoloUscita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Arretrato", "Arretrato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Conguaglio", "Conguaglio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Aliquota", "Aliquota")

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
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoSpesa", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoSpesa", "TipoSpesa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCapitoloEntrata", "IDCapitoloEntrata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCapitoloUscita", "IDCapitoloUscita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SpesaFissa", "SpesaFissa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BMav", "BMav")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceArretrato", "CodiceArretrato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceConguaglio", "CodiceConguaglio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAliquota", "IDAliquota")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CapitoloEntrata", "CapitoloEntrata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CapitoloUscita", "CapitoloUscita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Arretrato", "Arretrato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Conguaglio", "Conguaglio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Aliquota", "Aliquota")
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