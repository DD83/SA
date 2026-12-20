Imports SAServices.ServiceEntity.Base
Imports SAServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti.Trasparenza
    <DataContract()> _
    Public Class ServiceTrasparenzaTrasferimentoAllegatiRequest
        Inherits RequestBase
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property TipoModulo As String
        <DataMember()>
        Public Property NomeFile As String
        <DataMember()>
        Public Property FotoBase64 As String
    End Class
End Namespace