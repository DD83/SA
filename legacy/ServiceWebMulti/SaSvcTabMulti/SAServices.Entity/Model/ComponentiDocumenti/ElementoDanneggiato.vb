Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.ComponentiDocumenti
    <DataContract()> _
     <Serializable()> _
    Public Class ElementoDanneggiato
        Inherits EntityBase
        <DataMember()>
        Public Property IDElementoDanneggiatoSA As Integer?
        <DataMember()>
        Public Property IDVeicoloTrasparenza As Integer?
        <DataMember()>
        Public Property CodiceElemento As String
        <DataMember()>
        Public Property GradoDanno As String
        <DataMember()>
        Public Property IDGradoDanno As Integer
    End Class
End Namespace
