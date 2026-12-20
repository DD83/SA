Imports SAServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Imports SAServices.Entity.Model.Security
Namespace Response.Authorization
    <Serializable()> _
     <DataContract()> _
    Public Class AuthenticationResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property AuthorizationToken As New AuthorizationToken

    End Class
End Namespace
