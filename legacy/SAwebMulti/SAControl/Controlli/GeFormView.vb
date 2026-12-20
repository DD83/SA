Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli

    <ToolboxData("<{0}:GeFormView runat=server></{0}:GeFormView>"), _
    ToolboxBitmap(GetType(FormView))> _
    Public Class GeFormView
        Inherits FormView
        Implements IGeControllo

#Region "Proprietà Interfaccia"
        Private _CampoDB As String = String.Empty
        Private _ValoreDB As Object = Nothing

        <Bindable(True), Category("Appearance"), DefaultValue("")> _
        Property CampoDB() As String Implements IGeControllo.CampoDB
            Get
                Return Me._CampoDB.ToString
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
                Return _ValoreDB
            End Get
            Set(ByVal value As Object)
                _ValoreDB = value
            End Set
        End Property

#End Region

        Private Sub GeFormView_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            Me.CaptionAlign = TableCaptionAlign.Left
            Me.Caption.TrimStart()
            Me.CssClass = "FormView"

            'Me.Caption.cs()

        End Sub
    End Class
End Namespace