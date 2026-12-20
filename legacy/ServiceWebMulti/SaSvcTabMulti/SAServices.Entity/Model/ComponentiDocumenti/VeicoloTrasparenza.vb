Imports SAServices.Entity.Base
Imports System.Runtime.Serialization
Imports SAServices.Entity.Model.Anagrafica

Namespace Model.ComponentiDocumenti
    <DataContract()> _
     <Serializable()> _
    Public Class VeicoloTrasparenza
        Inherits EntityBase
        Public Sub New()
            ListaElementiDanneggiati = New List(Of ElementoDanneggiato)

        End Sub

        <DataMember()>
        Public Property IDVeicoloTrasparenzaSA As Integer?
        <DataMember()>
        Public Property IDDatiDocumento As Integer?
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property Veicolo As Veicolo
        <DataMember()>
        Public Property ListaElementiDanneggiati As List(Of ElementoDanneggiato)
        <DataMember()>
        Public Property NumeroOccupanti As Integer?
        <DataMember()>
        Public Property NumeroOccupantiRiferito As Boolean?
        <DataMember()>
        Public Property NumeroOccupantiVerificato As Boolean?
        <DataMember()>
        Public Property AirBagEsplosi As Boolean?

        <DataMember()>
        Public Property TrasportoCarroattrezzi As Boolean?


    End Class
End Namespace
