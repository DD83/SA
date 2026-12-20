Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.Linq
Imports SAApplication.Oggetti.Documenti.Componenti

Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class SedeAssicurazione
        Inherits OggettoAnagrafica
        Public Sub New()
            Me.Contatto = New Contatto
        End Sub
#Region "Property"
        Public Property IDAssicurazione As Integer?
        Public Property Contatto As Contatto
        Public Property NomeSede As String
#End Region
#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
               
                Return Nothing
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoAssicurazioneSede", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeSede", "NomeSede")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me.Contatto, _dr, "IDContatto", "ID")
            

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoAssicurazioneSede", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeSede", "NomeSede")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Contatto, _dr, "IDContatto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            

            Return _dr
        End Function
#End Region
    End Class
End Namespace
