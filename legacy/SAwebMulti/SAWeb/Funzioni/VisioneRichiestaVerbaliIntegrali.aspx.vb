Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAWeb.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAControl.Controlli
Imports SAApplication
Imports System.IO
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Utility
Imports SAApplication.DataUtility.Serializzazione

Public Class VisioneRichiestaVerbaliIntegrali
    Inherits PaginaBase

    Private Property Richieste As List(Of RichiestaVerbaleIntegrale)
        Get
            Return LeggiDatiTemporanei(ViewState("Richieste"))
        End Get
        Set(ByVal Value As List(Of RichiestaVerbaleIntegrale))
            ViewState("Richieste") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            txt_DataDa.ValoreDB = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToShortDateString
            txt_DataA.ValoreDB = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToShortDateString
            Dim _Lista As List(Of TipoGenerico) = TipoGenericoController.GetTipiFornitori(Nothing)
            StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "PC" OrElse TF.Codice = "PS" OrElse _
                                                                                                       TF.Codice = "PP" OrElse TF.Codice = "PM" OrElse TF.Codice = "VVFF" OrElse _
                                                                                                       TF.Codice = "CFS" OrElse TF.Codice = "GF" OrElse TF.Codice = "CC").ToArray, "DescrizioneTipo", "DescrizioneTipo", True, True)

            'lnk_Cerca_Click(lnk_Cerca, Nothing)
        End If
    End Sub

    Private Sub GridView1_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        'AE
        'If 0 = 1 And e.Row.RowType = DataControlRowType.DataRow Then
        'Dim ris As GeRisorsaManager = e.Row.FindControl("Ris_Allegato")
        'If DirectCast(e.Row.DataItem, RichiestaVerbaleIntegrale).Risorsa.ID.HasValue Then
        '    ris.ValoreDB = DirectCast(e.Row.DataItem, RichiestaVerbaleIntegrale).Risorsa
        'Else
        '   ris.ValoreDB = Nothing
        'End If
        'End If
        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    Dim dr As DataRowView = e.Row.DataItem
        '    Dim Linktestuale As GeHyperLink = e.Row.FindControl("LinkTestuale")
        '    Linktestuale.NavigateUrl = "~/Handler/VisualizzaRisorsa.ashx?IdRisorsa=" & Utility.Crypt.EncryptQueryString(dr("idRisorsa"))
        'End If

    End Sub

    Private Sub lnk_Cerca_Click(sender As Object, e As System.EventArgs) Handles lnk_Cerca.Click
        'AE
        'Richieste = RichiestaVerbaleIntegraleController.GetRichiestaVerbale(txt_DataDa.ValoreDB, txt_DataA.ValoreDB, txt_Regione.ValoreDB, txt_Provincia.ValoreDB, txt_Comune.ValoreDB, ddl_TipoFornitore.SelectedValue, txt_Verbalizzante.ValoreDB)
        'GridView1.DataSource = Richieste
        'GridView1.DataBind()

        'AE:INIZIO

        Dim Automatico As Boolean = Boolean.Parse(rdl_TipoInvio.ValoreDB)
        Dim li As New List(Of RichiestaVerbaleIntegrale)
        Dim i As RichiestaVerbaleIntegrale
        Dim _StrSql As New StringBuilder
        _StrSql.Append(" select RV.IDRichietaInviata,RV.IDFornitore,RV.IDRisorsa,RV.DataInserimento as DataCreazione,RV.IDUtenteInserimento,sollecito=isnull(RV.Sollecito,0),penale=isnull(RV.Penale ,0)")
        _StrSql.Append(" ,VF.Nominativo as Ente,Vi.Regione,Vi.Provincia,Vi.Comune")
        If Automatico Then
            _StrSql.Append(" ,CASE WHEN S.DataSpedizione is not null then 'Spedito' ")
            _StrSql.Append("  WHEN S.Errore is not null then 'In Errore' ")
            _StrSql.Append("  WHEN S.IDMessaggio is not null then 'In Spedizione' ")
            _StrSql.Append(" ELSE '' end as StatoInvio ")
            _StrSql.Append(" ,fol.DataInvio as FX_DT_INVIO")
            _StrSql.Append(" ,fol.Stato as FX_Stato")
            _StrSql.Append(" ,fol.Errore as FX_Errore")
        Else
            _StrSql.Append(" , ''  as StatoInvio ")
            _StrSql.Append(" ,FX_DT_INVIO=''")
            _StrSql.Append(" ,FX_Stato=''")
            _StrSql.Append(" ,FX_Errore=''")

        End If
        _StrSql.Append(" from RichiesteVerbaliIntegrali RV")
        _StrSql.Append(" INNER JOIN VistaFornitori VF ON RV.IDFornitore=VF.IDFornitore")
        If Automatico Then
            _StrSql.Append(" LEFT OUTER JOIN Messaggi M ON RV.IDRichietaInviata=M.IDOggettoInviante AND M.IDTipoOggettoInviante=12")
            _StrSql.Append(" LEFT OUTER JOIN Spedizioni S ON M.IDMessaggio=S.IDMessaggio")
        End If
        _StrSql.Append(" left outer JOIN VistaIndirizzi Vi ON VF.IDIndirizzoResidenza=Vi.IDIndirizzo")
        _StrSql.Append(" left outer JOIN FaxOutLog fol ON fol.NumRichiesta=rv.IDRichietaInviata")
        _StrSql.Append(" Where 1=1")

        If Not String.IsNullOrEmpty(txt_DataDa.ValoreDB) Then _StrSql.Append(" and CAST(FLOOR(CAST(RV.DataInserimento AS FLOAT)) AS DATETIME)>='" & txt_DataDa.ValoreDB & " 00:00:00'")
        If Not String.IsNullOrEmpty(txt_DataA.ValoreDB) Then _StrSql.Append(" and CAST(FLOOR(CAST(RV.DataInserimento AS FLOAT)) AS DATETIME)<='" & txt_DataA.ValoreDB & "  23:59:59'")
        If Not String.IsNullOrEmpty(txt_Verbalizzante.ValoreDB) Then _StrSql.Append(" and VF.Nominativo like '%" & txt_Verbalizzante.ValoreDB & "%'")
        If Not String.IsNullOrEmpty(ddl_TipoFornitore.SelectedValue) Then _StrSql.Append(" and VF.TipoFornitore like '%" & ddl_TipoFornitore.SelectedValue & "%'")
        If Not String.IsNullOrEmpty(txt_Regione.ValoreDB) Then _StrSql.Append(" AND Vi.Regione like '" & txt_Regione.ValoreDB & "%'")
        If Not String.IsNullOrEmpty(txt_Provincia.ValoreDB) Then _StrSql.Append(" AND Vi.Provincia like '" & txt_Provincia.ValoreDB & "%'")
        If Not String.IsNullOrEmpty(txt_Comune.ValoreDB) Then _StrSql.Append(" and Vi.Comune like '" & txt_Comune.ValoreDB & "%'")

        If Automatico Then
            _StrSql.Append(" and isnull(RV.automatico,0)=1")
        Else
            _StrSql.Append(" and isnull(RV.automatico,0)=0")
        End If

        Dim dt As New DataTable 'System.Data.SqlClient.SqlDataReader
        Using conn As New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            Using command1 As SqlClient.SqlCommand = New SqlClient.SqlCommand(_StrSql.ToString(), conn)
                conn.Open()
                Using a As New SqlClient.SqlDataAdapter(command1)
                    a.Fill(dt)
                End Using
                'dr = command1.ExecuteReader()
                For Each dr As DataRow In dt.Rows
                    i = New RichiestaVerbaleIntegrale
                    'i.ListaRighe = RigaRichiestaVerbaleIntegraleController.GetRigheRichiestaVerbale(dr("IDRichietaInviata"))
                    i.ListaRighe = GetRigheRichiestaVerbale(dr("IDRichietaInviata"))
                    li.Add(i)
                    i = Nothing
                Next
            End Using
        End Using


        Me.Richieste = li
        li = Nothing
        'AE:FINE

        'GridView1.DataSource = Richieste
        GridView1.DataSource = dt
        GridView1.DataBind()



    End Sub

    'ae ------------------------------------------------
    Public Shared Function GetRigheRichiestaVerbale(ByVal _IDRichiesta As Integer?) As List(Of RigaRichiestaVerbaleIntegrale)
        Dim Dm As New DataManager
        Dim _List As List(Of RigaRichiestaVerbaleIntegrale) = Nothing
        Try
            _List = GetLista(Dm, _IDRichiesta)
        Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try
        Return _List
    End Function



    Private Shared Function GetLista(ByVal Dm As DataManager, ByVal _IDRichiesta As Integer?) As List(Of RigaRichiestaVerbaleIntegrale)
        Dim _Righe As New List(Of RigaRichiestaVerbaleIntegrale)
        Dim _RigaRichiestaVerbaleIntegrale As RigaRichiestaVerbaleIntegrale
        Dim _StrSql As New StringBuilder
        _StrSql.Append(" select RR.*,VP.Numero,VV.Targa,VV.Nominativo as Assicurazione,vp.dataCreazione,vp.Numero,vp.IndirizzoIncidente")
        _StrSql.Append("  from RigheRichiesteInviate RR")
        _StrSql.Append(" INNER JOIN VistaPratiche VP ON RR.IDDatiDocPratica=VP.IDDatiDocumento")
        _StrSql.Append(" INNER JOIN VistaVeicoliPratiche VV ON RR.IDVeicoloPratica=VV.IDVeicolo")
        _StrSql.Append(" Where RR.IDRichiestaInviata=" & _IDRichiesta)
        Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString)
        For Each DR As DataRow In dt.Rows
            _RigaRichiestaVerbaleIntegrale = New RigaRichiestaVerbaleIntegrale
            _RigaRichiestaVerbaleIntegrale.GetOggetto(DR)
            _RigaRichiestaVerbaleIntegrale.Veicolo.GetOggetto(DR)
            _RigaRichiestaVerbaleIntegrale.Pratica.GetOggetto(DR)
            _Righe.Add(_RigaRichiestaVerbaleIntegrale)
        Next

        Return _Righe
    End Function
    '-------------------------------------------------------

    Protected Sub EliminaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _Row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
        Dim lbl_ID As GeLabel = _Row.FindControl("lbl_ID")
        Dim _Ric As RichiestaVerbaleIntegrale = RichiestaVerbaleIntegraleController.getOggetto(Integer.Parse(lbl_ID.ValoreDB))
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            RichiestaVerbaleIntegraleController.Elimina(DM, _Ric)
            DM.CommitTrans()
            lnk_Cerca_Click(lnk_Cerca, Nothing)
        Catch ex As Exception
            DM.RollbackTrans()
            Throw ex
        Finally
            DM.Dispose()
        End Try


    End Sub


    Private Sub cmd_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_export.Click
        Dim _dm As New DataManager

        Try
            Dim _MS As New MemoryStream

            Dim dt As New DataTable("Elenco")

            dt.Columns.Add("Data_Sinistro")
            dt.Columns.Add("Indirizzo")
            dt.Columns.Add("Riferimento_SA")
            dt.Columns.Add("Protocollo_Sinistro")
            dt.Columns.Add("I_Targa")
            dt.Columns.Add("II_Targa")
            dt.Columns.Add("III_Targa")
            dt.Columns.Add("IV_Targa")
            dt.Columns.Add("V_Targa")

            dt.PrimaryKey = New DataColumn() {dt.Columns("Riferimento_SA")}


            For Each rv As RichiestaVerbaleIntegrale In Me.Richieste
                Dim contatore As Integer = 1
                For Each rrv As RigaRichiestaVerbaleIntegrale In rv.ListaRighe

                    Dim r As DataRow = dt.Rows.Find(rrv.Pratica.Numero)
                    If r Is Nothing Then
                        contatore = 1
                        r = dt.NewRow
                        r("Data_Sinistro") = rrv.Pratica.DataCreazione
                        r("Indirizzo") = rrv.Pratica.IndirizzoIncidente
                        r("Riferimento_SA") = rrv.Pratica.Numero
                        r("I_Targa") = rrv.Veicolo.Targa
                        dt.Rows.Add(r)
                    Else
                        If contatore = 2 Then r("II_Targa") = rrv.Veicolo.Targa
                        If contatore = 3 Then r("III_Targa") = rrv.Veicolo.Targa
                        If contatore = 4 Then r("IV_Targa") = rrv.Veicolo.Targa
                        If contatore = 5 Then r("V_Targa") = rrv.Veicolo.Targa
                    End If
                    contatore += 1
                Next
            Next


            SAApplication.Utility.Excel.EsportaInExcel("ELENCO SINISTRI RICHIESTI", dt, _MS)
            _MS.Close()


            Dim _Stampa As New Oggetti.Supporto.Stampa
            _Stampa.Risorsa.NomeFile = "ExportVerbali_" & IdentitaCorrente.ID & ".xls"
            _Stampa.Risorsa.Chiave1 = IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "ExportVerbali"
            _Stampa.Risorsa.Chiave4 = "xls"
            _Stampa.Risorsa.Versione = 999
            _Stampa.Risorsa.ByteData = _MS.ToArray

            RisorsaController.Aggiorna(_Stampa.Risorsa, False)


            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(sez_criteri, Me.GetType(), "SCRIPT", Script.ToString, True)

        Catch ex As Exception
        Finally
            _dm.Dispose()
        End Try

    End Sub
End Class