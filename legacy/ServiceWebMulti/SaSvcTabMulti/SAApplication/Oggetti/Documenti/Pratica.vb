Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class Pratica
        Inherits Documento

        Private ci As New Globalization.CultureInfo("en-US")
#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.Zona = New Zona
            Me.FornitoriIntervenuti = New List(Of Fornitore)
            Me.EnteConvenzionato = New Fornitore
            Me.Chiamante = New Chiamante
            Me.Meteo = New TipoGenerico(TipoGenerico.TipiGenerici.Meteo)
            Me.FondoStradale = New TipoGenerico(TipoGenerico.TipiGenerici.FondoStradale)
            Me.TipoAnnullamento = New TipoGenerico(TipoGenerico.TipiGenerici.TipoAnnullamento)
        End Sub
#End Region

#Region "Proprietà"


        Public Property DataAcquisizioneFoto As Date?
        Public Property VeicoliNonPresentiNote As String
        Private _CLO As List(Of InterventoPratica)
        Private _Veicoli As List(Of Veicolo)
        Private _Tariffari As List(Of Tariffario)
        Private _FornitoriEsterni As List(Of InterventoPratica)
        Private _Fornitori As List(Of Fornitore)

        Public Property IndirizzoIncidente() As String
        Public Property DescrizioneIncidente() As String
        Public Property Note() As String
        Public Property NoteGestore() As String
        Public Property DataRichiestaVerbaleIntegrale() As Date?
        Public Property DataAcquisizioneVerbaleIntegrale() As Date?
        Public Property ScadenzaRichiestaVerbale As Integer?
        Public Property Penale As Boolean?
        Public Property VerbaleIntegraleLetto As Boolean?
        Public Property DataRichiestaVerbale() As Date?
        Public Property DataAcquisizioneVerbale() As Date?
        Public Property ModuloFirmatoSulPosto() As Boolean?
        Public Property FaxRichiestaVerbaleInviato() As Boolean?
        Public Property IDUtenteChiusura() As Integer?
        Public Property DataChiusura() As Date?
        Public Property Longitudine() As Double?
        Public Property Latitudine() As Double?
        Public ReadOnly Property LatLng As String
            Get
                If Latitudine.HasValue AndAlso Longitudine.HasValue Then
                    Return String.Format("{0},{1}", Latitudine.Value.ToString(ci), Longitudine.Value.ToString(ci))
                Else
                    Return String.Empty
                End If

            End Get
        End Property
        Public Property CostoFornitoriEsterni() As Decimal?
        Public Property LiquidatiProforma() As Decimal?
        Public Property ImportoProforma() As Decimal?
        Public Property IDProforma() As Integer?
        Public Property UtenteInserimento() As String
        Public Property UtenteOperatore() As String
        Public Property UtenteChiusura() As String
        Public Property TipoTariffarioTipoIncidente() As String
        Public Property IDTipoTariffarioTipoIncidente() As Integer?
        Public Property IdTipoCausaSversamento As Integer
        Public Property Costo() As Decimal?
        Public Property Zona() As Zona
        Public Property IDCasualitaIncidente As Integer?
        Public Property ExSIC As Boolean?
        Public Property EnteConvenzionato As Fornitore
        Public Property EscludiRichiestaVerbale As Boolean?

        Public Property Chiazza As Decimal?
        Public Property Striscia As Decimal?
        Public Property Detriti As Decimal?
        Public Property VerbaleSospeso As Boolean?
        Public Property Chiamante As Chiamante

        Public Property InterventoComplesso As Boolean?
        Public Property DataRichiestaAttestazioneServizio As Date?
        Public Property DataRicezioneAttestazioneServizio As Date?
        Public Property IDStatoAmministrativo As Integer?
        Public Property StatoAmministrativo As String
        Public Property IDDettaglioStatoAmministrativo As Integer?
        Public Property NotaChiamante As String

        Public Property UtenteIncaricato As String
        Public Property DataPresaInCarico As Date?
        Public Property MotivoSospensione As String
        Public Property Meteo As TipoGenerico
        Public Property FondoStradale As TipoGenerico
        Public Property FotoNonPermesse As Boolean?
        Public Property TestoComuneCorpoInLoco As String
        Public Property TestoCorpoInLoco As String
        Public Property TestoComuneCorpoVerbale As String
        Public Property TestoCorpoVerbale As String

        Public Property VeicoliNonPresentiFFOO As Boolean?
        Public Property VeicoliIgnoti As Boolean?

        Public Property BloccaPagamenti As Boolean?
        Public Property NascondiModuloAllaCompagnia As Boolean?
        Public Property SinistroNonRilevato As Boolean?
        Public Property TipoAnnullamento As TipoGenerico
        Public Property Fornitori() As List(Of Fornitore)
            Get
                If _Fornitori Is Nothing Then _Fornitori = New List(Of Fornitore)
                Return _Fornitori
            End Get
            Set(ByVal Value As List(Of Fornitore))
                _Fornitori = Value
            End Set
        End Property
        Public Property FornitoriIntervenuti() As List(Of Fornitore)
        Public Property FornitoriEsterni() As List(Of InterventoPratica)
            Get
                If _FornitoriEsterni Is Nothing Then _FornitoriEsterni = New List(Of InterventoPratica)
                Return _FornitoriEsterni
            End Get
            Set(ByVal Value As List(Of InterventoPratica))
                _FornitoriEsterni = Value
            End Set
        End Property
        Public Property Tariffari() As List(Of Tariffario)
            Get
                If _Tariffari Is Nothing Then _Tariffari = New List(Of Tariffario)
                Return _Tariffari
            End Get
            Set(ByVal Value As List(Of Tariffario))
                _Tariffari = Value
            End Set
        End Property
        Public Property Veicoli() As List(Of Veicolo)
            Get
                If _Veicoli Is Nothing Then _Veicoli = New List(Of Veicolo)
                Return _Veicoli
            End Get
            Set(ByVal Value As List(Of Veicolo))
                _Veicoli = Value
            End Set
        End Property
        Public Property CLO() As List(Of InterventoPratica)
            Get
                If _CLO Is Nothing Then _CLO = New List(Of InterventoPratica)
                Return _CLO
            End Get
            Set(ByVal Value As List(Of InterventoPratica))
                _CLO = Value
            End Set
        End Property

        Public ReadOnly Property Ente() As Fornitore
            Get
                Dim _Fornitore As New Fornitore
                If Me.Fornitori.Count > 0 Then
                    Dim _index As Integer = Me.Fornitori.FindIndex(Function(_Forn) _Forn.TipoFornitore.Codice = "Enti")
                    If _index > -1 Then _Fornitore = Me.Fornitori(_index)
                End If
                Return _Fornitore
            End Get
        End Property
        Public ReadOnly Property Verbalizzante() As Fornitore
            Get
                Dim _Fornitore As New Fornitore
                If Me.Fornitori.Count > 0 Then
                    Dim _index As Integer = Me.FornitoriIntervenuti.FindIndex(Function(_Forn) _Forn.TipoIntervento = "Verb")
                    If _index > -1 Then _Fornitore = Me.FornitoriIntervenuti(_index)
                End If
                Return _Fornitore
            End Get
        End Property
        'Public ReadOnly Property Chiamante() As Fornitore
        '    Get
        '        Dim _Fornitore As New Fornitore
        '        If Me.Fornitori.Count > 0 Then
        '            Dim _index As Integer = Me.FornitoriIntervenuti.FindIndex(Function(_Forn) _Forn.TipoIntervento = "Chia")
        '            If _index > -1 Then _Fornitore = Me.FornitoriIntervenuti(_index)
        '        End If
        '        Return _Fornitore
        '    End Get
        'End Property
        Dim _QtaVeicoli As Integer?
        Public Property QtaVeicoli() As Integer?
            Get
                Return If(_QtaVeicoli, Me.Veicoli.Count)
            End Get
            Set(value As Integer?)
                _QtaVeicoli = value
            End Set
        End Property
        Public ReadOnly Property QtaCLO() As Integer?
            Get
                Return Me.CLO.Count
            End Get
        End Property
        Public Property CodiceGeneratore As String


#End Region

#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = New List(Of Campo)
                'Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeLabel", Nothing, True, False))
                'Me._ListaTipologiaCampi.Add(New Campo("Nome", "Nome", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                'Me._ListaTipologiaCampi.Add(New Campo("Importo", "Importo", "Valuta", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "SAControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Inserimento", "DataCreazione", "Data", "SAControl.AjaxComponenti.GeAjaxDateBetween", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Chiusura", "DataChiusura", "Data", "SAControl.AjaxComponenti.GeAjaxDateBetween", Nothing, True, True))
                'Me._ListaTipologiaCampi.Add(New Campo("Fornitore", "Fornitore.Persona.Denominazione", "Nessuno", "SAControl.AjaxControlli.GeAjaxTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VeicoliNonPresentiNote", "VeicoliNonPresentiNote")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDComune", "IDComune")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "Provincia", "Provincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataChiusura", "DataChiusura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataSinistro", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroPratica", "Numero")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDCircoscrizione", "IDCircoscrizione")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "Circoscrizione", "Circoscrizione")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDTipoStrada", "IDTipoStrada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IndirizzoIncidente", "IndirizzoIncidente")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDTratta", "IDTratta")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "Chilometro", "Chilometro")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDStrada", "IDStrada")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "NomeStrada", "NomeStrada")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "NumeroStrada", "NumeroStrada")
            DataUtility.PutCampoDBInProprieta(Me.EnteConvenzionato, _dr, "IDEnteConvenzionato", "ID")
            DataUtility.PutCampoDBInProprieta(Me.EnteConvenzionato.Persona, _dr, "EnteConvenzionato", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocProforma", "IDProforma")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneIncidente", "DescrizioneIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteGestore", "NoteGestore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NotaChiamante", "NotaChiamante")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRichiestaVerbale", "DataRichiestaVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAcquisizioneVerbale", "DataAcquisizioneVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ScadenzaRichiestaVerbale", "ScadenzaRichiestaVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Penale", "Penale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRichiestaVerbaleIntegrale", "DataRichiestaVerbaleIntegrale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAcquisizioneVerbaleIntegrale", "DataAcquisizioneVerbaleIntegrale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VerbaleIntegraleLetto", "VerbaleIntegraleLetto")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "ModuloFirmatoSulPosto", "ModuloFirmatoSulPosto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FaxRichiestaVerbaleInviato", "FaxRichiestaVerbaleInviato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAcquisizioneFoto", "DataAcquisizioneFoto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteChiusura", "IDUtenteChiusura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Costo", "Costo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CostoFE", "CostoFornitoriEsterni")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoTariffarioTipoIncidente", "IDTipoTariffarioTipoIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoTariffario", "TipoTariffarioTipoIncidente")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteChiusura", "UtenteChiusura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteInserimento", "UtenteInserimento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteOperatore", "UtenteOperatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataX", "Latitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataY", "Longitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCasualitaIncidente", "IDCasualitaIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceCasualita", "CodiceCasualita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CasualitaIncidente", "CasualitaIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ExSIC", "ExSIC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VerbaleSospeso", "VerbaleSospeso")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "InterventoComplesso", "InterventoComplesso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRichiestaAttestazioneServizio", "DataRichiestaAttestazioneServizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRicezioneAttestazioneServizio", "DataRicezioneAttestazioneServizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoAmministrativo", "IDStatoAmministrativo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StatoAmministrativo", "StatoAmministrativo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDettaglioStatoAmministrativo", "IDDettaglioStatoAmministrativo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UtenteIncaricato", "UtenteIncaricato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPresaInCarico", "DataPresaInCarico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MotivoSospensione", "MotivoSospensione")

            DataUtility.PutCampoDBInProprieta(Me.Meteo, _dr, "IDMeteo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.FondoStradale, _dr, "IDFondoStradale", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoAnnullamento, _dr, "IDTipoAnnullamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoAnnullamento, _dr, "TipoAnnullamento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FotoNonPermesse", "FotoNonPermesse")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoComuneCorpoInLoco", "TestoComuneCorpoInLoco")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoCorpoInLoco", "TestoCorpoInLoco")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoComuneCorpoVerbale", "TestoComuneCorpoVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoCorpoVerbale", "TestoCorpoVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VeicoliNonPresentiFFOO", "VeicoliNonPresentiFFOO")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VeicoliIgnoti", "VeicoliIgnoti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "QtaVeicoli", "QtaVeicoli")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "BloccaPagamenti", "BloccaPagamenti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NascondiModuloAllaCompagnia", "NascondiModuloAllaCompagnia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SinistroNonRilevato", "SinistroNonRilevato")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "EscludiRichiestaVerbale", "EscludiRichiestaVerbale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCasualitaIncidente", "IDCasualitaIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceGeneratore", "CodiceGeneratore")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdTipoCausaSversamento", "IdTipoCausaSversamento")


        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VeicoliNonPresentiNote", "VeicoliNonPresentiNote")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDComune", "IDComune")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "Comune", "Comune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataChiusura", "DataChiusura")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDCircoscrizione", "IDCircoscrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDTipoStrada", "IDTipoStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IndirizzoIncidente", "IndirizzoIncidente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDTratta", "IDTratta")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "Chilometro", "Km")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneIncidente", "DescrizioneIncidente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteGestore", "NoteGestore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NotaChiamante", "NotaChiamante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRichiestaVerbale", "DataRichiestaVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAcquisizioneVerbale", "DataAcquisizioneVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ScadenzaRichiestaVerbale", "ScadenzaRichiestaVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Penale", "Penale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRichiestaVerbaleIntegrale", "DataRichiestaVerbaleIntegrale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAcquisizioneVerbaleIntegrale", "DataAcquisizioneVerbaleIntegrale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VerbaleIntegraleLetto", "VerbaleIntegraleLetto")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ModuloFirmatoSulPosto", "ModuloFirmatoSulPosto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FaxRichiestaVerbaleInviato", "FaxRichiestaVerbaleInviato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAcquisizioneFoto", "DataAcquisizioneFoto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteChiusura", "IDUtenteChiusura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Costo", "Costo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CostoFE", "CostoFornitoriEsterni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoTariffarioTipoIncidente", "IDTipoTariffarioTipoIncidente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoTariffarioTipoIncidente", "TipoTariffarioTipoIncidente")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataX", "Latitudine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataY", "Longitudine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCasualitaIncidente", "IDCasualitaIncidente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ExSIC", "ExSIC")
            _dr = DataUtility.PutProprietaInCampoDB(Me.EnteConvenzionato, _dr, "IDEnteConvenzionato", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VerbaleSospeso", "VerbaleSospeso")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InterventoComplesso", "InterventoComplesso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRichiestaAttestazioneServizio", "DataRichiestaAttestazioneServizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRicezioneAttestazioneServizio", "DataRicezioneAttestazioneServizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoAmministrativo", "IDStatoAmministrativo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDettaglioStatoAmministrativo", "IDDettaglioStatoAmministrativo")

            _dr = DataUtility.PutProprietaInCampoDB(Me.Meteo, _dr, "IDMeteo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.FondoStradale, _dr, "IDFondoStradale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAnnullamento, _dr, "IDTipoAnnullamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FotoNonPermesse", "FotoNonPermesse")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoComuneCorpoInLoco", "TestoComuneCorpoInLoco")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoCorpoInLoco", "TestoCorpoInLoco")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoComuneCorpoVerbale", "TestoComuneCorpoVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoCorpoVerbale", "TestoCorpoVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VeicoliNonPresentiFFOO", "VeicoliNonPresentiFFOO")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VeicoliIgnoti", "VeicoliIgnoti")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BloccaPagamenti", "BloccaPagamenti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NascondiModuloAllaCompagnia", "NascondiModuloAllaCompagnia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SinistroNonRilevato", "SinistroNonRilevato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EscludiRichiestaVerbale", "EscludiRichiestaVerbale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCasualitaIncidente", "IDCasualitaIncidente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceGeneratore", "CodiceGeneratore")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdTipoCausaSversamento", "IdTipoCausaSversamento")

            Return _dr
        End Function
#End Region

    End Class
End Namespace