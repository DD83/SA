Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class ZonaConsap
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoAssicurazioneRegione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Regione", "Regione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRegione", "IDRegione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizio", "DataInizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFine", "DataFine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoAssicurazioneRegione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Regione", "Regione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRegione", "IDRegione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizio", "DataInizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFine", "DataFine")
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

#Region "Property"

        Public Property IDAssicurazione() As Integer?
        Public Property IDRegione() As Integer?
        Public Property Regione() As String
        Public Property DataInizio() As Date?
        Public Property DataFine() As Date?

#End Region

    End Class
End Namespace
