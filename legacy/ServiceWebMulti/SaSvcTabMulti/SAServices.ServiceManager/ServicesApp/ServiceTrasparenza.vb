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

Namespace ServicesApp
    Public Class ServiceTrasparenza
        Inherits ServiceBase
        Implements IServiceTrasparenza






        Public Enum Actions
            Insert
            GetItem
            Update
            Delete
        End Enum


        Public Function ControlliForm(ByVal _Trasparenza As ServEnt.Documenti.ModuloTrasparenza, ByVal ScatolaNera As Boolean, ByVal _Actions As ServiceTrasparenza.Actions) As List(Of FormError)
            Dim _List As New List(Of FormError)
            Dim _LastDataOperazione As Date? = Nothing
            If _Trasparenza.ID.HasValue Then _LastDataOperazione = DocumentoController.getDataOperazione(_Trasparenza.ID.Value)
            If _LastDataOperazione.HasValue AndAlso _Trasparenza.DataOperazione < _LastDataOperazione Then
                _List.Add(New FormError(FormError.EorrCodes.CONCURRENCY_ERROR, "Errore questo oggetto è già sta salvato da un'altro utente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If String.IsNullOrEmpty(_Trasparenza.Protocollo) And _Actions = Actions.Update Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire il protocollo dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If Not _Trasparenza.DataIncidente.HasValue And _Actions <> Actions.Update Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la data dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If ScatolaNera And (_Trasparenza.Latitudine Is Nothing OrElse _Trasparenza.Latitudine = -1) And _Actions <> Actions.Update Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la latitudine del luogo dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If ScatolaNera And (_Trasparenza.Longitudine Is Nothing OrElse _Trasparenza.Longitudine = -1) And _Actions <> Actions.Update Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la longitudine del luogo dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If



            If _Trasparenza.ListaVeicoliTrasparenza IsNot Nothing AndAlso _Trasparenza.ListaVeicoliTrasparenza.Count > 0 Then


                If _Trasparenza.ListaVeicoliTrasparenza.FindIndex(Function(_Ve) _Ve.ListaElementiDanneggiati IsNot Nothing AndAlso _Ve.ListaElementiDanneggiati.FindIndex(Function(_Ele) String.IsNullOrEmpty(_Ele.CodiceElemento) OrElse String.IsNullOrEmpty(_Ele.GradoDanno)) > -1) > -1 Then
                    _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore uno degli elementi danneggiati inseriti non è valido", FormError.EorrSeverity.FORM_ERROR))
                    Return _List
                End If
                If _Trasparenza.ListaVeicoliTrasparenza.FindIndex(Function(_Ve) _Ve.Veicolo Is Nothing OrElse String.IsNullOrEmpty(_Ve.Veicolo.Targa)) > -1 Then
                    _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario selezionare la targa del Veicolo inserito", FormError.EorrSeverity.FORM_ERROR))
                    Return _List
                End If
            End If

            Return _List
        End Function
        Public Function ControlliForm(ByVal _Trasparenza As ServiceEntity.Request.Documenti.Trasparenza.TrasparenzaInsertRequest) As List(Of FormError)
            Dim _List As New List(Of FormError)

            If Not _Trasparenza.DataIncidente.HasValue Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la data dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If (_Trasparenza.Latitudine Is Nothing OrElse _Trasparenza.Latitudine = -1) Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la latitudine del luogo dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If

            If (_Trasparenza.Longitudine Is Nothing OrElse _Trasparenza.Longitudine = -1) Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire la longitudine del luogo dell'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If
            If (String.IsNullOrEmpty(_Trasparenza.CodiceScatola)) Then
                _List.Add(New FormError(FormError.EorrCodes.REQUIRED_FIELD, "Errore è necessario inserire il codice della scatola relativa all'incidente", FormError.EorrSeverity.FORM_ERROR))
                Return _List
            End If
            Return _List
        End Function



        Public Function TrasparenzaeGet(ByVal _TrasparenzaGetRequest As ServiceTrasparenzaGetRequest) As ServiceTrasparenzaGetResponse Implements ServiceInterface.ServicesApp.IServiceTrasparenza.TrasparenzaGet
            Dim _TrasparenzaResponse As New ServiceTrasparenzaGetResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_TrasparenzaGetRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    '   Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                    Try
                        If _TrasparenzaGetRequest.IDTrasparenza.HasValue Or Not String.IsNullOrEmpty(_TrasparenzaGetRequest.Protocollo) Then
                            Dim _Trasparenza As SAEnt.Documenti.Trasparenza
                            _Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, If(_TrasparenzaGetRequest.IDTrasparenza.HasValue, _TrasparenzaGetRequest.IDTrasparenza, _TrasparenzaGetRequest.Protocollo))

                            _TrasparenzaResponse.Trasparenza = DirectCast(Me.ExportEntity(_Trasparenza), SAServices.Entity.Model.Documenti.ModuloTrasparenza)
                            _TrasparenzaResponse.Trasparenza.TipoChiamante = _Trasparenza.Chiamante.TipoChiamante.DescrizioneTipo
                            If (_Trasparenza.Chiamante.Persona IsNot Nothing AndAlso _Trasparenza.Chiamante.Persona.ID.HasValue) Then
                                Dim chiamante As Fornitore = FornitoreController.getOggettoDaUtente(_Trasparenza.Chiamante.Persona.ID)
                                _TrasparenzaResponse.Trasparenza.CorpoInLoco = chiamante.Persona.Denominazione
                                _TrasparenzaResponse.Trasparenza.IndirizzoChiamante = chiamante.Persona.IndirizzoResidenza.Indirizzo
                            End If
                            If _Trasparenza.Veicoli IsNot Nothing AndAlso _Trasparenza.Veicoli.Count > 0 Then
                                _TrasparenzaResponse.Trasparenza.ListaVeicoliTrasparenza = New List(Of Entity.Model.ComponentiDocumenti.VeicoloTrasparenza)
                                For Each _VeicoloSA As Oggetti.Documenti.Componenti.VeicoloTrasparenza In _Trasparenza.Veicoli
                                    Dim _Veicolo As New Entity.Model.ComponentiDocumenti.VeicoloTrasparenza
                                    _Veicolo.Veicolo = New Entity.Model.Anagrafica.Veicolo
                                    _Veicolo.Veicolo.Modello = _VeicoloSA.Veicolo.Modello.DescrizioneTipo
                                    _Veicolo.Veicolo.Marca = _VeicoloSA.Veicolo.Marca.DescrizioneTipo
                                    _Veicolo.Veicolo.IdModello = _VeicoloSA.Veicolo.Modello.ID
                                    _Veicolo.Veicolo.IdMarca = _VeicoloSA.Veicolo.Marca.ID
                                    _Veicolo.Veicolo.Targa = _VeicoloSA.Veicolo.Targa
                                    _Veicolo.Veicolo.Assicurazione = _VeicoloSA.Veicolo.Assicurazione.Persona.Denominazione
                                    _Veicolo.Veicolo.IDAssicurazione = _VeicoloSA.Veicolo.Assicurazione.ID
                                    _Veicolo.Veicolo.TipoMezzo.ID = _VeicoloSA.Veicolo.TipoMezzo.ID
                                    _Veicolo.Veicolo.TipoMezzo.IDTipoVeicolo = _VeicoloSA.Veicolo.TipoVeicolo.ID
                                    _Veicolo.Veicolo.TipoMezzo.Descrizione = _VeicoloSA.Veicolo.TipoVeicolo.DescrizioneTipo
                                    _TrasparenzaResponse.Trasparenza.ListaVeicoliTrasparenza.Add(_Veicolo)
                                Next
                            End If

                            _TrasparenzaResponse.Trasparenza.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Trasparenza = Nothing

                        Else
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.IRREGULAR_PROPERTY
                            _TrasparenzaResponse.Error.ErrorDescription = "IDTrasparenza o Protocollo inviato non valido"
                        End If
                    Catch _authex As AuthorizationException
                        _TrasparenzaResponse.Error = New [Error]
                        _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                        _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                    Catch gex As GretaEasyEccezione
                        _TrasparenzaResponse.Error = New [Error]
                        _TrasparenzaResponse.Error.ErrorCode = gex.Type
                        _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                    Catch ex As Exception
                        _TrasparenzaResponse.Error = New [Error]
                        _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                        _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                    Finally
                        DM.Dispose()
                        '        DMCross.Dispose()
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



        Public Function TrasparenzaUpdate(ByVal _TrasparenzaUpdateRequets As ServiceEntity.Request.Documenti.Trasparenza.ServiceTrasparenzaUpdateRequest) As ServiceEntity.Response.Documenti.Trasparenza.ServiceTrasparenzaUpdateResponse Implements ServiceInterface.ServicesApp.IServiceTrasparenza.TrasparenzaUpdate
            Dim _TrasparenzaResponse As New ServiceTrasparenzaUpdateResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_TrasparenzaUpdateRequets.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        LogEvent("Inizio Import Trasparenza n° " & _TrasparenzaUpdateRequets.ModuloTrasparenza.Protocollo)
                        _TrasparenzaResponse.FormErrors = ControlliForm(_TrasparenzaUpdateRequets.ModuloTrasparenza, False, Actions.Update)

                        If _TrasparenzaResponse.FormErrors.Count = 0 Then
                            LogEvent("Controlli Superati")
                            _TrasparenzaUpdateRequets.ModuloTrasparenza.DataInserimento = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _TrasparenzaUpdateRequets.ModuloTrasparenza.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _TrasparenzaUpdateRequets.ModuloTrasparenza.IDUtenteInserimento = _ManageAuth.IDUtente
                            _TrasparenzaUpdateRequets.ModuloTrasparenza.IDUtenteOperatore = _ManageAuth.IDUtente
                            '      Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                            Try
                                DM.BeginTrans()
                                '        DMCross.BeginTrans()
                                '          Dim _TrasparenzaDto As New Dto.Documenti.TrasparenzaDto(DMCross)
                                Dim _TrasparenzaSA As SAEnt.Documenti.Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, _TrasparenzaUpdateRequets.ModuloTrasparenza.Protocollo)
                                If _TrasparenzaSA.Stato = "Inserido" OrElse _TrasparenzaSA.Stato = "Inserito da Scatola Nera" OrElse _TrasparenzaSA.Stato = "Dati ricevuti" Then
                                    If DateDiff(DateInterval.Day, _TrasparenzaSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then _
                                       Throw New PermissionException("Permesso di scrittura negato perchè la Trasparenza che si sta tentando di modificare é più vecchia di 3 giorni")
                                    Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                                    If _Fornitore.ID <> _TrasparenzaSA.Operatore.Fornitore.ID Then _
                                         Throw New PermissionException("Clo non ha le credenziali a scrivere sun questa Trasparenza!")
                                    _TrasparenzaUpdateRequets.ModuloTrasparenza.IDDatiDocumento = _TrasparenzaSA.ID
                                    _TrasparenzaUpdateRequets.ModuloTrasparenza.DataInserimento = _TrasparenzaSA.DataCreazione
                                    _TrasparenzaUpdateRequets.ModuloTrasparenza.DataIncidente = _TrasparenzaSA.DataIncidente
                                    '_TrasparenzaDto.Update(_TrasparenzaUpdateRequets.ModuloTrasparenza)
                                    LogEvent("L'Update su cross è andato a buon fine per la Trasparenza n° " & _TrasparenzaUpdateRequets.ModuloTrasparenza.Protocollo)
                                    If _TrasparenzaUpdateRequets.ModuloTrasparenza.ListaVeicoliTrasparenza IsNot Nothing Then
                                        LogEvent("Quantità veicoli importati n° " & _TrasparenzaUpdateRequets.ModuloTrasparenza.ListaVeicoliTrasparenza.Count)
                                        For Each _VeicTrasp As Entity.Model.ComponentiDocumenti.VeicoloTrasparenza In _TrasparenzaUpdateRequets.ModuloTrasparenza.ListaVeicoliTrasparenza
                                            Dim Targa As String = _VeicTrasp.Veicolo.Targa
                                            Dim index As Integer = _TrasparenzaSA.Veicoli.FindIndex(Function(Ve) Ve.Veicolo.Targa = Targa)
                                            If index = -1 Then
                                                Dim _VeicoloSA As New Oggetti.Documenti.Componenti.VeicoloTrasparenza
                                                LogEvent("Non ho tipo veicolo" & _VeicoloSA.Veicolo.Targa)
                                                If _VeicTrasp.Veicolo Is Nothing OrElse Not _VeicTrasp.Veicolo.TipoMezzo.ID.HasValue Then
                                                    LogEvent("Marca")
                                                    _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTOVETTURA")
                                                    LogEvent("TipoVeicolo")
                                                    _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "AUTO", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                    LogEvent("MODELLO")
                                                    _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTA")
                                                    LogEvent("preso")
                                                Else
                                                    LogEvent("Ho tipo veicolo " & _VeicTrasp.Veicolo.TipoMezzo.Descrizione)
                                                    _VeicoloSA.Veicolo.TipoVeicolo = New TipoGenerico(TipoGenerico.TipiGenerici.TipoVeicolo)
                                                    _VeicoloSA.Veicolo.TipoVeicolo.ID = _VeicTrasp.Veicolo.TipoMezzo.ID
                                                    _VeicoloSA.Veicolo.TipoVeicolo.DescrizioneTipo = _VeicTrasp.Veicolo.TipoMezzo.Descrizione
                                                    Select Case _VeicTrasp.Veicolo.TipoMezzo.Descrizione.ToUpper
                                                        Case "CICLOMOTORE" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CICLOMOTORE")
                                                            _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                        Case "AUTOCARRO" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTOCARRO")
                                                            _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                        Case "BICICLETTA" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CICLOMOTORE")
                                                            _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                        Case "MOTOCICLETTA" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CICLOMOTORE")
                                                            _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                        Case "SCOOTER" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CICLOMOTORE")
                                                            _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                        Case Else : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTOVETTURA")
                                                            _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTA")

                                                    End Select
                                                End If
                                                _VeicoloSA.Veicolo.Targa = _VeicTrasp.Veicolo.Targa
                                                _VeicoloSA.Veicolo.Assicurazione = New Assicurazione
                                                _VeicoloSA.Veicolo.Assicurazione.Descrizione = _VeicTrasp.Veicolo.Assicurazione
                                                _VeicoloSA.Veicolo.Assicurazione.ID = _VeicTrasp.Veicolo.IDAssicurazione
                                                _TrasparenzaSA.Veicoli.Add(_VeicoloSA)
                                                index = _TrasparenzaSA.Veicoli.Count - 1
                                            End If
                                            Dim _Conv As New VeicoloTrasparenzaConverter
                                            _TrasparenzaSA.Veicoli(index) = _Conv.ImportEntity(_VeicTrasp, _TrasparenzaSA.Veicoli(index))
                                            LogEvent("Veicolo salvato Targa " & _TrasparenzaSA.Veicoli(index).Veicolo.Targa)
                                        Next
                                    End If
                                    _TrasparenzaSA.Versione = _TrasparenzaUpdateRequets.ModuloTrasparenza.Versione
                                    _TrasparenzaSA.PresenzaFeriti = _TrasparenzaUpdateRequets.ModuloTrasparenza.Feriti
                                    _TrasparenzaSA.PresenzaPedoni = _TrasparenzaUpdateRequets.ModuloTrasparenza.Pedoni
                                    _TrasparenzaSA.PresenzaTestimoni = _TrasparenzaUpdateRequets.ModuloTrasparenza.PresenzaTestimoni
                                    _TrasparenzaSA.NumeroFeriti = _TrasparenzaUpdateRequets.ModuloTrasparenza.NumeroFeriti
                                    _TrasparenzaSA.NumeroPedoni = _TrasparenzaUpdateRequets.ModuloTrasparenza.NumeroPedoni
                                    _TrasparenzaSA.NumeroTestimoniRiferiti = _TrasparenzaUpdateRequets.ModuloTrasparenza.PresenzaTestimoniRiferita
                                    _TrasparenzaSA.NumeroTestimoniVerificato = _TrasparenzaUpdateRequets.ModuloTrasparenza.PresenzaTestimoniVerificata
                                    _TrasparenzaSA.NumeroTestimoni = _TrasparenzaUpdateRequets.ModuloTrasparenza.NumeroTestimoni
                                    _TrasparenzaSA.PertinenzeDanneggiate = _TrasparenzaUpdateRequets.ModuloTrasparenza.PertinenzeDanneggiate
                                    _TrasparenzaSA.CAI = _TrasparenzaUpdateRequets.ModuloTrasparenza.CAI
                                    _TrasparenzaSA.FondoStradale.ID = _TrasparenzaUpdateRequets.ModuloTrasparenza.IDFondoStradale
                                    _TrasparenzaSA.Meteo.ID = _TrasparenzaUpdateRequets.ModuloTrasparenza.IDMeteo
                                    _TrasparenzaSA.GravitaIncidente.ID = _TrasparenzaUpdateRequets.ModuloTrasparenza.IDGravitaIncidente
                                    _TrasparenzaSA.CompilataDaModulo = True
                                    '_TrasparenzaSA.LatitudineArrivoOperatore = _TrasparenzaUpdateRequets.ModuloTrasparenza.LatRilevamento
                                    ' _TrasparenzaSA.LongitudineArrivoOperatore = _TrasparenzaUpdateRequets.ModuloTrasparenza.LngRilevamento
                                    _TrasparenzaSA.Morti = _TrasparenzaUpdateRequets.ModuloTrasparenza.Morti
                                    _TrasparenzaSA.NumeroMorti = _TrasparenzaUpdateRequets.ModuloTrasparenza.NumeroMorti
                                    _TrasparenzaSA.Descrizione = _TrasparenzaUpdateRequets.ModuloTrasparenza.Note
                                    '_TrasparenzaSA.Operatore.DataArrivo = _TrasparenzaUpdateRequets.ModuloTrasparenza.DataArrivo
                                    _TrasparenzaSA.Tratta.Indirizzo = _TrasparenzaUpdateRequets.ModuloTrasparenza.IndirizzoIncidente
                                    _TrasparenzaSA.Operatore.CompilatoreModulo = _TrasparenzaUpdateRequets.ModuloTrasparenza.CompilatoreModulo
                                    If _TrasparenzaSA.Operatore.Mezzo Is Nothing Then _TrasparenzaSA.Operatore.Mezzo = New Oggetti.Documenti.Componenti.Veicolo
                                    _TrasparenzaSA.Operatore.Mezzo.ID = _TrasparenzaUpdateRequets.ModuloTrasparenza.IDVeicoloFornitore
                                    Dim _Stato As TipoGenerico = Nothing
                                    If Not _TrasparenzaUpdateRequets.ModuloTrasparenza.Annullare.HasValue OrElse
                                        Not _TrasparenzaUpdateRequets.ModuloTrasparenza.Annullare Then
                                        _Stato = TipoGenericoController.GetStato(DM, 4, "7")
                                    Else
                                        _Stato = TipoGenericoController.GetStato(DM, 4, "3")
                                    End If
                                    _TrasparenzaSA.Stato = _Stato.DescrizioneTipo
                                    _TrasparenzaSA.IDStato = _Stato.ID
                                    _TrasparenzaSA.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                    _TrasparenzaSA.IDUtente = _ManageAuth.IDUtente
                                    _TrasparenzaSA.IDUtenteOperazione = _ManageAuth.IDUtente
                                    _TrasparenzaSA = TrasparenzaController.Aggiorna(DM, _TrasparenzaSA)
                                    LogEvent("Aggiorna Trasparenza a buon fine n° " & _TrasparenzaSA.Numero)
                                    DM.CommitTrans()
                                    '             DMCross.CommitTrans()
                                Else
                                    '_TrasparenzaResponse.Error = New [Error]
                                    '_TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                                    '_TrasparenzaResponse.Error.ErrorDescription = "Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione"
                                End If
                            Catch _authex As AuthorizationException
                                '        DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                                _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                            Catch gex As GretaEasyEccezione
                                LogEvent(gex.Message)
                                '    DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                If gex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                                    If _TrasparenzaResponse.FormErrors Is Nothing Then _TrasparenzaResponse.FormErrors = New List(Of FormError)
                                    _TrasparenzaResponse.FormErrors.Add(New FormError(FormError.EorrCodes.DUPLICATE_ERROR, gex.Message, FormError.EorrSeverity.FORM_ERROR))
                                Else
                                    _TrasparenzaResponse.Error = New [Error]
                                    _TrasparenzaResponse.Error.ErrorCode = gex.Type
                                    _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                                End If
                            Catch ex As PermissionException
                                '     DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                            Catch ex As Exception
                                '   DMCross.RollbackTrans()
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                LogEvent(ex.Message)
                                _TrasparenzaResponse.Error.ErrorCode = 1
                                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                            Finally
                                '    DMCross.Dispose()
                            End Try
                        End If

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

        Public Function Pippo(pp As Date) As String Implements ServiceInterface.ServicesApp.IServiceTrasparenza.Pippo
            Dim pp1 = pp
            Return "cc"
        End Function

        Public Function SettaArrivoSulPosto(serviceTrasparenzaSettaArrivoRequest As ServiceEntity.Request.Documenti.ModuloSettaArrivoRequest) As ServiceEntity.Response.Documenti.ModuloSettaArrivoResponse Implements ServiceInterface.ServicesApp.IServiceTrasparenza.SettaArrivoSulPosto
            Dim _TrasparenzaResponse As New ModuloSettaArrivoResponse
            Try

                Dim _ManageAuth As New Utility.ManageAuthorizationToken(serviceTrasparenzaSettaArrivoRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try



                        '     Dim DMCross As New DataManager(ConfigurationManager.AppSettings("StringaDiConnessioneDatiCROSS"))
                        Try
                            DM.BeginTrans()
                            '          DMCross.BeginTrans()
                            LogEvent("Inizio Import Arrivo Trasparenza n° " & serviceTrasparenzaSettaArrivoRequest.Protocollo)
                            '       Dim _TrasparenzaDto As New Dto.Documenti.TrasparenzaDto(DMCross)
                            Dim _TrasparenzaSA As SAEnt.Documenti.Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, serviceTrasparenzaSettaArrivoRequest.Protocollo)
                            LogEvent("La get su SA è eseguita con successo")
                            If DateDiff(DateInterval.Day, _TrasparenzaSA.DataDocumento.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 30 Then _
                                      Throw New PermissionException("Permesso di scrittura negato perchè la Trasparenza che si sta tentando di modificare é più vecchia di 3 giorni")
                            Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                            If _Fornitore.ID <> _TrasparenzaSA.Operatore.Fornitore.ID Then _
                                 Throw New PermissionException("Clo non ha le credenziali a scrivere sun questa Trasparenza!")

                            '    If _TrasparenzaSA.Stato = "Inserito" OrElse _TrasparenzaSA.Stato = "Inserito da Scatola Nera" Then
                            _TrasparenzaSA.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _TrasparenzaSA.IDUtenteOperazione = _ManageAuth.IDUtente
                            LogEvent("L'Update su cross è andato a buon fine")
                            _TrasparenzaSA.LatitudineArrivoOperatore = serviceTrasparenzaSettaArrivoRequest.Latitudine
                            _TrasparenzaSA.LongitudineArrivoOperatore = serviceTrasparenzaSettaArrivoRequest.Longitudine
                            _TrasparenzaSA.Operatore.DataArrivo = serviceTrasparenzaSettaArrivoRequest.DataArrivo
                            _TrasparenzaSA = TrasparenzaController.Aggiorna(DM, _TrasparenzaSA)
                            LogEvent("Aggiorna Trasparenza a buon fine")
                            DM.CommitTrans()
                            '      DMCross.CommitTrans()
                            'Else
                            '_TrasparenzaResponse.Error = New [Error]
                            '_TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                            '_TrasparenzaResponse.Error.ErrorDescription = "Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione"
                            'End If
                        Catch _authex As AuthorizationException
                            '        DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                            _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                        Catch gex As GretaEasyEccezione
                            LogEvent(gex.Message)
                            '      DMCross.RollbackTrans()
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
                            '           DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = ex.ErrorCode
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                        Catch ex As Exception
                            '        DMCross.RollbackTrans()
                            DM.RollbackTrans()
                            _TrasparenzaResponse.Error = New [Error]
                            LogEvent(ex.Message)
                            _TrasparenzaResponse.Error.ErrorCode = 1
                            _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                        Finally
                            '        DMCross.Dispose()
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
    End Class
End Namespace
