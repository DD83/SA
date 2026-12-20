Imports System.Configuration
Imports SAApplication.Oggetti.Documenti


Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class MessaInMoraCONSAP
        Implements IOggetto


#Region "Proprietà"

        Public Property Proforma As Documenti.Proforma
        Public Property GiorniSollecito As Integer?
        Public Property DaElaborare As Boolean?
        Public Property OggettoMessaInMora As String
        Public Property TestoMessaInMora As String
        Public Property IDIpotesiRisarcimento As Integer?
        Public Property IDSpedizione As Integer?
        Public Property DataElaborazione As Date?
        Public Property Foto As List(Of Byte())

        Public Property IntestazioneConsap As String
        Public Property IntestazioneConsap2 As String
        Public Property IndirizzoPecCONSAP As String
        Public Property IntestazioneAssicurazione As String
        Public Property IntestazioneAssicurazione2 As String
        Public Property IndirizzoPecAssicurazione As String
        Public Property RicevutaISVAP As Boolean?
        Public Property IDRisorsaAllegata As Integer?


#End Region

#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMessaInMoraConsap", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Proforma.Pratica, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Proforma, _dr, "IDDatiDocProforma", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DaElaborare", "DaElaborare")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GiorniSollecito", "GiorniSollecito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "OggettoMessaInMora", "OggettoMessaInMora")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoMessaInMora", "TestoMessaInMora")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDIpotesiRisarcimento", "IDIpotesiRisarcimento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RicevutaISVAP", "RicevutaISVAP")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDSpedizione", "IDSpedizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataElaborazione", "DataElaborazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRisorsaAllegata", "IDRisorsaAllegata")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtente")



        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me.Proforma.Pratica, _dr, "IDDatiDocPratica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Proforma, _dr, "IDDatiDocProforma", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DaElaborare", "DaElaborare")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GiorniSollecito", "GiorniSollecito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "OggettoMessaInMora", "OggettoMessaInMora")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoMessaInMora", "TestoMessaInMora")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDIpotesiRisarcimento", "IDIpotesiRisarcimento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RicevutaISVAP", "RicevutaISVAP")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDSpedizione", "IDSpedizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataElaborazione", "DataElaborazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRisorsaAllegata", "IDRisorsaAllegata")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")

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
            Me.Foto = New List(Of Byte())
        End Sub

    End Class

End Namespace