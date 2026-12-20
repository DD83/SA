Imports System.ServiceModel
Imports SaServices.ServiceEntity.Request.Utente
Imports SAServices.ServiceEntity.Response.Utente
Namespace ServicesApp

    <System.ServiceModel.ServiceContractAttribute(Namespace:="http://sapp.service.com")> _
    <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
    Public Interface IServiceUtente


        <System.ServiceModel.OperationContractAttribute()> _
        <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function UtenteLogin(ByVal _utenteLoginRequest As UtenteLoginRequest) As UtenteLoginResponse

    End Interface
End Namespace
