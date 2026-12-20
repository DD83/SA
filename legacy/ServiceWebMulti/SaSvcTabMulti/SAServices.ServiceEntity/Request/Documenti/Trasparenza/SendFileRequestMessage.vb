Imports System.Runtime.Serialization
Imports System.IO
Imports System.ServiceModel

Namespace Request.Documenti.Trasparenza
    Public Class SendFileRequestMessage
        <MessageHeader(MustUnderstand:=True)>
        Public Property FileInfo As FileTransferInfo

        <MessageBodyMember(Order:=1)>
        Public FileData As Stream
    End Class


    <DataContract()>
    Public Class FileTransferInfo

        <DataMember(Order:=1, IsRequired:=True)>
        Public Property FileName As String

        <DataMember(Order:=2, IsRequired:=True)>
        Public Property Protocollo As String

        <DataMember(Order:=3, IsRequired:=True)>
        Public Property TipoModulo As String

        <DataMember(Order:=4, IsRequired:=True)>
        Public Property Checksum As Byte()
        <DataMember(Order:=5, IsRequired:=True)>
        Public Property SecurityToken As String
    End Class
End Namespace
