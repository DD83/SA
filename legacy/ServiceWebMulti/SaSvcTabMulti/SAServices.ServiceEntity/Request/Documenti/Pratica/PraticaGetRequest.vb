Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Pratica
    <DataContract()> _
         <Serializable()> _
    Public Class PraticaGetRequest
        Inherits RequestBase
        <DataMember()>
        Public Property IDPratica As Integer?
    End Class
End Namespace