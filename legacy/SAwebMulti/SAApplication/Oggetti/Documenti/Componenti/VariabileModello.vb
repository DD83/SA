Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Elementi
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class VariabileModello
        Implements IOggetto

#Region "Proprietà"

        Public Property TipoModello() As TipoGenerico
        Public Property NomeVariabile() As String
        Public Property NomeProprietà() As String
        Public Property Formato() As String
        Public Property ValorePreview() As String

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

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDVariabile", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "IDTipoModello", "id")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "TipoModello", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeVariabile", "NomeVariabile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeProprietà", "NomeProprietà")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Formato", "Formato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ValorePreview", "ValorePreview")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDVariabile", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoModello, _dr, "IDTipoModello", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeVariabile", "NomeVariabile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeProprietà", "NomeProprietà")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Formato", "Formato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ValorePreview", "ValorePreview")


            Return _dr
        End Function

#End Region


        Public Sub New()
            Me.TipoModello = New TipoGenerico
        End Sub
    End Class
End Namespace