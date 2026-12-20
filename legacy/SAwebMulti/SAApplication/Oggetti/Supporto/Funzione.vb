Imports SAApplication.Eccezioni
Imports System.Text
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Funzione
        Implements IOggetto
        Dim _StrSql As StringBuilder


#Region "Enumeratori"
        Private Enum Azioni
            Inserisci
            Aggiorna
            Elimina
        End Enum
#End Region

#Region "Costruttori"
      
#End Region

#Region "Proprietà"
        Private _IdFunzionePadre As Integer?
        Private _Codice As String
        Private _LinkUrl As String
        Private _Nome As String
        Private _Visibile As Boolean?
        Private _FunzioniFiglie As List(Of Funzione)
        Private _Ordine As Integer?
        Private _Depth As Integer
        Private _Profondita As String

        Public Sub New()
            Me.Sicurezza = New Sicurezza
        End Sub

        Public Property Profondita() As String
            Get
                Return (_Profondita)
            End Get
            Set(ByVal Value As String)
                _Profondita = Value
            End Set
        End Property

        Public Property Depth() As Integer
            Get
                Return (_Depth)
            End Get
            Set(ByVal Value As Integer)
                _Depth = Value
            End Set
        End Property

        Public Property FunzioniFiglie() As List(Of Funzione)
            Get
                Return (Me._FunzioniFiglie)
            End Get
            Set(ByVal Value As List(Of Funzione))
                Me._FunzioniFiglie = Value
            End Set
        End Property

        Public Property Ordine() As Integer?
            Get
                Return (Me._Ordine)
            End Get
            Set(ByVal Value As Integer?)
                Me._Ordine = Value
            End Set
        End Property

        Public Property Visibile() As Boolean?
            Get
                Return (Me._Visibile)
            End Get
            Set(ByVal Value As Boolean?)
                Me._Visibile = Value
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


        Public Property LinkUrl() As String
            Get
                Return (Me._LinkUrl)
            End Get
            Set(ByVal Value As String)
                Me._LinkUrl = Value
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


        Public Property IdFunzionePadre() As Integer?
            Get
                Return (Me._IdFunzionePadre)
            End Get
            Set(ByVal Value As Integer?)
                Me._IdFunzionePadre = Value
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
        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFunzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Profondita", "Profondita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStato", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoFunzione", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneEstesa", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Funzione", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Depth", "Depth")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodFunzione", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LinkUrl", "LinkUrl")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Visibile", "Visibile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Ordine", "Ordine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdFunzionePadre", "IdFunzionePadre")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Visualizza", "Visualizza")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Modifica", "Modifica")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Inserisci", "Inserisci")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Elimina", "Elimina")
        End Sub
       
        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDConCessionario", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFunzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Profondita", "Profondita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStato", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoFunzione", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneEstesa", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Funzione", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Depth", "Depth")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodFunzione", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LinkUrl", "LinkUrl")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Visibile", "Visibile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Ordine", "Ordine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdFunzionePadre", "IdFunzionePadre")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Visualizza", "Visualizza")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Modifica", "Modifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Inserisci", "Inserisci")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Elimina", "Elimina")
            Return _dr
        End Function
#End Region

#Region "Metodi Oggetto"

#End Region

#Region "Metodi Shared"
        
        
#End Region
    End Class
End Namespace
