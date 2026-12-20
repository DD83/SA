Namespace Errors
    Public Class AuthorizationException
        Inherits CDGGenericException
        Public Sub New()
            Me.ErrorCode = CDGGenericException.ErrorCodes.MISALIGNED_SECURITYTOKEN
        End Sub
        Public Sub New(ByVal _Message As String)
            MyBase.New(_Message)
            Me.ErrorCode = CDGGenericException.ErrorCodes.MISALIGNED_SECURITYTOKEN
        End Sub
    End Class
End Namespace
