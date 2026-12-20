Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class RateizzazioneFornitore
        Inherits OggettoAnagrafica

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRateizzazioneFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPrimaRata", "DataPrimaRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataUltimaRata", "DataUltimaRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroRate", "NumeroRate")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoTotale", "ImportoTotale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoRata", "ImportoRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AllineamentoRidInviato", "AllineamentoRidInviato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceContratto", "CodiceContratto")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoRateizzazione", "IDTipoRateizzazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroRateEmesse", "NumeroRateEmesse")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataUltimaRataEmessa", "DataUltimaRataEmessa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneRateizzazione", "DescrizioneRateizzazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMezzo", "IDMezzo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "BonusAutoattivazioniDal", "BonusAutoattivazioniDal")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "BonusAutoattivazioniAl", "BonusAutoattivazioniAl")


        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRateizzazioneFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDFornitore", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataPrimaRata", "DataPrimaRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataUltimaRata", "DataUltimaRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroRate", "NumeroRate")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoTotale", "ImportoTotale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoRata", "ImportoRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AllineamentoRidInviato", "AllineamentoRidInviato")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoRateizzazione", "IDTipoRateizzazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroRateEmesse", "NumeroRateEmesse")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataUltimaRataEmessa", "DataUltimaRataEmessa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneRateizzazione", "DescrizioneRateizzazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMezzo", "IDMezzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BonusAutoattivazioniDal", "BonusAutoattivazioniDal")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BonusAutoattivazioniAl", "BonusAutoattivazioniAl")


            Return _dr
        End Function
#End Region

#Region "Property"

        Public Property Fornitore() As Fornitore
        Public Property DataPrimaRata() As Date?
        Public Property DataUltimaRata() As Date?
        Public Property NumeroRate() As Integer?
        Public Property ImportoTotale As Decimal?
        Public Property ImportoRata As Decimal?
        Public Property AllineamentoRidInviato As Boolean?
        Public Property CodiceContratto As String
        Public Property IDTipoRateizzazione As Integer?
        Public Property NumeroRateEmesse As Integer?
        Public Property DataUltimaRataEmessa As Date?
        Public Property DescrizioneRateizzazione As String
        Public Property IDMezzo As Integer?
        Public Property BonusAutoattivazioniDal As Date?
        Public Property BonusAutoattivazioniAl As Date?

#End Region


        Public Sub New()
            Me.Fornitore = New Fornitore
        End Sub


        Public Enum TipoRateizzazione
            Attrezzature = 1
            AnticipoForniture = 2
            BonusMaturato = 3

        End Enum
    End Class
End Namespace
