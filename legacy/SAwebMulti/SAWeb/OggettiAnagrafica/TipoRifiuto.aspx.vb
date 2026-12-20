
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication
Imports SAApplication.Eccezioni
Imports controller = SAApplication.Controller.Supporto.Anagrafica

Public Class TipoRifiuto
    Inherits PaginaBase

    Dim IDTipoRifiuto As Integer
    Dim TR As SAApplication.Oggetti.Supporto.Anagrafica.TipoRifiuto

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        IDTipoRifiuto = Request("ID")
        If IDTipoRifiuto = 0 Then
            TR = New SAApplication.Oggetti.Supporto.Anagrafica.TipoRifiuto
        Else
            TR = controller.TipoRifiutoController.GetOggetto(IDTipoRifiuto)
        End If
        If Not IsPostBack Then
            If TR.ID.HasValue Then
                'sz_generale.Descrizione = TR.TipoRifiuto.Nome
                txt_Codice.Text = TR.Codice
                txt_Descrizione.Text = TR.Descrizione
                chk_Pericoloso.Checked = TR.Pericoloso
                If TR.Ordine.HasValue Then txt_Ordine.Text = TR.Ordine.Value
                If TR.VisibileDaCLO.HasValue Then chk_VisibileCLO.Checked = TR.VisibileDaCLO.Value
            End If
            If Me.Sicurezza.Modifica Then cmd_Salva.Visible = True
        End If
    End Sub

    Private Sub cmd_Salva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Salva.Click
        TR.Codice = txt_Codice.Text
        TR.Descrizione = txt_Descrizione.Text
        TR.Pericoloso = chk_Pericoloso.Checked
        If Not String.IsNullOrEmpty(txt_Ordine.Text) Then TR.Ordine = txt_Ordine.Text
        TR.VisibileDaCLO = chk_VisibileCLO.Checked
        Dim dm As New DataManager
        Try
            controller.TipoRifiutoController.Aggiorna(dm, TR)

            Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=TipRifiuti"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "Il tipo rifiuto con codice <b>" + TR.Codice + "</b><br /> è stato salvato correttamente."
            Me.PopUp.Mostra()

        Catch ex As Exception
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", TR.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            dm.Dispose()
        End Try
    End Sub
    
End Class