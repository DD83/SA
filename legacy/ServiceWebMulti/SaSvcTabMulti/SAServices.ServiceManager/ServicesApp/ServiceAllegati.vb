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

Namespace ServicesApp
    Public Class ServiceAllegati
        Inherits ServiceBase
        Implements IServiceAllegati





#Region "Override"

        Public Overrides Function CreateServEnt() As Entity.Base.EntityBase

            Return New ServEnt.Documenti.ModuloTrasparenza

        End Function

        Public Overrides Function CreateConverter() As Converter.IConverter

            Return New ModuloTrasparenzaConverter


        End Function

        Public Overrides Function CreateGreta() As SAApplication.Oggetti.IOggetto

            Return New SAEnt.Documenti.Trasparenza

        End Function

#End Region



       
        Public Function TrasparenzaTrasferimentoAllegati(ByVal _trasparenzaTrasferimentoAllegatiRequest As ServiceEntity.Request.Documenti.Trasparenza.ServiceTrasparenzaTrasferimentoAllegatiRequest) As ServiceEntity.Response.Documenti.Trasparenza.ServiceTrasparenzaTrasferimentoAllegatiResponse Implements ServiceInterface.ServicesApp.IServiceAllegati.TrasparenzaTrasferimentoAllegati
            Dim _TrasparenzaResponse As New ServiceTrasparenzaTrasferimentoAllegatiResponse
            LogEvent("Inizio Import Foto")
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_trasparenzaTrasferimentoAllegatiRequest.AuthorizationToken, True)
                LogEvent("Controllo Token non conforme Import foto")
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        DM.BeginTrans()
                        Dim _TrasparenzaSA As SAEnt.Documenti.Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, _trasparenzaTrasferimentoAllegatiRequest.Protocollo)
                        Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(DM, _ManageAuth.IDUtente, _TrasparenzaSA.ID)
                        Dim imgBytes As Byte() = Convert.FromBase64String(_trasparenzaTrasferimentoAllegatiRequest.FotoBase64)
                        Dim _Risorsa As New Risorsa
                        _Risorsa.NomeFile = _trasparenzaTrasferimentoAllegatiRequest.NomeFile
                        _Risorsa.ByteData = imgBytes
                        Dim _Elem As New ElementoFascicolo
                        _Elem.Chiave = "Allegati Trasparenza"
                        _Elem.Descrizione = _Risorsa.NomeFile
                        _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Elem.Risorsa = _Risorsa
                        _Elem.IDDatiDocumento = _TrasparenzaSA.ID
                        _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                        _Fascicolo.ElementiFascicolo.Add(_Elem)
                        FascicoloController.Aggiorna(DM, _Fascicolo)
                        LogEvent("Ho Salvato")
                        DM.CommitTrans()
                    Catch _authex As AuthorizationException
                        DM.RollbackTrans()
                        _TrasparenzaResponse.Error = New [Error]
                        _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                        _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                    Catch gex As GretaEasyEccezione
                        DM.RollbackTrans()
                        _TrasparenzaResponse.Error = New [Error]
                        _TrasparenzaResponse.Error.ErrorCode = gex.Type
                        _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                    Catch ex As Exception
                        DM.RollbackTrans()
                        _TrasparenzaResponse.Error = New [Error]
                        _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                        _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                    Finally
                        DM.Dispose()
                    End Try
                Else
                    _TrasparenzaResponse.Error = New [Error]
                    _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _TrasparenzaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _TrasparenzaResponse.Error = New [Error]
                _TrasparenzaResponse.Error.ErrorCode = ex.ErrorCode
                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _TrasparenzaResponse
        End Function





        Private Sub LogEvent(ByVal message As String)
            Try
                Dim stream As New IO.StreamWriter("C:\appfolder\NuovaSA\tablet.saservices\ServizioTrasparenza.log", True)
                stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
                stream.WriteLine(message)
                stream.WriteLine("")
                stream.Close()
            Catch ex As Exception

            End Try

        End Sub

       
    End Class
End Namespace
