

Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class PennaFornitore
        Inherits OggettoAnagrafica

#Region "Proprietà"
        Public Property AlfanumericoPenna As String
        Public Property IDFornitore As Integer
#End Region

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Sub New()

        End Sub

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
              
                Return Nothing
            End Get
        End Property
        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
           
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoFornitorePenna", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AlfanumericoPenna", "AlfanumericoPenna")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoFornitorePenna", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AlfanumericoPenna", "AlfanumericoPenna")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            Return _dr
        End Function

#End Region
    End Class
End Namespace
