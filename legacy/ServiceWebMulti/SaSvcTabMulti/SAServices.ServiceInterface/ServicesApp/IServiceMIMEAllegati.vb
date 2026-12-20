Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
Imports System.ServiceModel.Web
Imports System.IO

Namespace ServicesApp
    <System.ServiceModel.ServiceContract(Namespace:="http://sapp.service.com")> _
    Public Interface IServiceMIMEAllegati




        <System.ServiceModel.OperationContract()> _
            <WebInvoke(Method:="POST", UriTemplate:="/TrasferimentoAllegati", ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Bare)> _
        Function TrasferimentoAllegati(file As Stream) As SendFileResponse


    End Interface
End Namespace

