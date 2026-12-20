Imports obj = SAApplication.Oggetti.Documenti
Imports ctrl = SAApplication.Controller.Documenti
Imports SAApplication

Public Class RicercaSitoEsterno2
    Inherits System.Web.UI.Page
    Public Property TopRighe As Integer = 100
    Public Shared Property seed As String = "A5Tfr6kT#Gtgrt2a0hYRQAPL927Vh;gcb1hgHQ28DJKANB619jfuh688-4d2aop9"




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Autorizzato As Boolean = CheckAutorizzazione(Request.QueryString("U"), _
                                                                Request.QueryString("T"), _
                                                                Request.QueryString("D"), _
                                                                Request.QueryString("S"))
        'For debug
        'Autorizzato = True
        '*-*-*-*-*-
        div_PaginaValida.Visible = Autorizzato
        div_PaginaInvalida.Visible = Not div_PaginaValida.Visible

        ltr_topRighe.Text = Me.TopRighe
    End Sub
    Private Sub cmd_ricerca_Click(sender As Object, e As System.EventArgs) Handles cmd_ricerca.Click
        Ricerca()
    End Sub

    Private Sub Ricerca()
        Dim l As New List(Of obj.Trasparenza)
        Dim ht As New Hashtable
        ht.Add("Assicurazione", "UNIPOL")
        If txt_targa.Text <> "" Then ht.Add("Targa", txt_targa.Text)
        If txt_dataDal.Text <> "" Then ht.Add("DataIncidenteDal", txt_dataDal.Text)
        If txt_dataAl.Text <> "" Then ht.Add("DataIncidenteAl", txt_dataAl.Text)
        If txt_provincia.Text <> "" Then ht.Add("Provincia", txt_provincia.Text)
        Dim dm As New DataManager
        Try
            l = ctrl.TrasparenzaController.RicercaTrasparenza(dm, Nothing, Nothing, ht, TopRighe)(0)
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
        dg_trasparenza.DataSource = l
        dg_trasparenza.DataBind()
    End Sub


    Private Sub dg_trasparenza_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dg_trasparenza.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim link As HyperLink = e.Item.FindControl("hl_dettaglio")
                link.NavigateUrl = "~/SitoEsterno2/dettaglio.aspx?U=" & Request.QueryString("U") & _
                                                                "&T=" & Request.QueryString("T") & _
                                                                "&D=" & Request.QueryString("D") & _
                                                                "&S=" & Request.QueryString("S") & _
                                                                "&Id=" & Utility.Crypt.EncryptQueryString(DirectCast(e.Item.DataItem, obj.Trasparenza).ID)
                'U=myusername&T=hjghjg5jhg5uy24&D=&S=[...stringa hash ottenuta come =escritto sopra...]

        End Select
    End Sub

    Public Shared Function CheckAutorizzazione(U As String, T As String, D As String, S As String) As Boolean
        'U=&T=&D=&S=
        Dim merged As String = U + "/" + T + "/" + D + "/" + seed
        Return Utility.Hashing.VerificaHash(merged, Utility.Hashing.TipiHash.SHA256, S)

    End Function
End Class