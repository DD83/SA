Imports SAApplication.DataUtility.Serializzazione
Imports System.ServiceModel.Web
Imports System.Net
Imports SAWeb.Entity


Public Class ServizioGoogleMap
    Implements IServizioGoogleMap


    Public Function GetMappaGoogle(ByVal ID As Integer) As Controllo.ControllerGoogleMap Implements IServizioGoogleMap.GetMappaGoogle
        Dim _Mappa As Controllo.ControllerGoogleMap = LeggiDatiTemporanei(ID)
        _Mappa.MarkList = Nothing
        Return _Mappa
    End Function


    Public Function Prova(ByVal ID As Integer) As Integer Implements IServizioGoogleMap.Prova
        Return 1
    End Function

    Public Function GetMarkersofMappaGoogle(ByVal ID As Integer) As String Implements IServizioGoogleMap.GetMarkersofMappaGoogle
        Dim _Mappa As Controllo.ControllerGoogleMap = LeggiDatiTemporanei(ID)
        Dim sb As New StringBuilder
        If _Mappa.MarkList IsNot Nothing Then

            Dim jSearializer As _
                       New System.Web.Script.Serialization.JavaScriptSerializer()

            jSearializer.Serialize(_Mappa.MarkList, sb)

        End If
        Return sb.ToString
    End Function

    Public Function ChangeBoundsMappaGoogle(ByVal ID As Integer, ByVal Zoom As Integer, ByVal NorthEast As Entity.GoogleMarker, ByVal SouthWest As Entity.GoogleMarker) As String Implements IServizioGoogleMap.ChangeBoundsMappaGoogle
        Dim _Mappa As Controllo.ControllerGoogleMap = LeggiDatiTemporanei(ID)
        _Mappa.SouthWest = SouthWest
        _Mappa.NorthEast = NorthEast
        _Mappa.Zoom = Zoom
        AggiornaDatiTemporanei(ID, _Mappa)
        Return True
    End Function

    Public Function ChangeCenterMappaGoogle(ByVal ID As Integer, ByVal Center As Entity.GoogleMarker) As String Implements IServizioGoogleMap.ChangeCenterMappaGoogle
        Dim _Mappa As Controllo.ControllerGoogleMap = LeggiDatiTemporanei(ID)
        _Mappa.Center = Center
        AggiornaDatiTemporanei(ID, _Mappa)
        Return True
    End Function

    Public Function GetLocation(ByVal _str As String) As Entity.GoogleMarker Implements IServizioGoogleMap.GetLocation
        Dim GoogleServieUrl As String = "http://maps.googleapis.com/maps/api/geocode/json?address={0}&sensor=true"
        Dim formattedUri As String = String.Format(Globalization.CultureInfo.InvariantCulture, GoogleServieUrl, _str)
        Dim client As New Net.WebClient
        Dim response = client.DownloadString(formattedUri)

        Dim _GoogleMarker As New GoogleMarker
        Try
            Dim _JObject As Newtonsoft.Json.Linq.JObject = Newtonsoft.Json.Linq.JObject.Parse(response)
            Dim _JToken As Newtonsoft.Json.Linq.JToken = _JObject("results")
            _GoogleMarker.Latitudine = _JToken.First("geometry")("location")("lat")
            _GoogleMarker.Longitudine = _JToken.First("geometry")("location")("lng")
            _GoogleMarker.Indirizzo = _JToken.First("formatted_address")
        Catch ex As Exception

        End Try
        Return _GoogleMarker
    End Function


    Public Function GetLocation(Lat As Double, Lon As Double) As Entity.GoogleMarker Implements IServizioGoogleMap.GetLocation
        Dim GoogleServieUrl As String = "http://maps.googleapis.com/maps/api/geocode/json?latlng={0},{1}&sensor=true"
        Dim formattedUri As String = String.Format(Globalization.CultureInfo.InvariantCulture, GoogleServieUrl, Lat.ToString().Replace(",", "."), Lon.ToString().Replace(",", "."))
        Dim client As New Net.WebClient
        Dim response = client.DownloadString(formattedUri)
        Dim _JObject As Newtonsoft.Json.Linq.JObject = Newtonsoft.Json.Linq.JObject.Parse(response)
        Dim _GoogleMarker As New GoogleMarker
        Try


            Dim _JToken As Newtonsoft.Json.Linq.JToken = _JObject("results")
            _GoogleMarker.Indirizzo = _JToken.First("formatted_address")
            _GoogleMarker.Latitudine = Lat
            _GoogleMarker.Longitudine = Lon
        Catch ex As Exception

        End Try
        Return _GoogleMarker
    End Function


End Class
