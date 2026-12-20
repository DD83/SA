Imports SAServices.Entity.Model.Security
Imports SaServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Namespace Response.Utente
    <DataContract()> _
         <Serializable()> _
    Public Class UtenteLoginResponse
        Inherits ResponseBase
        Public Sub New()
            Me.AuthorizationToken = New AuthorizationToken
        End Sub
        <DataMember()>
        Public Property AuthorizationToken() As AuthorizationToken
    End Class
End Namespace
