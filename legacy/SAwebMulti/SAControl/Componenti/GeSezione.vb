Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports System.ComponentModel.Component
Namespace Componenti

    <ToolboxData("<{0}:GeSezione runat=server></{0}:GeSezione>"), _
    System.Drawing.ToolboxBitmap(GetType(System.Web.UI.WebControls.Panel))> _
    <ParseChildren(False)> _
    <PersistChildren(True)> _
    Public Class GeSezione
        Inherits Panel
        Implements INamingContainer

        Private _Descrizione As String = ""
        Private _ImageUrl As String = String.Empty
        Private _CodiceSezione As String
        Private _UpdatePanelID As String
        Private Progress As UpdateProgress = Nothing

        <Description("Titolo della sezione"), DefaultValue(""), Category("Appearance")> _
      Public Property CodiceSezione() As String
            Get
                Return Me._CodiceSezione
            End Get
            Set(ByVal value As String)
                Me._CodiceSezione = value
            End Set
        End Property
        <Description("Sola Lettura"), DefaultValue(False), Category("Appearance")> _
   Public Property SolaLettura() As Boolean
            Get
                If ViewState("SolaLettura") IsNot Nothing Then
                    Return Convert.ToBoolean(ViewState("SolaLettura"))
                Else
                    Return False
                End If
            End Get
            Set(ByVal value As Boolean)
                ViewState("SolaLettura") = value
            End Set
        End Property
        <Description("Titolo della sezione"), DefaultValue(""), Category("Appearance")> _
        Public Property Descrizione() As String
            Get
                Return Me._Descrizione
            End Get
            Set(ByVal value As String)
                Me._Descrizione = value
            End Set
        End Property
        <Description("Immagine della sezione"), DefaultValue(""), Category("Appearance")> _
        Public Property ImageUrl() As String
            Get
                Return Me._ImageUrl
            End Get
            Set(ByVal value As String)
                Me._ImageUrl = value
            End Set
        End Property
        <Description("Update panel ID"), DefaultValue(""), Category("Appearance")> _
      Public Property UpdatePanelID() As String
            Get
                Return Me._UpdatePanelID
            End Get
            Set(ByVal value As String)
                Me._UpdatePanelID = value
            End Set
        End Property

        Private Sub GeSezione_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

            If Not String.IsNullOrEmpty(Me._UpdatePanelID) Then
                'Dim p As New Panel
                'p.CssClass = "Progress"
                Dim Img As New WebControls.Image
                Img.ImageUrl = "~/images/ajax-loader-sezione.gif"
                Img.Style.Add(HtmlTextWriterStyle.PaddingBottom, "3px")
                Img.ToolTip = "In aggiornamento..."


                'p.BackImageUrl = "~/images/ajax-loader4.gif"
                'p.Style("background-image") = ResolveUrl("~/images/ajax-loader4.gif")
                'p.Style("background-repeat") = "repeat-x"
                'p.Style("height") = Img.Height.Value & "px"
                'p.Style()
                'p.Controls.Add(New LiteralControl)

                'Img.Width = Unit.Percentage(100)
                Progress = New UpdateProgress
                Progress.AssociatedUpdatePanelID = Me._UpdatePanelID
                Progress.DynamicLayout = False

                Progress.Controls.Add(Img)

                'Progress.Controls.Add(p)

                Me.Controls.AddAt(0, Progress)
                'Else
                'Me.Style("padding-top", ) = Img.Height
            End If
        End Sub



        Private Sub GeSezione_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            Me.CssClass = "Sezione"

            Dim Icona As String = String.Empty
            If Me.ImageUrl <> "" Then
                Dim Img As New WebControls.Image
                Img.ImageUrl = Me.ImageUrl
                Icona = Utility.DisegnoControlli.getRenderControl(Img)
            End If

            Me.GroupingText = ".:&nbsp;" & Icona & Me._Descrizione & "&nbsp;:."

            'If Not String.IsNullOrEmpty(Me._UpdatePanelID) Then

            'Progress = New UpdateProgress
            ''Progress.ID = Me.ID & "_Progress"
            'Progress.AssociatedUpdatePanelID = Me._UpdatePanelID
            'Dim Img As New WebControls.Image
            ''Img.ID = Me.ID & "_IMG"
            'Img.ImageUrl = "~/images/ajax-loader2.gif"
            'Progress.Controls.Add(Img)
            'Me.Controls.Clear()
            'Me.Controls.Add(Progress)


            '    Tabella = New Table
            '    Dim tr As New TableRow
            '    Dim td1 As New TableCell
            '    Dim td2 As New TableCell
            '    td1.Controls.Add(Me)
            '    td2.Controls.Add(Progress)
            '    tr.Cells.Add(td1)
            '    tr.Cells.Add(td2)
            '    Tabella.Rows.Add(tr)


            '    Me.Style("float") = "left"
            '    Dim MioDiv As New HtmlControls.HtmlGenericControl("DIV")
            '    MioDiv.ID = "dynDivCode"
            '    MioDiv.Style.Add(HtmlTextWriterStyle.BackgroundColor, "Gray")
            '    MioDiv.Style("float") = "right"
            '    'MioDiv.Style.Add(HtmlTextWriterStyle.Height, "20px")
            '    'MioDiv.Style.Add(HtmlTextWriterStyle.Width, "300px")
            '    'MioDiv.InnerHtml = "I was created using Code Behind"
            '    'Me.Controls.Add(MioDiv)


            '    'Me.Controls.Add(Progress)
            '    MioDiv.Controls.Add(Progress)
            '    Me.Controls.Add(MioDiv)

            '    'Me.GroupingText
            'End If

        End Sub

        '<div style="width:24px;height:24px;display:block;margin-right:5px;">
        '                          <asp:UpdateProgress ID="udp_ListView" runat="server" AssociatedUpdatePanelID="UP_Protocollo">
        '                              <ProgressTemplate>
        '                                      <asp:image ID="img_indirizzo" runat="server" ImageUrl="~/images/ajax-loader.gif" />
        '                              </ProgressTemplate>
        '                          </asp:UpdateProgress>            
        '                     </div>          
        'Protected Overrides Sub RenderContents(ByVal writer As HtmlTextWriter)

        '    If HasControls() Then
        '        SetSolaLettura(Me, Me.SolaLettura)
        '        Me.RenderChildren(writer)
        '    End If


        'End Sub


        Private Sub SetSolaLettura(ByVal c As Control)

            For Each ctrl As Control In c.Controls
                If TypeOf ctrl Is IGeControllo Then
                    Dim ctrl2 As IGeControllo = DirectCast(ctrl, IGeControllo)
                    If Me.SolaLettura Then
                        ctrl2.SolaLettura = True
                    End If
                    'DirectCast(ctrl, IGeControllo).SolaLettura = Me.SolaLettura
                End If
                If ctrl.Controls.Count > 0 Then SetSolaLettura(ctrl)
            Next
        End Sub

        'Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)


        '    If Not String.IsNullOrEmpty(Me._UpdatePanelID) Then

        '        '    Dim Img As New WebControls.Image
        '        '    Img.ImageUrl = "~/images/ajax-loader2.gif"
        '        '    Dim Progress As UpdateProgress = New UpdateProgress
        '        '    Progress.AssociatedUpdatePanelID = Me._UpdatePanelID
        '        '    Progress.Controls.Add(Img)

        '        '    Tabella = New Table
        '        '    Dim tr As New TableRow
        '        '    Dim td1 As New TableCell
        '        '    Dim td2 As New TableCell
        '        '    td1.Controls.Add(Me)
        '        '    td2.Controls.Add(Progress)
        '        '    tr.Cells.Add(td1)
        '        '    tr.Cells.Add(td2)
        '        '    Tabella.Rows.Add(tr)
        '        '    Tabella.RenderControl(writer)

        '        'Progress.Page.RenderControl(writer)
        '        'MyBase.Render(writer)
        '        MyBase.RenderBeginTag(writer)
        '        Progress.RenderControl(writer)
        '        MyBase.RenderContents(writer)
        '        MyBase.RenderEndTag(writer)
        '    Else
        '        MyBase.Render(writer)
        '    End If


        '    ' Me.GroupingText = Utility.DisegnoControlli.getRenderControl(Progress) & Me.GroupingText
        '    ' End If

        '    '    writer.Write("<fieldset>")
        '    '    writer.Write("<legend>")

        '    '    'If Progress IsNot Nothing Then
        '    '    'writer.Write(Utility.DisegnoControlli.getRenderControl(Progress))
        '    '    'Progress.RenderControl(writer)
        '    '    'End If

        '    '    writer.Write(".:&nbsp;" & Me._Descrizione & ":.")

        '    '    writer.Write("</legend>")
        '    '    'Me.GroupingText = 


        '    '    'If Progress IsNot Nothing Then
        '    '    ' Me.GroupingText = Utility.DisegnoControlli.getRenderControl(Progress) & Me.GroupingText
        '    '    ' End If

        'writer.Write("<div class='Sezione'>")
        'writer.Write("<fieldset>")
        'writer.Write("<legend>")
        'writer.Write(".:&nbsp;" & Me._Descrizione & ":.")
        'writer.Write("</legend>")
        'If Progress IsNot Nothing Then Progress.RenderControl(writer)
        'MyBase.RenderChildren(writer)
        '  MyBase.Render(writer)
        'writer.Write("</fieldset>")
        'writer.Write("</div>")
        ' End Sub
        'Protected Overrides Sub RenderChildren(ByVal writer As System.Web.UI.HtmlTextWriter)
        '    'MyBase.RenderChildren(writer)
        'End Sub
        'Protected Overrides Sub CreateChildControls()
        '    If Me.Progress IsNot Nothing Then Me.Controls.Add(Progress)
        '    MyBase.CreateChildControls()
        '    EnsureChildControls()
        'End Sub
        Private Sub GeSezione_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            'If Me.Progress IsNot Nothing Then Me.Controls.Add(Progress)
            If HasControls() Then
                SetSolaLettura(Me)
            End If
        End Sub
    End Class
End Namespace
