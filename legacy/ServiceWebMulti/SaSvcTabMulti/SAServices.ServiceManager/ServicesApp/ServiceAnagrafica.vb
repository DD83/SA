Imports SAServices.ServiceInterface.ServicesApp
Imports SAServices.ServiceEntity.Response.Anagrafica
Imports SAServices.ServiceManager.Errors
Imports SAServices.ServiceEntity.Response
Imports Anag = SAApplication.Oggetti.Supporto.Anagrafica
Imports Sanag = SAServices.Entity.Model.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports Comp = SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti

Namespace ServicesApp
    Public Class ServiceAnagrafica
        Implements IServiceAnagrafica

        Public Function GetAllAnagrafica(getAllAnagraficaRequest As ServiceEntity.Request.Anagrafica.GetAllAnagraficaRequest) As ServiceEntity.Response.Anagrafica.GetAllAnagraficaResponse Implements ServiceInterface.ServicesApp.IServiceAnagrafica.GetAllAnagrafica
            Dim _AnagraficaResponse As New GetAllAnagraficaResponse
            Dim _ManageAuth As Utility.ManageAuthorizationToken = Nothing
            Try
                _ManageAuth = New Utility.ManageAuthorizationToken(getAllAnagraficaRequest.AuthorizationToken, True)
                If _ManageAuth IsNot Nothing AndAlso _ManageAuth.TokenConforme Then
                    Dim DM As New DataManager
                    Try
                        Dim _Hash As New Hashtable
                        Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(DM, _ManageAuth.IDUtente)
                        Dim _ListaAssicurazioni As List(Of Anag.Assicurazione) = AssicurazioneController.RicercaAssicurazioni(DM, 1, _ManageAuth.IDUtente, _Hash, Nothing)
                        Dim _ListaMarche As New List(Of Anag.TipoGenerico) '= TipoGenericoController.GetMarcheVeicoli(DM)
                        Dim _ListaModelli As New List(Of Anag.TipoGenerico) '= TipoGenericoController.GetModelliVeicoli(DM, Nothing)
                        Dim _ListaTipoVeicolo As List(Of Anag.TipoGenerico) = TipoGenericoController.GetTipiVeicoli(DM)
                        Dim _ListaGradiDanno As List(Of Anag.TipoGenerico) = TipoGenericoController.GeListaGradiDanni(DM)
                        Dim listVeicoli As List(Of Comp.Veicolo) = VeicoloController.GetVeicoliFornitore(DM, _Fornitore.ID)
                        _AnagraficaResponse.ListaAssicurazioni = New List(Of Sanag.Assicurazione)
                        For Each _Obj As Anag.Assicurazione In _ListaAssicurazioni
                            Dim _ass As New Sanag.Assicurazione
                            _ass.IDAssicurazione = _Obj.ID
                            _ass.Descrizione = _Obj.Persona.Denominazione
                            _AnagraficaResponse.ListaAssicurazioni.Add(_ass)
                        Next

                        _AnagraficaResponse.ListaGradiDanno = New List(Of Sanag.GradoDanno)
                        For Each _Obj As Anag.TipoGenerico In _ListaGradiDanno
                            Dim _tg As New Sanag.GradoDanno
                            _tg.ID = _Obj.ID
                            _tg.DescrizioneGradoDanno = _Obj.DescrizioneTipo
                            _AnagraficaResponse.ListaGradiDanno.Add(_tg)
                        Next

                        _AnagraficaResponse.ListaModelli = New List(Of Sanag.Modello)
                        For Each _Obj As Anag.TipoGenerico In _ListaModelli
                            Dim _tg As New Sanag.Modello
                            _tg.IDModello = _Obj.ID
                            _tg.IDMarca = _Obj.IDPadre
                            _tg.Descrizione = _Obj.DescrizioneTipo
                            _AnagraficaResponse.ListaModelli.Add(_tg)
                        Next

                        _AnagraficaResponse.ListaMarche = New List(Of Sanag.Marca)
                        For Each _Obj As Anag.TipoGenerico In _ListaMarche
                            Dim _tg As New Sanag.Marca
                            _tg.IDMarca = _Obj.ID
                            _tg.Descrizione = _Obj.DescrizioneTipo
                            _AnagraficaResponse.ListaMarche.Add(_tg)
                        Next

                        _AnagraficaResponse.ListaTipiVeicoli = New List(Of Sanag.TipoVeicolo)
                        For Each _Obj As Anag.TipoGenerico In _ListaTipoVeicolo
                            Dim _tg As New Sanag.TipoVeicolo
                            _tg.ID = _Obj.ID
                            _tg.Codice = _Obj.Codice
                            _tg.Descrizione = _Obj.DescrizioneTipo
                            _AnagraficaResponse.ListaTipiVeicoli.Add(_tg)
                        Next

                        _AnagraficaResponse.ListaVeicoli = New List(Of Sanag.Veicolo)
                        For Each _Obj As Comp.Veicolo In listVeicoli
                            Dim _tg As New Sanag.Veicolo
                            _tg.ID = _Obj.ID
                            _tg.Targa = _Obj.Targa
                            _tg.Marca = _Obj.MatricolaConMezzo
                            _AnagraficaResponse.ListaVeicoli.Add(_tg)
                        Next

                    Catch gex As GretaEasyEccezione
                        _AnagraficaResponse.Error = New [Error]
                        _AnagraficaResponse.Error.ErrorCode = gex.Type
                        _AnagraficaResponse.Error.ErrorDescription = gex.Message
                    Catch ex As Exception
                        _AnagraficaResponse.Error = New [Error]
                        _AnagraficaResponse.Error.ErrorCode = [Error].EorrCodes.GENERIC_ERROR
                        _AnagraficaResponse.Error.ErrorDescription = ex.Message
                    Finally
                        DM.Dispose()
                    End Try
                Else
                    _AnagraficaResponse.Error = New [Error]
                    _AnagraficaResponse.Error.ErrorCode = [Error].EorrCodes.MISALIGNED_SECURITYTOKEN
                    _AnagraficaResponse.Error.ErrorDescription = "Security token non allineato"
                End If
            Catch ex As AuthorizationException
                _AnagraficaResponse.Error = New [Error]
                _AnagraficaResponse.Error.ErrorCode = ex.ErrorCode
                _AnagraficaResponse.Error.ErrorDescription = ex.Message
            End Try
            Return _AnagraficaResponse
        End Function
    End Class
End Namespace
