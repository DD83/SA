Imports SAServices.Entity.Base
Imports SAServices.Entity.Model.Anagrafica
Imports System.Runtime.Serialization
Imports SAServices.Entity.Model.ComponentiDocumenti

Namespace Model.Documenti
    <DataContract()> _
    <Serializable()> _
    Public Class ModuloTrasparenza
        Inherits ModuloBase
        
        <DataMember()>
        Public Property IDDatiDocumento As Integer?
        <DataMember()>
        Public Property Stato As String
        <DataMember()>
        Public Property CodiceStato As String
        <DataMember()>
        Public Property DataIncidente As DateTime?
        <DataMember()>
        Public Property AccelerazioneMassima As Decimal?
        <DataMember()>
        Public Property TipoStrada As String
        <DataMember()>
        Public Property PertinenzeDanneggiate As Boolean?
       
        <DataMember()>
        Public Property ListaVeicoliTrasparenza As List(Of VeicoloTrasparenza)
        <DataMember()>
        Public Property PresenzaTestimoni As Boolean?
        <DataMember()>
        Public Property NumeroTestimoni As Integer?
        <DataMember()>
        Public Property PresenzaTestimoniRiferita As Boolean?
        <DataMember()>
        Public Property PresenzaTestimoniVerificata As Boolean?
        <DataMember()>
        Public Property PresenzaFeriti As Boolean?
        <DataMember()>
        Public Property NumeroFeriti As Integer?
        <DataMember()>
        Public Property PresenzaPedoni As Boolean?
        <DataMember()>
        Public Property NumeroPedoni As Integer?
        <DataMember()>
        Public Property CAI As Boolean?
        <DataMember()>
        Public Property Meteo As String
        <DataMember()>
        Public Property FondoStradale As String
        <DataMember()>
        Public Property NumeroMorti As Integer?
        <DataMember()>
        Public Property Morti As Boolean?
        <DataMember()>
        Public Property GravitaIncidente As String
        <DataMember()>
        Public Property Pedoni As Boolean?
        <DataMember()>
        Public Property Feriti As Boolean?
        <DataMember()>
        Public Property DenominazioneOperatore As String
        
        <DataMember()>
        Public Property IDFondoStradale As Integer?
        <DataMember()>
        Public Property IDMeteo As Integer?
        <DataMember()>
        Public Property IDGravitaIncidente As Integer?
        <DataMember()>
        Public Property NoFotoCorpo As Boolean?
        <DataMember()>
        Public Property NoFotoCittadino As Boolean?

    End Class
End Namespace

