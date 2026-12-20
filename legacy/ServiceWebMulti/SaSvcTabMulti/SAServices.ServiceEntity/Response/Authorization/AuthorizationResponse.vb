Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Security
Imports System.Runtime.Serialization
Namespace Response.Authorization
    <DataContract()> _
         <Serializable()> _
    Public Class AuthorizationResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property AuthorizationToken() As AuthorizationToken
    End Class
End Namespace
