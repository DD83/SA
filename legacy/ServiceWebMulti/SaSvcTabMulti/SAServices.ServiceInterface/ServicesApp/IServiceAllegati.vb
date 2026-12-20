Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
Imports System.ServiceModel.Web

Namespace ServicesApp
    <System.ServiceModel.ServiceContractAttribute(Namespace:="http://sapp.service.com")> _
    <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
    Public Interface IServiceAllegati




        <System.ServiceModel.OperationContractAttribute()> _
       <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function TrasparenzaTrasferimentoAllegati(ByVal _trasparenzaTrasferimentoAllegatiRequest As ServiceTrasparenzaTrasferimentoAllegatiRequest) As ServiceTrasparenzaTrasferimentoAllegatiResponse


    End Interface
End Namespace

