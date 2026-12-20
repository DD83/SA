Imports System.Collections.Generic
Imports System.Linq
Imports System.Web.DynamicData
Imports System.Web.UI.WebControls

Namespace DynamicData
    Public Class AdvancedFilterRepeater
        Inherits FilterRepeater

        Protected Overloads Overrides Function GetFilteredColumns() As IEnumerable(Of MetaColumn)
            ' sort the filters by their filter order as specified in FilterAttribute. 
            Return Table.Columns.Where(Function(c) IsFilterableColumn(c)).OrderBy(Function(column) FilterOrdering(column))
        End Function

        Protected Function IsFilterableColumn(ByVal column As MetaColumn) As Boolean
            ' don't filter custom properties by default 
            If column.IsCustomProperty Then
                Return False
            End If

            ' honor FilterAttribute.Enabled value, if present 
            Dim filterAttribute = column.Attributes.OfType(Of FilterAttribute)().FirstOrDefault()
            If filterAttribute IsNot Nothing Then
                Return filterAttribute.Enabled
            End If

            ' always filter FK columns and bools 
            If TypeOf column Is MetaForeignKeyColumn Then
                Return True
            End If
            If column.ColumnType Is GetType(Boolean) Then
                Return True
            End If

            Return False
        End Function

        Private Function FilterOrdering(ByVal column As MetaColumn) As FilterAttribute
            Return column.Attributes.OfType(Of FilterAttribute)().DefaultIfEmpty(FilterAttribute.[Default]).First()
        End Function
    End Class
End Namespace


