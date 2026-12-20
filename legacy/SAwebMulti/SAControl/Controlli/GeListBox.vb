Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing
Namespace Controlli

    <ToolboxData("<{0}:GeListBox runat=server></{0}:GeListBox>"), _
    ToolboxBitmap(GetType(ListBox))> _
    Public Class GeListBox
        Inherits ListBox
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
                Dim valore As String = ""
                For Each _Item As ListItem In Me.Items
                    If _Item.Selected Then
                        valore = valore & _Item.Value & ","
                    End If
                Next
                valore = valore.TrimEnd(","c)
                Return valore
            End Get
            Set(ByVal value As Object)
                Dim valori() As String = value.ToString.Split(",")
                For Each valore In valori
                    Dim _Item As ListItem = Me.Items.FindByValue(valore)
                    If _Item IsNot Nothing Then _Item.Selected = True
                Next
            End Set
        End Property
#End Region

        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
            Me.Enabled = Not Me.SolaLettura
            MyBase.Render(writer)
        End Sub
    End Class

End Namespace

