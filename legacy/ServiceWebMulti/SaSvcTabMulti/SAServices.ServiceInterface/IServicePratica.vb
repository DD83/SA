Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Pratica
Imports SAServices.ServiceEntity.Response.Documenti.Pratica

<ServiceContract()> _
Public Interface IServicePratica

    <OperationContract()> _
    Function PraticaInsert(ByVal _praticaInsertRequest As PraticaInsertRequest) As PraticaInsertResponse
    <OperationContract()> _
    Function PraticaGet(ByVal _praticaGetRequets As PraticaGetRequest) As PraticaGetResponse

    <OperationContract()> _
    Function PraticaUpdate(ByVal _praticaUpdateRequets As PraticaUpdateRequest) As PraticaUpdateResponse

End Interface

