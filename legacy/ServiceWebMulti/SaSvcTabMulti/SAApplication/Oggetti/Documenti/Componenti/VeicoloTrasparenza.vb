Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class VeicoloTrasparenza
        Implements IOggetto, IDinamica

        Public Sub New()
            Me.Veicolo = New Veicolo
            Me.ElementiDanneggiati = New List(Of ElementoDanneggiato)

        End Sub

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Supporto.Campo)

        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDVeicoloTrasparenza", "id")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocTrasparenza", "IDDatiDocumento")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "IDVeicolo", "id")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo.Assicurazione, _dr, "IDAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Veicolo, _dr, "VeicoloInSosta", "InParcheggio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroOccupanti", "NumeroOccupanti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroOccupantiVerificato", "NumeroOccupantiVerificati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AirBagEsplosi", "AirBagEsplosi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TrasportoCarroAttrezzi", "TrasportoCarroAttrezzi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroOccupantiRiferiti", "NumeroOccupantiRiferiti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MarcaDigiWrite", "MarcaDigiWrite")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ModelloDigiWrite", "ModelloDigiWrite")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AssicurazioneDigiWrite", "AssicurazioneDigiWrite")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SIC", "SIC")
        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDVeicoloTrasparenza", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocTrasparenza", "IDDatiDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "IDVeicolo", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo, _dr, "VeicoloInSosta", "InParcheggio")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Veicolo.Assicurazione, _dr, "IDAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroOccupanti", "NumeroOccupanti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroOccupantiVerificato", "NumeroOccupantiVerificati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AirBagEsplosi", "AirBagEsplosi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TrasportoCarroAttrezzi", "TrasportoCarroAttrezzi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroOccupantiRiferiti", "NumeroOccupantiRiferiti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SIC", "SIC")

            Return _dr
        End Function

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("Targa", "Targa", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Supporto.Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
#End Region

#Region "Property"

        Public Property IDDatiDocumento As Integer?
        Public Property ElementiDanneggiati As List(Of ElementoDanneggiato)

        Public Property NumeroOccupanti As Integer?
        Public Property NumeroOccupantiVerificati As Boolean?
        Public Property AirBagEsplosi As Boolean?
        Public Property TrasportoCarroAttrezzi As Boolean?
        Public Property NumeroOccupantiRiferiti As Boolean?
        Public Property MarcaDigiWrite As String
        Public Property ModelloDigiWrite As String
        Public Property AssicurazioneDigiWrite As String
        Public Property DataOperazione() As Date?
        Public Property Veicolo() As Veicolo

        Public Property SIC As Boolean?
#End Region

    End Class
End Namespace