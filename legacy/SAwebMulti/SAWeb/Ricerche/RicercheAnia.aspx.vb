Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Reflection
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAControl
Imports System.ComponentModel
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti


Partial Public Class RicercheAnia
    Inherits PaginaBase
    Dim _LinkModifica As String = "~/workflow/Turing.aspx?CodFun=Turing"
    Dim _Parametro As String = "IdDatiDoc"


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim _Ruoli As List(Of Ruolo) = RuoloController.ListaRuoli(Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
            'Ania = _Ruoli.FindIndex(Function(R) R.Codice = "Assi") > -1
            'Commerciale = _Ruoli.FindIndex(Function(R) R.Codice = "Com") > -1
            StrumentiControllo.RiempiListe(ddl_StatoTrasparenza.Items, TrasparenzaController.ListaStati(4, 1, New Hashtable()), True)

            If Me.IdentitaCorrente.CodRuolo = "Assi" Then
                tr_Ass.Visible = False
            End If

            If Me.IdentitaCorrente.CodRuolo = "Com" Then
                linl_exportStat.Visible = False
            End If

            If Me.IdentitaCorrente.CodRuolo.ToUpper = "CLO".ToUpper Then
                TR_Operatore.Visible = False
            End If

            If Me.IdentitaCorrente.CodRuolo = "Assi" Then
                link_export.Visible = False
                Dim _Item As ListItem = ddl_StatoTrasparenza.Items.FindByText("Chiusa")
                ddl_StatoTrasparenza.SelectedValue = _Item.Value
                ddl_StatoTrasparenza.SolaLettura = True
            End If

            StrumentiControllo.RiempiListe(ddl_TipiChiamanti.Items, TrasparenzaController.fillTipiChiamanti(1, 1, New Hashtable()), True)
            StrumentiControllo.RiempiListe(ddl_Assicurazione.Items, TrasparenzaController.fillAssicurazioni(1, 1, New Hashtable()), True)
            StrumentiControllo.RiempiListe(ddl_tipoveicolo.Items, TipoGenericoController.GetTipiVeicoli().ToArray, "ID", "DescrizioneTipo", True)

            If Request.Params("CodFun") = "RicTraAp" Then ddl_StatoTrasparenza.SolaLettura = True

        End If

        Me.MostraAzioniDisponibili = False
    End Sub


    Protected Sub RicercaTrasparenza(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True


        Dim ht As New Hashtable
        If Me.IdentitaCorrente.CodRuolo = "Assi" Then
            ht.Add("IDUtenteAssicurazione", Me.IdentitaCorrente.ID)
        End If
        If Me.IdentitaCorrente.CodRuolo = "Com" Then
            ht.Add("IDUtenteCommerciale", Me.IdentitaCorrente.ID)
        End If

        If Me.IdentitaCorrente.CodRuolo.ToUpper = "CLO".ToUpper Then
            ht.Add("Operatore.Persona.ID", Me.IdentitaCorrente.ID)
        End If

        If Request.Params("CodFun") = "RicTraAp" Then
            ht.Add("CodiceStatoIn", "'1','4','7','8'")
        End If

        StrumentiControllo.RaccogliParametriWhere(Sez_Pulsanti, ht)
        Dim _arr As Array = TrasparenzaController.RicercaTrasparenza(Dm, Me.IdentitaCorrente.IdCommittente, Me.IdentitaCorrente.ID, ht, 1000)
        Dim _Lista As List(Of SAApplication.Oggetti.Documenti.Trasparenza) = _arr(0)

        Dim ConteggioPratiche As Integer = _arr(2)
        Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_arr(1))

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = Resources.Common.ltl_Trovata & " 1 " & Resources.Common.ltl_Trasparenza
        Else
            lbl_msg.Text = Resources.Common.ltl_Trovate & "<b>" & ConteggioPratiche & "</b>" & Resources.Common.ltl_Trasparenza
            If ConteggioPratiche > _Lista.Count Then
                lbl_msg.Text += "<br />" & Resources.Common.ltl_Mostrate & " <b>" & _Lista.Count & "</b>"
            End If
        End If

        link_export.NavigateUrl = "~/Handler/EsportaExcel.ashx?Id=" & IdViewState


        rp_Pratica.DataSource = _Lista
        rp_Pratica.DataBind()

        Dm.Dispose()

    End Sub

    Private Function CreaQueryRiepiloghi() As String
        Dim _StrSql As New StringBuilder("")
        _StrSql.Append(" SELECT DISTINCT TR.Numero as Protocollo, TR.DataSinistro as DataAttivazione,VT.Assicurazione,VT.Targa")
        _StrSql.Append(" ,TR.Regione,TR.Provincia,TR.Comune")
        _StrSql.Append(" ,case TipoChiamante when")
        _StrSql.Append(" 'Scatola Nera' then 'S'")
        _StrSql.Append(" when 'Cittadino' then 'C'")
        _StrSql.Append(" else 'F'")
        _StrSql.Append(" end  as AttivazioneDa,convert(varchar, TR.DataArrivo, 108) as OrarioArrivo,TR.CAI,TR.PRA")
        _StrSql.Append(" ,VT.NumeroOccupanti,VT.AirBagEsplosi,VT.TrasportoCarroAttrezzi")
        _StrSql.Append(" ,isnull(VTT.QtaVeicoli,0) as QtaVeicoli ,TR.PresenzaFeriti,TR.NumeroFeriti,TR.PresenzaTestimoni,TR.NumeroTestimoni")
        _StrSql.Append(" 	,TR.PertDanneggiate")
        _StrSql.Append(" 	,TR.PresenzaPedoni,TR.NumeroPedoni,'' as ""Condizioni metereologiche"",'' as ""Registrazione preventiva"",'' as ""Verifica PRA"",'' as ""Danni preesistenti"",'' as ""Numero Telaio""  ")
        _StrSql.Append(" from (")
        _StrSql.Append(" 	select    VD.Numero,VF.Cognome AS Fornitore,CPF.DataArrivo,DataSinistro,VI.Comune ,VD.IDDatiDocumento,VD.Stato")
        _StrSql.Append(" 	,VD.IDStatoDocumento,VD.CodiceStato ,TR.CAI ,TR.PRA ,TR.PresenzaFeriti,TR.NumeroFeriti,TR.PresenzaTestimoni")
        _StrSql.Append(" 	,TR.NumeroTestimoni,TR.NumeroTestimoniRiferiti ,TR.NumeroTestimoniVerificato,TR.PertDanneggiate")
        _StrSql.Append(" 	,TR.PresenzaPedoni,TR.NumeroPedoni ,ccd.IDChiamante,ccd.IDPersona,ccd.IDTipoChiamante,ccd.TipoChiamante")
        _StrSql.Append(" 	,ccd.Chiamante,VI.Circoscrizione,VI.Regione,VI.Provincia ,IDAssicurazione")
        _StrSql.Append(" 	,COUNT(TR.IDDatiDocumento) over() as NumeroTrasparenze  ")
        _StrSql.Append(" 	from VistaDocumenti VD ")
        _StrSql.Append(" 	INNER JOIN Trasparenza TR ON VD.IDDatiDocumento=TR.IDDatiDocumento  AND VD.CodiceStato='2' ")
        _StrSql.Append(" 	INNER JOIN CollegamentiPraticheFornitori CPF ON VD.IDDatiDocumento=CPF.IDDatiDocPratica  AND CPF.IDFornitore<>964 ")
        _StrSql.Append(" 	INNER JOIN ( select distinct IDDatiDocTrasparenza ,ASS.IDAssicurazione")
        _StrSql.Append(" 			from VeicoliTrasparenza vt ")
        _StrSql.Append(" 			INNER JOIN (select IDAssicurazione ")
        _StrSql.Append(" 				from VistaAssicurazioni ASS   ")
        _StrSql.Append(" 				where  1=1  ")
        If Me.IdentitaCorrente.CodRuolo <> "Assi" Then
            _StrSql.Append(" 				 AND (ASS.Nominativo = '" & ddl_Assicurazione.ValoreDB & "'  ")
            _StrSql.Append(" 				OR  ASS.NominativoGruppo = '" & ddl_Assicurazione.ValoreDB & "' ) ")
        Else
            _StrSql.Append(" 				 AND (ASS.IDUtente = " & Me.IdentitaCorrente.ID & "  ")
            _StrSql.Append(" 				 OR ASS.IDUtenteGruppo = " & Me.IdentitaCorrente.ID & ")  ")
        End If
        _StrSql.Append(" 			) ASS ON VT.IDAssicurazione=ASS.IDAssicurazione ")
        _StrSql.Append(" 			where VT.Cancellato=0")
        _StrSql.Append(" 	) INTER ON VD.IDDatiDocumento=INTER.IDDatiDocTrasparenza")
        _StrSql.Append(" 	 LEFT OUTER JOIN( select ccd.IDDatiDocumento,ccd.IDChiamante,ccd.IDPersona,ccd.IDTipoChiamante")
        _StrSql.Append(" 				,TC.TipoChiamante,ccd.Cognome as Chiamante from CollegamentiChiamantiDocumenti ccd ")
        _StrSql.Append(" 				inner join TipiChiamanti tc on ccd.idTipoChiamante=tc.idTipoChiamante  ")
        _StrSql.Append(" 				where ccd.DataCancellazione is null")
        _StrSql.Append(" 	) ccd ON TR.IDDatiDocumento=ccd.IDDatiDocumento ")
        _StrSql.Append(" 	LEFT OUTER JOIN VistaGeografia VI ON TR.IDTratta=VI.IDTratta  ")
        _StrSql.Append(" 	LEFT OUTER JOIN CollegamentiPraticheFornitori CPF ON TR.IDDatiDocumento=CPF.IDDatiDocPratica ")
        _StrSql.Append(" 	and CPF.Datacancellazione is null  ")
        _StrSql.Append(" 	LEFT OUTER JOIN VistaFornitori VF ON CPF.IDFornitore=VF.IDFornitore")
        _StrSql.Append(" 	where 1=1  ")
        _StrSql.Append(" 	AND  CAST(FLOOR(CAST(TR.DataSinistro AS FLOAT)) AS DATETIME) >='" & txt_DataIncidenteDal.ValoreDB & " 00:00:00'")
        _StrSql.Append(" 	AND  CAST(FLOOR(CAST(TR.DataSinistro AS FLOAT)) AS DATETIME) <='" & txt_DataIncidenteAl.ValoreDB & " 23:59:59'")
        _StrSql.Append("  ) TR  ")
        _StrSql.Append(" LEFT OUTER JOIN Vista_VeicoliTrasparenza VT ON TR.IDDatiDocumento=VT.IDDatiDocTrasparenza and VT.Cancellato=0 ")
        ' _StrSql.Append(" and TR.IDAssicurazione=VT.IDAssicurazione")
        _StrSql.Append(" LEFT OUTER JOIN (")
        _StrSql.Append(" 		select VT.IDDatiDocTrasparenza,COUNT(*) AS QtaVeicoli ")
        _StrSql.Append(" 		from Vista_VeicoliTrasparenza VT ")
        _StrSql.Append(" 		WHERE  VT.Cancellato=0  ")
        _StrSql.Append(" 		group by VT.IDDatiDocTrasparenza")
        _StrSql.Append("  )VTT  ON TR.IDDatiDocumento=VTT.IDDatiDocTrasparenza ")
        _StrSql.Append("  ORDER BY TR.DataSinistro desc,TR.Numero desc")

        Return _StrSql.ToString
    End Function


    Private Sub linl_exportStat_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles linl_exportStat.Click
        Dim _Errore As String = ""
        If String.IsNullOrEmpty(ddl_Assicurazione.ValoreDB) And Me.IdentitaCorrente.CodRuolo <> "Assi" Then _Errore = "Valorizzare l'Assicurazione"
        If String.IsNullOrEmpty(txt_DataIncidenteDal.ValoreDB) Then _Errore = "Valorizzare la Data da "
        If String.IsNullOrEmpty(txt_DataIncidenteAl.ValoreDB) Then _Errore = "Valorizzare la Data a"

        If String.IsNullOrEmpty(_Errore) Then
            Dim idviewstate As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(CreaQueryRiepiloghi())
            Me.Redirect("~/Handler/EsportaExcel.ashx?Id=" & idviewstate, "_blank", Nothing)
        Else
            Me.PopUp.Messaggio = _Errore
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Redirect = ""
            Me.PopUp.Mostra()
        End If


    End Sub
    Private Sub Redirect(ByVal url As String, ByVal target As String, ByVal windowFeatures As String)
        Dim context As HttpContext = HttpContext.Current

        If ((String.IsNullOrEmpty(target) OrElse
            target.Equals("_self", StringComparison.OrdinalIgnoreCase)) AndAlso
            String.IsNullOrEmpty(windowFeatures)) Then

            context.Response.Redirect(url)
        Else
            Dim page As Page = DirectCast(context.Handler, Page)
            If page Is Nothing Then
                Throw New InvalidOperationException(
                    "Cannot redirect to new window outside Page context.")
            End If
            url = page.ResolveClientUrl(url)

            Dim script As String
            If (Not String.IsNullOrEmpty(windowFeatures)) Then
                script = "window.open(""{0}"", ""{1}"", ""{2}"");"
            Else
                script = "window.open(""{0}"", ""{1}"");"
            End If

            script = String.Format(script, url, target, windowFeatures)
            ScriptManager.RegisterStartupScript(page, _
                GetType(Page), _
                "Redirect", _
                script, _
                True)
        End If
    End Sub

    Private Sub rp_Pratica_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Pratica.ItemDataBound
        If e.Item.DataItem IsNot Nothing Then
            Dim _tr As Trasparenza = DirectCast(e.Item.DataItem, Trasparenza)
            Dim ltr_SMSAPP As Literal = DirectCast(e.Item.FindControl("ltr_SMSAPP"), Literal)
            If _tr.TipoSMSAPP.HasValue Then
                ltr_SMSAPP.Visible = True
                ltr_SMSAPP.Text = _tr.ID & "<br/>"
                Select Case _tr.TipoSMSAPP
                    Case 1 : ltr_SMSAPP.Text += "Chiamata"
                    Case 2 : ltr_SMSAPP.Text += "Messaggio SMS"
                    Case 3 : ltr_SMSAPP.Text += "Autocerfificazione"
                End Select
            Else
                ltr_SMSAPP.Visible = False
            End If


            If DateDiff(DateInterval.Minute, If(_tr.Operatore.DataChiamata.HasValue, _tr.Operatore.DataChiamata.Value, If(_tr.DataIncidente.HasValue, _tr.DataIncidente.Value, _tr.DataDocumento.Value)), If(_tr.Operatore.DataArrivo.HasValue, _tr.Operatore.DataArrivo.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))) > 30 Then
                DirectCast(e.Item.FindControl("Operatore"), System.Web.UI.WebControls.Label).ForeColor = Drawing.Color.Red
                DirectCast(e.Item.FindControl("DataArrivo"), System.Web.UI.WebControls.Label).ForeColor = Drawing.Color.Red
            End If
        End If
    End Sub


    Private Sub timer_Autoricerca_Tick(sender As Object, e As EventArgs) Handles timer_Autoricerca.Tick
        If chk_AutoRicerca.Checked Then
            RicercaTrasparenza(sender, e)
        End If
    End Sub
End Class