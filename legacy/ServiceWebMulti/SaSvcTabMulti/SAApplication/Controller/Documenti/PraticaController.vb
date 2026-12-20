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
Imports SAApplication.Utility
Namespace Controller.Documenti

    Public Class PraticaController


#Region "Costruttori"

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Pratica
            Dim _Pratica As New Pratica
            _Pratica.ModelloDocumento.Codice = "Pra"
            _Pratica = DocumentoController.getOggetto(IDUtente, IDCommittente, _Pratica)
            Return _Pratica
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Pratica
            Dim _StrSql As StringBuilder
            Dim _Pratica As New Pratica
            _Pratica.ID = IDDatiDocumento
            _Pratica = DocumentoController.getOggetto(DM, _Pratica, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" VistaPratiche ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Pratica.GetOggetto(DT.Rows(0))
                    Try
                        _Pratica.Chiamante = ChiamanteController.getChiamanteDocumento(DM, _Pratica.ID)
                    Catch
                    End Try
                    If _Pratica.IDProforma.HasValue Then

                        Dim _Importi As List(Of Tariffario)
                        _Importi = TariffarioController.GetTariffari(_Pratica.IDProforma, Tariffario.Tipologie.Proforma)
                        _Pratica.ImportoProforma = _Importi.Sum(Function(i) i.Valore)

                        Dim _Liquidati As List(Of ImportoLiquidato)
                        _Liquidati = ImportoLiquidatoController.GetImportiLiquidatiProForma(DM, _Pratica.IDProforma, Nothing).FindAll(Function(f) f.DataLiquidazione IsNot Nothing)
                        _Pratica.LiquidatiProforma = _Liquidati.Sum(Function(i) i.ImportoLiquidato)

                    End If

                    Dim _Zona As New Zona
                    _Zona.GetOggetto(DT.Rows(0))
                    _Pratica.Zona = _Zona
                    '_Pratica.CLO = InterventoPraticaController.GetInterventiPratica(DM, _Pratica.ID, TipoGenericoController.GetOggetto(DM, "CLO", TipoGenerico.TipiGenerici.Fornitore).ID)

                Else
                    Throw New GretaEasyEccezione("Documento Pratica non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Pratica
        End Function

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As Pratica
            Dim _Pratica As New Pratica
            _Pratica.ModelloDocumento.Codice = Codice
            _Pratica = DocumentoController.getOggetto(IDUtente, IDCommittente, _Pratica)
            Return _Pratica
        End Function
        Public Shared Function GetIdDaNumero(ByVal NumeroPratica As String) As Integer?
            Dim dm As New DataManager
            Dim risultato As Integer?

            Try
                risultato = GetIdDaNumero(dm, NumeroPratica)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try

            Return risultato
        End Function

        Public Shared Function GetIdDaNumero(ByVal DM As DataManager, ByVal NumeroPratica As String) As Integer?
            Dim risultato As Integer?
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select IdDatiDocumento")
                _StrSql.Append(" from")
                _StrSql.Append(" VistaPratiche ")
                _StrSql.Append(" Where Numero='" & NumeroPratica & "'")
                risultato = DM.ExScalarSql(_StrSql.ToString)
            Catch ex As Exception
                'Throw New GretaEasyEccezione("Documento Pratica non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End Try
            Return risultato
        End Function


#End Region


#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Pratica As Pratica) As Pratica
            Dim _StrSql As StringBuilder
            Try
                _Pratica = DocumentoController.Inserisci(DM, _Pratica)
                _Pratica.DataOperazione = Now
                _StrSql = New StringBuilder("Select * from Pratiche where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Pratica.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                If _Pratica.Chiamante.TipoChiamante.ID.HasValue Then
                    _Pratica.Chiamante.IDUtente = _Pratica.IDUtente
                    _Pratica.Chiamante.IDDatiDocumento = _Pratica.ID
                    _Pratica.Chiamante = ChiamanteController.Aggiorna(DM, _Pratica.Chiamante)
                End If
                For Each _Intervento As InterventoPratica In _Pratica.CLO
                    _Intervento.IDPratica = _Pratica.ID
                    _Intervento.Fornitore.TipoFornitore.Codice = "CLO"
                    _Intervento.IdUtenteCreazione = _Pratica.IDUtente
                    _Intervento.DataCreazione = Now
                    _Intervento.IdUtente = _Pratica.IDUtente
                    _Intervento.DataOperazione = _Pratica.DataOperazione
                    InterventoPraticaController.Aggiorna(DM, _Intervento)
                Next
                For Each _Intervento As InterventoPratica In _Pratica.FornitoriEsterni
                    _Intervento.IDPratica = _Pratica.ID
                    _Intervento.Fornitore.TipoFornitore.Codice = "FE"
                    _Intervento.IdUtenteCreazione = _Pratica.IDUtente
                    _Intervento.DataCreazione = Now
                    _Intervento.IdUtente = _Pratica.IDUtente
                    _Intervento.DataOperazione = _Pratica.DataOperazione
                    InterventoPraticaController.Aggiorna(DM, _Intervento)
                Next
                For Each _Veicolo As Veicolo In _Pratica.Veicoli
                    _Veicolo.IDPratica = _Pratica.ID
                    _Veicolo.IdUtenteCreazione = _Pratica.IDUtente
                    _Veicolo.DataCreazione = Now
                    _Veicolo.IdUtente = _Pratica.IDUtente
                    _Veicolo.DataOperazione = _Pratica.DataOperazione
                    VeicoloController.Aggiorna(DM, _Veicolo)
                Next
                For Each _Tariffario As Tariffario In _Pratica.Tariffari
                    _Tariffario.IDPratica = _Pratica.ID
                    _Tariffario.IdUtenteCreazione = _Pratica.IDUtente
                    _Tariffario.DataCreazione = Now
                    _Tariffario.IdUtente = _Pratica.IDUtente
                    _Tariffario.DataOperazione = _Pratica.DataOperazione
                    TariffarioController.Aggiorna(DM, _Tariffario)
                Next
                For Each _Fornitore As Fornitore In _Pratica.FornitoriIntervenuti
                    If Not GestioneOgetti.NothingOrMinValue(_Fornitore.ID) Then
                        _Fornitore.IDPratica = _Pratica.ID
                        _Fornitore.IdUtenteCreazione = _Pratica.IDUtente
                        _Fornitore.DataCreazione = Now
                        _Fornitore.DataOperazione = _Pratica.DataOperazione
                        _Fornitore.IDUtente = _Pratica.IDUtente
                        FornitoreController.Aggiorna(DM, _Fornitore)
                    End If
                Next
                If _Pratica.Fornitori IsNot Nothing Then
                    For Each _Fornitore As Fornitore In _Pratica.Fornitori
                        If _Fornitore.ID.HasValue Then
                            _Fornitore.IDPratica = _Pratica.ID
                            _Fornitore.IdUtenteCreazione = _Pratica.IDUtente
                            _Fornitore.DataCreazione = Now
                            _Fornitore.DataOperazione = _Pratica.DataOperazione
                            _Fornitore.IDUtente = _Pratica.IDUtente
                            FornitoreController.Aggiorna(DM, _Fornitore)
                        End If
                    Next
                End If


            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _Pratica
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Pratica As Pratica) As Pratica
            Dim _StrSql As StringBuilder
            If _Pratica.ID > 0 Then
                _Pratica = DocumentoController.Aggiorna(DM, _Pratica)
                _Pratica.DataOperazione = Now
                _StrSql = New StringBuilder("Select * from Pratiche where IDDatiDocumento=" & _Pratica.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Pratica.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                    If _Pratica.Chiamante.TipoChiamante.ID.HasValue Then
                        If Not _Pratica.Chiamante.ID.HasValue Then
                            ChiamanteController.EliminaDaDocumento(DM, _Pratica.ID, _Pratica.IDUtente)
                        End If
                        _Pratica.Chiamante.IDUtente = _Pratica.IDUtente
                        _Pratica.Chiamante.IDDatiDocumento = _Pratica.ID
                        _Pratica.Chiamante = ChiamanteController.Aggiorna(DM, _Pratica.Chiamante)
                    End If
                    For Each _Intervento As InterventoPratica In _Pratica.CLO
                        _Intervento.IDPratica = _Pratica.ID
                        _Intervento.Fornitore.TipoFornitore.Codice = "CLO"
                        _Intervento.IdUtente = _Pratica.IDUtente
                        _Intervento.DataOperazione = _Pratica.DataOperazione
                        InterventoPraticaController.Aggiorna(DM, _Intervento)
                    Next
                    For Each _Intervento As InterventoPratica In _Pratica.FornitoriEsterni
                        _Intervento.IDPratica = _Pratica.ID
                        _Intervento.Fornitore.TipoFornitore.Codice = "FE"
                        _Intervento.IdUtente = _Pratica.IDUtente
                        _Intervento.DataOperazione = _Pratica.DataOperazione
                        InterventoPraticaController.Aggiorna(DM, _Intervento)
                    Next

                    'controllo responsabili civili ed esclusione da iter
                    If _Pratica.Veicoli.FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile).Count > 0 Then
                        _Pratica.Veicoli.FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso (Not f.ResponsabileCivile.HasValue OrElse Not f.ResponsabileCivile)).ForEach(Sub(_V As Veicolo) _V.EscludiDaIter = True)
                    End If

                    For Each _Veicolo As Veicolo In _Pratica.Veicoli
                        _Veicolo.IDPratica = _Pratica.ID
                        _Veicolo.IdUtente = _Pratica.IDUtente
                        _Veicolo.DataOperazione = _Pratica.DataOperazione
                        _Veicolo = VeicoloController.Aggiorna(DM, _Veicolo)
                    Next
                    For Each _Tariffario As Tariffario In _Pratica.Tariffari
                        _Tariffario.IDPratica = _Pratica.ID
                        _Tariffario.IdUtente = _Pratica.IDUtente
                        _Tariffario.DataOperazione = _Pratica.DataOperazione
                        TariffarioController.Aggiorna(DM, _Tariffario)
                    Next

                    If _Pratica.FornitoriIntervenuti IsNot Nothing Then
                        For Each _Fornitore As Fornitore In _Pratica.FornitoriIntervenuti
                            If _Fornitore.ID.HasValue Then
                                _Fornitore.IDPratica = _Pratica.ID
                                _Fornitore.DataOperazione = _Pratica.DataOperazione
                                _Fornitore.IDUtente = _Pratica.IDUtente
                                FornitoreController.Aggiorna(DM, _Fornitore)
                            End If
                        Next
                    End If
                    If _Pratica.Fornitori IsNot Nothing Then
                        For Each _Fornitore As Fornitore In _Pratica.Fornitori
                            If _Fornitore.ID.HasValue Then
                                _Fornitore.IDPratica = _Pratica.ID
                                _Fornitore.DataOperazione = _Pratica.DataOperazione
                                _Fornitore.IDUtente = _Pratica.IDUtente
                                FornitoreController.Aggiorna(DM, _Fornitore)
                            End If
                        Next
                    End If
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _Pratica = Inserisci(DM, _Pratica)
            End If
            _Pratica = CalcolaCosti(DM, _Pratica)
            Return _Pratica


        End Function
        Public GetPratiche As IEnumerable(Of Pratica) = _
            From pra In Ricerca(New Pratica())


        Public Shared Function Ricerca(ByVal _Pratica As Pratica) As System.Collections.Generic.List(Of Pratica)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of Pratica)
            Try
                Dim _StrSql As New StringBuilder
                '_StrSql.Append(" select distinct  MD.Descrizione,MD.Nome,DS.Stato,D.*,P.*")
                '_StrSql.Append("  from")
                '_StrSql.Append("  DatiDocumenti D")
                '_StrSql.Append(" INNER JOIN VistaPratiche P On D.IDDatiDocumento=P.IDDatiDocumento")
                '_StrSql.Append(" INNER JOIN DocumentiStati DS ON DS.IDStatoDocumento=D.IDStatoDocumento")
                '_StrSql.Append("  INNER JOIN Documenti MD ON D.IDDocumento=MD.IDDocumento")
                '_StrSql.Append("  INNER JOIN SicurezzaDocumenti SD ON SD.IDDocumento=D.IDDocumento")
                '_StrSql.Append("  INNER JOIN AutorizzazioniDocumenti ASD ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                '_StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & _Pratica.IDUtente)
                '_StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                '_StrSql.Append("  LEFT OUTER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _Pratica.IDUtente)
                '_StrSql.Append("  Where 1=1")
                'If Not String.IsNullOrEmpty(_Pratica.Stato) Then
                '    _StrSql.Append("  AND DS.Stato='" & _Pratica.Stato & "'")
                'End If
                '_StrSql.Append(" order by D.IDDocumento")
                _StrSql.Append("SELECT * FROM VISTAPRATICHE")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New Pratica
                    _Doc.GetOggetto(Dr)
                    'Dim _ModDoc As New ModelloDocumento
                    '_ModDoc.GetOggetto(Dr)
                    '_Doc.ModelloDocumento = _ModDoc
                    '_Doc.Zona.GetOggetto(Dr)
                    '_Doc.Tariffari = TariffarioController.GetTariffari(_Doc.ID, Tariffario.Tipologie.Pratica)
                    '_Doc.Veicoli = VeicoloController.GetVeicoliPratica(DM, _Doc.ID)
                    'Dim tip As TipoGenerico = TipoGenericoController.GetOggetto(DM, "CLO", TipoGenerico.TipiGenerici.Fornitore)
                    '_Doc.CLO = InterventoPraticaController.GetInterventiPratica(DM, _Doc.ID, tip.ID)
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function


        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Pratica As Pratica, ByVal _Stampa As Stampa) As Stampa

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _Pratica.ID)
            Dim _DS As DataSet
            If _Stampa.FileStampa <> "StampaSversamento.rdlc" Then
                _DS = DM.GetDataSetByProcedure("up_StampaPratica", _par)
                _DS.Tables(0).TableName = "Pratiche_Pratica"
                _DS.Tables(1).TableName = "Pratiche_Fornitori"
                _DS.Tables(2).TableName = "Pratiche_FornitoriIntervenuti"
                _DS.Tables(3).TableName = "Pratiche_Veicoli"
                _DS.Tables(4).TableName = "Pratiche_Verbalizzante"
            Else
                _DS = DM.GetDataSetByProcedure("up_StampaModuloPratica", _par)
                _DS.Tables(0).TableName = "ModelloSversamento"
                _DS.Tables(1).TableName = "VeicoliSversamento"
                _DS.Tables(2).TableName = "RifiutiSversamento"
            End If
            _Stampa.Risorsa.Chiave1 = _Pratica.ModelloDocumento.Committente.ID.ToString
            _Stampa.Risorsa.Chiave2 = _Pratica.ID.ToString
            _Stampa.Risorsa.Chiave3 = "0"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)

            Return _Stampa

        End Function
#End Region

        'Public Shared Function DataOperazione(ByVal IDPratica As Integer) As Date?
        '    Dim DM As New DataManager
        '    Dim _DataOperazione As Date?
        '    Try
        '        _DataOperazione = DataOperazione(DM, IDPratica)
        '    Catch ex As Exception
        '        Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.SQL)
        '    Finally
        '        DM.Dispose()
        '    End Try
        '    Return _DataOperazione
        'End Function

        'Public Shared Function DataOperazione(ByVal DM As DataManager, ByVal IDPratica As Integer) As Date?
        '    Dim _DataOperazione As Date? = DM.ExScalarSql("select DataOperazione from Pratiche where IDPratica=" & IDPratica)
        '    Return _DataOperazione
        'End Function

        Private Shared Function CalcolaCosti(ByVal DM As DataManager, ByVal _Pratica As Pratica) As Pratica
            _Pratica.Costo = 0
            _Pratica.ImportoProforma = 0
            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
            ht.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
            ht.Add(New SqlClient.SqlParameter("@IdDatiDocPratica", _Pratica.ID))
            Try
                Dim _Costo As Decimal = CDec(DM.ExScalarByProcedure("up_GetCompensiCLO", ht))
                _Pratica.Costo = _Costo

                Dim _CostoFE As Decimal = 0
                Try
                    For Each F As InterventoPratica In _Pratica.FornitoriEsterni
                        _CostoFE += F.Tariffari.Sum(Function(S) S.Valore)
                    Next
                Catch ex As Exception
                End Try
                _Pratica.CostoFornitoriEsterni = _CostoFE

                Dim _StrSql = New StringBuilder("Select * from Pratiche where IDDatiDocumento=" & _Pratica.ID)
                Dim DR As DataRow = DM.GetDataTable(_StrSql.ToString).Rows(0)
                DR = _Pratica.PutOggetto(DR)
                DM.UpdateDataRow(DR, _StrSql.ToString)

            Catch ex As Exception
            End Try

            Return _Pratica

        End Function
        Public Shared Function ListaPraticheAperteInCoordinate(ByVal North As Double, ByVal South As Double, ByVal East As Double, ByVal West As Double) As List(Of Pratica)
            Dim _StrSql = New StringBuilder("")
            _StrSql.Append(" select *,CPF.Nominativo as Cognome from")
            _StrSql.Append(" VistaPratiche VP")
            _StrSql.Append(" LEFT OUTER JOIN ")
            _StrSql.Append(" ( Select VF.*,CPF.IDDatiDocPratica from")
            _StrSql.Append(" VistaFornitori VF")
            _StrSql.Append(" INNER JOIN CollegamentiPraticheFornitori CPF ON VF.IDFornitore=CPF.IDFornitore")
            _StrSql.Append(" where VF.CodiceTipoFornitore='CLO'  AND CPF.Principale=1")
            _StrSql.Append(" )CPF ON VP.IDDatiDocumento=CPF.IDDatiDocPratica")
            _StrSql.Append(" where VP.CoordinataX  between " & South.ToString.Replace(",", ".") & " and " & North.ToString.Replace(",", "."))
            _StrSql.Append(" AND VP.CoordinataY between " & West.ToString.Replace(",", ".") & " and " & East.ToString.Replace(",", "."))
            _StrSql.Append(" AND VP.DataChiusura is null")
            Dim _ListaPra As New List(Of Pratica)
            Dim DM As New DataManager
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Pratica As New Pratica
                    _Pratica.GetOggetto(DR)
                    Dim _Intervento As New InterventoPratica
                    _Intervento.GetOggetto(DR)
                    _Intervento.Fornitore.GetOggetto(DR)
                    _Intervento.Fornitore.Persona.GetOggetto(DR)
                    _Pratica.CLO.Add(_Intervento)
                    _ListaPra.Add(_Pratica)
                Next

            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListaPra
        End Function
        Public Shared Sub PresaInCarico(ByVal DM As DataManager, ID As Integer, DataPresaInCarico As Date)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select * from Pratiche Where IDDatiDocumento=" & ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                Dim DR As DataRow = DT.Rows(0)
                DR("DataPresaInCarico") = DataPresaInCarico
                DM.UpdateDataTable(DT, _StrSql.ToString)
            Else
                Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
        End Sub
#Region "MetodiRicerca"
        Public Shared Function ListaStati(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            If _IDUtente < 0 Then _IdDocumento = _IDUtente
            Dim dt As DataTable = ModelloDocumentoController.getStati(_IdDocumento)
            Return dt
        End Function

        Public Shared Function FillTariffarioTipoIncidente(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Return TariffarioController.GetTariffariTipoIncidente()
        End Function

        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _Partica As Pratica = PraticaController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_Partica.ModelloDocumento.ID)
        End Function
        Public Shared Function RicercaPratiche(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?, Optional ByVal Ordine As String = "") As Array
            Dim _StrSqlFrom As New StringBuilder
            Dim _StrSql As New StringBuilder
            Dim _StrSqlCampi As New StringBuilder
            Dim _StrSqlIntersect As New StringBuilder
            Dim _StrSqlWhere As New StringBuilder

            _StrSql.Append(" Select p.IdDatiDocumento,p.DataChiusura as DataChiusura,p.Numero,p.DataCreazione as DataSinistro")
            _StrSql.Append(",g.Nominativo as Gestore,p.Comune,p.Stato as Stato,p.IDUtenteOperatore,p.UtenteOperatore")
            _StrSql.Append(",p.IdStatoDocumento,p.DataAcquisizioneVerbale,isnull(p.ModuloFirmatoSulPosto,0) as ModuloFirmatoSulPosto")
            _StrSql.Append(",isnull(p.VeicoliDaInserire,0) as VeicoliDaInserire")
            _StrSql.Append(",p.Regione,p.Provincia,isnull(p.Circoscrizione,'') as Circoscrizione,p.IDTipoTariffarioTipoIncidente")
            _StrSql.Append(",p.DataAcquisizioneFoto,V.IDVeicolo,V.NumeroSerialeGPS,V.GPSAttivo,V.Telaio,V.Targa,cpf1.Nominativo as CLO")
            _StrSql.Append(",cpf1.IDCollegamentoPraticaFornitore,cpf1.DataChiamata,cpf1.DataArrivo,NumeroPratiche,V.SIC,P.Nominativo as EnteConvenzionato")
            _StrSql.Append(",(Select DetPra.Valore from DettaglioPratica DetPra inner join tipiTariffari TipTa on DetPra.IDTipoTariffario=TipTa.IDTipoTariffario and TipTa.Codice='C' where DetPra.IDDatiDocPratica=p.IdDatiDocumento) as Chiazza")
            _StrSql.Append(",(Select DetPra.Valore from DettaglioPratica DetPra inner join tipiTariffari TipTa on DetPra.IDTipoTariffario=TipTa.IDTipoTariffario and TipTa.Codice='S' where DetPra.IDDatiDocPratica=p.IdDatiDocumento) as Striscia")
            _StrSql.Append(",(Select DetPra.Valore from DettaglioPratica DetPra inner join tipiTariffari TipTa on DetPra.IDTipoTariffario=TipTa.IDTipoTariffario and TipTa.Codice='D' where DetPra.IDDatiDocPratica=p.IdDatiDocumento) as Detriti")
            _StrSql.Append(",p.DataRichiestaAttestazioneServizio,p.DataRicezioneAttestazioneServizio,p.IndirizzoIncidente")
            _StrSql.Append(",verb.DataPresaInCarico,verb.UtenteIncaricato,verb.MotivoSospensione")
            _StrSql.Append(",p.DataRichiestaVerbaleIntegrale,p.DataAcquisizioneVerbaleIntegrale,ComuneVerbalizzante=vi.Comune,Verbalizzante=vi.Nominativo")
            _StrSql.Append(",p.IDTipoAnnullamento,p.TipoAnnullamento")
            _StrSql.Append(" from (")
            _StrSql.Append(" select")
            If TopRighe.HasValue Then _StrSql.Append(" TOP @@TOPRIGHE")
            _StrSql.Append(" p.IdDatiDocumento,p.DataChiusura,p.Numero,p.DataCreazione ,p.Comune,p.Stato")
            _StrSql.Append(",p.IdStatoDocumento,p.DataAcquisizioneVerbale,p.ModuloFirmatoSulPosto")
            _StrSql.Append(",p.VeicoliDaInserire,p.Regione,p.Provincia,p.Circoscrizione,p.IDUtenteOperatore,p.UtenteOperatore")
            _StrSql.Append(",p.IDTipoTariffarioTipoIncidente,p.IDEnteConvenzionato,EntConv.Nominativo")
            _StrSql.Append(",p.DataRichiestaAttestazioneServizio,p.DataRicezioneAttestazioneServizio,p.IndirizzoIncidente")
            _StrSql.Append(",p.DataAcquisizioneFoto,COUNT(*) over() as NumeroPratiche")
            _StrSql.Append(",p.DataRichiestaVerbaleIntegrale,p.DataAcquisizioneVerbaleIntegrale")
            _StrSql.Append(",p.IdTipoCausaSversamento")
            _StrSql.Append(",p.IDTipoAnnullamento,p.TipoAnnullamento")
            _StrSql.Append(" from VistaPratiche p")

            ''Inizio a ragruppare i filtri
            If _HashTable.ContainsKey("Targa") Or _HashTable.ContainsKey("Telaio") Or _HashTable.ContainsKey("CartaServizi") Or _HashTable.ContainsKey("Assicurazione") Or _HashTable.ContainsKey("SIC") Or (_HashTable.ContainsKey("ConVeicoli") AndAlso Boolean.Parse(_HashTable("ConVeicoli").ToString)) Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct v.iddatidocpratica from VistaVeicoliPratiche v where v.cancellato=0")
                If _HashTable.ContainsKey("Targa") Then _StrSqlIntersect.Append(" and v.Targa like '%" & _HashTable("Targa").ToString & "%'")
                If _HashTable.ContainsKey("Telaio") Then _StrSqlIntersect.Append(" and v.Telaio like '%" & _HashTable("Telaio").ToString & "%'")
                If _HashTable.ContainsKey("SIC") Then _StrSqlIntersect.Append(" and v.SIC = " & Boolean.Parse(_HashTable("SIC")).ToBit.ToString)
                If _HashTable.ContainsKey("Assicurazione") Then _StrSqlIntersect.Append(" and v.Nominativo like '%" & _HashTable("Assicurazione").ToString & "%'")
                If _HashTable.ContainsKey("CartaServizi") Then
                    If _HashTable("CartaServizi") Then
                        _StrSqlIntersect.Append(" and v.idAgCliente  is not null")
                    Else
                        _StrSqlIntersect.Append(" and v.idAgCliente  is  null")
                    End If
                End If
            ElseIf _HashTable.ContainsKey("ConVeicoli") AndAlso Not Boolean.Parse(_HashTable("ConVeicoli").ToString) Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" (select IDDatiDocumento as iddatidocpratica from Pratiche ")
                _StrSqlIntersect.Append(" except select IDDatiDocPratica ")
                _StrSqlIntersect.Append(" from VistaVeicoliPratiche where Cancellato=0)")
            ElseIf _HashTable.ContainsKey("PraticheSospese") Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select IDDatiDocPratica ")
                _StrSqlIntersect.Append(" from VerificheVerbali where Cancellato=0 and VerbaleSospeso=1")
                _StrSqlIntersect.Append("  and IDDatiDocPratica not in (select IDDatiDocPratica from VerificheVerbali where Cancellato=0 and StatoVerifica=2)")
            End If


            If _HashTable.ContainsKey("Chia") Or _
              _HashTable.ContainsKey("TipoChiamante") Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct iddatidocumento as iddatidocpratica")
                _StrSqlIntersect.Append(" from CollegamentiChiamantiDocumenti ccd")
                _StrSqlIntersect.Append(" where 0=0")
                '_StrSqlIntersect.Append("   and ccd.DataCancellazione is null ")
                If _HashTable.ContainsKey("Chia") Then _StrSqlIntersect.Append(" and ccd.cognome like '%" & _HashTable("Chia").ToString.Replace("'", "''") & "%'")
                If _HashTable.ContainsKey("TipoChiamante") Then _StrSqlIntersect.Append(" and ccd.IDTipoChiamante =" & _HashTable("TipoChiamante").ToString)
            End If

            _StrSqlWhere.Append(" where 1=1 ")
            If _HashTable.ContainsKey("RichiedereFFOO") Then _StrSqlWhere.Append(" and isnull(p.VeicoliNonPresentiFFOO,0) = " & Boolean.Parse(_HashTable("RichiedereFFOO")).ToBit.ToString)
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Numero".ToLower
                        _StrSqlWhere.Append(" AND p.Numero='" & _HashTable(Prop).ToString & "'")
                    Case "ModuloFirmatoSulPosto".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then
                            _StrSqlWhere.Append(" AND p.ModuloFirmatoSulPosto is not null")
                        Else
                            _StrSqlWhere.Append(" AND p.ModuloFirmatoSulPosto is null")
                        End If
                    Case "InterventiComplessiAperti".ToLower
                        _StrSqlWhere.Append(" AND InterventoComplesso=1 and p.DataRicezioneAttestazioneServizio is null")

                    Case "InterventoComplesso".ToLower
                        _StrSqlWhere.Append(" AND InterventoComplesso =" & Boolean.Parse(_HashTable(Prop).ToString).ToBit.ToString & "")
                        'Case "SegnalazioneFoto".ToLower
                        '    If Boolean.Parse(_HashTable(Prop)) Then
                        '    _StrSqlWhere.Append(" AND p.DataAcquisizioneFoto is not null")
                        '    Else
                        '    _StrSqlWhere.Append(" AND p.DataAcquisizioneFoto is null")
                        '    End If
                    Case "DataAcquisizioneFotoDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataAcquisizioneFoto) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataAcquisizioneFotoAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataAcquisizioneFoto) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataAcquisizioneFotoVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then _StrSqlWhere.Append(" AND p.DataAcquisizioneFoto is null")

                    Case "IDStato".ToLower
                        _StrSqlWhere.Append(" AND p.IdStatoDocumento=" & _HashTable(Prop).ToString)
                    Case "CodiceStatoIn".ToLower
                        _StrSqlWhere.Append(" AND p.CodiceStato in (" & _HashTable(Prop).ToString & ")")
                    Case "IDStatoAmministrativo".ToLower
                        _StrSqlWhere.Append(" AND p.IDStatoAmministrativo=" & _HashTable(Prop).ToString)
                    Case "IDTipoTariffarioTipoIncidente".ToLower
                        _StrSqlWhere.Append(" AND p.IDTipoTariffarioTipoIncidente=" & _HashTable(Prop).ToString)
                    Case "UtenteOperatore".ToLower
                        _StrSqlWhere.Append(" AND p.UtenteOperatore like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                    Case "Circoscrizione".ToLower
                        _StrSqlWhere.Append(" AND p.Circoscrizione like '%" & _HashTable(Prop).ToString & "%'")
                    Case "Comune".ToLower
                        _StrSqlWhere.Append(" AND p.Comune='" & _HashTable(Prop).ToString.Replace("'", "''") & "'")
                    Case "Provincia".ToLower
                        _StrSqlWhere.Append(" AND p.Provincia='" & _HashTable(Prop).ToString.Replace("'", "''") & "'")
                    Case "Regione".ToLower
                        _StrSqlWhere.Append(" AND p.Regione='" & _HashTable(Prop).ToString.Replace("'", "''") & "'")
                    Case "DataCreazioneDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataCreazione) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataCreazioneAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataCreazione) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataChiusuraDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataChiusura) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataChiusuraAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataChiusura) <='" & _HashTable(Prop).ToString & "'")

                    Case "DataRichiestaVerbaleDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataRichiestaVerbale) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataRichiestaVerbaleAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataRichiestaVerbale) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataRichiestaVerbaleVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop).ToString) Then _StrSqlWhere.Append(" AND p.DataRichiestaVerbale is null")

                    Case "DataAcquisizioneVerbaleDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataAcquisizioneVerbale) >='" & _HashTable(Prop).ToString & "'")

                    Case "DataAcquisizioneVerbaleAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataAcquisizioneVerbale) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataAcquisizioneVerbaleVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then _StrSqlWhere.Append(" AND p.DataAcquisizioneVerbale is null")

                    Case "DataRichiestaVerbaleIntegraleDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataRichiestaVerbaleIntegrale) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataRichiestaVerbaleIntegraleAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataRichiestaVerbaleIntegrale) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataRichiestaVerbaleIntegraleVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop).ToString) Then _StrSqlWhere.Append(" AND p.DataRichiestaVerbaleIntegrale is null")

                    Case "DataAcquisizioneVerbaleIntegraleDal".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataAcquisizioneVerbaleIntegrale) >='" & _HashTable(Prop).ToString & "'")

                    Case "DataAcquisizioneVerbaleIntegraleAl".ToLower
                        _StrSqlWhere.Append(" AND convert(date,p.DataAcquisizioneVerbaleIntegrale) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataAcquisizioneVerbaleIntegraleVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then _StrSqlWhere.Append(" AND p.DataAcquisizioneVerbaleIntegrale is null")

                    Case "EntConv".ToLower
                        _StrSqlWhere.Append(" AND EntConv.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                    Case "DM460".ToLower
                        If Boolean.Parse(_HashTable(Prop).ToString) Then
                            _StrSqlIntersect.Append(" intersect")
                            _StrSqlIntersect.Append(" select distinct")
                            _StrSqlIntersect.Append(" v.iddatidocpratica")
                            _StrSqlIntersect.Append(" from")
                            _StrSqlIntersect.Append(" VistaDettagliPratiche v")
                            _StrSqlIntersect.Append(" where TipoTariffario='DM460'")
                            _StrSqlIntersect.Append(" and valore<>0")
                            _StrSqlIntersect.Append(" and v.cancellato=0")
                        End If
                    Case "Enti".ToLower, "Sup".ToLower, "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                        _StrSqlIntersect.Append(" from VistaFornitoriPratiche cpf")
                        _StrSqlIntersect.Append(" where cpf.Codice='" & Prop & "' ")
                        _StrSqlIntersect.Append(" and cpf.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        If Prop.ToLower = "Enti".ToLower AndAlso _HashTable.Contains("IDEnte") Then _
                            _StrSqlIntersect.Append(" and cpf.IDFornitore=" & _HashTable("IDEnte").ToString & "")
                        If Prop.ToLower = "CLO".ToLower AndAlso _HashTable.Contains("IDUtenteCLO") Then _
                           _StrSqlIntersect.Append(" and cpf.IDUtente=" & _HashTable("IDUtenteCLO").ToString & "")
                        _StrSqlIntersect.Append(" and cpf.cancellato=0")

                    Case "CLO".ToLower
                        _StrSqlWhere.Append(" and 0<(")
                        _StrSqlWhere.Append(" select count(*) from VistaFornitoriPratiche cpf ")
                        _StrSqlWhere.Append(" where cpf.Codice='CLO'  ")
                        _StrSqlWhere.Append(" and cpf.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        If Prop.ToLower = "CLO".ToLower AndAlso _HashTable.Contains("IDUtenteCLO") Then _
                           _StrSqlWhere.Append(" and cpf.IDUtente=" & _HashTable("IDUtenteCLO").ToString & "")
                        _StrSqlWhere.Append(" and cpf.cancellato=0")
                        _StrSqlWhere.Append(" and cpf.IDDatiDocPratica=p.IDDatiDocumento)")


                    Case "ModSA".ToLower, "Verb".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                        _StrSqlIntersect.Append(" from VistaFornitoriPratiche cpf")
                        _StrSqlIntersect.Append(" where CodiceTipoIntervento='" & Prop & "' ")
                        _StrSqlIntersect.Append(" and cpf.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        _StrSqlIntersect.Append(" and cpf.cancellato=0")

                    Case "Chia".ToLower

                    Case "Fatturate".ToLower

                        If Boolean.Parse(_HashTable(Prop).ToString) Then
                            _StrSqlWhere.Append(" AND p.IDDatiDocProforma IS not NULL")
                        Else
                            _StrSqlWhere.Append(" AND p.IDDatiDocProforma IS NULL")
                        End If

                    Case "IdTipoCausaSversamento".ToLower
                        _StrSqlWhere.Append(" and p.IdTipoCausaSversamento=" & _HashTable("IdTipoCausaSversamento").ToString)
                    Case "IDTipoAnnullamento".ToLower
                        _StrSqlWhere.Append(" and p.IDTipoAnnullamento=" & _HashTable("IDTipoAnnullamento").ToString)
                        _StrSqlWhere.Append(" and p.Stato='Annullata'")
                End Select
            Next

            If _StrSqlIntersect.Length > 0 Then
                Dim _Str As String = _StrSqlIntersect.ToString.Trim.TrimStart("intersect".ToArray)
                _Str = " INNER JOIN (" & _Str & " ) INTER ON P.IDDatiDocumento=INTER.iddatidocpratica"
                _StrSql.Append(_Str)
            End If
            _StrSql.Append(_StrSqlFrom)
            _StrSql.Append(" left outer join VistaFornitori EntConv ON p.IDEnteConvenzionato=EntConv.IDFornitore")
            _StrSql.Append(_StrSqlWhere)


            _StrSql.Append(" ORDER BY P.DataCreazione desc,P.Numero desc")

            _StrSql.Append(") p")

            _StrSql.Append(" left outer join (")
            _StrSql.Append(" Select iddatidocpratica,nominativo,IDCollegamentoPraticaFornitore,DataChiamata,DataArrivo")
            _StrSql.Append(" from VistaFornitoriPratiche cpf1   ")
            _StrSql.Append(" where cpf1.cancellato=0 and idtipointervento is null and codice='clo') cpf1")
            _StrSql.Append(" on cpf1.idDatiDocPratica=p.IdDatiDocumento ")
            _StrSql.Append(" left outer join (select distinct iddatidocpratica,nominativo")
            _StrSql.Append(" from VistaFornitoriPratiche where Codice='Enti' and IdTipoIntervento is null")
            _StrSql.Append(" AND cancellato=0) g on p.iddatidocumento=g.iddatidocpratica")
            _StrSql.Append(" left outer join (Select idDatiDocPratica,V.IDVeicolo")
            _StrSql.Append(" ,V.NumeroSerialeGPS,V.GPSAttivo,V.Telaio,V.Targa,cpv.SIC")
            _StrSql.Append(" from CollegamentiPraticheVeicoli CPV")
            _StrSql.Append(" INNER JOIN Veicoli V ON CPV.IDVeicolo=V.IDVeicolo where cancellato=0) v")
            _StrSql.Append(" on p.IdDatiDocumento=v.idDatiDocPratica ")


            _StrSql.Append(" left outer join (Select idDatiDocPratica,V.DataInserimento as DataPresaInCarico,U.Cognome+isnull(' '+u.nome,'') as UtenteIncaricato,MotivoSospensione ")
            _StrSql.Append(" from VerificheVerbali V")
            _StrSql.Append(" inner JOIN utenti u ON v.IDUtenteInserimento=u.IDUtente where v.cancellato=0 and v.DataVerifica is null) verb")
            _StrSql.Append(" on p.IdDatiDocumento=verb.idDatiDocPratica ")
            _StrSql.Append(" left outer join (select iddatidocpratica ,nominativo,c.Comune from VistaFornitoriPratiche  vfp left outer join comuni c on vfp.IDComune=c.IDComune where codiceTipoIntervento='Verb' AND cancellato=0 ) Vi on p.iddatidocumento=vi.iddatidocpratica ")


            If String.IsNullOrEmpty(Ordine) Then
                _StrSql.Append(" order by P.DataCreazione desc,p.IdDatiDocumento")
            Else
                _StrSql.Append(" ORDER BY " & Ordine)
            End If
            Return GetListaEDataTable(_StrSql.ToString, TopRighe)
        End Function
        Private Shared Function GetListaEDataTable(ByVal _StrSql As String, ByVal TopRighe As Integer?) As Array
            Dim _ListaPratica As New List(Of Pratica)
            Dim _objs(3) As Object
            Dim _Pratica As Pratica = Nothing
            Dim DM As New DataManager()
            Try
                Dim _StrSqlWeb As String = If(TopRighe.HasValue, _StrSql.Replace("@@TOPRIGHE".ToUpper, TopRighe.ToString), _StrSql)

                Dim DT As DataTable = DM.GetDataTable(_StrSqlWeb, 300)
                _objs(1) = If(TopRighe.HasValue, _StrSql.Replace("TOP @@TOPRIGHE".ToUpper, ""), _StrSql).Replace("ORDER BY P.DataCreazione desc,P.Numero desc", "")
                _objs(2) = If(DT.Rows.Count > 0, DT.Rows(0)("NumeroPratiche"), 0)
                For Each DR As DataRow In DT.Rows
                    Dim IDPratica As Integer = DR("IDDatiDocumento")
                    If _Pratica Is Nothing OrElse _Pratica.ID <> IDPratica Then
                        If _Pratica IsNot Nothing Then _ListaPratica.Add(_Pratica)

                        _Pratica = New Pratica
                        _Pratica.GetOggetto(DR)
                        _Pratica.Zona.GetOggetto(DR)
                        If DataUtility.EsisteCampoDB(DR, "Gestore") AndAlso DR("Gestore") IsNot DBNull.Value Then
                            Dim _Ente = New Fornitore
                            _Ente.Persona.Cognome = DR("Gestore")
                            _Ente.TipoFornitore.Codice = "Enti"
                            _Pratica.Fornitori.Add(_Ente)
                        End If
                    End If

                    If DataUtility.EsisteCampoDB(DR, "IDCollegamentoPraticaFornitore") AndAlso DR("IDCollegamentoPraticaFornitore") IsNot DBNull.Value Then
                        Dim Appo As Integer = DR("IDCollegamentoPraticaFornitore")
                        If _Pratica.CLO.FindIndex(Function(_CLO) _CLO.ID.HasValue AndAlso _CLO.ID = Appo) = -1 Then
                            Dim _CLO = New InterventoPratica
                            _CLO.GetOggetto(DR)
                            _CLO.Fornitore.Persona.Cognome = DR("CLO")
                            _Pratica.CLO.Add(_CLO)
                        End If
                    End If

                    If DataUtility.EsisteCampoDB(DR, "IDVeicolo") AndAlso DR("IDVeicolo") IsNot DBNull.Value Then
                        Dim Appo As Integer = DR("IDVeicolo")
                        If _Pratica.Veicoli.FindIndex(Function(_Veic) _Veic.ID = Appo) = -1 Then
                            Dim _Veicolo = New Veicolo
                            _Veicolo.GetOggetto(DR)
                            _Pratica.Veicoli.Add(_Veicolo)
                        End If
                    End If
                Next
                If _Pratica IsNot Nothing Then _ListaPratica.Add(_Pratica)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            _objs(0) = _ListaPratica
            Return _objs
        End Function


        Public Shared Function RicercaCentrale(ByVal DM As DataManager, ByVal _HashTable As Hashtable) As List(Of Pratica)
            Dim _StrSqlFrom As New StringBuilder
            Dim _StrSql As New StringBuilder
            Dim _StrSqlCampi As New StringBuilder
            Dim _StrSqlIntersect As New StringBuilder
            Dim _StrSqlWhere As New StringBuilder

            _StrSql.Append(" select  ")
            _StrSql.Append(" p.IDDatiDocumento ")
            _StrSql.Append(" ,dd.Numero ")
            _StrSql.Append(" ,dd.DataCreazione ")
            _StrSql.Append(" ,p.DataChiusura ")
            _StrSql.Append(" ,Gestore=e.Nominativo ")
            _StrSql.Append(" ,t.comune ")
            _StrSql.Append(" ,t.Circoscrizione ")
            _StrSql.Append(" ,ds.Stato ")
            _StrSql.Append(" ,QtaVeicoli=(select count(*) from CollegamentiPraticheVeicoli c  ")
            _StrSql.Append(" where c.IDDatiDocPratica=p.IDDatiDocumento and  ")
            _StrSql.Append(" c.DataCancellazione is null) ")
            _StrSql.Append(" ,CLO=f.Nominativo ")
            _StrSql.Append(" ,f.DataChiamata ")
            _StrSql.Append(" ,f.DataArrivo ")
            _StrSql.Append(" from Pratiche p ")
            _StrSql.Append(" inner join DatiDocumenti dd on p.IDDatiDocumento=dd.IDDatiDocumento ")
            _StrSql.Append(" inner join DocumentiStati ds on dd.IDStatoDocumento=ds.IDStatoDocumento ")
            _StrSql.Append(" inner join VistaGeografia t on p.IDTratta=t.IDTratta ")
            _StrSql.Append(" left outer join  ")
            _StrSql.Append(" ( ")
            _StrSql.Append(" select  ")
            _StrSql.Append(" pf.IDDatiDocPratica ")
            _StrSql.Append(" ,U.Cognome+isnull(' '+u.nome,'') as Nominativo ")
            _StrSql.Append(" ,pf.DataChiamata ")
            _StrSql.Append(" ,pf.DataArrivo ")
            _StrSql.Append(" from CollegamentiPraticheFornitori pf with(nolock) ")
            _StrSql.Append(" inner join Fornitori f with(nolock) on pf.IDFornitore=f.IDFornitore ")
            _StrSql.Append(" inner join TipiFornitori tf with(nolock) on f.IDTipoFornitore=tf.IDTipoFornitore and tf.codice='clo' ")
            _StrSql.Append(" inner join Utenti u with(nolock) on f.IDUtente=u.IDUtente ")
            _StrSql.Append(" where pf.IDTipoIntervento is null and pf.DataCancellazione is null ")
            _StrSql.Append(" ) f on p.IDDatiDocumento=f.IDDatiDocPratica  ")
            _StrSql.Append(" left outer join  ")
            _StrSql.Append(" ( ")
            _StrSql.Append(" select  ")
            _StrSql.Append(" pf.IDDatiDocPratica ")
            _StrSql.Append(" ,U.Cognome+isnull(' '+u.nome,'') as Nominativo ")
            _StrSql.Append(" from CollegamentiPraticheFornitori pf with(nolock) ")
            _StrSql.Append(" inner join Fornitori f with(nolock) on pf.IDFornitore=f.IDFornitore ")
            _StrSql.Append(" inner join TipiFornitori tf with(nolock) on f.IDTipoFornitore=tf.IDTipoFornitore and tf.codice='enti' ")
            _StrSql.Append(" inner join Utenti u with(nolock) on f.IDUtente=u.IDUtente ")
            _StrSql.Append(" where pf.IDTipoIntervento is null and pf.DataCancellazione is null ")
            _StrSql.Append(" ) e on p.IDDatiDocumento=e.IDDatiDocPratica  ")

          
            ''Inizio a ragruppare i filtri
            If _HashTable.ContainsKey("Targa") Or _HashTable.ContainsKey("Telaio") Or _
                _HashTable.ContainsKey("CartaServizi") Or _
                _HashTable.ContainsKey("Assicurazione") Or _HashTable.ContainsKey("SIC") Or (_HashTable.ContainsKey("ConVeicoli") AndAlso Boolean.Parse(_HashTable("ConVeicoli").ToString)) Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct v.iddatidocpratica from VistaVeicoliPratiche v")
                _StrSqlIntersect.Append(" where v.cancellato=0")
                If _HashTable.ContainsKey("Targa") Then _StrSqlIntersect.Append(" and v.Targa like '%" & _HashTable("Targa").ToString & "%'")
                If _HashTable.ContainsKey("Telaio") Then _StrSqlIntersect.Append(" and v.Telaio like '%" & _HashTable("Telaio").ToString & "%'")
                If _HashTable.ContainsKey("SIC") Then _StrSqlIntersect.Append(" and v.SIC = " & Boolean.Parse(_HashTable("SIC")).ToBit.ToString)
                If _HashTable.ContainsKey("Assicurazione") Then _StrSqlIntersect.Append(" and v.Nominativo like '%" & _HashTable("Assicurazione").ToString & "%'")
                If _HashTable.ContainsKey("CartaServizi") Then
                    If _HashTable("CartaServizi") Then
                        _StrSqlIntersect.Append(" and v.idAgCliente  is not null")
                    Else
                        _StrSqlIntersect.Append(" and v.idAgCliente  is  null")
                    End If
                End If

                End If


                _StrSqlWhere.Append(" where 1=1 ")
                For Each Prop As String In _HashTable.Keys
                    Select Case Prop.ToLower
                        Case "Numero".ToLower
                            _StrSqlWhere.Append(" AND dd.Numero='" & _HashTable(Prop).ToString & "'")
                        Case "IDStato".ToLower
                            _StrSqlWhere.Append(" AND dd.IdStatoDocumento=" & _HashTable(Prop).ToString)
                        Case "CodiceStatoIn".ToLower
                            _StrSqlWhere.Append(" AND ds.Codice in (" & _HashTable(Prop).ToString & ")")
                        Case "IDTipoTariffarioTipoIncidente".ToLower
                            _StrSqlWhere.Append(" AND p.IDTipoTariffarioTipoIncidente=" & _HashTable(Prop).ToString)
                        Case "Circoscrizione".ToLower
                            _StrSqlWhere.Append(" AND t.Circoscrizione like '%" & _HashTable(Prop).ToString & "%'")
                        Case "Comune".ToLower
                            _StrSqlWhere.Append(" AND t.Comune='" & _HashTable(Prop).ToString & "'")
                        Case "Provincia".ToLower
                            _StrSqlWhere.Append(" AND t.Provincia='" & _HashTable(Prop).ToString & "'")
                        Case "Regione".ToLower
                            _StrSqlWhere.Append(" AND t.Regione='" & _HashTable(Prop).ToString & "'")
                        Case "Enti".ToLower, "CLO".ToLower, "Sup".ToLower, "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                            _StrSqlIntersect.Append(" intersect")
                            _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                            _StrSqlIntersect.Append(" from VistaFornitoriPratiche cpf")
                            _StrSqlIntersect.Append(" where cpf.Codice='" & Prop & "' ")
                            _StrSqlIntersect.Append(" and cpf.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                            If Prop.ToLower = "Enti".ToLower AndAlso _HashTable.Contains("IDEnte") Then _
                                _StrSqlIntersect.Append(" and cpf.IDFornitore=" & _HashTable(Prop).ToString & "")
                            _StrSqlIntersect.Append(" and cpf.cancellato=0")

                    End Select
                Next

                If _StrSqlIntersect.Length > 0 Then
                    Dim _Str As String = _StrSqlIntersect.ToString.Trim.TrimStart("intersect".ToArray)
                    _Str = " INNER JOIN (" & _Str & " ) INTER ON P.IDDatiDocumento=INTER.iddatidocpratica"
                    _StrSql.Append(_Str)
                End If
                _StrSql.Append(_StrSqlFrom)
                _StrSql.Append(_StrSqlWhere)

                _StrSql.Append(" ORDER BY dd.DataCreazione desc,dd.Numero desc")


                Return GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of Pratica)
            Dim _ListaPratiche As New List(Of Pratica)
            Dim _Pratica As Pratica
              Dim DM As New DataManager()
            Try

                Dim DT As DataTable = DM.GetDataTable(_StrSql)


                For Each DR As DataRow In DT.Rows

                    _Pratica = _ListaPratiche.Find(Function(f) f.ID = CInt(DR("IDDatiDocumento")))
                    If _Pratica Is Nothing Then
                        _Pratica = New Pratica
                        _Pratica.GetOggetto(DR)
                        _Pratica.Zona.GetOggetto(DR)
                        If DataUtility.EsisteCampoDB(DR, "Gestore") AndAlso DR("Gestore") IsNot DBNull.Value Then
                            Dim _Ente = New Fornitore
                            _Ente.Persona.Cognome = DR("Gestore")
                            _Ente.TipoFornitore.Codice = "Enti"
                            _Pratica.Fornitori.Add(_Ente)
                        End If
                        _ListaPratiche.Add(_Pratica)
                    End If

                    Dim _CLO = New InterventoPratica
                    _CLO.GetOggetto(DR)
                    _CLO.Fornitore.Persona.Cognome = DR("CLO")
                    _Pratica.CLO.Add(_CLO)

                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _ListaPratiche
        End Function

        Public Shared Function GetPecPratica(ByVal _Indirizzo As String, IDDatiDocPratica As Integer?, IDVeicolo As Integer?, ByVal _top As Integer?) As List(Of String)
            Dim dm As New DataManager
            Dim Pec As New List(Of String)

            Try

                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select distinct")
                If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                _StrSql.Append(" c.Valore ")
                _StrSql.Append(" from VistaVeicoliPratiche v ")
                _StrSql.Append(" inner join VistaContattiUtenti c on v.IDUtente=c.idutente and c.Codice='pec' and c.predefinito=1 ")
                _StrSql.Append(" where  ")
                _StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                _StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                '_StrSql.Append(" union   ")
                '_StrSql.Append(" select distinct")
                'If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                '_StrSql.Append(" pec ")
                '_StrSql.Append(" from VistaVeicoliPratiche v ")
                '_StrSql.Append(" inner join Liquidatori c on v.IDliquidatore=c.IDliquidatore and len(pec)>0 ")
                '_StrSql.Append(" where  ")
                '_StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                '_StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                _StrSql.Append(" union   ")
                _StrSql.Append(" select distinct")
                If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                _StrSql.Append(" email ")
                _StrSql.Append(" from VistaVeicoliPratiche v ")
                _StrSql.Append(" inner join Liquidatori c on v.IDliquidatore=c.IDliquidatore and len(email)>0 ")
                _StrSql.Append(" where  ")
                _StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                _StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                '_StrSql.Append("  union ")
                '_StrSql.Append("  select distinct ")
                'If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                '_StrSql.Append("  c.Valore   ")
                '_StrSql.Append("  from VistaVeicoliPratiche v   ")
                '_StrSql.Append("  inner join Fornitori f on v.IDFornitoreCentroLiquidazione=f.IDFornitore   ")
                '_StrSql.Append("  inner join VistaContattiUtenti c on f.IDUtente=c.idutente and c.Codice='pec' and c.predefinito=1   ")
                '_StrSql.Append(" where  ")
                '_StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                '_StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                _StrSql.Append("  union     ")
                _StrSql.Append("  select distinct ")
                If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                _StrSql.Append("  c.Valore   ")
                _StrSql.Append("  from VistaVeicoliPratiche v   ")
                _StrSql.Append("  inner join Fornitori f on v.IDFornitoreCentroLiquidazione=f.IDFornitore   ")
                _StrSql.Append("  inner join VistaContattiUtenti c on f.IDUtente=c.idutente and c.Codice='email' and c.predefinito=1   ")
                _StrSql.Append(" where  ")
                _StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                _StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                _StrSql.Append("  union     ")
                _StrSql.Append("  select distinct ")
                If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                _StrSql.Append("  c.Valore   ")
                _StrSql.Append("  from VistaVeicoliPratiche v   ")
                _StrSql.Append("  inner join Assicurazioni f on v.IDAssicurazioneDivisione=f.IDAssicurazione   ")
                _StrSql.Append("  inner join VistaContattiUtenti c on f.IDUtente=c.idutente and c.Codice='pec' and c.predefinito=1   ")
                _StrSql.Append(" where  ")
                _StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                _StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                '_StrSql.Append("  union     ")
                '_StrSql.Append("  select distinct ")
                'If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
                '_StrSql.Append("  c.Valore   ")
                '_StrSql.Append("  from VistaVeicoliPratiche v   ")
                '_StrSql.Append("  inner join Assicurazioni f on v.IDAssicurazioneDivisione=f.IDAssicurazione   ")
                '_StrSql.Append("  inner join VistaContattiUtenti c on f.IDUtente=c.idutente and c.Codice='email' and c.predefinito=1   ")
                '_StrSql.Append(" where  ")
                '_StrSql.Append(" IDDatiDocPratica= " & IDDatiDocPratica.ToString)
                '_StrSql.Append(" and IDVeicolo= " & IDVeicolo.ToString)
                Dim dt As DataTable = dm.GetDataTable(_StrSql.ToString)

                For Each dr As DataRow In dt.Rows
                    Pec.Add(dr("Valore"))
                Next

            Catch ex As Exception

            Finally
                dm.Dispose()
            End Try

            Return Pec

        End Function

        Public Shared Function InseritaInIterLiquidativo(ByVal IDDatiDocPratica As Integer?) As Boolean
            Dim dm As New DataManager
            Dim ret As Boolean = False
            If IDDatiDocPratica.HasValue Then
                Try
                    Dim obj As Object = dm.ExScalarSql("Select count(*) from IterLiquidativi where cancellato=0 and IDDatiDocPratica=" & IDDatiDocPratica)
                    If obj IsNot Nothing AndAlso obj IsNot DBNull.Value AndAlso obj > 0 Then ret = True

                Catch ex As Exception
                Finally
                    dm.Dispose()
                End Try
            End If
            Return ret
        End Function

#End Region

    End Class
End Namespace
