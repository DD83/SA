Imports System.Text
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Sezione
        Implements IOggetto


#Region "Proprietà"
        Private _IdDocumeno As Integer?
        Private _Codice As String
        Private _Nome As String
        Private _IDPasso As Integer?        Private _IDAutorizzazioneDocumento As Integer?
        Public Property IDAutorizzazioneDocumento() As Integer?
        	Get
        		Return _IDAutorizzazioneDocumento
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDAutorizzazioneDocumento = Value
        	End Set
        End Property

        Public Property IDPasso() As Integer?
        	Get
        		Return _IDPasso
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDPasso = Value
        	End Set
        End Property


        Public Property IdDocumeno() As Integer?
            Get
                Return (Me._IdDocumeno)
            End Get
            Set(ByVal Value As Integer?)
                Me._IdDocumeno = Value
            End Set
        End Property

        Public Property Nome() As String
            Get
                Return (Me._Nome)
            End Get
            Set(ByVal Value As String)
                Me._Nome = Value
            End Set
        End Property

        Public Property Codice() As String
            Get
                Return (Me._Codice)
            End Get
            Set(ByVal Value As String)
                Me._Codice = Value
            End Set
        End Property

#End Region

#Region "Proprietà Ereditate"
        Private _DataCancellazione As Date?
        Private _DataCreazione As Date?
        Private _Descrizione As String
        Private _ID As Integer?
        Private _Stato As String
        Private _IdStato As Integer?
        Private _IDUtenteCancellazione As Integer?
        Private _Sicurezza As Sicurezza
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
                Return (Me._DataCreazione)
            End Get
            Set(ByVal Value As Date?)
                Me._DataCreazione = Value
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

        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return (Me._Descrizione)
            End Get
            Set(ByVal Value As String)
                Me._Descrizione = Value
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
                Return (Me._IdStato)
            End Get
            Set(ByVal Value As Integer?)
                Me._IdStato = Value
            End Set
        End Property

        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return (Me._IDUtenteCancellazione)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDUtenteCancellazione = Value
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
       
        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDSezioneDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDocumento", "IDDocumeno")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodSezione", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStep", "IDPasso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAutorizzazioneDocumento", "IDAutorizzazioneDocumento")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Visualizza", "Visualizza")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Modifica", "Modifica")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Obbligatorio", "Obbligatorio")

        End Sub
        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDSezioneDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDocumento", "IDDocumeno")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodSezione", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStep", "IDPasso")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Visualizza", "Visualizza")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Modifica", "Modifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Obbligatorio", "Obbligatorio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAutorizzazioneDocumento", "IDAutorizzazioneDocumento")
            Return _dr
        End Function
#End Region

#Region "Metodi Shared"

#End Region

    End Class
End Namespace
