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

Public Class ListeRichiesteVerbale
    Inherits PaginaBase

#Region "Proprietà"

    Private Property DtListe As DataTable
        Get
            Return ViewState("DtListe")
        End Get
        Set(value As DataTable)
            ViewState("DtListe") = value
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

    Public Property Consap As Boolean?
        Get
            Return ViewState("Consap")
        End Get
        Set(value As Boolean?)
            ViewState("Consap") = value
        End Set
    End Property

    Public Property IDTipoTariffario As Integer?
        Get
            Return ViewState("IDTipoTariffario")
        End Get
        Set(value As Integer?)
            ViewState("IDTipoTariffario") = value
        End Set
    End Property

    Public Property IDRegione As Integer?
        Get
            Return ViewState("IDRegione")
        End Get
        Set(value As Integer?)
            ViewState("IDRegione") = value
        End Set
    End Property

    Public Property IDProvincia As Integer?
        Get
            Return ViewState("IDProvincia")
        End Get
        Set(value As Integer?)
            ViewState("IDProvincia") = value
        End Set
    End Property

    Public Property IDComune As Integer?
        Get
            Return ViewState("IDComune")
        End Get
        Set(value As Integer?)
            ViewState("IDComune") = value
        End Set
    End Property
    Public Property Regione As String
        Get
            Return ViewState("Regione")
        End Get
        Set(value As String)
            ViewState("Regione") = value
        End Set
    End Property

    Public Property Provincia As String
        Get
            Return ViewState("Provincia")
        End Get
        Set(value As String)
            ViewState("Provincia") = value
        End Set
    End Property

    Public Property Comune As String
        Get
            Return ViewState("Comune")
        End Get
        Set(value As String)
            ViewState("Comune") = value
        End Set
    End Property
    Private Property IndiceAccordionListe As Integer?
        Get
            Return ViewState("IndiceAccordionListe")
        End Get
        Set(value As Integer?)
            ViewState("IndiceAccordionListe") = value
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

    Private Property CodiceAccordion As String
        Get
            Return ViewState("CodiceAccordion")
        End Get
        Set(value As String)
            ViewState("CodiceAccordion") = value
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
        If Not IsPostBack Then

            Dim ht As Hashtable = RestituisciCoockiesRicerca()
            If ht IsNot Nothing Then
                StrumentiControllo.Bindatore(ht, up_ricerca)
                'If ht.Contains("IDRegioneFiltro") Then AUT_Regione.Text = RegioneController.GetRegione(CInt(ht("IDRegioneFiltro"))).Regione
                'If ht.Contains("IDProvinciaFiltro") Then AUT_Provincia.Text = ProvinciaController.GetProvincia(CInt(ht("IDProvinciaFiltro"))).Provincia
                'If ht.Contains("IDComuneFiltro") Then AUT_Comune.Text = ComuneController.GetComune(CInt(ht("IDComuneFiltro"))).Comune
                If ht.Contains("IDFornitore") Then AUT_Fornitore.Text = FornitoreController.getOggetto(CInt(ht("IDFornitore"))).Persona.Denominazione
                If ht.Contains("IDTipoTariffario") Then Me.IDTipoTariffario = CInt(ht("IDTipoTariffario"))
                If ht.Contains("IndiceGv") Then Me.IndiceGv = CInt(ht("IndiceGv"))
                If ht.Contains("IDRegione") Then
                    Me.IDRegione = CInt(ht("IDRegione"))
                    Me.Regione = RegioneController.GetRegione(Me.IDRegione).Regione
                End If

                If ht.Contains("IDProvincia") Then
                    Me.IDProvincia = CInt(ht("IDProvincia"))
                    Me.Provincia = ProvinciaController.GetProvincia(Me.IDProvincia).Provincia
                End If

                If ht.Contains("IDComune") Then
                    Me.IDComune = CInt(ht("IDComune"))
                    Me.Comune = ComuneController.GetComune(Me.IDComune).Comune
                End If


            End If
            AUT_Fornitore.ContextKey = Me.IdentitaCorrente.ID.ToString & AUT_Fornitore.ContextKey
            binda()

        End If
    End Sub
    Private Sub cmd_Ricerca_Click(sender As Object, e As System.EventArgs) Handles cmd_Ricerca.Click
        Me.IDRegione = Nothing
        Me.IDProvincia = Nothing
        Me.IDComune = Nothing
        binda()
    End Sub
    Private Sub binda()
        Dim ds As DataSet = EseguiStored(False)
        If Me.IDComune.HasValue Then
            DtListe = ds.Tables(3)
            'DtListe.PrimaryKey = New DataColumn() {DtListe.Columns("IDTipoTariffario")}
            Me.CodiceAccordion = "Liste"
        ElseIf Me.IDProvincia.HasValue Then
            DtListe = ds.Tables(2)
            'DtListe.PrimaryKey = New DataColumn() {DtListe.Columns("IDComune")}
            Me.CodiceAccordion = "Comuni"
        ElseIf Me.IDRegione.HasValue Then
            DtListe = ds.Tables(1)
            'DtListe.PrimaryKey = New DataColumn() {DtListe.Columns("IDProvincia")}
            Me.CodiceAccordion = "Province"
        Else
            DtListe = ds.Tables(0)

            If Me.IDTipoTariffario.HasValue AndAlso Me.IDTipoTariffario = -1 Then
                Me.CodiceAccordion = "Notifiche"
            Else
                Me.CodiceAccordion = "Regioni"
            End If

        End If
        'DtListe.PrimaryKey = New DataColumn() {DtListe.Columns("ID")}

        If DtListe.Rows.Count > 0 Then
            Me.Regione = DtListe.Rows(0)("Regione").ToString
            Me.Provincia = DtListe.Rows(0)("Provincia").ToString
            Me.Comune = DtListe.Rows(0)("Comune").ToString
        Else
            Me.Regione = ""
            Me.Provincia = ""
            Me.Comune = ""
        End If

        DtAperti = ds.Tables(4)
        DtAperti.PrimaryKey = New DataColumn() {DtAperti.Columns("IDVeicolo"), DtAperti.Columns("IDDatiDocPratica")}

        BindaAccordion()

        div_navigazione.Visible = IDRegione.HasValue

        Link_Regione.Text = "Regione selezionata: <b>" & Me.Regione & "</b>"
        If Me.IDRegione.HasValue Then Link_Regione.CommandArgument = Me.IDRegione
        Link_Regione.Visible = IDRegione.HasValue

        Link_Provincia.Text = "Provincia selezionata: <b>" & Me.Provincia & "</b>"
        If Me.IDProvincia.HasValue Then Link_Provincia.CommandArgument = Me.IDProvincia
        Link_Provincia.Visible = IDProvincia.HasValue

        Link_Comune.Text = "Comune selezionato: <b>" & Me.Comune & "</b>"
        If Me.IDComune.HasValue Then Link_Comune.CommandArgument = Me.IDComune
        Link_Comune.Visible = IDComune.HasValue

    End Sub

    Private Function EseguiStored(Export As Boolean) As DataSet
        Dim dm As New DataManager
        Try

            MemorizzaCoockiesRicerca()

            Dim _par As New List(Of SqlClient.SqlParameter)


            _par.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))

            If Not IDTipoTariffario.HasValue Then
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffarioTipoIncidente", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffarioTipoIncidente", IDTipoTariffario.Value))
            End If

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

            'If Not String.IsNullOrEmpty(AUT_Regione.ValoreDB) Then
            '    _par.Add(New SqlClient.SqlParameter("@IDRegioneFiltro", Integer.Parse(AUT_Regione.ValoreDB)))
            'Else
            '    _par.Add(New SqlClient.SqlParameter("@IDRegioneFiltro", DBNull.Value))
            'End If
            'If Not String.IsNullOrEmpty(AUT_Provincia.ValoreDB) Then
            '    _par.Add(New SqlClient.SqlParameter("@IDProvinciaFiltro", Integer.Parse(AUT_Provincia.ValoreDB)))
            'Else
            '    _par.Add(New SqlClient.SqlParameter("@IDProvinciaFiltro", DBNull.Value))
            'End If

            'If Not String.IsNullOrEmpty(AUT_Comune.ValoreDB) Then
            '    _par.Add(New SqlClient.SqlParameter("@IDComuneFiltro", Integer.Parse(AUT_Comune.ValoreDB)))
            'Else
            '    _par.Add(New SqlClient.SqlParameter("@IDComuneFiltro", DBNull.Value))
            'End If

            If Not String.IsNullOrEmpty(AUT_Fornitore.ValoreDB) Then
                _par.Add(New SqlClient.SqlParameter("@IDCorpo", Integer.Parse(AUT_Fornitore.ValoreDB)))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDCorpo", DBNull.Value))
            End If

            _par.Add(New SqlClient.SqlParameter("@Export", Export))

            If Me.IDRegione.HasValue Then
                _par.Add(New SqlClient.SqlParameter("@IDRegione", Me.IDRegione.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDRegione", DBNull.Value))
            End If
            If Me.IDProvincia.HasValue Then
                _par.Add(New SqlClient.SqlParameter("@IDProvincia", Me.IDProvincia.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
            End If

            If Me.idcomune.hasvalue Then
                _par.Add(New SqlClient.SqlParameter("@IDComune", Me.IDComune.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
            End If

            If Me.Consap.HasValue Then
                _par.Add(New SqlClient.SqlParameter("@Consap", Me.Consap.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@Consap", 0))
            End If

            Return dm.GetDataSetByProcedure("up_GetListeRichiesteVerbali", _par, 180)


        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try
    End Function



    Private Sub BindaAccordion()
        If Not IsPostBack AndAlso Me.IDTipoTariffario.HasValue Then
            'If Not IsPostBack AndAlso Me.CodiceAccordion = "Liste" AndAlso Me.IDTipoTariffario.HasValue Then
            'If Not IsPostBack AndAlso Me.IDTipoTariffario.HasValue Then
            Me.IndiceAccordionListe = DtListe.Rows.IndexOf(DtListe.Select("ID=" & IDTipoTariffario).FirstOrDefault)
            Accordion_Liste.SelectedIndex = Me.IndiceAccordionListe
        End If

        Accordion_Liste.DataSource = DtListe.DefaultView
        Accordion_Liste.DataBind()

    End Sub
    Public Sub Accordion_Load(sender As Object, e As EventArgs)
        'If Not IsPostBack Then
        '    DirectCast(sender, Accordion).SelectedIndex = -1
        'End If

        If Not IsPostBack Then
            If IndiceAccordionListe.HasValue Then
                Accordion_Liste.SelectedIndex = IndiceAccordionListe
            Else
                Accordion_Liste.SelectedIndex = -1
            End If
        End If
    End Sub

    Public Sub Accordion_ItemCommand(sender As Object, e As System.Web.UI.WebControls.CommandEventArgs)
        Select Case Me.CodiceAccordion
            Case "Regioni"
                If e.CommandName = "TornaIndietro" Then
                    Me.IDRegione = Nothing
                    DirectCast(sender, Accordion).SelectedIndex = -1
                Else
                    If e.CommandArgument = "-1" Then
                        Me.IDRegione = Nothing
                        Me.IDTipoTariffario = -1
                        Me.CodiceAccordion = "Notifiche"
                    Else
                        Me.IDRegione = Int32.Parse(e.CommandArgument)
                        DirectCast(sender, Accordion).SelectedIndex = -1
                    End If
                End If

            Case "Province"
                If e.CommandName = "TornaIndietro" Then
                    Me.IDRegione = Nothing
                    Me.IDProvincia = Nothing
                Else
                    Me.IDProvincia = Int32.Parse(e.CommandArgument)
                End If
                DirectCast(sender, Accordion).SelectedIndex = -1
            Case "Comuni"
                If e.CommandName = "TornaIndietro" Then
                    Me.IDRegione = Int32.Parse(e.CommandArgument)
                    Me.IDProvincia = Nothing
                    Me.IDComune = Nothing
                Else
                    Me.IDComune = Int32.Parse(e.CommandArgument)
                    Me.IndiceGv = 0
                    Me.IDTipoTariffario = 8 ' di defoult apro le pratiche normali
                    Dim Gv_Pratiche As GeGridView = DirectCast(sender, Accordion).FindControl("Gv_Pratiche")
                    If DtAperti IsNot Nothing AndAlso DtAperti.Rows.Count > 0 Then
                        Gv_Pratiche.DataSource = DtAperti.DefaultView
                        Gv_Pratiche.DataBind()
                    End If

                End If
                DirectCast(sender, Accordion).SelectedIndex = 0
            Case "Liste"
                If e.CommandName = "TornaIndietro" Then
                    Me.IDProvincia = Int32.Parse(e.CommandArgument)
                    Me.IDComune = Nothing
                    Me.IDTipoTariffario = Nothing
                Else

                    Me.IndiceGv = 0
                    Me.IDTipoTariffario = Int32.Parse(e.CommandArgument)
                    Dim Gv_Pratiche As GeGridView = DirectCast(sender, Accordion).FindControl("Gv_Pratiche")
                    If DtAperti IsNot Nothing AndAlso DtAperti.Rows.Count > 0 Then
                        Gv_Pratiche.DataSource = DtAperti.DefaultView
                        Gv_Pratiche.DataBind()
                    End If
                End If
            Case "Notifiche"
                If e.CommandName = "TornaIndietro" OrElse e.CommandArgument <> "-1" Then
                    Me.IDRegione = Int32.Parse(e.CommandArgument)
                    Me.IDProvincia = Nothing
                    Me.IDComune = Nothing
                    Me.IDTipoTariffario = Nothing
                    Me.CodiceAccordion = "Regioni"
                Else
                    Me.IndiceGv = 0
                    Me.IDTipoTariffario = Int32.Parse(e.CommandArgument)
                    Dim Gv_Pratiche As GeGridView = DirectCast(sender, Accordion).FindControl("Gv_Pratiche")
                    If DtAperti IsNot Nothing AndAlso DtAperti.Rows.Count > 0 Then
                        Gv_Pratiche.DataSource = DtAperti.DefaultView
                        Gv_Pratiche.DataBind()
                    End If
                End If
        End Select
        Me.Consap = e.CommandName = "consap"
        binda()
    End Sub

  

    Public Sub Accordion_ItemDataBound(sender As Object, e As AjaxControlToolkit.AccordionItemEventArgs)
        Select Case e.ItemType
            Case AjaxControlToolkit.AccordionItemType.Content

                Dim Accordion As Accordion = DirectCast(sender, Accordion)

                If (Me.CodiceAccordion = "Liste" OrElse Me.CodiceAccordion = "Notifiche") AndAlso Accordion.SelectedIndex = e.ItemIndex Then

                    Dim Gv_Pratiche As GeGridView = e.AccordionItem.FindControl("Gv_Pratiche")
                    Gv_Pratiche.Visible = True
                    If Not IsPostBack AndAlso Me.IndiceGv.HasValue Then Gv_Pratiche.PageIndex = Me.IndiceGv

                    Gv_Pratiche.DataSource = DtAperti
                    Gv_Pratiche.DataBind()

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
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        'Select Case sender.id
        '    Case "AUT_Regione"
        '        AUT_Provincia.ContextKey = AUT_Regione.ValoreDB
        '        'Me.IDRegione = IIf(IsNumeric(AUT_Regione.ValoreDB), CInt(AUT_Regione.ValoreDB), Nothing)
        '    Case "AUT_Provincia"
        '        AUT_Comune.ContextKey = AUT_Provincia.ValoreDB
        '        'Me.IDProvincia = IIf(IsNumeric(AUT_Provincia.ValoreDB), CInt(AUT_Provincia.ValoreDB), Nothing)
        '    Case "AUT_Comune"
        '        AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",PC|PS|PP|PM|VVFF|CFS|GF|CC"
        '        'Me.IDComune = IIf(IsNumeric(AUT_Comune.ValoreDB), CInt(AUT_Comune.ValoreDB), Nothing)
        'End Select
        BindaAccordion()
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
        If Me.IDRegione.HasValue Then _Hash.Add("IDRegione", Me.IDRegione)
        If Me.IDProvincia.HasValue Then _Hash.Add("IDProvincia", Me.IDProvincia)
        If Me.IDComune.HasValue Then _Hash.Add("IDComune", Me.IDComune)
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
 
    Private Sub Link_Regione_Click(sender As Object, e As EventArgs) Handles Link_Regione.Click
        Me.IDRegione = Nothing
        Me.IDProvincia = Nothing
        Me.IDComune = Nothing
        binda()
    End Sub

    Private Sub Link_Provincia_Click(sender As Object, e As EventArgs) Handles Link_Provincia.Click
        Me.IDProvincia = Nothing
        Me.IDComune = Nothing
        binda()
    End Sub

    Private Sub Link_Comune_Click(sender As Object, e As EventArgs) Handles Link_Comune.Click
        Me.IDComune = Nothing
        binda()
    End Sub

    Private Sub Accordion_Liste_Load(sender As Object, e As EventArgs) Handles Accordion_Liste.Load

    End Sub
End Class