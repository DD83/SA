Namespace Errors
    Public Class NotFoundException
        Inherits CDGGenericException
        Public Sub New()
            Me.ErrorCode = CDGGenericException.ErrorCodes.NOT_FOUND
        End Sub
        Public Sub New(ByVal _Message As String)
            MyBase.New(_Message)
            Me.ErrorCode = CDGGenericException.ErrorCodes.NOT_FOUND
        End Sub
    End Class
End Namespace
