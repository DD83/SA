Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Namespace Model.Anagrafica
    <DataContract()> _
     <Serializable()> _
    Public Class Veicolo
        Inherits EntityBase
        Public Sub New()
            TipoMezzo = New TipoVeicolo
        End Sub
        <DataMember()>
        Public Property TipoMezzo As TipoVeicolo
        <DataMember()>
        Public Property IDVeicoloSA As Integer?
        <DataMember()>
        Public Property IDDatiDocumento As Integer?
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property IdModello As Integer?
        <DataMember()>
        Public Property Modello As String
        <DataMember()>
        Public Property Marca As String
        <DataMember()>
        Public Property IdMarca As Integer
        <DataMember()>
        Public Property Targa As String
        <DataMember()>
        Public Property IDAssicurazione As Integer?
        <DataMember()>
        Public Property Assicurazione As String
        <DataMember()>
        Public Property VeicoloInSosta As Boolean?
        <DataMember()>
        Public Property ForseCAI As Boolean?
    End Class
End Namespace