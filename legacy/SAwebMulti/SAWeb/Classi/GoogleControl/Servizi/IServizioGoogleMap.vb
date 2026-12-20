
Imports System.ServiceModel
Imports SAWeb.Controllo
Imports System.ServiceModel.Web



<ServiceContract([Namespace]:="WcfAjaxServices")> _
Public Interface IServizioGoogleMap


    <OperationContract()> _
    Function GetMappaGoogle(ByVal ID As Integer) As ControllerGoogleMap

    <OperationContract()> _
    Function GetMarkersofMappaGoogle(ByVal ID As Integer) As String

    <OperationContract()> _
    Function ChangeBoundsMappaGoogle(ByVal ID As Integer, ByVal Zoom As Integer, ByVal NorthEast As Entity.GoogleMarker, ByVal SouthWest As Entity.GoogleMarker) As String


    <OperationContract()> _
    Function ChangeCenterMappaGoogle(ByVal ID As Integer, ByVal Center As Entity.GoogleMarker) As String

    <OperationContract()>
    Function GetLocation(ByVal _str As String) As Entity.GoogleMarker

    <OperationContract()>
    Function GetLocation(ByVal Lat As Double, Lon As Double) As Entity.GoogleMarker

    <OperationContract()>
    Function Prova(ByVal ID As Integer) As Integer


End Interface

