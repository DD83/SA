Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class Marca
        Inherits EntityBase
        <DataMember()>
        Public Property IDMarca As Integer?
        <DataMember()>
        Public Property Descrizione As String
    End Class
End Namespace
