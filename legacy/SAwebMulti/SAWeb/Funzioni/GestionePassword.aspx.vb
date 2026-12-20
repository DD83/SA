Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Property
Imports SAApplication.Controller
Imports SAApplication.Controller.Comunicazioni
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.DataUtility
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports SAControl.Controlli

Partial Public Class GestionePassword
    Inherits PaginaBase

    Public Property Utente() As Utente
        Get
            Return ViewState("Utente")
        End Get
        Set(ByVal value As Utente)
            ViewState("Utente") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CaricaUtente(Me.IdentitaCorrente.ID)
            BindUtente()
        End If
    End Sub

    Private Sub CaricaUtente(ByVal _IdUtente As Integer)
        Me.Utente = UtenteController.getOggetto(Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
    End Sub

    Private Sub BindUtente()
        Dim Utente As Utente = Me.Utente
        lbl_Nome.Text = Utente.Persona.Nome
        lbl_Cognome.Text = Utente.Persona.Cognome
        lbl_Utente.Text = Utente.UserName
        rm_Utente.ValoreDB = Utente.Persona.Risorsa
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim _Utente As Utente = Me.Utente
        GestioneOgetti.ScriviProprieta(_Utente, "Persona.Risorsa", rm_Utente.ValoreDB)
        If Not String.IsNullOrEmpty(txt_OldPwd.Text) Then
            If String.IsNullOrEmpty(txt_NewPwd.Text) Or String.IsNullOrEmpty(txt_ConfNewPwd.Text) Then
                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                Me.PopUp.Messaggio = "Inserire e confermare la nuova password"
                Me.PopUp.Mostra()
                Return
            Else
                If txt_OldPwd.Text = _Utente.Password Then
                    If txt_NewPwd.Text = txt_ConfNewPwd.Text Then
                        GestioneOgetti.ScriviProprieta(_Utente, "Password", txt_NewPwd.Text)
                    Else
                        Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                        Me.PopUp.Messaggio = "La nuova password inserita è stata confermata in modo errato"
                        Me.PopUp.Mostra()
                        Return
                    End If
                Else
                    Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
                    Me.PopUp.Messaggio = "La vecchia password inserita è errata"
                    Me.PopUp.Mostra()
                    Return
                End If
            End If
        End If
        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            _Utente = UtenteController.Aggiorna(dm, _Utente)
            Me.Utente = _Utente
            dm.CommitTrans()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "Dati salvati correttamente"
            Me.PopUp.Mostra()
        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try
        BindUtente()
    End Sub
End Class