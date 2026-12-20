Imports SAServices.Entity.Model.Security
Imports SAServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Imports SAApplication.Oggetti.Supporto
Imports SAServices.Entity.Model.Documenti
Imports SAServices.Entity.Base

Namespace Response.Notifiche
    <DataContract()> _
         <Serializable()> _
    Public Class NotificaPresaInCaricoResponse
        Inherits ResponseBase
        Public Property Modulo As ModuloTrasparenza

    End Class
End Namespace
