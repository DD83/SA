Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class TipoVeicolo
        Inherits EntityBase
        <DataMember()>
        Public Property Descrizione As String
        <DataMember()>
        Public Property Codice As String
        <DataMember()>
        Public Property IDTipoVeicolo As Integer?
    End Class
End Namespace
