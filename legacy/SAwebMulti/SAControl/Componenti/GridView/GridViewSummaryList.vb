
Namespace Componenti
    Public Class GridViewSummaryList
        Inherits List(Of GridViewSummary)
        Default Public ReadOnly Property Item(name As String) As GridViewSummary
            Get
                Return Me.FindSummaryByColumn(name)
            End Get
        End Property

        Public Function FindSummaryByColumn(columnName As String) As GridViewSummary
            For Each s As GridViewSummary In Me
                If s.Column.ToLower() = columnName.ToLower() Then
                    Return s
                End If
            Next

            Return Nothing
        End Function

    End Class
End Namespace
