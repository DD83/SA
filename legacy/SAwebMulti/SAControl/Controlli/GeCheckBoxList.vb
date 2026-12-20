Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli

    <ToolboxData("<{0}:GeCheckBoxList runat=server></{0}:GeCheckBoxList>"), _
    ToolboxBitmap(GetType(CheckBoxList))> _
    Public Class GeCheckBoxList
        Inherits CheckBoxList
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
                Return Me.SelectedValue
            End Get
            Set(ByVal value As Object)
                Me.SelectedValue = value
            End Set
        End Property

#End Region

        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
            Me.Enabled = Not Me.SolaLettura

            Dim sb As StringBuilder = New StringBuilder()
            Dim sw As StringWriter = New StringWriter(sb)
            Dim htmlw As HtmlTextWriter = New HtmlTextWriter(sw)
            MyBase.Render(htmlw)
            sb.Replace("input", "input style='border:none;background:none;'")
            writer.Write(sb.ToString())
        End Sub

        

    End Class

End Namespace
