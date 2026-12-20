Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class TrasparenzaUpdateRequest
        Inherits RequestBase
        <DataMember()>
        Public Property Trasparenza As Entity.Model.Documenti.Trasparenza
    End Class
End Namespace