Imports SaServices.Entity.Model.Security
Imports System.Runtime.Serialization
Namespace Base
    <DataContract()> _
        <Serializable()> _
    Public Class RequestBase
        Public Sub New()
            'Me.AuthorizationToken = New AuthorizationToken
        End Sub
        <DataMember()>
         Public Property AuthorizationToken() As AuthorizationToken
    End Class
End Namespace
