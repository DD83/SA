Imports SAApplication.Utility
Imports SAControl.Componenti
Imports System.Drawing
Imports SAControl.Controlli
Imports SAApplication
Imports AjaxControlToolkit
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.IO

Public Class ListePraticheCLO
    Inherits PaginaBase

#Region "Proprietà"

    Private Property DtListe As DataTable
        Get
            Return ViewState("IDLista")
        End Get
        Set(value As DataTable)
            ViewState("IDLista") = value
        End Set
    End Property

    Private Property DtAperti As DataTable
        Get
            Return ViewState("DtAperti")
        End Get
        Set(value As DataTable)
            ViewState("DtAperti") = value
        End Set
    End Property

    Private Property IDTipoTariffario As Integer?
        Get
            Return ViewState("IDTipoTariffario")
        End Get
        Set(value As Integer?)
            ViewState("IDTipoTariffario") = value
        End Set
    End Property
    Private Property IndiceAccordion As Integer?
        Get
            Return ViewState("IndiceAccordion")
        End Get
        Set(value As Integer?)
            ViewState("IndiceAccordion") = value
        End Set
    End Property
    Private Property IndiceGv As Integer?
        Get
            Return ViewState("IndiceGv")
        End Get
        Set(value As Integer?)
            ViewState("IndiceGv") = value
        End Set
    End Property
#End Region


    Private Sub IterLiquidativo_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            Dim s As ScriptManager = DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager)
            s.AsyncPostBackTimeout = 300
            s.EnablePartialRendering = True
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        DirectCast(Me.Master, SAWeb.MasterPage).MostraPannelloDiSinistra = False
        If Not IsPostBack Then

            'StrumentiControllo.RiempiListe(ddl_assicurazione.Items, IterLiquidativoController.getAssicurazioniUtente(IdentitaCorrente.ID), True, True)
            'StrumentiControllo.RiempiListe(ddl_StatoIter.Items, IterLiquidativoController.getStatiIter, True


            Dim ht As Hashtable = RestituisciCoockiesRicerca()
            If ht IsNot Nothing Then
                StrumentiControllo.Bindatore(ht, up_ricerca)
                If ht.Contains("Regione") Then txt_Regione.ValoreDB = ht("Regione")
                If ht.Contains("Provincia") Then txt_Provincia.ValoreDB = ht("Provincia")
                If ht.Contains("Comune") Then txt_Comune.ValoreDB = ht("Comune")
                If ht.Contains("TipoTariffario") Then Me.IDTipoTariffario = CInt(ht("IDTipoTariffario"))
                If ht.Contains("IndiceGv") Then Me.IndiceGv = CInt(ht("IndiceGv"))
            Else
                Dim thisMonth As New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                txt_DataSinistroDal.ValoreDB = thisMonth
                txt_DataSinistroAl.ValoreDB = thisMonth.AddMonths(1).AddDays(-1)
            End If
            'BindPagamenti()
            binda()
        End If
    End Sub


    'Private Sub BindPagamenti()
    '    Dim _StrSql As New StringBuilder
    '    _StrSql.Append(" Select Top 5 CompetenzaDal,CompetenzaAl,ImportoPagamento,IDDatiDocumento,Letto=ISNULL(Letto,0)")
    '    _StrSql.Append(" ,IDRisorsaimmagine=(select max(idrisorsaimmagine) from VistaRisorseImmagini where Chiave1='1' and Chiave2=CONVERT(varchar(50),p.iddatidocumento) and Chiave3='0' and Chiave4='pdf')")
    '    _StrSql.Append("  from VistaPagamenti P")
    '    _StrSql.Append("  INNER JOIN Fornitori F ON P.IDFornitore=F.IDFornitore")
    '    _StrSql.Append("  where")
    '    _StrSql.Append("  F.IDUtente=" & Me.IdentitaCorrente.ID)
    '    _StrSql.Append("  order by P.IDDatiDocumento desc")
    '    Dim DM As New DataManager
    '    Try
    '        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString())
    '        Gv_Compensi.DataSource = DT
    '        Gv_Compensi.DataBind()
    '    Catch ex As Exception
    '    Finally
    '        DM.Dispose()
    '    End Try
    'End Sub

    Private Sub cmd_Ricerca_Click(sender As Object, e As System.EventArgs) Handles cmd_Ricerca.Click
        binda()
    End Sub
    Private Sub binda()
        Dim ds As DataSet = EseguiStored(False)
        DtListe = ds.Tables(0)
        DtListe.PrimaryKey = New DataColumn() {DtListe.Columns("IDTipoTariffario")}

        DtAperti = ds.Tables(1)
        DtAperti.PrimaryKey = New DataColumn() {DtAperti.Columns("IDVeicolo"), DtAperti.Columns("IDDatiDocPratica")}

        BindaAccordion()
    End Sub

    Private Function EseguiStored(Export As Boolean) As DataSet
        Dim dm As New DataManager
        Try

            MemorizzaCoockiesRicerca()

            Dim _par As New List(Of SqlClient.SqlParameter)


            _par.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))


            If String.IsNullOrEmpty(txt_DataSinistroDal.Text) Then
                _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", txt_DataSinistroDal.Text))
            End If
            If String.IsNullOrEmpty(txt_DataSinistroAl.Text) Then
                _par.Add(New SqlClient.SqlParameter("@DataSinistroAl", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@DataSinistroAl", txt_DataSinistroAl.Text))
            End If

            If Not String.IsNullOrEmpty(txt_Regione.ValoreDB) Then
                _par.Add(New SqlClient.SqlParameter("@Regione", Integer.Parse(txt_Regione.ValoreDB)))
            Else
                _par.Add(New SqlClient.SqlParameter("@Regione", DBNull.Value))
            End If
            If Not String.IsNullOrEmpty(txt_Provincia.ValoreDB) Then
                _par.Add(New SqlClient.SqlParameter("@Provincia", Integer.Parse(txt_Provincia.ValoreDB)))
            Else
                _par.Add(New SqlClient.SqlParameter("@Provincia", DBNull.Value))
            End If

            If Not String.IsNullOrEmpty(txt_Comune.ValoreDB) Then
                _par.Add(New SqlClient.SqlParameter("@Comune", Integer.Parse(txt_Comune.ValoreDB)))
            Else
                _par.Add(New SqlClient.SqlParameter("@Comune", DBNull.Value))
            End If


            If Not String.IsNullOrEmpty(txt_Comune.ValoreDB) Then
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffario", IDTipoTariffario))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffario", DBNull.Value))
            End If
            _par.Add(New SqlClient.SqlParameter("@Export", Export))


            Return dm.GetDataSetByProcedure("up_GetListeCLO", _par, 180)


        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try
    End Function



    Private Sub BindaAccordion()
        If Not IsPostBack AndAlso Me.IDTipoTariffario.HasValue Then
            Me.IndiceAccordion = DtListe.Rows.IndexOf(DtListe.Rows.Find(IDTipoTariffario))
            Accordion_Liste.SelectedIndex = Me.IndiceAccordion
        End If


        Accordion_Liste.DataSource = DtListe.DefaultView
        Accordion_Liste.DataBind()
    End Sub

    Private Sub Accordion_Liste_ItemCommand(sender As Object, e As System.Web.UI.WebControls.CommandEventArgs) Handles Accordion_Liste.ItemCommand
        If Not String.IsNullOrEmpty(e.CommandArgument) Then

            Me.IndiceGv = 0
            Me.IDTipoTariffario = Int32.Parse(e.CommandArgument)
            Dim Gv_Pratiche As GeGridView = DirectCast(sender, Accordion).FindControl("Gv_Pratiche")
            If Gv_Pratiche IsNot Nothing Then Gv_Pratiche.Visible = False

        End If
        binda()
    End Sub


    Private Sub Accordion_Liste_ItemDataBound(sender As Object, e As AjaxControlToolkit.AccordionItemEventArgs) Handles Accordion_Liste.ItemDataBound
        Select Case e.ItemType
            Case AjaxControlToolkit.AccordionItemType.Content

                If Accordion_Liste.SelectedIndex = e.ItemIndex Then
                    Dim HF As HiddenField = DirectCast(e.AccordionItem.FindControl("HF_IdTipo"), HiddenField)
                    Dim Gv_Pratiche As GeGridView = e.AccordionItem.FindControl("Gv_Pratiche")
                    Gv_Pratiche.Visible = True
                    If Not IsPostBack AndAlso Me.IndiceGv.HasValue Then Gv_Pratiche.PageIndex = Me.IndiceGv
                    Dim DR() As DataRow = DtAperti.Select("IDTipoTariffario=" & HF.Value)
                    If DR IsNot Nothing AndAlso DR.Count > 0 Then
                        Dim DTPr As DataTable = DR.CopyToDataTable()
                        Gv_Pratiche.DataSource = DTPr
                        Gv_Pratiche.DataBind()
                    Else
                        Gv_Pratiche.DataSource = DR
                        Gv_Pratiche.DataBind()
                    End If


                End If

        End Select
    End Sub

    Protected Sub GV_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)

        Dim gv As GridView = DirectCast(sender, GridView)
        Me.IndiceGv = e.NewPageIndex
        MemorizzaCoockiesRicerca()

        gv.PageIndex = e.NewPageIndex
        gv.DataSource = DtAperti
        gv.DataBind()

    End Sub


    Protected Sub GV_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Select Case sender.id
            Case "Gv_Pratiche"
                Select Case e.Row.RowType
                    Case DataControlRowType.DataRow
                        Dim dr As DataRowView = DirectCast(e.Row.DataItem, DataRowView)
                        Dim HL_apriMappa As GeHyperLink = DirectCast(e.Row.FindControl("HL_apriMappa"), GeHyperLink)

                        If Not dr("Latitudine") Is DBNull.Value AndAlso Not dr("Longitudine") Is DBNull.Value Then
                            'HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", dr("Latitudine"), dr("Longitudine"))
                            HL_apriMappa.NavigateUrl = String.Format("http://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:green%7Clabel:CL%7C{0},{1}&zoom=17&size=400x400&sensor=false", dr("Latitudine").ToString.Replace(",", "."), dr("Longitudine").ToString.Replace(",", "."))
                            HL_apriMappa.Visible = True
                        End If
                End Select
        End Select
    End Sub


    'Protected Sub txt_Sinistro_TextChanged(sender As Object, e As EventArgs)
    '    Dim _gv As GridView = StrumentiControllo.GetParent(sender, GetType(GridView))
    '    Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
    '    Dim chiavi As DataKey = _gv.DataKeys(_row.RowIndex)
    '    Dim iddatidocPratica As Integer = chiavi(0)
    '    Dim IDVeicolo As Integer = chiavi(1)
    '    Dim v As New Veicolo
    '    v.IDPratica = iddatidocPratica
    '    v.ID = IDVeicolo
    '    v.NumeroSinistro = DirectCast(sender, GeTextBox).Text
    '    Dim dr As DataRow = DtAperti.Rows.Find({IDVeicolo, iddatidocPratica})
    '    dr("NumeroSinistro") = v.NumeroSinistro
    '    Dim dm As New DataManager
    '    Try
    '        VeicoloController.Aggiorna(dm, v)
    '    Catch ex As Exception
    '    Finally
    '        dm.Dispose()
    '    End Try
    '    BindaAccordion()
    'End Sub

    Private Sub Accordion_Liste_Load(sender As Object, e As EventArgs) Handles Accordion_Liste.Load
        If Not IsPostBack Then Accordion_Liste.SelectedIndex = -1

    End Sub


    Protected Sub cmd_exportSuExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim _MS As New MemoryStream
        Dim ds As DataSet = EseguiStored(True)
        If ds IsNot Nothing Then

            SAApplication.Utility.Excel.EsportaInExcel("Lista delle pratiche da definire", ds.Tables(0), _MS)
            _MS.Close()

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "RichiesteVerbali_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".xls"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "ListeRichiesteVerbali"
            _Stampa.Risorsa.Chiave4 = "xls"
            _Stampa.Risorsa.Versione = 999
            _Stampa.Risorsa.ByteData = _MS.ToArray

            _Stampa.Risorsa = RisorsaController.Aggiorna(_Stampa.Risorsa, False)

            grm_file.ValoreDB = _Stampa.Risorsa

            BindaAccordion()

        End If
    End Sub
    Private Sub MemorizzaCoockiesRicerca()
        Dim _Hash As New Hashtable
        If Me.IDTipoTariffario.HasValue Then _Hash.Add("IDTipoTariffario", IDTipoTariffario)
        If Me.IndiceGv.HasValue Then _Hash.Add("IndiceGv", IndiceGv)
        StrumentiControllo.RaccogliParametriWhere(up_ricerca, _Hash)

        Dim _coockie As HttpCookie
        If Request.Cookies("Ricerca") IsNot Nothing AndAlso Request.Cookies("Ricerca")("IDRicerca") = "RichiesteVerbali" Then
            _coockie = Request.Cookies("Ricerca")
        Else
            _coockie = New HttpCookie("Ricerca")
        End If
        _coockie("IDRicerca") = "RichiesteVerbali"

        If _Hash IsNot Nothing Then
            Dim stringaparametri As String = ""

            For Each Key As Object In _Hash.Keys
                stringaparametri += Key & "^^" & _Hash(Key) & "§§"
            Next
            stringaparametri = stringaparametri.TrimEnd("§§")
            _coockie("Parametri") = stringaparametri
            Dim scadenza As Date = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            scadenza = DateAdd(DateInterval.Hour, 1, scadenza)
            _coockie.Expires = scadenza
        Else
            _coockie.Expires = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        End If
        Response.Cookies.Add(_coockie)
    End Sub
    Private Function RestituisciCoockiesRicerca() As Hashtable
        Dim _Hash As Hashtable = Nothing
        If Request.Cookies("Ricerca") IsNot Nothing AndAlso Request.Cookies("Ricerca")("IDRicerca") = "RichiesteVerbali" Then
            Dim _stringparams As String = Request.Cookies("Ricerca")("Parametri")
            If Not String.IsNullOrEmpty(_stringparams) Then
                Dim _params() As String = _stringparams.Split("§§")
                _Hash = New Hashtable
                For Each _Parametro As String In _params
                    If Not String.IsNullOrEmpty(_Parametro) Then
                        Dim arr() As String = _Parametro.Split("^^")
                        _Hash.Add(arr(0), arr(arr.Length - 1))
                    End If
                Next
            End If
        End If
        Return _Hash
    End Function

End Class