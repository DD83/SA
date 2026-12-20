Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class DettaglioInfrazione
        Implements IOggetto, IDinamica ',ICloneable

#Region "Costruttori"
        Public Sub New()
            MyBase.New()

            Infrazione = New Oggetti.Documenti.Infrazione
            Pratica = New Oggetti.Documenti.Pratica
            TipoTariffario = New TipoTariffario
        End Sub
#End Region

#Region "Proprtietà"

        Public Property Infrazione As Oggetti.Documenti.Infrazione
        Public Property Pratica As Oggetti.Documenti.Pratica
        Public Property TipoTariffario As TipoTariffario
        Public Property ImportoSanzione As Decimal?
        Public Property NumeroRichiamo As Integer?
        Public Property DataRichiamo As Date?
        Public Property NotaRichiamo As String
        Public Property DataGiustificazione As Date?
        Public Property NotaGiustificazione As String
        Public Property AccettazioneGiustificazione As Boolean?
        Public Property DataOperazione() As Date?
        Public Property DataScadenza() As Date?
        Public Property IDDatiDocPagamento As Integer?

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

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDettaglioInfrazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Infrazione, _dr, "IDDatiDocInfrazione", "id")
            DataUtility.PutCampoDBInProprieta(Me.Pratica, _dr, "IDDatiDocPratica", "id")
            DataUtility.PutCampoDBInProprieta(Me.TipoTariffario, _dr, "IDTipoTariffario", "id")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoSanzione", "ImportoSanzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRichiamo", "DataRichiamo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NotaRichiamo", "NotaRichiamo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataGiustificazione", "DataGiustificazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NotaGiustificazione", "NotaGiustificazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AccettazioneGiustificazione", "AccettazioneGiustificazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroRichiamo", "NumeroRichiamo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPagamento", "IDDatiDocPagamento")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")

        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDettaglioInfrazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Infrazione, _dr, "IDDatiDocInfrazione", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Pratica, _dr, "IDDatiDocPratica", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoTariffario, _dr, "IDTipoTariffario", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoSanzione", "ImportoSanzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRichiamo", "DataRichiamo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NotaRichiamo", "NotaRichiamo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataGiustificazione", "DataGiustificazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NotaGiustificazione", "NotaGiustificazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AccettazioneGiustificazione", "AccettazioneGiustificazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroRichiamo", "NumeroRichiamo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPagamento", "IDDatiDocPagamento")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

            Return _dr
        End Function

#End Region
        '#Region "Interfaccia ICloneable"
        '        Public Function Clone() As Object Implements System.ICloneable.Clone
        '            Dim t As Type = Me.[GetType]()
        '            Dim newObject As DettaglioInfrazione = DirectCast(Activator.CreateInstance(t), DettaglioInfrazione)
        '            newObject.Infrazione = Me.Infrazione
        '            newObject.Pratica = Me.Pratica
        '            newObject.TipoTariffario = Me.TipoTariffario
        '            newObject.ImportoSanzione = Me.ImportoSanzione
        '            newObject.DataRichiamo = Me.DataRichiamo
        '            newObject.NotaRichiamo = Me.NotaRichiamo
        '            newObject.DataGiustificazione = Me.DataGiustificazione
        '            newObject.NotaGiustificazione = Me.NotaGiustificazione
        '            newObject.AccettazioneGiustificazione = Me.AccettazioneGiustificazione
        '            newObject.DataOperazione = Me.DataOperazione

        '            Return newObject
        '        End Function
        '#End Region
    End Class
End Namespace