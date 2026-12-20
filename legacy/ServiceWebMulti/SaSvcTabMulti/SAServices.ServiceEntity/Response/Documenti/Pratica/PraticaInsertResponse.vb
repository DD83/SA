Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Response.Documenti.Pratica
    <DataContract()> _
         <Serializable()> _
    Public Class PraticaInsertResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property Numero As String
    End Class
End Namespace
