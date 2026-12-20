Imports System.Runtime.Serialization

Namespace Response
    <DataContract()> _
         <Serializable()> _
    Public Class [Error]
        <DataMember()> _
        Public Property ErrorCode() As Integer

        <DataMember()> _
        Public Property Severity() As Integer

        <DataMember()> _
        Public Property ErrorDescription() As String
        Public Enum EorrCodes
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
        Public Enum EorrSeverity
            HIGH = 1001
            MEDIUM = 1002
            LOW = 1003
        End Enum
    End Class
End Namespace
