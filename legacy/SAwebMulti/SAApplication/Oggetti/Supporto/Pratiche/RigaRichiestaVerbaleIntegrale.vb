Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti
Imports System.Configuration

Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class RigaRichiestaVerbaleIntegrale
        Implements IOggetto

        Public Sub New()
            Me.Veicolo = New Veicolo
            Me.Pratica = New Pratica
        End Sub
#Region "Proprietà"
        Public Property IDRichiestaVerbaleIntegrale As Integer?
        Public Property Veicolo As Veicolo
        Public Property Pratica As Pratica
#End Region

#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRigaRichiestaInviata", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "IDVeicoloPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRichiestaInviata", "IDRichiestaVerbaleIntegrale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me.Pratica, _dr, "Numero", "Numero")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo.Assicurazione.Persona, _dr, "Assicurazione", "Cognome")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRigaRichiestaInviata", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRichiestaInviata", "IDRichiestaVerbaleIntegrale")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "IDVeicoloPratica", "ID")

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
