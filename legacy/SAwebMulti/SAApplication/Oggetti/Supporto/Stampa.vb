Namespace Oggetti.Supporto
    <Serializable()> _
Public Class Stampa
        Implements IOggetto
        Public Sub New()
            Me.Risorsa = New Risorsa
            Me.Sicurezza = New Sicurezza
        End Sub
#Region "Proprietà"
        Private _Risorsa As Risorsa
        Private _IDDocumento As Integer?
        Private _IDPasso As Integer?
        Private _FileStampa As String

        Public Property FileStampa() As String
        	Get
        		Return _FileStampa
        	End Get
        	Set(ByVal Value As String)
        		_FileStampa = Value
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

        Public Property IDDocumento() As Integer?
        	Get
        		Return _IDDocumento
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDDocumento = Value
        	End Set
        End Property

        Public Property Risorsa() As Risorsa
            Get
                Return _Risorsa
            End Get
            Set(ByVal Value As Risorsa)
                _Risorsa = Value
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
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return (Me._Sicurezza)
            End Get
            Set(ByVal Value As Sicurezza)
                Me._Sicurezza = Value
            End Set
        End Property

        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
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
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return _Stato
            End Get
            Set(ByVal value As String)
                _Stato = value
            End Set
        End Property


        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStampa", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stampa", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FileStampa", "FileStampa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDocumento", "IDDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStep", "IDPasso")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDRisorsaImmagine", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDCommittente", "Chiave1")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDDatiDocumento", "Chiave2")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDStampa", "Chiave3")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "Chiave4", "Chiave4")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "Stampa", "NomeFile")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "GenerazioneAutomatica", "GenerazioneAutomatica")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "GenerazioneManuale", "GenerazioneManuale")
            DataUtility.PutCampoDBInProprieta(Me.Sicurezza, _dr, "Visualizza", "Visualizza")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStampa", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stampa", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FileStampa", "FileStampa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDocumento", "IDDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStep", "IDPasso")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "GenerazioneAutomatica", "GenerazioneAutomatica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "GenerazioneManuale", "GenerazioneManuale")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Visualizza", "Visualizza")
          
            Return _dr
        End Function

#End Region
    End Class
End Namespace
