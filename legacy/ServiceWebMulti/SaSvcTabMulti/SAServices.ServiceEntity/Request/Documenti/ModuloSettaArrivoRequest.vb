Imports SaServices.ServiceEntity.Base
Imports SaServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Namespace Request.Documenti
    <DataContract()> _
         <Serializable()> _
    Public Class ModuloSettaArrivoRequest
        Inherits RequestBase
        <DataMember()>
        Public Property IDTrasparenza As Integer?
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property DataArrivo As DateTime?
        <DataMember()>
        Public Property Longitudine As Decimal?
        <DataMember()>
        Public Property Latitudine As Decimal?
    End Class
End Namespace