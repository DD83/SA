Imports SAApplication
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Property
Imports SAApplication.DataUtility
Imports SAApplication.Eccezioni
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto

Partial Public Class DefinizioneRicerca
    Inherits PaginaBase

#Region "ViewState"
    Public Property Ricerca() As SAApplication.Oggetti.Ricerca
        Get
            Return ViewState("Ricerca")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Ricerca)
            ViewState("Ricerca") = Value
        End Set
    End Property

    Private Property ListaCampi() As List(Of Campo)
        Get
            If ViewState("ListaCampi") Is Nothing Then Return New List(Of Campo)
            Return Serializzazione.LeggiDatiTemporanei(ViewState("ListaCampi"))
        End Get
        Set(ByVal value As List(Of Campo))
            ViewState("ListaCampi") = Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            If Not String.IsNullOrEmpty(Request.Params("ID")) Then
                Dim dm As New DataManager
                Me.Ricerca = RicercaController.getOggettoPerDefinizione(Request.QueryString("ID"))
                dm.Dispose()
            Else
                Me.Ricerca = New SAApplication.Oggetti.Ricerca
            End If
            BindaRicerca()
            CaricaRicercheCampi()
            BindaRicercheCampi()
        End If
    End Sub

#Region "Binda"
    Private Sub BindaRicerca()
        With Me.Ricerca
            If .ID.HasValue Then
                If .DataCancellazione.HasValue Then lbl_DataCanc.Text = .DataCancellazione.Value
                txt_Codice.Text = .Codice
                txt_Controller.Text = .TipoRicercaControllerNome
                txt_Descrizione.Text = .Descrizione
                txt_Metodo.Text = .MetodoRicerca
                txt_Oggetto.Text = .OggettoRicercaNome
            End If
        End With
    End Sub

    Private Sub CaricaRicercheCampi()
        Dim dm As New DataManager
        Dim l As List(Of Campo) = RicercaController.ListaRicercheCampi(dm, CInt(Request.Params("ID")))
        dm.Dispose()
        Me.ListaCampi = l
    End Sub

    Public Sub BindaRicercheCampi()
        gv_RicercheCampi.DataSource = Me.ListaCampi
        gv_RicercheCampi.DataBind()
    End Sub
#End Region

#Region "GridView"
    Private Sub gv_RicercheCampi_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gv_RicercheCampi.RowCancelingEdit
        gv_RicercheCampi.EditIndex = -1
        BindaRicercheCampi()
    End Sub

    Private Sub gv_RicercheCampi_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_RicercheCampi.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim ddl_TipoCampo As DropDownList = e.Row.FindControl("ddl_TipoCampo")
                If ddl_TipoCampo IsNot Nothing Then
                    Dim dm As New DataManager
                    Dim dt As DataTable = dm.GetDataTable("SELECT IDTipoCampo, TipoCampo FROM TipiCampo")
                    StrumentiControllo.RiempiListe(ddl_TipoCampo.Items, dt, True)
                    Dim i As Campo = DirectCast(e.Row.DataItem, Campo)
                    If Not String.IsNullOrEmpty(i.TipoCampo) Then ddl_TipoCampo.SelectedValue = dm.ExScalarSql("SELECT IDTipoCampo FROM TipiCampo Where TipoCampo = '" & i.TipoCampo & "'")
                    dm.Dispose()
                End If
        End Select
    End Sub

    Private Sub gv_RicercheCampi_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_RicercheCampi.RowDeleting
        Dim HF_ID As GeHidden = DirectCast(gv_RicercheCampi.Rows.Item(e.RowIndex).FindControl("HF_ID"), GeHidden)
        Dim SQLStr As StringBuilder
        SQLStr = New StringBuilder
        SQLStr.Append(" DELETE FROM")
        SQLStr.Append(" RicercheCampi")
        SQLStr.Append(" WHERE 1=1")
        SQLStr.Append(" AND IDRicercaCampo = " & HF_ID.Value & "")
        Dim dm As DataManager
        dm = New DataManager
        dm.ExSql(SQLStr.ToString)
        dm.Dispose()
        CaricaRicercheCampi()
        BindaRicercheCampi()
    End Sub

    Private Sub gv_RicercheCampi_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gv_RicercheCampi.RowEditing
        gv_RicercheCampi.EditIndex = e.NewEditIndex
        BindaRicercheCampi()
    End Sub

    Private Sub gv_RicercheCampi_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gv_RicercheCampi.RowUpdating

        Dim txt_Campo As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_Campo")
        Dim ddl_TipoCampo As DropDownList = gv_RicercheCampi.Rows(e.RowIndex).FindControl("ddl_TipoCampo")
        Dim chk_DaRicercare As CheckBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("chk_DaRicercare")
        Dim chk_DaVisualizzare As CheckBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("chk_DaVisualizzare")
        Dim txt_TipoControllo As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_TipoControllo")
        Dim txt_DefaultValue As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_DefaultValue")
        Dim txt_Label As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_Label")
        Dim txt_Filler As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_Filler")
        Dim txt_Ordine As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_Ordine")
        Dim txt_Colonne As TextBox = gv_RicercheCampi.Rows(e.RowIndex).FindControl("txt_Colonne")

        Dim HF_ID As GeHidden = DirectCast(gv_RicercheCampi.Rows.Item(e.RowIndex).FindControl("HF_ID"), GeHidden)

        Dim SQLStr As New StringBuilder
        If Not String.IsNullOrEmpty(HF_ID.Value.ToString) Then
            SQLStr.Append(" UPDATE RicercheCampi")
            SQLStr.Append(" SET")
            SQLStr.Append(" Campo = '" & txt_Campo.Text & "'")
            If Not String.IsNullOrEmpty(ddl_TipoCampo.SelectedItem.ToString) Then SQLStr.Append(" ,TipoCampo = '" & ddl_TipoCampo.SelectedItem.ToString & "'")
            SQLStr.Append(" ,DaRicercare = " & chk_DaRicercare.Checked.tobit)
            SQLStr.Append(" ,DaVisualizzare = " & chk_DaVisualizzare.Checked.ToBit)
            If Not String.IsNullOrEmpty(txt_TipoControllo.Text) Then SQLStr.Append(" ,TipoControllo = '" & txt_TipoControllo.Text & "'")
            If Not String.IsNullOrEmpty(txt_DefaultValue.Text) Then SQLStr.Append(" ,DefaultValue = '" & txt_DefaultValue.Text & "'")
            If Not String.IsNullOrEmpty(txt_Label.Text) Then SQLStr.Append(" ,Label = '" & txt_Label.Text & "'")
            If Not String.IsNullOrEmpty(txt_Filler.Text) Then SQLStr.Append(" ,Filler = '" & txt_Filler.Text & "'")
            If Not String.IsNullOrEmpty(txt_Ordine.Text) Then SQLStr.Append(" ,Ordine = '" & txt_Ordine.Text & "'")
            If Not String.IsNullOrEmpty(txt_Colonne.Text) Then SQLStr.Append(" ,Colonne = '" & txt_Colonne.Text & "'")
            SQLStr.Append(" WHERE 1=1")
            SQLStr.Append(" AND IDRicercaCampo = " & HF_ID.Value & "")
        Else
            SQLStr.Append(" INSERT INTO RicercheCampi")
            SQLStr.Append(" (IDRicerca ")
            SQLStr.Append(" ,Campo")
            If Not String.IsNullOrEmpty(ddl_TipoCampo.SelectedItem.ToString) Then SQLStr.Append(" ,TipoCampo")
            SQLStr.Append(" ,DaRicercare")
            SQLStr.Append(" ,DaVisualizzare ")
            If Not String.IsNullOrEmpty(txt_TipoControllo.Text) Then SQLStr.Append(" ,TipoControllo ")
            If Not String.IsNullOrEmpty(txt_DefaultValue.Text) Then SQLStr.Append(" ,DefaultValue ")
            If Not String.IsNullOrEmpty(txt_Label.Text) Then SQLStr.Append(" ,Label ")
            If Not String.IsNullOrEmpty(txt_Filler.Text) Then SQLStr.Append(" ,Filler ")
            If Not String.IsNullOrEmpty(txt_Ordine.Text) Then SQLStr.Append(" ,Ordine ")
            If Not String.IsNullOrEmpty(txt_Colonne.Text) Then SQLStr.Append(" ,Colonne ")
            SQLStr.Append(" ) VALUES")
            SQLStr.Append(" (" & Me.Ricerca.ID)
            SQLStr.Append(" ,'" & txt_Campo.Text & "'")
            If Not String.IsNullOrEmpty(ddl_TipoCampo.SelectedItem.ToString) Then SQLStr.Append(" ,'" & ddl_TipoCampo.SelectedItem.ToString & "'")
            SQLStr.Append(" ," & chk_DaRicercare.Checked.ToBit)
            SQLStr.Append(" ," & chk_DaVisualizzare.Checked.ToBit)
            If Not String.IsNullOrEmpty(txt_TipoControllo.Text) Then SQLStr.Append(" ,'" & txt_TipoControllo.Text & "'")
            If Not String.IsNullOrEmpty(txt_DefaultValue.Text) Then SQLStr.Append(" ,'" & txt_DefaultValue.Text & "'")
            If Not String.IsNullOrEmpty(txt_Label.Text) Then SQLStr.Append(" ,'" & txt_Label.Text & "'")
            If Not String.IsNullOrEmpty(txt_Filler.Text) Then SQLStr.Append(" ,'" & txt_Filler.Text & "'")
            If Not String.IsNullOrEmpty(txt_Ordine.Text) Then SQLStr.Append(" ," & txt_Ordine.Text)
            If Not String.IsNullOrEmpty(txt_Colonne.Text) Then SQLStr.Append(" ," & txt_Colonne.Text)
            SQLStr.Append(")")
        End If

        Dim DM As New DataManager
        Try
            DM.ExSql(SQLStr.ToString)
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try

        CaricaRicercheCampi()
        gv_RicercheCampi.EditIndex = -1
        BindaRicercheCampi()


    End Sub
#End Region

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        'MyBase.Salva(_SalvaInBozza)
        Dim _Ricerca As SAApplication.Oggetti.Ricerca
        _Ricerca = Me.Ricerca
        'GestioneOgetti.ScriviProprieta(_Ricerca, "DataCancellazione", lbl_DataCanc.Text)
        GestioneOgetti.ScriviProprieta(_Ricerca, "Codice", txt_Codice.Text)
        GestioneOgetti.ScriviProprieta(_Ricerca, "TipoRicercaControllerNome", txt_Controller.Text)
        GestioneOgetti.ScriviProprieta(_Ricerca, "Descrizione", txt_Descrizione.Text)
        GestioneOgetti.ScriviProprieta(_Ricerca, "MetodoRicerca", txt_Metodo.Text)
        GestioneOgetti.ScriviProprieta(_Ricerca, "OggettoRicercaNome", txt_Oggetto.Text)
        Dim dm As New DataManager
        Try
            _Ricerca = RicercaController.Aggiorna(dm, _Ricerca)
            Me.Ricerca = _Ricerca
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub lb_Aggiungi_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lb_Aggiungi.Click
        Dim listaAppo As List(Of Campo) = Me.ListaCampi
        Dim NuovoCampo As New Campo
        listaAppo.Add(NuovoCampo)
        'Me.ListaCampi = listaAppo
        Dim GeneriEq As New GenericComparer(Of Campo)("ID", GenericComparer(Of Global.SAApplication.Oggetti.Supporto.Campo).TipiComparazioni.ComparazioneNumeri)
        listaAppo.Sort(GeneriEq)
        gv_RicercheCampi.EditIndex = 0 'Me.ListaCampi.Count - 1
        gv_RicercheCampi.DataSource = listaAppo
        gv_RicercheCampi.DataBind()
        'BindaRicercheCampi()
    End Sub

    'Private Function CaricaComponenti() As ListItemCollection
    '    'Dim risultato As New ListItemCollection
    '    'Dim asm As System.Reflection.Assembly
    '    ''asm = 'System.Reflection.Assembly.GetExecutingAssembly
    '    'asm = AppDomain.CurrentDomain.GetAssemblies().ToList()
    '    'Dim ns As New List(Of Type)
    '    ''ns.Add("Componenti")
    '    ''ns.Add("Controlli")

    '    ''Dim lista As New List(Of String)
    '    'For Each tipo As Type In asm.GetTypes()
    '    '    If tipo.FullName.StartsWith("GretaEasyWeb.Componenti.") Then
    '    '        If tipo.IsClass Then ns.Add(tipo)
    '    '    End If
    '    '    'If tipo.Namespace = "Componenti" Or tipo.Namespace = "Controlli" Then

    '    '    'End If
    '    'Next
    '    'asm = System.Reflection.Assembly.GetAssembly(Type.GetType("SAControl, Version=1.0.0.0"))
    '    'Assembly.GetAssembly(SAControl.Controlli.g)

    '    Dim tipo As Type = GetType(SAControl.IGeControllo)
    '    Dim tipi As List(Of System.Reflection.Assembly) = AppDomain.CurrentDomain.GetAssemblies().ToList()
    '    tipi.SelectMany(Function(t) t.GetTypes)

    '    For Each ass As System.Reflection.Assembly In tipi
    '        ass.
    '    Next
    '    .SelectMany(s >= s.GetTypes())
    '.Where(p => type.IsAssignableFrom(p)); 

    '    For Each tipo2 As Type In ns
    '        'lista.Add(NomeClasse)
    '        Dim l As New ListItem(tipo2.Name, tipo2.FullName)
    '        risultato.Add(l)
    '    Next

    '    Return risultato
    'End Function
End Class