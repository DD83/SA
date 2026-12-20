Imports System
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing




Namespace Controlli




    <DefaultProperty("Text"), ToolboxData("<{0}:GeHyperLink runat=server></{0}:GeHyperLink>"), _
    ToolboxBitmap(GetType(HyperLink))> _
    Public Class GeHyperLink
        Inherits HyperLink
        Implements IGeControllo

#Region "Proprietà Interfaccia"
        Private _CampoDB As String = Nothing
        Private _ValoreDB As Object = Nothing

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
                Return Me.NavigateUrl
            End Get
            Set(ByVal value As Object)
                Me.NavigateUrl = value
            End Set
        End Property
#End Region

        Private _ImageUrl As String
        Private _Bordo As Boolean
        Private _ImageRight As Boolean = False

        <Bindable(True), Category("Appearance"), DefaultValue("")> _
        Public Shadows Property ImageUrl() As String
            Get
                Return _ImageUrl
            End Get
            Set(ByVal value As String)
                _ImageUrl = value
            End Set
        End Property
        <Bindable(True), Category("Appearance"), DefaultValue("")> _
        Public Shadows Property Bordo() As Boolean
            Get
                Return _Bordo
            End Get
            Set(ByVal value As Boolean)
                _Bordo = value
            End Set
        End Property
        Property ImageRight() As Boolean
            Get
                Return _ImageRight
            End Get
            Set(ByVal value As Boolean)
                _ImageRight = value
            End Set

        End Property
        <Bindable(True), Category("Appearance"), DefaultValue("")> _
        Public Shadows Property Text() As String
            Get
                Return ViewState("_Text")
            End Get
            Set(ByVal value As String)
                ViewState("_Text") = value
            End Set
        End Property
        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)

            If Me.Text IsNot Nothing Then
                Me.Text = Me.Text.Trim(vbLf).Trim
                Me.Text = Me.Text.Replace(vbLf, "<br />")
            End If

            If Me.ImageUrl <> String.Empty Then
                Dim img As New System.Web.UI.WebControls.Image
                img.Style.Clear()

                If Me.Bordo Then img.CssClass = "Bordo"

                img.ImageUrl = Me.ImageUrl

                Dim NuovoTesto As String = ""

                If Me.ImageRight Then
                    If Me.Text <> "" Then img.Style.Add("padding-left", "3px")
                Else
                    If Me.Text <> "" Then img.Style.Add("padding-right", "3px")
                End If

                Dim renderImg As String = Utility.DisegnoControlli.getRenderControl(img)
                renderImg = renderImg.Replace("style=""border-width:0px;""", "")

                If Me.ImageRight Then
                    NuovoTesto = Me.Text & renderImg
                Else
                    NuovoTesto = renderImg & Me.Text
                End If

                MyBase.Text = NuovoTesto
            Else
                MyBase.Text = Me.Text
            End If

            'If MyBase.Text.Contains("<br />") Then
            '    writer.Write("<p style='text-indent:-20px;padding-left:20px'>")
            '    MyBase.Render(writer)
            '    writer.Write("</p>")
            'Else
            '    MyBase.Render(writer)
            'End If

            If Me.ImageUrl <> String.Empty Then
                writer.Write("<span style='white-space:nowrap'>")
                MyBase.Render(writer)
                writer.Write("</span>")
            Else
                MyBase.Render(writer)
            End If

        End Sub

    End Class
End Namespace