Imports SAApplication.Oggetti.Supporto
Imports System.Data
Namespace Oggetti
    Public Interface IOggetto
        Property ID() As Integer?
        Property IdStato() As Integer?
        Property Stato() As String
        Property Sicurezza() As Sicurezza
        Property DataCreazione() As Date?
        Property DataCancellazione() As Date?
        Property IdUtenteCancellazione() As Integer?
        Property IdUtente() As Integer?
        Property IdUtenteCreazione() As Integer?
        Property Descrizione() As String
        ReadOnly Property Cancellato() As Boolean?
        Function PutOggetto(ByVal _dr As DataRow) As DataRow
        Sub GetOggetto(ByVal _dr As DataRow)
    End Interface
End Namespace
