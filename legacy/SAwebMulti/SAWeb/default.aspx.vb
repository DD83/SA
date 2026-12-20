
Partial Public Class ClasseDefault
    Inherits PaginaBase

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lbl_utente.Text = Me.IdentitaCorrente.Persona.Denominazione
    End Sub
End Class