Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Property
    <Serializable()> _
    Public Class IndiceIstat
        Implements IOggetto
        Public Sub New()
            Me.TipoIndiceIstat = New TipoGenerico(TipoGenerico.TipiGenerici.TipoIndice)
            Me.Mese = New TipoGenerico(TipoGenerico.TipiGenerici.Mesi)
        End Sub
#Region "Prop"

        Private _NumeroIndice As Decimal?
        Private _TipoIndiceIstat As TipoGenerico
        Private _Mese As TipoGenerico
        Private _PercentualeIstat As Decimal?
        Private _Anno As Integer?

        Public Property PercentualeIstat() As Decimal?
            Get
                Return _PercentualeIstat
            End Get
            Set(ByVal value As Decimal?)
                _PercentualeIstat = value
            End Set
        End Property
        Public Property Mese() As TipoGenerico
            Get
                Return _Mese
            End Get
            Set(ByVal value As TipoGenerico)
                _Mese = value
            End Set
        End Property
        Public Property TipoIndiceIstat() As TipoGenerico
            Get
                Return _TipoIndiceIstat
            End Get
            Set(ByVal value As TipoGenerico)
                _TipoIndiceIstat = value
            End Set
        End Property
        Public Property NumeroIndice() As Decimal?
            Get
                Return _NumeroIndice
            End Get
            Set(ByVal value As Decimal?)
                _NumeroIndice = value
            End Set
        End Property
        Public Property Anno() As Integer?
            Get
                Return _Anno
            End Get
            Set(ByVal value As Integer?)
                _Anno = value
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


            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDIndiceIstat", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoIndiceIstat, _dr, "IDTipoIndice", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoIndiceIstat, _dr, "TipoIndice", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroIndice", "NumeroIndice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PercentualeIstat", "PercentualeIstat")
            DataUtility.PutCampoDBInProprieta(Me.Mese, _dr, "MeseRiferimento", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Mese, _dr, "Nome", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Mese, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AnnoRiferimento", "Anno")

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
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDIndiceIstat", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Mese, _dr, "MeseRiferimento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroIndice", "NumeroIndice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PercentualeIstat", "PercentualeIstat")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoIndiceIstat, _dr, "IDTipoIndice", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AnnoRiferimento", "Anno")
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
