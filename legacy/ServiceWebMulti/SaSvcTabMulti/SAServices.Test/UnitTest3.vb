Imports System.Text
Imports SAServices.Entity.Model.Security

Imports SAServices.Test.ServiceUtente

<TestClass()>
Public Class TestAuthorization

    Public Shared Function GetAuthorizationToken() As AuthorizationToken

        Dim userService As New ServiceUtenteClient
        Dim userServiceRequest As New UtenteLoginRequest()
        userServiceRequest.Username = "octo"
        userServiceRequest.Password = "octo"
        Return userService.UtenteLogin(userServiceRequest).AuthorizationToken

    End Function

End Class
