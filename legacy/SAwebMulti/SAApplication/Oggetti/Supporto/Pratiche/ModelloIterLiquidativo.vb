Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Configuration

Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class ModelloIterLiquidativo
        Implements IOggetto


#Region "Proprietà"


        Public Property CodiceModello As String
        Public Property Attività As String
        Public Property OggettoPEC As String
        Public Property TestoPEC As String
        Public Property CodaPEC As String
        Public Property Verbale As Boolean?
        Public Property ChiaviAllegati As String
        Public Property Entrata As Boolean?
        Public Property CodiceModelloCollegato As String
        Public Property ModelliCollegati As List(Of ModelloIterLiquidativo)
        Public Property TestoNotifica As String

#End Region


#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDModelloIterLiquidativo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceModello", "CodiceModello")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Attività", "Attività")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "OggettoPEC", "OggettoPEC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoPEC", "TestoPEC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodaPEC", "CodaPEC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Verbale", "Verbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ChiaviAllegati", "ChiaviAllegati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Entrata", "Entrata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IdUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceModelloCollegato", "CodiceModelloCollegato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoNotifica", "TestoNotifica")


        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDModelloIterLiquidativo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceModello", "CodiceModello")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Attività", "Attività")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "OggettoPEC", "OggettoPEC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoPEC", "TestoPEC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodaPEC", "CodaPEC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Verbale", "Verbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ChiaviAllegati", "ChiaviAllegati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Entrata", "Entrata")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IdUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoNotifica", "TestoNotifica")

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
            ModelliCollegati = New List(Of ModelloIterLiquidativo)
        End Sub
    End Class

End Namespace