Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Elementi
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class Frequenza
        Implements IOggetto

#Region "Proprietà"


        Public Property Frequenza() As String
        Public Property Mesi() As Integer?
        Public Property IDCommittente() As Integer?

#End Region

#Region "Ereditati"

        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IDStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato
        
#End Region

#Region "Metodi Ereditati"


        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFrequenza", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Frequenza", "Frequenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Mesi", "Mesi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFrequenza", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Frequenza", "Frequenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Mesi", "Mesi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")

            Return _dr
        End Function

#End Region


    End Class
End Namespace