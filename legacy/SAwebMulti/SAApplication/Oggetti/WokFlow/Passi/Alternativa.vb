Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.EntitaWorkFlow.Passi
    <Serializable()> _
    Public Class Alternativa
        Inherits Passo
#Region "Costruttori"

        Public Sub New()
            MyBase.New()
            Me.Condizioni = New List(Of CondizioneAlternativa)
        End Sub
#End Region
#Region "Proprietà"
        Private _Condizioni As List(Of CondizioneAlternativa)

        Public Property Condizioni() As List(Of CondizioneAlternativa)
            Get
                Return _Condizioni
            End Get
            Set(ByVal Value As List(Of CondizioneAlternativa))
                _Condizioni = Value
            End Set
        End Property

#End Region
        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            Return MyBase.PutOggetto(_dr)
        End Function
        Public Overrides ReadOnly Property IdTipoStep() As Passo.TipiPasso
            Get
                Return TipiPasso.Alternativa
            End Get
        End Property
    End Class

    <Serializable()> _
    Public Class CondizioneAlternativa
        Implements IOggetto

#Region "Enum"
        Public Enum CondizioniCampo
            Uguale = 1
            Maggiore = 2
            Minore = 3
            MaggioreUguale = 4
            MinoreUguale = 5
            Contiene = 6
            Diverso = 7
            Nullo = 8
            NonNullo = 9
            ListaContiene = 10
            ListaNonContiene = 11
        End Enum
        Public Enum OperatoriLogici
            [AND] = 0
            [OR] = 1
        End Enum
#End Region
#Region "Proprieta"



        Private _IDStep As Integer?
        Private _OperatoreLogico As Integer?
        Private _IDStepEseguito As Integer?
        Private _StepEseguito As Boolean?
        Private _IDStepEseguitaDa As Integer?
        Private _IDRuoloStepEseguitaDa As Integer?
        Private _Proprieta As String
        Private _CondizioneCampo As CondizioniCampo
        Private _Valore As String

        Public Property Valore() As String
            Get
                Return _Valore
            End Get
            Set(ByVal Value As String)
                _Valore = Value
            End Set
        End Property

        Public Property CondizioneCampo() As CondizioniCampo
            Get
                Return _CondizioneCampo
            End Get
            Set(ByVal Value As CondizioniCampo)
                _CondizioneCampo = Value
            End Set
        End Property


        Public Property Proprieta() As String
            Get
                Return _Proprieta
            End Get
            Set(ByVal Value As String)
                _Proprieta = Value
            End Set
        End Property

        Public Property IDRuoloStepEseguitaDa() As Integer?
            Get
                Return _IDRuoloStepEseguitaDa
            End Get
            Set(ByVal Value As Integer?)
                _IDRuoloStepEseguitaDa = Value
            End Set
        End Property


        Public Property IDStepEseguitaDa() As Integer?
            Get
                Return _IDStepEseguitaDa
            End Get
            Set(ByVal Value As Integer?)
                _IDStepEseguitaDa = Value
            End Set
        End Property


        Public Property StepEseguito() As Boolean?
            Get
                Return _StepEseguito
            End Get
            Set(ByVal Value As Boolean?)
                _StepEseguito = Value
            End Set
        End Property

        Public Property IDStepEseguito() As Integer?
            Get
                Return _IDStepEseguito
            End Get
            Set(ByVal Value As Integer?)
                _IDStepEseguito = Value
            End Set
        End Property

        Public Property OperatoreLogico() As OperatoriLogici
            Get
                Return _OperatoreLogico
            End Get
            Set(ByVal Value As OperatoriLogici)
                _OperatoreLogico = Value
            End Set
        End Property


        Public Property IDStep() As Integer?
            Get
                Return _IDStep
            End Get
            Set(ByVal Value As Integer?)
                _IDStep = Value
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCondizioniAlternativa", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStep", "IDStep")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Condizioni", "OperatoreLogico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Eseguito", "StepEseguito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStepEseguito", "IDStepEseguito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStepEseguitoDaChi", "IDStepEseguitaDa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStep_Ruolo", "IDRuoloStepEseguitaDa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Proprietà", "Proprieta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CondizioneCampo", "CondizioneCampo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Valore", "Valore")

        End Sub
        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCondizioniAlternativa", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStep", "IDStep")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Condizioni", "OperatoreLogico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Eseguito", "StepEseguito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStepEseguito", "IDStepEseguito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStepEseguitoDaChi", "IDStepEseguitaDa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStep_Ruolo", "IDRuoloStepEseguitaDa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Proprietà", "Proprieta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CondizioneCampo", "CondizioneCampo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Valore", "Valore")


            Return _dr
        End Function
#End Region
    End Class
End Namespace
