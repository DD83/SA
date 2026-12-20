Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Response.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class ServiceTrasparenzaGetResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property Trasparenza As Entity.Model.Documenti.ModuloTrasparenza
    End Class
End Namespace
