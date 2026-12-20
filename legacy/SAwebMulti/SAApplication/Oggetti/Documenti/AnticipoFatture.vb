Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class AnticipoFatture
        Inherits Documento

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.Fatture = New List(Of AnticipoFattura)
        End Sub
#End Region
#Region "Proprietà"

        Public Property Banca() As String
        Public Property Fatture() As List(Of AnticipoFattura)
        Public Property IDContoCorrente() As Integer?

        Public ReadOnly Property ImportoTotale() As Decimal?
            Get
                Dim Impo As Decimal?
                If Fatture IsNot Nothing Then Impo = Fatture.FindAll(Function(f) Not f.Cancellato).Sum(Function(f) f.Totale)
                Return Impo
            End Get
            'Set(ByVal Value As Decimal?)
            '   _ImportoTotale = Value
            'End Set
        End Property

        Public ReadOnly Property NumeroFatture() As Integer?
            Get
                Dim Conta As Integer?
                If Fatture IsNot Nothing Then Conta = Fatture.FindAll(Function(f) Not f.Cancellato).Count
                Return Conta
            End Get
            'Set(ByVal Value As Integer?)
            '   _NumeroFatture = Value
            'End Set
        End Property

        Public ReadOnly Property NumeroRate() As Integer?
            Get
                Return 0
            End Get
        End Property

       

#End Region
#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = New List(Of Campo)
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "GretaEasyControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Inserimento", "DataCreazione", "Data", "GretaEasyControl.AjaxComponenti.GeAjaxDateBetween", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDContoCorrente", "IDContoCorrente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Banca", "Banca")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoTotale", "ImportoTotale")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroFatture", "NumeroFatture")

        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDContoCorrente", "IDContoCorrente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoTotale", "ImportoTotale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroFatture", "NumeroFatture")

            Return _dr
        End Function
#End Region

    End Class
End Namespace
