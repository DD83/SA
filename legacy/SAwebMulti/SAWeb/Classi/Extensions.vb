Imports System.Runtime.CompilerServices

<Extension()> _
Public Module Extensions

    <Extension()> _
    Public Function GetValue(Of T)(ByVal viewState As StateBag, ByVal propertyName As String, ByVal defaultValue As T) As T
        Return DirectCast(If(viewState(propertyName), defaultValue), T)
    End Function

    <Extension()> _
    Public Sub SetValue(Of T)(ByVal viewState As StateBag, ByVal propertyName As String, ByVal value As T)
        viewState(propertyName) = value
    End Sub

End Module

