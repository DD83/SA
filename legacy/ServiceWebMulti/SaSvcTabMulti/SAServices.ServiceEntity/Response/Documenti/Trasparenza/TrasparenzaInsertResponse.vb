Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Response.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class TrasparenzaInsertResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property Protocollo As String
    End Class
End Namespace
