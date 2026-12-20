Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Pratiche.VerificaVerbale
Imports SAWeb.Componenti


Partial Public Class VerificaVerbali
    Inherits PaginaBase

    Public Property Verbali() As List(Of VerificaVerbale)
        Get
            Dim _Verbali As List(Of VerificaVerbale) = LeggiDatiTemporanei(ViewState("Verbali"))
            If _Verbali Is Nothing Then _Verbali = New List(Of VerificaVerbale)
            Return _Verbali

        End Get
        Set(ByVal Value As List(Of VerificaVerbale))
            ViewState("Verbali") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                Dim _Statoverifica As StatoVerbale = Request("CodStato")
                Me.Verbali = VerificaVerbaleController.GetVerbali(IdentitaCorrente.ID, _Statoverifica)


                If Me.Verbali.Count = 0 Then
                    ltr_messaggio1.Visible = True
                Else
                    Dim TotaleVerbaliDaVerificare As Integer = Me.Verbali.Count
                    'If _Statoverifica = StatoVerbale.Prima Then TotaleVerbaliDaVerificare = VerificaVerbaleController.GetTotaleVerbaliDaVerificare(_Statoverifica)
                    TotaleVerbaliDaVerificare = VerificaVerbaleController.GetTotaleVerbaliDaVerificare(_Statoverifica)

                    ltr_messaggio1.Visible = False
                    ltr_messaggio2Verbali.Text = Me.Verbali.Count
                    ltr_messaggio2TotaleVerbali.Text = TotaleVerbaliDaVerificare
                End If
                ltr_messaggio2Inizi.Visible = Not ltr_messaggio1.Visible
                ltr_messaggio2Verbali.Visible = ltr_messaggio2TotaleVerbali.Visible
                ltr_messaggio2centro.Visible = ltr_messaggio2Inizi.Visible
                ltr_messaggio2TotaleVerbali.Visible = ltr_messaggio2Inizi.Visible
                ltr_messaggio2Fine.Visible = ltr_messaggio2Inizi.Visible

                Select Case _Statoverifica
                    Case StatoVerbale.Prima
                        cmd_Verifica1.Visible = True
                    Case StatoVerbale.Seconda
                        cmd_Verifica1.Visible = False
                End Select
                cmd_Verifica2.Visible = Not cmd_Verifica1.Visible

                dg_Pratiche.DataSource = Me.Verbali
                dg_Pratiche.DataBind()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub


    Private Sub cmd_Genera_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Verifica1.Click, cmd_Verifica2.Click

        Dim _Verbali As List(Of VerificaVerbale) = Me.Verbali

        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            For Each _Verbale As VerificaVerbale In _Verbali
                If _Verbale.VerbaleSospeso.HasValue AndAlso _Verbale.VerbaleSospeso Then _Verbale.DataVerifica = Date.MinValue
                If Not _Verbale.DataVerifica.HasValue OrElse (_Verbale.VerbaleSospeso.HasValue AndAlso Not _Verbale.VerbaleSospeso) Then
                    _Verbale.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Verbale.IdUtenteCancellazione = IdentitaCorrente.ID
                End If
                _Verbale = VerificaVerbaleController.Aggiorna(DM, _Verbale)
            Next
            DM.CommitTrans()
            Me.PopUp.Redirect = "~/blank.aspx"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "I verbali selezionati sono stati correttamente verificati."
            Me.PopUp.Mostra()

            Me.Verbali = _Verbali

        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub

    Protected Sub AggiornaDataVerifica(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)
        Dim _DgItemIndex As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
        Dim _Verbali As List(Of VerificaVerbale) = Me.Verbali
        _Verbali(_DgItemIndex) = GestioneOgetti.ScriviProprieta(_Verbali(_DgItemIndex), "DataVerifica", Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
        Me.Verbali = _Verbali
    End Sub

    Protected Sub AggiornaDatiVerifica(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)
        Dim _DgItemIndex As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
        Dim _Verbali As List(Of VerificaVerbale) = Me.Verbali
        _Verbali(_DgItemIndex) = GestioneOgetti.ScriviProprieta(_Verbali(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
        Me.Verbali = _Verbali
    End Sub

    Private Sub dg_Pratiche_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Pratiche.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As VerificaVerbale = DirectCast(e.Row.DataItem, VerificaVerbale)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)
                Risorsa_Allegata.ValoreDB = el.Verbale

                If CBool(el.Straordinaria) Then
                    Dim ltr_controllo As Literal = CType(e.Row.FindControl("ltr_controllo"), Literal)
                    ltr_controllo.Text = "<img src='" & Utility.Varie.RootApplicazione & "/images/simboli/attenzione1_16x16.png' alt='' title='Pratica straordinaria'>"
                End If

                'If CBool(el.VerbaleSospeso) Then
                '    Dim ltr_VerbaleSospeso As Literal = CType(e.Row.FindControl("ltr_VerbaleSospeso"), Literal)
                '    ltr_VerbaleSospeso.Text = "<img src='" & Utility.Varie.RootApplicazione & "/images/simboli/edit.gif' alt='' title='Verbale sospeso'>"
                'End If

        End Select
    End Sub
End Class