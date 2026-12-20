Imports SAServices.Entity.Base
Imports SAServices.Entity.Model.Anagrafica
Imports System.Runtime.Serialization
Imports SAServices.Entity.Model.ComponentiDocumenti
Namespace Model.Documenti
    <DataContract()> _
         <Serializable()> _
    Public Class ModuloBase
        Inherits EntityBase
        <DataMember()>
        Public Property Protocollo As String
        <DataMember()>
        Public Property DataArrivo As Date?
        <DataMember()>
        Public Property IDUtenteChiamante As Integer?
        <DataMember()>
        Public Property TipoChiamante As String
        <DataMember()>
        Public Property DenominazioneChiamante As String
        <DataMember()>
        Public Property IDUtenteModifica As Integer?
        <DataMember()>
        Public Property DataModifica As Date?
        <DataMember()>
        Public Property Latitudine As Double?
        <DataMember()>
        Public Property Longitudine As Double?
        <DataMember()>
        Public Property NumeroFoto As Integer?
        <DataMember()>
        Public Property ComuneIncidente As String
        <DataMember()>
        Public Property ProvinciaIncidente As String
        <DataMember()>
        Public Property IndirizzoIncidente As String
        <DataMember()>
        Public Property CompilatoreModulo As String
        <DataMember()>
        Public Property IDVeicoloFornitore As Integer?
        <DataMember()>
        Public Property IndirizzoChiamante As String
        <DataMember()>
        Public Property CorpoInLoco As String
        <DataMember()>
        Public Property LatRilevamento As Decimal?
        <DataMember()>
        Public Property LngRilevamento As Decimal?
        <DataMember()>
        Public Property Note As String
        <DataMember()>
        Public Property Annullare As Boolean?
        <DataMember()>
        Public Property Versione As String
    End Class
End Namespace
