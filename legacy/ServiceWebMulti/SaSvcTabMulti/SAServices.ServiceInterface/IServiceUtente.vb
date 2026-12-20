Imports System.ServiceModel
Imports SaServices.ServiceEntity.Request.Utente
Imports SaServices.ServiceEntity.Response.Utente

<ServiceContract> _
Public Interface IServiceUtente


    <OperationContract()> _
    Function UtenteLogin(ByVal _utenteLoginRequest As UtenteLoginRequest) As UtenteLoginResponse

End Interface
