Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class RataFornitore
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRataFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.RateizzazioneFornitore, _dr, "IDRateizzazioneFornitore", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoRata", "ImportoRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stornata", "Stornata")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFattura", "DataFattura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroFattura", "NumeroFattura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stampata", "Stampata")


        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRataFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.RateizzazioneFornitore, _dr, "IDRateizzazioneFornitore", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoRata", "ImportoRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stornata", "Stornata")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFattura", "DataFattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroFattura", "NumeroFattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stampata", "Stampata")

            Return _dr
        End Function
#End Region

#Region "Property"

        Public Property RateizzazioneFornitore() As RateizzazioneFornitore
        Public Property DataScadenza() As Date?
        Public Property ImportoRata As Decimal?
        Public Property Stornata As Boolean?
        Public Property DataFattura() As Date?
        Public Property NumeroFattura() As String
        Public Property Stampata As Boolean?


#End Region


        Public Sub New()
            Me.RateizzazioneFornitore = New RateizzazioneFornitore
        End Sub
    End Class
End Namespace
