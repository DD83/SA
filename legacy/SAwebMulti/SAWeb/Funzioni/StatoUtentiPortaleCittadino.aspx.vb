Public Class StatoUtentiPortaleCittadino
    Inherits PaginaBase

    Dim DtRisultati As DataTable
    Dim DtRisultatiDistinti As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

        End If
    End Sub

    Private Sub cmd_Ricerca_Click(sender As Object, e As EventArgs) Handles cmd_Ricerca.Click

        BindaUtenti()

    End Sub

#Region "Pagination"
    Private Sub dg_UtentiPortale_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dg_UtentiPortale.PageIndexChanging
        dg_UtentiPortale.PageIndex = e.NewPageIndex
    End Sub

    Private Sub dg_UtentiPortale_PageIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dg_UtentiPortale.PageIndexChanged
        BindaUtenti()
    End Sub

    Private Sub BindaUtenti()
        Dim sql As New StringBuilder
        sql.AppendFormat("SELECT u.*,v.*,a.Nominativo as NominativoAssicurazione FROM MobUtenti u")
        sql.AppendFormat(" inner join CollegamentoUtentiAppMOB cuam on cuam.IdUtente=u.IDutente")    'ae: serve per prendere solo chi ha la carta servizi
        sql.AppendFormat(" left outer join MobVeicoli v on u.IdUtente=v.IDutente")
        sql.AppendFormat(" left outer join VistaAssicurazioni a on v.IdutenteAssicurazione=a.IDutente")
        sql.AppendFormat(" WHERE 1=1")
        If txt_Nominativo.Text <> "" Then sql.AppendFormat(" AND (u.Cognome like '%{0}%' OR u.Nome like '%{0}%')", txt_Nominativo.Text.Replace("'", "''"))
        If txt_Targa.Text <> "" Then sql.AppendFormat(" AND v.Targa='{0}'", txt_Targa.Text)

        Using dm As New SAApplication.DataManager(ConfigurationManager.ConnectionStrings("SaMob").ConnectionString)
            Try
                DtRisultati = dm.GetDataTable(sql.ToString)
            Catch ex As Exception
                Throw
            End Try
        End Using
        Dim dv As DataView = DtRisultati.DefaultView
        DtRisultatiDistinti = dv.ToTable(True, "IdUtente", "Cognome", "Nome", "Email", "TelefonoFisso", "Cellulare", "DataRegistrazione", "LuogoNascita", "DataNascita", "LuogoResidenza", "IndirizzoResidenza", "AppAbilitata", "Soccorritore", "AltriServizi")
        dg_UtentiPortale.DataSource = DtRisultatiDistinti
        dg_UtentiPortale.DataBind()
    End Sub
#End Region

    Private Sub dg_UtentiPortale_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles dg_UtentiPortale.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim drv As DataRowView = e.Row.DataItem
                Dim rp_Veicoli As Repeater = e.Row.FindControl("rp_Veicoli")
                Dim dr() As DataRow = DtRisultati.Select("IdUtente=" & drv("idUtente"))
                Dim dt As DataTable = Nothing
                If dr.Length > 0 Then dt = dr.CopyToDataTable()

                rp_Veicoli.DataSource = dt
                rp_Veicoli.DataBind()
        End Select
    End Sub
End Class