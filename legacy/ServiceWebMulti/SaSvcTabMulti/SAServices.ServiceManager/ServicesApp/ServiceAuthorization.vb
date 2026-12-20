Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Authorization
Imports SAServices.ServiceEntity.Response.Authorization
Imports SAServices.ServiceInterface.ServicesApp
Imports SAApplication.Eccezioni
Imports SAServices.ServiceManager.Errors
Imports SAServices.ServiceEntity.Response

Namespace ServicesApp
    Public Class ServiceAuthorization
        Implements IServiceAuthorization



        Public Function RenewAuthorizationToken(ByVal _AuthorizationRequest As ServiceEntity.Request.Authorization.AuthorizationRequest) As ServiceEntity.Response.Authorization.AuthorizationResponse Implements ServiceInterface.ServicesApp.IServiceAuthorization.RenewAuthorizationToken
            Dim _AuthorizationResponse As New AuthorizationResponse
            Dim _ManageAuth As Utility.ManageAuthorizationToken = Nothing
            Try
                _ManageAuth = New Utility.ManageAuthorizationToken(_AuthorizationRequest.AuthorizationToken, True)
                If _ManageAuth IsNot Nothing AndAlso _ManageAuth.TokenConforme Then
                    _AuthorizationResponse.AuthorizationToken = _AuthorizationRequest.AuthorizationToken
                    _AuthorizationResponse.AuthorizationToken.SecurityToken = If(_AuthorizationRequest.IDCommittente.HasValue, _
                                                                                 _ManageAuth.RenewToken(_AuthorizationRequest.IDCommittente.Value), _ManageAuth.RenewToken())
                Else
                    _AuthorizationResponse.Error = New [Error]
                    _AuthorizationResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _AuthorizationResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _AuthorizationResponse.Error = New [Error]
                _AuthorizationResponse.Error.ErrorCode = ex.ErrorCode
                _AuthorizationResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _AuthorizationResponse
        End Function
    End Class

End Namespace