Imports SaServices.ServiceEntity.Base
Imports System.Runtime.Serialization
Namespace Request.Notifiche
    <DataContract()> _
    <Serializable()> _
    Public Class NotificaPresaInCaricoRequest
        Inherits RequestBase

        Public Property IDNotifica As Integer?
        Public Property IdentificativoTablet As String
        Public Property TipoModulo As String
    End Class
End Namespace
