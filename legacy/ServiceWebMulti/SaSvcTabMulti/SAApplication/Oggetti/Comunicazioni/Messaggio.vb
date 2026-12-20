Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica


Namespace Oggetti.Comunicazioni
    <Serializable()> _
    Public Class Messaggio
        Implements IOggetto
        Public Sub New()
            Me.Mittente = New Persona
            Me.Spedizioni = New List(Of Oggetti.Comunicazioni.Spedizione)
            Me.Committente = New Committente
        End Sub

        Public Property TipoOggettoInviante() As TipiOggettiInvianti
        Public Property IDOggettoInviante() As Integer?
        Public Property Committente() As Committente
        Public Property Mittente() As Persona
        Public Property Spedizioni() As List(Of Spedizione)
        Public Property Numero() As String
#Region "Interfaccia IOggetto"


        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato

        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMessaggio", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDOggettoInviante", "IDOggettoInviante")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoOggettoInviante", "TipoOggettoInviante")
            DataUtility.PutCampoDBInProprieta(Me.Mittente, _dr, "IDMittente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me.Committente, _dr, "IDCommittente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Numero", "Numero")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMessaggio", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDOggettoInviante", "IDOggettoInviante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoOggettoInviante", "TipoOggettoInviante")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Mittente, _dr, "IDMittente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Committente, _dr, "IDCommittente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Numero", "Numero")
            Return _dr
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
     

#End Region
        Public Enum TipiOggettiInvianti
            Nastro = 1
            FascicoloAllegati = 2
            Protocollo = 3
            Plugins = 4
            DocumentiFornitori = 5
            SMSMachine = 6
            DistintaPEC = 7
            RichiestaISVAP = 8
            AzioneIterLiquidativo = 9
            MessaInMora = 10
            MessaInMoraConsap = 11
            RichiestaVerbali = 12
            SaMobWeb = 13
            AgendaCommerciali = 14
        End Enum
    End Class
End Namespace