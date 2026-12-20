Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Rifiuto
        Implements IOggetto, IDinamica
        Public Sub New()
            Me.TipoRifiuto = New TipoRifiuto
            Me.Fornitore = New Fornitore
        End Sub
#Region "Proprietà"
        Public Property TipoRifiuto() As TipoRifiuto
        Public Property IDPratica() As Integer?

        Public Property KgCaricati() As Decimal?
        Public Property KgScaricati() As Decimal?
        Public Property KgResiduo() As Decimal?
        Public Property Fornitore() As Fornitore
        Public Property IDCollegamentoPraticaFornitore As Integer?
#End Region


#Region "Proprietà Ereditate"

        Private _DataCreazione As Date?
        Private _Descrizione As String
        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _IdUtenteCreazione As Integer?
        Private _IDUtente As Integer?
        Private _DataCancellazione As Date?
        Private _IdUtenteCancellazione As Integer?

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
                Return Nothing
            End Get
            Set(ByVal value As String)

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

            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return Me._IDUtente
            End Get
            Set(ByVal value As Integer?)
                Me._IDUtente = value
            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return Me._IdUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                Me._IdUtenteCancellazione = value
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
        Public Property Sicurezza() As Supporto.Sicurezza Implements IOggetto.Sicurezza
            Get
                Return Nothing
            End Get
            Set(ByVal value As Supporto.Sicurezza)

            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return _Stato
            End Get
            Set(ByVal value As String)
                Me._Stato = value
            End Set
        End Property


#End Region

#Region "Ereditati"

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdCaricoRifiuto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "KgCaricoRifiuto", "KgCaricati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "KgScaricoRifiuto", "KgScaricati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "KgResiduo", "KgResiduo")
            DataUtility.PutCampoDBInProprieta(Me.TipoRifiuto, _dr, "IDTipoRifiuto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdCaricoRifiuto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "KgCaricoRifiuto", "KgCaricati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "KgScaricoRifiuto", "KgScaricati")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoRifiuto, _dr, "IDTipoRifiuto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

            Return _dr
        End Function

#End Region
    End Class
End Namespace
