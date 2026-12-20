Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication
Partial Public Class DefinizioneStep
    Inherits PaginaBase

    Public Property Passo() As SAApplication.Oggetti.EntitaWorkFlow.Passo
        Get
            Return LeggiDatiTemporanei(ViewState("Passo"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.EntitaWorkFlow.Passo)
            ViewState("Passo") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Dim _Control As IControlloPasso = Nothing
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim _IDPasso As Integer = Int32.Parse(Request.Params("id"))
            Me.Passo = PassoController.GetOggetto(Me.IdentitaCorrente.ID, _IDPasso)
            pnl_DefStep.Titolo = "Definizione Passo " & Me.Passo.Nome
        End If

        Select Case Me.Passo.IdTipoStep
            Case Passo.TipiPasso.Azione, Passo.TipiPasso.Conferma
                _Control = DirectCast(Me.LoadControl("../ComponentiTemplate/ComponentiStep/Azione_Conferma.ascx"), IControlloPasso)

            Case Passo.TipiPasso.Alternativa
                _Control = DirectCast(Me.LoadControl("../ComponentiTemplate/ComponentiStep/Alternativa.ascx"), IControlloPasso)
            Case Passo.TipiPasso.SottoProcesso
                _Control = DirectCast(Me.LoadControl("../ComponentiTemplate/ComponentiStep/SottoProcesso.ascx"), IControlloPasso)
        End Select
        pnl_DefStep.Controls.Add(_Control)
        _Control.Passo = Me.Passo
        _Control.IdentitaCorrente = Me.IdentitaCorrente
    End Sub


    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            _Control.Salva(DM)
            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
        Finally
            DM.Dispose()
        End Try

    End Sub
End Class