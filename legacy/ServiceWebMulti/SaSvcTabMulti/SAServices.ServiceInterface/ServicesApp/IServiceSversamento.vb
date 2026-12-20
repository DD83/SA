Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
Imports System.ServiceModel.Web
Imports SAServices.ServiceEntity.Request.Documenti.Pratica
Imports SAServices.ServiceEntity.Response.Documenti.Pratica
Imports SAServices.ServiceEntity.Request.Documenti
Imports SAServices.ServiceEntity.Response.Documenti

Namespace ServicesApp
    <ServiceContract()>
    Public Interface IServiceSversamento


        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/SversamentoGet", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function SversamentoGet(ByVal _sversamentoGetRequest As PraticaGetRequest) As PraticaGetResponse

        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/SversamentoUpdate", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function SversamentoUpdate(ByVal _sversamentoUpdateRequest As PraticaUpdateRequest) As PraticaUpdateResponse

        <OperationContract()> _
        <WebInvoke(Method:="POST", UriTemplate:="/SettaArrivoSulPosto", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function SettaArrivoSulPosto(_sversamentoSettaArrivoRequest As ModuloSettaArrivoRequest) As ModuloSettaArrivoResponse

        <OperationContract()> _
       <WebInvoke(Method:="POST", UriTemplate:="/SettaTermineChiamata", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json)> _
        Function SettaTermineChiamata(_sversamentoSettaArrivoRequest As ModuloSettaArrivoRequest) As ModuloSettaArrivoResponse



    End Interface
End Namespace

