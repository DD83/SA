Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Eccezioni

Partial Public Class Dotazioni
    Inherits PaginaBase
    Dim IDDotazione As Integer

    Public Property Dotazione() As Dotazione
        Get
            Return ViewState("Dotazione")
        End Get
        Set(ByVal Value As Dotazione)
            ViewState("Dotazione") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            If Request.Params("ID") IsNot Nothing AndAlso IsNumeric(Request.Params("ID")) Then
                IDDotazione = Request("ID")
                Dotazione = DotazioneController.GetOggetto(IDDotazione)
            Else
                Dotazione = New Dotazione
            End If

            With Dotazione
                If Not String.IsNullOrEmpty(.Codice) Then txt_Codice.Text = .Codice
                If Not String.IsNullOrEmpty(.Dotazione) Then txt_dotazione.Text = .Dotazione
            End With
            If Me.Sicurezza.Modifica Then cmd_Salva.Visible = True
        End If

    End Sub
    Protected Sub ModificaDotazione(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)

        Dim _Dotazione As Dotazione = Dotazione
        GestioneOgetti.ScriviProprieta(_Dotazione, _control.CampoDB, _control.ValoreDB)
        Dotazione = _Dotazione

    End Sub

    Protected Sub SalvaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Salva(False)
    End Sub
    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Dotazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Dotazione.IDUtente = Me.IdentitaCorrente.ID
            Dotazione = DotazioneController.Aggiorna(DM, Dotazione)
            DM.CommitTrans()
            Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Dotazione"
            Me.PopUp.Messaggio = "Dotazione <b>" + Dotazione.Dotazione + "</b> correttamente salvata."
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Dotazione.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub
    
End Class