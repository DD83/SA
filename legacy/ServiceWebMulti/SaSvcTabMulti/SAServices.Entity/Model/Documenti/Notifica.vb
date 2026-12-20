Imports SAServices.Entity.Base
Imports SAServices.Entity.Model.Anagrafica
Imports System.Runtime.Serialization
Imports SAServices.Entity.Model.ComponentiDocumenti

Namespace Model.Documenti
    <DataContract()> _
         <Serializable()> _
    Public Class Notificad
        Inherits EntityBase
        <DataMember()>
        Public Property IDDatiDocumento As Integer?
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property Indirizzo As String
        <DataMember()>
        Public Property TipoDocumento As String
    End Class
End Namespace
