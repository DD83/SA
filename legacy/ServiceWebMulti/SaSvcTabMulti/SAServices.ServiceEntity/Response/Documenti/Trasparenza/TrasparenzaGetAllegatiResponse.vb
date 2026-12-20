Imports SAServices.ServiceEntity.Base
Imports SAServices.Entity.Model.Documenti
Imports System.Runtime.Serialization
Imports SAApplication.Oggetti.Supporto
Imports SAServices.Entity.Model.Anagrafica

Namespace Response.Documenti.Trasparenza
    <DataContract()> _
         <Serializable()> _
    Public Class TrasparenzaGetAllegatiResponse
        Inherits ResponseBase
        <DataMember()>
         Public Property ListaAllegati As List(Of Allegato)
    End Class
End Namespace
