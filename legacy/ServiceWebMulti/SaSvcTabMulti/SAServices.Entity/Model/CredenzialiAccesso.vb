Imports System.Collections.Generic
Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model
    <DataContract()> _
    <Serializable()> _
    Public Class CredenzialiAccesso
        Inherits EntityBase
        <DataMember()>
        Public Property Username() As String
        <DataMember()>
        Public Property Password() As String
        <DataMember()>
        Public Property ConfermaPassword() As String
        <DataMember()>
        Public Property DataInizioAttivita() As DateTime?
        <DataMember()>
        Public Property DataFineAttivita() As DateTime?

    End Class

End Namespace
