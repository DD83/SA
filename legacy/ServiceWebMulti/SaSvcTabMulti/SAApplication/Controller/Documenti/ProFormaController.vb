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


    Public Class ProFormaController

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As ProForma
            Dim _ProForma As New ProForma
            _ProForma.ModelloDocumento.Codice = "Pro"
            _ProForma = DocumentoController.getOggetto(IDUtente, IDCommittente, _ProForma)
            Return _ProForma
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As Proforma
            Dim _ProForma As New Proforma
            _ProForma.ModelloDocumento.Codice = Codice
            _ProForma = DocumentoController.getOggetto(IDUtente, IDCommittente, _ProForma)
            Return _ProForma
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Proforma
            Dim _StrSql As StringBuilder
            Dim _ProForma As New Proforma
            _ProForma.ID = IDDatiDocumento
            _ProForma = DocumentoController.getOggetto(DM, _ProForma, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append("select *")
                _StrSql.Append(" ,idIterLiquidativo=(select idIterLiquidativo from IterLiquidativi il where il.idDatiDocProforma=P.IDDatiDocumento)")
                _StrSql.Append(" from")
                _StrSql.Append(" DatiDocumenti DD ")
                _StrSql.Append(" INNER JOIN Proforme P ON DD.IDDatiDocumento=P.IDDatiDocumento")
                _StrSql.Append(" Where DD.IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _ProForma.GetOggetto(DT.Rows(0))
                    If _ProForma.Pratica.ID.HasValue Then
                        _ProForma.Pratica = PraticaController.GetOggetto(DM, IDUtente, _ProForma.Pratica.ID)
                    End If
                Else
                    Throw New GretaEasyEccezione("Documento Proforma non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _ProForma
        End Function


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _ProForma As ProForma) As ProForma
            Dim _StrSql As StringBuilder
            Try
                _ProForma.Pratica = PraticaController.Aggiorna(DM, _ProForma.Pratica)
                _ProForma = DocumentoController.Aggiorna(DM, _ProForma)
                _ProForma.DataOperazione = Now
                _StrSql = New StringBuilder("Select * from Proforme where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ProForma.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ProForma = AggiornaListeProprieta(DM, _ProForma)
            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _ProForma
        End Function

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ProForma As ProForma) As ProForma

            Dim _StrSql As StringBuilder
            If _ProForma.ID > 0 Then
                _ProForma.Pratica = PraticaController.Aggiorna(DM, _ProForma.Pratica)
                _ProForma = DocumentoController.Aggiorna(DM, _ProForma)
                _ProForma.DataOperazione = Now
                _StrSql = New StringBuilder("Select * from Proforme where IDDatiDocumento=" & _ProForma.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _ProForma.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                    _ProForma = AggiornaListeProprieta(DM, _ProForma)
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _ProForma = Inserisci(DM, _ProForma)
            End If

            Return _ProForma

        End Function
        Private Shared Function AggiornaListeProprieta(ByVal DM As DataManager, ByVal _Proforma As Proforma) As Proforma

            For Each _ImportoLiquidato As ImportoLiquidato In _Proforma.Importi
                _ImportoLiquidato.IdUtente = _Proforma.IDUtente
                _ImportoLiquidato.IdDatiDocProForma = _Proforma.ID
                _ImportoLiquidato.IdUtenteCreazione = _Proforma.IDUtente
                _ImportoLiquidato.DataCreazione = Now
                _ImportoLiquidato.IdUtente = _Proforma.IDUtente
                _ImportoLiquidato.DataOperazione = _Proforma.DataOperazione
                _ImportoLiquidato = ImportoLiquidatoController.Aggiorna(DM, _ImportoLiquidato)
            Next
            For Each _Tariffario As Tariffario In _Proforma.Tariffari
                _Tariffario.IDProforma = _Proforma.ID
                _Tariffario.IdUtenteCreazione = _Proforma.IDUtente
                _Tariffario.DataCreazione = Now
                _Tariffario.IdUtente = _Proforma.IDUtente
                _Tariffario.DataOperazione = _Proforma.DataOperazione
                TariffarioController.Aggiorna(DM, _Tariffario)
            Next
            Return _Proforma
        End Function


        Public Shared Function Ricerca(ByVal _ProForma As ProForma) As System.Collections.Generic.List(Of ProForma)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of ProForma)
            Try
                Dim _StrSql As New StringBuilder
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New ProForma
                    _Doc.GetOggetto(Dr)
                    Dim _ModDoc As New ModelloDocumento
                    _ModDoc.GetOggetto(Dr)
                    _Doc.ModelloDocumento = _ModDoc
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function

        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Proforma As Proforma, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa) '(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer, ByVal NomeReport As String) As Byte()
            Dim _DS As DataSet = Nothing
            Dim _par As List(Of SqlClient.SqlParameter)
            Dim d As DocumentoController

            For Each _Stampa As Stampa In _Stampe
                d = New DocumentoController
                _par = New List(Of SqlClient.SqlParameter)
                _par.Add(New SqlClient.SqlParameter("@IDDatiDocumento", _Proforma.ID))
                _par.Add(New SqlClient.SqlParameter("@StampaFattura", Boolean.Parse(Not String.IsNullOrEmpty(_Stampa.Stato)).ToBit))
                _DS = DM.GetDataSetByProcedure("up_StampaProforma", _par)
                _DS.Tables(0).TableName = "Proforme_Pratica"
                _DS.Tables(1).TableName = "Proforme_Fornitori"
                _DS.Tables(2).TableName = "Proforme_FornitoriIntervenuti"
                _DS.Tables(3).TableName = "Proforme_Veicoli"
                _DS.Tables(4).TableName = "Proforme_Importi"
                _DS.Tables(5).TableName = "Proforme_ImportiLiquidati"
                _DS.Tables(6).TableName = "Proforme_Proforma"
                _DS.Tables(7).TableName = "Proforme_Assicurazioni"
                _DS.Tables(8).TableName = "Proforme_DistanziatoreFatturaProforma"
                _DS.Tables(9).TableName = "Proforme_DettaglioRipristinoStradale"
                _DS.Tables(10).TableName = "Proforme_Tariffario"
                _DS.Tables(11).TableName = "Proforme_Fattura"

                _Stampa.Risorsa.Chiave1 = _Proforma.ModelloDocumento.Committente.ID.ToString
                _Stampa.Risorsa.Chiave2 = _Proforma.ID.ToString
                _Stampa.Risorsa.Chiave3 = _Stampa.FileStampa
                _Stampa.Risorsa.Chiave4 = "pdf"
                _Stampa.Risorsa.Versione = 999
                _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)
            Next

            Return _Stampe


        End Function

        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _Proforma As Proforma = ProFormaController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_Proforma.ModelloDocumento.ID)
        End Function

        Public Shared Function AccodataViaPec(ByVal IDDatiDocProforma As Integer?) As Boolean
            Dim dm As New DataManager
            Dim ret As Boolean = False
            If IDDatiDocProforma.HasValue Then
                Try
                    Dim obj As Object = dm.ExScalarSql("Select count(*) from ProformeViaPEC where iddatidocProforma=" & IDDatiDocProforma)
                    If obj IsNot Nothing AndAlso obj IsNot DBNull.Value AndAlso Convert.ToInt32(obj) > 0 Then ret = True
                Catch ex As Exception
                Finally
                    dm.Dispose()
                End Try
            End If
            Return ret
        End Function


        Public Shared Function InseritaInIterLiquidativo(ByVal IDDatiDocProforma As Integer?) As Boolean
            Dim dm As New DataManager
            Dim ret As Boolean = False
            If IDDatiDocProforma.HasValue Then
                Try
                    Dim obj As Object = dm.ExScalarSql("Select count(*) from IterLiquidativi where cancellato=0 and IDDatiDocProforma=" & IDDatiDocProforma)
                    If obj IsNot Nothing AndAlso obj IsNot DBNull.Value AndAlso obj > 0 Then ret = True

                Catch ex As Exception
                Finally
                    dm.Dispose()
                End Try
            End If
            Return ret
        End Function


        Public Shared Function RicercaProforme(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As Array
            Dim _StrSqlFrom As New StringBuilder
            Dim _StrSql As New StringBuilder
            Dim _StrSqlIntersect As New StringBuilder
            Dim _StrSqlWhere As New StringBuilder
            Dim _AssicurazioneLiquidatrica As String = ""

            _StrSql.Append(" select  p.IdDatiDocumento ,p.Numero ,p.DataDocumento ,p.IdDatiDocPratica ")
            _StrSql.Append(" ,p.NumeroPratica ,p.DataSinistro ,p.Stato as StatoProforma ,p.ImportoTotale ")
            _StrSql.Append(" ,p.ImportoLiquidato as ImportoLiquidatoProforma ,p.Regione ,p.Provincia ,p.Comune  ")
            _StrSql.Append(" ,p.IdStatoDocumento ,p.IdTipoTariffario ,g.Nominativo as gestore ,p.indirizzoincidente ")
            _StrSql.Append(" ,p.DataAcquisizioneFoto ,Verb.fornitoreIntervenuto as Verbalizzante ,Verb.Comune as ComuneVerbalizzante ")
            _StrSql.Append(" ,DataAcquisizioneVerbaleIntegrale=(select p0.DataAcquisizioneVerbaleIntegrale  from VistaProforme p0 where p0.IDDatiDocumento=p.IDDatiDocumento) ")
            _StrSql.Append(" ,Chia.fornitoreIntervenuto as Chiamante ,Chia.Comune  as ComuneChiamante ,v.IDVeicolo ,v.Modello ,v.Marca ")
            _StrSql.Append(" ,v.Targa ,v.Telaio ,v.Nominativo as Assicurazione ,v.NumeroPolizza, v.NumeroSinistro,v.CodCompagnia,v.CodiceAgenzia,v.AnnoEsercizio, v.Infragruppo,v.ResponsabileCivile ,l.IDImportoLiquidato ")
            _StrSql.Append(" ,l.NumeroFattura ,l.DataLiquidazione ,l.Assicurazione as AssicurazioneLiquidata ,l.ImportoLiquidato ")
            _StrSql.Append(" ,p.NumeroRighe ,p.TotaleProforme ,p.TotaleLiquidato ,p.TotaleNonLiquidato,P.Nominativo as EnteConvenzionato ")
            _StrSql.Append(" ,p.InterventoComplesso ")
            _StrSql.Append(" ,(Select DetPra.Valore from DettaglioPratica DetPra  inner join tipiTariffari TipTa on DetPra.IDTipoTariffario=TipTa.IDTipoTariffario and TipTa.Codice='C' where DetPra.IDDatiDocPratica=p.IdDatiDocPratica) as Chiazza")
            _StrSql.Append(" ,(Select DetPra.Valore from DettaglioPratica DetPra  inner join tipiTariffari TipTa on DetPra.IDTipoTariffario=TipTa.IDTipoTariffario and TipTa.Codice='S' where DetPra.IDDatiDocPratica=p.IdDatiDocPratica) as Striscia")
            _StrSql.Append(" ,(Select DetPra.Valore from DettaglioPratica DetPra  inner join tipiTariffari TipTa on DetPra.IDTipoTariffario=TipTa.IDTipoTariffario and TipTa.Codice='D' where DetPra.IDDatiDocPratica=p.IdDatiDocPratica) as Detriti")
            _StrSql.Append(" ,CostoCLO=p.costo")
            _StrSql.Append(" ,CostoFornitoreEsterno=p.costoFE")
            _StrSql.Append(" ,IDIterLiquidativo")

            _StrSql.Append(" from (")
            _StrSql.Append(" select  ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP @@TOPRIGHE ")
            _StrSql.Append("  p.IdDatiDocumento ,p.Numero ,p.DataDocumento ,p.IdDatiDocPratica ")
            _StrSql.Append(" ,p.NumeroPratica ,p.DataSinistro ,p.Stato ,p.ImportoTotale ,p.DataAcquisizioneFoto")
            _StrSql.Append(" ,p.Regione ,p.Provincia ,p.Comune ,p.IdStatoDocumento,p.IDEnteConvenzionato,EntConv.Nominativo ")
            _StrSql.Append(" ,p.InterventoComplesso ")
            _StrSql.Append(" ,p.IdTipoTariffario,p.indirizzoincidente ,isnull(liq.ImportoLiquidato,0)  as ImportoLiquidato")
            _StrSql.Append(" ,count(*)  over() as NumeroRighe")
            _StrSql.Append(" , Sum(p.ImportoTotale) over() as TotaleProforme")
            _StrSql.Append(" ,sum(ImportoLiquidato) over() as TotaleLiquidato")
            _StrSql.Append(" ,sum(p.ImportoTotale- isnull(liq.ImportoLiquidato,0)) over() as TotaleNonLiquidato")
            _StrSql.Append(" ,pr.costo")
            _StrSql.Append(" ,pr.costoFE")
            _StrSql.Append(" ,IDIterLiquidativo = (select top 1 IDIterLiquidativo from IterLiquidativi where IDDatiDocProforma=p.idDatiDocumento)")
            _StrSql.Append(" from")
            _StrSql.Append(" VistaProforme p ")
            _StrSql.Append(" inner join pratiche pr on p.iddatidocPratica=pr.iddatidocumento ")


            _StrSqlWhere.Append(" Where 1=1 ")

            If _HashTable.ContainsKey("Targa") Or _
                _HashTable.ContainsKey("Telaio") Or _
                _HashTable.ContainsKey("Assicurazione") Or _
                _HashTable.ContainsKey("NumeroPolizza") Or _
                _HashTable.ContainsKey("NumeroSinistro") Or _
                _HashTable.ContainsKey("ResponsabileCivile") Or _
                _HashTable.ContainsKey("GruppoAssicurativo") Or _
                _HashTable.ContainsKey("Infragruppo") Or _
                _HashTable.ContainsKey("AssicurazioneDivisione") Then

                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct ")
                _StrSqlIntersect.Append(" v.iddatidocpratica")
                _StrSqlIntersect.Append(" from")
                _StrSqlIntersect.Append(" VistaVeicoliPratiche v")
                _StrSqlIntersect.Append(" where v.cancellato=0")

                If _HashTable.ContainsKey("Targa") Then _StrSqlIntersect.Append(" and v.Targa like '%" & _HashTable("Targa").ToString & "%'")
                If _HashTable.ContainsKey("Telaio") Then _StrSqlIntersect.Append(" and v.Telaio like '%" & _HashTable("Telaio").ToString & "%'")
                If _HashTable.ContainsKey("Assicurazione") Then _StrSqlIntersect.Append(" and v.Nominativo like '%" & _HashTable("Assicurazione").ToString & "%'")
                If _HashTable.ContainsKey("NumeroPolizza") Then _StrSqlIntersect.Append(" and v.NumeroPolizza like '" & _HashTable("NumeroPolizza").ToString & "%'")
                If _HashTable.ContainsKey("NumeroSinistro") Then _StrSqlIntersect.Append(" and v.NumeroSinistro like '%" & _HashTable("NumeroSinistro").ToString & "%'")
                If _HashTable.ContainsKey("ResponsabileCivile") Then _StrSqlIntersect.Append(" and isnull(v.ResponsabileCivile,0) =" & Boolean.Parse(_HashTable("ResponsabileCivile")).ToBit.ToString)
                If _HashTable.ContainsKey("Infragruppo") Then _StrSqlIntersect.Append(" and isnull(Infragruppo,0) =" & Boolean.Parse(_HashTable("Infragruppo")).ToBit.ToString)
                If _HashTable.ContainsKey("GruppoAssicurativo") Then _StrSqlIntersect.Append(" and v.NominativoGruppo like '%" & _HashTable("GruppoAssicurativo").ToString & "%'")
                If _HashTable.ContainsKey("AssicurazioneDivisione") Then _StrSqlIntersect.Append(" and v.NominativoDivisione like '%" & _HashTable("AssicurazioneDivisione").ToString & "%'")
            End If


            If _HashTable.ContainsKey("DataLiquidazioneDa") Or _
               _HashTable.ContainsKey("DataLiquidazioneA") Or _
               _HashTable.ContainsKey("NumeroFattura") Or _
               _HashTable.ContainsKey("NumeroFatturaDa") Or _
               _HashTable.ContainsKey("NumeroFatturaA") Or _
               (_HashTable.ContainsKey("ImportiConcordatiNonLiquidati") AndAlso CBool(_HashTable("ImportiConcordatiNonLiquidati"))) Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct ")
                _StrSqlIntersect.Append(" v.iddatidocpratica")
                _StrSqlIntersect.Append(" from VistaImportiLiquidatiProforma p")
                _StrSqlIntersect.Append(" INNER JOIN VistaProforme V ON p.IDDatiDocProforma=V.IDDatiDocProforma")
                _StrSqlIntersect.Append(" where  p.cancellato=0")
                If _HashTable.ContainsKey("DataLiquidazioneDa") Then _StrSqlIntersect.Append(" and CAST(FLOOR(CAST(DataLiquidazione AS FLOAT)) AS DATETIME) >='" & _HashTable("DataLiquidazioneDa").ToString & "'")
                If _HashTable.ContainsKey("DataLiquidazioneA") Then _StrSqlIntersect.Append(" and CAST(FLOOR(CAST(DataLiquidazione AS FLOAT)) AS DATETIME) <='" & _HashTable("DataLiquidazioneA").ToString & "'")
                If _HashTable.ContainsKey("NumeroFattura") Then _StrSqlIntersect.Append(" and NumeroFattura like '" & _HashTable("NumeroFattura").ToString & "%'")
                If _HashTable.ContainsKey("NumeroFatturaDa") Then _StrSqlIntersect.Append(" and right('0000000000'+NumeroFattura,10) >=right('0000000000'+'" & _HashTable("NumeroFatturaDa").ToString & "',10)")
                If _HashTable.ContainsKey("NumeroFatturaA") Then _StrSqlIntersect.Append(" and right('0000000000'+NumeroFattura,10) <=right('0000000000'+'" & _HashTable("NumeroFatturaA").ToString & "',10)")
                If _HashTable.ContainsKey("ImportiConcordatiNonLiquidati") AndAlso CBool(_HashTable("ImportiConcordatiNonLiquidati")) Then
                    _StrSqlIntersect.Append(" and p.ImportoConcordato is not null and p.ImportoConcordato<>'' and p.DataLiquidazione is null ")
                End If
            End If




            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "NumeroPratica".ToLower
                        _StrSqlWhere.Append(" AND p.NumeroPratica='" & _HashTable(Prop).ToString & "'")
                    Case "IBAN".ToLower
                        _StrSqlWhere.Append("  and p.IBAN='" & _HashTable(Prop).ToString & "'")
                    Case "SegnalazioneFoto".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then
                            _StrSqlWhere.Append(" AND p.DataAcquisizioneFoto is not null")
                        Else
                            _StrSqlWhere.Append(" AND p.DataAcquisizioneFoto is null")
                        End If
                    Case "NumeroProformaDal".ToLower
                        _StrSqlWhere.Append(" and (")
                        _StrSqlWhere.Append(" 		right(STUFF('00000000000000',14,1,SUBSTRING(p.numero,0,charindex('/',p.numero,0))),14) >= ")
                        _StrSqlWhere.Append(" 		right(STUFF('00000000000000',14,1,SUBSTRING('" & _HashTable(Prop).ToString & "',0,charindex('/','" & _HashTable(Prop).ToString & "',0))),14)) ")
                        _StrSqlWhere.Append(" 		and ")
                        _StrSqlWhere.Append(" 		right(p.numero,LEN(p.numero)-charindex('/',p.numero,0))>=")
                        _StrSqlWhere.Append(" 		right('" & _HashTable(Prop).ToString & "',LEN('" & _HashTable(Prop).ToString & "')-charindex('/','" & _HashTable(Prop).ToString & "',0))")
                    Case "NumeroProformaAl".ToLower
                        _StrSqlWhere.Append(" and (right(STUFF('00000000000000',14,1,SUBSTRING(p.numero,0,charindex('/',p.numero,0))),14) <= ")
                        _StrSqlWhere.Append(" 		right(STUFF('00000000000000',14,1,SUBSTRING('" & _HashTable(Prop).ToString & "',0,charindex('/','" & _HashTable(Prop).ToString & "',0))),14)) ")
                        _StrSqlWhere.Append(" 		and ")
                        _StrSqlWhere.Append(" 		right(p.numero,LEN(p.numero)-charindex('/',p.numero,0))<=")
                        _StrSqlWhere.Append(" 		right('" & _HashTable(Prop).ToString & "',LEN('" & _HashTable(Prop).ToString & "')-charindex('/','" & _HashTable(Prop).ToString & "',0))")
                    Case "IDStato".ToLower
                        _StrSqlWhere.Append(" AND p.IdStatoDocumento=" & _HashTable(Prop).ToString)
                    Case "IdTipoTariffario".ToLower
                        _StrSqlWhere.Append(" AND p.IdTipoTariffario=" & _HashTable(Prop).ToString)
                    Case "UtenteOperatore".ToLower
                        _StrSqlWhere.Append(" AND p.UtenteOperatore like '%" & _HashTable(Prop).ToString & "'")
                    Case "Circoscrizione".ToLower
                        _StrSqlWhere.Append(" AND p.Circoscrizione='" & _HashTable(Prop).ToString & "'")
                    Case "Comune".ToLower
                        _StrSqlWhere.Append(" AND p.Comune='" & _HashTable(Prop).ToString & "'")
                    Case "Provincia".ToLower
                        _StrSqlWhere.Append(" AND p.Provincia='" & _HashTable(Prop).ToString & "'")
                    Case "Regione".ToLower
                        _StrSqlWhere.Append(" AND p.Regione='" & _HashTable(Prop).ToString & "'")
                    Case "DataDocumentoDal".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataDocumento AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataDocumentoAl".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataDocumento AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataSinistroDal".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataSinistro AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataSinistroAl".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataSinistro AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & "'")
                    Case "ImportoProformaDa".ToLower
                        _StrSqlWhere.Append(" AND p.ImportoTotale >=" & _HashTable(Prop).ToString & "")
                    Case "ImportoProformaA".ToLower
                        _StrSqlWhere.Append(" AND p.ImportoTotale <=" & _HashTable(Prop).ToString & "")
                    Case "InterventoComplesso".ToLower
                        _StrSqlWhere.Append(" AND p.InterventoComplesso =" & Boolean.Parse(_HashTable(Prop).ToString).ToBit.ToString & "")


                    Case "DataRichiestaVerbaleIntegraleDal".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataRichiestaVerbaleIntegrale AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataRichiestaVerbaleIntegraleAl".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataRichiestaVerbaleIntegrale AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataRichiestaVerbaleIntegraleVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop).ToString) Then _StrSqlWhere.Append(" AND p.DataRichiestaVerbaleIntegrale is null")

                    Case "DataAcquisizioneVerbaleIntegraleDal".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataAcquisizioneVerbaleIntegrale AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & "'")

                    Case "DataAcquisizioneVerbaleIntegraleAl".ToLower
                        _StrSqlWhere.Append(" AND CAST(FLOOR(CAST(p.DataAcquisizioneVerbaleIntegrale AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & "'")
                    Case "DataAcquisizioneVerbaleIntegraleVuota".ToLower
                        If Boolean.Parse(_HashTable(Prop)) Then _StrSqlWhere.Append(" AND p.DataAcquisizioneVerbaleIntegrale is null")



                    Case "Enti".ToLower, "CLO".ToLower, "Sup".ToLower, "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                        _StrSqlIntersect.Append(" 	from VistaFornitoriPratiche cpf")
                        _StrSqlIntersect.Append(" 	where cpf.Codice='" & Prop & "' ")
                        _StrSqlIntersect.Append(" 	and cpf.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        _StrSqlIntersect.Append(" 	and cpf.cancellato=0")

                    Case "AssicurazioneLiquidatrice".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                        _StrSqlIntersect.Append(" 	from VistaImportiLiquidatiProforma VLP ")
                        _StrSqlIntersect.Append(" 	INNER JOIN Proforme P ON VLP.IDDatiDocProforma=P.IDDatiDocumento ")
                        _StrSqlIntersect.Append(" 	where cancellato=0")
                        _StrSqlIntersect.Append(" 	and Assicurazione like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        _StrSqlIntersect.Append(" 	and importoliquidato>0")
                        _StrSqlIntersect.Append(" 	and dataLiquidazione is not null")

                        _AssicurazioneLiquidatrica = _HashTable(Prop).ToString.Replace("'", "''")

                    Case "AssicurazioneDebitrice".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                        _StrSqlIntersect.Append(" 	from VistaImportiLiquidatiProforma VLP ")
                        _StrSqlIntersect.Append(" 	INNER JOIN Proforme P ON VLP.IDDatiDocProforma=P.IDDatiDocumento ")
                        _StrSqlIntersect.Append(" 	where cancellato=0")
                        _StrSqlIntersect.Append(" 	and Assicurazione like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        _StrSqlIntersect.Append(" 	and importoliquidato>0")
                        _StrSqlIntersect.Append(" 	and dataLiquidazione is null")

                    Case "Verb".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocpratica")
                        _StrSqlIntersect.Append(" 	from VistaFornitoriPratiche cpf")
                        _StrSqlIntersect.Append(" 	where CodiceTipoIntervento='" & Prop & "' ")
                        _StrSqlIntersect.Append(" 	and cpf.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        _StrSqlIntersect.Append(" 	and cpf.cancellato=0")

                    Case "Chia".ToLower
                        _StrSqlIntersect.Append(" intersect")
                        _StrSqlIntersect.Append(" select distinct iddatidocumento as iddatidocpratica")
                        _StrSqlIntersect.Append(" 	from CollegamentiChiamantiDocumenti ccd")
                        _StrSqlIntersect.Append(" 	where ")
                        _StrSqlIntersect.Append(" 	 ccd.cognome like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                        _StrSqlIntersect.Append(" 	and ccd.DataCancellazione is null")
                    Case "EntConv".ToLower
                        _StrSqlWhere.Append(" AND EntConv.Nominativo like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                End Select
            Next

            If _StrSqlIntersect.Length > 0 Then
                Dim _Str As String = _StrSqlIntersect.ToString.Trim.TrimStart("intersect".ToArray)
                _Str = " INNER JOIN (" & _Str & " ) INTER ON P.iddatidocpratica=INTER.iddatidocpratica"
                _StrSql.Append(_Str)
            End If
            _StrSql.Append(" left outer join VistaFornitori EntConv ON p.IDEnteConvenzionato =EntConv.IDFornitore   ")
            _StrSqlFrom.Append(" left outer join  	")
            _StrSqlFrom.Append(" (")
            _StrSqlFrom.Append(" select l.IDDatiDocProforma,sum(ImportoLiquidato) as ImportoLiquidato  	")
            _StrSqlFrom.Append(" from VistaImportiLiquidatiProforma l with(nolock)  ")
            _StrSqlFrom.Append(" where cancellato=0  and DataLiquidazione is not null	 	")

            If Not String.IsNullOrEmpty(_AssicurazioneLiquidatrica) Then _StrSqlFrom.Append(" and Assicurazione like '%" & _AssicurazioneLiquidatrica & "%'")

            _StrSqlFrom.Append(" group by l.IDDatiDocProforma")
            _StrSqlFrom.Append(" ) liq on p.IdDatiDocumento=liq.IDDatiDocProforma  	")

            _StrSql.Append(_StrSqlFrom)
            _StrSql.Append(_StrSqlWhere)
            If TopRighe.HasValue Then _StrSql.Append(" order bY p.Numero , p.DataDocumento ")
            _StrSql.Append(" ) P")

            _StrSql.Append(" left outer join VistaVeicoliPratiche v on p.iddatidocpratica=v.iddatidocpratica 	")
            _StrSql.Append(" left outer join (select l.IDDatiDocProforma,l.IDImportoLiquidato,l.NumeroFattura 	")
            _StrSql.Append(" ,l.DataLiquidazione,l.Assicurazione,l.ImportoLiquidato  	 ")
            _StrSql.Append(" from VistaImportiLiquidatiProforma l ")
            _StrSql.Append(" where l.ImportoLiquidato<>0 	and l.cancellato=0")
            _StrSql.Append(" ) l on p.IdDatiDocumento=l.IDDatiDocProforma 	")
            _StrSql.Append(" ")
            _StrSql.Append(" left outer join  		")
            _StrSql.Append(" ( 		")
            _StrSql.Append(" 	select distinct	iddatidocpratica,nominativo 		")
            _StrSql.Append(" 	from VistaFornitoriPratiche with(nolock) 		")
            _StrSql.Append(" 	where Codice='Enti' 		")
            _StrSql.Append(" 	AND cancellato=0 		")
            _StrSql.Append(" 	and IDTipoIntervento is null 		")
            _StrSql.Append(" ) g on p.iddatidocpratica = g.iddatidocpratica 	")
            _StrSql.Append(" left outer join  		")
            _StrSql.Append(" ( 		")
            _StrSql.Append(" 	select pc.IdDatiDocPratica,u.cognome+isnull(' '+u.nome,'') as fornitoreIntervenuto,v.comune 		")
            _StrSql.Append(" 	from 		CollegamentiPraticheFornitori pc with(nolock) 		")
            _StrSql.Append(" 	inner join Fornitori c with(nolock) on pc.Idfornitore=c.Idfornitore 		")
            _StrSql.Append(" 	inner join utenti u with(nolock) on c.IDUtente=u.IDUtente 		")
            _StrSql.Append(" 	inner join TipiInterventi ti with(nolock) on pc.IDTipoIntervento = ti.IDTipoIntervento 		")
            _StrSql.Append(" 	left outer join vistaindirizzi v with(nolock) on u.IDIndirizzoResidenza=v.idindirizzo 		")
            _StrSql.Append(" 	where 		ti.Codice='Verb' 		 		")
            _StrSql.Append(" ) Verb on p.iddatidocpratica=Verb.IdDatiDocPratica  	")
            _StrSql.Append(" left outer join  		")
            _StrSql.Append(" ( 		")
            _StrSql.Append(" 	select pc.IDDatiDocumento,tc.TipoChiamante,isnull(pc.cognome,u.cognome+isnull(' '+u.nome,'')) as fornitoreIntervenuto,v.comune")
            _StrSql.Append(" 	from 		CollegamentiChiamantiDocumenti pc with(nolock) 		")
            _StrSql.Append(" 	inner join 	TipiChiamanti tc on pc.idTipoChiamante=tc.idTipoChiamante 		")
            _StrSql.Append(" 	left outer join utenti u with(nolock) on pc.IDPersona=u.IDUtente 		")
            _StrSql.Append(" 	left outer join vistaindirizzi v with(nolock) on u.IDIndirizzoResidenza=v.idindirizzo 		")
            _StrSql.Append(" ) Chia on p.iddatidocpratica=Chia.IDDatiDocumento ")
            _StrSql.Append(" ")
            _StrSql.Append(" ORDER BY p.Numero ,P.IdDatiDocumento, p.DataDocumento ")
            Return GetListaEDataTable(_StrSql.ToString, TopRighe)
        End Function
        Private Shared Function GetListaEDataTable(ByVal _StrSql As String, ByVal TopRighe As Integer?) As Array
            Return GetListaEDataTable(_StrSql, TopRighe, Nothing)
        End Function
        Private Shared Function GetListaEDataTable(ByVal _StrSql As String, ByVal TopRighe As Integer?, CommandTimeout As Integer?) As Array
            Dim _ListaProforme As New List(Of Proforma)
            Dim _objs(6) As Object
            Dim _Proforma As Proforma = Nothing
            Dim DM As New DataManager()
            Try
                Dim _StrSqlWeb As String = If(TopRighe.HasValue, _StrSql.Replace("@@TOPRIGHE".ToUpper, TopRighe.ToString), _StrSql)
                Dim DT As DataTable = DM.GetDataTable(_StrSqlWeb, CommandTimeout)
                _objs(1) = If(TopRighe.HasValue, _StrSql.Replace("TOP @@TOPRIGHE".ToUpper, ""), _StrSql).Replace("order bY p.Numero , p.DataDocumento", "")
                _objs(2) = 0
                _objs(3) = 0
                _objs(4) = 0
                _objs(5) = 0

                If DT.Rows.Count > 0 Then
                    If DataUtility.EsisteCampoDB(DT.Rows(0), "NumeroRighe") Then _objs(2) = DT.Rows(0)("NumeroRighe")
                    If DataUtility.EsisteCampoDB(DT.Rows(0), "TotaleProforme") Then _objs(3) = DT.Rows(0)("TotaleProforme")
                    If DataUtility.EsisteCampoDB(DT.Rows(0), "TotaleLiquidato") Then _objs(4) = DT.Rows(0)("TotaleLiquidato")
                    If DataUtility.EsisteCampoDB(DT.Rows(0), "TotaleNonLiquidato") Then _objs(5) = DT.Rows(0)("TotaleNonLiquidato")
                End If

                For Each DR As DataRow In DT.Rows
                    Dim IDProforma As Integer = DR("IDDatiDocumento")
                    If _Proforma Is Nothing OrElse _Proforma.ID <> IDProforma Then
                        If _Proforma IsNot Nothing Then _ListaProforme.Add(_Proforma)


                        _Proforma = New Proforma
                        _Proforma.GetOggetto(DR)
                        _Proforma.Pratica.GetOggetto(DR)
                        _Proforma.Pratica.Zona.GetOggetto(DR)
                        If DataUtility.EsisteCampoDB(DR, "Gestore") AndAlso DR("Gestore") IsNot DBNull.Value Then
                            Dim _Ente = New Fornitore
                            _Ente.Persona.Cognome = DR("Gestore")
                            _Ente.TipoFornitore.Codice = "Enti"
                            _Proforma.Pratica.Fornitori.Add(_Ente)
                        End If
                        If DataUtility.EsisteCampoDB(DR, "Verbalizzante") AndAlso DR("Verbalizzante") IsNot DBNull.Value Then
                            Dim _Verbalizzante = New Fornitore
                            _Verbalizzante.Persona.Cognome = DR("Verbalizzante")
                            _Verbalizzante.TipoIntervento = "Verb"
                            _Verbalizzante.ZonaPredefinita.Comune = If(DR("ComuneVerbalizzante") IsNot DBNull.Value, DR("ComuneVerbalizzante").ToString, "")
                            _Proforma.Pratica.FornitoriIntervenuti.Add(_Verbalizzante)
                        End If
                        If DataUtility.EsisteCampoDB(DR, "Chiamante") AndAlso DR("Chiamante") IsNot DBNull.Value Then
                            Dim _Chiamante = New Chiamante
                            _Chiamante.GetOggetto(DR)

                            _Proforma.Pratica.Chiamante = _Chiamante
                        End If
                    End If

                    If DataUtility.EsisteCampoDB(DR, "IDImportoLiquidato") AndAlso DR("IDImportoLiquidato") IsNot DBNull.Value Then
                        Dim Appo As Integer = DR("IDImportoLiquidato")
                        If _Proforma.Importi.FindIndex(Function(_Imp) _Imp.ID.HasValue AndAlso _Imp.ID = Appo) = -1 Then
                            Dim _Importo = New ImportoLiquidato
                            _Importo.GetOggetto(DR)
                            _Importo.Veicolo.GetOggetto(DR)
                            _Importo.Veicolo.Assicurazione.Persona.Cognome = If(DR("AssicurazioneLiquidata") Is DBNull.Value, "", DR("AssicurazioneLiquidata").ToString)
                            _Proforma.Importi.Add(_Importo)
                        End If
                    End If

                    If DataUtility.EsisteCampoDB(DR, "IDVeicolo") AndAlso DR("IDVeicolo") IsNot DBNull.Value Then
                        Dim Appo As Integer = DR("IDVeicolo")
                        If _Proforma.Pratica.Veicoli.FindIndex(Function(_Veic) _Veic.ID = Appo) = -1 Then
                            Dim _Veicolo = New Veicolo
                            _Veicolo.GetOggetto(DR)
                            _Veicolo.Assicurazione.GetOggetto(DR)
                            _Veicolo.Assicurazione.Persona.Cognome = If(DR("Assicurazione") Is DBNull.Value, "", DR("Assicurazione").ToString)
                            _Proforma.Pratica.Veicoli.Add(_Veicolo)
                        End If
                    End If
                Next
                If _Proforma IsNot Nothing Then _ListaProforme.Add(_Proforma)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            _objs(0) = _ListaProforme
            Return _objs
        End Function
        'Public Shared Function GetProformeDaSollecitare(TopRighe As Integer?, GiorniRitardo As Integer?) As List(Of Proforma)
        '    Dim _StrSql As New StringBuilder

        '    _StrSql.Append(" select ")
        '    If TopRighe.HasValue Then _StrSql.Append(" Top " & TopRighe.Value & " WITH TIES")
        '    _StrSql.Append(" p.* ")
        '    _StrSql.Append(" ,vp.* ")
        '    _StrSql.Append(" ,Assicurazione=vp.Nominativo ")
        '    _StrSql.Append(" from VistaProforme p  with(nolock) ")
        '    _StrSql.Append(" inner join (  ")
        '    _StrSql.Append(" select IDDatiDocPratica,rc=convert(bit,MAX(convert(int,isnull(ResponsabileCivile,0)))) ,Consap=convert(bit,MAX(convert(int,isnull(Consap,0)))) ")
        '    _StrSql.Append(" from VistaVeicoliPratiche vp  with(nolock)   ")
        '    _StrSql.Append(" group by IDDatiDocPratica  ")
        '    _StrSql.Append(" ) rc on p.IDDatiDocPratica=rc.IDDatiDocPratica  ")
        '    _StrSql.Append(" inner join VistaVeicoliPratiche vp  with(nolock) on p.IDDatiDocPratica=vp.IDDatiDocPratica and ISNULL(vp.InParcheggio,0)=0 and (rc.rc=0 or vp.ResponsabileCivile=1)  ")
        '    _StrSql.Append(" inner join VistaContattiUtenti c  with(nolock) on vp.idutente=c.idutente and c.Codice='pec' and c.predefinito=1 ")
        '    _StrSql.Append(" left outer join VistaAzioniIterLiquidativi va  with(nolock) on vp.IDVeicolo=va.idveicolo and vp.IDDatiDocPratica=va.IDDatiDocPratica and va.IDModelloIterLiquidativo is not null and isnull(va.ScadenzaChiusa,0)=0 ")
        '    _StrSql.Append(" where  ")
        '    _StrSql.Append(" DataDocumento>='01/01/2012' ")
        '    '_StrSql.Append(" DataDocumento between '01/01/2012' and '30/09/2012'")
        '    _StrSql.Append(" and CodiceStatoDocumento='1' ")
        '    _StrSql.Append(" and va.IDAzioneIterLiquidativo is null  ")
        '    _StrSql.Append(" and datediff(day,DataDocumento,getdate())>=" & GiorniRitardo)
        '    _StrSql.Append(" and va.IDAzioneIterLiquidativo is null  ")
        '    _StrSql.Append(" and rc.CONSAP=0 ")
        '    _StrSql.Append(" and p.CodiceTipoTariffario ='Nor'  ")
        '    _StrSql.Append(" and ISNULL(vp.InParcheggio,0)=0 ")
        '    _StrSql.Append(" and ISNULL(vp.EscludiDaIter,0)=0 ")
        '    '_StrSql.Append(" and isnull(vp.NominativoGruppo,'') <> 'GRUPPO GENERALI' ")
        '    _StrSql.Append(" and isnull(vp.NominativoGruppo,'') not IN ")
        '    _StrSql.Append(" ( ")
        '    _StrSql.Append(" 'GRUPPO GENERALI' ")
        '    _StrSql.Append(" ,'GRUPPO UNIPOL' ")
        '    _StrSql.Append(" ,'GRUPPO FONDIARIA-SAI' ")
        '    _StrSql.Append(" ,'GRUPPO HDI' ")
        '    _StrSql.Append(" ) ")
        '    _StrSql.Append(" and isnull(vp.Nominativo,'') not IN ")
        '    _StrSql.Append(" ( ")
        '    _StrSql.Append(" 'ROYAL E SUNALLIANCE ASS SPA' ")
        '    _StrSql.Append(" ,'ERGO ITALIA SPA' ")
        '    _StrSql.Append(" ,'UCI - ERGO' ")
        '    _StrSql.Append(" ) ")
        '    _StrSql.Append(" order by p.IDDatiDocPratica ")

        '    Dim _arr As Array = GetListaEDataTable(_StrSql.ToString, TopRighe, 90)
        '    Return DirectCast(_arr(0), List(Of Proforma))
        'End Function


        Public Shared Function RicercaImpagate(ByVal DM As DataManager, ByVal _HashTable As Hashtable) As DataTable
            Dim _StrSqlFrom As New StringBuilder
            Dim _StrSql As New StringBuilder
            Dim _StrSqlCampi As New StringBuilder
            Dim _StrSqlIntersect As New StringBuilder
            Dim _StrSqlWhere As New StringBuilder

            _StrSql.Append(" Select ")
            _StrSql.Append(" p.IdDatiDocumento ")
            _StrSql.Append(" ,p.Numero ")
            _StrSql.Append(" ,p.DataDocumento ")
            _StrSql.Append(" ,p.IdDatiDocPratica ")
            _StrSql.Append(" ,p.NumeroPratica ")
            _StrSql.Append(" ,p.DataSinistro ")
            _StrSql.Append(" ,p.Comune ")
            _StrSql.Append(" ,p.Stato as StatoProforma ")
            _StrSql.Append(" ,p.ImportoTotale ")
            _StrSql.Append(" ,TotaleLiquidato=isnull(liq.ImportoLiquidato,0) ")
            _StrSql.Append(" ,TotaleNonLiquidato=p.ImportoTotale-isnull(liq.ImportoLiquidato,0) ")
            _StrSql.Append(" from VistaProforme p ")
            _StrSql.Append(" left outer join  ")
            _StrSql.Append(" (select l.IDDatiDocProforma,sum(ImportoLiquidato) as ImportoLiquidato  ")
            _StrSql.Append(" from VistaImportiLiquidatiProforma l  ")
            _StrSql.Append(" where cancellato=0   ")
            _StrSql.Append(" group by l.IDDatiDocProforma) liq on p.IdDatiDocumento=liq.IDDatiDocProforma ")

            ''Inizio a ragruppare i filtri
            If _HashTable.ContainsKey("Targa") Or _HashTable.ContainsKey("Telaio") Or _HashTable.ContainsKey("Assicurazione") Or _HashTable.ContainsKey("SIC") Or (_HashTable.ContainsKey("ConVeicoli") AndAlso Boolean.Parse(_HashTable("ConVeicoli").ToString)) Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct v.iddatidocpratica from VistaVeicoliPratiche v where v.cancellato=0")
                If _HashTable.ContainsKey("Targa") Then _StrSqlIntersect.Append(" and v.Targa ='" & _HashTable("Targa").ToString & "'")
            End If

            _StrSqlWhere.Append(" where p.CodiceStatoDocumento <>'3'")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Numero".ToLower
                        _StrSqlWhere.Append(" AND p.Numero='" & _HashTable(Prop).ToString & "'")
                    Case "NumeroPratica".ToLower
                        _StrSqlWhere.Append(" AND p.NumeroPratica='" & _HashTable(Prop).ToString & "'")
                End Select
            Next

            If _StrSqlIntersect.Length > 0 Then
                Dim _Str As String = _StrSqlIntersect.ToString.Trim.TrimStart("intersect".ToArray)
                _Str = " INNER JOIN (" & _Str & " ) INTER ON P.iddatidocpratica=INTER.iddatidocpratica"
                _StrSql.Append(_Str)
            End If
            _StrSql.Append(_StrSqlFrom)
            _StrSql.Append(_StrSqlWhere)

            '           _StrSql.Append(" ORDER BY p.DataCreazione desc,p.Numero desc")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
      
            Return DT
        End Function

        Public Shared Function GetFascicolo(_Proforma As Proforma) As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Dim dm As New DataManager
            Dim l As New List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Try
                dm.BeginTrans()
                l = GetFascicolo(dm, _Proforma)
                dm.CommitTrans()
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Return l
        End Function
        Public Shared Function GetFascicolo(dm As DataManager, _Proforma As Proforma) As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            'Dim dm As New DataManager
            Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
            Dim _Elementi As New List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

            _Fascicolo = FascicoloController.GetOggetto(dm, _Proforma.IDUtente, _Proforma.ID)
            _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
            Dim _AggiornaFascicolo As Boolean = False
            Try

                Dim _Fornitore As Fornitore = FornitoreController.GetFornitori(_Proforma.Pratica.Zona.IdTratta.Value).Find(Function(f) f.TipoFornitore.Codice = "Enti" And f.Cancellato = False)
                If _Fornitore IsNot Nothing Then
                    Dim deleghe As List(Of Risorsa) = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                    For Each r As Risorsa In deleghe
                        If _Elementi.Find(Function(f) f.Descrizione = "Delega incasso" And f.Risorsa.NomeFile = r.NomeFile) Is Nothing Then
                            Dim _ef As New ElementoFascicolo
                            _ef.Descrizione = "Delega incasso"
                            _ef.Risorsa = r
                            _ef.Risorsa.ID = Integer.MinValue
                            _ef.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                            _ef.Chiave = "DelegaFornitore"
                            _ef.IDDatiDocumento = _Proforma.ID

                            'ae20140620: ho s-remmato le due righe per capire se erano queste mancanti causa delle deleghe incasso nella CollegamentiDocumenti orfane di blob nella RisorseImmagini
                            ElementoFascicoloController.SetChiavi(_ef)
                            _ef = ElementoFascicoloController.Aggiorna(dm, _ef)

                            _Elementi.Add(_ef)
                            _AggiornaFascicolo = True

                        End If
                    Next
                End If
            Catch ex As Exception
            End Try


            If _AggiornaFascicolo Then
                _Fascicolo.ElementiFascicolo = _Elementi
                'dm.BeginTrans()
                _Fascicolo = FascicoloController.Aggiorna(dm, _Fascicolo)
                'dm.CommitTrans()
            End If

            _Fascicolo = FascicoloController.GetOggetto(dm, _Proforma.IDUtente, _Proforma.Pratica.ID)
            Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

            If _Proforma.Pratica.NascondiModuloAllaCompagnia.HasValue AndAlso _Proforma.Pratica.NascondiModuloAllaCompagnia Then
                _Elementi2.RemoveAll(Function(f) f.Chiave = "VerbaleIntegrale")
            End If
            _Elementi.AddRange(_Elementi2)
            Return _Elementi
        End Function

    End Class
End Namespace