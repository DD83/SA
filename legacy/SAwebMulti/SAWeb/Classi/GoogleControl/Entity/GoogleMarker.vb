Imports System.Runtime.Serialization

Namespace Entity

    <DataContract()> _
    <Serializable()> _
    Public Class GoogleMarker

        'Definizione proprietà oggetto Mark
        <DataMember()>
        Public Property ID As Integer?
        <DataMember()>
        Public Property Longitudine As Double?
        <DataMember()>
        Public Property Latitudine As Double?
        <DataMember()>
        Public Property Nome As String
        <DataMember()>
        Public Property Indirizzo As String
        <DataMember()>
        Public Property Icona As String
        <DataMember()>
        Public Property Icona_Ombra As String
        <DataMember()>
        Public Property Info_Test As String
        <DataMember()>
        Public Property Circolato As Boolean
        <DataMember()>
        Public Property RaggioCircolo As Integer
        <DataMember()>
        Public Property Zoom As Boolean
        <DataMember()>
        Public Property StreetView As Boolean

    End Class
End Namespace