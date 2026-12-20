Imports SaServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Namespace Request.Notifiche
    <DataContract()> _
    <Serializable()> _
    Public Class NotificaAnnullaPresaInCaricoRequest
        Inherits RequestBase

        Public Property Protocollo As String
    End Class
End Namespace
