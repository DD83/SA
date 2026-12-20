Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli


    <ToolboxData("<{0}:GeGridView runat=server></{0}:GeGridView>"), _
  ToolboxBitmap(GetType(GridView))> _
  Public Class GeGridView
        Inherits GridView
        Implements IGeControllo
        'Dim Conteggio As Web.UI.WebControls.TextBox
        'Dim Validatore As CustomValidator

        
#Region "Proprietà Interfaccia"
        Private _CampoDB As String = Nothing
        Private _ValoreDB As Object = Nothing
        Private _CaptionWrap As Boolean = True

        Public Property CampoDB() As String Implements IGeControllo.CampoDB
            Get
                Return Me._CampoDB
            End Get
            Set(ByVal value As String)
                Me._CampoDB = value
            End Set
        End Property
        Public Property Obbligatorio() As Boolean Implements IGeControllo.Obbligatorio
            Get
                Return ViewState("_Obbligatorio")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_Obbligatorio") = value
            End Set
        End Property
        Public Property SolaLettura() As Boolean Implements IGeControllo.SolaLettura
            Get
                Return ViewState("_SolaLettura")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_SolaLettura") = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get
                Return Me.DataSource
            End Get
            Set(ByVal value As Object)
                Me.DataSource = value
            End Set
        End Property
#End Region

        Public Property CaptionWrap() As Boolean
            Get
                Return _CaptionWrap
            End Get
            Set(ByVal value As Boolean)
                _CaptionWrap = value
            End Set
        End Property
        
        Private Sub GeGridView_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

            Me.CssClass = "GridViewStyle"
            Me.FooterStyle.CssClass = "GridViewFooterStyle"
            Me.RowStyle.CssClass = "GridViewRowStyle"
            Me.SelectedRowStyle.CssClass = "GridViewSelectedRowStyle"
            Me.PagerStyle.CssClass = "GridViewPagerStyle"
            Me.AlternatingRowStyle.CssClass = "GridViewAlternatingRowStyle"
            Me.HeaderStyle.CssClass = "GridViewHeaderStyle"
            Me.GridLines = WebControls.GridLines.None
            'Me.BorderStyle = WebControls.BorderStyle.Solid

            Me.RowStyle.VerticalAlign = VerticalAlign.Middle
            Me.PagerStyle.HorizontalAlign = WebControls.HorizontalAlign.Right
            Me.CaptionAlign = TableCaptionAlign.NotSet

            If Me.EmptyDataTemplate Is Nothing Then Me.EmptyDataTemplate = New TemplateNessunDato(ListItemType.Item)


            If Me.Caption <> "" Then
                Dim i As New Web.UI.WebControls.Image
                i.ImageUrl = "~/Images/simboli/GridView/list.png"
                i.Style.Add("margin-right", "5px")
                i.ToolTip = Me.ToolTip
                Dim RenderImagine As String = Utility.DisegnoControlli.getRenderControl(i)

                Me.Caption = RenderImagine & Me.Caption
                If Not Me.CaptionWrap Then Me.Caption = "<span style='white-space:nowrap'>" & Me.Caption & "</span>"
            End If

         

        End Sub

        Private Sub GeGridView_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            'If Me.Obbligatorio Then
            '    'Conteggio = New TextBox
            '    'Conteggio.Style.Add("display", "none")
            '    'Conteggio.ID = Me.ID & "_ConteggioRighe"
            '    'Conteggio.Text = "0"
            '    'Me.NamingContainer.Controls.Add(Conteggio)
            '    Validatore = New CustomValidator
            '    'Validatore.IsValid
            '    Validatore.ID = Me.ID & "_Validatore"
            '    'Validatore.ControlToValidate = Conteggio.ID
            '    'Validatore.ValidationExpression = "^[1-9][0-9]+$"
            '    Validatore.ErrorMessage = "Lista obbligatoria"
            '    'Me.Controls.Add(Validatore)
            '    Me.Controls.Add(Validatore)
            'End If
        End Sub

       
        Private Sub GeGridView_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            'Me.Enabled = Not Me.SolaLettura

            'If Me.Obbligatorio Then
            'Conteggio.Text = Me.Rows.Count.ToString
            'End If
            'If Me.Rows.Count = 0 Then Me.BorderStyle = WebControls.BorderStyle.None
            'If Me.Obbligatorio AndAlso Me.Rows.Count = 0 Then

            'End If

        End Sub


        Private Sub GeGridView_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Me.RowCreated
            Select Case e.Row.RowType
                Case DataControlRowType.Pager
                    Dim tr As TableRow = e.Row.Cells(0).Controls(0).Controls(0)

                    If tr IsNot Nothing Then
                        Dim tc As New TableCell
                        Dim img As New Web.UI.WebControls.Image
                        'img.ImageUrl = Page.ClientScript.GetWebResourceUrl(Me.GetType(), "SAControl.pagine.png")
                        img.ImageUrl = "~/images/simboli/GridView/pagine.png"
                        img.ToolTip = Resources.Common.ltl_NavigaTraPagine
                        'img.BorderStyle = WebControls.BorderStyle.None
                        tc.Controls.Add(img)
                        'tc.Text = "Pagina:"
                        'tc.Font.Bold = True
                        tr.Cells.AddAt(0, tc)

                    End If
            End Select
        End Sub


        Private Class TemplateNessunDato
            Implements ITemplate
            Private Tipo As ListItemType
            Public Sub New(ByVal _Tipo As ListItemType)
                Me.Tipo = _Tipo
            End Sub
            Public Sub InstantiateIn(ByVal container As Control) Implements ITemplate.InstantiateIn
                Select Case Me.Tipo
                    Case ListItemType.Item
                        Dim i As New Web.UI.WebControls.Image
                        i.ImageUrl = "~/Images/simboli/GridView/NoRecord.png"
                        i.Style.Add("margin-right", "5px")

                        container.Controls.Add(i)
                        container.Controls.Add(New LiteralControl(Resources.Common.ltl_NoData))

                End Select
            End Sub
        End Class
    End Class


    Public Class BoundFieldEvoluto
        Inherits BoundField
        Protected Overrides Function GetValue(Contenitore As System.Web.UI.Control) As Object
            If DataField.Contains(".") Then
                Dim componente As Object = DataBinder.GetDataItem(Contenitore)
                Return DataBinder.Eval(componente, DataField)
            Else
                Return MyBase.GetValue(Contenitore)
            End If
        End Function
    End Class
   

End Namespace