Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAApplication.Controller.Supporto
Imports SAApplication.Utility

Partial Public Class MasterPage
    Inherits System.Web.UI.MasterPage

    Private _PaginaBase As PaginaBase

    Private _MostraPannelloDiSinistra As Boolean = True
    Public Property MostraPannelloDiSinistra() As Boolean
        Get
            Return _MostraPannelloDiSinistra
        End Get
        Set(ByVal value As Boolean)
            _MostraPannelloDiSinistra = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        _PaginaBase = DirectCast(Page, PaginaBase)

        Dim td_Sinistra As HtmlTableCell = DirectCast(Me.FindControl("td_Sinistra"), HtmlTableCell)
        td_Sinistra.Visible = Me.MostraPannelloDiSinistra

        If Not IsPostBack Then
            ' Dim FunzioneDigi As Funzione = FunzioneController.getOggetto("AlertDW", SicurezzaUtente.IdentitaCorrente.ID, SicurezzaUtente.IdentitaCorrente.IdCommittente)
            ' If FunzioneDigi.Sicurezza.Visualizza Then img_New.Visible = True
            hl_Utente.Text = _PaginaBase.IdentitaCorrente.Persona.Denominazione

            'hl_Supporto.NavigateUrl = "javascript:PopUp('" & Utility.Varie.RootApplicazione & "/supporto.aspx','Supporto',680,700);"
            'hl_Help.NavigateUrl = "javascript:PopUp('" & Utility.Varie.RootApplicazione & "/help.aspx','Aiuto',1000,700);"


            'hl_Rss.NavigateUrl = "~/handler/rss.ashx?Id=" & Utility.Crypt.EncryptQueryString(_PaginaBase.IdentitaCorrente.ID)
            'Dim link As New HtmlLink
            'link.Attributes.Add("type", "application/rss+xml")
            'link.Attributes.Add("rel", "alternate")
            'link.Attributes.Add("title", "RSS Specifico per l'utente SA: " & _PaginaBase.IdentitaCorrente.Persona.Denominazione)
            'link.Attributes.Add("href", hl_Rss.NavigateUrl)
            'Page.Header.Controls.Add(link)

            'img_db.ToolTip = String.Format("Dati: {0}" & vbCr & "Risorse: {1}", DataUtility.GetSqlConnectionStringBuilder().InitialCatalog.Trim, DataUtility.GetSqlConnectionStringBuilder(True).InitialCatalog.Trim)

        End If

        'If Not IsPostBack Then
        Dim DM As New DataManager
        Dim SQLStr As String = ""
        Dim IDFunzione As Integer? = 0
        Dim Funzioni As String = SAApplication.Utility.Varie.LeggiCookie("CookieFunzioni")
        If Not String.IsNullOrEmpty(Funzioni) AndAlso Funzioni.Split("|".ToCharArray, System.StringSplitOptions.RemoveEmptyEntries).Count > 0 Then
            IDFunzione = CInt(Funzioni.Split("|".ToCharArray, System.StringSplitOptions.RemoveEmptyEntries)(0))
        Else
            IDFunzione = FunzioneController.getOggetto(DM, "Home", _PaginaBase.IdentitaCorrente.ID, _PaginaBase.IdentitaCorrente.IdCommittente).ID
            SAApplication.Utility.Varie.CancellaCookie("CookieFunzioni")
            SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", IDFunzione & "|0")
        End If
        SQLStr += " SELECT DISTINCT F.IdFunzione, F.Funzione, F.DescrizioneEstesa, F.LinkImmagine,F.CodFunzione,f.LinkUrl, F.Ordine"
        SQLStr += " FROM Funzioni F"
        SQLStr += " INNER JOIN Funzioni FP ON F.IDFunzionePAdre=FP.IDFunzione AND F.Visibile=1 AND FP.CodFunzione='Menu'"
        SQLStr += " INNER Join RuoliFunzioni RF on F.IDFunzione=RF.IDFunzione"
        SQLStr += " INNER Join UtentiCommittenti UC on RF.IDRuolo=UC.IDRuolo"
        SQLStr += " Where"
        SQLStr += " UC.IDUtente=" & _PaginaBase.IdentitaCorrente.ID
        SQLStr += " AND UC.IDCommittente=" & _PaginaBase.IdentitaCorrente.IdCommittente
        SQLStr += " AND rf.visualizza=1"
        SQLStr += " ORDER BY F.Ordine"
        Dim DT As DataTable = DM.GetDataTable(SQLStr)
        rp_Funzioni.DataSource = DT
        rp_Funzioni.DataBind()
        DM.Dispose()

        StileMenu(IDFunzione)
        BoxFunzioni1.CaricaFunzioni(IDFunzione)

        'End If


    End Sub
#Region "Menu"
    Private Sub StileMenu(ByVal IDFunzione As Integer?)
        Dim LinkButton As GeLinkButton = Nothing
        For Each item As RepeaterItem In rp_Funzioni.Items
            LinkButton = DirectCast(item.FindControl("btn_Funzione"), GeLinkButton)
            Dim Argomenti As String() = LinkButton.CommandArgument.Split("|")

            If IDFunzione = CInt(Argomenti(0)) Then
                If LinkButton.Text = "Home" Then
                    LinkButton.CssClass = "HomeSelezionata"
                Else
                    LinkButton.CssClass = "Selezionata"
                End If
            Else
                If LinkButton.Text = "Home" Then
                    LinkButton.CssClass = "Home"
                Else
                    LinkButton.CssClass = "Voce"
                End If
            End If
        Next
    End Sub
    Protected Sub CambiaBox(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim but As GeLinkButton = DirectCast(sender, GeLinkButton)
        Dim Argomenti As String() = but.CommandArgument.Split("|")


        Dim IdFunzione As Integer? = Nothing
        IdFunzione = CInt(Argomenti(0))

        StileMenu(IdFunzione)
        SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", IdFunzione & "|0")

        MostraPannelloDiSinistra = BoxFunzioni1.CaricaFunzioni(IdFunzione)

        'non so come fa a funzionare

        Dim c As New SAControl.QueryString
        If Not String.IsNullOrEmpty(Argomenti(1)) Then
            c = New SAControl.QueryString(Varie.RootApplicazione & "/" & Argomenti(1))
            c("CodFun") = Argomenti(2)
            Response.Redirect(c.All)
        Else
            Response.Redirect("~/blank.aspx")
        End If

    End Sub
#End Region






    Private Sub cmd_Logout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Logout.Click
        SAApplication.Oggetti.Supporto.SicurezzaUtente.LogOut()
        Response.Redirect("~/Login.aspx")
    End Sub





End Class