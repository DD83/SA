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

Partial Public Class RicercaSpedizioniPEC
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            StrumentiControllo.RiempiListe(ddl_Stato.Items, ProFormaController.GetStati(SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente), True)

        End If
    End Sub

    Private Sub Cmd_Cerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_cerca.Click
        Dim dt As DataTable = CaricaDT()
        ViewState("dt") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dt)
        gv_Proforme.DataSource = dt
        gv_Proforme.DataBind()

    End Sub
    Private Function CaricaDT() As DataTable
        Dim _StrSql As New StringBuilder

        '_StrSql.Append(" select ")
        '_StrSql.Append(" pp.iddatidocproforma  ")
        '_StrSql.Append(" ,NumeroProforma=p.numero  ")
        '_StrSql.Append(" ,DataProforma=p.DataDocumento  ")
        '_StrSql.Append(" ,p.iddatidocPratica ")
        '_StrSql.Append(" ,NumeroPratica=p.NumeroPratica ")
        '_StrSql.Append(" ,DataSinistro=p.DataSinistro  ")
        '_StrSql.Append(" ,StatoProforma=p.Stato  ")
        '_StrSql.Append(" ,NumeroDistinta=dp.idDistintaProformeViaPEC ")
        '_StrSql.Append(" ,DataSpedizione=s.DataSpedizione ")
        '_StrSql.Append(" ,DataAcquisizioneRicevuta=cd.DataInserimento  ")
        '_StrSql.Append(" ,r.IDRisorsaImmagine ")
        '_StrSql.Append(" from  ")
        '_StrSql.Append(" DistinteProformeViaPEC dp  ")
        ''ALESSIO era sblagiata la colonna pp.idDistintaProformeViaPEC
        ''_StrSql.Append(" inner join ProformeViaPEC pp on dp.idDistintaProformeViaPEC=pp.idDistintaProformeViaPEC ")
        '_StrSql.Append(" inner join ProformeViaPEC pp on dp.idDistintaProformeViaPEC=pp.IDProformaViaPEC ")
        '_StrSql.Append(" inner join VistaAssicurazioni a on dp.IdAssicurazione=a.IDAssicurazione ")
        '_StrSql.Append(" inner join VistaProforme p on pp.iddatidocproforma=p.IDDatiDocumento ")
        '_StrSql.Append(" left outer join messaggi m on dp.idDistintaProformeViaPEC=m.IDOggettoInviante and m.IDTipoOggettoInviante=7 ")
        '_StrSql.Append(" left outer join Spedizioni s on m.IDMessaggio=s.IDMessaggio ")
        '_StrSql.Append(" left outer join CollegamentiDocumenti cd on pp.iddatidocproforma=cd.IDdatiDocumento and cd.Cancellato=0 and Chiave='RicevutaPEC' ")
        '_StrSql.Append(" left outer join VistaRisorseImmagini r on r.chiave1='-1' and r.chiave2='CollegamentiDocumenti' and r.chiave3='Allegato' and r.chiave4=convert(varchar(20),cd.IDCollegamentoDocumenti) ")

        _StrSql.Append(" select distinct ")
        _StrSql.Append(" pp.iddatidocproforma    ")
        _StrSql.Append(" ,NumeroProforma=dd.numero    ")
        _StrSql.Append(" ,DataProforma=dd.DataDocumento    ")
        _StrSql.Append(" ,p.iddatidocPratica   ")
        _StrSql.Append(" ,NumeroPratica=ddp.Numero   ")
        _StrSql.Append(" ,DataSinistro=ddp.DataDocumento    ")
        _StrSql.Append(" ,StatoProforma=ds.Stato    ")
        _StrSql.Append(" ,DataSpedizione=s.DataSpedizione   ")
        _StrSql.Append(" ,DataAcquisizioneRicevuta=cd.DataInserimento    ")
        _StrSql.Append(" ,r.IDRisorsaImmagine   ")
        _StrSql.Append(" from   ProformeViaPEC pp with(nolock)    ")
        _StrSql.Append(" inner join Proforme p with(nolock) on pp.IdDatiDocProforma=p.IDDatiDocumento   ")
        _StrSql.Append(" inner join DatiDocumenti dd with(nolock) on pp.IdDatiDocProforma=dd.IDDatiDocumento   ")
        _StrSql.Append(" inner join DocumentiStati ds with(nolock) on dd.IdStatoDocumento=ds.IdStatoDocumento   ")
        _StrSql.Append(" inner join DatiDocumenti ddp with(nolock) on p.IdDatiDocPratica=ddp.IDDatiDocumento   ")
        _StrSql.Append(" INNER JOIN IterLiquidativi i with(nolock) on p.IdDatiDocumento=i.IdDatiDocProforma and p.IDDatiDocPratica=i.IDDatiDocPratica and i.Cancellato=0   ")
        _StrSql.Append(" inner join AzioniIterLiquidativi az with(nolock) on i.IDIterLiquidativo=az.IDIterLiquidativo  and az.Cancellato=0   ")
        _StrSql.Append(" inner join ModelliIterLiquidativi mi with(nolock) on az.IDModelloIterLiquidativo=mi.IDModelloIterLiquidativo and mi.CodiceModello='MOD1'   ")
        _StrSql.Append(" inner join TipiAzioniIterLiquidativi t with(nolock) on az.IDTipoAzione=t.IDTipoAzione and t.Codice='mailPEC'    ")
        _StrSql.Append(" inner join messaggi m with(nolock) on az.IDAzioneIterLiquidativo=m.IDOggettoInviante and m.IDTipoOggettoInviante =9    ")
        _StrSql.Append(" inner join Spedizioni s with(nolock) on m.IDMessaggio=s.IDMessaggio and isnull(s.Letto,0)=0  and charINDEX(az.OggettoPEC,s.oggetto)>0  ")
        _StrSql.Append(" LEFT OUTER JOIN CollegamentiDocumenti cd ON pp.iddatidocproforma=cd.IDdatiDocumento AND cd.Cancellato=0 AND Chiave='RicevutaPEC'  and charINDEX(s.Oggetto,cd.descrizione)>0 ")
        _StrSql.Append(" LEFT OUTER JOIN VistaRisorseImmagini r ON r.chiave1='-1' AND r.chiave2='CollegamentiDocumenti' AND r.chiave3='Allegato' AND r.chiave4=CONVERT( varchar(20),cd.IDCollegamentoDocumenti)  ")
        _StrSql.Append(" where 1=1  ")
        If Not String.IsNullOrEmpty(txt_DataProformaDal.Text) Then _StrSql.Append(" AND  CAST(dd.DataDocumento AS DATE) >='" & txt_DataProformaDal.ValoreDB & "'")
        If Not String.IsNullOrEmpty(txt_DataProformaAL.Text) Then _StrSql.Append(" AND  CAST(dd.DataDocumento AS date) <='" & txt_DataProformaAL.ValoreDB & "'")
        If Not String.IsNullOrEmpty(txt_DataSpedizioneDal.Text) Then _StrSql.Append(" AND  CAST(s.DataSpedizione AS DATETIME) >='" & txt_DataSpedizioneDal.ValoreDB & "'")
        If Not String.IsNullOrEmpty(txt_DataSpedizioneAl.Text) Then _StrSql.Append(" AND  CAST(s.DataSpedizione AS DATETIME) <='" & txt_DataSpedizioneAl.ValoreDB & "'")
        If Not String.IsNullOrEmpty(txt_numeroProforma.Text) Then _StrSql.Append(" AND  dd.numero='" & txt_numeroProforma.ValoreDB & "'")
        If Not String.IsNullOrEmpty(ddl_Stato.SelectedValue) Then _StrSql.Append(" AND  dd.IDStatoDocumento=" & ddl_Stato.SelectedValue & "")

        Dim dm As New DataManager
        Dim dt As DataTable = Nothing
        Try
            dt = dm.GetDataTable(_StrSql.ToString)
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
        Return dt
    End Function
    Private Sub cmd_exportSuExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_exportSuExcel.Click
        Dim _MS As New MemoryStream
        Dim _Dt As DataTable = CaricaDT()
        If _Dt IsNot Nothing Then
            _Dt.TableName = "SpedizioniViaPEC"

            SAApplication.Utility.Excel.EsportaInExcel("SpedizioniViaPEC", _Dt, _MS)
            _MS.Close()

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "RicercaSedizioniPEC_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".xls"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "RicercaSedizioniPEC"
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
    Private Sub gv_Proforme_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Proforme.PageIndexChanging
        gv_Proforme.PageIndex = e.NewPageIndex
        Dim dt As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("dt"))

        gv_Proforme.DataSource = dt
        gv_Proforme.DataBind()

    End Sub

    Private Sub gv_Proforme_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Proforme.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim lbl_IDRisorsaImmagine As GeLabel = DirectCast(e.Row.FindControl("lbl_IDRisorsaImmagine"), GeLabel)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)
                If Not String.IsNullOrEmpty(lbl_IDRisorsaImmagine.Text) Then

                    Risorsa_Allegata.ValoreDB = RisorsaController.GetOggetto(lbl_IDRisorsaImmagine.Text)
                    Risorsa_Allegata.Visible = True
                Else
                    Risorsa_Allegata.Visible = False
                End If
        End Select
    End Sub
End Class