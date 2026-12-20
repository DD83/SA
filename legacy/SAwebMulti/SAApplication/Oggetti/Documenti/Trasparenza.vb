Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class Trasparenza
        Inherits Documento

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.IndirizzoIncidente = New Indirizzo
            Me.Veicoli = New List(Of VeicoloTrasparenza)
            Me.Operatore = New InterventoPratica
            Me.Chiamante = New Chiamante
            Me.Tratta = New Zona
            Me.GravitaIncidente = New TipoGenerico(TipoGenerico.TipiGenerici.GravitaIncidente)
            Me.Meteo = New TipoGenerico(TipoGenerico.TipiGenerici.Meteo)
            Me.FondoStradale = New TipoGenerico(TipoGenerico.TipiGenerici.FondoStradale)
        End Sub
#End Region
#Region "Proprietà"
        Private _Veicoli As List(Of VeicoloTrasparenza)
        Public Property IndirizzoIncidente As Indirizzo
        Public Property Operatore As InterventoPratica
        Public Property DataIncidente As DateTime?
        Public Property Richiedente As String
        Public Property Chiamante As Chiamante
        Public Property PertinenzeDanneggiate As Boolean?
        Public Property DescrizionePertinenzeDanneggiate As String
        Public Property Tratta As Zona
        Public Property IDProvinciaOperatore As Integer?
        Public Property ProvinciaOperatore As String
        Public Property Latitudine As Double?
        Public Property Longitudine As Double?
        Public Property LatitudineArrivoOperatore As Double?
        Public Property LongitudineArrivoOperatore As Double?
        Public Property PresenzaFeriti As Boolean?
        Public Property NumeroFeriti As Integer?
        Public Property PresenzaTestimoni As Boolean?
        Public Property NumeroTestimoni As Integer?
        Public Property NumeroTestimoniVerificato As Boolean?
        Public Property NumeroTestimoniRiferiti As Boolean?
        Public Property IDTracciaAttiva As Integer?
        Public Property PresenzaPedoni As Boolean?
        Public Property NumeroPedoni As Integer?
        Public Property DataChiusura As DateTime?
        Public Property UtenteInserimento() As String
        Public Property UtenteOperazione() As String
        Public Property UtenteChiusura() As String
        Public Property IDUtenteChiusura() As Integer?
        Public Property DataImportazioneDigiWrite() As Date?
        Public Property CAI As Boolean?
        Public Property PRA As Boolean?
        Public Property Meteo As TipoGenerico
        Public Property FondoStradale As TipoGenerico
        Public Property NumeroMorti As Integer?
        Public Property NoFotoCorpo As Boolean?
        Public Property NoFotoCittadino As Boolean?
        Public Property Morti As Boolean?
        Public Property GravitaIncidente As TipoGenerico
        Public Property CompilatoreModulo As String
        Public Property CorpoInLoco As String
        Public Property DataPresaInCarico As Date?
        Public Property NoteNotifica As String
        Public Property TipoSMSAPP As Integer?
        Public Property NoteGestore As String

        Public Property Veicoli() As List(Of VeicoloTrasparenza)
            Get
                Return _Veicoli
            End Get
            Set(ByVal Value As List(Of VeicoloTrasparenza))
                _Veicoli = Value
            End Set
        End Property

        Public ReadOnly Property QtaVeicoli() As Integer?
            Get
                Return Me.Veicoli.Count
            End Get
        End Property

        Public ReadOnly Property QtaAllegati() As Integer?
            Get
                Return Me.Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.Chiave = "Allegati Trasparenza").Count
            End Get
        End Property

        Public ReadOnly Property VeicoliHtml() As String
            Get
                Dim _String As String = ""
                For Each _Ve As VeicoloTrasparenza In Me.Veicoli
                    _String &= "," & _Ve.Veicolo.Targa & If(String.IsNullOrEmpty(_Ve.Veicolo.Assicurazione.Persona.Denominazione), "", " - " & _Ve.Veicolo.Assicurazione.Persona.Denominazione)
                Next
                _String = _String.TrimStart(",")
                Return _String
            End Get
        End Property

#End Region
#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Return Nothing
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperazione", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteOperazione", "UtenteOperazione")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IdComune", "IdComune")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IdRegione", "IdRegione")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Regione", "Regione")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IdProvincia", "IdProvincia")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Provincia", "Provincia")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IDStrada", "IDStrada")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "NumeroStrada", "NumeroStrada")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "DirezioneTratta", "Direzione")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IDTipoStrada", "IDTipoStrada")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "CodiceTipoStrada", "CodiceTipoStrada")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IdCircoscrizione", "IdCircoscrizione")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Circoscrizione", "Circoscrizione")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IdTratta", "IdTratta")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "IndirizzoIncidente", "Indirizzo")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Chilometro", "KM")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Latitudine", "Latitudine")
            DataUtility.PutCampoDBInProprieta(Me.Tratta, _dr, "Longitudine", "Longitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDProvinciaOperatore", "IDProvinciaOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ProvinciaOperatore", "ProvinciaOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataSinistro", "DataIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IDUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteInserimento", "UtenteInserimento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataChiusura", "DataChiusura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteChiusura", "IDUtenteChiusura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteChiusura", "UtenteChiusura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Richiedente", "Richiedente")
            DataUtility.PutCampoDBInProprieta(Me.Chiamante, _dr, "IDChiamante", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PertDanneggiate", "PertinenzeDanneggiate")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroTestimoni", "NumeroTestimoni")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PresenzaTestimoni", "PresenzaTestimoni")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroTestimoniVerificato", "NumeroTestimoniVerificato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroTestimoniRiferiti", "NumeroTestimoniRiferiti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroFeriti", "NumeroFeriti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PresenzaFeriti", "PresenzaFeriti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTracciaAttiva", "IDTracciaAttiva")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroPedoni", "NumeroPedoni")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PresenzaPedoni", "PresenzaPedoni")
            DataUtility.PutCampoDBInProprieta(Me.FondoStradale, _dr, "FondoStradale", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.FondoStradale, _dr, "IDFondoStradale", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Meteo, _dr, "Meteo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Meteo, _dr, "IDMeteo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroMorti", "NumeroMorti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Morti", "Morti")
            DataUtility.PutCampoDBInProprieta(Me.GravitaIncidente, _dr, "IDGravitaIncidente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.GravitaIncidente, _dr, "GravitaIncidente", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataImportazioneDigiWrite", "DataImportazioneDigiWrite")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CAI", "CAI")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PRA", "PRA")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoFotoCorpo", "NoFotoCorpo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoFotoCittadino", "NoFotoCittadino")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompilatoreModulo", "CompilatoreModulo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CorpoInLoco", "CorpoInLoco")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LatitudineArrivoOperatore", "LatitudineArrivoOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LongitudineArrivoOperatore", "LongitudineArrivoOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Latitudine", "Latitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Longitudine", "Longitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPresaInCarico", "DataPresaInCarico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteNotifica", "NoteNotifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoSMSAPP", "TipoSMSAPP")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteGestore", "NoteGestore")

        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperazione", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me.IndirizzoIncidente, _dr, "IDIndirizzoIncidente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataSinistro", "DataIncidente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataChiusura", "DataChiusura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Richiedente", "Richiedente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PertDanneggiate", "PertinenzeDanneggiate")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IdComune", "IdComune")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IdProvincia", "IdProvincia")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IDStrada", "IDStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IDTipoStrada", "IDTipoStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IdCircoscrizione", "IdCircoscrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IdTratta", "IdTratta")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "IndirizzoIncidente", "Indirizzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Tratta, _dr, "Chilometro", "KM")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDProvinciaOperatore", "IDProvinciaOperatore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroTestimoni", "NumeroTestimoni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PresenzaTestimoni", "PresenzaTestimoni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroTestimoniVerificato", "NumeroTestimoniVerificato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroTestimoniRiferiti", "NumeroTestimoniRiferiti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroFeriti", "NumeroFeriti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PresenzaFeriti", "PresenzaFeriti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroPedoni", "NumeroPedoni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PresenzaPedoni", "PresenzaPedoni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IDUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteChiusura", "IDUtenteChiusura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Meteo_Nebbia", "Meteo_Nebbia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Meteo_Pioggia", "Meteo_Pioggia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Meteo_Neve", "Meteo_Neve")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Meteo_Grandine", "Meteo_Grandine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fondo_Bagnato", "Fondo_Bagnato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fondo_Innevato", "Fondo_Innevato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fondo_Ghiacciato", "Fondo_Ghiacciato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroMorti", "NumeroMorti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Morti", "Morti")
            _dr = DataUtility.PutProprietaInCampoDB(Me.GravitaIncidente, _dr, "IDGravitaIncidente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Meteo, _dr, "IDMeteo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.FondoStradale, _dr, "IDFondoStradale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataImportazioneDigiWrite", "DataImportazioneDigiWrite")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CAI", "CAI")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PRA", "PRA")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoFotoCorpo", "NoFotoCorpo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoFotoCittadino", "NoFotoCittadino")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompilatoreModulo", "CompilatoreModulo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CorpoInLoco", "CorpoInLoco")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LatitudineArrivoOperatore", "LatitudineArrivoOperatore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LongitudineArrivoOperatore", "LongitudineArrivoOperatore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataPresaInCarico", "DataPresaInCarico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteNotifica", "NoteNotifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoSMSAPP", "TipoSMSAPP")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteGestore", "NoteGestore")

            Return _dr
        End Function
#End Region

    End Class
End Namespace
