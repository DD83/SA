Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class SoccorsoVeicolo
        Implements IOggetto
        Public Sub New()
            Me.FornitoreSoccorso = New Fornitore
            Me.TipoSoccorsoVeicolo = New TipoGenerico(TipoGenerico.TipiGenerici.TipoSoccorsoVeicolo)
            Me.FatturaClienteCartaServizi = New FatturaClienteCartaServizi()
        End Sub
#Region "Properties"
        Public Property IDCollegamentoPraticaVeicolo As Integer?
        Public Property FornitoreSoccorso As Fornitore
        Public Property TipoSoccorsoVeicolo As TipoGenerico
        Public Property FatturaClienteCartaServizi As FatturaClienteCartaServizi
#End Region
#Region "Interfaccia IOggetto"

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDSoccorsoVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaVeicolo", "IDCollegamentoPraticaVeicolo")
            DataUtility.PutCampoDBInProprieta(Me.TipoSoccorsoVeicolo, _dr, "IDTipoSoccorsoVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.FornitoreSoccorso, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.FatturaClienteCartaServizi, _dr, "idAgVeicolo", "idAgVeicolo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nota", "Descrizione")


        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto


            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDSoccorsoVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaVeicolo", "IDCollegamentoPraticaVeicolo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoSoccorsoVeicolo, _dr, "IDTipoSoccorsoVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.FornitoreSoccorso, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.FatturaClienteCartaServizi, _dr, "idAgVeicolo", "idAgVeicolo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nota", "Descrizione")


            Return _dr
        End Function

        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Stato() As String Implements IOggetto.Stato
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public ReadOnly Property DataOperazione() As Date?
            Get
                Return Now
            End Get
        End Property
#End Region
    End Class
End Namespace
