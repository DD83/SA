Namespace Utility


    Public Class Mappe
        Private Shared ReadOnly SchemaCorrente As String = If(Web.HttpContext.Current IsNot Nothing, Web.HttpContext.Current.Request.Url.Scheme, "http")

        Private Shared ReadOnly googleWebAddressByAddress As String = SchemaCorrente & "://maps.googleapis.com/maps/api/geocode/json?address={0}&region=it&sensor=false&language=it"
        Private Shared ReadOnly googleWebAddressByCoordinate As String = SchemaCorrente & "://maps.googleapis.com/maps/api/geocode/json?latlng={0}&region=it&sensor=false&language=it"

       

        'Public Shared Function GetCoordinate(i As Oggetti.Supporto.Indirizzo) As Coordinate
        '    Return GetCoordinate(String.Format("{0} {1} {2}", i.Civico, i.Indirizzo, i.Comune))
        'End Function

        Public Shared Function GetCoordinate(indirizzo As String) As Coordinate?
            Dim risultato As Coordinate? = Nothing
            Dim seachurl As String = String.Format(googleWebAddressByAddress, indirizzo.Trim)

            Dim gcr As GoogleGeoCodeResponse = QueryWeb(seachurl)

            If gcr IsNot Nothing Then risultato = New Coordinate With {
                .Longitudine = gcr.results.First.geometry.Location.lng,
                .Latitudine = gcr.results.First.geometry.Location.lat
                }

            Return risultato

        End Function

        Public Shared Function GeoCodifica(Latitidine As Double, Longitudine As Double) As IndirizzoGoogle
            Dim c As New Coordinate
            c.Latitudine = Latitidine
            c.Longitudine = Longitudine
            Return GeoCodifica(c)
        End Function
        Public Shared Function GeoCodifica(punto As Coordinate) As IndirizzoGoogle
            '//maps.googleapis.com/maps/api/geocode/json?latlng=40.714224,-73.961452&sensor=true_or_false
            Dim risultato As IndirizzoGoogle = Nothing
            Dim seachurl As String = String.Format(googleWebAddressByCoordinate, punto.LatLng)

            Dim gcr As GoogleGeoCodeResponse = QueryWeb(seachurl)

            If gcr IsNot Nothing Then risultato = gcr.IndirizzoGoogle

            Return risultato
        End Function


        Private Shared Function QueryWeb(seachurl As String) As GoogleGeoCodeResponse
            Dim risultato As GoogleGeoCodeResponse = Nothing
            Dim jss As New Web.Script.Serialization.JavaScriptSerializer
            Using client As New Net.WebClient With {.Encoding = System.Text.Encoding.UTF8}

                Try
                    Dim geocodeInfo As String = client.DownloadString(seachurl)
                    Dim gcr As GoogleGeoCodeResponse = jss.Deserialize(Of GoogleGeoCodeResponse)(geocodeInfo)
                    If gcr.statusOk Then risultato = gcr
                Catch ex As Exception

                End Try
            End Using
            Return risultato
        End Function

        Public Structure Coordinate
            Dim Latitudine As Double
            Dim Longitudine As Double
            Public ReadOnly Property LatLng As String
                Get
                    Return String.Format("{0},{1}",
                            Me.Latitudine.ToString.Replace(",", "."),
                            Me.Longitudine.ToString.Replace(",", ".")
                            )
                End Get
            End Property
        End Structure
        Public Structure IndirizzoGoogle
            Dim Civico As String
            Dim Indirizzo As String
            Dim CAP As String
            Dim Comune As String
            Dim Provincia As String
            Dim ProvinciaSigla As String
            Dim Regione As String
            Dim Coordinate As Coordinate
            Dim IndirizzoFormattato As String
            Public Overrides Function ToString() As String
                Return String.Format("{0} {1} {2} {3} {4}",
                                     Indirizzo,
                                     Civico,
                                     Comune,
                                     Provincia,
                                     ProvinciaSigla
                                     ).Trim
            End Function
        End Structure

        Private Class GoogleGeoCodeResponse
            Public Property status As String
            Public Property results As List(Of Results)
            Public ReadOnly Property statusOk As Boolean
                Get
                    Return status = "OK"
                End Get
            End Property
            Public ReadOnly Property IndirizzoGoogle As IndirizzoGoogle

                Get
                    Dim i As IndirizzoGoogle = Nothing
                    If Me.statusOk Then
                        i = New IndirizzoGoogle With {.Coordinate = New Coordinate}
                        With Me.results.First
                            For Each ac As Address_Component In .address_components
                                For Each s As String In ac.types
                                    Select Case s
                                        Case "street_number"
                                            i.Civico = ac.long_name
                                            Exit For
                                        Case "route"
                                            i.Indirizzo = ac.long_name
                                            Exit For
                                        Case "postal_code"
                                            i.CAP = ac.long_name
                                            Exit For
                                        Case "administrative_area_level_3", "locality"
                                            i.Comune = ac.long_name.Replace("a'", "à").Replace("e'", "è").Replace("i'", "ì").Replace("o'", "ò").Replace("u'", "ù")
                                            Exit For
                                        Case "administrative_area_level_2"
                                            i.Provincia = ac.long_name.Replace("a'", "à").Replace("e'", "è").Replace("i'", "ì").Replace("o'", "ò").Replace("u'", "ù")
                                            i.ProvinciaSigla = ac.short_name
                                            Exit For
                                        Case "administrative_area_level_1"
                                            i.Regione = ac.long_name
                                            Exit For
                                    End Select
                                Next
                            Next
                            i.IndirizzoFormattato = .formatted_address
                            i.Coordinate.Latitudine = .geometry.Location.lat
                            i.Coordinate.Longitudine = .geometry.Location.lng
                        End With
                    End If
                    Return i
                End Get
            End Property

        End Class
        Private Class Results
            Public Property formatted_address As String
            Public Property geometry As Geometry
            Public Property types As List(Of String)
            Public Property address_components As List(Of Address_Component)
        End Class
        Private Class Geometry
            Public Property location_type As String
            Public Property Location As Location
        End Class
        Private Class Bounds
            Public Property northeast As Location
            Public Property southwest As Location
        End Class
        Private Class Location
            Public Property lat As Double
            Public Property lng As Double
        End Class
        Private Class Address_Component
            Public Property long_name As String
            Public Property short_name As String
            Public Property types As List(Of String)
        End Class
    End Class

End Namespace