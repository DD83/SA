
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text

Namespace Controller.Documenti

    Public Class AttivazioneEnteController


#Region "Costruttori"

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As AttivazioneEnte
            Dim _AttivazioneEnte As New AttivazioneEnte
            _AttivazioneEnte.ModelloDocumento.Codice = "AttEnte"
            _AttivazioneEnte = DocumentoController.getOggetto(IDUtente, IDCommittente, _AttivazioneEnte)
            Return _AttivazioneEnte
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As AttivazioneEnte
            Dim _AttivazioneEnte As New AttivazioneEnte
            _AttivazioneEnte.ModelloDocumento.Codice = Codice
            _AttivazioneEnte = DocumentoController.getOggetto(IDUtente, IDCommittente, _AttivazioneEnte)
            Return _AttivazioneEnte
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As AttivazioneEnte
            Dim _StrSql As StringBuilder
            Dim _AttivazioneEnte As New AttivazioneEnte
            _AttivazioneEnte.ID = IDDatiDocumento
            _AttivazioneEnte = DocumentoController.getOggetto(DM, _AttivazioneEnte, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from ")
                _StrSql.Append(" AttivazioniEnti ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _AttivazioneEnte.GetOggetto(DT.Rows(0))
                    _AttivazioneEnte.Persona = PersonaController.getOggetto(_AttivazioneEnte.Persona.ID)
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _AttivazioneEnte
        End Function
#End Region

#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _AttivazioneEnte As AttivazioneEnte) As AttivazioneEnte
            Dim _StrSql As StringBuilder
            Try
                _AttivazioneEnte = DocumentoController.Inserisci(DM, _AttivazioneEnte)

                _AttivazioneEnte.Persona.IDUtente = _AttivazioneEnte.IDUtente
                _AttivazioneEnte.Persona.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _AttivazioneEnte.Persona = PersonaController.Aggiorna(DM, _AttivazioneEnte.Persona)

                _StrSql = New StringBuilder("Select * from AttivazioniEnti where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AttivazioneEnte.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                If _AttivazioneEnte.ServiziAggiuntivi IsNot Nothing Then
                    For Each _Servizio As ServizioAggiuntivo In _AttivazioneEnte.ServiziAggiuntivi
                        _Servizio.IDUtente = _AttivazioneEnte.IDUtente
                        _Servizio.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Servizio.IDRichiesta = _AttivazioneEnte.ID
                        _Servizio = ServizioAggiuntivoController.Aggiorna(DM, _Servizio)
                    Next
                End If
                If _AttivazioneEnte.DelegheIncasso IsNot Nothing Then
                    For Each _Delega As DelegaIncasso In _AttivazioneEnte.DelegheIncasso
                        _Delega.IDUtente = _AttivazioneEnte.IDUtente
                        _Delega.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Delega.IDRichiesta = _AttivazioneEnte.ID
                        _Delega = DelegaIncassoController.Aggiorna(DM, _Delega)
                    Next
                End If
                If _AttivazioneEnte.DocumentazioniAggiuntive IsNot Nothing Then
                    For Each _Documentazione As DocumentazioneAggiuntiva In _AttivazioneEnte.DocumentazioniAggiuntive
                        _Documentazione.IDUtente = _AttivazioneEnte.IDUtente
                        _Documentazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Documentazione.IDRichiesta = _AttivazioneEnte.ID
                        _Documentazione = DocumentazioneAggiuntivaController.Aggiorna(DM, _Documentazione)
                    Next
                End If


            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _AttivazioneEnte
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AttivazioneEnte As AttivazioneEnte, ByVal _SalvaInBozza As Boolean) As AttivazioneEnte
            Dim _StrSql As StringBuilder
            If _AttivazioneEnte.ID > 0 Then
                _AttivazioneEnte = DocumentoController.Aggiorna(DM, _AttivazioneEnte)
                _AttivazioneEnte.Persona.IDUtente = _AttivazioneEnte.IDUtente
                _AttivazioneEnte.Persona.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _AttivazioneEnte.Persona = PersonaController.Aggiorna(DM, _AttivazioneEnte.Persona)
                _StrSql = New StringBuilder("Select * from AttivazioniEnti where IDDatiDocumento=" & _AttivazioneEnte.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _AttivazioneEnte.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                    If _AttivazioneEnte.ServiziAggiuntivi IsNot Nothing Then
                        For Each _Servizio As ServizioAggiuntivo In _AttivazioneEnte.ServiziAggiuntivi
                            _Servizio.IDUtente = _AttivazioneEnte.IDUtente
                            _Servizio.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Servizio.IDRichiesta = _AttivazioneEnte.ID
                            _Servizio = ServizioAggiuntivoController.Aggiorna(DM, _Servizio)
                        Next
                    End If
                    If _AttivazioneEnte.DelegheIncasso IsNot Nothing Then
                        For Each _Delega As DelegaIncasso In _AttivazioneEnte.DelegheIncasso
                            _Delega.IDUtente = _AttivazioneEnte.IDUtente
                            _Delega.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Delega.IDRichiesta = _AttivazioneEnte.ID
                            _Delega = DelegaIncassoController.Aggiorna(DM, _Delega)
                        Next
                    End If

                    If _AttivazioneEnte.DocumentazioniAggiuntive IsNot Nothing Then
                        For Each _Documentazione As DocumentazioneAggiuntiva In _AttivazioneEnte.DocumentazioniAggiuntive
                            _Documentazione.IDUtente = _AttivazioneEnte.IDUtente
                            _Documentazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Documentazione.IDRichiesta = _AttivazioneEnte.ID
                            _Documentazione = DocumentazioneAggiuntivaController.Aggiorna(DM, _Documentazione)
                        Next
                    End If
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _AttivazioneEnte = Inserisci(DM, _AttivazioneEnte)
            End If
            Return _AttivazioneEnte


        End Function


        Public Shared Function AttivaEnte(ByVal DM As DataManager, ByVal _AttivazioneEnte As AttivazioneEnte) As AttivazioneEnte
            Dim _Ente As New Fornitore

            _Ente.Persona = _AttivazioneEnte.Persona
            _Ente.TipoFornitore = TipoGenericoController.GetOggetto("Enti", TipoGenerico.TipiGenerici.Fornitore)
            _Ente.DataScadConvenzione = _AttivazioneEnte.DataScadConvenzione
            _Ente.CreditoDiServizio = _AttivazioneEnte.CreditoDiServizio
            '_Ente.Buche = _AttivazioneEnte.Buche
            '_Ente.DM460 = _AttivazioneEnte.DM460
            _Ente.TipoConvenzione = _AttivazioneEnte.TipoConvenzione
            _Ente.DataConvenzione = _AttivazioneEnte.DataConvenzione
            _Ente.DurataConvenzione = _AttivazioneEnte.DurataConvenzione
            _Ente.FirmatarioConvenzione = _AttivazioneEnte.FirmatarioConvenzione
            _Ente.RuoloFirmatarioConvenzione = _AttivazioneEnte.RuoloFirmatarioConvenzione
            _Ente.ServiziAggiuntivi = _AttivazioneEnte.ServiziAggiuntivi
            _Ente.DelegheIncasso = _AttivazioneEnte.DelegheIncasso
            _Ente.Rinnovo = _AttivazioneEnte.Rinnovo
            _Ente.DataRinnovo = _AttivazioneEnte.DataRinnovo

            _Ente.Abilitato = 1
            _Ente = FornitoreController.Aggiorna(DM, _Ente)
            _AttivazioneEnte.IDFornitore = _Ente.ID
            Aggiorna(DM, _AttivazioneEnte, True)

            Return _AttivazioneEnte
        End Function



      
        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _AttivazioneEnte As AttivazioneEnte, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa)

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _AttivazioneEnte.ID)

            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaAttivazioneEnte", _par)
            _DS.Tables(0).TableName = "AttivazioneEnte_Ente"
            _DS.Tables(1).TableName = "AttivazioneEnte_ServiziAggiuntivi"
            _DS.Tables(2).TableName = "AttivazioneEnte_DelegheIncassi"

            For Each s As Stampa In _Stampe
                s.Risorsa.Chiave1 = _AttivazioneEnte.ModelloDocumento.Committente.ID.ToString
                s.Risorsa.Chiave2 = _AttivazioneEnte.ID.ToString
                s.Risorsa.Chiave3 = s.FileStampa
                s.Risorsa.Chiave4 = "pdf"
                _Stampe(0).Risorsa.Versione = 999
                Dim d As New DocumentoController
                s.Risorsa = d.Stampa(s.Risorsa, s.FileStampa, _DS, True)
            Next

            Return _Stampe
        End Function
#End Region


#Region "MetodiRicerca"
        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _AttivazioneEnte As AttivazioneEnte = AttivazioneEnteController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_AttivazioneEnte.ModelloDocumento.ID)
        End Function
#End Region

    End Class
End Namespace