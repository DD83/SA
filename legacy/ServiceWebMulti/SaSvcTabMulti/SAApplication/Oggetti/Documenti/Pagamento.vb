Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class Pagamento
        Inherits Documento

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.TipoPagamento = New TipoGenerico
            Me.Tariffari = New List(Of Tariffario)
            Me.Acconti = New List(Of Acconto)
            Me.Fornitore = New Fornitore
            Me.DettagliInfrazioni = New List(Of DettaglioInfrazione)
            Me.AdempimentiPagamenti = New List(Of AdempimentoPagamento)
        End Sub
#End Region
#Region "Proprietà"

        Public Property PubblicaStampa() As Boolean?
        Public Property DettagliInfrazioni() As List(Of DettaglioInfrazione)
        Public Property Acconti() As List(Of Acconto)
        Public Property Fornitore() As Fornitore
        Public Property Tariffari() As List(Of Tariffario)
        Public Property IDFornitore() As Integer?
        Public Property CompetenzaDal() As Date?
        Public Property CompetenzaAl() As Date?
        Public Property ImportoPagamento() As Decimal?
        Public Property IDContoCorrente() As Integer?
        Public Property TipoPagamento() As TipoGenerico
        Public Property RiferimentoPagamento() As String
        Public Property DataPagamento() As Date?
        Public Property Note() As String
        Public Property DataFattura As Date?
        Public Property AdempimentiPagamenti() As List(Of AdempimentoPagamento)
        Public Property Test() As Boolean?

#End Region
#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = New List(Of Campo)
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "SAControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Inserimento", "DataCreazione", "Data", "SAControl.AjaxComponenti.GeAjaxDateBetween", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me.TipoPagamento, _dr, "IDTipoPagamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoPagamento, _dr, "TipoPagamento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.TipoPagamento, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFattura", "DataFattura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPagamento", "DataPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RiferimentoPagamento", "RiferimentoPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoPagamento", "IDTipoPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDContoCorrente", "IDContoCorrente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoPagamento", "ImportoPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompetenzaAl", "CompetenzaAl")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompetenzaDal", "CompetenzaDal")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PubblicaStampa", "PubblicaStampa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Test", "Test")



        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFattura", "DataFattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataPagamento", "DataPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RiferimentoPagamento", "RiferimentoPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoPagamento, _dr, "IDTipoPagamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDContoCorrente", "IDContoCorrente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoPagamento", "ImportoPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompetenzaAl", "CompetenzaAl")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompetenzaDal", "CompetenzaDal")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PubblicaStampa", "PubblicaStampa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Test", "Test")

            Return _dr
        End Function
#End Region

    End Class
End Namespace
