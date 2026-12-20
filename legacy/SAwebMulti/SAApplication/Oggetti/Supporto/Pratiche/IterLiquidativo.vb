Imports System.Configuration
Imports SAApplication.Oggetti.Documenti


Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class IterLiquidativo
        Implements IOggetto


#Region "Proprietà"

        Public Property Pratica As Documenti.Pratica
        Public Property Proforma As Documenti.Proforma
        Public Property Azioni As List(Of AzioneIterLiquidativo)

#End Region

#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDIterLiquidativo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Proforma, _dr, "IDDatiDocProforma", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IdUtente")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Proforma, _dr, "IDDatiDocProforma", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

            Return _dr
        End Function

        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Stato() As String Implements IOggetto.Stato
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public ReadOnly Property DataOperazione() As Date?
            Get
                Return Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            End Get
        End Property
#End Region

        Public Sub New()
            Me.Pratica = New Documenti.Pratica
            Me.Proforma = New Documenti.Proforma
            Me.Azioni = New List(Of AzioneIterLiquidativo)
        End Sub

        Public Enum CausaleSoft
            DispostoPagamento = 1
            MancataCopertura = 2
            DispostoPagamentoParziale = 3
            Reiezione = 4
            PendenzaIstruttoria = 5
        End Enum
    End Class

End Namespace