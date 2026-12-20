Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class Allegato
        Inherits EntityBase
        <DataMember()>
        Public Property Bytes As Byte()
        <DataMember()>
        Public Property NomeFile As String
    End Class
End Namespace
