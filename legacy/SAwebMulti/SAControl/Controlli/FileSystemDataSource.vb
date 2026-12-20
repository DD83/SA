Imports System
Imports System.Collections
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Permissions
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Namespace Controlli

    <ToolboxData("<{0}:GeFileSystemDataSource runat=server></{0}:GeFileSystemDataSource>")> _
    Public Class FileSystemDataSource
        Inherits System.Web.UI.HierarchicalDataSourceControl

        Private _Root As String

        Public Property Root() As String
        	Get
        		Return _Root
        	End Get
        	Set(ByVal Value As String)
        		_Root = Value
        	End Set
        End Property

        Public Sub New()
        End Sub

        Private view As FileSystemDataSourceView = Nothing


        Protected Overrides Function GetHierarchicalView(ByVal viewPath As String) As HierarchicalDataSourceView
            If view Is Nothing Then view = New FileSystemDataSourceView(Me.Root)
            Return view
        End Function
        Protected Overrides Function CreateControlCollection() As System.Web.UI.ControlCollection
            Return New ControlCollection(Me)
        End Function
    End Class






    Public Class FileSystemDataSourceView
        Inherits HierarchicalDataSourceView

        Private _viewPath As String

        Public Sub New(ByVal viewPath As String)
            _viewPath = viewPath
        End Sub


        Public Overrides Function [Select]() As IHierarchicalEnumerable
            Dim rootPath As String = HttpContext.Current.Server.MapPath("~/" & _viewPath)
            Dim rootDirectory As New DirectoryInfo(rootPath)
            Dim fshe As New FileSystemHierarchicalEnumerable()
            If rootDirectory.Exists Then
                For Each fsi As FileSystemInfo In rootDirectory.GetFileSystemInfos()
                    fshe.Add(New FileSystemHierarchyData(fsi))
                Next
            End If

            Return fshe

        End Function
    End Class

    Public Class FileSystemHierarchicalEnumerable
        Inherits ArrayList
        Implements IHierarchicalEnumerable

        Public Sub New()
        End Sub

        Public Overridable Function GetHierarchyData(ByVal enumeratedItem As Object) As IHierarchyData _
         Implements IHierarchicalEnumerable.GetHierarchyData
            Return CType(enumeratedItem, IHierarchyData)
        End Function

    End Class


    Public Class FileSystemHierarchyData
        Implements IHierarchyData

        Public Sub New(ByVal obj As FileSystemInfo)
            fileSystemObject = obj
        End Sub

        Private fileSystemObject As FileSystemInfo = Nothing

        Public Overrides Function ToString() As String
            Return fileSystemObject.Name
        End Function

        Public Overridable ReadOnly Property HasChildren() As Boolean Implements IHierarchyData.HasChildren
            Get
                If GetType(DirectoryInfo) Is fileSystemObject.GetType() Then
                    Dim temp As DirectoryInfo = CType(fileSystemObject, DirectoryInfo)
                    Return temp.GetFileSystemInfos().Length > 0
                Else
                    Return False
                End If
            End Get
        End Property

        Public Overridable ReadOnly Property Path() As String Implements IHierarchyData.Path
            Get
                Return fileSystemObject.ToString()
            End Get
        End Property

        Public Overridable ReadOnly Property Item() As Object Implements IHierarchyData.Item
            Get
                Return fileSystemObject
            End Get
        End Property

        Public Overridable ReadOnly Property Type() As String Implements IHierarchyData.Type
            Get
                Return "FileSystemData"
            End Get
        End Property

        Public Overridable Function GetChildren() As IHierarchicalEnumerable Implements IHierarchyData.GetChildren
            Dim children As New FileSystemHierarchicalEnumerable()

            If GetType(DirectoryInfo) Is fileSystemObject.GetType() Then
                Dim temp As DirectoryInfo = CType(fileSystemObject, DirectoryInfo)
                Dim fsi As FileSystemInfo
                For Each fsi In temp.GetFileSystemInfos()
                    children.Add(New FileSystemHierarchyData(fsi))
                Next fsi
            End If
            Return children
        End Function


        Public Overridable Function GetParent() As IHierarchyData Implements IHierarchyData.GetParent
            Dim parentContainer As New FileSystemHierarchicalEnumerable()

            If GetType(DirectoryInfo) Is fileSystemObject.GetType() Then
                Dim temp As DirectoryInfo = CType(fileSystemObject, DirectoryInfo)
                Return New FileSystemHierarchyData(temp.Parent)
            ElseIf GetType(FileInfo) Is fileSystemObject.GetType() Then
                Dim temp As FileInfo = CType(fileSystemObject, FileInfo)
                Return New FileSystemHierarchyData(temp.Directory)
            End If

            Return Nothing
        End Function
    End Class
End Namespace