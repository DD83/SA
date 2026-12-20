Imports SAApplication.Controller.Documenti
Imports Doc = SAApplication.Oggetti.Documenti
Imports Config = System.Configuration.ConfigurationManager
Partial Public Class Mappa
    Inherits System.Web.UI.Page

    Dim ChiaveMaps As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If SAApplication.Utility.Varie.RootApplicazione.StartsWith("http://93.64.180.130/") Then
            ChiaveMaps = Config.AppSettings("MapsEsterna")
        Else
            ChiaveMaps = Config.AppSettings("MapsInterna")
        End If

        Dim i As Integer = GM2.GoogleMapObject.ZoomLevel
        If Not IsPostBack Then
            GM2.GoogleMapObject.Points.Clear()
            Dim LatItalia As Double = Double.Parse(Request.Params("Lat"))
            Dim LngItalia As Double = Double.Parse(Request.Params("Lon"))

            Dim Incidente As New GooglePoint()
            Incidente.Latitude = LatItalia
            Incidente.Longitude = LngItalia
            Incidente.ID = "Pippo"
            'Incidente.IconImage = "images/Pick.png"
            'Incidente.IconShadowImage = "images/Pick_bck.png"
            GM2.GoogleMapObject.APIKey = ChiaveMaps
            GM2.GoogleMapObject.Width = "580px"
            GM2.GoogleMapObject.Height = "500px"
            GM2.GoogleMapObject.ZoomLevel = 17

            GM2.GoogleMapObject.MapType = GoogleMapType.NORMAL_MAP
            GM2.GoogleMapObject.APIVersion = "2.x"
            If Incidente.GeocodeAddress(ChiaveMaps) Then

                GM2.GoogleMapObject.CenterPoint = Incidente
                GM2.GoogleMapObject.Points.Add(Incidente)
                'GM.GoogleMapObject.RecenterMap = True
                GM2.GoogleMapObject.AutomaticBoundaryAndZoom = False

                GM2.GoogleMapObject.ShowMapTypesControl = True
                'BindaPunti(Incidente.LatLonBox.Nord, Incidente.LatLonBox.Sud, Incidente.LatLonBox.Est, Incidente.LatLonBox.Ovest)
            End If

        End If
    End Sub
    Protected Sub BindaPunti(ByVal North As Double, ByVal South As Double, ByVal East As Double, ByVal West As Double)
        Dim _Lista As List(Of Doc.Pratica) = PraticaController.ListaPraticheAperteInCoordinate(North, South, East, West)
        GM2.GoogleMapObject.Points.Clear()
        GM2.GoogleMapObject.APIKey = ChiaveMaps
        GM2.GoogleMapObject.Width = "580px"
        GM2.GoogleMapObject.Height = "500px"
        GM2.GoogleMapObject.ZoomLevel = 17
        Dim LatItalia As Double = Double.Parse(Request.Params("Lat"))
        Dim LngItalia As Double = Double.Parse(Request.Params("Lon"))

        Dim index As Integer = _Lista.FindIndex(Function(Pra) Pra.Latitudine = LatItalia AndAlso Pra.Longitudine = LngItalia)
        If index > -1 Then _Lista.RemoveAt(index)
        For Each _Pratica As Doc.Pratica In _Lista
            Dim GP As New GooglePoint
            GP.Latitude = _Pratica.Latitudine
            GP.Longitude = _Pratica.Longitudine
            GP.ID = _Pratica.ID
            GP.InfoHTML += "<br />Rif. Pratica " & _Pratica.ID 'CLO(0).Fornitore.Persona.Denominazione
            GP.InfoHTML += "<br />Num. Pratica " & _Pratica.Numero 'CLO(0).Fornitore.Persona.Denominazione
            If _Pratica.CLO.Count > 0 Then
                GP.InfoHTML += "<br />C.L.O. operante " & _Pratica.CLO(0).Fornitore.Persona.Denominazione

            End If

            GP.IconImage = "images/Pick.png"
            GP.IconShadowImage = "images/Pick_bck.png"
            GM2.GoogleMapObject.Points.Add(GP)

        Next
        
        Dim Incidente As New GooglePoint()
        Incidente.Latitude = LatItalia
        Incidente.Longitude = LngItalia
        Incidente.ID = "Pippo"
        'Incidente.IconImage = "images/Pick.png"
        'Incidente.IconShadowImage = "images/Pick_bck.png"
       
        GM2.GoogleMapObject.Points.Add(Incidente)
        GM2.AggiornaMappainSessione()
    End Sub


    Private Sub GM2_OnMove(ByVal NewCoordinates() As Double) Handles GM2.OnMove
        BindaPunti(NewCoordinates(2), NewCoordinates(0), NewCoordinates(3), NewCoordinates(1))
    End Sub

    Private Sub GM2_OnZoomEnd(ByVal NewCoordinates() As Double) Handles GM2.OnZoomEnd
        BindaPunti(NewCoordinates(2), NewCoordinates(0), NewCoordinates(3), NewCoordinates(1))

    End Sub
End Class