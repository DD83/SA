Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Namespace Oggetti
    <Serializable()> _
    Public Class WorkFlow
        Inherits OggettoPadre
        Dim _StrSql As StringBuilder
        Public Sub New()
            Me.TipoWorkFlow = New TipoWorkFlow
        End Sub
#Region "Proprietà"
        Private _IDTipoWorkFlow As Integer?
        Private _TipoWorkFlow As TipoWorkFlow
        Private _Tracce As New PilaTracce(Of Traccia)
        Private _DataFine As Date?
        Private _DataScadenza As Date?

        Public Property DataFine() As Date?
            Get
                Return (Me._DataFine)
            End Get
            Set(ByVal Value As Date?)
                Me._DataFine = Value
            End Set
        End Property

        Public Property DataScadenza() As Date?
            Get
                Return (Me._DataScadenza)
            End Get
            Set(ByVal Value As Date?)
                Me._DataScadenza = Value
            End Set
        End Property

        Public Property Tracce() As PilaTracce(Of Traccia)
            Get
                Return Me._Tracce
            End Get
            Set(ByVal value As PilaTracce(Of Traccia))
                Me._Tracce = value
            End Set
        End Property

        Public Property IDTipoWorkFlow() As Integer?
            Get
                Return Me._IDTipoWorkFlow
            End Get
            Set(ByVal value As Integer?)
                Me._IDTipoWorkFlow = value
            End Set
        End Property

        Public Property TipoWorkFlow() As TipoWorkFlow
            Get
                Return (Me._TipoWorkFlow)
            End Get
            Set(ByVal Value As TipoWorkFlow)
                Me._TipoWorkFlow = Value
            End Set
        End Property
#End Region

#Region "Ereditati"

        Public Overrides Function Clone() As Object
            Dim t As Type = Me.[GetType]()
            Dim newObject As Object = Activator.CreateInstance(t)
            DirectCast(newObject, WorkFlow).TipoWorkFlow = Me.TipoWorkFlow
            Return newObject
        End Function

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDProcesso", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDWorkFlow", "IDTipoWorkFlow")
            DataUtility.PutCampoDBInProprieta(Me.TipoWorkFlow, _dr, "IDWorkFlow", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStato", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizio", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFine", "DataFine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDProcesso", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDWorkFlow", "IDTipoWorkFlow")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoWorkFlow, _dr, "IDWorkFlow", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStato", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizio", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFine", "DataFine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            Return _dr
        End Function
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "SAControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Creazione", "DataCreazione", "Intero", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Cancellazione", "DataCancellazione", "Intero", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Oggetto", "Descrizione", "DataBreve", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Return Me._ListaTipologiaCampi
            End Get
        End Property


#End Region


    End Class
End Namespace
