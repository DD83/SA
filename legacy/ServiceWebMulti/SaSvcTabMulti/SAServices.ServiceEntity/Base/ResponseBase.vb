Imports SaServices.ServiceEntity.Response
Imports SAServices.Entity.Model.Security
Imports System.Runtime.Serialization
Namespace Base
    <DataContract()> _
    <Serializable()> _
    Public MustInherit Class ResponseBase
        <DataMember()>
        Public Property FormErrors() As Collections.Generic.List(Of FormError)
        <DataMember()>
        Public Property [Error]() As [Error]
        <DataMember()>
        Public Property IsSuccess() As Boolean
            Get
                Return ([Error] Is Nothing AndAlso (FormErrors Is Nothing OrElse FormErrors.Count = 0))
            End Get
            Set(ByVal value As Boolean)
            End Set

        End Property
        <DataMember()>
        Public Property IsError() As Boolean
            Get
                Return Not IsSuccess
            End Get
            Set(ByVal value As Boolean)
            End Set
        End Property
    End Class
End Namespace
