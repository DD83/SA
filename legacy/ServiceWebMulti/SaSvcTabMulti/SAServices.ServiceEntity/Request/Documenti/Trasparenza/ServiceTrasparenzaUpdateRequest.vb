Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class ServiceTrasparenzaUpdateRequest
        Inherits RequestBase
        <DataMember()>
        Public Property ModuloTrasparenza As Entity.Model.Documenti.ModuloTrasparenza
    End Class
End Namespace