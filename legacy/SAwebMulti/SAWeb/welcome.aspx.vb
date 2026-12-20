
Public Class welcome
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lbl_utente.Text = Me.IdentitaCorrente.Persona.Denominazione
    End Sub

    Private Sub chk_NonMostrare_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chk_NonMostrare.CheckedChanged
        Dim dm As New SAApplication.DataManager
        Try
            dm.ExSql("update logins set benvenuto=" & SAApplication.Estensioni.ToBit(Not chk_NonMostrare.Checked) & " where idutente=" & IdentitaCorrente.ID)
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub
End Class