Imports SAServices.Entity.Model.Security
Imports SAServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Imports SAApplication.Oggetti.Supporto

Namespace Response.Notifiche
    <DataContract()> _
         <Serializable()> _
    Public Class NotificaGetNumberResponse
        Inherits ResponseBase

        <DataMember()>
        Public Property NumeroNotifiche As Integer?
    End Class
End Namespace
