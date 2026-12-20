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

Partial Public Class GestioneUtenti
    Inherits PaginaBase

    Public Property Utente() As Utente
        Get
            Return ViewState("Utente")
        End Get
        Set(ByVal Value As Utente)
            ViewState("Utente") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim dm As New DataManager
            Try
                StrumentiControllo.RiempiListe(lst_Ruoli.Items, RuoloController.ListaRuoli(Me.IdentitaCorrente.IdCommittente).ToArray(), "ID", "Nome", False)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try

            If Not String.IsNullOrEmpty(Request.Params("ID")) Then
                Me.Utente = UtenteController.getOggetto(CInt(Request.Params("ID")), Me.IdentitaCorrente.IdCommittente)
            Else
                Me.Utente = New Utente
            End If
            BindaUtente()
        End If
    End Sub

    Private Sub BindaUtente()
        With Me.Utente
            If .ID.HasValue Then
                prs_utente.ValoreDB = .Persona
                txt_UserId.Text = .UserName
                txt_pwd.Text = .Password
                ddl_Stato.SelectedIndex = .Stato
                If .Interno.HasValue Then chk_Interno.Checked = .Interno
                If .DataCreazione.HasValue Then txt_InizioAtt.Text = .DataCreazione
                If .DataCancellazione.HasValue Then txt_FineAtt.Text = .DataCancellazione
                Dim i As Integer
                For i = 0 To lst_Ruoli.Items.Count - 1
                    'Item = Argomento non specificato per il parametro 'index' di 'Public ReadOnly Property Item(index As Integer) As System.Web.UI.WebControls.ListItem'.
                    Dim index As Integer = .Ruoli.FindIndex(Function(R) R.ID = CInt(lst_Ruoli.Items(i).Value))
                    If index > -1 Then lst_Ruoli.Items(i).Selected = True
                Next i
            End If
        End With
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        'MyBase.Salva(_SalvaInBozza)
        Dim _Utente As Utente
        _Utente = Me.Utente
        GestioneOgetti.ScriviProprieta(_Utente, "Persona", prs_utente.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Utente, "UserName", txt_UserId.Text)
        GestioneOgetti.ScriviProprieta(_Utente, "DataCreazione", txt_InizioAtt.Text)
        GestioneOgetti.ScriviProprieta(_Utente, "DataCancellazione", txt_FineAtt.Text)
        If Not String.IsNullOrEmpty(txt_pwd.Text) AndAlso txt_pwd.Text = txt_ConfPwd.Text Then GestioneOgetti.ScriviProprieta(_Utente, "Password", txt_pwd.Text)
        GestioneOgetti.ScriviProprieta(_Utente, "Interno", chk_Interno.Checked)
        For i As Integer = 0 To lst_Ruoli.Items.Count - 1
            Dim iLambda As Integer = i
            Dim index As Integer = _Utente.Ruoli.FindIndex(Function(R) R.ID = CInt(lst_Ruoli.Items(iLambda).Value))
            If lst_Ruoli.Items(i).Selected And index = -1 Then
                Dim _Ruolo As New Ruolo
                _Ruolo.ID = CInt(lst_Ruoli.Items(i).Value)
                _Utente.Ruoli.Add(_Ruolo)
            ElseIf Not lst_Ruoli.Items(i).Selected And index > -1 Then
                _Utente.Ruoli.RemoveAt(index)
            End If
        Next
        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            _Utente = UtenteController.Aggiorna(dm, _Utente)
            Me.Utente = _Utente
            dm.CommitTrans()
        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try
    End Sub
End Class