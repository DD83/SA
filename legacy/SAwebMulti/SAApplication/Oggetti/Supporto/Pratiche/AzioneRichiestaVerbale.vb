Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Configuration

Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class AzioneRichiestaVerbale
        Implements IOggetto


#Region "Proprietà"


        Public Property IDDatiDocPratica As Integer?
        Public Property TipoAzione As TipoGenerico
        Public Property ChiudiScadenza As Boolean?
        Public Property DataScadenza As Date?
        Public Property Attività As String
        Public Property IDCausaleRichiestaVerbale As Integer?
        Public Property IDScadenzaCollegata As Integer?
        Public Property UtenteInserimento As String
        Public Property ScadenzaChiusa As Boolean?
        Public Property Risorse As List(Of Risorsa)
        Public Property NotificaApprovata As Boolean?
        Public Property InIngresso As Boolean?
        Public Property IDNuovoCorpo As Integer?

#End Region


#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAzioneRichiestaVerbale", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDDatiDocPratica")
            DataUtility.PutCampoDBInProprieta(Me.TipoAzione, _dr, "IDTipoAzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoAzione, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.TipoAzione, _dr, "TipoAzione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ChiudiScadenza", "ChiudiScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Attività", "Attività")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCausaleRichiestaVerbale", "IDCausaleRichiestaVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDScadenzaCollegata", "IDScadenzaCollegata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteInserimento", "UtenteInserimento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteOperatore", "UtenteOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ScadenzaChiusa", "ScadenzaChiusa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NotificaApprovata", "NotificaApprovata")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IdUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InIngresso", "InIngresso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDNuovoCorpo", "IDNuovoCorpo")




        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAzioneRichiestaVerbale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDDatiDocPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAzione, _dr, "IDTipoAzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAzione, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAzione, _dr, "TipoAzione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ChiudiScadenza", "ChiudiScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Attività", "Attività")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCausaleRichiestaVerbale", "IDCausaleRichiestaVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDScadenzaCollegata", "IDScadenzaCollegata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ScadenzaChiusa", "ScadenzaChiusa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NotificaApprovata", "NotificaApprovata")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IdUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InIngresso", "InIngresso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDNuovoCorpo", "IDNuovoCorpo")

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
            TipoAzione = New TipoGenerico(TipoGenerico.TipiGenerici.TipoAzione)
            Risorse = New List(Of Risorsa)
        End Sub

    End Class

End Namespace