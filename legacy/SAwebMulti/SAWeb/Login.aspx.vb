Imports SAApplication
Imports SAApplication.Oggetti.Supporto
Imports System.Web.Security
Imports System.Globalization
Imports System.Threading

Partial Public Class Login
    Inherits System.Web.UI.Page

    Protected Overrides Sub InitializeCulture()

        MyBase.InitializeCulture()
        Dim c As CultureInfo = CultureInfo.CreateSpecificCulture(System.Configuration.ConfigurationManager.AppSettings("defaultLang"))
        Thread.CurrentThread.CurrentCulture = c
        Thread.CurrentThread.CurrentUICulture = c
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim js As String = "javascript:NascondiErrore('" & div_Errore.ClientID & "');"
        txt_Pwd.Attributes.Add("onblur", js)
        txt_Uid.Attributes.Add("onblur", js)
        txt_Pwd.Attributes.Add("onclick", js)
        txt_Uid.Attributes.Add("onclick", js)
        cmd_Login.OnClientClick = js

    End Sub

    Private Sub cmd_Login_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Login.Click, cmd_FakeLogin.Click

        Dim Risultato As Boolean? = Nothing

        Risultato = IsAuthenticated(txt_Uid.Text, txt_Pwd.Text)
        If Not Risultato.HasValue Then
            div_Errore.Style("display") = "block"
            Return
        Else
            If Risultato Then
                'redirect alla pagina di benvenuto
                Response.Redirect("~/welcome.aspx")
            Else
                Response.Redirect(FormsAuthentication.GetRedirectUrl(txt_Uid.Text, False))
            End If
        End If


    End Sub


    Private Function IsAuthenticated(ByVal u As String, ByVal p As String) As Boolean?

        Return SicurezzaUtente.Autentica(u, p)


    End Function
End Class