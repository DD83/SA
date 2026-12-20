Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class GradoDanno
        Inherits EntityBase
        <DataMember()>
        Public Property DescrizioneGradoDanno As String
    End Class
End Namespace
