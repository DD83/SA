Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza

<ServiceContract()> _
Public Interface IServiceTrasparenza

    <OperationContract()> _
    Function TrasparenzaInsert(ByVal _trasparenzaInsertRequest As TrasparenzaInsertRequest) As TrasparenzaInsertResponse
    <OperationContract()> _
    Function TrasparenzaGet(ByVal _trasparenzaGetRequest As TrasparenzaGetRequest) As TrasparenzaGetResponse

    <OperationContract()> _
    Function TrasparenzaAllegatiGet(ByVal _trasparenzaGetRequest As TrasparenzaGetRequest) As TrasparenzaGetAllegatiResponse

    <OperationContract()> _
    Function TrasparenzaUpdate(ByVal _trasparenzaUpdateRequest As TrasparenzaUpdateRequest) As TrasparenzaUpdateResponse

    <OperationContract()> _
    Function TrasparenzaTrasferimentoAllegati(ByVal _trasparenzaTrasferimentoAllegatiRequest As TrasparenzaTrasferimentoAllegatiRequest) As TrasparenzaTrasferimentoAllegatiResponse

End Interface

