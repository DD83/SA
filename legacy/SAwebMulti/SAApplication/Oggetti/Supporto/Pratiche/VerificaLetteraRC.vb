Imports System.Configuration
Imports SAApplication.Oggetti.Documenti


Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class VerificaLetteraRC
        Implements IOggetto


#Region "Proprietà"

        Public Property Proforma As Documenti.Proforma
        Public Property LetteraRC As Risorsa
        Public Property DataVerifica As Date?
        Public Property InvioSollecito As Boolean?

#End Region

#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDVerificaLetteraRC", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Proforma, _dr, "IDDatiDocProforma", "ID")
            DataUtility.PutCampoDBInProprieta(Me.LetteraRC, _dr, "IDRisorsaLetteraRC", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataVerifica", "DataVerifica")


            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDVerificaLetteraRC", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Proforma, _dr, "IDDatiDocProforma", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.LetteraRC, _dr, "IDRisorsaLetteraRC", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataVerifica", "DataVerifica")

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

        Public Sub New()
            Me.Proforma = New Documenti.Proforma
            Me.LetteraRC = New Risorsa
        End Sub

    End Class

End Namespace