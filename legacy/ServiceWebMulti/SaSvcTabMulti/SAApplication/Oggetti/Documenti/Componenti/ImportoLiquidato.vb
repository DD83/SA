Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class ImportoLiquidato
        Implements IOggetto, IDinamica

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.Veicolo = New Veicolo
        End Sub
#End Region

#Region "Proprtietà"
        Public Property DataOperazione() As Date?
        Public Property IdImportoLiquidato() As Integer
        Public Property IdDatiDocProForma() As Integer?
        Public Property ImportoLiquidato() As Decimal?
        'Public Property Assicurazione() As Assicurazione
        Public Property DataLiquidazione() As Date?
        Public Property NumeroFattura() As String
        Public Property Note() As String
        Public Property IdContoCorrente() As Integer?
        Public Property ImportoPrevisto() As Decimal?
        Public Property Veicolo() As Veicolo
        Public Property IDAzioneIterLiquidativo() As Integer?
        Public Property ImportoConcordato As String
        Public Property IDUtenteInserimentoIC As Integer?
        Public Property UtenteInserimentoIC As String
        Public Property DataInserimentoIC As Date?
        Public Property IDUtenteOperatoreIC As Integer?
        Public Property UtenteOperatoreIC As String
        Public Property DataOperazioneIC As Date?

#End Region

#Region "Proprietà Ereditate"

        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Supporto.Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato

#End Region

#Region "Ereditati"

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdImportoLiquidato", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdDatiDocProForma", "IdDatiDocProForma")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoLiquidato", "ImportoLiquidato")
            'DataUtility.PutCampoDBInProprieta(Me.Assicurazione, _dr, "IdAssicurazione", "id")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataLiquidazione", "DataLiquidazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroFattura", "NumeroFattura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdContoCorrente", "IdContoCorrente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoPrevisto", "ImportoPrevisto")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "IDVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo.Assicurazione, _dr, "IdAssicurazione", "id")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAzioneIterLiquidativo", "IDAzioneIterLiquidativo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoConcordato", "ImportoConcordato")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimentoIC", "IDUtenteInserimentoIC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteInserimentoIC", "UtenteInserimentoIC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimentoIC", "DataInserimentoIC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatoreIC", "IDUtenteOperatoreIC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteOperatoreIC", "UtenteOperatoreIC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazioneIC", "DataOperazioneIC")





        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdDatiDocProForma", "IdDatiDocProForma")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoLiquidato", "ImportoLiquidato")
            '_dr = DataUtility.PutProprietaInCampoDB(Me.Assicurazione, _dr, "IdAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataLiquidazione", "DataLiquidazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroFattura", "NumeroFattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdContoCorrente", "IdContoCorrente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoPrevisto", "ImportoPrevisto")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "IDVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "Targa", "Targa")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo.Assicurazione, _dr, "IdAssicurazione", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAzioneIterLiquidativo", "IDAzioneIterLiquidativo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoConcordato", "ImportoConcordato")


            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimentoIC", "IDUtenteInserimentoIC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimentoIC", "DataInserimentoIC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatoreIC", "IDUtenteOperatoreIC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazioneIC", "DataOperazioneIC")

            Return _dr
        End Function

#End Region

    End Class
End Namespace
