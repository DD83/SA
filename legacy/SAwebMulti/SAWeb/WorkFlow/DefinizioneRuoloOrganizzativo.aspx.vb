Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller
Imports SAControl.Controlli
Imports SAControl
Imports SAApplication.Utility
Partial Public Class DefinizioneRuoloOrganizzativo
    Inherits PaginaBase
    Public Property RuoloOrganizzativo() As SAApplication.Oggetti.Supporto.RuoloOrganizzativo
        Get
            Return LeggiDatiTemporanei(ViewState("RuoloOrganizzativo"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.Supporto.RuoloOrganizzativo)
            ViewState("RuoloOrganizzativo") = SalvaDatiTemporanei(value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim _IDRuolo As Integer = Int32.Parse(Request.Params("id"))
            Me.RuoloOrganizzativo = RuoloOrganizzativoController.getOggetto(_IDRuolo)
            Dim DM As New SAApplication.DataManager
            Try
                ' Me.RuoloOrganizzativo = RuoloOrganizzativoController.CaricaRuoliUtenti(DM, Me.RuoloOrganizzativo)
                BindaRuoli()
                BindaUtenti()
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try

            pnl_DefStep.Titolo = "Definizione Ruolo Organizzativo " & Me.RuoloOrganizzativo.Nome
        End If
    End Sub
    Public Sub BindaRuoli()
        gv_Ruoli.DataSource = Me.RuoloOrganizzativo.Ruoli
        gv_Ruoli.DataBind()
    End Sub
    Public Sub BindaUtenti()
        gv_Utenti.DataSource = Me.RuoloOrganizzativo.Utenti
        gv_Utenti.DataBind()
    End Sub

   
    Private Sub gv_Utenti_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Utenti.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim _auto As GeDropDownList = e.Row.FindControl("ddl_Utenti")
            StrumentiControllo.RiempiListe(_auto.Items, UtenteController.ListaUtenti(Me.IdentitaCorrente.IdCommittente).ToArray, "Persona.ID", "Persona.Denominazione", True)
            If DirectCast(e.Row.DataItem, Utente).Persona.ID.HasValue Then _auto.SelectedValue = DirectCast(e.Row.DataItem, Utente).Persona.ID
        End If
    End Sub

    Private Sub gv_Ruoli_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Ruoli.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim _auto As GeDropDownList = e.Row.FindControl("ddl_Ruoli")
            StrumentiControllo.RiempiListe(_auto.Items, RuoloController.ListaRuoli(Me.IdentitaCorrente.IdCommittente).ToArray, "ID", "Nome", True)
            If DirectCast(e.Row.DataItem, Ruolo).ID.HasValue Then _auto.SelectedValue = e.Row.DataItem.ID
        End If
    End Sub
    Protected Sub ModificaDDl(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _RuoloOrg As RuoloOrganizzativo = Me.RuoloOrganizzativo
        Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
        Dim _Gv As GridView = StrumentiControllo.GetParent(_row, GetType(GridView))
        Dim _index As Integer = _row.DataItemIndex
        Select Case _Gv.ID.ToLower
            Case "gv_Ruoli".ToLower
                GestioneOgetti.ScriviProprieta(_RuoloOrg.Ruoli(_index), DirectCast(sender, IGeControllo).CampoDB, DirectCast(sender, IGeControllo).ValoreDB)
            Case "gv_Utenti".ToLower
                GestioneOgetti.ScriviProprieta(_RuoloOrg.Utenti(_index), DirectCast(sender, IGeControllo).CampoDB, DirectCast(sender, IGeControllo).ValoreDB)
        End Select
        Me.RuoloOrganizzativo = _RuoloOrg
    End Sub
    Private Sub cmd_AggiungiRuolo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggiungiRuolo.Click
        Dim _RuoloOrg As RuoloOrganizzativo = Me.RuoloOrganizzativo
        Dim c As New Ruolo
        _RuoloOrg.Ruoli.Add(c)

        Me.RuoloOrganizzativo = _RuoloOrg
        BindaRuoli()
    End Sub

    Private Sub cmd_AggiungiUtente_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggiungiUtente.Click
        Dim _RuoloOrg As RuoloOrganizzativo = Me.RuoloOrganizzativo
        Dim c As New Utente
        _RuoloOrg.Utenti.Add(c)
        Me.RuoloOrganizzativo = _RuoloOrg
        BindaUtenti()
    End Sub

    Private Sub gv_Ruoli_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_Ruoli.RowDeleting
        Dim _RuoloOrg As RuoloOrganizzativo = Me.RuoloOrganizzativo
        _RuoloOrg.Ruoli.RemoveAt(e.RowIndex)
        Me.RuoloOrganizzativo = _RuoloOrg
        BindaRuoli()
    End Sub

    Private Sub gv_Utenti_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_Utenti.RowDeleting
        Dim _RuoloOrg As RuoloOrganizzativo = Me.RuoloOrganizzativo
        _RuoloOrg.Utenti.RemoveAt(e.RowIndex)
        Me.RuoloOrganizzativo = _RuoloOrg
        BindaRuoli()
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim Dm As New SAApplication.DataManager
        Try
            Dm.BeginTrans()
            Dim _RuoloOrg As RuoloOrganizzativo = Me.RuoloOrganizzativo
            _RuoloOrg.SalvataggioCompleto = True
            RuoloOrganizzativoController.Aggiorna(Dm, _RuoloOrg)
            Dm.CommitTrans()
        Catch ex As Exception
            Dm.RollbackTrans()
        Finally
            Dm.Dispose()
        End Try

    End Sub

    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Me.Salva(True)
    End Sub
End Class