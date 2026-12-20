Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Partial Public Class ListaCarteServizi
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, DateAdd(DateInterval.Month, 1, PrimoGiornoDelMese))
            'PrimoGiornoDelMese = DateAdd(DateInterval.Month, 1, PrimoGiornoDelMese)
            txt_dallaData.Text = PrimoGiornoDelMese
            txt_allaData.Text = UltimoGiornoDelMese
        End If
    End Sub

    Private Sub geabtn_Ricerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles geabtn_Ricerca.Click

        binda()

    End Sub

    Private Sub binda()

        Dim Sql As New StringBuilder
        Dim dm As New DataManager
        Try

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@DallaData", CDate(txt_dallaData.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@AllaData", CDate(txt_allaData.ValoreDB)))
            If IsNumeric(AUT_Agenzia.ValoreDB) Then
                ht.Add(New SqlClient.SqlParameter("@IDAgente", AUT_Agenzia.ValoreDB))
            Else
                ht.Add(New SqlClient.SqlParameter("@IDAgente", DBNull.Value))
            End If
            ht.Add(New SqlClient.SqlParameter("@SoloPartiteAperte", chk_PartiteAperte.Checked))

            Dim dt As DataTable = dm.GetDataTableByProcedure("up_GetPartiteAgenti", ht)

            gv_Riepilogo.DataSource = dt
            gv_Riepilogo.DataBind()
            gv_Riepilogo.SelectedIndex = -1


        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub gv_Riepilogo_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Riepilogo.PageIndexChanging
        gv_Riepilogo.PageIndex = e.NewPageIndex
        binda()
    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)

    End Sub
End Class