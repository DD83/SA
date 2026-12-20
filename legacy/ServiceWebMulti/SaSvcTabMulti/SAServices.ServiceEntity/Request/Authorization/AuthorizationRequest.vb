Imports SaServices.Entity.Model.Security
Imports SaServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Namespace Request.Authorization
    <DataContract()> _
    <Serializable()> _
    Public Class AuthorizationRequest
        Inherits RequestBase
        <DataMember()>
        Public Property IDCommittente As Integer?

    End Class
End Namespace
