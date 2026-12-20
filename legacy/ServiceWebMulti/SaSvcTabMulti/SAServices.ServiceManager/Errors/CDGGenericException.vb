Namespace Errors
    Public Class CDGGenericException
        Inherits Exception
        Public Sub New()
            Me.ErrorCode = ErrorCodes.GENERIC_ERROR
            Me.Severity = ErrorSeverity.HIGH
        End Sub
        Public Sub New(ByVal _ErrorCode As Integer, ByVal _Message As String)
            MyBase.New(_Message)
            Me.ErrorCode = _ErrorCode
            Me.Severity = ErrorSeverity.HIGH
        End Sub
        Public Sub New(ByVal _ErrorCode As Integer, ByVal _Message As String, ByVal _Severity As Integer)
            MyBase.New(_Message)
            Me.ErrorCode = _ErrorCode
            Me.Severity = _Severity
        End Sub
        Public Sub New(ByVal _Message As String)
            MyBase.New(_Message)
        End Sub
        Public Property ErrorCode() As Integer
        Public Property Severity() As Integer
        'Public Property ErrorDescription() As String
        Public Enum ErrorCodes
            NOT_FOUND = 101
            MISALIGNED_SECURITYTOKEN = 102
            GENERIC_ERROR = 103
            CONNECTION_ERROR = 104
            SQL_ERROR = 105
            OUT_OF_BOUND = 106
            PERMISSION_ERROR = 107
            IRREGULAR_PROPERTY = 108
            REQUIRED_PROPERTY = 109
            CAST = 110
            EXPIRED_TOKEN = 111
        End Enum
        Public Enum ErrorSeverity
            HIGH = 1001
            MEDIUM = 1002
            LOW = 1003
        End Enum
    End Class
End Namespace
