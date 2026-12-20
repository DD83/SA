Imports SAServices.ServiceEntity.Base
Imports SAServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Trasparenza
    <DataContract()> _
    Public Class TrasparenzaTrasferimentoAllegatiRequest
        Inherits RequestBase
        <DataMember()>
        Public Property Protocollo As String
    End Class
End Namespace