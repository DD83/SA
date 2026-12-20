Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication
Imports System.IO
Imports SAApplication.Controller.Supporto
Imports SAWeb.Componenti
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni
Imports SAApplication.Controller.Supporto.Pratica

Partial Public Class MancateConsegnePEC
    Inherits PaginaBase
    Protected Property Codice As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Codice = Request("CodFun")

        If Not IsPostBack Then
            '    StrumentiControllo.RiempiListe(ddl_Stato.Items, ProFormaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente), True)
            Binda()

        End If
    End Sub

    'Private Sub Cmd_Cerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_cerca.Click
    '    Dim dt As DataTable = CaricaDT()
    '    ViewState("dt") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dt)
    '    gv_Proforme.DataSource = dt
    '    gv_Proforme.DataBind()

    'End Sub

    Private Sub Binda()
        Dim _StrSql As New StringBuilder

        Select Case Codice
            Case "PECMancPro"
                '_StrSql.Append(" select distinct")
                '_StrSql.Append(" s.idspedizione  ")
                '_StrSql.Append(" ,s.email  ")
                '_StrSql.Append(" ,s.Oggetto  ")
                '_StrSql.Append(" ,DataSpedizione=s.DataSpedizione  ")
                '_StrSql.Append(" ,DataAcquisizioneRicevuta=cd.DataInserimento  ")
                '_StrSql.Append(" ,r.IDRisorsaImmagine  ")
                '_StrSql.Append(" from   ProformeViaPEC pp with(nolock)     ")
                '_StrSql.Append(" inner join Proforme p with(nolock) on pp.IdDatiDocProforma=p.IDDatiDocumento    ")
                '_StrSql.Append(" inner join DatiDocumenti dd with(nolock) on pp.IdDatiDocProforma=dd.IDDatiDocumento and dd.cancellato=0   ")
                '_StrSql.Append(" inner join DocumentiStati ds with(nolock) on dd.IdStatoDocumento=ds.IdStatoDocumento    ")
                '_StrSql.Append(" inner join DatiDocumenti ddp with(nolock) on p.IdDatiDocPratica=ddp.IDDatiDocumento    ")
                '_StrSql.Append(" INNER JOIN IterLiquidativi i with(nolock) on p.IDDatiDocumento=i.IDDatiDocProforma and p.IDDatiDocPratica=i.IDDatiDocPratica and i.Cancellato=0    ")
                '_StrSql.Append(" inner join AzioniIterLiquidativi az with(nolock) on i.IDIterLiquidativo=az.IDIterLiquidativo  and az.Cancellato=0    ")
                '_StrSql.Append(" inner join ModelliIterLiquidativi mi with(nolock) on az.IDModelloIterLiquidativo=mi.IDModelloIterLiquidativo and mi.CodiceModello='MOD1'    ")
                '_StrSql.Append(" inner join TipiAzioniIterLiquidativi t with(nolock) on az.IDTipoAzione=t.IDTipoAzione and t.Codice='mailPEC'     ")
                '_StrSql.Append(" inner join messaggi m with(nolock) on az.IDAzioneIterLiquidativo=m.IDOggettoInviante and m.IDTipoOggettoInviante =9     ")
                '_StrSql.Append(" inner join Spedizioni s with(nolock) on m.IDMessaggio=s.IDMessaggio and isnull(s.Letto,0)=0  and charINDEX(az.OggettoPEC,s.oggetto)>0   ")
                '_StrSql.Append(" inner JOIN CollegamentiDocumenti cd ON pp.iddatidocproforma=cd.IDdatiDocumento AND cd.Cancellato=0  AND Chiave in ('RicevutaPEC','RicevutaPECmc')  and charINDEX(s.Oggetto,cd.descrizione)>0  ")
                '_StrSql.Append(" inner JOIN VistaRisorseImmagini r ON r.chiave1='-1' AND r.chiave2='CollegamentiDocumenti' AND r.chiave3='Allegato' AND r.chiave4=CONVERT( varchar(20),cd.IDCollegamentoDocumenti)   ")
                '_StrSql.Append(" where ")
                '_StrSql.Append(" left(cd.Descrizione,26)='AVVISO DI MANCATA CONSEGNA'    ")
                '_StrSql.Append(" union all ")
                '_StrSql.Append(" select distinct")
                '_StrSql.Append(" s.idspedizione ")
                '_StrSql.Append(" ,s.email ")
                '_StrSql.Append(" ,s.Oggetto ")
                '_StrSql.Append(" ,DataSpedizione=s.DataSpedizione ")
                '_StrSql.Append(" ,DataAcquisizioneRicevuta=cd.DataInserimento ")
                '_StrSql.Append(" ,r.IDRisorsaImmagine ")
                '_StrSql.Append(" from ")
                '_StrSql.Append(" MesseInMora mm ")
                '_StrSql.Append(" inner join DatiDocumenti dd on isnull(mm.IDDatiDocProforma,mm.IDDatiDocPratica)=dd.IDDatiDocumento ")
                '_StrSql.Append(" inner join messaggi m on mm.IDMessaInMora=m.IDOggettoInviante and m.IDTipoOggettoInviante=7 ")
                '_StrSql.Append(" inner join Spedizioni s on m.IDMessaggio=s.IDMessaggio and isnull(s.Letto,0)=0 ")
                '_StrSql.Append(" inner join CollegamentiDocumenti cd on dd.IDDatiDocumento=cd.IDdatiDocumento and cd.Cancellato=0  AND Chiave in ('RicevutaPEC','RicevutaPECmc')")
                '_StrSql.Append(" and charINDEX(s.oggetto,cd.Descrizione)>0 ")
                '_StrSql.Append(" and cd.DataInserimento>s.DataSpedizione ")
                '_StrSql.Append(" inner join VistaRisorseImmagini r on r.chiave1='-1' and r.chiave2='CollegamentiDocumenti' and r.chiave3='Allegato' and r.chiave4=convert(varchar(20),cd.IDCollegamentoDocumenti) ")
                '_StrSql.Append(" where left(cd.Descrizione,26)='AVVISO DI MANCATA CONSEGNA' ")
                '_StrSql.Append(" union all ")
                '_StrSql.Append(" select distinct")
                '_StrSql.Append(" s.idspedizione ")
                '_StrSql.Append(" ,s.email ")
                '_StrSql.Append(" ,s.Oggetto ")
                '_StrSql.Append(" ,DataSpedizione=s.DataSpedizione ")
                '_StrSql.Append(" ,DataAcquisizioneRicevuta=cd.DataInserimento ")
                '_StrSql.Append(" ,r.IDRisorsaImmagine ")
                '_StrSql.Append(" from ")
                '_StrSql.Append(" MesseInMoraConsap mmc ")
                '_StrSql.Append(" inner join DatiDocumenti dd on isnull(mmc.IDDatiDocProforma,mmc.IDDatiDocPratica)=dd.IDDatiDocumento ")
                '_StrSql.Append(" inner join messaggi m on mmc.IDMessaInMoraConsap=m.IDOggettoInviante and m.IDTipoOggettoInviante=7 ")
                '_StrSql.Append(" inner join Spedizioni s on m.IDMessaggio=s.IDMessaggio and isnull(s.Letto,0)=0 ")
                '_StrSql.Append(" inner join CollegamentiDocumenti cd on dd.IDDatiDocumento=cd.IDdatiDocumento and cd.Cancellato=0  AND Chiave in ('RicevutaPEC','RicevutaPECmc') ")
                '_StrSql.Append(" and charINDEX(s.oggetto,cd.Descrizione)>0 ")
                '_StrSql.Append(" and cd.DataInserimento>s.DataSpedizione ")
                '_StrSql.Append(" inner join VistaRisorseImmagini r on r.chiave1='-1' and r.chiave2='CollegamentiDocumenti' and r.chiave3='Allegato' and r.chiave4=convert(varchar(20),cd.IDCollegamentoDocumenti) ")
                '_StrSql.Append(" where left(cd.Descrizione,26)='AVVISO DI MANCATA CONSEGNA' ")
                '_StrSql.Append(" Order by Email ")

                _StrSql.Append("exec ae_GetMancateConsegnePEC")    'ae:03/05/2013 vedi codice della SP

            Case "PECMancIter"

                _StrSql.Append(" select ")
                _StrSql.Append(" s.idspedizione ")
                _StrSql.Append(" ,s.email ")
                _StrSql.Append(" ,s.Oggetto ")
                _StrSql.Append(" ,DataSpedizione=s.DataSpedizione ")
                _StrSql.Append(" ,DataAcquisizioneRicevuta=az1.DataInserimento ")
                _StrSql.Append(" ,IDRisorsaImmagine=isnull(az1.IDRisorsa,0) ")
                _StrSql.Append(" from ")
                _StrSql.Append(" IterLiquidativi i with(nolock) ")
                _StrSql.Append(" inner join VistaPratiche p with(nolock) on i.IDDatiDocPratica=p.IDDatiDocumento and p.codicestato='2'")
                _StrSql.Append(" inner join VistaProforme pr with(nolock) on i.IDDatiDocProforma=pr.IDDatiDocProforma ")
                _StrSql.Append(" inner join AzioniIterLiquidativi az with(nolock) on i.IDIterLiquidativo=az.IDIterLiquidativo ")
                _StrSql.Append(" inner join TipiAzioniIterLiquidativi t with(nolock) on az.IDTipoAzione=t.IDTipoAzione and t.Codice='mailPEC' ")
                _StrSql.Append(" inner join AzioniIterLiquidativi az1 with(nolock) on az.IDAzioneIterLiquidativo=az1.IDScadenzaCollegata ")
                _StrSql.Append(" inner join messaggi m with(nolock) on az.IDAzioneIterLiquidativo=m.IDOggettoInviante and m.IDTipoOggettoInviante =9 ")
                _StrSql.Append(" inner join Spedizioni s with(nolock) on m.IDMessaggio=s.IDMessaggio and isnull(s.Letto,0)=0 ")
                _StrSql.Append(" and charINDEX(s.oggetto,az1.Attività)>0 ")
                _StrSql.Append(" and az1.DataInserimento>s.DataSpedizione ")
                _StrSql.Append(" where left(az1.Attività,26)='AVVISO DI MANCATA CONSEGNA' ")
                _StrSql.Append(" Order by s.Email ")



        End Select

        Dim dm As New DataManager
        Dim dt As DataTable = Nothing

        dt = dm.GetDataTable(_StrSql.ToString)
        dm.Dispose()
        'Try
        '    dt = dm.GetDataTable(_StrSql.ToString)
        'Catch ex As Exception
        'Finally
        '    dm.Dispose()
        'End Try

        ViewState("dt") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dt)
        gv_pec.DataSource = dt
        gv_pec.DataBind()

    End Sub
    Private Sub cmd_exportSuExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_exportSuExcel.Click
        Dim _MS As New MemoryStream
        Dim _Dt As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("dt"))
        If _Dt IsNot Nothing Then
            _Dt.TableName = "MancateConsegnePEC"

            SAApplication.Utility.Excel.EsportaInExcel("MancateConsegnePEC", _Dt, _MS)
            _MS.Close()

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "MancateConsegnePEC_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".xls"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "MancateConsegnePEC"
            _Stampa.Risorsa.Chiave4 = "xls"
            _Stampa.Risorsa.Versione = 999
            _Stampa.Risorsa.ByteData = _MS.ToArray

            RisorsaController.Aggiorna(_Stampa.Risorsa, False)


            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)
        End If
    End Sub
    Private Sub gv_Proforme_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_pec.PageIndexChanging
        gv_pec.PageIndex = e.NewPageIndex
        Dim dt As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("dt"))

        gv_pec.DataSource = dt
        gv_pec.DataBind()

    End Sub

    Private Sub gv_Proforme_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_pec.RowDataBound
        'Select Case e.Row.RowType
        '    Case DataControlRowType.DataRow
        '        Dim lbl_IDRisorsaImmagine As GeLabel = DirectCast(e.Row.FindControl("lbl_IDRisorsaImmagine"), GeLabel)
        '        Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)
        '        If Not String.IsNullOrEmpty(lbl_IDRisorsaImmagine.Text) Then

        '            Risorsa_Allegata.ValoreDB = RisorsaController.GetOggetto(lbl_IDRisorsaImmagine.Text)
        '            Risorsa_Allegata.Visible = True


        '        Else
        '            Risorsa_Allegata.Visible = False
        '        End If
        'End Select
    End Sub

    Private Sub cmd_InviaPec_Click(sender As Object, e As System.EventArgs) Handles cmd_InviaPec.Click
        Dim contatore As Integer = 0
        For Each i As GridViewRow In gv_pec.Rows
            Select Case i.RowType
                Case DataControlRowType.DataRow
                    Dim chk_selezione As GeCheckBox = DirectCast(i.FindControl("chk_selezione"), GeCheckBox)
                    If chk_selezione.Checked Then
                        contatore += 1
                        Dim idspedizione As Integer = gv_pec.DataKeys(i.RowIndex).Value
                        Dim s As Spedizione = SpedizioneController.getOggetto(idspedizione)




                        Dim dm As New DataManager
                        'Try
                        dm.BeginTrans()
                        Dim inizio As Integer? = s.Oggetto.IndexOf("Iter: ") + 6
                        Dim Fine As Integer? = s.Oggetto.IndexOf("/", inizio.Value)
                        Dim iditer As String = s.Oggetto.Substring(inizio, Fine - inizio)
                        inizio = Fine + 1
                        Fine = s.Oggetto.IndexOf("(", inizio.Value)
                        Dim idAzioneiter As String = s.Oggetto.Substring(inizio, Fine - inizio)

                        'Dim _i As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.getOggetto(CInt(iditer))
                        Dim _ai As Oggetti.Supporto.Pratiche.AzioneIterLiquidativo = AzioneIterLiquidativoController.getOggetto(CInt(idAzioneiter))
                        Dim _i As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.getOggetto(_ai.IDIterLiquidativo)

                        Dim _v As Veicolo = VeicoloController.GetVeicoloPratica(_ai.Veicolo.ID, _i.Pratica.ID)
                        Dim _email As String = _v.Assicurazione.Persona.Contatti.Find(Function(f) f.TipoContatto.Codice.ToLower = "pec" AndAlso f.Predefinito).Valore

                        Dim allegati As List(Of Risorsa) = SpedizioneController.GetAllegatiSpedizione(dm, idspedizione)
                        s.Allegati = allegati
                        Dim sClone As New Spedizione(dm, s.Oggetto, s.Testo, "", s.Denominazione, _email, s.Allegati)
                        sClone.TipoInvio = Spedizione.TipiInvio.PEC
                        sClone.IDMessaggio = s.IDMessaggio
                        SpedizioneController.Aggiorna(dm, sClone)
                        s.Letto = True
                        SpedizioneController.Aggiorna(dm, s)

                        dm.CommitTrans()

                        Try
                        Catch ex As Exception
                            dm.RollbackTrans()
                            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
                            Me.PopUp.Redirect = "~/blank.aspx?codfun=" & Codice
                            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
                            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                            Me.PopUp.Mostra()
                        Finally
                            dm.Dispose()
                        End Try

                    End If
            End Select
        Next

        Response.Redirect("~/Ricerche/MancateConsegnePEC.aspx?" & Page.ClientQueryString)
        'Me.PopUp.Redirect = "~/blank.aspx?codfun=" & Codice
        'Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
        'If contatore = 0 Then
        '    Me.PopUp.Messaggio = "Nessuna PEC è stata selezionata per essere nuovamente spedita."
        'Else
        '    Me.PopUp.Messaggio = "Le PEC selezionate (" & contatore & ") sono state correttamente create e accodate per l'invio."
        'End If

        'Me.PopUp.Mostra()

    End Sub

    Private Sub cmd_SegnalaComeLetto_Click(sender As Object, e As System.EventArgs) Handles cmd_SegnalaComeLetto.Click
        Dim contatore As Integer = 0
        For Each i As GridViewRow In gv_pec.Rows
            Select Case i.RowType
                Case DataControlRowType.DataRow
                    Dim chk_selezione As GeCheckBox = DirectCast(i.FindControl("chk_selezione"), GeCheckBox)
                    If chk_selezione.Checked Then
                        contatore += 1
                        Dim idspedizione As Integer = gv_pec.DataKeys(i.RowIndex).Value
                        Dim s As Spedizione = SpedizioneController.getOggetto(idspedizione)
                        Dim dm As New DataManager
                        Try
                            dm.BeginTrans()
                            s.Letto = True
                            SpedizioneController.Aggiorna(dm, s)
                            dm.CommitTrans()

                        Catch ex As Exception
                            dm.RollbackTrans()
                            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
                            Me.PopUp.Redirect = "~/blank.aspx?codfun=" & Codice
                            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
                            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                            Me.PopUp.Mostra()
                        Finally
                            dm.Dispose()
                        End Try

                    End If
            End Select
        Next

        Me.PopUp.Redirect = "~/blank.aspx?codfun=" & Codice
        Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
        If contatore = 0 Then
            Me.PopUp.Messaggio = "Nessuna PEC è stata selezionata per essere esclusa dai successivi controlli."
        Else
            Me.PopUp.Messaggio = "Le PEC selezionate (" & contatore & ") saranno escluse dai prossimi controlli."
        End If

        Me.PopUp.Mostra()
    End Sub
End Class