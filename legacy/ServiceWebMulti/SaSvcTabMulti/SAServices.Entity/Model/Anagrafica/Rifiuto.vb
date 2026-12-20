Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class Rifiuto
        Inherits EntityBase
        <DataMember()>
        Public Property IDRifiuto As Integer?
        <DataMember()>
        Public Property DescrizioneRifiuto As String
        <DataMember()>
        Public Property Quantita As Decimal?
    End Class
End Namespace
