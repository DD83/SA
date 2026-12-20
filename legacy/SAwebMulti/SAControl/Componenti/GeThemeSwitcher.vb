Imports Microsoft.VisualBasic
Imports System
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.IO
Imports System.ComponentModel


Namespace Componenti



    ''' <summary>
    ''' This control automatically shows a list with all the available themes.
    ''' </summary>
    ''' <remarks></remarks>
    Public Class GeThemeSwitcher
        Inherits DropDownList

        
        ''' <summary>
        ''' Perform initialization of the control
        ''' </summary>
        ''' <param name="e">Not used</param>
        ''' <remarks></remarks>
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e)
            ' force an ID, so we can use it in HttpModule
            ' this implies that there can never be 2 theme switchers on the same page
            Me.ID = "lbThemeSwitcher"
            If (Not Page.IsPostBack) Then
                ' AutoPostBack will be handled in HttpModule
                Me.AutoPostBack = True
                If (Directory.Exists(Page.MapPath("~/App_Themes"))) Then
                    ' Enumerate the subfolders of the themes folder and add them to the list
                    Dim subdirs() As String = Directory.GetDirectories(Page.MapPath("~/App_Themes"))
                    For Each dir As String In subdirs
                        Dim dirInfo As New DirectoryInfo(dir)
                        If Not ((dirInfo.Attributes And FileAttributes.Hidden) = FileAttributes.Hidden) Then
                            If dirInfo.Name <> "Images" Then Items.Add(dirInfo.Name)
                        End If
                    Next
                End If
            End If
            ' set selection to current value of the theme
            SelectedIndex = -1
            If (Page.Theme Is Nothing OrElse Page.Theme = "") Then
                SelectedIndex = 0
            Else
                Dim li As ListItem = Items.FindByValue(Page.Theme)
                If (li IsNot Nothing) Then li.Selected = True
            End If

          
        End Sub

#Region "HideUselessProperties"
        ' Hide useless properties
        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows Property DataSourceID() As String
            Get
                Return MyBase.DataSourceID
            End Get
            Set(ByVal Value As String)
                MyBase.DataSourceID = Value
            End Set
        End Property

        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows Property DataMember() As String
            Get
                Return MyBase.DataMember
            End Get
            Set(ByVal Value As String)
                MyBase.DataMember = Value
            End Set
        End Property

        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows Property DataTextField() As String
            Get
                Return MyBase.DataTextField
            End Get
            Set(ByVal Value As String)
                MyBase.DataTextField = Value
            End Set
        End Property

        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows Property DataValueField() As String
            Get
                Return MyBase.DataValueField
            End Get
            Set(ByVal Value As String)
                MyBase.DataValueField = Value
            End Set
        End Property

        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows Property DataTextFormatString() As String
            Get
                Return MyBase.DataTextFormatString
            End Get
            Set(ByVal Value As String)
                MyBase.DataTextFormatString = Value
            End Set
        End Property

        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows ReadOnly Property Items() As ListItemCollection
            Get
                Return MyBase.Items
            End Get
        End Property

        <Browsable(False), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
        Public Shadows ReadOnly Property SelectionMode() As ListSelectionMode
            Get
                Return ListSelectionMode.Single
            End Get
        End Property
        
        
#End Region

       
      
    End Class

End Namespace