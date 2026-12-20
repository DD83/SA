
Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model
    <DataContract()> _
    <Serializable()> _
    Public Class Utente
        Inherits EntityBase
        <DataMember()>
        Public Property IdUtente() As Integer?
        <DataMember()>
        Public Property Persona() As Persona
        <DataMember()>
        Public Property CredenzialiAccesso() As CredenzialiAccesso

        Public Sub New()
            Me.Persona = New Persona
            Me.CredenzialiAccesso = New CredenzialiAccesso
        End Sub
    End Class
End Namespace
