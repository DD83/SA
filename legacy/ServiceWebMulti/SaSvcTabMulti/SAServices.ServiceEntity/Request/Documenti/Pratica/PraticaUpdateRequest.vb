Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Pratica
    <DataContract()> _
         <Serializable()> _
    Public Class PraticaUpdateRequest
        Inherits RequestBase
        <DataMember()>
        Public Property Pratica As Entity.Model.Documenti.Pratica
    End Class
End Namespace