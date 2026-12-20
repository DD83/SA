Imports SAControl.Controlli
Imports SAApplication.Utility


Partial Public Class BoxFunzioni
    Inherits System.Web.UI.UserControl

    Private _PaginaBase As PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Public Function CaricaFunzioni(ByVal idfp As Integer) As Boolean
        'Return
        Dim Dm As New SAApplication.DataManager
        _PaginaBase = DirectCast(Page, PaginaBase)
        Dim IDFunzione As Integer? = 0
        Dim Funzioni As String = SAApplication.Utility.Varie.LeggiCookie("CookieFunzioni")
        If Not String.IsNullOrEmpty(Funzioni) AndAlso Funzioni.Split("|".ToCharArray, System.StringSplitOptions.RemoveEmptyEntries).Count > 0 Then
            IDFunzione = CInt(Funzioni.Split("|".ToCharArray, System.StringSplitOptions.RemoveEmptyEntries)(1))
        End If


        Dim ssql As String = ""
        'ssql += " SELECT distinct F.IdFunzione, Funzione, DescrizioneEstesa, LinkImmagine, LinkUrl,F.Ordine"
        'ssql += " FROM Funzioni F"
        'ssql += " Join RuoliFunzioni RF on F.IDFunzione=RF.IDFunzione"
        'ssql += " Join UtentiCommittenti UC on RF.IDRuolo=UC.IDRuolo"
        'ssql += " Where"
        'ssql += " UC.IDUtente=" & _PaginaBase.IdentitaCorrente.ID
        'ssql += " AND UC.IDCommittente=" & _PaginaBase.IdentitaCorrente.IdCommittente
        'ssql += " AND F.IDFunzionePadre=" & idfp
        'ssql += " AND F.IDFunzionePadre=" & idfp
        'ssql += " ORDER BY F.Ordine"
        ssql += " SELECT distinct F.IdFunzione,F.CodFunzione, F.Funzione, F.DescrizioneEstesa, F.LinkImmagine, F.LinkUrl,F.Ordine"
        ssql += " FROM Funzioni F"
        ssql += " INNER Join RuoliFunzioni RF on F.IDFunzione=RF.IDFunzione"
        ssql += " INNER Join UtentiCommittenti UC on RF.IDRuolo=UC.IDRuolo"
        ssql += " Where"
        ssql += " UC.IDUtente=" & _PaginaBase.IdentitaCorrente.ID
        ssql += " AND UC.IDCommittente=" & _PaginaBase.IdentitaCorrente.IdCommittente
        ssql += " AND F.IDFunzionePadre=" & idfp
        ssql += " AND Visualizza=1"
        ssql += " ORDER BY F.Ordine"
        Dim dt As DataTable = Dm.GetDataTable(ssql)
        rp_BoxFunzioni.DataSource = dt
        rp_BoxFunzioni.DataBind()

        Dm.Dispose()

        StileMenu(IDFunzione)

        Return dt.Rows.Count > 0

    End Function
    Private Sub StileMenu(ByVal IDFunzione As Integer?)
        Dim LinkButton As SAControl.Controlli.GeLinkButton = Nothing
        For Each item As RepeaterItem In rp_BoxFunzioni.Items
            LinkButton = DirectCast(item.FindControl("GeHyperLink1"), SAControl.Controlli.GeLinkButton)
            If CInt(LinkButton.CommandArgument.Split("|")(0)) = IDFunzione Then
                LinkButton.CssClass = "AttSelezionata"
            End If
        Next
    End Sub

    Protected Sub Setta(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim but As SAControl.Controlli.GeLinkButton = DirectCast(sender, SAControl.Controlli.GeLinkButton)
        Dim Funzioni As String = SAApplication.Utility.Varie.LeggiCookie("CookieFunzioni")
        Dim Argomenti As String() = but.CommandArgument.Split("|")
        Funzioni = If(String.IsNullOrEmpty(Funzioni), Argomenti(0), Funzioni.Split("|".ToCharArray, System.StringSplitOptions.RemoveEmptyEntries)(0) & "|" & Argomenti(0))
        StileMenu(CInt(Argomenti(0)))
        SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", Funzioni)
        Dim c As New SAControl.QueryString(Varie.RootApplicazione & "/" & Argomenti(1))
        c("CodFun") = Argomenti(2)
        If c.All <> "" Then Response.Redirect(c.All)

    End Sub


End Class