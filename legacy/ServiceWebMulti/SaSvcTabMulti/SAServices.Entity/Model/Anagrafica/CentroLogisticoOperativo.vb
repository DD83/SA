Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class CentroLogisticoOperativo
        Inherits EntityBase
        <DataMember()>
        Public Property IDCLOSA As Integer?
        <DataMember()>
        Public Property IdClo As Integer?
        <DataMember()>
        Public Property IDDatiDocumento As Integer?
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property DataChiamata As DateTime?
        <DataMember()>
        Public Property Principale As Boolean?


    End Class
End Namespace