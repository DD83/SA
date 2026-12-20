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
Imports SAServices.Entity.Model.Security
Imports System.IO
Imports Multi.Util
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti.Componenti

Namespace ServicesApp
    Public Class ServiceMIMEAllegati
        Inherits ServiceBase
        Implements IServiceMIMEAllegati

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

        'Public Function TrasparenzaTrasferimentoAllegati(ByVal _SendFileRequestMessage As ServiceEntity.Request.Documenti.Trasparenza.SendFileRequestMessage) As ServiceEntity.Response.Documenti.Trasparenza.SendFileResponse Implements ServiceInterface.ServicesApp.IServiceMIMEAllegati.TrasparenzaTrasferimentoAllegati
        '    Dim _TrasparenzaResponse As New SendFileResponse
        '    LogEvent("Inizio Import Foto")
        '    Try
        '        Dim _auth = New AuthorizationToken
        '        _auth.SecurityToken = _SendFileRequestMessage.FileInfo.SecurityToken
        '        Dim _ManageAuth As New Utility.ManageAuthorizationToken(_auth, True)
        '        LogEvent("Controllo Token non conforme Import foto")
        '        If _ManageAuth.TokenConforme Then
        '            Dim DM As New DataManager
        '            Try
        '                DM.BeginTrans()
        '                Dim _TrasparenzaSA As SAEnt.Documenti.Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, _SendFileRequestMessage.FileInfo.Protocollo)
        '                Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(DM, _ManageAuth.IDUtente, _TrasparenzaSA.ID)
        '                Dim imgBytes As Byte() = ReadFully(_SendFileRequestMessage.FileData) 'Convert.FromBase64String(_trasparenzaTrasferimentoAllegatiRequest.FotoBase64)
        '                Dim _Risorsa As New Risorsa
        '                _Risorsa.NomeFile = _SendFileRequestMessage.FileInfo.FileName
        '                _Risorsa.ByteData = imgBytes
        '                Dim _Elem As New ElementoFascicolo
        '                _Elem.Chiave = "Allegati Trasparenza"
        '                _Elem.Descrizione = _Risorsa.NomeFile
        '                _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        '                _Elem.Risorsa = _Risorsa
        '                _Elem.IDDatiDocumento = _TrasparenzaSA.ID
        '                _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
        '                _Fascicolo.ElementiFascicolo.Add(_Elem)
        '                FascicoloController.Aggiorna(DM, _Fascicolo)
        '                LogEvent("Ho Salvato")
        '                DM.CommitTrans()
        '            Catch _authex As AuthorizationException
        '                DM.RollbackTrans()
        '                _TrasparenzaResponse.Error = New [Error]
        '                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
        '                _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
        '            Catch gex As GretaEasyEccezione
        '                DM.RollbackTrans()
        '                _TrasparenzaResponse.Error = New [Error]
        '                _TrasparenzaResponse.Error.ErrorCode = gex.Type
        '                _TrasparenzaResponse.Error.ErrorDescription = gex.Message
        '            Catch ex As Exception
        '                DM.RollbackTrans()
        '                _TrasparenzaResponse.Error = New [Error]
        '                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
        '                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
        '            Finally
        '                DM.Dispose()
        '            End Try
        '        Else
        '            _TrasparenzaResponse.Error = New [Error]
        '            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
        '            _TrasparenzaResponse.Error.ErrorDescription = "Security token non allineato"
        '        End If
        '    Catch ex As AuthorizationException
        '        _TrasparenzaResponse.Error = New [Error]
        '        _TrasparenzaResponse.Error.ErrorCode = ex.ErrorCode
        '        _TrasparenzaResponse.Error.ErrorDescription = ex.Message
        '    End Try
        '    Return _TrasparenzaResponse
        'End Function

        Public Function TrasferimentoAllegati(image As Stream) As ServiceEntity.Response.Documenti.Trasparenza.SendFileResponse Implements ServiceInterface.ServicesApp.IServiceMIMEAllegati.TrasferimentoAllegati
            Dim _TrasparenzaResponse As New SendFileResponse
            LogEvent("Inizio Import Foto")
            Try
                Dim parser As New MultipartParser(image)
                If parser.Success Then
                    Dim _auth = New AuthorizationToken
                    _auth.SecurityToken = parser.SecurityToken
                    Dim _ManageAuth As New Utility.ManageAuthorizationToken(_auth, True)
                    LogEvent("Controllo Token Import foto")
                    If _ManageAuth.TokenConforme Then
                        Dim DM As New DataManager
                        Try
                            DM.BeginTrans()
                            Dim _DocumentoSA As SAEnt.Documento
                            Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                            If Not String.IsNullOrEmpty(parser.TipoModulo) AndAlso parser.TipoModulo.ToUpper = "sversamento".ToUpper Then
                                Dim IDSversamento As Integer = PraticaController.GetIdDaNumero(DM, parser.Protocollo)
                                _DocumentoSA = PraticaController.GetOggetto(DM, _ManageAuth.IDUtente, IDSversamento)
                                If DateDiff(DateInterval.Day, _DocumentoSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then _
                                    Throw New PermissionException("Permesso di scrittura negato perchè la Trasparenza che si sta tentando di modificare é più vecchia di 3 giorni")
                                DirectCast(_DocumentoSA, Pratica).CLO = InterventoPraticaController.GetInterventiPratica(DM, IDSversamento, TipoGenericoController.GetOggetto(DM, "CLO", TipoGenerico.TipiGenerici.Fornitore).ID)
                                Dim index As Integer = DirectCast(_DocumentoSA, Pratica).CLO.FindIndex(Function(f) f.Fornitore.ID.HasValue AndAlso f.Fornitore.ID = _Fornitore.ID)
                                If index = -1 Then _
                                    Throw New PermissionException("Clo non ha le credenziali a scrivere sun questo Sversamento!")
                                If GestioneOgetti.NothingOrMinValue(DirectCast(_DocumentoSA, SAEnt.Documenti.Pratica).DataAcquisizioneFoto) Then
                                    DirectCast(_DocumentoSA, SAEnt.Documenti.Pratica).DataAcquisizioneFoto = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                    PraticaController.Aggiorna(DM, _DocumentoSA)
                                End If
                                LogEvent("Sono Sversamento")
                            Else
                                LogEvent("Sono Trasparenza")
                                _DocumentoSA = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, parser.Protocollo)
                                If DateDiff(DateInterval.Day, _DocumentoSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then _
                                     Throw New PermissionException("Permesso di scrittura negato perchè la Trasparenza che si sta tentando di modificare é più vecchia di 3 giorni")
                                If _Fornitore.ID <> DirectCast(_DocumentoSA, Trasparenza).Operatore.Fornitore.ID Then _
                               Throw New PermissionException("Clo non ha le credenziali a scrivere sun questa Trasparenza!")

                            End If

                            Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(DM, _ManageAuth.IDUtente, _DocumentoSA.ID)
                            LogEvent("Fascicolo ottenuto")
                            Dim _Risorsa As New Risorsa

                            LogEvent("Il nome del file è " & parser.Filename)
                            _Risorsa.NomeFile = parser.Filename
                            _Risorsa.ByteData = parser.FileContents
                            Dim _Elem As New ElementoFascicolo
                            If Not String.IsNullOrEmpty(parser.TipoModulo) AndAlso parser.TipoModulo.ToUpper = "sversamento".ToUpper Then
                                _Elem.Chiave = "Allegati Sversamento"
                            Else
                                _Elem.Chiave = "Allegati Trasparenza"
                            End If

                            _Elem.Descrizione = _Risorsa.NomeFile
                            _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Elem.Risorsa = _Risorsa
                            _Elem.IDDatiDocumento = _DocumentoSA.ID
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
                        Catch ex As CDGGenericException
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = ex.ErrorCode
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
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
                Dim stream As New IO.StreamWriter("C:\appfolder\NuovaSA\tablet.saservices.test\ServizioTrasparenza.log", True)
                stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
                stream.WriteLine(message)
                stream.WriteLine("")
                stream.Close()
            Catch ex As Exception

            End Try

        End Sub

        Private Function ReadFully(input As Stream) As Byte()

            Using ms As New MemoryStream()
                input.CopyTo(ms)
                Return ms.ToArray()
            End Using
        End Function
    End Class

End Namespace