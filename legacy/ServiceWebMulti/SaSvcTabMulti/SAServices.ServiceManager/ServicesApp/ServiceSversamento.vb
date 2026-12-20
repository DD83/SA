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
Imports SAServices.ServiceEntity.Response.Documenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAServices.ServiceEntity.Response.Documenti.Pratica
Imports SAApplication.Controller.Documenti.Componenti

Namespace ServicesApp
    Public Class ServiceSversamento
        Inherits ServiceBase
        Implements IServiceSversamento

        Public Enum Actions
            Insert
            GetItem
            Update
            Delete
        End Enum


        Public Function ControlliForm(ByVal _Sversamento As ServEnt.Documenti.Pratica) As List(Of FormError)
            Dim _List As New List(Of FormError)
            Dim _LastDataOperazione As Date? = Nothing
            If _Sversamento.ID.HasValue Then _LastDataOperazione = DocumentoController.getDataOperazione(_Sversamento.ID.Value)
            If _LastDataOperazione.HasValue AndAlso _Sversamento.DataOperazione < _LastDataOperazione Then
                _List.Add(New FormError(FormError.EorrCodes.CONCURRENCY_ERROR, "Errore questo oggetto è già sta salvato da un'altro utente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If String.IsNullOrEmpty(_Sversamento.Protocollo) Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire il protocollo dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If Not _Sversamento.DataIncidente.HasValue Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la data dell'incidente!", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If _Sversamento.ListaVeicoli IsNot Nothing OrElse _Sversamento.ListaVeicoli.Count > 0 Then


                If _Sversamento.ListaVeicoli.FindIndex(Function(_Ve) String.IsNullOrEmpty(_Ve.Targa)) > -1 Then
                    _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore uno dei veicoli non ha la targa settata!", FormError.EorrSeverity.FORM_ERROR))
                    Return _List
                End If

                'If _Sversamento.ListaVeicoli.FindIndex(Function(_Ve) Not _Ve.IDAssicurazione.HasValue) > -1 Then
                '    _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario selezionare l'assicurazione del Veicolo inserito", FormError.EorrSeverity.FORM_ERROR))
                '    Return _List
                'End If
            ElseIf _Sversamento.VeicoliNonPresenti = True Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire i veicoli coinvolti!", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            Return _List
        End Function

#Region "Override"

        Public Overrides Function CreateServEnt() As Entity.Base.EntityBase

            Return New ServEnt.Documenti.Pratica

        End Function

        Public Overrides Function CreateConverter() As Converter.IConverter

            Return New PraticaConverter


        End Function

        Public Overrides Function CreateGreta() As SAApplication.Oggetti.IOggetto

            Return New SAEnt.Documenti.Pratica

        End Function

#End Region


        Private Sub LogEvent(ByVal message As String)
            Try
                Dim stream As New IO.StreamWriter("C:\TEMP\ServizioTrasparenza.log", True)
                stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
                stream.WriteLine(message)
                stream.WriteLine("")
                stream.Close()
            Catch ex As Exception

            End Try

        End Sub

        Public Function SettaArrivoSulPosto(_sversamentoSettaArrivoRequest As ServiceEntity.Request.Documenti.ModuloSettaArrivoRequest) As ServiceEntity.Response.Documenti.ModuloSettaArrivoResponse Implements ServiceInterface.ServicesApp.IServiceSversamento.SettaArrivoSulPosto
            Dim _TrasparenzaResponse As New ModuloSettaArrivoResponse
            Try

                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_sversamentoSettaArrivoRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try

                        'Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                        Try
                            DM.BeginTrans()
                            '   DMCross.BeginTrans()
                            LogEvent("Inizio Import Arrivo Sversamento n° " & _sversamentoSettaArrivoRequest.Protocollo)
                            ' Dim _PraticaDto As New Dto.Documenti.PraticaDto(DMCross)
                            Dim IDSversamento As Integer = PraticaController.GetIdDaNumero(DM, _sversamentoSettaArrivoRequest.Protocollo)
                            Dim _PraticaSA As SAEnt.Documenti.Pratica = PraticaController.GetOggetto(DM, _ManageAuth.IDUtente, IDSversamento)
                            LogEvent("La get su SA è eseguita con successo")
                            If DateDiff(DateInterval.Day, _PraticaSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then _
                                        Throw New PermissionException("Permesso di scrittura negato perchè lo Sversamento che si sta tentando di modificare é più vecchia di 3 giorni")

                            ' If _PraticaSA.Stato = "Aperta" Then
                            Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                            _PraticaSA.CLO = InterventoPraticaController.GetInterventiPratica(DM, IDSversamento, TipoGenericoController.GetOggetto(DM, "CLO", TipoGenerico.TipiGenerici.Fornitore).ID)
                            _PraticaSA.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _PraticaSA.IDUtenteOperazione = _ManageAuth.IDUtente
                            LogEvent("L'Update su cross è andato a buon fine")
                            Dim index As Integer = -1
                            If _PraticaSA.CLO Is Nothing Then _
                                _PraticaSA.CLO = New List(Of InterventoPratica)
                            index = _PraticaSA.CLO.FindIndex(Function(f) f.Fornitore.ID.HasValue AndAlso f.Fornitore.ID = _Fornitore.ID)
                            If index > -1 Then
                                _PraticaSA.CLO(index).DataArrivo = _sversamentoSettaArrivoRequest.DataArrivo
                                _PraticaSA.CLO(index).Latitudine = _sversamentoSettaArrivoRequest.Latitudine
                                _PraticaSA.CLO(index).Longitudine = _sversamentoSettaArrivoRequest.Longitudine
                            Else
                                Throw New PermissionException("Clo non ha le credenziali a scrivere sun questo Sversamento!")
                                'Dim CLO As New InterventoPratica
                                'CLO.Fornitore.ID = _Fornitore.ID
                                'CLO.DataArrivo = _sversamentoSettaArrivoRequest.DataArrivo
                                '_PraticaSA.CLO.Add(CLO)
                            End If
                            _PraticaSA = PraticaController.Aggiorna(DM, _PraticaSA)
                            LogEvent("Aggiorna Sversamento a buon fine")
                            DM.CommitTrans()
                            'DMCross.CommitTrans()
                            'Else
                            '    _TrasparenzaResponse.Error = New [Error]
                            '    _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                            '    _TrasparenzaResponse.Error.ErrorDescription = "Documento Sversamento non aggiornabile poichè ha superato il primo step di validazione"
                            'End If
                        Catch _authex As AuthorizationException
                            ' DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                            _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                        Catch gex As GretaEasyEccezione
                            LogEvent(gex.Message)
                            '   DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            If gex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                                If _TrasparenzaResponse.FormErrors Is Nothing Then _TrasparenzaResponse.FormErrors = New List(Of FormError)
                                _TrasparenzaResponse.FormErrors.Add(New FormError(FormError.EorrCodes.DUPLICATE_ERROR, gex.Message, FormError.EorrSeverity.FORM_ERROR))
                            Else
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = gex.Type
                                _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                            End If
                        Catch ex As CDGGenericException
                            '  DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = ex.ErrorCode
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                        Catch ex As Exception
                            'DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            LogEvent(ex.Message)
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                        Finally
                            '  DMCross.Dispose()
                        End Try


                    Catch ex As Exception
                        _TrasparenzaResponse.Error = New [Error]
                        LogEvent(ex.Message)
                        _TrasparenzaResponse.Error.ErrorCode = 1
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
                LogEvent(ex.Message)
                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _TrasparenzaResponse
        End Function

        Public Function SettaTermineChiamata(_sversamentoSettaArrivoRequest As ServiceEntity.Request.Documenti.ModuloSettaArrivoRequest) As ServiceEntity.Response.Documenti.ModuloSettaArrivoResponse Implements ServiceInterface.ServicesApp.IServiceSversamento.SettaTermineChiamata
            Dim _TrasparenzaResponse As New ModuloSettaArrivoResponse
            Try

                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_sversamentoSettaArrivoRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try

                        'Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                        Try
                            DM.BeginTrans()
                            '    DMCross.BeginTrans()
                            LogEvent("Inizio Import Termine Sversamento n° " & _sversamentoSettaArrivoRequest.Protocollo)
                            '     Dim _PraticaDto As New Dto.Documenti.PraticaDto(DMCross)
                            Dim IDSversamento As Integer = PraticaController.GetIdDaNumero(DM, _sversamentoSettaArrivoRequest.Protocollo)
                            Dim _PraticaSA As SAEnt.Documenti.Pratica = PraticaController.GetOggetto(DM, _ManageAuth.IDUtente, IDSversamento)
                            LogEvent("La get su SA è eseguita con successo")
                            If DateDiff(DateInterval.Day, _PraticaSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then _
                                        Throw New PermissionException("Permesso di scrittura negato perchè lo Sversamento che si sta tentando di modificare é più vecchia di 3 giorni")

                            ' If _PraticaSA.Stato = "Aperta" Then
                            Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                            _PraticaSA.CLO = InterventoPraticaController.GetInterventiPratica(DM, IDSversamento, TipoGenericoController.GetOggetto(DM, "CLO", TipoGenerico.TipiGenerici.Fornitore).ID)
                            _PraticaSA.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _PraticaSA.IDUtenteOperazione = _ManageAuth.IDUtente
                            LogEvent("L'Update su cross è andato a buon fine")
                            Dim index As Integer = -1
                            If _PraticaSA.CLO Is Nothing Then _
                                _PraticaSA.CLO = New List(Of InterventoPratica)
                            index = _PraticaSA.CLO.FindIndex(Function(f) f.Fornitore.ID.HasValue AndAlso f.Fornitore.ID = _Fornitore.ID)
                            If index > -1 Then
                                _PraticaSA.CLO(index).DataTermineLavori = _sversamentoSettaArrivoRequest.DataArrivo
                                _PraticaSA.CLO(index).LatitudineTermine = _sversamentoSettaArrivoRequest.Latitudine
                                _PraticaSA.CLO(index).LongitudineTermine = _sversamentoSettaArrivoRequest.Longitudine
                            Else
                                Throw New PermissionException("Clo non ha le credenziali a scrivere sun questo Sversamento!")
                                'Dim CLO As New InterventoPratica
                                'CLO.Fornitore.ID = _Fornitore.ID
                                'CLO.DataArrivo = _sversamentoSettaArrivoRequest.DataArrivo
                                '_PraticaSA.CLO.Add(CLO)
                            End If
                            _PraticaSA = PraticaController.Aggiorna(DM, _PraticaSA)
                            LogEvent("Aggiorna Sversamento a buon fine")
                            DM.CommitTrans()
                            '    DMCross.CommitTrans()
                            'Else
                            '_TrasparenzaResponse.Error = New [Error]
                            '_TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                            '_TrasparenzaResponse.Error.ErrorDescription = "Documento Sversamento non aggiornabile poichè ha superato il primo step di validazione"
                            'End If
                        Catch _authex As AuthorizationException
                            '   DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                            _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                        Catch gex As GretaEasyEccezione
                            LogEvent(gex.Message)
                            '   DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            If gex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                                If _TrasparenzaResponse.FormErrors Is Nothing Then _TrasparenzaResponse.FormErrors = New List(Of FormError)
                                _TrasparenzaResponse.FormErrors.Add(New FormError(FormError.EorrCodes.DUPLICATE_ERROR, gex.Message, FormError.EorrSeverity.FORM_ERROR))
                            Else
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = gex.Type
                                _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                            End If
                        Catch ex As CDGGenericException
                            '  DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = ex.ErrorCode
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                        Catch ex As Exception
                            '  DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            LogEvent(ex.Message)
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                        Finally
                            '  DMCross.Dispose()
                        End Try


                    Catch ex As Exception
                        _TrasparenzaResponse.Error = New [Error]
                        LogEvent(ex.Message)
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
                LogEvent(ex.Message)
                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _TrasparenzaResponse
        End Function

        Public Function SversamentoGet(_sversamentoGetRequest As ServiceEntity.Request.Documenti.Pratica.PraticaGetRequest) As ServiceEntity.Response.Documenti.Pratica.PraticaGetResponse Implements ServiceInterface.ServicesApp.IServiceSversamento.SversamentoGet
            Dim _PraticaResponse As New PraticaGetResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_sversamentoGetRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    'Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                    Try
                        If _sversamentoGetRequest.IDPratica.HasValue Then
                            Dim _Pratica As SAEnt.Documenti.Pratica
                            _Pratica = PraticaController.GetOggetto(DM, _ManageAuth.IDUtente, _sversamentoGetRequest.IDPratica)
                            _Pratica.Veicoli = VeicoloController.GetVeicoliPratica(DM, _Pratica.ID)
                            _PraticaResponse.Pratica = DirectCast(Me.ExportEntity(_Pratica), SAServices.Entity.Model.Documenti.Pratica)
                            If _Pratica.Veicoli IsNot Nothing AndAlso _Pratica.Veicoli.Count > 0 Then
                                _PraticaResponse.Pratica.ListaVeicoli = New List(Of Entity.Model.Anagrafica.Veicolo)
                                For Each _VeicoloSA As Oggetti.Documenti.Componenti.Veicolo In _Pratica.Veicoli
                                    Dim _Veicolo As New Entity.Model.Anagrafica.Veicolo
                                    _Veicolo.Modello = _VeicoloSA.Modello.DescrizioneTipo
                                    _Veicolo.Marca = _VeicoloSA.Marca.DescrizioneTipo
                                    _Veicolo.IdModello = _VeicoloSA.Modello.ID
                                    _Veicolo.IdMarca = _VeicoloSA.Marca.ID
                                    _Veicolo.Targa = _VeicoloSA.Targa
                                    _Veicolo.Assicurazione = _VeicoloSA.Assicurazione.Persona.Denominazione
                                    _Veicolo.IDAssicurazione = _VeicoloSA.Assicurazione.ID
                                    _Veicolo.TipoMezzo.ID = _VeicoloSA.TipoMezzo.ID
                                    _Veicolo.TipoMezzo.IDTipoVeicolo = _VeicoloSA.TipoVeicolo.ID
                                    _Veicolo.TipoMezzo.Descrizione = _VeicoloSA.TipoVeicolo.DescrizioneTipo
                                    _PraticaResponse.Pratica.ListaVeicoli.Add(_Veicolo)
                                Next
                            End If
                            _Pratica = Nothing
                        Else
                            _PraticaResponse.Error = New [Error]
                            _PraticaResponse.Error.ErrorCode = [Error].EorrCodes.IRREGULAR_PROPERTY
                            _PraticaResponse.Error.ErrorDescription = "IDUtente inviato non valido"
                        End If
                    Catch _authex As AuthorizationException
                        _PraticaResponse.Error = New [Error]
                        _PraticaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                        _PraticaResponse.Error.ErrorDescription = _authex.Message
                    Catch gex As GretaEasyEccezione
                        _PraticaResponse.Error = New [Error]
                        _PraticaResponse.Error.ErrorCode = gex.Type
                        _PraticaResponse.Error.ErrorDescription = gex.Message
                    Catch ex As CDGGenericException
                        '   DMCross.RollbackTrans()
                        DM.RollbackTrans()
                        _PraticaResponse.Error = New [Error]
                        _PraticaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                        _PraticaResponse.Error.ErrorDescription = ex.Message
                    Catch ex As Exception
                        _PraticaResponse.Error = New [Error]
                        _PraticaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                        _PraticaResponse.Error.ErrorDescription = ex.Message
                    Finally
                        DM.Dispose()
                        '   DMCross.Dispose()
                    End Try
                Else
                    _PraticaResponse.Error = New [Error]
                    _PraticaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _PraticaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _PraticaResponse.Error = New [Error]
                _PraticaResponse.Error.ErrorCode = ex.ErrorCode
                _PraticaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _PraticaResponse
        End Function

        Public Function SversamentoUpdate(_sversamentoUpdateRequest As ServiceEntity.Request.Documenti.Pratica.PraticaUpdateRequest) As ServiceEntity.Response.Documenti.Pratica.PraticaUpdateResponse Implements ServiceInterface.ServicesApp.IServiceSversamento.SversamentoUpdate
            Dim _SversamentoResponse As New PraticaUpdateResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_sversamentoUpdateRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        LogEvent("Inizio Import Sversamento n° " & _sversamentoUpdateRequest.Pratica.Protocollo)
                        _SversamentoResponse.FormErrors = ControlliForm(_sversamentoUpdateRequest.Pratica)

                        If _SversamentoResponse.FormErrors.Count = 0 Then
                            LogEvent("Controlli Superati")
                            _sversamentoUpdateRequest.Pratica.DataInserimento = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _sversamentoUpdateRequest.Pratica.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _sversamentoUpdateRequest.Pratica.IDUtenteInserimento = _ManageAuth.IDUtente
                            _sversamentoUpdateRequest.Pratica.IDUtenteOperatore = _ManageAuth.IDUtente

                            '       Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                            Try
                                DM.BeginTrans()
                                '           DMCross.BeginTrans()
                                Dim IDSversamento As Integer = PraticaController.GetIdDaNumero(DM, _sversamentoUpdateRequest.Pratica.Protocollo)
                                Dim _SversamentoSA As SAEnt.Documenti.Pratica = PraticaController.GetOggetto(DM, _ManageAuth.IDUtente, IDSversamento)
                                If _SversamentoSA.Stato = "Aperta" Then
                                    LogEvent("Pratica aperta")
                                    If DateDiff(DateInterval.Day, _SversamentoSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then
                                        LogEvent("Scrittura negata più vecchia di 3 giorni.")
                                        Throw New PermissionException("Permesso di scrittura negato perchè lo Sversamento che si sta tentando di modificare é più vecchia di 3 giorni")
                                    End If

                                    LogEvent("Aggiorna Trasparenza a buon fine n° " & _SversamentoSA.Numero)
                                    Dim _converter As New PraticaConverter
                                    _SversamentoSA = DirectCast(_converter.ImportEntity(_sversamentoUpdateRequest.Pratica, _SversamentoSA), SAEnt.Documenti.Pratica)
                                    Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                                    _SversamentoSA.CLO = InterventoPraticaController.GetInterventiPratica(DM, IDSversamento, TipoGenericoController.GetOggetto(DM, "CLO", TipoGenerico.TipiGenerici.Fornitore).ID)
                                    _SversamentoSA.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                    _SversamentoSA.DataAcquisizioneVerbale = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                    _SversamentoSA.IDUtenteOperazione = _ManageAuth.IDUtente
                                    _SversamentoSA.Versione = _sversamentoUpdateRequest.Pratica.Versione
                                    _SversamentoSA.Meteo.ID = _sversamentoUpdateRequest.Pratica.IDMeteo
                                    _SversamentoSA.Meteo.DescrizioneTipo = _sversamentoUpdateRequest.Pratica.Meteo
                                    _SversamentoSA.FondoStradale.ID = _sversamentoUpdateRequest.Pratica.IDFondoStradale
                                    _SversamentoSA.FondoStradale.DescrizioneTipo = _sversamentoUpdateRequest.Pratica.FondoStradale
                                    _SversamentoSA.Tariffari = TariffarioController.GetTariffari(DM, _SversamentoSA.ID, Tariffario.Tipologie.Pratica)
                                    _SversamentoSA.TestoComuneCorpoInLoco = _sversamentoUpdateRequest.Pratica.ComuneCorpoInLoco
                                    _SversamentoSA.TestoCorpoInLoco = _sversamentoUpdateRequest.Pratica.CorpoInLoco
                                    _SversamentoSA.TestoComuneCorpoVerbale = _sversamentoUpdateRequest.Pratica.ComuneCorpoVerbaleIntegrale
                                    _SversamentoSA.TestoCorpoVerbale = _sversamentoUpdateRequest.Pratica.CorpoVerbaleIntegrale
                                    _SversamentoSA.VeicoliNonPresentiFFOO = _sversamentoUpdateRequest.Pratica.VeicoliNonPresenti
                                    _SversamentoSA.VeicoliIgnoti = _sversamentoUpdateRequest.Pratica.VeicoliIgnoti
                                    _SversamentoSA.FotoNonPermesse = _sversamentoUpdateRequest.Pratica.FotoNonPermesse
                                    _SversamentoSA.Zona.Indirizzo = _sversamentoUpdateRequest.Pratica.IndirizzoIncidente
                                    _SversamentoSA.IndirizzoIncidente = _sversamentoUpdateRequest.Pratica.IndirizzoIncidente
                                    _SversamentoSA.CompilataDaModulo = True
                                    _SversamentoSA.IDCasualitaIncidente = _sversamentoUpdateRequest.Pratica.IDCasualitaIncidente

                                    Dim _Stato As TipoGenerico = Nothing
                                    If Not _sversamentoUpdateRequest.Pratica.Annullare.HasValue OrElse _
                                        Not _sversamentoUpdateRequest.Pratica.Annullare Then
                                        _Stato = TipoGenericoController.GetStato(DM, 1, "7")
                                    Else
                                        _Stato = TipoGenericoController.GetStato(DM, 1, "5")
                                    End If
                                    _SversamentoSA.IDStato = _Stato.ID
                                    _SversamentoSA.Stato = _Stato.DescrizioneTipo
                                    Dim _Tariffario As Tariffario = _SversamentoSA.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "C")
                                    If _Tariffario IsNot Nothing Then _
                                        _Tariffario.Valore = _sversamentoUpdateRequest.Pratica.Chiazza
                                    _Tariffario = _SversamentoSA.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "S")
                                    If _Tariffario IsNot Nothing Then _
                                        _Tariffario.Valore = _sversamentoUpdateRequest.Pratica.Striscia
                                    _Tariffario = _SversamentoSA.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "D")
                                    If _Tariffario IsNot Nothing Then _
                                    _Tariffario.Valore = _sversamentoUpdateRequest.Pratica.Detriti

                                    LogEvent("L'Update su cross è andato a buon fine")
                                    Dim index As Integer = -1
                                    If _SversamentoSA.CLO Is Nothing Then _
                                        _SversamentoSA.CLO = New List(Of InterventoPratica)
                                    index = _SversamentoSA.CLO.FindIndex(Function(f) f.Fornitore.ID.HasValue AndAlso f.Fornitore.ID = _Fornitore.ID)
                                    Dim CLO As InterventoPratica = Nothing
                                    If index > -1 Then
                                        CLO = _SversamentoSA.CLO(index)
                                    Else
                                        Throw New PermissionException("Clo non ha le credenziali a scrivere sun questo Sversamento!")
                                        ' CLO = New InterventoPratica
                                        'CLO.Fornitore = _Fornitore
                                    End If
                                    CLO.CompilatoreModulo = _sversamentoUpdateRequest.Pratica.CompilatoreModulo
                                    '  CLO.DataArrivo = _sversamentoUpdateRequest.Pratica.DataArrivo
                                    'CLO.DataTermineLavori = _sversamentoUpdateRequest.Pratica.DataTermine
                                    'CLO.Latitudine = _sversamentoUpdateRequest.Pratica.LatRilevamento
                                    'CLO.Longitudine = _sversamentoUpdateRequest.Pratica.LngRilevamento
                                    'CLO.LatitudineTermine = _sversamentoUpdateRequest.Pratica.LatTermine
                                    'CLO.LongitudineTermine = _sversamentoUpdateRequest.Pratica.LngTermine
                                    If _sversamentoUpdateRequest.Pratica.LiquidiUsati.HasValue Then
                                        Dim _Tipoliq As TipoGenerico = TipoGenericoController.GetOggetto(DM, "HC", TipoGenerico.TipiGenerici.Materiale)
                                        Dim indexM As Integer = CLO.Materiali.FindIndex(Function(M) M.TipoMateriale.ID = _Tipoliq.ID)
                                        Dim _Liq As Materiale = Nothing
                                        If indexM = -1 Then
                                            _Liq = New Materiale
                                            _Liq.TipoMateriale = _Tipoliq
                                            _Liq.IDFornitore = _Fornitore.ID
                                        Else
                                            _Liq = CLO.Materiali(indexM)
                                        End If

                                        _Liq.ValoreScaricato = _sversamentoUpdateRequest.Pratica.LiquidiUsati
                                        If indexM = -1 Then _
                                            CLO.Materiali.Add(_Liq)
                                    End If
                                    If _sversamentoUpdateRequest.Pratica.rifiutiNonPericolosi IsNot Nothing Then
                                        If CLO.RifiutiNonPericolosi Is Nothing Then _
                                            CLO.RifiutiNonPericolosi = New List(Of Rifiuto)
                                        For Each _rif As SAServices.Entity.Model.Anagrafica.Rifiuto In _sversamentoUpdateRequest.Pratica.rifiutiNonPericolosi
                                            Dim _Rifiuto As Rifiuto = Nothing
                                            Dim indexR As Integer = CLO.RifiutiNonPericolosi.FindIndex(Function(R) R.TipoRifiuto.ID = _rif.IDRifiuto)
                                            If indexR = -1 Then
                                                _Rifiuto = New Rifiuto
                                                _Rifiuto.TipoRifiuto.ID = _rif.IDRifiuto
                                                _Rifiuto.Fornitore = _Fornitore
                                            Else
                                                _Rifiuto = CLO.RifiutiNonPericolosi(indexR)
                                            End If
                                            _Rifiuto.KgCaricati = _rif.Quantita
                                            If indexR = -1 Then _
                                            CLO.RifiutiNonPericolosi.Add(_Rifiuto)
                                        Next
                                    End If

                                    If _sversamentoUpdateRequest.Pratica.rifiutiPericolosi IsNot Nothing Then
                                        If CLO.RifiutiNonPericolosi Is Nothing Then _
                                            CLO.RifiutiNonPericolosi = New List(Of Rifiuto)
                                        For Each _rif As SAServices.Entity.Model.Anagrafica.Rifiuto In _sversamentoUpdateRequest.Pratica.rifiutiPericolosi
                                            Dim _Rifiuto As Rifiuto = Nothing
                                            Dim indexR As Integer = CLO.RifiutiPericolosi.FindIndex(Function(R) R.TipoRifiuto.ID = _rif.IDRifiuto)
                                            If indexR = -1 Then
                                                _Rifiuto = New Rifiuto
                                                _Rifiuto.TipoRifiuto.ID = _rif.IDRifiuto
                                                _Rifiuto.Fornitore = _Fornitore
                                            Else
                                                _Rifiuto = CLO.RifiutiPericolosi(indexR)
                                            End If
                                            _Rifiuto.KgCaricati = _rif.Quantita
                                            If indexR = -1 Then _
                                            CLO.RifiutiPericolosi.Add(_Rifiuto)
                                        Next
                                    End If
                                    CLO.Mezzo.ID = _sversamentoUpdateRequest.Pratica.IDVeicoloFornitore
                                    If index > -1 Then
                                        _SversamentoSA.CLO(index) = CLO
                                    Else
                                        _SversamentoSA.CLO.Add(CLO)
                                    End If


                                    If _sversamentoUpdateRequest.Pratica.ListaVeicoli IsNot Nothing Then
                                        LogEvent("Quantità veicoli importati n° " & _sversamentoUpdateRequest.Pratica.ListaVeicoli.Count)
                                        For Each _Veicolo As SAServices.Entity.Model.Anagrafica.Veicolo In _sversamentoUpdateRequest.Pratica.ListaVeicoli
                                            Dim Targa As String = _Veicolo.Targa
                                            index = _SversamentoSA.Veicoli.FindIndex(Function(Ve) Ve.Targa = Targa)
                                            If index = -1 Then
                                                Dim _VeicoloSA As New Oggetti.Documenti.Componenti.Veicolo
                                                LogEvent("Non ho tipo veicolo" & _Veicolo.Targa)
                                                If Not _Veicolo.TipoMezzo.ID.HasValue Then
                                                    LogEvent("Marca")
                                                    _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("AUTO")
                                                    'LogEvent("TipoVeicolo")
                                                    _VeicoloSA.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "AUTO", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                    LogEvent("MODELLO")
                                                    _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTA")

                                                Else
                                                    'LogEvent("Ho tipo veicolo " & _VeicTrasp.TipoMezzo.Descrizione)
                                                    _VeicoloSA.TipoVeicolo = New TipoGenerico(TipoGenerico.TipiGenerici.TipoVeicolo)
                                                    _VeicoloSA.TipoVeicolo.ID = _Veicolo.TipoMezzo.ID
                                                    _VeicoloSA.TipoVeicolo.DescrizioneTipo = _Veicolo.TipoMezzo.Descrizione
                                                    Select Case _Veicolo.TipoMezzo.Codice.ToUpper
                                                        Case "CICLO" : _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("CICLO")
                                                            _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTO")
                                                        Case "CARRO" : _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("CARRO")
                                                            _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTO")
                                                        Case "BICI" : _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("CICLO")
                                                            _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTO")
                                                        Case "MOTO" : _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("CICLO")
                                                            _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTO")
                                                        Case "SCOOTER" : _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("CICLO")
                                                            _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTO")
                                                        Case Else : _VeicoloSA.Marca = TipoGenericoController.GetMarcaVeicolo("AUTO")
                                                            _VeicoloSA.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Marca.ID, "SCONOSCIUTA")

                                                    End Select
                                                End If
                                                _VeicoloSA.Targa = _Veicolo.Targa
                                                _VeicoloSA.InParcheggio = _Veicolo.VeicoloInSosta
                                                _VeicoloSA.ForseCAI = _Veicolo.ForseCAI
                                                _VeicoloSA.MarcaTesto = _Veicolo.Marca
                                                _VeicoloSA.ModelloTesto = _Veicolo.Modello
                                                _VeicoloSA.Assicurazione = New Assicurazione
                                                _VeicoloSA.Assicurazione.Descrizione = _Veicolo.Assicurazione
                                                _VeicoloSA.Assicurazione.ID = _Veicolo.IDAssicurazione
                                                _SversamentoSA.Veicoli.Add(_VeicoloSA)
                                                index = _SversamentoSA.Veicoli.Count - 1
                                            End If
                                            Dim _Conv As New VeicoloConverter
                                            _SversamentoSA.Veicoli(index) = _Conv.ImportEntity(_Veicolo, _SversamentoSA.Veicoli(index))
                                            LogEvent("Veicolo salvato Targa " & _SversamentoSA.Veicoli(index).Targa)
                                        Next
                                    End If

                                    _SversamentoSA = PraticaController.Aggiorna(DM, _SversamentoSA)
                                    _sversamentoUpdateRequest.Pratica.ID = _SversamentoSA.ID
                                    '               Dim _PraticaDto As New Dto.Documenti.PraticaDto(DMCross)
                                    '            _PraticaDto.Insert(_sversamentoUpdateRequest.Pratica)
                                    DM.CommitTrans()
                                    ''                DMCross.CommitTrans()
                                Else
                                    LogEvent("Pratica chiusa")
                                    '_SversamentoResponse.Error = New [Error]
                                    '_SversamentoResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                                    '_SversamentoResponse.Error.ErrorDescription = "Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione"
                                End If
                            Catch _authex As AuthorizationException
                                '       DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                _SversamentoResponse.Error = New [Error]
                                _SversamentoResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                                _SversamentoResponse.Error.ErrorDescription = _authex.Message
                            Catch gex As GretaEasyEccezione
                                LogEvent(gex.Message)
                                '         DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                If gex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                                    If _SversamentoResponse.FormErrors Is Nothing Then _SversamentoResponse.FormErrors = New List(Of FormError)
                                    _SversamentoResponse.FormErrors.Add(New FormError(FormError.EorrCodes.DUPLICATE_ERROR, gex.Message, FormError.EorrSeverity.FORM_ERROR))
                                Else
                                    _SversamentoResponse.Error = New [Error]
                                    _SversamentoResponse.Error.ErrorCode = gex.Type
                                    _SversamentoResponse.Error.ErrorDescription = gex.Message
                                End If
                            Catch ex As CDGGenericException
                                '        DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                _SversamentoResponse.Error = New [Error]
                                _SversamentoResponse.Error.ErrorCode = ex.ErrorCode
                                _SversamentoResponse.Error.ErrorDescription = ex.Message
                            Catch ex As Exception
                                '        DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                _SversamentoResponse.Error = New [Error]
                                LogEvent(ex.Message)
                                _SversamentoResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                                _SversamentoResponse.Error.ErrorDescription = ex.Message
                            Finally
                                '        DMCross.Dispose()
                            End Try
                        End If

                    Catch ex As Exception
                        _SversamentoResponse.Error = New [Error]
                        LogEvent(ex.Message)
                        _SversamentoResponse.Error.ErrorCode = 1
                        _SversamentoResponse.Error.ErrorDescription = ex.Message
                    Finally
                        DM.Dispose()
                    End Try
                Else
                    _SversamentoResponse.Error = New [Error]
                    _SversamentoResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _SversamentoResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _SversamentoResponse.Error = New [Error]
                _SversamentoResponse.Error.ErrorCode = ex.ErrorCode
                LogEvent(ex.Message)
                _SversamentoResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _SversamentoResponse
        End Function
    End Class
End Namespace
