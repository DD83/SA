Imports SAApplication
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Property
Imports SAApplication.DataUtility
Imports SAApplication.Eccezioni
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Utility
Imports SAControl.Controlli

Partial Public Class GestioneFunzioni
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_Padre.Items, TipoGenericoController.GetFunzioniPadre.ToArray, "ID", "DescrizioneTipo", True)
            chk_cancellato.Checked = "false"
            CaricaFunzioni()
            BindaFunzioni()
        End If
    End Sub

#Region "CaricaIndici"
    Private Property ListaFunzioni() As List(Of SAApplication.Oggetti.Supporto.Funzione)
        Get
            If ViewState("ListaFunzioni") Is Nothing Then Return New List(Of SAApplication.Oggetti.Supporto.Funzione)
            Return Serializzazione.LeggiDatiTemporanei(ViewState("ListaFunzioni"))
        End Get
        Set(ByVal value As List(Of SAApplication.Oggetti.Supporto.Funzione))
            ViewState("ListaFunzioni") = Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property

    Private Sub CaricaFunzioni()
        Dim _funzioni As List(Of SAApplication.Oggetti.Supporto.Funzione) = SAApplication.Controller.Supporto.FunzioneController.getListaFunzioni(txt_CodFun.Text, txt_DescFun.Text, ddl_Padre.SelectedValue, chk_cancellato.Checked)
        Me.ListaFunzioni = _funzioni
    End Sub

    Public Sub BindaFunzioni()
        gv_Funzioni.DataSource = Me.ListaFunzioni
        gv_Funzioni.DataBind()
    End Sub
#End Region

#Region "Pagination"
    Private Sub gv_Funzioni_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Funzioni.PageIndexChanging
        gv_Funzioni.PageIndex = e.NewPageIndex
    End Sub

    Private Sub gv_Funzioni_PageIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gv_Funzioni.PageIndexChanged
        gv_Funzioni.EditIndex = -1
        BindaFunzioni()
    End Sub
#End Region

#Region "LinkButton"
    Private Sub txt_CodFun_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_CodFun.TextChanged
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub txt_DescFun_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_DescFun.TextChanged
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub ddl_Padre_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Padre.SelectedIndexChanged
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub chk_cancellato_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chk_cancellato.CheckedChanged
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub lb_Aggiungi_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lb_Aggiungi.Click
        Dim listaAppo As List(Of SAApplication.Oggetti.Supporto.Funzione) = Me.ListaFunzioni
        Dim _Funzione As New SAApplication.Oggetti.Supporto.Funzione
        listaAppo.Add(_Funzione)
        Dim GeneriEq As New GenericComparer(Of SAApplication.Oggetti.Supporto.Funzione)("ID", GenericComparer(Of Global.SAApplication.Oggetti.Supporto.Funzione).TipiComparazioni.ComparazioneNumeri)
        listaAppo.Sort(GeneriEq)
        gv_Funzioni.DataSource = listaAppo
        gv_Funzioni.DataBind()
    End Sub
#End Region

#Region "GridView"
    Private Sub gv_Funzioni_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Funzioni.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim ddl_FunzionePadre As DropDownList = e.Row.FindControl("ddl_FunzionePadre")
                If ddl_FunzionePadre IsNot Nothing Then
                    StrumentiControllo.RiempiListe(ddl_FunzionePadre.Items, TipoGenericoController.GetFunzioni.ToArray, "ID", "DescrizioneTipo", True)
                    Dim ii As SAApplication.Oggetti.Supporto.Funzione = DirectCast(e.Row.DataItem, SAApplication.Oggetti.Supporto.Funzione)
                    If ii.IdFunzionePadre.HasValue Then ddl_FunzionePadre.SelectedValue = ii.IdFunzionePadre
                End If
        End Select
    End Sub

    Private Sub gv_Funzioni_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gv_Funzioni.RowUpdating
        Dim txt_CodFunzione As TextBox = gv_Funzioni.Rows(e.RowIndex).FindControl("txt_CodFunzione")
        Dim txt_Funzione As TextBox = gv_Funzioni.Rows(e.RowIndex).FindControl("txt_Funzione")
        Dim ddl_FunzionePadre As DropDownList = gv_Funzioni.Rows(e.RowIndex).FindControl("ddl_FunzionePadre")
        Dim txt_DescrizioneEstesa As TextBox = gv_Funzioni.Rows(e.RowIndex).FindControl("txt_DescrizioneEstesa")
        Dim txt_Ordine As TextBox = gv_Funzioni.Rows(e.RowIndex).FindControl("txt_Ordine")
        Dim txt_LinkURL As TextBox = gv_Funzioni.Rows(e.RowIndex).FindControl("txt_LinkURL")
        Dim chk_Visibile As GeCheckBox = gv_Funzioni.Rows(e.RowIndex).FindControl("chk_Visibile")
        Dim txt_IDStatoFunzione As TextBox = gv_Funzioni.Rows(e.RowIndex).FindControl("txt_IDStatoFunzione")
        Dim _Funzione As SAApplication.Oggetti.Supporto.Funzione
        Dim HF_ID As GeHidden = DirectCast(gv_Funzioni.Rows.Item(e.RowIndex).FindControl("HF_ID"), GeHidden)
        If String.IsNullOrEmpty(HF_ID.Value) Then
            _Funzione = New SAApplication.Oggetti.Supporto.Funzione
        Else
            _Funzione = Me.ListaFunzioni(e.RowIndex)
        End If
        Dim SQLStr As StringBuilder
        SQLStr = New StringBuilder
        GestioneOgetti.ScriviProprieta(_Funzione, "Codice", txt_CodFunzione.Text)
        GestioneOgetti.ScriviProprieta(_Funzione, "IDfunzionePadre", ddl_FunzionePadre.SelectedValue)
        GestioneOgetti.ScriviProprieta(_Funzione, "Nome", txt_Funzione.Text)
        GestioneOgetti.ScriviProprieta(_Funzione, "Descrizione", txt_DescrizioneEstesa.Text)
        GestioneOgetti.ScriviProprieta(_Funzione, "Ordine", txt_Ordine.Text)
        GestioneOgetti.ScriviProprieta(_Funzione, "LinkUrl", txt_LinkURL.Text)
        GestioneOgetti.ScriviProprieta(_Funzione, "Visibile", chk_Visibile.Checked)
        GestioneOgetti.ScriviProprieta(_Funzione, "IDStato", txt_IDStatoFunzione.Text)
        If chk_cancellato.Checked = "true" Then _Funzione.DataCancellazione = Date.MinValue
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            SAApplication.Controller.Supporto.FunzioneController.Aggiorna(DM, _Funzione)
            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", 1, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub gv_Funzioni_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_Funzioni.RowDeleting
        If chk_cancellato.Checked = "false" Then
            Dim HF_ID As GeHidden = DirectCast(gv_Funzioni.Rows.Item(e.RowIndex).FindControl("HF_ID"), GeHidden)
            Dim _funzione As SAApplication.Oggetti.Supporto.Funzione = SAApplication.Controller.Supporto.FunzioneController.getOggetto(CInt(HF_ID.Value))
            Dim _funzioni As New List(Of SAApplication.Oggetti.Supporto.Funzione)
            _funzioni.Add(_funzione)
            Dim dm As New DataManager
            Try
                SAApplication.Controller.Supporto.FunzioneController.CancellaFunzioni(_funzioni, dm)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            CaricaFunzioni()
            BindaFunzioni()
        End If
    End Sub
#End Region
End Class