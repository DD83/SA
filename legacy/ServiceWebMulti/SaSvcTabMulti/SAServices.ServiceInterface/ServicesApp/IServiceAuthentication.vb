Imports System.ServiceModel
Imports System.ServiceModel.Web
Imports SAServices.ServiceEntity

Namespace ServicesApp
    <ServiceContract()>
    Public Interface IServiceAuthentication
        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/AutenticazioneDevice", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function AutenticazioneDevice(ByVal _SerialDevice As String, _UniqueIdAssicurato As String) As ServiceEntity.Response.Authorization.AuthenticationResponse
    End Interface
End Namespace
