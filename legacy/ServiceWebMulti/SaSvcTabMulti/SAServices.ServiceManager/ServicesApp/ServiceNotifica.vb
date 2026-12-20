Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
Imports SAServices.ServiceInterface.ServicesApp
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
Imports SAApplication.Controller.Documenti
Imports System.Configuration
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAServices.ServiceManager.Services
Imports SAServices.ServiceEntity.Response.Notifiche
Imports SAServices.ServiceEntity.Request.Documenti.Pratica
Imports SAServices.ServiceEntity.Response.Documenti.Pratica

Namespace ServicesApp
    Public Class ServiceNotifica
        Inherits ServiceBase
        Implements IServiceNotifica











#Region "Override"

        Public Overrides Function CreateServEnt() As Entity.Base.EntityBase

            Return Nothing

        End Function

        Public Overrides Function CreateConverter() As Converter.IConverter

            Return Nothing


        End Function

        Public Overrides Function CreateGreta() As SAApplication.Oggetti.IOggetto

            Return Nothing

        End Function

#End Region







        Private Sub LogEvent(ByVal message As String)
            Try
                Dim stream As New IO.StreamWriter("C:\appfolder\NuovaSA\tablet.saservices.test\ServizioNotifica.log", True)
                stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
                stream.WriteLine(message)
                stream.WriteLine("")
                stream.Close()
            Catch ex As Exception

            End Try

        End Sub

        Public Function NotificaGetAll(notificaGetAllRequest As ServiceEntity.Request.Notifiche.NotificaGetAllRequest) As ServiceEntity.Response.Notifiche.NotificaGetAllResponse Implements ServiceInterface.ServicesApp.IServiceNotifica.NotificaGetAll
            Dim _NotificaResponse As New NotificaGetAllResponse
            Dim DM As New DataManager
            Try
                LogEvent("Entrato nel servizio NotificaGetAll")
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(notificaGetAllRequest.AuthorizationToken, True)

                If _ManageAuth.TokenConforme Then
                    _NotificaResponse.ListaNotifica = NotificaController.ListaNotifiche(DM, _ManageAuth.IDUtente)
                Else
                    _NotificaResponse.Error = New [Error]
                    _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _NotificaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _NotificaResponse.Error = New [Error]
                _NotificaResponse.Error.ErrorCode = ex.ErrorCode
                _NotificaResponse.Error.ErrorDescription = ex.Message
            Finally
                DM.Dispose()
            End Try
            Return _NotificaResponse
        End Function

        Public Function NotificaPresaInCarico(notificaPresaInCaricoRequest As ServiceEntity.Request.Notifiche.NotificaPresaInCaricoRequest) As ServiceEntity.Response.Notifiche.NotificaPresaInCaricoResponse Implements ServiceInterface.ServicesApp.IServiceNotifica.NotificaPresaInCarico
            Dim _NotificaResponse As New NotificaPresaInCaricoResponse
            Dim DM As New DataManager
            Try
                LogEvent("Entrato nel servizio NotificaGetAll")
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(notificaPresaInCaricoRequest.AuthorizationToken, True)

                If _ManageAuth.TokenConforme Then
                    If notificaPresaInCaricoRequest.IDNotifica.HasValue Then
                        Try
                            DM.BeginTrans()
                            Dim _Notifica As Notifica = NotificaController.getOggetto(notificaPresaInCaricoRequest.IDNotifica)
                            Dim _sr As New ServiceTrasparenzaGetRequest
                            _sr.AuthorizationToken = notificaPresaInCaricoRequest.AuthorizationToken
                            _sr.IDTrasparenza = _Notifica.IDOggetto
                            Dim _servizio As New ServiceTrasparenza
                            Dim _srs As New ServiceTrasparenzaGetResponse
                            _srs = _servizio.TrasparenzaeGet(_sr)
                            TrasparenzaController.PresaInCarico(DM, _srs.Trasparenza.ID.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                            _NotificaResponse.Modulo = _srs.Trasparenza
                            _Notifica.SNDispositivo = notificaPresaInCaricoRequest.IdentificativoTablet
                            NotificaController.Aggiorna(DM, _Notifica)
                            DM.CommitTrans()
                        Catch ex As Exception
                            _NotificaResponse.Error = New [Error]
                            _NotificaResponse.Error.ErrorCode = 1
                            _NotificaResponse.Error.ErrorDescription = ex.Message
                            DM.RollbackTrans()
                        End Try
                    Else
                        _NotificaResponse.Error = New [Error]
                        _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.IRREGULAR_PROPERTY
                        _NotificaResponse.Error.ErrorDescription = "IDTrasparenza o Protocollo inviato non valido"
                    End If

                Else
                    _NotificaResponse.Error = New [Error]
                    _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _NotificaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _NotificaResponse.Error = New [Error]
                _NotificaResponse.Error.ErrorCode = ex.ErrorCode
                _NotificaResponse.Error.ErrorDescription = ex.Message
            Finally
                DM.Dispose()
            End Try
            Return _NotificaResponse
        End Function

        Public Function NotificaAnnullaPresaInCarico(notificaAnnullaPresaInCaricoRequest As ServiceEntity.Request.Notifiche.NotificaAnnullaPresaInCaricoRequest) As ServiceEntity.Response.Notifiche.NotificaAnnullaPresaInCaricoResponse Implements ServiceInterface.ServicesApp.IServiceNotifica.NotificaAnnullaPresaInCarico
            Dim _NotificaResponse As New NotificaAnnullaPresaInCaricoResponse
            Dim DM As New DataManager
            Try
                LogEvent("Entrato nel servizio NotificaGetAll")
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(notificaAnnullaPresaInCaricoRequest.AuthorizationToken, True)

                If _ManageAuth.TokenConforme Then
                    If Not String.IsNullOrEmpty(notificaAnnullaPresaInCaricoRequest.Protocollo) Then
                        Try
                            DM.BeginTrans()
                            Dim _Notifica As Notifica = NotificaController.getOggetto(notificaAnnullaPresaInCaricoRequest.Protocollo)

                            _Notifica.SNDispositivo = ""
                            NotificaController.Aggiorna(DM, _Notifica)
                            DM.CommitTrans()
                        Catch ex As Exception
                            _NotificaResponse.Error = New [Error]
                            _NotificaResponse.Error.ErrorCode = 1
                            _NotificaResponse.Error.ErrorDescription = ex.Message
                            DM.RollbackTrans()
                        End Try
                    Else
                        _NotificaResponse.Error = New [Error]
                        _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.IRREGULAR_PROPERTY
                        _NotificaResponse.Error.ErrorDescription = "IDTrasparenza o Protocollo inviato non valido"
                    End If

                Else
                    _NotificaResponse.Error = New [Error]
                    _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _NotificaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _NotificaResponse.Error = New [Error]
                _NotificaResponse.Error.ErrorCode = ex.ErrorCode
                _NotificaResponse.Error.ErrorDescription = ex.Message
            Finally
                DM.Dispose()
            End Try
            Return _NotificaResponse
        End Function

        Public Function NotificaGetNumber(notificaGetNumberRequest As ServiceEntity.Request.Notifiche.NotificaGetNumberRequest) As ServiceEntity.Response.Notifiche.NotificaGetNumberResponse Implements ServiceInterface.ServicesApp.IServiceNotifica.NotificaGetNumber
            Dim _NotificaResponse As New NotificaGetNumberResponse
            Dim DM As New DataManager
            Try
                LogEvent("Entrato nel servizio NotificaGetNumber")
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(notificaGetNumberRequest.AuthorizationToken, True)

                If _ManageAuth.TokenConforme Then
                    _NotificaResponse.NumeroNotifiche = NotificaController.NumeroNotifiche(DM, _ManageAuth.IDUtente)
                Else
                    _NotificaResponse.Error = New [Error]
                    _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _NotificaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _NotificaResponse.Error = New [Error]
                _NotificaResponse.Error.ErrorCode = ex.ErrorCode
                _NotificaResponse.Error.ErrorDescription = ex.Message
            Finally
                DM.Dispose()
            End Try
            Return _NotificaResponse
        End Function

        Public Function NotificaPresaInCaricoSv(notificaPresaInCaricoRequest As ServiceEntity.Request.Notifiche.NotificaPresaInCaricoRequest) As ServiceEntity.Response.Notifiche.NotificaPresaInCaricoSvResponse Implements ServiceInterface.ServicesApp.IServiceNotifica.NotificaPresaInCaricoSv
            Dim _NotificaResponse As New NotificaPresaInCaricoSvResponse
            Dim DM As New DataManager
            Try
                LogEvent("Entrato nel servizio NotificaGetAll")
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(notificaPresaInCaricoRequest.AuthorizationToken, True)

                If _ManageAuth.TokenConforme Then
                    If notificaPresaInCaricoRequest.IDNotifica.HasValue Then
                        Try
                            DM.BeginTrans()
                            Dim _Notifica As Notifica = NotificaController.getOggetto(notificaPresaInCaricoRequest.IDNotifica)
                                Dim _sr As New PraticaGetRequest
                                _sr.AuthorizationToken = notificaPresaInCaricoRequest.AuthorizationToken
                                _sr.IDPratica = _Notifica.IDOggetto
                                Dim _servizio As New ServiceSversamento
                                Dim _srs As New PraticaGetResponse
                                _srs = _servizio.SversamentoGet(_sr)
                            PraticaController.PresaInCarico(DM, _srs.Pratica.ID.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
                            _NotificaResponse.Modulo = _srs.Pratica
                            _Notifica.SNDispositivo = notificaPresaInCaricoRequest.IdentificativoTablet
                            NotificaController.Aggiorna(DM, _Notifica)
                            DM.CommitTrans()
                        Catch ex As Exception
                            _NotificaResponse.Error = New [Error]
                            _NotificaResponse.Error.ErrorCode = 1
                            _NotificaResponse.Error.ErrorDescription = ex.Message
                            DM.RollbackTrans()
                        End Try
                    Else
                        _NotificaResponse.Error = New [Error]
                        _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.IRREGULAR_PROPERTY
                        _NotificaResponse.Error.ErrorDescription = "IDTrasparenza o Protocollo inviato non valido"
                    End If

                Else
                    _NotificaResponse.Error = New [Error]
                    _NotificaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _NotificaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _NotificaResponse.Error = New [Error]
                _NotificaResponse.Error.ErrorCode = ex.ErrorCode
                _NotificaResponse.Error.ErrorDescription = ex.Message
            Finally
                DM.Dispose()
            End Try
            Return _NotificaResponse
        End Function
    End Class
End Namespace
