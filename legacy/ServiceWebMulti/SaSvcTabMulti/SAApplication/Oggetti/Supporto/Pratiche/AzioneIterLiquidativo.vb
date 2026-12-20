Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti


Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class AzioneIterLiquidativo
        Implements IOggetto


#Region "Proprietà"


        Public Property IDIterLiquidativo As Integer?
        Public Property TipoAzione As TipoGenerico
        Public Property ChiudiScadenza As Boolean?
        Public Property DataScadenza As Date?
        Public Property Attività As String
        Public Property IndirizzoPEC As String
        Public Property OggettoPEC As String
        Public Property TestoPEC As String
        Public Property IDScadenzaCollegata As Integer?

        Public Property UtenteInserimento As String

        Public Property ScadenzaChiusa As Boolean?
        '        Public Property Risorsa As Risorsa
        Public Property Risorse As List(Of Risorsa)
        Public Property Veicolo As Veicolo
        Public Property Modello As ModelloIterLiquidativo
        Public Property NotificaApprovata As Boolean?
        Public Property InIngresso As Boolean?
        Public Property NotificaSav As Boolean?
        Public Property reinoltroCONSAP As Boolean?

        Public Property IndirizzoEmail As String

#End Region


#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAzioneIterLiquidativo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDIterLiquidativo", "IDIterLiquidativo")
            DataUtility.PutCampoDBInProprieta(Me.TipoAzione, _dr, "IDTipoAzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoAzione, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.TipoAzione, _dr, "TipoAzione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ChiudiScadenza", "ChiudiScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Attività", "Attività")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IndirizzoPEC", "IndirizzoPEC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "OggettoPEC", "OggettoPEC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoPEC", "TestoPEC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDScadenzaCollegata", "IDScadenzaCollegata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteInserimento", "UtenteInserimento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteOperatore", "UtenteOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ScadenzaChiusa", "ScadenzaChiusa")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "IDVeicolo", "id")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "IDModelloIterLiquidativo", "id")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "CodiceModello", "CodiceModello")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "CodiceModelloCollegato", "CodiceModelloCollegato")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "Entrata", "Entrata")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "Modello", "Attività")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NotificaApprovata", "NotificaApprovata")

            'DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDRisorsa", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IdUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InIngresso", "InIngresso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IndirizzoEmail", "IndirizzoEmail")


        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAzioneIterLiquidativo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDIterLiquidativo", "IDIterLiquidativo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAzione, _dr, "IDTipoAzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAzione, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAzione, _dr, "TipoAzione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ChiudiScadenza", "ChiudiScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Attività", "Attività")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IndirizzoPEC", "IndirizzoPEC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "OggettoPEC", "OggettoPEC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoPEC", "TestoPEC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDScadenzaCollegata", "IDScadenzaCollegata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ScadenzaChiusa", "ScadenzaChiusa")

            '_dr = DataUtility.PutProprietaInCampoDB(Me.Risorsa, _dr, "IDRisorsa", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "IDVeicolo", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Modello, _dr, "IDModelloIterLiquidativo", "id")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NotificaApprovata", "NotificaApprovata")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IdUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InIngresso", "InIngresso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IndirizzoEmail", "IndirizzoEmail")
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
                Return Now
            End Get
        End Property
#End Region

        Public Sub New()
            TipoAzione = New TipoGenerico(TipoGenerico.TipiGenerici.TipoAzione)
            'Risorsa = New Risorsa
            Risorse = New List(Of Risorsa)
            Veicolo = New Veicolo
            Modello = New ModelloIterLiquidativo
        End Sub
    End Class

End Namespace