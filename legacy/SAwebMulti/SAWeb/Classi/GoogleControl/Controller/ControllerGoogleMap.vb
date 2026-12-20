Imports SAWeb.Entity
Imports System.Runtime.Serialization

Namespace Controllo

    <DataContract()> _
    <Serializable()> _
    Public Class ControllerGoogleMap
        <DataMember()>
        Public Property MarkList As New List(Of GoogleMarker)
        <DataMember()>
        Public Property Center As GoogleMarker
        <DataMember()>
        Public Property Zoom As Integer?
        <DataMember()>
        Public Property MapTypeId As MapType
        <DataMember()>
        Public Property SouthWest As GoogleMarker
        <DataMember()>
        Public Property NorthEast As GoogleMarker

        Public Enum MapType
            ROADMAP = 0
            SATELLITE = 1
            HYBRID = 2
            TERRAIN = 3
        End Enum
    End Class
End Namespace
