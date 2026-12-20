Imports SAServices.Entity.Base
Imports SAServices.Entity.Model.Anagrafica
Imports System.Runtime.Serialization
Namespace Model.Documenti
    <DataContract()> _
         <Serializable()> _
    Public Class Pratica
        Inherits ModuloBase
        <DataMember()>
        Public Property ListaVeicoli As List(Of Veicolo)
        <DataMember()>
        Public Property DataIncidente As Date?
        <DataMember()>
        Public Property DataTermine As Date?
        <DataMember()>
        Public Property LatTermine As Double?
        <DataMember()>
        Public Property LngTermine As Double?
        <DataMember()>
        Public Property IDMeteo As Integer?
        <DataMember()>
        Public Property Meteo As String
        <DataMember()>
        Public Property FondoStradale As String
        <DataMember()>
        Public Property IDFondoStradale As Integer?
        <DataMember()>
        Public Property FotoNonPermesse As Boolean?
        <DataMember()>
        Public Property rifiutiPericolosi As List(Of Rifiuto)
        <DataMember()>
        Public Property rifiutiNonPericolosi As List(Of Rifiuto)
        <DataMember()>
        Public Property Chiazza As Decimal?
        <DataMember()>
        Public Property Striscia As Decimal?
        <DataMember()>
        Public Property Detriti As Decimal?
        <DataMember()>
        Public Property LiquidiUsati As Decimal?
        <DataMember()>
        Public Property VeicoliIgnoti As Boolean?
        <DataMember()>
        Public Property VeicoliNonPresenti As Boolean?
        <DataMember()>
        Public Property ComuneCorpoInLoco As String
        <DataMember()>
        Public Property ComuneCorpoVerbaleIntegrale As String
        <DataMember()>
        Public Property CorpoVerbaleIntegrale As String
        <DataMember()>
        Public Property IDCasualitaIncidente As Integer

    End Class
End Namespace
