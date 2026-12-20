Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Documenti.Componenti


    Public Class ImportoLiquidatoController
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ImportoLiquidato As ImportoLiquidato) As ImportoLiquidato
            Dim _StrSql As StringBuilder
            If _ImportoLiquidato.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM ImportiLiquidati Where IDImportoLiquidato=" & _ImportoLiquidato.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ImportoLiquidato.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _ImportoLiquidato = Inserisci(DM, _ImportoLiquidato)
            End If
            Return _ImportoLiquidato
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ImportoLiquidato As ImportoLiquidato) As ImportoLiquidato
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ImportoLiquidato.IdUtenteCreazione.HasValue Then _ImportoLiquidato.IdUtenteCreazione = _ImportoLiquidato.IdUtente
                If Not _ImportoLiquidato.DataCreazione.HasValue Then _ImportoLiquidato.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM ImportiLiquidati Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ImportoLiquidato.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ImportoLiquidato.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _ImportoLiquidato
        End Function

        Public Shared Function GetImportiLiquidatiProForma(ByVal IDProForma As Integer?, ByVal IDPratica As Integer?) As List(Of ImportoLiquidato)
            Dim _ImportiLiquidatiProForma As New List(Of ImportoLiquidato)
            Dim dm As New DataManager
            Try
                _ImportiLiquidatiProForma = GetImportiLiquidatiProForma(dm, IDProForma, IDPratica)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try

            Return _ImportiLiquidatiProForma
        End Function


        Public Shared Function GetImportiLiquidatiProForma(ByVal dm As DataManager, ByVal IDProForma As Integer?, ByVal IDPratica As Integer?) As List(Of ImportoLiquidato)

            Dim _StrSql As StringBuilder = Nothing

            If IDProForma.HasValue Then
                _StrSql = New StringBuilder

                _StrSql.Append(" Select distinct Il.idassicurazione ")
                _StrSql.Append(" ,Il.IDImportoLiquidato  ")
                _StrSql.Append(" ,Il.IDDatiDocProforma  ")
                _StrSql.Append(" ,Il.ImportoLiquidato  ")
                _StrSql.Append(" ,Il.IDVeicolo  ")
                _StrSql.Append(" ,Il.DataLiquidazione  ")
                _StrSql.Append(" ,Il.NumeroFattura  ")
                _StrSql.Append(" ,Il.Note  ")
                _StrSql.Append(" ,Il.IDContoCorrente  ")
                _StrSql.Append(" ,Il.IDUtenteInserimento  ")
                _StrSql.Append(" ,Il.DataInserimento  ")
                _StrSql.Append(" ,Il.IDUtenteOperatore  ")
                _StrSql.Append(" ,Il.DataOperazione  ")
                _StrSql.Append(" ,Il.Cancellato  ")
                _StrSql.Append(" ,Il.IDUtenteCancellazione  ")
                _StrSql.Append(" ,Il.DataCancellazione  ")
                _StrSql.Append(" ,Il.ImportoConcordato  ")
                _StrSql.Append(" ,Il.IDUtenteInserimentoIC ")
                _StrSql.Append(" ,UtenteInserimentoIC=iic.Cognome+ISNULL(' '+iic.nome,'') ")
                _StrSql.Append(" ,Il.DataInserimentoIC ")
                _StrSql.Append(" ,Il.IDUtenteOperatoreIC ")
                _StrSql.Append(" ,UtenteOperatoreIC=oic.Cognome+ISNULL(' '+oic.nome,'') ")
                _StrSql.Append(" ,Il.DataOperazioneIC ")
                _StrSql.Append(" ,ImportoPrevisto=dbo.GetTariffaProforma(p.IDDatiDocPratica,il.idassicurazione,dd.DataDocumento)  ")
                _StrSql.Append(" ,V.targa ")
                _StrSql.Append(" from   ")
                _StrSql.Append(" Proforme p  ")
                _StrSql.Append(" inner join DatiDocumenti dd on p.IDDatiDocumento=dd.IDDatiDocumento  ")
                _StrSql.Append(" inner join ImportiLiquidati il on p.IDDatiDocumento=il.IDDatiDocProforma  ")
                _StrSql.Append(" inner join Veicoli V on il.IDVeicolo=v.IDVeicolo   ")
                _StrSql.Append(" left outer join Utenti iic on Il.IDUtenteInserimentoIC=iic.idutente ")
                _StrSql.Append(" left outer join Utenti oic on Il.IDUtenteOperatoreIC=oic.idutente ")
                _StrSql.Append(" where   ")
                _StrSql.Append(" p.IDDatiDocumento=" & IDProForma.ToString)
                _StrSql.Append(" and il.cancellato=0 ")
                _StrSql.Append("  ")
                _StrSql.Append(" UNION ALL ")
                _StrSql.Append(" Select distinct CPV.idassicurazione  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,CPV.IDVeicolo  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,null  ")
                _StrSql.Append(" ,ImportoPrevisto=dbo.GetTariffaProforma(p.IDDatiDocPratica,CPV.idassicurazione,dd.DataDocumento)  ")
                _StrSql.Append(" ,V.targa ")
                _StrSql.Append(" from   ")
                _StrSql.Append(" Proforme p  ")
                _StrSql.Append(" inner join DatiDocumenti dd on p.IDDatiDocumento=dd.IDDatiDocumento  ")
                _StrSql.Append(" inner join CollegamentiPraticheVeicoli CPV on p.IDDatiDocPratica=cpv.IDDatiDocPratica   ")
                _StrSql.Append(" inner join Veicoli V on CPV.IDVeicolo=v.IDVeicolo   ")
                _StrSql.Append("  ")
                _StrSql.Append(" where CPV.cancellato=0   ")
                _StrSql.Append(" and p.IDDatiDocumento=" & IDProForma.ToString)
                _StrSql.Append(" and 0=(select COUNT(*) from ImportiLiquidati il where il.IDDatiDocProforma=p.IDDatiDocumento and il.IDVeicolo=v.IDVeicolo and il.Cancellato=0) ")



            End If
            If IDPratica.HasValue Then
                _StrSql = New StringBuilder
                _StrSql.Append(" Select distinct CPV.idveicolo,A.*,ImportoPrevisto=dbo.GetTariffaProforma(CPV.IDDatiDocPratica,A.idassicurazione,getdate())")
                _StrSql.Append(" ,V.targa")
                _StrSql.Append(" from CollegamentiPraticheVeicoli CPV")
                _StrSql.Append(" inner join Veicoli V on CPV.IDVeicolo=v.IDVeicolo  ")
                _StrSql.Append(" left outer join Assicurazioni A on CPV.idassicurazione=A.idassicurazione")
                _StrSql.Append(" where")
                _StrSql.Append(" CPV.DataCancellazione is null and CPV.IDDatiDocPratica=" & IDPratica.ToString)
            End If

            Return GetLista(dm, _StrSql.ToString)

        End Function
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of ImportoLiquidato)
            Return GetLista(DM, _StrSql, Nothing)
        End Function
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String, CommandTimeout As Integer?) As List(Of ImportoLiquidato)
            Dim _ImportiLiquidatiProForma As New List(Of ImportoLiquidato)
            If _StrSql IsNot Nothing Then
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString, CommandTimeout)
                Dim _ImportoLiquidato As ImportoLiquidato
                For Each DR As DataRow In DT.Rows
                    _ImportoLiquidato = New ImportoLiquidato
                    _ImportoLiquidato.GetOggetto(DR)

                    If _ImportoLiquidato.Veicolo.Assicurazione.ID.HasValue Then _ImportoLiquidato.Veicolo.Assicurazione = Controller.Supporto.Anagrafica.AssicurazioneController.getOggetto(_ImportoLiquidato.Veicolo.Assicurazione.ID)
                    'If _ImportoLiquidato.Veicolo.ID.HasValue Then _ImportoLiquidato.Veicolo = VeicoloController.GetOggetto(_ImportoLiquidato.Veicolo.ID)
                    '_ImportoLiquidato.Assicurazione.Persona.GetOggetto(DR)
                    _ImportiLiquidatiProForma.Add(_ImportoLiquidato)
                Next

            End If
            Return _ImportiLiquidatiProForma
        End Function

        Public Shared Function GetImportiLiquidatiPerIterLiquidativo(OreRitardo As Integer?, RecordDaElaborare As Integer?) As List(Of ImportoLiquidato)
            Dim _ImportiLiquidatiProForma As New List(Of ImportoLiquidato)
            Dim dm As New DataManager
            Try
                _ImportiLiquidatiProForma = GetImportiLiquidatiPerIterLiquidativo(dm, OreRitardo, RecordDaElaborare)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try

            Return _ImportiLiquidatiProForma
        End Function


        Public Shared Function GetImportiLiquidatiPerIterLiquidativo(ByVal dm As DataManager, OreRitardo As Integer?, RecordDaElaborare As Integer?) As List(Of ImportoLiquidato)

            Dim _StrSql As New StringBuilder


            _StrSql.Append(" select ")
            If RecordDaElaborare.HasValue Then _StrSql.Append(" Top " & RecordDaElaborare.Value & " WITH TIES")
            _StrSql.Append(" p.NumeroPratica  ")
            _StrSql.Append(" ,ResponsabileCivilePresente=rc.rc  ")
            _StrSql.Append(" ,il.IDImportoLiquidato  ")
            _StrSql.Append(" ,p.IDDatiDocProforma  ")
            _StrSql.Append(" ,il.ImportoLiquidato  ")
            _StrSql.Append(" ,il.DataLiquidazione  ")
            _StrSql.Append(" ,il.NumeroFattura  ")
            _StrSql.Append(" ,il.Note  ")
            _StrSql.Append(" ,il.ImportoConcordato  ")
            _StrSql.Append(" ,il.IDContoCorrente  ")
            _StrSql.Append(" ,il.IDAzioneIterLiquidativo  ")
            _StrSql.Append(" ,vp.*  ")
            _StrSql.Append(" from  ")
            _StrSql.Append(" VistaProforme p with(nolock) ")
            _StrSql.Append(" inner join (  ")
            _StrSql.Append(" select IDDatiDocProforma  ")
            _StrSql.Append(" from ImportiLiquidati i with(nolock)  ")
            _StrSql.Append(" inner join VistaAssicurazioni a with(nolock) on i.IDAssicurazione=a.IDAssicurazione ")
            _StrSql.Append(" where i.ImportoLiquidato>0  ")
            _StrSql.Append(" and i.DataLiquidazione>='01/01/2012'  ")
            _StrSql.Append(" and i.DataCancellazione is null  ")
            _StrSql.Append(" and i.IDAzioneIterLiquidativo is null  ")
            If OreRitardo.HasValue Then _StrSql.Append(" and datediff(hour,DataLiquidazione,getdate())>" & OreRitardo)
            _StrSql.Append(" group by IDDatiDocProforma  ")
            _StrSql.Append(" ) liq on p.IDDatiDocProforma=liq.IDDatiDocProforma  ")
            _StrSql.Append(" inner join VistaVeicoliPratiche vp  with(nolock) on p.IDDatiDocPratica=vp.IDDatiDocPratica  ")
            _StrSql.Append(" inner join VistaContattiUtenti c  with(nolock) on vp.idutente=c.idutente and c.Codice='pec' and c.predefinito=1  ")
            _StrSql.Append(" inner join (  ")
            _StrSql.Append(" select IDDatiDocPratica ")
            _StrSql.Append(" ,rc=convert(bit,MAX(convert(int,isnull(ResponsabileCivile,0))))  ")
            _StrSql.Append(" ,Consap=convert(bit,MAX(convert(int,isnull(Consap,0))))  ")
            _StrSql.Append(" from CollegamentiPraticheVeicoli vp  with(nolock)  ")
            _StrSql.Append(" group by IDDatiDocPratica  ")
            _StrSql.Append(" ) rc on p.IDDatiDocPratica=rc.IDDatiDocPratica  ")
            _StrSql.Append(" left outer join ImportiLiquidati il  with(nolock) on il.IDveicolo=vp.IDVeicolo and ImportoLiquidato>0  ")
            _StrSql.Append(" left outer join VistaAzioniIterLiquidativi va  with(nolock) on vp.IDVeicolo=va.idveicolo and vp.IDDatiDocPratica=va.IDDatiDocPratica and VA.codicemodello in ('MOD6','MOD6NP') and isnull(il.idveicolo,-1)<>va.idveicolo ")
            _StrSql.Append(" where  ")
            _StrSql.Append(" p.CodiceStatoDocumento<>'3'  ")
            _StrSql.Append(" and p.CodiceTipoTariffario ='Nor'  ")
            _StrSql.Append(" and il.DataCancellazione is null  ")
            _StrSql.Append(" and il.IDAzioneIterLiquidativo is null  ")
            _StrSql.Append(" and va.IDAzioneIterLiquidativo is null  ")
            _StrSql.Append(" and ISNULL(vp.InParcheggio,0)=0  ")
            _StrSql.Append(" and ISNULL(vp.EscludiDaIter,0)=0  ")
            _StrSql.Append(" and (rc.rc=0 or vp.ResponsabileCivile=1)  ")
            _StrSql.Append(" and rc.CONSAP=0  ")
            '_StrSql.Append(" and isnull(vp.NominativoGruppo,'') not IN ")
            '_StrSql.Append(" (  ")
            '_StrSql.Append(" 'GRUPPO GENERALI'  ")
            '_StrSql.Append(" ,'GRUPPO UNIPOL'  ")
            '_StrSql.Append(" ,'GRUPPO FONDIARIA-SAI'  ")
            '_StrSql.Append(" ,'GRUPPO HDI'  ")
            '_StrSql.Append(" ,'GRUPPO CATTOLICA'  ")
            '_StrSql.Append(" )  ")

            'ae: ho messo le condizioni su idAssicurazioni perchè i Nominativi possono cambiarli
            '_StrSql.Append(" and isnull(vp.Nominativo,'') not IN ")
            '_StrSql.Append(" ( ")
            ''_StrSql.Append(" 'ROYAL E SUNALLIANCE ASS SPA'  ")
            ''_StrSql.Append(" ,'ERGO ITALIA SPA'  ")
            ''_StrSql.Append(" ,'QUIXA SPA'  ")
            '_StrSql.Append(" 'ERGO ITALIA SPA'  ")
            '_StrSql.Append(" ) ")
            _StrSql.Append(" and isnull(vp.idAssicurazione,0) not IN ")
            _StrSql.Append(" ( ")
            _StrSql.Append(" 285  ")  'ERGO ITALIA SPA'
            _StrSql.Append(" ) ")

            _StrSql.Append(" order by p.IDDatiDocPratica  ")

            Return GetLista(dm, _StrSql.ToString, 120)
        End Function


        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ImportoLiquidato As ImportoLiquidato) As Boolean
            Return True
        End Function
    End Class
End Namespace