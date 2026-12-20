Imports System
Imports System.Web.DynamicData
Imports System.Web.UI.WebControls
Imports System.Web
Imports System.Web.Compilation
Imports System.Linq

Namespace DynamicData
    Public Interface ISelectionChangedAware
        Event SelectionChanged As EventHandler
    End Interface

    Public Class DelegatingFilter
        Inherits FilterUserControlBase
        Implements ISelectionChangedAware
        Implements IControlParameterTarget

        Public Event SelectionChanged As EventHandler Implements ISelectionChangedAware.SelectionChanged

        Private child As FilterUserControlBase

        Public Overloads Overrides ReadOnly Property SelectedValue() As String
            Get
                Return child.SelectedValue
            End Get
        End Property

        Public Overloads Overrides ReadOnly Property SelectedDataKey() As DataKey
            Get
                Return child.SelectedDataKey
            End Get
        End Property

        Public ReadOnly Property SelectedEnum() As Object
            Get
                Dim value As String = SelectedValue
                Return If([String].IsNullOrEmpty(value), Nothing, [Enum].Parse(Column.ColumnType, value, False))
            End Get
        End Property

        Protected Sub Page_Init(ByVal sender As Object, ByVal e As EventArgs)
            child = FilterFactory.Instance.GetFilterControl(Me.Column)
            child.TableName = Me.TableName
            child.DataField = Me.DataField
            child.ContextTypeName = Me.ContextTypeName

            Controls.Add(child)
        End Sub

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
            Dim c = TryCast(child, ISelectionChangedAware)
            If c IsNot Nothing Then
                AddHandler c.SelectionChanged, AddressOf DelegatingFilter_SelectionChanged
            End If
        End Sub

        Private Sub DelegatingFilter_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs)
            RaiseEvent SelectionChanged(sender, e)
        End Sub

        Public Class FilterFactory
            Shared Sub New()
                Instance = New FilterFactory()
            End Sub

            Private Shared _Instance As FilterFactory
            Public Shared Property Instance() As FilterFactory
                Get
                    Return _Instance
                End Get
                Private Set(ByVal value As FilterFactory)
                    _Instance = value
                End Set
            End Property

            Public ReadOnly Property FilterFolderVirtualPath() As String
                Get
                    Return "~/DynamicData/Filters/"
                End Get
            End Property

            Public Overridable Function GetFilterControl(ByVal column As MetaColumn) As FilterUserControlBase
                If column Is Nothing Then
                    Throw New ArgumentNullException("column")
                End If

                Dim filterTemplatePath As String = Nothing

                Dim filterControlName As String = "Default"

                Dim filterAttribute As FilterAttribute = column.Attributes.OfType(Of FilterAttribute)().FirstOrDefault()
                If filterAttribute IsNot Nothing Then
                    If Not filterAttribute.Enabled Then
                        Throw New InvalidOperationException([String].Format("The column '{0}' has a disabled filter", column.Name))
                    End If

                    If Not [String].IsNullOrEmpty(filterAttribute.FilterControl) Then
                        filterControlName = filterAttribute.FilterControl
                    End If
                End If

                filterTemplatePath = VirtualPathUtility.Combine(FilterFolderVirtualPath, filterControlName & ".ascx")

                Dim filter = DirectCast(BuildManager.CreateInstanceFromVirtualPath(filterTemplatePath, GetType(FilterUserControlBase)), FilterUserControlBase)

                Return filter
            End Function
        End Class

#Region "IControlParameterTarget Members"

        Private ReadOnly Property FilteredColumn() As MetaColumn Implements IControlParameterTarget.FilteredColumn
            Get
                Return DirectCast(child, IControlParameterTarget).FilteredColumn
            End Get
        End Property

        Private Function GetPropertyNameExpression(ByVal columnName As String) As String Implements IControlParameterTarget.GetPropertyNameExpression
            Return If(Column.ColumnType.IsEnum, "SelectedEnum", DirectCast(child, IControlParameterTarget).GetPropertyNameExpression(columnName))
        End Function

        Private ReadOnly Property Table() As MetaTable Implements IControlParameterTarget.Table
            Get
                Return DirectCast(child, IControlParameterTarget).Table
            End Get
        End Property

#End Region


    End Class
End Namespace
