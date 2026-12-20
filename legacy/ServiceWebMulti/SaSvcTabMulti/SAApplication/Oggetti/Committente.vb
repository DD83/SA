Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Elementi
Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti
    <Serializable()> _
    Public Class Committente
        Implements IOggetto, IDinamica

#Region "Proprietà"
        Private _Sigla As String
        Private _CodiceSIA As String
        Private _IDUfficioRegistro As Integer?
        Private _IDDominio As Integer?
        Private _SoggettoIva As Boolean?
        Private _PercentualeProRata As Decimal?
        Private _TettoRataConguaglio As Decimal?
        Private _TettoNumeroRate As Integer?
        Private _EstremiFatturazione As String
        Private _RipartFattureAttive As Boolean?
        Private _Fatt_SoloRicarico As Boolean?
        Private _RegistrazioneContrattiTelematica As Boolean?
        Private _SoloCondominio As Boolean?
        Private _InizioUltimoConsuntivoOneri As Date?
        Private _FineUltimoConsuntivoOneri As Date?
        Private _ConsuntiviDiversiOneriRiscaldamento As Boolean?
        Private _InizioUltimoConsuntivoRiscaldamento As Date?
        Private _FineUltimoConsuntivoRiscaldamento As Date?
        Private _UsaCityPost As Boolean?
        Private _Persona As Persona
        Private _Protocollazione As Boolean?
        Private _LogoCartaIntestata As Risorsa
        Private _LogoCertificazione As Risorsa
        Private _LogoFirma As Risorsa
        Private _InvioFattura As Boolean?
        Private _Budget As Boolean?
        Private _IDUltimaModifica As Integer

        Public Property LogoCartaIntestata() As Risorsa
            Get
                Return _LogoCartaIntestata
            End Get
            Set(ByVal Value As Risorsa)
                _LogoCartaIntestata = Value
            End Set
        End Property
        Public Property LogoCertificazione() As Risorsa
            Get
                Return _LogoCertificazione
            End Get
            Set(ByVal Value As Risorsa)
                _LogoCertificazione = Value
            End Set
        End Property
        Public Property LogoFirma() As Risorsa
            Get
                Return _LogoFirma
            End Get
            Set(ByVal Value As Risorsa)
                _LogoFirma = Value
            End Set
        End Property

        Public Property IDUltimaModifica() As Integer
            Get
                Return _IDUltimaModifica
            End Get
            Set(ByVal value As Integer)
                _IDUltimaModifica = value
            End Set
        End Property

        Public Property Persona() As Persona
            Get
                Return _Persona
            End Get
            Set(ByVal value As Persona)
                _Persona = value
            End Set
        End Property
        Public Property Sigla() As String
            Get
                Return _Sigla
            End Get
            Set(ByVal value As String)
                _Sigla = value
            End Set
        End Property
        Public Property CodiceSIA() As String
            Get
                Return _CodiceSIA
            End Get
            Set(ByVal value As String)
                _CodiceSIA = value
            End Set
        End Property
        Public Property IDUfficioRegistro() As Integer?
            Get
                Return _IDUfficioRegistro
            End Get
            Set(ByVal value As Integer?)
                _IDUfficioRegistro = value
            End Set
        End Property
        Public Property IDDominio() As Integer?
            Get
                Return _IDDominio
            End Get
            Set(ByVal value As Integer?)
                _IDDominio = value
            End Set
        End Property
        Public Property SoggettoIva() As Boolean?
            Get
                Return _SoggettoIva
            End Get
            Set(ByVal value As Boolean?)
                _SoggettoIva = value
            End Set
        End Property
        Public Property InvioFattura() As Boolean?
            Get
                Return _InvioFattura
            End Get
            Set(ByVal value As Boolean?)
                _InvioFattura = value
            End Set
        End Property

        Public Property PercentualeProRata() As Decimal?
            Get
                Return _PercentualeProRata
            End Get
            Set(ByVal value As Decimal?)
                _PercentualeProRata = value
            End Set
        End Property
        Public Property TettoRataConguaglio() As Decimal?
            Get
                Return _TettoRataConguaglio
            End Get
            Set(ByVal value As Decimal?)
                _TettoRataConguaglio = value
            End Set
        End Property
        Public Property TettoNumeroRate() As Integer?
            Get
                Return _TettoNumeroRate
            End Get
            Set(ByVal value As Integer?)
                _TettoNumeroRate = value
            End Set
        End Property
        Public Property EstremiFatturazione() As String
            Get
                Return _EstremiFatturazione
            End Get
            Set(ByVal value As String)
                _EstremiFatturazione = value
            End Set
        End Property
        Public Property RipartFattureAttive() As Boolean?
            Get
                Return _RipartFattureAttive
            End Get
            Set(ByVal value As Boolean?)
                _RipartFattureAttive = value
            End Set
        End Property
        Public Property Fatt_SoloRicarico() As Boolean?
            Get
                Return _Fatt_SoloRicarico
            End Get
            Set(ByVal value As Boolean?)
                _Fatt_SoloRicarico = value
            End Set
        End Property
        Public Property RegistrazioneContrattiTelematica() As Boolean?
            Get
                Return _RegistrazioneContrattiTelematica
            End Get
            Set(ByVal value As Boolean?)
                _RegistrazioneContrattiTelematica = value
            End Set
        End Property
        Public Property SoloCondominio() As Boolean?
            Get
                Return _SoloCondominio
            End Get
            Set(ByVal value As Boolean?)
                _SoloCondominio = value
            End Set
        End Property
        Public Property InizioUltimoConsuntivoOneri() As Date?
            Get
                Return _InizioUltimoConsuntivoOneri
            End Get
            Set(ByVal value As Date?)
                _InizioUltimoConsuntivoOneri = value
            End Set
        End Property
        Public Property FineUltimoConsuntivoOneri() As Date?
            Get
                Return _FineUltimoConsuntivoOneri
            End Get
            Set(ByVal value As Date?)
                _FineUltimoConsuntivoOneri = value
            End Set
        End Property
        Public Property ConsuntiviDiversiOneriRiscaldamento() As Boolean?
            Get
                Return _ConsuntiviDiversiOneriRiscaldamento
            End Get
            Set(ByVal value As Boolean?)
                _ConsuntiviDiversiOneriRiscaldamento = value
            End Set
        End Property
        Public Property InizioUltimoConsuntivoRiscaldamento() As Date?
            Get
                Return _InizioUltimoConsuntivoRiscaldamento
            End Get
            Set(ByVal value As Date?)
                _InizioUltimoConsuntivoRiscaldamento = value
            End Set
        End Property
        Public Property FineUltimoConsuntivoRiscaldamento() As Date?
            Get
                Return _FineUltimoConsuntivoRiscaldamento
            End Get
            Set(ByVal value As Date?)
                _FineUltimoConsuntivoRiscaldamento = value
            End Set
        End Property
        Public Property UsaCityPost() As Boolean?
            Get
                Return _UsaCityPost
            End Get
            Set(ByVal value As Boolean?)
                _UsaCityPost = value
            End Set
        End Property
        Public Property Protocollazione() As Boolean?
            Get
                Return _Protocollazione
            End Get
            Set(ByVal value As Boolean?)
                _Protocollazione = value
            End Set
        End Property

        Public Property Budget() As Boolean?
            Get
                Return _Budget
            End Get
            Set(ByVal value As Boolean?)
                _Budget = value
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

        Public Sub New()
            Me.Persona = New Persona
            Me.LogoCartaIntestata = New Risorsa
            Me.LogoCertificazione = New Risorsa
            Me.LogoFirma = New Risorsa
        End Sub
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

        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Sigla", "Sigla")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceSIA", "CodiceSIA")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUfficioRegistro", "IDUfficioRegistro")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDominio", "IDDominio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SoggettoIva", "SoggettoIva")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PercentualeProRata", "PercentualeProRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TettoRataConguaglio", "TettoRataConguaglio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TettoNumeroRate", "TettoNumeroRate")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EstremiFatturazione", "EstremiFatturazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RipartFattureAttive", "RipartFattureAttive")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fatt_SoloRicarico", "Fatt_SoloRicarico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RegistrazioneContrattiTelematica", "RegistrazioneContrattiTelematica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SoloCondominio", "SoloCondominio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InizioUltimoConsuntivoOneri", "InizioUltimoConsuntivoOneri")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FineUltimoConsuntivoOneri", "FineUltimoConsuntivoOneri")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ConsuntiviDiversiOneriRiscaldamento", "ConsuntiviDiversiOneriRiscaldamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InizioUltimoConsuntivoRiscaldamento", "InizioUltimoConsuntivoRiscaldamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FineUltimoConsuntivoRiscaldamento", "FineUltimoConsuntivoRiscaldamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UsaCityPost", "UsaCityPost")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Protocollazione", "Protocollazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InviaFatture", "InvioFattura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Denominazione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ApplicaBudget", "Budget")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUltimaModifica", "IDUltimaModifica")
        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Sigla", "Sigla")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceSIA", "CodiceSIA")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUfficioRegistro", "IDUfficioRegistro")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDominio", "IDDominio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SoggettoIva", "SoggettoIva")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PercentualeProRata", "PercentualeProRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TettoRataConguaglio", "TettoRataConguaglio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TettoNumeroRate", "TettoNumeroRate")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EstremiFatturazione", "EstremiFatturazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RipartFattureAttive", "RipartFattureAttive")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fatt_SoloRicarico", "Fatt_SoloRicarico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RegistrazioneContrattiTelematica", "RegistrazioneContrattiTelematica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SoloCondominio", "SoloCondominio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InizioUltimoConsuntivoOneri", "InizioUltimoConsuntivoOneri")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FineUltimoConsuntivoOneri", "FineUltimoConsuntivoOneri")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ConsuntiviDiversiOneriRiscaldamento", "ConsuntiviDiversiOneriRiscaldamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InizioUltimoConsuntivoRiscaldamento", "InizioUltimoConsuntivoRiscaldamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FineUltimoConsuntivoRiscaldamento", "FineUltimoConsuntivoRiscaldamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "UsaCityPost", "UsaCityPost")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Protocollazione", "Protocollazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InviaFatture", "InvioFattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "Denominazione", "Denominazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ApplicaBudget", "Budget")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUltimaModifica", "IDUltimaModifica")
            Return _dr
        End Function
#End Region
        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property
    End Class
End Namespace
