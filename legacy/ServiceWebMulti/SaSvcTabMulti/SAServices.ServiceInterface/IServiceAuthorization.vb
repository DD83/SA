Imports System.ServiceModel
Imports SaServices.ServiceEntity.Request.Authorization
Imports SaServices.ServiceEntity.Response.Authorization
<ServiceContract()> _
Public Interface IServiceAuthorization
    <OperationContract()> _
    Function RenewAuthorizationToken(ByVal _AuthorizationRequest As AuthorizationRequest) As AuthorizationResponse

   
End Interface
