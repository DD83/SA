Imports SAControl.Componenti


Partial Public Class Disclaimer
    Inherits PaginaBase

    Private Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init
        Dim s As HtmlTableCell = DirectCast(Me.Master.FindControl("td_Sinistra"), HtmlTableCell)
        Dim c As HtmlTableCell = DirectCast(Me.Master.FindControl("td_Centrale"), HtmlTableCell)
        s.Style.Add("display", "none")
        c.Style.Add("width", "100%")
        c.Style.Add("text-align", "center")
    End Sub

    Private Sub chk_Accetto_CheckedChanged(sender As Object, e As EventArgs) Handles chk_Accetto.CheckedChanged
        chk_Accetto.Visible = False
        cmd_Prosegui.SolaLettura = False
        cmd_Prosegui.Text = "Prosegui nella navigazione..."
        cmd_Prosegui.ImageUrl = "~/images/Soft/Unlock.png"
    End Sub

    Private Sub cmd_Prosegui_Click(sender As Object, e As EventArgs) Handles cmd_Prosegui.Click
        Dim f As SAApplication.Oggetti.Supporto.Funzione = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SoftListProf")
        SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
        Response.Redirect("~/SitoEsterno/Soft/ListeProforme.aspx?CodFun=SoftListProf")
    End Sub
End Class