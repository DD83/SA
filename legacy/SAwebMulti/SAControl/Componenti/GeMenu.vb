Imports System.Web
Imports System.Data
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls
Imports System.Configuration
Imports System.Web.UI

Namespace Componenti

    Public Class GeMenu
        Inherits Menu
        Dim _DT As DataTable = Nothing
        Dim _CssSelectorClass As String = ""

       
        Public Overrides Property DataSource() As Object
            Get
                Return Me._DT
            End Get
            Set(ByVal value As Object)
                Me._DT = value
            End Set
        End Property

        Private Sub GEMenu_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack AndAlso Me.Visible Then
                Dim DRArr() As DataRow = _DT.Select(" depth=0")
                For Each DR As DataRow In DRArr
                    CreaMenu(_DT, DR, Me.Items)
                Next
            End If
        End Sub

        Protected Sub CreaMenu(ByVal DT As DataTable, ByVal DR As DataRow, ByVal micoll As MenuItemCollection)
            'Dim i As Integer

            Dim mi As MenuItem = New MenuItem(DR("Funzione").ToString())
            If DR("LinkUrl") IsNot DBNull.Value AndAlso DR("LinkUrl").ToString <> "" Then
                mi.NavigateUrl = "~/" & DR("LinkUrl").ToString
                mi.NavigateUrl += If(mi.NavigateUrl.IndexOf("?") = -1, "?", "&") & "CodFun=" & DR("CodFunzione").ToString
            End If


            micoll.Add(mi)
            Dim DRArr() As DataRow = _DT.Select(" IDFunzionePadre=" & Integer.Parse(DR("IDFunzione")))
            For Each DRF As DataRow In DRArr
                CreaMenu(DT, DRF, mi.ChildItems)
            Next
        End Sub

    End Class
End Namespace
