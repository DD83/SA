Imports System.ServiceModel
Imports SAServices.ServiceEntity.Response.Anagrafica
Imports SAServices.ServiceEntity.Request.Anagrafica

Namespace ServicesApp
    <System.ServiceModel.ServiceContractAttribute(Namespace:="http://sapp.service.com")> _
   <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
    Public Interface IServiceAnagrafica
        <System.ServiceModel.OperationContractAttribute()> _
        <System.ServiceModel.XmlSerializerFormatAttribute(Style:=OperationFormatStyle.Rpc, Use:=OperationFormatUse.Encoded)> _
        Function GetAllAnagrafica(ByVal getAllAnagraficaRequest As GetAllAnagraficaRequest) As GetAllAnagraficaResponse
    End Interface
End Namespace