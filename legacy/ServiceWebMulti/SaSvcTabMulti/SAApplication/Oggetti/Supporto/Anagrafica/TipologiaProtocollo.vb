Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class TipologiaProtocollo
        Inherits OggettoAnagrafica
#Region "Costruttori"
        Public Sub New()
            Me.ListeDistribuzione = New List(Of ListaDistribuzione)
        End Sub
#End Region

#Region "Proprietà"
        Private _IDCommittente As Integer?
        Private _ListeDistribuzione As List(Of ListaDistribuzione)
        Private _Fattura As Boolean?

        Public Property Fattura() As Boolean?
        	Get
        		Return _Fattura
        	End Get
        	Set(ByVal Value As Boolean?)
        		_Fattura = Value
        	End Set
        End Property
        Public Property ListeDistribuzione() As List(Of ListaDistribuzione)
            Get
                Return _ListeDistribuzione
            End Get
            Set(ByVal Value As List(Of ListaDistribuzione))
                _ListeDistribuzione = Value
            End Set
        End Property
        Public Property IDCommittente() As Integer?
        	Get
        		Return _IDCommittente
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDCommittente = Value
        	End Set
        End Property
#End Region
#Region "Ereditati"


        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoProtocollo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoProtocollo", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fattura", "Fattura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoProtocollo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoProtocollo", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fattura", "Fattura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")

            Return _dr
        End Function
#End Region
    End Class
End Namespace