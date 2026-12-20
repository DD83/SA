Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class Proforma
        Inherits Documento

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.Pratica = New Pratica
            Me.TipoPagamento = New TipoGenerico
            Me.Tariffari = New List(Of Tariffario)
            Me.Importi = New List(Of ImportoLiquidato)
        End Sub
#End Region

#Region "Proprietà"

        Public Property IDAnticipoFattura() As Integer?
        Public Property RiferimentoPagamento() As String
        Public Property TipoPagamento() As TipoGenerico
        Public Property IBAN() As String
        Public Property Banca() As String
        Public Property Pratica() As Pratica
        Public Property Tariffari() As List(Of Tariffario)
        Public Property Importi() As List(Of ImportoLiquidato)
        Public Property ImportoLiquidato() As Decimal?
        Public Property IDIterLiquidativo As Integer?

        Public ReadOnly Property ImportoNonLiquidato() As Decimal?
            Get
                Return If(Me.ImportoTotale.HasValue, Me.ImportoTotale, 0) - If(Me.ImportoLiquidato.HasValue, Me.ImportoLiquidato, 0)
            End Get

        End Property
        Public Property ImportoTotale() As Decimal?


#End Region

#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = New List(Of Campo)
                Me._ListaTipologiaCampi.Add(New Campo("Pratica", "IDPratica", "Intero", "GretaEasyControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Importo Totale", "ImportoTotale", "Valuta", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StatoProforma", "Stato")
            DataUtility.PutCampoDBInProprieta(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoTotale", "ImportoTotale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoLiquidatoProforma", "ImportoLiquidato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me.TipoPagamento, _dr, "IDTipoPagamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoPagamento, _dr, "TipoPagamento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IBAN", "IBAN")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Banca", "Banca")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RiferimentoPagamento", "RiferimentoPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroProforma", "Numero")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataProforma", "DataDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDIterLiquidativo", "IDIterLiquidativo")


        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Pratica, _dr, "IDDatiDocPratica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoTotale", "ImportoTotale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoPagamento, _dr, "IDTipoPagamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoPagamento, _dr, "TipoPagamento", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IBAN", "IBAN")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Banca", "Banca")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RiferimentoPagamento", "RiferimentoPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAnticipoFattura", "IDAnticipoFattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDIterLiquidativo", "IDIterLiquidativo")

            Return _dr
        End Function
#End Region

    End Class
End Namespace