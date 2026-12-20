Imports SAServices.ServiceInterface.ServicesApp
Imports SAServices.ServiceEntity.Response
Imports SAApplication.Eccezioni

Namespace ServicesApp
    Public Class ServiceAuthentication
        Implements IServiceAuthentication

        Public Function AutenticazioneDevice(_SerialDevice As String, _UniqueIdAssicurato As String) As ServiceEntity.Response.Authorization.AuthenticationResponse Implements ServiceInterface.ServicesApp.IServiceAuthentication.AutenticazioneDevice
            Dim _response As New ServiceEntity.Response.Authorization.AuthenticationResponse
            If Not String.IsNullOrEmpty(_SerialDevice) Then
                If Not String.IsNullOrEmpty(_UniqueIdAssicurato) Then

                    Try

                    Catch gex As GretaEasyEccezione
                        _response.Error = New [Error]
                        _response.Error.ErrorCode = gex.Type
                        _response.Error.ErrorDescription = gex.Message
                    Catch ex As Exception
                        _response.Error = New [Error]
                        _response.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                        _response.Error.ErrorDescription = ex.Message
                    End Try

                Else
                    _response.Error = New [Error]
                    _response.Error.ErrorCode = [Error].EorrCodes.REQUIRED_PROPERTY
                    _response.Error.ErrorDescription = "Lo unique id dell'assicurato è obbligatorio"
                End If
            Else
                _response.Error = New [Error]
                _response.Error.ErrorCode = [Error].EorrCodes.REQUIRED_PROPERTY
                _response.Error.ErrorDescription = "Il seriale del device è obbligatorio"
            End If
            Return _response
        End Function
    End Class
End Namespace
