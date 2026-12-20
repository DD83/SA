Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class Modello
        Inherits EntityBase
        <DataMember()>
        Public Property IDModello As Integer?
        <DataMember()>
        Public Property IDMarca As Integer?
        <DataMember()>
        Public Property Descrizione As String
    End Class
End Namespace
