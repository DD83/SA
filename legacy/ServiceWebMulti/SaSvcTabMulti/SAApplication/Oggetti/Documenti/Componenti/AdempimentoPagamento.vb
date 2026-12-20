Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class AdempimentoPagamento
        Implements IOggetto, IDinamica

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
        End Sub
#End Region

#Region "Proprtietà"

        Public Property DataAdempimento As Date?
        Public Property Importo As Decimal?
        Public Property DataOperazione() As Date?
        Public Property IDDatiDocPagamento As Integer?
        Public Property NumeroPratica As Integer?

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

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAdempimentoPagamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Importo", "Importo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAdempimento", "DataAdempimento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPagamento", "IDDatiDocPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroPratica", "NumeroPratica")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")



        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAdempimentoPagamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Importo", "Importo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAdempimento", "DataAdempimento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPagamento", "IDDatiDocPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroPratica", "NumeroPratica")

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