Imports SAApplication
Public Class TestSitoEsterno2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ltr_Token.Text = Utility.Varie.GetStringaCasuale(False)
        ltr_username.Text = Utility.Varie.GetStringaCasuale(False)
        ltr_Data.Text = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMddHHmm")
        ltr_hash.Text = Utility.Hashing.CalcolaHash( _
                                ltr_username.Text & _
                                "/" & ltr_Token.Text & _
                                "/" & ltr_Data.Text & _
                                "/" & RicercaSitoEsterno2.seed, _
                                Utility.Hashing.TipiHash.SHA256)

        Dim Param As String = "?U=" & ltr_username.Text & _
                                "&T=" & ltr_Token.Text & _
                                "&D=" & ltr_Data.Text & _
                                "&S=" & ltr_hash.Text

        hl_test.NavigateUrl = "~/SitoEsterno2/Ricerca.aspx" & Param
        hl_test.Text = hl_test.NavigateUrl

    End Sub

End Class