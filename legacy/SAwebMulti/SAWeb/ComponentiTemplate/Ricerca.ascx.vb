Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports System.Reflection
Imports SAControl
Imports SAControl.Controlli
Imports SAControl.Componenti
Imports System.Data.Linq.SqlClient
Imports SAApplication.DataUtility.Serializzazione
Imports System.Xml.Serialization
Imports System.IO
Partial Public Class Ricerca
    Inherits System.Web.UI.UserControl

    Private _LinkModifica As String
    Private _Ricerca As SAApplication.Oggetti.Ricerca
    'Private TipoCampo As TipiCampo
    Private _IDRicercaEsportata As Integer?
    Private _LinkModificaParametro As String
    Public Delegate Sub OggettoSelezionatoHandler(ByVal sender As Object, ByVal ID As Object)
    Public Event OggettoSelezionato As OggettoSelezionatoHandler
    Public Event EffettuataRicerca As EventHandler
    Public Property ListaRicercata() As IList
        Get
            Return LeggiDatiTemporanei(ViewState("ListaRicercata"))
        End Get
        Set(ByVal Value As IList)
            ViewState("ListaRicercata") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property MemorizzaDati() As Boolean?
        Get
            Return ViewState("MemorizzaDati")
        End Get
        Set(ByVal Value As Boolean?)
            ViewState("MemorizzaDati") = Value
        End Set
    End Property
    Public Property IDUtente() As Integer?
        Get
            Return ViewState("IDUtente")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDUtente") = Value
        End Set
    End Property
    Public Property IDCommittente() As Integer?
        Get
            Return ViewState("IDCommittente")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDCommittente") = Value
        End Set
    End Property
    Public Property TopRighe() As Integer?
        Get
            Return ViewState("TopRighe")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("TopRighe") = Value
        End Set
    End Property
    Public Property RighePerPagina() As Integer?
        Get
            Return ViewState("RighePerPagina")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("RighePerPagina") = Value
        End Set
    End Property
    Public Property Parametro1() As Object
        Get
            Return ViewState("Parametro1")
        End Get
        Set(ByVal Value As Object)
            ViewState("Parametro1") = Value
        End Set
    End Property
    Public Property Parametro2() As Object
        Get
            Return ViewState("Parametro2")
        End Get
        Set(ByVal Value As Object)
            ViewState("Parametro2") = Value
        End Set
    End Property
    Public Property LinkModificaParametro() As String
        Get
            Return _LinkModificaParametro
        End Get
        Set(ByVal Value As String)
            _LinkModificaParametro = Value
        End Set
    End Property
    Public Property IDRicercaEsportata() As Integer?
        Get
            Return _IDRicercaEsportata
        End Get
        Set(ByVal Value As Integer?)
            _IDRicercaEsportata = Value
        End Set
    End Property
    Public Property LinkModifica() As String
        Get
            Return _LinkModifica
        End Get
        Set(ByVal Value As String)
            _LinkModifica = Value
        End Set
    End Property
    Public Property LinkModificaImageUrl() As String
        Get
            If ViewState("LinkModificaImageUrl") IsNot Nothing Then
                Return ViewState("LinkModificaImageUrl")
            Else
                Return "~/images/simboli/view_16x16.png"
            End If
        End Get
        Set(ByVal Value As String)
            ViewState("LinkModificaImageUrl") = Value
        End Set
    End Property
    Public Property Target() As String
        Get
            Return ViewState("Target")
        End Get
        Set(ByVal Value As String)
            ViewState("Target") = Value
        End Set
    End Property
    Public Property Ricerca() As SAApplication.Oggetti.Ricerca
        Get
            Return _Ricerca
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Ricerca)
            _Ricerca = Value
        End Set
    End Property
    Public ReadOnly Property IdentitaCorrente() As Utente
        Get
            Return CType(Me.Page, PaginaBase).IdentitaCorrente
        End Get
    End Property
    Private Property RigaSelezionata() As Integer
        Get
            Return ViewState("RigaSelezionata")
        End Get
        Set(ByVal value As Integer)
            ViewState("RigaSelezionata") = value
        End Set
    End Property
    Public Property WhereAggiuntive() As Hashtable
        Get
            Return ViewState("WhereAggiuntive")
        End Get
        Set(ByVal Value As Hashtable)
            ViewState("WhereAggiuntive") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CaricaRicerca()
        If Me.ListaRicercata IsNot Nothing Then
            BindaGridView()
        End If
    End Sub

    Public Sub CaricaRicerca()
        Dim DM As New SAApplication.DataManager
        Try
            If Me.Ricerca IsNot Nothing Then
                Dim _ListCampiRicerca As List(Of Campo) = RicercaController.GetCampiRicerca(DM, Me.Ricerca, "R")
                Dim _ListCampiVisualizzati As List(Of Campo) = RicercaController.GetCampiRicerca(DM, Me.Ricerca, "V")
                '  If Me.Ricerca Is Nothing Then
                GV_Ricerca.Columns.Clear()
                GV_Ricerca.DataSource = Nothing
                GV_Ricerca.DataBind()
                ' End If

                If _ListCampiRicerca.Count < 1 Then
                    SezioneRicerca.Visible = False
                Else
                    CreaSezioneRicerca(_ListCampiRicerca)
                    CreaGridView(_ListCampiVisualizzati)
                End If
            End If
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try
    End Sub

    Public Sub EseguiRicerca()
        GV_Ricerca.SelectedIndex = -1
        Me.RigaSelezionata = -1
        Dim Dm As New SAApplication.DataManager
        Try
            Dim _Params As Hashtable = StrumentiControllo.RaccogliParametriWhere(PH_ParametriRicerca, New Hashtable)
            If Not GestioneOgetti.NothingOrMinValue(Parametro1) Then _Params.Add("Parametro1", Parametro1)
            If Not GestioneOgetti.NothingOrMinValue(Parametro2) Then _Params.Add("Parametro2", Parametro2)
            If Me.WhereAggiuntive IsNot Nothing Then
                For Each Key As Object In Me.WhereAggiuntive.Keys
                    _Params.Add(Key, Me.WhereAggiuntive(Key))
                Next
            End If
            If Me.MemorizzaDati.HasValue AndAlso Me.MemorizzaDati Then MemorizzaCoockiesRicerca(_Params)
            Dim MethodRicerca As MethodInfo = Me.Ricerca.TipoRicercaController.GetMethod(Me.Ricerca.MetodoRicerca, New Type() {GetType(SAApplication.DataManager), GetType(Integer), GetType(Integer), GetType(Hashtable), GetType(Integer?)})
            Me.ListaRicercata = MethodRicerca.Invoke(Nothing, New Object() {Dm, If(Me.IDCommittente.HasValue, Me.IDCommittente, Me.IdentitaCorrente.IdCommittente), If(Me.IDUtente.HasValue, Me.IDUtente, Me.IdentitaCorrente.ID), _Params, Me.TopRighe})
            BindaGridView()
            RaiseEvent EffettuataRicerca(Nothing, Nothing)
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try

    End Sub

    Private Sub BindaGridView()

        GV_Ricerca.DataSource = Me.ListaRicercata
        GV_Ricerca.DataBind()

        If Me.TopRighe.HasValue Then
            If Me.ListaRicercata.Count = Me.TopRighe.Value Then
                ltr_TopRighe.Text = "Visualizzate le prime " & Me.TopRighe & " righe"
            End If
        End If

    End Sub
    Private Sub CreaGridView(ByVal _ListCampiVisualizzati As List(Of Campo))
        If Me.RighePerPagina.HasValue Then GV_Ricerca.PageSize = Me.RighePerPagina
        ' If Not String.IsNullOrEmpty(Me.LinkModificaImageUrl) Then GV_Ricerca.PageSize = Me.RighePerPagina

        Dim _TemplateField As TemplateField
        Dim _DynamicItemTemplate As DynamicItemTemplate

        If _ListCampiVisualizzati.Count > 0 Then
            While GV_Ricerca.Columns.Count > 0
                GV_Ricerca.Columns.RemoveAt(0)
            End While
            _TemplateField = New TemplateField
            If Not String.IsNullOrEmpty(Target) Then
                _DynamicItemTemplate = New DynamicItemTemplate(DataControlRowType.DataRow, "", GetType(GeHyperLink), "ID", Me.LinkModifica & _
                                                               If(Me.LinkModifica.Contains("?"c), "&", "?") & _
                                                               Me.LinkModificaParametro & "={0}", LinkModificaImageUrl, Target)
            Else
                _DynamicItemTemplate = New DynamicItemTemplate(DataControlRowType.DataRow, "", GetType(GeLinkButton), "ID", LinkModificaImageUrl)
                AddHandler _DynamicItemTemplate.Selezione, New DynamicItemTemplate.SelezioneHandler(AddressOf Naviga)
            End If

            '_TmpF.HeaderText = ""
            _TemplateField.ItemTemplate = _DynamicItemTemplate

            GV_Ricerca.Columns.Add(_TemplateField)

            For Each _Campo As Campo In _ListCampiVisualizzati
                _TemplateField = New TemplateField
                _TemplateField.HeaderText = _Campo.Label
                Select Case _Campo.Controllo
                    Case "SAControl.Controlli.GeCheckBox", "SAControl.Controlli.GeSiNoForse"
                        _DynamicItemTemplate = New DynamicItemTemplate(DataControlRowType.DataRow, _Campo.Nome.Replace(".", "_") & "_" & System.Guid.NewGuid.ToString, GetType(GeCheckBox), _Campo.Nome)
                        'Case "GreataEasyWeb.ComponentiDocumenti.EstrattoConto"
                        '    _DynamicItemTemplate = New DynamicItemTemplate(DataControlRowType.DataRow, _Campo.Nome.Replace(".", "_") & "_" & System.Guid.NewGuid.ToString, GetType(ComponentiDocumenti.EstrattoConto), _Campo.Nome)
                    Case Else
                        _DynamicItemTemplate = New DynamicItemTemplate(DataControlRowType.DataRow, _Campo.Nome.Replace(".", "_") & "_" & System.Guid.NewGuid.ToString, GetType(GeLabel), _Campo.Nome)
                        'If _Campo.Tipo <> "Nessuno" Then bf.DataFormatString = _Campo.Tipo
                End Select
                _TemplateField.ItemTemplate = _DynamicItemTemplate
                GV_Ricerca.Columns.Add(_TemplateField)
            Next

        End If
    End Sub

    Private Sub Naviga(ByVal sender As Object, ByVal e As Object)
        Dim Row As GridViewRow = CType(StrumentiControllo.GetParent(sender, GetType(GridViewRow)), GridViewRow)
        Me.RigaSelezionata = Row.DataItemIndex
        GV_Ricerca.SelectedIndex = Row.RowIndex
        RaiseEvent OggettoSelezionato(sender, e)

        If Not String.IsNullOrEmpty(Me.LinkModifica) Then
            Dim s As String = String.Format(Me.LinkModifica & If(Me.LinkModifica.Contains("?"c), "&", "?") & Me.LinkModificaParametro & "={0}", e)
            Response.Redirect(s)
        End If
    End Sub

    Private Sub CreaSezioneRicerca(ByVal _ListCampiRicerca As List(Of Campo))
        PH_ParametriRicerca.Controls.Clear()
        Dim t As New Table
        Dim tr As New TableRow
        'Dim tdLabel As TableCell = Nothing
        'Dim tdCampo As TableCell = Nothing
        Dim _Params As Hashtable = Nothing
        Dim _Control As Control
        Dim NomeCampoInForm As String
        Dim typeControl As Type
        Dim ctor As ConstructorInfo
        Dim index As Integer = 0
        If Not IsPostBack Then _Params = RestituisciCoockiesRicerca()
        For Each _Campo As Campo In _ListCampiRicerca
            Dim collspan As Integer = 1
            NomeCampoInForm = _Campo.Nome.Replace(".", "_")

            typeControl = Type.GetType(_Campo.Controllo & ",SAControl, Version=1.0.0.0")
            ctor = typeControl.GetConstructor(Type.EmptyTypes)
            _Control = ctor.Invoke(New Object() {})
            _Control.ID = "DY_" & NomeCampoInForm
            If _Campo.Controllo.Contains("GeListBox") Then DirectCast(_Control, GeListBox).SelectionMode = ListSelectionMode.Multiple
            Dim IGeControllo As IGeControllo = DirectCast(_Control, IGeControllo)
            With IGeControllo
                .CampoDB = _Campo.Nome
                .ValoreDB = _Campo.DefaultValue
            End With
            If TypeOf (IGeControllo) Is GeTextBox AndAlso _Campo.TipoCampo <> "" Then
                Dim txt As GeTextBox = DirectCast(IGeControllo, GeTextBox)
                txt.TipoCampo = CType([Enum].Parse(GetType(Enumeratori.TipiCampi), _Campo.TipoCampo), Enumeratori.TipiCampi)
            End If
            If Not String.IsNullOrEmpty(_Campo.Filler) Then
                Dim _MethodInfo As MethodInfo = Me.Ricerca.TipoRicercaController.GetMethod(_Campo.Filler, New Type() {GetType(Integer), GetType(Integer), GetType(Hashtable)})
                Dim valori As DataTable = _MethodInfo.Invoke(Me.Ricerca.TipoRicercaController, New Object() {If(Not GestioneOgetti.NothingOrMinValue(Parametro1), Int32.Parse(Me.Parametro1), Me.IdentitaCorrente.IdCommittente), If(Not GestioneOgetti.NothingOrMinValue(Parametro2), (-1 * Int32.Parse(Me.Parametro2)), Me.IdentitaCorrente.ID), Me.WhereAggiuntive})
                StrumentiControllo.RiempiListe(DirectCast(_Control, ListControl).Items, valori, If(_Campo.Controllo.Contains("GeListBox"), False, True), True)
                If TypeOf _Control Is ListBox Then DirectCast(IGeControllo, ListBox).Rows = valori.Rows.Count
            End If

            If _Params IsNot Nothing AndAlso _Params.ContainsKey(_Campo.Nome) Then
                IGeControllo.ValoreDB = _Params(_Campo.Nome)
            End If

            If (tr.Cells.Count > 0 AndAlso _Campo.Colonne > 1) Then

                tr.Cells(tr.Cells.Count - 1).ColumnSpan = 3
                index = 2
            End If
            If index > 1 Then
                index = 0
                t.Rows.Add(tr)
                tr = New TableRow
            End If

            If _Campo.Label Is Nothing Then
                collspan += 1
            Else
                Dim _TDLabel As New TableCell
                _TDLabel.Style.Add("padding", "1px 2px")
                _TDLabel.VerticalAlign = VerticalAlign.Top
                _TDLabel.Text = _Campo.Label
                tr.Cells.Add(_TDLabel)
            End If

            Dim _TD As New TableCell
            _TD.Style.Add("padding", "1px 2px")
            _TD.VerticalAlign = VerticalAlign.Top
            _TD.Controls.Add(_Control)

            tr.Cells.Add(_TD)
            If _Campo.Colonne > 1 Then collspan += 2

            If collspan > 1 Then _TD.ColumnSpan = collspan

            index += _Campo.Colonne
        Next
        If tr.Cells.Count > 0 Then t.Rows.Add(tr)
        PH_ParametriRicerca.Controls.Add(t)

    End Sub



    Private Sub GV_Ricerca_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV_Ricerca.PageIndexChanging

        GV_Ricerca.PageIndex = e.NewPageIndex
        If Me.RigaSelezionata > 0 Then
            Dim risultato As Integer = RigaSelezionata - (GV_Ricerca.PageIndex * GV_Ricerca.PageSize)
            If Not risultato < 0 Then
                GV_Ricerca.SelectedIndex = risultato
            Else
                GV_Ricerca.SelectedIndex = -1
            End If
        End If

        BindaGridView()


    End Sub

    Private Sub GV_Ricerca_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GV_Ricerca.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim c As New SAControl.QueryString(LinkModifica)
                c("Id") = e.Row.DataItem.ID
                'If c.All <> "" Then Response.Redirect(c.All)
                '    DirectCast(e.Row.FindControl("LinkModifica"), HyperLink).NavigateUrl = c.All
                Try
                    Dim _IOggetto As IOggetto = DirectCast(e.Row.DataItem, IOggetto)
                    If _IOggetto.DataCancellazione.HasValue Then
                        e.Row.Font.Strikeout = True
                        e.Row.ToolTip = "Data cancellazione: " & _IOggetto.DataCancellazione
                    End If
                Catch ex As Exception

                End Try
        End Select
    End Sub

    Private Sub Bt_Ricerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Bt_Ricerca.Click, btn_fake.Click
        GV_Ricerca.PageIndex = 0
        EseguiRicerca()
    End Sub


    Private Sub MemorizzaCoockiesRicerca(ByVal _Hash As Hashtable)
        Dim _coockie As HttpCookie
        If Request.Cookies("Ricerca") IsNot Nothing AndAlso Request.Cookies("Ricerca")("IDRicerca") = Me.Ricerca.ID.ToString Then
            _coockie = Request.Cookies("Ricerca")
        Else
            _coockie = New HttpCookie("Ricerca")
        End If
        _coockie("IDRicerca") = Me.Ricerca.ID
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
        If Request.Cookies("Ricerca") IsNot Nothing AndAlso Request.Cookies("Ricerca")("IDRicerca") = Me.Ricerca.ID.ToString Then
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

    Public Sub Esporta()
        Context.Response.Clear()
        Context.Response.ClearContent()
        Context.Response.ClearHeaders()
        Context.Response.ContentType = "application/vnd.ms-excel"
        Context.Response.Charset = System.Text.UTF8Encoding.UTF8.WebName
        Context.Response.ContentEncoding = System.Text.UTF8Encoding.UTF8
        Context.Response.AddHeader("Content-Disposition", "attachment; filename=CC.xls")
        Dim Dm As New SAApplication.DataManager
        Dim obj As Object
        Try
            Dim _Params As Hashtable = StrumentiControllo.RaccogliParametriWhere(PH_ParametriRicerca, New Hashtable)
            If Not GestioneOgetti.NothingOrMinValue(Parametro1) Then _Params.Add("Parametro1", Parametro1)
            If Not GestioneOgetti.NothingOrMinValue(Parametro2) Then _Params.Add("Parametro2", Parametro2)
            If Me.WhereAggiuntive IsNot Nothing Then
                For Each Key As Object In Me.WhereAggiuntive.Keys
                    _Params.Add(Key, Me.WhereAggiuntive(Key))
                Next
            End If
            If Me.MemorizzaDati.HasValue AndAlso Me.MemorizzaDati Then MemorizzaCoockiesRicerca(_Params)
            Dim MethodRicerca As MethodInfo = Me.Ricerca.TipoRicercaController.GetMethod(Me.Ricerca.MetodoRicerca, New Type() {GetType(SAApplication.DataManager), GetType(Integer), GetType(Integer), GetType(Hashtable), GetType(Integer?)})
            obj = MethodRicerca.Invoke(Nothing, New Object() {Dm, If(Me.IDCommittente.HasValue, Me.IDCommittente, Me.IdentitaCorrente.IdCommittente), If(Me.IDUtente.HasValue, Me.IDUtente, Me.IdentitaCorrente.ID), _Params, Nothing})
            RaiseEvent EffettuataRicerca(Nothing, Nothing)

            RicercaController.EsportaRicercaInExcel(obj, RicercaController.GetCampiRicerca(Dm, Me.Ricerca, "E"), Context.Response.OutputStream)
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try

        Context.Response.End()
    End Sub


End Class