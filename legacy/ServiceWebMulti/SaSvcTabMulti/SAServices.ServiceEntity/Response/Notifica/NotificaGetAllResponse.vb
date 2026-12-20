Imports SAServices.Entity.Model.Security
Imports SAServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Imports SAApplication.Oggetti.Supporto

Namespace Response.Notifiche
    <DataContract()> _
         <Serializable()> _
    Public Class NotificaGetAllResponse
        Inherits ResponseBase

        <DataMember()>
        Public Property ListaNotifica() As List(Of SAApplication.Oggetti.Supporto.Notifica)
    End Class
End Namespace
