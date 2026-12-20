Imports SAServices.ServiceEntity.Base
Imports SAServices.Entity.Model.Security
Imports System.Runtime.Serialization
Imports SAServices.Entity.Model.Anagrafica

Namespace Response.Anagrafica
    <DataContract()> _
<Serializable()> _
    Public Class GetAllAnagraficaResponse
        Inherits ResponseBase
        <DataMember()>
        Public Property ListaAssicurazioni As List(Of Assicurazione)

        <DataMember()>
        Public Property ListaModelli As List(Of Modello)

        <DataMember()>
        Public Property ListaMarche As List(Of Marca)

        <DataMember()>
        Public Property ListaTipiVeicoli As List(Of TipoVeicolo)

        <DataMember()>
        Public Property ListaGradiDanno As List(Of GradoDanno)

        <DataMember()>
        Public Property ListaVeicoli As List(Of Veicolo)

    End Class
End Namespace