Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Response.Documenti.Pratica
    <DataContract()> _
         <Serializable()> _
    Public Class PraticaGetResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property Pratica As Entity.Model.Documenti.Pratica
    End Class
End Namespace
