Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports System.Text
Imports System.Reflection
Imports System.Collections.Generic
Namespace Oggetti.EntitaWorkFlow
    <Serializable()> _
    Public Class Passo
        Implements IOggetto

#Region "Proprietà"
        Public Sub New()
            _PassiFigli = New Dictionary(Of Integer?, String)
            _PassiPadri = New Dictionary(Of Integer?, String)
            Me.Documento = New ModelloDocumento
        End Sub
        Private _CodiceStep As String
        Private _Nome As String
        Private _IDWorkflow As Integer?
        Private _WorkflowDescrizione As String
        Private _WorkflowCodice As String
        Private _IDDocumento As Integer?
        Private _Documento As ModelloDocumento
        Private _ScegliMezzo As Boolean?
        Private _Revocabile As Boolean?
        Private _TempoMassimo As Integer?
        Private _PassiFigli As Dictionary(Of Integer?, String)
        Private _PassiPadri As Dictionary(Of Integer?, String)
        Private _Visibile As Boolean?
        Private _IDTipoStep As Integer?
        Private _MetodoProcedura As String
        Private _CoordinataX As Decimal?
        Private _CoordinataY As Decimal?
        Private _DocumentoEsistente As Boolean?
        Private _SalvataggioTotale As Boolean

        Public Property SalvataggioTotale() As Boolean
            Get
                Return _SalvataggioTotale
            End Get
            Set(ByVal Value As Boolean)
                _SalvataggioTotale = Value
            End Set
        End Property


        Public Property DocumentoEsistente() As Boolean?
            Get
                Return _DocumentoEsistente
            End Get
            Set(ByVal Value As Boolean?)
                _DocumentoEsistente = Value
            End Set
        End Property

        Public Property CoordinataX() As Decimal?
        	Get
        		Return _CoordinataX
        	End Get
        	Set(ByVal Value As Decimal?)
        		_CoordinataX = Value
        	End Set
        End Property

        Public Property CoordinataY() As Decimal?
        	Get
        		Return _CoordinataY
        	End Get
        	Set(ByVal Value As Decimal?)
        		_CoordinataY = Value
        	End Set
        End Property

        Public Property MetodoProcedura() As String
        	Get
        		Return _MetodoProcedura
        	End Get
        	Set(ByVal Value As String)
        		_MetodoProcedura = Value
        	End Set
        End Property

        Public Property PassiFigli() As Dictionary(Of Integer?, String)
            Get
                Return (Me._PassiFigli)
            End Get
            Set(ByVal value As Dictionary(Of Integer?, String))
                Me._PassiFigli = value
            End Set
        End Property
        Public Property PassiPadri() As Dictionary(Of Integer?, String)
            Get
                Return (Me._PassiPadri)
            End Get
            Set(ByVal value As Dictionary(Of Integer?, String))
                Me._PassiPadri = value
            End Set
        End Property
        Public Overridable ReadOnly Property IdTipoStep() As TipiPasso
            Get
                Return TipiPasso.InizioFine
            End Get
        End Property
        Public ReadOnly Property ContienePadre(ByVal _IDPadre As Integer?) As Boolean?
            Get
                Return _PassiPadri.ContainsKey(_IDPadre)
            End Get
        End Property
        Public ReadOnly Property ContieneFiglio(ByVal _IDFilgio As Integer?) As Boolean?
            Get
                Return _PassiFigli.ContainsKey(_IDFilgio)
            End Get
        End Property
        'espresso in giorni
        Public Property TempoMassimo() As Integer?
            Get
                Return (Me._TempoMassimo)
            End Get
            Set(ByVal Value As Integer?)
                Me._TempoMassimo = Value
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
        Public Property IDWorkflow() As Integer?
            Get
                Return (Me._IDWorkflow)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDWorkflow = Value
            End Set
        End Property
        Public Property WorkflowDescrizione() As String
            Get
                Return (Me._WorkflowDescrizione)
            End Get
            Set(ByVal Value As String)
                Me._WorkflowDescrizione = Value
            End Set
        End Property
        Public Property WorkflowCodice() As String
            Get
                Return (Me._WorkflowCodice)
            End Get
            Set(ByVal Value As String)
                Me._WorkflowCodice = Value
            End Set
        End Property
        Public Property IDDocumento() As Integer?
            Get
                Return (Me._IDDocumento)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDDocumento = Value
            End Set
        End Property
        Public Property Documento() As ModelloDocumento
            Get
                Return (Me._Documento)
            End Get
            Set(ByVal Value As ModelloDocumento)
                Me._Documento = Value
            End Set
        End Property
        Public Property ScegliMezzo() As Boolean?
            Get
                Return (Me._ScegliMezzo)
            End Get
            Set(ByVal Value As Boolean?)
                Me._ScegliMezzo = Value
            End Set
        End Property
        Public Property Revocabile() As Boolean?
            Get
                Return (Me._Revocabile)
            End Get
            Set(ByVal Value As Boolean?)
                Me._Revocabile = Value
            End Set
        End Property
        Public Property CodiceStep() As String
            Get
                Return (Me._CodiceStep)
            End Get
            Set(ByVal Value As String)
                Me._CodiceStep = Value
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
        
    
        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStep", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeStep", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStato", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DocumentoEsistente", "DocumentoEsistente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me.Documento, _dr, "IDDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Documento, _dr, "NomeDocumento", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceStep", "CodiceStep")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneStep", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDWorkflow", "IDWorkflow")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ScegliMezzo", "ScegliMezzo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Revocabile", "Revocabile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TempoMassimo", "TempoMassimo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Visibile", "Visibile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MetodoProcedura", "MetodoProcedura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataX", "CoordinataX")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataY", "CoordinataY")

        End Sub
     
        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStep", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStato", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DocumentoEsistente", "DocumentoEsistente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Documento, _dr, "IDDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceStep", "CodiceStep")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDWorkflow", "IDWorkflow")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ScegliMezzo", "ScegliMezzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Revocabile", "Revocabile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TempoMassimo", "TempoMassimo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Visibile", "Visibile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MetodoProcedura", "MetodoProcedura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataX", "CoordinataX")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataY", "CoordinataY")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoStep", "IDTipoStep")
            Return _dr
        End Function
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
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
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

#Region "Enum"
        Public Enum TipiPasso
            InizioFine = 1
            Azione = 2
            Alternativa = 3
            Operazione = 4
            SottoProcesso = 5
            Conferma = 6
            Opzione = 7
            Procedura = 8
        End Enum
#End Region

#Region "Metodi Shared"
        

#End Region
    End Class
End Namespace
