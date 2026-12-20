Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class AnticipoFattura
        Implements IOggetto, IDinamica

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.Assicurazione = New Assicurazione
            Me.Proforma = New Proforma
        End Sub
#End Region

#Region "Proprtietà"

        Public Property IDDatiDocumento() As Integer?
        Public ReadOnly Property Imponibile() As Decimal?
            Get
                If Totale.HasValue AndAlso IVA.HasValue Then
                    Return (Totale - IVA)
                Else
                    Return 0
                End If
            End Get
        End Property
        Public ReadOnly Property IVA() As Decimal?
            Get
                If Totale.HasValue Then
                    Return (Totale / 1.21)
                Else
                    Return 0
                End If
            End Get
        End Property
        Public Property Totale() As Decimal?
        Public Property DataOperazione() As Date?
        Public Property Assicurazione() As Assicurazione
        Public Property Proforma() As Proforma
        Public Property Progressivo() As Integer?
        Public Property DataScadenza() As Date?
        Public ReadOnly Property Divisa() As String
            Get
                Return "EUR"
            End Get
        End Property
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdAnticipoFattura", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdDatiDocumento", "IdDatiDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdDatiDocAnticipo", "IdDatiDocumento")
            DataUtility.PutCampoDBInProprieta(Me.Proforma, _dr, "IdDatiDocProforma", "id")
            DataUtility.PutCampoDBInProprieta(Me.Assicurazione, _dr, "IdAssicurazione", "id")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Totale", "Totale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Progressivo", "Progressivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")


        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdDatiDocumento", "IdDatiDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdDatiDocAnticipo", "IdDatiDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Proforma, _dr, "IdDatiDocProforma", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Assicurazione, _dr, "IdAssicurazione", "id")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Imponibile", "Imponibile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Iva", "Iva")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Totale", "Totale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Progressivo", "Progressivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")


            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")

            Return _dr
        End Function

#End Region

    End Class
End Namespace