Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Web.DynamicData
Imports System.Web.UI.WebControls

Namespace DynamicData
    Public Class AdvancedFieldTemplateFactory
        Inherits FieldTemplateFactory
        Private Const EnumerationField As String = "Enumeration"

        Public Overloads Overrides Function GetFieldTemplateVirtualPath(ByVal column As MetaColumn, ByVal mode As DataBoundControlMode, ByVal uiHint As String) As String

            ' make sure we don't override a custom UIHint 
            If [String].IsNullOrEmpty(uiHint) Then
                If column.ColumnType.IsEnum Then
                    uiHint = EnumerationField
                End If
            End If

            Return MyBase.GetFieldTemplateVirtualPath(column, mode, uiHint)
        End Function
    End Class
End Namespace


