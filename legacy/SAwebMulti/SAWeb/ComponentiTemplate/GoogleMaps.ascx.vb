Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Text
Imports System.Drawing
Imports System.Web.Services
Imports System.Globalization
Imports SAApplication.DataUtility.Serializzazione

Partial Public Class GoogleMaps
    Inherits System.Web.UI.UserControl

    Public Delegate Sub PushpinMovedHandler(ByVal pID As String)
    Public Event PushpinMoved As PushpinMovedHandler
    ' The method which fires the Event
    Public Property BoundCoordinates() As Double()
        Get
            Return ViewState("BoundCoordinates")
        End Get
        Set(ByVal value As Double())
            ViewState("BoundCoordinates") = value
        End Set
    End Property

    Public Delegate Sub ZoomEndHandler(ByVal NewCoordinates() As Double)
    Public Event OnZoomEnd As ZoomEndHandler
    Public Delegate Sub MoveHandler(ByVal NewCoordinates() As Double)
    Public Event OnMove As MoveHandler

    Public Sub OnPushpinMoved(ByVal pID As String)
        ' Check if there are any Subscribers
        'If PushpinMoved IsNot Nothing Then
        '    ' Call the Event
        '    GoogleMapObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT"), GoogleObject)
        '    PushpinMoved(pID)
        'End If
    End Sub


    Private Sub ZoomEnd(ByVal Coordinates() As String)
        If IsPostBack Then
            Dim Coors() As Double = RicavaCordinate(Coordinates)
            RaiseEvent OnZoomEnd(Coors)
            BoundCoordinates = Coors
        End If

    End Sub
    Private Function RicavaCordinate(ByVal Arr() As String) As Double()
        Dim Coordinates(3) As Double
        'Style = NumberStyles.Number Or NumberStyles.AllowCurrencySymbol
        'culture = CultureInfo.CreateSpecificCulture("en-GB")

        For i = 0 To Arr.Length - 1
            Coordinates(i) = Double.Parse(Arr(i).Replace(")"c, "").Replace("("c, "").Trim(), CultureInfo.InvariantCulture)
        Next
        Return Coordinates
    End Function
    Private Sub Move(ByVal Coordinates() As String)
        If IsPostBack Then
            Dim Coors() As Double = RicavaCordinate(Coordinates)
            RaiseEvent OnMove(Coors)
            BoundCoordinates = Coors
        End If

    End Sub


#Region "Properties"

    Private _googlemapobject As New GoogleObject()
    Private _showcontrols As Boolean = False
    Public Property IdSerializzazione() As Integer?
        Get
            Return ViewState("IdSerializzazione")
        End Get
        Set(ByVal value As Integer?)
            ViewState("IdSerializzazione") = value
        End Set
    End Property
    Public Property IdSerializzazioneOld() As Integer?
        Get
            Return ViewState("IdSerializzazioneOld")
        End Get
        Set(ByVal value As Integer?)
            ViewState("IdSerializzazioneOld") = value
        End Set
    End Property


    Public Property GoogleMapObject() As GoogleObject
        Get
            Return _googlemapobject
        End Get
        Set(ByVal value As GoogleObject)
            _googlemapobject = value
        End Set
    End Property
    Public Property ShowControls() As Boolean
        Get
            Return _showcontrols
        End Get
        Set(ByVal value As Boolean)
            _showcontrols = value
        End Set
    End Property

    Public ReadOnly Property RootUrl() As String
        Get
            Return SAApplication.Utility.Varie.RootApplicazione
        End Get
    End Property

#End Region


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        'Console.Write(hidEventName.Value)
        'Console.Write(hidEventValue.Value)
        'Fire event for Pushpin Move


        If Not IsPostBack Then
            'Session("GOOGLE_MAP_OBJECT") = GoogleMapObject
            IdSerializzazione = SalvaDatiTemporanei(GoogleMapObject)
            IdSerializzazioneOld = SalvaDatiTemporanei(New GoogleObject)

            GoogleMapObject.IdSerializzazione = IdSerializzazione
            GoogleMapObject.IdSerializzazioneOld = IdSerializzazioneOld

            IdSerializzazione = SalvaDatiTemporanei(GoogleMapObject)

        Else
            'If Session("GOOGLE_MAP_OBJECT") Is Nothing Then
            '    Session("GOOGLE_MAP_OBJECT") = New GoogleObject
            'End If
            'GoogleMapObject = DirectCast(Session("GOOGLE_MAP_OBJECT"), GoogleObject)
            GoogleMapObject = DirectCast(LeggiDatiTemporanei(IdSerializzazione), GoogleObject)
            If GoogleMapObject Is Nothing Then
                GoogleMapObject = New GoogleObject()
                'Session("GOOGLE_MAP_OBJECT") = GoogleMapObject
                IdSerializzazione = SalvaDatiTemporanei(GoogleMapObject)
            End If
        End If

        Select Case hidEventName.Value.ToLower
            Case "PushpinMoved".ToLower
                'Set event name to blank string, so on next postback same event doesn't fire again.
                hidEventName.Value = ""
                OnPushpinMoved(hidEventValue.Value)

            Case "ZoomEnd".ToLower
                hidEventName.Value = ""
                Dim Coordinates() As String = hidEventValue.Value.Split(","c)
                'GoogleMapObject = DirectCast(Session("GOOGLE_MAP_OBJECT"), GoogleObject)
                GoogleMapObject = DirectCast(LeggiDatiTemporanei(IdSerializzazione), GoogleObject)
                If GoogleMapObject IsNot Nothing Then
                    GoogleMapObject.AutomaticBoundaryAndZoom = False
                    'Session("GOOGLE_MAP_OBJECT") = GoogleMapObject
                    IdSerializzazione = SalvaDatiTemporanei(GoogleMapObject)
                End If
                ZoomEnd(Coordinates)


            Case "Move".ToLower
                hidEventName.Value = ""
                Dim Coordinates() As String = hidEventValue.Value.Split(","c)
                GoogleMapObject = DirectCast(LeggiDatiTemporanei(IdSerializzazione), GoogleObject)
                If GoogleMapObject IsNot Nothing Then
                    GoogleMapObject.AutomaticBoundaryAndZoom = False
                    'Session("GOOGLE_MAP_OBJECT") = GoogleMapObject
                    IdSerializzazione = SalvaDatiTemporanei(GoogleMapObject)
                End If
                Move(Coordinates)

        End Select




        Page.ClientScript.RegisterStartupScript(Page.[GetType](), "onLoadCall", "<script language='javascript' type='text/javascript'>if (window.DrawGoogleMap) { DrawGoogleMap(" & IdSerializzazione & "," & IdSerializzazioneOld & ");} </script>")

    End Sub
    Public Sub AggiornaMappainSessione()
        IdSerializzazione = SalvaDatiTemporanei(GoogleMapObject)
    End Sub


End Class