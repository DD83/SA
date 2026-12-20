Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Security
    <DataContract()> _
    <Serializable()> _
    Public Class AuthorizationToken
        Inherits EntityBase
        'IdDominio,IdCommittente,Idutente,IP,TimeStamp
        <DataMember()>
        Public Property SecurityToken As String
        <DataMember()>
        Public Property IDUtente As Integer?
        <DataMember()>
        Public Property OperatoreMilano As Boolean
    End Class
End Namespace