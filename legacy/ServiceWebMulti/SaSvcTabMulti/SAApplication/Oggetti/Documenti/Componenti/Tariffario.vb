Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class Tariffario
        Implements IOggetto, IDinamica


#Region "Proprietà"



        Public Property IDInfrazione As Integer?
        Public Property CIG As String
        Public Property DocumentoRelazionato() As Documento
        Public Property IDCollegamentoPraticaFornitore() As Integer?
        Public Property RangeDa() As Double?
        Public Property RangeA() As Double?
        Public Property StepDa() As Double?
        Public Property SenzaVeicoli() As Boolean?
        Public Property Principale() As Boolean?
        Public Property ConFornitoreEsterno() As Boolean?
        Public Property ValoreMinimo() As Double?
        Public Property GiorniPagamento() As Integer
        Public Property DataInizio() As DateTime?
        Public Property DataFine() As DateTime?
        Public Property Tipologia() As Tipologie
        Public Property ImportoMaturato() As Decimal?
        Public Property IDProforma() As Integer?
        Public Property IDPagamento() As Integer?
        Public Property DataOperazione() As Date?
        Public Property TipoTariffario() As TipoTariffario
        Public Property IDTipoTariffario() As Integer?
        Public Property Valore() As Decimal?
        Public Property IDFornitore() As Integer?
        Public Property IDPratica() As Integer?
        Public Property Trasparenza As Boolean?
        Public Property IDTariffario() As Integer?
        Public Property CodiceConvenzione As String
        Public Property IdAgFattura As Integer?

#End Region

#Region "Interfaccia"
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

        Public Sub New(ByVal _Tipo As Tipologie)
            Me.Tipologia = _Tipo
            Select Case Tipologia
                Case Tariffario.Tipologie.Proforma
                    Me.DocumentoRelazionato = New Proforma

                Case Tariffario.Tipologie.Pagamento
                    Me.DocumentoRelazionato = New Pratica
            End Select
            Me.TipoTariffario = New TipoTariffario

        End Sub

        Public Sub New()
            Me.Tipologia = Tipologie.DettaglioTariffario
            Me.TipoTariffario = New TipoTariffario
        End Sub

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTariffario", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaDettaglioFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDettaglioPagamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDettaglioPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDImportoProforma", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDettaglioTariffario", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoTariffario", "IDTipoTariffario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me.DocumentoRelazionato, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me.DocumentoRelazionato, _dr, "NumeroPratica", "Numero")
            DataUtility.PutCampoDBInProprieta(Me.DocumentoRelazionato, _dr, "DataPratica", "DataDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Valore", "Valore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdDatiDocPagamento", "IDPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocProforma", "IDProforma")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoMaturato", "ImportoMaturato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizio", "DataInizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFine", "DataFine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Principale", "Principale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SenzaVeicoli", "SenzaVeicoli")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ConFornitoreEsterno", "ConFornitoreEsterno")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GiorniPagamento", "GiorniPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocInfrazione", "IDInfrazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CIG", "CIG")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Trasparenza", "Trasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneTariffario", "Descrizione")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "RangeDa", "RangeDa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RangeA", "RangeA")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StepDa", "StepDa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ValoreMinimo", "ValoreMinimo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTariffario", "IDTariffario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceConvenzione", "CodiceConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Valore", "Valore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdAgFattura", "IdAgFattura")


        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTariffario", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaDettaglioFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDettaglioPagamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDettaglioPratica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDImportoProforma", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDettaglioTariffario", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoTariffario", "IDTipoTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoTariffario", "TipoTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Valore", "Valore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdDatiDocPagamento", "IDPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocProforma", "IDProforma")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoMaturato", "ImportoMaturato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizio", "DataInizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFine", "DataFine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Principale", "Principale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SenzaVeicoli", "SenzaVeicoli")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ConFornitoreEsterno", "ConFornitoreEsterno")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GiorniPagamento", "GiorniPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocInfrazione", "IDInfrazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneTariffario", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RangeDa", "RangeDa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RangeA", "RangeA")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StepDa", "StepDa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ValoreMinimo", "ValoreMinimo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTariffario", "IDTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceConvenzione", "CodiceConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Valore", "Valore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdAgFattura", "IdAgFattura")


            Return _dr
        End Function

        Public Enum Tipologie
            Pratica
            Fornitore
            Proforma
            Pagamento
            TipoIncidente
            DettaglioTariffario
            TipoMezzo
            Tariffario
        End Enum

    End Class
End Namespace
