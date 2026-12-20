Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
Imports System.ServiceModel.Web
Imports SAServices.ServiceEntity.Request.Documenti
Imports SAServices.ServiceEntity.Response.Documenti

Namespace ServicesApp
    <ServiceContract()>
    Public Interface IServiceTrasparenza


        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/TrasparenzaGet", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function TrasparenzaGet(ByVal _trasparenzaGetRequest As ServiceTrasparenzaGetRequest) As ServiceTrasparenzaGetResponse

        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/TrasparenzaUpdate", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function TrasparenzaUpdate(ByVal _trasparenzaUpdateRequest As ServiceTrasparenzaUpdateRequest) As ServiceTrasparenzaUpdateResponse

        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/Pippo", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function Pippo(pp As Date) As String

        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/SettaArrivoSulPosto", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function SettaArrivoSulPosto(serviceTrasparenzaSettaArrivoRequest As ModuloSettaArrivoRequest) As ModuloSettaArrivoResponse

       

    End Interface
End Namespace

