Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Utente
Imports SAServices.ServiceEntity.Response.Utente
Imports SAServices.ServiceInterface
Imports ServEnt = SAServices.Entity.Model
Imports SAApplication.Controller
Imports SAEnt = SAApplication.Oggetti
Imports SAServices.ServiceEntity.Response
Imports SAApplication
Imports SAServices.ServiceManager.Converter
Imports SAServices.ServiceManager.Errors
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports System.Net
Imports System.ServiceModel.Channels
Imports SAApplication.Controller.Supporto
Imports SAServices.ServiceManager.Services

Namespace ServicesApp
    Public Class ServiceUtente
        Inherits ServiceBase
        Implements SAServices.ServiceInterface.ServicesApp.IServiceUtente




        Private Enum TipiOggetto
            Utente
            Immobile
            Ruolo
        End Enum

        Private Property TipoOggetto As TipiOggetto



        Public Function UtenteLogin(ByVal _utenteLoginRequest As ServiceEntity.Request.Utente.UtenteLoginRequest) As ServiceEntity.Response.Utente.UtenteLoginResponse Implements SAServices.ServiceInterface.ServicesApp.IServiceUtente.UtenteLogin
            Dim _UtenteResponse = New UtenteLoginResponse

            Try
                _UtenteResponse.FormErrors = New List(Of FormError)
                If String.IsNullOrEmpty(_utenteLoginRequest.Username) Then _
                _UtenteResponse.FormErrors.Add(New FormError("UserName non valorizzata"))
                If String.IsNullOrEmpty(_utenteLoginRequest.Password) Then _
                _UtenteResponse.FormErrors.Add(New FormError("Password non valorizzata"))
                Dim context As OperationContext = OperationContext.Current
                Dim properties As MessageProperties = context.IncomingMessageProperties
                Dim endpoint As RemoteEndpointMessageProperty = DirectCast(properties(RemoteEndpointMessageProperty.Name), RemoteEndpointMessageProperty)
                If _UtenteResponse.FormErrors.Count = 0 Then
                    Dim _UtenteGreta As SAEnt.Utente = SAApplication.Oggetti.Supporto.SicurezzaUtente.AutenticaApplication(_utenteLoginRequest.Username, _utenteLoginRequest.Password)
                    If _UtenteGreta IsNot Nothing AndAlso _UtenteGreta.ID.HasValue Then
                        Dim _ManagerToken As New Utility.ManageAuthorizationToken(_UtenteGreta.IDDominio & "|" & _UtenteGreta.IdCommittente & "|" & _UtenteGreta.ID & "|" & endpoint.Address & "|" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))), False)
                        _UtenteResponse.AuthorizationToken.SecurityToken = _ManagerToken.SecurityToken(True)
                        _UtenteResponse.AuthorizationToken.IDUtente = _UtenteGreta.ID
                    Else
                        _UtenteResponse.FormErrors.Add(New FormError("UserName o Password errata"))
                    End If
                    _UtenteGreta = Nothing
                End If
            Catch _authex As AuthorizationException
                _UtenteResponse.Error = New [Error]
                _UtenteResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                _UtenteResponse.Error.ErrorDescription = _authex.Message
            Catch ex As Exception
                _UtenteResponse.Error = New [Error]
                _UtenteResponse.Error.ErrorCode = 1
                _UtenteResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _UtenteResponse
        End Function



#Region "Override"

        Public Overrides Function CreateServEnt() As Entity.Base.EntityBase

            Return New ServEnt.Utente

        End Function

        Public Overrides Function CreateConverter() As Converter.IConverter

            Return New UtenteConverter


        End Function

        Public Overrides Function CreateGreta() As SAApplication.Oggetti.IOggetto

            Return New SAEnt.Utente

        End Function

#End Region
    End Class
End Namespace
