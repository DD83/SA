Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class Assicurazione
        Inherits EntityBase
        <DataMember()>
        Public Property IDAssicurazione As Integer?
        <DataMember()>
        Public Property Descrizione As String
    End Class
End Namespace