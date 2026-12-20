Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Property
    <Serializable()> _
Public Class AliquotaIVA
        Implements IOggetto

#Region "Prop"
        Private _Codice As String
        Private _Percentuale As Decimal?
        Private _Detrazione As Decimal?
        Private _Selezionabile As Boolean?
        Private _IDTipoIva As Integer?
        Private _TipoIva As String

        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
            End Set
        End Property

        Public Property Percentuale() As Decimal?
            Get
                Return _Percentuale
            End Get
            Set(ByVal Value As Decimal?)
                _Percentuale = Value
            End Set
        End Property

        Public Property Detrazione() As Decimal?
            Get
                Return _Detrazione
            End Get
            Set(ByVal Value As Decimal?)
                _Detrazione = Value
            End Set
        End Property

        Public Property Selezionabile() As Boolean?
            Get
                Return _Selezionabile
            End Get
            Set(ByVal Value As Boolean?)
                _Selezionabile = Value
            End Set
        End Property


        Public Property IDTipoIva() As Integer?
            Get
                Return _IDTipoIva
            End Get
            Set(ByVal Value As Integer?)
                _IDTipoIva = Value
            End Set
        End Property



        Public Property TipoIva() As String
        	Get
        		Return _TipoIva
        	End Get
        	Set(ByVal Value As String)
        		_TipoIva = Value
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAliquotaIVA", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Percentuale", "Percentuale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Detrazione", "Detrazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Selezionabile", "Selezionabile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoIva", "IDTipoIva")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoIva", "TipoIva")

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
            
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAliquotaIVA", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Percentuale", "Percentuale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Detrazione", "Detrazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Selezionabile", "Selezionabile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoIva", "IDTipoIva")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoIva", "TipoIva")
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