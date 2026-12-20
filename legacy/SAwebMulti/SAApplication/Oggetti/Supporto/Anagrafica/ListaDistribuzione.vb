Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class ListaDistribuzione
        Inherits OggettoAnagrafica
#Region "Costruttori"
        Public Sub New()
            Me.ListaUtenti = New Dictionary(Of Persona, Boolean?)
        End Sub
#End Region

#Region "Proprietà"
        Private _ListaUtenti As Dictionary(Of Persona, Boolean?)
        Public Property ListaUtenti() As Dictionary(Of Persona, Boolean?)
            Get
                Return _ListaUtenti
            End Get
            Set(ByVal Value As Dictionary(Of Persona, Boolean?))
                _ListaUtenti = Value
            End Set
        End Property
        Public ReadOnly Property UtenteAttivita() As Persona
            Get
                Dim _Persona As Persona = (From Per In Me.ListaUtenti Where Per.Value = True _
                    Select Per.Key).FirstOrDefault
                Return _Persona
            End Get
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDListaDistribuzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ListaDistribuzione", "Descrizione")
           
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDListaDistribuzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ListaDistribuzione", "Descrizione")
            
            Return _dr
        End Function
#End Region

    End Class
End Namespace