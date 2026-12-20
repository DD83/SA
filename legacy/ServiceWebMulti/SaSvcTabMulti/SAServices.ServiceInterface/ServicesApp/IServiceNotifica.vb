Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Request.Notifiche
Imports SAServices.ServiceEntity.Response.Notifiche


Namespace ServicesApp
    <System.ServiceModel.ServiceContractAttribute(Namespace:="http://sapp.service.com")> _
    <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
    Public Interface IServiceNotifica
        <System.ServiceModel.OperationContractAttribute()> _
        <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function NotificaGetAll(ByVal notificaGetAllRequest As NotificaGetAllRequest) As NotificaGetAllResponse
        <System.ServiceModel.OperationContractAttribute()> _
                <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function NotificaPresaInCarico(ByVal notificaPresaInCaricoRequest As NotificaPresaInCaricoRequest) As NotificaPresaInCaricoResponse

        <System.ServiceModel.OperationContractAttribute()> _
               <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function NotificaPresaInCaricoSv(ByVal notificaPresaInCaricoRequest As NotificaPresaInCaricoRequest) As NotificaPresaInCaricoSvResponse

        <System.ServiceModel.OperationContractAttribute()> _
                       <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function NotificaAnnullaPresaInCarico(ByVal notificaAnnullaPresaInCaricoRequest As NotificaAnnullaPresaInCaricoRequest) As NotificaAnnullaPresaInCaricoResponse

        <System.ServiceModel.OperationContractAttribute()> _
              <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function NotificaGetNumber(ByVal notificaGetNumberRequest As NotificaGetNumberRequest) As NotificaGetNumberResponse
    End Interface
End Namespace
