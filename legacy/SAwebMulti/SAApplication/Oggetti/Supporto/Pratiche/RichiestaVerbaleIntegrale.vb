Imports System.Configuration
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class RichiestaVerbaleIntegrale
        Implements IOggetto

        Public Sub New()
            Me.Ente = New Fornitore
            Me.ListaRighe = New List(Of RigaRichiestaVerbaleIntegrale)
            Me.Risorsa = New Risorsa
        End Sub

#Region "Proprietà"
        Public Property Ente As Fornitore
        Public Property Sollecito As Boolean?
        Public Property Penale As Boolean?
        Public Property Risorsa As Risorsa
        Public Property StatoInvio As String
        Public Property ListaRighe As List(Of RigaRichiestaVerbaleIntegrale)
        Public Property Automatico As Boolean?
#End Region



#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRichietaInviata", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Ente, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Ente.Persona, _dr, "Ente", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDRisorsa", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Sollecito", "Sollecito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Penale", "Penale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Automatico", "Automatico")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRichietaInviata", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Ente, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Ente.Persona, _dr, "Ente", "Cognome")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Risorsa, _dr, "IDRisorsa", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Sollecito", "Sollecito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Penale", "Penale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Automatico", "Automatico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")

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
    End Class
End Namespace
