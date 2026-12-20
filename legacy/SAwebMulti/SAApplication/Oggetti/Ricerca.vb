Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports System.Reflection
Namespace Oggetti
    <Serializable()> _
    Public Class Ricerca
        Inherits OggettoPadre
        'Dim _StrSql As StringBuilder

#Region "Costruttori"

#End Region
#Region "Proprietà"
        Private _CampiRicerca As List(Of Campo)
        Private _CampiVisualizzati As List(Of Campo)
        Private _DestinatariRicerca As New List(Of Integer)
        Private _OggettoRicercaNome As String
        Private _TipoRicercaController As Type
        Private _OggettoRicerca As IDinamica
        Private _Codice As String
        Private _TipoRicercaControllerNome As String
        Private _MetodoRicerca As String
        Private _CampiVisualizzatiExcel As List(Of Campo)
        Private _ListaCampi As List(Of Campo)
        Public Property ListaCampi() As List(Of Campo)
            Get
                Return _ListaCampi
            End Get
            Set(ByVal value As List(Of Campo))
                _ListaCampi = value
            End Set
        End Property
        Public Property CampiVisualizzatiExcel() As List(Of Campo)
            Get
                Return _CampiVisualizzatiExcel
            End Get
            Set(ByVal Value As List(Of Campo))
                _CampiVisualizzatiExcel = Value
            End Set
        End Property

        Public Property MetodoRicerca() As String
            Get
                Return _MetodoRicerca
            End Get
            Set(ByVal Value As String)
                _MetodoRicerca = Value
            End Set
        End Property

        Public Property TipoRicercaControllerNome() As String
            Get
                Return _TipoRicercaControllerNome
            End Get
            Set(ByVal Value As String)
                _TipoRicercaControllerNome = Value
            End Set
        End Property


        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
            End Set
        End Property

        Public Property OggettoRicerca() As IDinamica
            Get
                Return _OggettoRicerca
            End Get
            Set(ByVal Value As IDinamica)
                _OggettoRicerca = Value
            End Set
        End Property
        Public Property TipoRicercaController() As Type
            Get
                Return _TipoRicercaController
            End Get
            Set(ByVal Value As Type)
                _TipoRicercaController = Value
            End Set
        End Property

        Public Property OggettoRicercaNome() As String
            Get
                Return (Me._OggettoRicercaNome)
            End Get
            Set(ByVal Value As String)
                Me._OggettoRicercaNome = Value
            End Set
        End Property

        Public Property CampiRicerca() As List(Of Campo)
            Get
                Return (Me._CampiRicerca)
            End Get
            Set(ByVal Value As List(Of Campo))
                Me._CampiRicerca = Value
            End Set
        End Property

        Public Property CampiVisualizzati() As List(Of Campo)
            Get
                Return (Me._CampiVisualizzati)
            End Get
            Set(ByVal Value As List(Of Campo))
                Me._CampiVisualizzati = Value
            End Set
        End Property

        Public Property DestinatariRicerca() As List(Of Integer)
            Get
                Return (Me._DestinatariRicerca)
            End Get
            Set(ByVal Value As List(Of Integer))
                Me._DestinatariRicerca = Value
            End Set
        End Property
#End Region
#Region "Ereditati"


        Public Overrides Function Clone() As Object
            Return Nothing
        End Function


        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRicerca", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceRicerca", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Oggetto", "OggettoRicercaNome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Controller", "TipoRicercaControllerNome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Metodo", "MetodoRicerca")
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRicerca", "ID")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceRicerca", "Codice")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "IDUtente")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Descrizione")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "Oggetto", "OggettoRicercaNome")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "Controller", "TipoRicercaControllerNome")
            DataUtility.PutProprietaInCampoDB(Me, _dr, "Metodo", "MetodoRicerca")
            Return _dr
        End Function


        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "GretaEasyControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Creazione", "DataCreazione", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Cancellazione", "DataCancellazione", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Oggetto", "Descrizione", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Return Me._ListaTipologiaCampi
            End Get
        End Property



#End Region
#Region "Metodi"


#End Region
    End Class
End Namespace

