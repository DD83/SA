
Public Class VediPunti
    Inherits PaginaBase

    Private ReadOnly ProduzioneDati As String = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString
    Private ReadOnly SAServiceBox As String = ConfigurationManager.ConnectionStrings("SAServiceBox").ConnectionString
    Private ReadOnly RootApplicazione As String = SAApplication.Utility.Varie.RootApplicazione

    ReadOnly js As New StringBuilder


    Private Sub Page_Load(ByVal sender As Object, e As EventArgs) Handles Me.Load


    End Sub


    Private Sub BindaMappaPuntiNeri()
        js.Clear()
        js.AppendLine("var mapOptions = {")
        js.AppendLine("zoom: 6,")
        js.AppendLine("center: new google.maps.LatLng(42.744388161339, 12.0809380292276),")
        js.AppendLine("mapTypeId:google.maps.MapTypeId.ROADMAP};")

        js.AppendLine("var map = new google.maps.Map(document.getElementById('map_canvas'),mapOptions);")
        js.AppendLine("var markers = [];")
        js.AppendLine("var bounds = new google.maps.LatLngBounds();")

        Dim c As SAApplication.Utility.Mappe.Coordinate
        Using conn As New SqlClient.SqlConnection(SAServiceBox)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select id,[x],[y],isnull(ReverseGeocoding,'') as ReverseGeocoding FROM MobPuntiNeri WHERE deleted=0"

                Using r As SqlClient.SqlDataReader = cmd.ExecuteReader
                    While r.Read
                        If IsDBNull(r("x")) OrElse IsDBNull(r("y")) Then Continue While

                        c = New SAApplication.Utility.Mappe.Coordinate With {
                                                                   .Latitudine = Convert.ToDouble(r("y")),
                                                                   .Longitudine = Convert.ToDouble(r("x"))
                                                               }
                        js.AppendLine("var marker = new google.maps.Marker({")
                        js.AppendLine(" map: map,")
                        js.AppendFormat(" position: new google.maps.LatLng ({0}),", c.LatLng).AppendLine()
                        js.AppendLine(" icon: 'https://maps.gstatic.com/intl/en_us/mapfiles/markers2/measle_blue.png',")
                        js.AppendLine(" title: '" & r("ReverseGeocoding").ToString.Replace("'", "`") & "'")
                        js.AppendLine("});")
                        js.AppendLine("markers.push(marker);")

                    End While
                End Using
            End Using

        End Using
        js.AppendLine("for (var i in markers){")
        js.AppendLine(" bounds.extend(markers[i].getPosition());")
        js.AppendLine("}")

        js.AppendLine("map.fitBounds (bounds);")
        js.AppendLine("map.setCenter(bounds.getCenter());")


        Page.ClientScript.RegisterStartupScript(Me.GetType(), "Mappa1", js.ToString, True)

    End Sub
    Private Sub BindaMappaCLO()

        js.Clear()
        js.AppendLine("var mapOptions = {")
        js.AppendLine("zoom: 6,")
        js.AppendLine("center: new google.maps.LatLng(42.744388161339, 12.0809380292276),")
        js.AppendLine("mapTypeId:google.maps.MapTypeId.ROADMAP};")

        js.AppendLine("var map = new google.maps.Map(document.getElementById('map_canvas'),mapOptions);")
        js.AppendLine("var markers = [];")
        js.AppendLine("var bounds = new google.maps.LatLngBounds();")

        Dim c As SAApplication.Utility.Mappe.Coordinate
        Using conn As New SqlClient.SqlConnection(ProduzioneDati)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select f.IdFornitore,f.Nominativo, i.Latitudine,i.Longitudine" & _
                    " from VistaFornitori f" & _
                    " inner join indirizzi i on f.Idindirizzoresidenza=i.idindirizzo" & _
                    " where" & _
                    " Abilitato=1" & _
                    " and CodiceTipoFornitore='CLO'"

                Using r As SqlClient.SqlDataReader = cmd.ExecuteReader
                    While r.Read
                        If IsDBNull(r("Latitudine")) OrElse IsDBNull(r("Longitudine")) Then Continue While

                        c = New SAApplication.Utility.Mappe.Coordinate With {
                                                                   .Latitudine = Convert.ToDouble(r("Latitudine")),
                                                                   .Longitudine = Convert.ToDouble(r("Longitudine"))
                                                               }
                        js.AppendLine("var marker = new google.maps.Marker({")
                        js.AppendLine("   map: map,")
                        js.AppendFormat("   position: new google.maps.LatLng ({0}),", c.LatLng).AppendLine()
                        js.AppendFormat("   url: '{0}/OggettiAnagrafica/Fornitori.aspx?CodFun=ModCLO&ID={1}',", RootApplicazione, r("IdFornitore")).AppendLine()
                        js.AppendFormat("   title: '{0}'", r("Nominativo").ToString.Replace("'", "`")).AppendLine()
                        js.AppendLine("});")
                        js.AppendLine("google.maps.event.addListener(marker, 'click', function() {window.open(this.url,'_blank')});") ';//window.location.href = ;
                        js.AppendLine("markers.push(marker);")

                        ''jsappendformate("   icon: '" & GetUrlPinByStato(Convert.ToInt32(dr("Stato"))) & "',")

                        'http://localhost/SaWeb/OggettiAnagrafica/Fornitori.aspx?CodFun=ModCLO&ID=852

                    End While
                End Using
            End Using

        End Using
        js.AppendLine("for (var i in markers){")
        js.AppendLine(" bounds.extend(markers[i].getPosition());")
        js.AppendLine("}")

        js.AppendLine("map.fitBounds (bounds);")
        js.AppendLine("map.setCenter(bounds.getCenter());")


        Page.ClientScript.RegisterStartupScript(Me.GetType(), "Mappa1", js.ToString, True)


    End Sub

    

    Private Sub ddl_Tipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Tipo.SelectedIndexChanged

        If ddl_Tipo.SelectedValue <> "" Then

            Select Case ddl_Tipo.SelectedValue
                Case "CLO"
                    BindaMappaCLO()
                Case "PuntiNeri"
                    BindaMappaPuntiNeri()
            End Select

          
        End If





    End Sub
End Class