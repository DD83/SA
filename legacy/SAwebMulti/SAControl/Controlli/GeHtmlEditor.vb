Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.ComponentModel
Imports System.Drawing
Imports AjaxControlToolkit
Namespace Controlli

    Public Class GeHtmlEditor
        Inherits AjaxControlToolkit.HTMLEditor.Editor
        Implements IGeControllo

#Region "Proprietà Interfaccia IGeControllo"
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
                Return Me.Content
            End Get
            Set(ByVal value As Object)
                Me.Content = value
            End Set
        End Property
#End Region

        Private _MostraBottomToolBar As Boolean = True        Private _Titolo As String
        Public Property MostraBottomToolBar() As Boolean
            Get
                Return _MostraBottomToolBar
            End Get
            Set(ByVal Value As Boolean)
                _MostraBottomToolBar = Value
            End Set
        End Property


        Public Property Titolo() As String
            Get
                Return _Titolo
            End Get
            Set(ByVal value As String)
                _Titolo = value
            End Set
        End Property


        Private Sub GeHtmlEditor_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            Me.NoUnicode = True
        End Sub


        Private Sub GeHtmlEditor_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender


            If Me.SolaLettura Then
                Me.ActiveMode = HTMLEditor.ActiveModeType.Preview
            Else
                Me.ActiveMode = HTMLEditor.ActiveModeType.Design
            End If

        End Sub

        Protected Overrides Sub FillBottomToolbar()
            If Me.MostraBottomToolBar Then MyBase.FillBottomToolbar()
        End Sub

        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
            If Not String.IsNullOrEmpty(Me.Titolo) Then
                Dim l As New Label
                l.Text = Me.Titolo
                l.Font.Bold = True
                writer.Write(Utility.DisegnoControlli.getRenderControl(l))
                writer.Write("<br />")
            End If
            MyBase.Render(writer)
        End Sub
    End Class
End Namespace
