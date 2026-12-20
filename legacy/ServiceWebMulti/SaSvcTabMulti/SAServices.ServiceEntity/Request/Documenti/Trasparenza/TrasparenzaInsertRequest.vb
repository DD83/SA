Imports SAServices.ServiceEntity.Base
Imports SAServices.Entity.Model.Documenti
Imports System.Runtime.Serialization


Namespace Request.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class TrasparenzaInsertRequest
        Inherits RequestBase

        <DataMember()>
        Public Property CodiceScatola As String
        <DataMember()>
        Public Property DataIncidente As DateTime?
        <DataMember()>
        Public Property AccelerazioneMassima As Decimal?
        <DataMember()>
        Public Property Latitudine As Decimal?
        <DataMember()>
        Public Property Longitudine As Decimal?
        <DataMember()>
        Public Property Indirizzo As String
        <DataMember()>
        Public Property CodicePostale As String
        <DataMember()>
        Public Property Provincia As String
        <DataMember()>
        Public Property Comune As String
        <DataMember()>
        Public Property TipoStrada As String

    End Class
End Namespace