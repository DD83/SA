Imports System.ServiceModel
Imports SAServices.ServiceEntity.Request.Documenti.Trasparenza
Imports SAServices.ServiceEntity.Response.Documenti.Trasparenza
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
Imports SAApplication.Controller.Documenti
Imports System.Configuration
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAServices.Entity.Model.Anagrafica

Namespace Services
    Public Class ServiceTrasparenza
        Inherits ServiceBase
        Implements IServiceTrasparenza


        Public Enum Actions
            Insert
            GetItem
            Update
            Delete
        End Enum


        Public Function ControlliForm(ByVal _Trasparenza As ServEnt.Documenti.Trasparenza, ByVal ScatolaNera As Boolean, ByVal _Actions As ServiceTrasparenza.Actions) As List(Of FormError)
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

        Public Function TrasparenzaInsert(ByVal _TrasparenzaInsertRequest As ServiceEntity.Request.Documenti.Trasparenza.TrasparenzaInsertRequest) As ServiceEntity.Response.Documenti.Trasparenza.TrasparenzaInsertResponse Implements ServiceInterface.IServiceTrasparenza.TrasparenzaInsert
            Dim _TrasparenzaResponse As New TrasparenzaInsertResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_TrasparenzaInsertRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        Dim _Forn As Fornitore = Nothing
                        Try
                            _Forn = FornitoreController.getOggettoDaUtente(_ManageAuth.IDUtente)

                        Catch ex As Exception
                            Throw New Exception("Fornitore non abilitato ad inserire trasparenze")
                        End Try
                        If _Forn Is Nothing OrElse _Forn.TipoFornitore.Codice <> "SCNERA" Then Throw New Exception("Fornitore non abilitato ad inserire trasparenze")
                        _TrasparenzaResponse.FormErrors = ControlliForm(_TrasparenzaInsertRequest)
                        If _TrasparenzaResponse.FormErrors Is Nothing OrElse _TrasparenzaResponse.FormErrors.Count = 0 Then

                            Dim _Trasparenza As SAEnt.Documenti.Trasparenza = Nothing
                            Try
                                DM.BeginTrans()
                                Dim _Protocollo As String
                                Dim _StrSql As New StringBuilder()
                                _StrSql.Append(" SELECT Protocollo, PuntoGeografico.Lat, PuntoGeografico.Long")
                                _StrSql.Append(" FROM CROSS_CHIAMATESCATOLE")
                                _StrSql.Append(" WHERE ")
                                _StrSql.Append(" (geography::STGeomFromText('POINT(' + CAST(PuntoGeografico.Lat AS VARCHAR(250)) + ' ' + CAST(PuntoGeografico.Long  AS VARCHAR(250)) + ')', 4326)).STDistance(geography::STGeomFromText('POINT(")
                                _StrSql.Append(" " & _TrasparenzaInsertRequest.Latitudine.ToString().Replace(",", ".") & " " & _TrasparenzaInsertRequest.Longitudine.ToString().Replace(",", ".") & ")', 4326))<=10")
                                _StrSql.Append(" and DATEDIFF(minute,DataIncidente,'" & _TrasparenzaInsertRequest.DataIncidente.Value & "')<10")
                                Dim DTTraspa As DataTable = DM.GetDataTable(_StrSql.ToString)
                                If DTTraspa.Rows.Count = 0 Then
                                    _Trasparenza = New SAEnt.Documenti.Trasparenza
                                    Dim _TipoWorkFlow As Oggetti.EntitaWorkFlow.TipoWorkFlow = SAApplication.Controller.EntitaWorkFlow.TipoWorkFlowController.GetOggetto(_ManageAuth.IDUtente, "InsTraSCN", _ManageAuth.IDCommittente)
                                    Dim _ModelloDoc As Oggetti.Supporto.ModelloDocumento = _TipoWorkFlow.Passi.GetFirst().Documento
                                    _Trasparenza.ModelloDocumento = _ModelloDoc
                                    _Trasparenza.IDUtente = _ManageAuth.IDUtente
                                    _Trasparenza.DataIncidente = _TrasparenzaInsertRequest.DataIncidente
                                    Dim _Chiamante As New Chiamante
                                    _Chiamante.Persona.ID = _ManageAuth.IDUtente
                                    _Chiamante.Persona.Cognome = _TrasparenzaInsertRequest.CodiceScatola
                                    _Chiamante.TipoChiamante = TipoGenericoController.GetTipoChiamante("3")
                                    _Trasparenza.Chiamante = _Chiamante
                                    _Trasparenza.Latitudine = _TrasparenzaInsertRequest.Latitudine
                                    _Trasparenza.Longitudine = _TrasparenzaInsertRequest.Longitudine
                                    _Trasparenza.Tratta.Indirizzo = _TrasparenzaInsertRequest.Indirizzo
                                    Dim _WorkFlow As New Oggetti.WorkFlow
                                    _WorkFlow.IDUtente = _ManageAuth.IDUtente
                                    _WorkFlow.TipoWorkFlow = _TipoWorkFlow
                                    _WorkFlow = SAApplication.Controller.WorkFlowController.Aggiorna(DM, _WorkFlow)
                                    _Trasparenza = TrasparenzaController.Aggiorna(DM, _Trasparenza)
                                    Dim _Nastro As New SAApplication.Controller.EntitaWorkFlow.NastroController(DM, _ManageAuth.IDUtente, _WorkFlow, _Trasparenza)
                                    _Nastro.IniziaProcesso(1, False)
                                    _Protocollo = _Nastro.Documento.Numero
                                Else
                                    _Protocollo = DTTraspa.Rows(0)("Protocollo")
                                End If

                                Dim DT As DataTable = DM.GetDataTable("select * from CROSS_CHIAMATESCATOLE Where 1=2")
                                Dim DR As DataRow = DT.NewRow
                                DR("Protocollo") = _Protocollo '_Trasparenza.Numero
                                DR("IDUtenteChiamante") = _ManageAuth.IDUtente
                                DR("DenominazioneChiamante") = _Forn.Persona.Denominazione
                                DR("CodiceScatola") = _TrasparenzaInsertRequest.CodiceScatola
                                DR("AccelerazioneMassima") = _TrasparenzaInsertRequest.AccelerazioneMassima
                                DR("DataIncidente") = _TrasparenzaInsertRequest.DataIncidente
                                '  DR("PuntoGeografico") = SqlGeography.Point(_TrasparenzaInsertRequest.Latitudine, _TrasparenzaInsertRequest.Longitudine, 4326)
                                DR("Provincia") = _TrasparenzaInsertRequest.Provincia
                                DR("Comune") = _TrasparenzaInsertRequest.Comune
                                DR("Indirizzo") = _TrasparenzaInsertRequest.Indirizzo
                                DR("TipoStrada") = _TrasparenzaInsertRequest.TipoStrada
                                DR("CAP") = _TrasparenzaInsertRequest.CodicePostale
                                DR("DataInserimento") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                DT.Rows.Add(DR)
                                DM.UpdateDataTable(DT, "select * from CROSS_CHIAMATESCATOLE Where 1=2")
                                Dim indentity As Integer = CInt(DM.ExScalarSql("select @@identity"))
                                Dim _Str As String = " UPDATE CROSS_CHIAMATESCATOLE SET PuntoGeografico=  geography::Point(" & _TrasparenzaInsertRequest.Latitudine.ToString().Replace(",", ".") & ", " & _TrasparenzaInsertRequest.Longitudine.ToString().Replace(",", ".") & ", 4326) where IDChiamataScatola=" & indentity
                                DM.ExSql(_Str)
                                _Str = " UPDATE Trasparenza SET PuntoGeografico=  geography::Point(" & _TrasparenzaInsertRequest.Latitudine.ToString().Replace(",", ".") & ", " & _TrasparenzaInsertRequest.Longitudine.ToString().Replace(",", ".") & ", 4326) where IDDatiDocumento=" & indentity
                                DM.ExSql(_Str)
                                If _Trasparenza IsNot Nothing Then
                                    _Trasparenza.Inserito = True
                                    DocumentoController.Aggiorna(DM, _Trasparenza)
                                End If
                                _TrasparenzaResponse.Protocollo = _Protocollo
                                DM.CommitTrans()
                                _Trasparenza = Nothing
                            Catch _authex As AuthorizationException
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                                _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                            Catch gex As GretaEasyEccezione
                                DM.RollbackTrans()
                                If gex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                                    If _TrasparenzaResponse.FormErrors Is Nothing Then _TrasparenzaResponse.FormErrors = New List(Of FormError)
                                    _TrasparenzaResponse.FormErrors.Add(New FormError(FormError.EorrCodes.DUPLICATE_ERROR, gex.Message, FormError.EorrSeverity.FORM_ERROR))
                                Else
                                    _TrasparenzaResponse.Error = New [Error]
                                    _TrasparenzaResponse.Error.ErrorCode = gex.Type
                                    _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                                End If

                            Catch ex As Exception
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = 1
                                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                            Finally
                                DM.Dispose()
                            End Try
                        End If

                    Catch ex As Exception
                        _TrasparenzaResponse.Error = New [Error]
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
                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _TrasparenzaResponse
        End Function

        Public Function TrasparenzaeGet(ByVal _TrasparenzaGetRequest As TrasparenzaGetRequest) As TrasparenzaGetResponse Implements IServiceTrasparenza.TrasparenzaGet
            Dim _TrasparenzaResponse As New TrasparenzaGetResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_TrasparenzaGetRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        If _TrasparenzaGetRequest.IDTrasparenza.HasValue Or Not String.IsNullOrEmpty(_TrasparenzaGetRequest.Protocollo) Then
                            Dim _Trasparenza As SAEnt.Documenti.Trasparenza
                            _Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, If(_TrasparenzaGetRequest.IDTrasparenza.HasValue, _TrasparenzaGetRequest.IDTrasparenza, _TrasparenzaGetRequest.Protocollo))
                            _TrasparenzaResponse.Trasparenza = DirectCast(Me.ExportEntity(_Trasparenza), SAServices.Entity.Model.Documenti.Trasparenza)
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

            Return New ServEnt.Documenti.Trasparenza

        End Function

        Public Overrides Function CreateConverter() As Converter.IConverter

            Return New TrasparenzaConverter


        End Function

        Public Overrides Function CreateGreta() As SAApplication.Oggetti.IOggetto

            Return New SAEnt.Documenti.Trasparenza

        End Function

#End Region

        Public Function TrasparenzaeGetAllegati(ByVal _TrasparenzaGetRequest As TrasparenzaGetRequest) As TrasparenzaGetAllegatiResponse Implements IServiceTrasparenza.TrasparenzaAllegatiGet
            Dim _TrasparenzaResponse As New TrasparenzaGetAllegatiResponse
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_TrasparenzaGetRequest.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        If _TrasparenzaGetRequest.IDTrasparenza.HasValue Or Not String.IsNullOrEmpty(_TrasparenzaGetRequest.Protocollo) Then
                            Dim _Trasparenza As SAEnt.Documenti.Trasparenza
                            _Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, If(_TrasparenzaGetRequest.IDTrasparenza.HasValue, _TrasparenzaGetRequest.IDTrasparenza, _TrasparenzaGetRequest.Protocollo))
                            Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(_ManageAuth.IDUtente, _Trasparenza.ID)
                            Dim _Lista As List(Of ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(F) F.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
                            _TrasparenzaResponse.ListaAllegati = New List(Of Allegato)
                            For Each _L As ElementoFascicolo In _Lista
                                Try
                                    Dim _Allegato As New Allegato
                                    Dim _Risorsa As Risorsa = RisorsaController.GetOggetto(_L.Risorsa.ID)
                                    _Allegato.NomeFile = _L.Risorsa.NomeFile
                                    _Allegato.Bytes = _Risorsa.ByteData
                                    _TrasparenzaResponse.ListaAllegati.Add(_Allegato)
                                Catch ex As Exception

                                End Try
                               
                            Next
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

        Public Function TrasparenzaUpdate(ByVal _TrasparenzaUpdateRequets As ServiceEntity.Request.Documenti.Trasparenza.TrasparenzaUpdateRequest) As ServiceEntity.Response.Documenti.Trasparenza.TrasparenzaUpdateResponse Implements ServiceInterface.IServiceTrasparenza.TrasparenzaUpdate
            Dim _TrasparenzaResponse As New TrasparenzaUpdateResponse
            Try
                LogEvent("Entrato nel servizio")
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_TrasparenzaUpdateRequets.AuthorizationToken, True)
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        LogEvent("Superato il controllo del token")
                        _TrasparenzaResponse.FormErrors = ControlliForm(_TrasparenzaUpdateRequets.Trasparenza, False, Actions.Update)
                        LogEvent("Superati i controlli form")
                        If _TrasparenzaResponse.FormErrors.Count = 0 Then

                            _TrasparenzaUpdateRequets.Trasparenza.DataInserimento = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _TrasparenzaUpdateRequets.Trasparenza.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _TrasparenzaUpdateRequets.Trasparenza.IDUtenteInserimento = _ManageAuth.IDUtente
                            _TrasparenzaUpdateRequets.Trasparenza.IDUtenteOperatore = _ManageAuth.IDUtente
                            Try
                                DM.BeginTrans()
                                LogEvent("Connessione stabilita con CROSS")
                                'Dim _TrasparenzaDto As New Dto.Documenti.TrasparenzaDto(DMCross)
                                Dim _TrasparenzaSA As SAEnt.Documenti.Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, _TrasparenzaUpdateRequets.Trasparenza.Protocollo)
                                LogEvent("La get su SA è eseguita con successo")
                                If _TrasparenzaSA.Stato = "Inserito" OrElse _TrasparenzaSA.Stato = "Inserito da Scatola Nera" Then
                                    _TrasparenzaUpdateRequets.Trasparenza.IDDatiDocumento = _TrasparenzaSA.ID
                                    _TrasparenzaUpdateRequets.Trasparenza.DataInserimento = _TrasparenzaSA.DataCreazione
                                    _TrasparenzaUpdateRequets.Trasparenza.DataIncidente = _TrasparenzaSA.DataIncidente
                                    _TrasparenzaUpdateRequets.Trasparenza.DenominazioneChiamante = _TrasparenzaSA.Chiamante.Persona.Cognome
                                    _TrasparenzaUpdateRequets.Trasparenza.IDUtenteChiamante = _ManageAuth.IDUtente
                                    '_TrasparenzaDto.Update(_TrasparenzaUpdateRequets.Trasparenza)
                                    LogEvent("L'Update su cross è andato a buon fine")
                                    For Each _VeicTrasp As Entity.Model.ComponentiDocumenti.VeicoloTrasparenza In _TrasparenzaUpdateRequets.Trasparenza.ListaVeicoliTrasparenza
                                        Dim Targa As String = _VeicTrasp.Veicolo.Targa
                                        Dim index As Integer = _TrasparenzaSA.Veicoli.FindIndex(Function(Ve) Ve.Veicolo.Targa = Targa)
                                        If index = -1 Then
                                            Dim _VeicoloSA As New Oggetti.Documenti.Componenti.VeicoloTrasparenza
                                            If Not _VeicoloSA.Veicolo.Marca.ID.HasValue Then
                                                If _VeicTrasp.Veicolo.TipoMezzo Is Nothing Then _VeicTrasp.Veicolo.TipoMezzo.Codice = ""
                                                Select Case _VeicTrasp.Veicolo.TipoMezzo.Codice.ToUpper
                                                    Case "CICLO" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CICLO")
                                                        _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "CICLO", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                        _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                    Case "CARRO" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CARRO")
                                                        _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "CARRO", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                        _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                    Case "BICI" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("BICI")
                                                        _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "BICI", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                        _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                    Case "MOTO" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("MOTO")
                                                        _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "MOTO", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                        _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                    Case "CICLO" : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("CICLO")
                                                        _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "SCOOTER", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                        _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTO")
                                                    Case Else : _VeicoloSA.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTO")
                                                        _VeicoloSA.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto(DM, "AUTO", TipoGenerico.TipiGenerici.TipoVeicolo)
                                                        _VeicoloSA.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_VeicoloSA.Veicolo.Marca.ID, "SCONOSCIUTA")

                                                End Select
                                            End If
                                            _VeicoloSA.Veicolo.Targa = _VeicTrasp.Veicolo.Targa
                                            _TrasparenzaSA.Veicoli.Add(_VeicoloSA)
                                            index = _TrasparenzaSA.Veicoli.Count - 1
                                        End If
                                        LogEvent("Veicolo allegato")
                                        Dim _Conv As New VeicoloTrasparenzaConverter
                                        _TrasparenzaSA.Veicoli(index) = _Conv.ImportEntity(_VeicTrasp, _TrasparenzaSA.Veicoli(index))
                                        LogEvent("Veicolo convertito")
                                        '_TrasparenzaSA.Veicoli(index).Ciclomotore = _VeicTrasp.Ciclomotore
                                        '_TrasparenzaSA.Veicoli(index).NumeroOccupanti = _VeicTrasp.NumeroOccupanti
                                        '_TrasparenzaSA.Veicoli(index).NumeroTestimoni = _VeicTrasp.NumeroTestimoni
                                        '_TrasparenzaSA.Veicoli(index).NumeroOccupantiRiferiti = _VeicTrasp.NumeroOccupantiRichiesto
                                        '_TrasparenzaSA.Veicoli(index).NumeroTestimoniRiferiti = _VeicTrasp.NumeroTestimoniRichiesto
                                        '_TrasparenzaSA.Veicoli(index).NumeroOccupantiVerificati = _VeicTrasp.NumeroOccupantiVerificato
                                        '_TrasparenzaSA.Veicoli(index).NumeroTestimoniVerificato = _VeicTrasp.NumeroTestimoniVerificato
                                        '_TrasparenzaSA.Veicoli(index).TrasportoCarroAttrezzi = _VeicTrasp.TrasportoCarroattrezzi
                                        '_TrasparenzaSA.Veicoli(index).AirBagEsplosi = _VeicTrasp.AirBagEsplosi

                                    Next
                                    _TrasparenzaSA.PresenzaFeriti = _TrasparenzaUpdateRequets.Trasparenza.PresenzaFeriti
                                    _TrasparenzaSA.PresenzaPedoni = _TrasparenzaUpdateRequets.Trasparenza.PresenzaPedoni
                                    _TrasparenzaSA.PresenzaTestimoni = _TrasparenzaUpdateRequets.Trasparenza.PresenzaTestimoni
                                    _TrasparenzaSA.NumeroFeriti = _TrasparenzaUpdateRequets.Trasparenza.NumeroFeriti
                                    _TrasparenzaSA.NumeroPedoni = _TrasparenzaUpdateRequets.Trasparenza.NumeroPedoni
                                    _TrasparenzaSA.NumeroTestimoniRiferiti = _TrasparenzaUpdateRequets.Trasparenza.PresenzaTestimoniRiferita
                                    _TrasparenzaSA.NumeroTestimoniVerificato = _TrasparenzaUpdateRequets.Trasparenza.PresenzaTestimoniVerificata
                                    _TrasparenzaSA.NumeroTestimoni = _TrasparenzaUpdateRequets.Trasparenza.NumeroTestimoni
                                    _TrasparenzaSA.PertinenzeDanneggiate = _TrasparenzaUpdateRequets.Trasparenza.PertinenzeDanneggiate
                                    _TrasparenzaSA.CAI = _TrasparenzaUpdateRequets.Trasparenza.CAI
                                    If Not String.IsNullOrEmpty(_TrasparenzaUpdateRequets.Trasparenza.GravitaIncidente) Then _
                                    _TrasparenzaSA.GravitaIncidente = TipoGenericoController.GetGravitaIncidente(DM, _TrasparenzaUpdateRequets.Trasparenza.GravitaIncidente)
                                    Select Case _TrasparenzaUpdateRequets.Trasparenza.Meteo.ToUpper
                                        Case "NEBBIA" : _TrasparenzaSA.Meteo = TipoGenericoController.GetMeteo("NEBBIA")
                                        Case "GRANDINE" : _TrasparenzaSA.Meteo = TipoGenericoController.GetMeteo("GRANDINE")
                                        Case "NEVE" : _TrasparenzaSA.Meteo = TipoGenericoController.GetMeteo("NEVE")
                                        Case "PIOGGIA" : _TrasparenzaSA.Meteo = TipoGenericoController.GetMeteo("PIOGGIA")
                                        Case Else : _TrasparenzaSA.Meteo = TipoGenericoController.GetMeteo("SOLE")
                                    End Select
                                    Select Case _TrasparenzaUpdateRequets.Trasparenza.FondoStradale.ToUpper
                                        Case "BAGNATO" : _TrasparenzaSA.FondoStradale = TipoGenericoController.GetFondoStradale("BAGNATO")
                                        Case "GHIACCIATO" : _TrasparenzaSA.FondoStradale = TipoGenericoController.GetFondoStradale("GHIACCIATO")
                                        Case "INNEVATO" : _TrasparenzaSA.FondoStradale = TipoGenericoController.GetFondoStradale("INNEVATO")
                                        Case Else : _TrasparenzaSA.FondoStradale = TipoGenericoController.GetFondoStradale("SOLE")
                                    End Select
                                    _TrasparenzaSA.Morti = _TrasparenzaUpdateRequets.Trasparenza.Morti
                                    _TrasparenzaSA.NumeroMorti = _TrasparenzaUpdateRequets.Trasparenza.NumeroMorti
                                    _TrasparenzaSA.Descrizione = _TrasparenzaUpdateRequets.Trasparenza.Note
                                    LogEvent("Inizio Allego Modulo")
                                    Dim _StrSql As New StringBuilder("")
                                    _StrSql.Append(" select * from ")
                                    _StrSql.Append(" VistaAllegatiTrasparenzaDigiwrite")
                                    _StrSql.Append(" where Numero='" & _TrasparenzaSA.Numero & "'")
                                    _StrSql.Append(" AND TipoAllegato='PDF' order by  DataInserimento desc")
                                    Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(DM, _ManageAuth.IDUtente, _TrasparenzaSA.ID)
                                    Dim DTAlle As DataTable = DM.GetDataTable(_StrSql.ToString)
                                    If DTAlle.Rows.Count > 0 Then
                                        Dim DR As DataRow = DTAlle.Rows(0)
                                        Dim _Elem As New ElementoFascicolo
                                        _Elem.Chiave = "Allegati Trasparenza"
                                        _Elem.Descrizione = "ModuloOriginale.pdf"
                                        _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                        _Elem.Risorsa = New Risorsa
                                        _Elem.Risorsa.ByteData = DR("FileData")
                                        _Elem.Risorsa.NomeFile = "ModuloOriginale.pdf"
                                        _Elem.IDDatiDocumento = _TrasparenzaSA.ID
                                        _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                                        _Fascicolo.ElementiFascicolo.Add(_Elem)
                                        FascicoloController.Aggiorna(DM, _Fascicolo)
                                        LogEvent("Fine Allego Modulo")
                                        _TrasparenzaSA.DataImportazioneDigiWrite = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                        _TrasparenzaSA = TrasparenzaController.Aggiorna(DM, _TrasparenzaSA)
                                        LogEvent("Aggiorna Trasparenza a buon fine")
                                        DM.CommitTrans()
                                    Else
                                        _TrasparenzaResponse.Error = New [Error]
                                        _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.NOT_FOUND
                                        _TrasparenzaResponse.Error.ErrorDescription = "Modulo da importare non trovato nelle tabelle"
                                    End If
                                Else
                                    _TrasparenzaResponse.Error = New [Error]
                                    _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.PERMISSION_ERROR
                                    _TrasparenzaResponse.Error.ErrorDescription = "Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione"
                                End If
                            Catch _authex As AuthorizationException
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                                _TrasparenzaResponse.Error.ErrorDescription = _authex.Message
                            Catch gex As GretaEasyEccezione
                                DM.RollbackTrans()
                                If gex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH Then
                                    If _TrasparenzaResponse.FormErrors Is Nothing Then _TrasparenzaResponse.FormErrors = New List(Of FormError)
                                    _TrasparenzaResponse.FormErrors.Add(New FormError(FormError.EorrCodes.DUPLICATE_ERROR, gex.Message, FormError.EorrSeverity.FORM_ERROR))
                                Else
                                    _TrasparenzaResponse.Error = New [Error]
                                    _TrasparenzaResponse.Error.ErrorCode = gex.Type
                                    _TrasparenzaResponse.Error.ErrorDescription = gex.Message
                                End If

                            Catch ex As Exception
                                DM.RollbackTrans()
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = 1
                                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
                            Finally
                            End Try
                        End If

                    Catch ex As Exception
                        _TrasparenzaResponse.Error = New [Error]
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
                _TrasparenzaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _TrasparenzaResponse
        End Function

        Public Function TrasparenzaTrasferimentoAllegati(ByVal _trasparenzaTrasferimentoAllegatiRequest As ServiceEntity.Request.Documenti.Trasparenza.TrasparenzaTrasferimentoAllegatiRequest) As ServiceEntity.Response.Documenti.Trasparenza.TrasparenzaTrasferimentoAllegatiResponse Implements ServiceInterface.IServiceTrasparenza.TrasparenzaTrasferimentoAllegati
            Dim _TrasparenzaResponse As New TrasparenzaTrasferimentoAllegatiResponse
            LogEvent("Inizio Import Foto")
            Try
                Dim _ManageAuth As New Utility.ManageAuthorizationToken(_trasparenzaTrasferimentoAllegatiRequest.AuthorizationToken, True)
                LogEvent("Controllo Token non conforme Import foto")
                If _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        If Not String.IsNullOrEmpty(_trasparenzaTrasferimentoAllegatiRequest.Protocollo) Then
                            DM.BeginTrans()
                            Dim _TrasparenzaSA As SAEnt.Documenti.Trasparenza = TrasparenzaController.GetOggetto(DM, _ManageAuth.IDUtente, _trasparenzaTrasferimentoAllegatiRequest.Protocollo)
                            LogEvent("getOggetto Trasparenza Import foto")

                            Dim _StrSql As New StringBuilder("")
                            _StrSql.Append(" select * from ")
                            _StrSql.Append(" VistaAllegatiTrasparenzaDigiwrite")
                            _StrSql.Append(" where Numero='" & _TrasparenzaSA.Numero & "'")
                            _StrSql.Append(" AND TipoAllegato='JPG'")
                            Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(DM, _ManageAuth.IDUtente, _TrasparenzaSA.ID)
                            LogEvent("getFascicolo Import foto")
                            Dim DTAlle As DataTable = DM.GetDataTable(_StrSql.ToString)
                            If DTAlle.Rows.Count > 0 Then
                                For Each DR As DataRow In DTAlle.Rows
                                    Dim _Elem As New ElementoFascicolo
                                    _Elem.Chiave = "Allegati Trasparenza"
                                    _Elem.Descrizione = DR("NomeFile")
                                    _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                    _Elem.Risorsa = New Risorsa
                                    _Elem.Risorsa.ByteData = DR("FileData")
                                    _Elem.Risorsa.NomeFile = DR("NomeFile")
                                    _Elem.IDDatiDocumento = _TrasparenzaSA.ID
                                    _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                                    _Fascicolo.ElementiFascicolo.Add(_Elem)
                                Next
                                FascicoloController.Aggiorna(DM, _Fascicolo)
                                LogEvent("Aggiorna Fascicolo Import foto")
                                DM.CommitTrans()
                            Else
                                _TrasparenzaResponse.Error = New [Error]
                                _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.NOT_FOUND
                                _TrasparenzaResponse.Error.ErrorDescription = "Allegati da importare non trovati nelle tabelle"
                            End If
                        Else
                            _TrasparenzaResponse.Error = New [Error]
                            _TrasparenzaResponse.Error.ErrorCode = [Error].EorrCodes.IRREGULAR_PROPERTY
                            _TrasparenzaResponse.Error.ErrorDescription = "Protocollo inviato non valido"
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
                Dim stream As New IO.StreamWriter("C:\appfolder\NuovaSA\SAWS\ServizioTrasparenza.log", True)
                stream.WriteLine(DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy hh.mm.ss"))
                stream.WriteLine(message)
                stream.WriteLine("")
                stream.Close()
            Catch ex As Exception
            End Try
        End Sub
    End Class
End Namespace
