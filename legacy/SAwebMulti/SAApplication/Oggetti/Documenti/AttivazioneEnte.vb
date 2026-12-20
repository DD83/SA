Imports System.Text
Imports SAApplication.Eccezioni
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class AttivazioneEnte
        Inherits Documento

        Public Sub New()
            Me.Persona = New Persona
            Me.TipoFornitore = New TipoGenerico
            Me.DelegheIncasso = New List(Of DelegaIncasso)
            Me.ServiziAggiuntivi = New List(Of ServizioAggiuntivo)
            Me.DocumentazioniAggiuntive = New List(Of DocumentazioneAggiuntiva)
            Me.TipoConvenzione = New TipoGenerico
        End Sub
        Public Sub New(ByVal Tipo As TipoGenerico)
            Me.Persona = New Persona
            Me.TipoFornitore = Tipo
            Me.DelegheIncasso = New List(Of DelegaIncasso)
            Me.ServiziAggiuntivi = New List(Of ServizioAggiuntivo)
            Me.DocumentazioniAggiuntive = New List(Of DocumentazioneAggiuntiva)
            Me.TipoConvenzione = New TipoGenerico
        End Sub

#Region "Ereditati"

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "IDTipoFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoFornitore", "IDTipoFornitore")
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "TipoFornitore", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDUtenteEnte", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadConvenzione", "DataScadConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CreditoDiServizio", "CreditoDiServizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Buche", "Buche")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DM460", "DM460")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataConvenzione", "DataConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DurataConvenzione", "DurataConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FirmatarioConvenzione", "FirmatarioConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RuoloFirmatarioConvenzione", "RuoloFirmatarioConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me.TipoConvenzione, _dr, "IDTipoConvenzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRinnovo", "DataRinnovo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Rinnovo", "Rinnovo")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoFornitore, _dr, "IDTipoFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoFornitore, _dr, "CodiceTipoFornitore", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoFornitore, _dr, "TipoFornitore", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDUtenteEnte", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadConvenzione", "DataScadConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CreditoDiServizio", "CreditoDiServizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Buche", "Buche")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DM460", "DM460")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoIntervento", "IDTipoIntervento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataConvenzione", "DataConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DurataConvenzione", "DurataConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FirmatarioConvenzione", "FirmatarioConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RuoloFirmatarioConvenzione", "RuoloFirmatarioConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoConvenzione, _dr, "IDTipoConvenzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRinnovo", "DataRinnovo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Rinnovo", "Rinnovo")

            Return _dr
        End Function

#End Region

#Region "Property"

        Public Property Rinnovo() As Boolean?
        Public Property DataRinnovo() As Date?
        Public Property IDFornitore() As Integer?
        Public Property DocumentazioniAggiuntive() As List(Of DocumentazioneAggiuntiva)
        Public Property DelegheIncasso() As List(Of DelegaIncasso)
        Public Property ServiziAggiuntivi() As List(Of ServizioAggiuntivo)
        Public Property RuoloFirmatarioConvenzione() As String
        Public Property FirmatarioConvenzione() As String
        Public Property DurataConvenzione() As Integer?
        Public Property DataConvenzione() As Date?
        Public Property TipoConvenzione() As TipoGenerico
        Public Property DM460() As Boolean?
        Public Property Buche() As Boolean?
        Public Property CreditoDiServizio() As Boolean?
        Public Property DataScadConvenzione() As Date?
        Public Property Email() As String
        Public Property Telefono() As String
        Public Property Fax() As String
        Public Property Cellulare() As String

        Public Property Persona() As Persona
        Public Property TipoFornitore() As TipoGenerico
#End Region



#Region "Shared"


#End Region
    End Class
End Namespace