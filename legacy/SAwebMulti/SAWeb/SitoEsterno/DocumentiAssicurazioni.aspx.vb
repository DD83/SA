Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAControl.Controlli
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAWeb.Componenti

Partial Public Class DocumentiAssicurazioni
    Inherits PaginaBase
    Dim Assicurazione As Assicurazione

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Assicurazione = AssicurazioneController.getAssicurazione(Me.IdentitaCorrente.ID)
        If Not IsPostBack Then
            Dim lr As List(Of Risorsa) = RisorsaController.GetRisorse(Assicurazione.ID, String.Empty, "FileAssicurazione", "0")
            gv_ListaAllegati.DataSource = lr
            gv_ListaAllegati.DataBind()
        End If

        Try
            TreeView1.DataSource = FileSystem
        Catch ex As Exception
            TreeView1.DataSource = Nothing
        End Try

        TreeView1.DataBind()
    End Sub

    Private Sub TreeView1_TreeNodeDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.TreeNodeEventArgs) Handles TreeView1.TreeNodeDataBound

        If GetType(System.IO.DirectoryInfo) Is e.Node.DataItem.GetType Then
            e.Node.SelectAction = TreeNodeSelectAction.Expand
        ElseIf GetType(System.IO.FileInfo) Is e.Node.DataItem.GetType Then
            e.Node.NavigateUrl = "~/SitoEsterno/DocumentiAssicurazioni/" & e.Node.ValuePath
            e.Node.Target = "_blank"
        End If

    End Sub
    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim r As Risorsa = DirectCast(e.Row.DataItem, Risorsa)
                Dim Risorsa_Allegata As GeRisorsaManager = e.Row.FindControl("Risorsa_Allegata")
                Risorsa_Allegata.ValoreDB = r
        End Select
    End Sub
End Class