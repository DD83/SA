Imports System.ServiceModel
Imports SaServices.ServiceEntity.Request.Authorization
Imports SAServices.ServiceEntity.Response.Authorization
Namespace ServicesApp
    <System.ServiceModel.ServiceContractAttribute(Namespace:="http://sapp.service.com")> _
   <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
    Public Interface IServiceAuthorization
        <System.ServiceModel.OperationContractAttribute()> _
        <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function RenewAuthorizationToken(ByVal _AuthorizationRequest As AuthorizationRequest) As AuthorizationResponse


    End Interface
End Namespace
