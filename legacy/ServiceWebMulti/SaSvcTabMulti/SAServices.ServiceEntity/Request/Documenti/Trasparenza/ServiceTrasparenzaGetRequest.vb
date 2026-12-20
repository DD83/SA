Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class ServiceTrasparenzaGetRequest
        Inherits RequestBase
        <DataMember()>
        Public Property IDTrasparenza As Integer?
        <DataMember()>
        Public Property Protocollo As String
    End Class
End Namespace