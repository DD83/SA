Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.EntitaWorkFlow.Passi
    <Serializable()> _
    Public Class SottoProcesso
        Inherits Passo


        Private _IDWorkFlowDestinazione As Integer?        Private _IDStepDestinazione As Integer?        Private _StepNecessario As Boolean?
        Public Property StepNecessario() As Boolean?
        	Get
        		Return _StepNecessario
        	End Get
        	Set(ByVal Value As Boolean?)
        		_StepNecessario = Value
        	End Set
        End Property

        Public Property IDStepDestinazione() As Integer?
        	Get
        		Return _IDStepDestinazione
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDStepDestinazione = Value
        	End Set
        End Property



        Public Property IDWorkFlowDestinazione() As Integer?
            Get
                Return _IDWorkFlowDestinazione
            End Get
            Set(ByVal Value As Integer?)
                _IDWorkFlowDestinazione = Value
            End Set
        End Property
        Public Overrides ReadOnly Property IdTipoStep() As Passo.TipiPasso
            Get
                Return TipiPasso.SottoProcesso
            End Get
        End Property
#Region "Metodi Ereditati"
        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDWorkFlowDestinazione", "IDWorkFlowDestinazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStepDestinazione", "IDStepDestinazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StepNecessario", "StepNecessario")
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDWorkFlowDestinazione", "IDWorkFlowDestinazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStepDestinazione", "IDStepDestinazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StepNecessario", "StepNecessario")
            Return _dr
        End Function
#End Region
#Region "Metodi Oggetto"

#End Region
    End Class
End Namespace
