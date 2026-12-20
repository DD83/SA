Imports System.Configuration
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Documenti.Componenti


Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class RichiestaISVAP
        Implements IOggetto


#Region "Proprietà"

        Public Property Pratica As Documenti.Pratica
        Public Property DataRichiesta As Date?
        Public Property DataAcquisizione As Date?
        Public Property GiorniSollecito As Integer?
        Public Property Targa As String
        Public Property IndirizzoIncidente As String
        Public Property Comune As String
        Public Property EnteGestore As String
        Public Property Numero As String
        Public Property DataSinistro As String
        Public Property Esclusa As Boolean?
        Public Property Veicolo As Veicolo




#End Region

#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRichiestaISVAP", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Numero", "Numero")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataSinistro", "DataSinistro")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRichiesta", "DataRichiesta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAcquisizione", "DataAcquisizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GiorniSollecito", "GiorniSollecito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IndirizzoIncidente", "IndirizzoIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EnteGestore", "EnteGestore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Esclusa", "Esclusa")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "IDVeicolo", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")

        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRichiesta", "DataRichiesta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAcquisizione", "DataAcquisizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GiorniSollecito", "GiorniSollecito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Esclusa", "Esclusa")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "IDVeicolo", "ID")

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
            Me.Pratica = New Documenti.Pratica
            Me.Veicolo = New Veicolo
        End Sub

    End Class

End Namespace