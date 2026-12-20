Imports System.Runtime.Serialization
Namespace Response
    <DataContract()> _
         <Serializable()> _
    Public Class FormError
        Public Sub New()

        End Sub
        Public Sub New(ByVal _Description As String)
            Me.ErrorCode = EorrCodes.REQUIRED_FIELD
            Me.ErrorDescription = _Description
        End Sub
        Public Sub New(ByVal _Code As Integer, ByVal _Description As String, ByVal _Severity As Integer)
            Me.ErrorCode = _Code
            Me.ErrorDescription = _Description
            Me.Severity = _Severity
        End Sub
        <DataMember()> _
        Public Property ErrorCode() As Integer

        <DataMember()> _
        Public Property Severity() As Integer

        <DataMember()> _
        Public Property ErrorDescription() As String
        Public Enum EorrCodes
            REQUIRED_FIELD = 201
            IRREGULAR_FIELD = 202
            GENERIC_ERROR = 203
            DUPLICATE_ERROR = 204
            CONCURRENCY_ERROR = 205
        End Enum
        Public Enum EorrSeverity
            FORM_ERROR = 2001
            WARNING = 2002
        End Enum
    End Class
End Namespace
