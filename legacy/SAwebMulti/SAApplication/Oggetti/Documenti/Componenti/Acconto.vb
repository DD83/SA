Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class Acconto
        Implements ICloneable, IOggetto, IDinamica

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.Fornitore = New Fornitore
            Me.Oggetto = String.Empty
        End Sub
#End Region

#Region "Proprtietà"

        Public Property Oggetto() As String
        Public Property IdDatiDocGenerante() As Integer?
        Public Property DataOperazione() As Date?
        Public Property IdDatiDocPagamento() As Integer?
        Public Property Importo() As Decimal?
        Public Property Fornitore() As Fornitore
        Public Property DataAcconto() As Date?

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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdAccontoFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdDatiDocPagamento", "IdDatiDocPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Importo", "Importo")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IdFornitore", "id")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAcconto", "DataAcconto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdDatiDocGenerante", "IdDatiDocGenerante")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Oggetto", "Oggetto")
        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdDatiDocPagamento", "IdDatiDocPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Importo", "Importo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IdFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAcconto", "DataAcconto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdDatiDocGenerante", "IdDatiDocGenerante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

            Return _dr
        End Function

#End Region

#Region "Interfaccia ICloneable"
        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Acconto = DirectCast(Activator.CreateInstance(t), Acconto)
            newObject.Importo = Me.Importo
            newObject.Fornitore = Me.Fornitore
            newObject.DataAcconto = Me.DataAcconto
            newObject.DataOperazione = Me.DataOperazione
            newObject.Oggetto = Me.Oggetto

            Return newObject
        End Function
#End Region
    End Class
End Namespace