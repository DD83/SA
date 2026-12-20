Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Pratiche
    <Serializable()> _
    Public Class FatturaClienteCartaServizi
        Implements IOggetto, IDinamica

        Public Sub New()
            Me.Soccorritore = New Fornitore
        End Sub

#Region "Proprtietà"
        Public Property IDAgVeicolo As Integer?
        Public Property NominativoCliente As String
        Public Property Targa As String
        Public Property Marca As String
        Public Property AnnoPrimaImmatricolazione As Integer?
        Public Property SoccorritoreMarca As String
        Public Property IDMarca As Integer?
        Public Property Modello As String
        Public Property Assicurazione As String
        Public Property Scadenza As Date?
        Public Property Soccorritore As Fornitore

#End Region

#Region "Proprietà Ereditate"

        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Supporto.Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato

#End Region

#Region "Ereditati"

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property

      


        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdAgCliente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAgVeicolo", "IDAgVeicolo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NominativoCliente", "NominativoCliente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SoccorritoreMarca", "SoccorritoreMarca")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Marca", "Marca")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "idMarcaVeicolo", "IDMarca")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Modello", "Modello")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Assicurazione", "Assicurazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AnnoPrimaImmatricolazione", "AnnoPrimaImmatricolazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Scadenza", "Scadenza")
            DataUtility.PutCampoDBInProprieta(Me.Soccorritore, _dr, "IDFornitore", "ID")

        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdAgCliente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAgVeicolo", "IDAgVeicolo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NominativoCliente", "NominativoCliente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SoccorritoreMarca", "SoccorritoreMarca")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Targa", "Targa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Marca", "Marca")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMarca", "IDMarca")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Modello", "Modello")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Assicurazione", "Assicurazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Scadenza", "Scadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Soccorritore.Persona, _dr, "IdUtenteSoccorritore", "ID")
            Return _dr
        End Function

#End Region
    End Class
End Namespace
