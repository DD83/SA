Imports SaServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Namespace Request.Utente
    <DataContract()> _
    <Serializable()> _
    Public Class UtenteLoginRequest
        Inherits RequestBase
        <DataMember(IsRequired:=True)>
        Public Property Username() As String

        <DataMember(IsRequired:=True)>
        Public Property Password() As String

    End Class
End Namespace
