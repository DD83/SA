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

    Public Class PagamentoController


#Region "Costruttori"
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As Pagamento
            Dim _Pagamento As New Pagamento
            _Pagamento.ModelloDocumento.Codice = Codice
            _Pagamento = DocumentoController.getOggetto(IDUtente, IDCommittente, _Pagamento)
            Return _Pagamento
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Pagamento
            Dim _Pagamento As New Pagamento
            _Pagamento.ModelloDocumento.Codice = "Pag"
            _Pagamento = DocumentoController.getOggetto(IDUtente, IDCommittente, _Pagamento)
            Return _Pagamento
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Pagamento
            Dim _StrSql As StringBuilder
            Dim _Pagamento As New Pagamento
            _Pagamento.ID = IDDatiDocumento
            _Pagamento = DocumentoController.getOggetto(DM, _Pagamento, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" Pagamenti ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Pagamento.GetOggetto(DT.Rows(0))
                    If _Pagamento.Fornitore.ID.HasValue Then _Pagamento.Fornitore = FornitoreController.getOggetto(_Pagamento.Fornitore.ID)
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Pagamento
        End Function
#End Region


#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Pagamento As Pagamento) As Pagamento
            Dim _StrSql As StringBuilder
            Try
                _Pagamento = DocumentoController.Inserisci(DM, _Pagamento)
                _Pagamento.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Pagamenti where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Pagamento.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                For Each _Tariffario As Tariffario In _Pagamento.Tariffari
                    _Tariffario.IDPagamento = _Pagamento.ID
                    _Tariffario.IdUtenteCreazione = _Pagamento.IDUtente
                    _Tariffario.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Tariffario.IdUtente = _Pagamento.IDUtente
                    _Tariffario.DataOperazione = _Pagamento.DataOperazione
                    TariffarioController.Aggiorna(DM, _Tariffario)
                Next

                For Each _Acconto As Acconto In _Pagamento.Acconti
                    _Acconto.IdDatiDocPagamento = _Pagamento.ID
                    _Acconto.IdUtenteCreazione = _Pagamento.IDUtente
                    _Acconto.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Acconto.IdUtente = _Pagamento.IDUtente
                    _Acconto.DataOperazione = _Pagamento.DataOperazione
                    AccontoController.Aggiorna(DM, _Acconto)
                Next

                'If _Pagamento.ImportoPagamento < 0 Then
                '    Dim _Acconto As New Acconto
                '    _Acconto.DataCreazione = _Pagamento.DataCreazione
                '    _Acconto.IdUtenteCreazione = _Pagamento.IdUtenteCreazione
                '    _Acconto.DataOperazione = _Pagamento.DataOperazione
                '    _Acconto.IdUtente = _Pagamento.IDUtente
                '    _Acconto.IdDatiDocGenerante = _Pagamento.ID
                '    _Acconto.DataAcconto = _Pagamento.DataOperazione
                '    _Acconto.Importo = -_Pagamento.ImportoPagamento
                '    AccontoController.Aggiorna(DM, _Acconto)
                'End If

                For Each _AdempimentoPagamento As AdempimentoPagamento In _Pagamento.AdempimentiPagamenti
                    _AdempimentoPagamento.IDDatiDocPagamento = _Pagamento.ID
                    If Not _AdempimentoPagamento.IdUtenteCreazione.HasValue Then _AdempimentoPagamento.IdUtenteCreazione = _Pagamento.IdUtenteCreazione
                    If Not _AdempimentoPagamento.DataCreazione.HasValue Then _AdempimentoPagamento.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _AdempimentoPagamento.IdUtente = _Pagamento.IDUtente
                    _AdempimentoPagamento.DataOperazione = _Pagamento.DataOperazione
                    AdempimentoPagamentoController.Aggiorna(DM, _AdempimentoPagamento)
                Next

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _Pagamento
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Pagamento As Pagamento, ByVal _SalvaInBozza As Boolean) As Pagamento
            Dim _StrSql As StringBuilder
            If _Pagamento.ID > 0 Then
                _Pagamento = DocumentoController.Aggiorna(DM, _Pagamento)
                _Pagamento.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Pagamenti where IDDatiDocumento=" & _Pagamento.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Pagamento.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                    For Each _Tariffario As Tariffario In _Pagamento.Tariffari
                        _Tariffario.IDPagamento = _Pagamento.ID
                        If Not _Tariffario.IdUtenteCreazione.HasValue Then _Tariffario.IdUtenteCreazione = _Pagamento.IdUtenteCreazione
                        If Not _Tariffario.DataCreazione.HasValue Then _Tariffario.DataCreazione = _Pagamento.DataCreazione
                        _Tariffario.IdUtente = _Pagamento.IDUtente
                        _Tariffario.DataOperazione = _Pagamento.DataOperazione
                        TariffarioController.Aggiorna(DM, _Tariffario)
                    Next



                    For Each _Acconto As Acconto In _Pagamento.Acconti
                        _Acconto.IdDatiDocPagamento = _Pagamento.ID
                        If Not _Acconto.IdUtenteCreazione.HasValue Then _Acconto.IdUtenteCreazione = _Pagamento.IdUtenteCreazione
                        If Not _Acconto.DataCreazione.HasValue Then _Acconto.DataCreazione = _Pagamento.DataCreazione
                        _Acconto.IdUtente = _Pagamento.IDUtente
                        _Acconto.DataOperazione = _Pagamento.DataOperazione
                        AccontoController.Aggiorna(DM, _Acconto)
                    Next

                    For Each _AdempimentoPagamento As AdempimentoPagamento In _Pagamento.AdempimentiPagamenti
                        _AdempimentoPagamento.IDDatiDocPagamento = _Pagamento.ID
                        If Not _AdempimentoPagamento.IdUtenteCreazione.HasValue Then _AdempimentoPagamento.IdUtenteCreazione = _Pagamento.IdUtenteCreazione
                        If Not _AdempimentoPagamento.DataCreazione.HasValue Then _AdempimentoPagamento.DataCreazione = _Pagamento.DataCreazione
                        _AdempimentoPagamento.IdUtente = _Pagamento.IDUtente
                        _AdempimentoPagamento.DataOperazione = _Pagamento.DataOperazione
                        _AdempimentoPagamento = AdempimentoPagamentoController.Aggiorna(DM, _AdempimentoPagamento)
                    Next

                    If Not _SalvaInBozza Then

                        Dim _AccontoResiduoGenerato As Acconto = AccontoController.GetAccontoResiduo(DM, _Pagamento.ID)
                        If _AccontoResiduoGenerato IsNot Nothing Then
                            _AccontoResiduoGenerato.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _AccontoResiduoGenerato.IdUtenteCancellazione = _Pagamento.IDUtente
                            AccontoController.Aggiorna(DM, _AccontoResiduoGenerato)
                        End If


                        If _Pagamento.ImportoPagamento < 0 Then
                            Dim _Acconto As New Acconto
                            If Not _Acconto.DataCreazione.HasValue Then _Acconto.DataCreazione = _Pagamento.DataCreazione
                            If Not _Acconto.IdUtenteCreazione.HasValue Then _Acconto.IdUtenteCreazione = _Pagamento.IdUtenteCreazione
                            _Acconto.DataOperazione = _Pagamento.DataOperazione
                            _Acconto.IdUtente = _Pagamento.IDUtente
                            _Acconto.IdDatiDocGenerante = _Pagamento.ID
                            _Acconto.DataAcconto = _Pagamento.DataOperazione
                            _Acconto.Importo = -_Pagamento.ImportoPagamento
                            _Acconto.Fornitore = _Pagamento.Fornitore
                            AccontoController.Aggiorna(DM, _Acconto)
                        End If
                    End If

                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _Pagamento = Inserisci(DM, _Pagamento)
            End If
            Return _Pagamento


        End Function


        Public Shared Function Ricerca(ByVal _Pagamento As Pagamento) As System.Collections.Generic.List(Of Pagamento)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of Pagamento)
            Try
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select distinct  MD.Descrizione,MD.Nome,DS.Stato,D.*,P.*,u.Cognome+isnull(' '+Nome,'') as Beneficiario")
                _StrSql.Append("  from")
                _StrSql.Append("  DatiDocumenti D")
                _StrSql.Append(" INNER JOIN Pagamenti P On D.IDDatiDocumento=P.IDDatiDocumento")
                _StrSql.Append(" left outer JOIN Fornitori f On p.IDFornitore=f.IDFornitore")
                _StrSql.Append(" left outer JOIN Utenti u On f.IDUtente=u.IDUtente")
                _StrSql.Append(" INNER JOIN DocumentiStati DS ON DS.IDStatoDocumento=D.IDStatoDocumento")
                _StrSql.Append("  INNER JOIN Documenti MD ON D.IDDocumento=MD.IDDocumento")
                _StrSql.Append("  INNER JOIN SicurezzaDocumenti SD ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append("  INNER JOIN AutorizzazioniDocumenti ASD ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & _Pagamento.IDUtente)
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append("  LEFT OUTER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _Pagamento.IDUtente)
                _StrSql.Append("  Where 1=1")
                If Not String.IsNullOrEmpty(_Pagamento.Stato) Then
                    _StrSql.Append("  AND DS.Stato='" & _Pagamento.Stato & "'")
                End If
                _StrSql.Append(" order by D.IDDocumento")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New Pagamento
                    _Doc.GetOggetto(Dr)
                    Dim _ModDoc As New ModelloDocumento
                    _ModDoc.GetOggetto(Dr)
                    _Doc.ModelloDocumento = _ModDoc
                    _Doc.Tariffari = TariffarioController.GetTariffari(_Doc.ID, Tariffario.Tipologie.Pagamento)
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function

        

        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Pagamento As Pagamento, ByVal _Stampa As Stampa) As Stampa

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _Pagamento.ID)
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaPagamento", _par)

            _DS.Tables(0).TableName = "Pagamenti_Pagamento"
            _DS.Tables(1).TableName = "Pagamenti_Riepilogo"
            _DS.Tables(2).TableName = "Pagamenti_Dettaglio"
            _DS.Tables(3).TableName = "Pagamenti_Acconti"
            _DS.Tables(4).TableName = "Pagamenti_Infrazioni"
            _DS.Tables(5).TableName = "Pagamenti_Adempimenti"

            _Stampa.Risorsa.Chiave1 = _Pagamento.ModelloDocumento.Committente.ID.ToString
            _Stampa.Risorsa.Chiave2 = _Pagamento.ID.ToString
            _Stampa.Risorsa.Chiave3 = "0"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)

            Return _Stampa

        End Function
#End Region


#Region "MetodiRicerca"
        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _Partica As Pagamento = PagamentoController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_Partica.ModelloDocumento.ID)
        End Function
#End Region

    End Class
End Namespace