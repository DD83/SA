var geocoder;
var map;
var markers = [];
var marker;
var marker2;
var iterator = 0;

geocoder = new google.maps.Geocoder();

function getBaseURL() {
    var url = location.href;  
    var baseURL = url.substring(0, url.indexOf('/', 14));

    if (baseURL.indexOf('http://localhost') != -1) {
        var url = location.href;
        var pathname = location.pathname;
        var index1 = url.indexOf(pathname);
        var index2 = url.indexOf("/", index1 + 1);
        var baseLocalUrl = url.substr(0, index2);

        return baseLocalUrl + "/";
    }
    else {
        return baseURL + "/";
    }
}

function GetMapType(type) {
    switch (type) {
        case 1: return google.maps.MapTypeId.SATELLITE;
            break;
        case 2: return google.maps.MapTypeId.HYBRID;
            break;
        case 3: return google.maps.MapTypeId.TERRAIN;
            break;
        default: return google.maps.MapTypeId.ROADMAP;
            break;
    }
}

//Funzione iniziale
function initializeGoogle(idhidden) {
    var hidden = document.getElementById(idhidden);
    if (hidden.value != '') {
        $.ajax(
        {
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url:getBaseURL() +"Servizi/ServizioGoogleMap.svc/GetMappaGoogle",
            data: '{ "ID": ' + hidden.value + '}',
            dataType: "json",
            success: function (data) {
                var latlng = new google.maps.LatLng(data.d.Center.Latitudine, data.d.Center.Longitudine);
                var myOptions = { zoom: data.d.Zoom, center: latlng, mapTypeId: GetMapType(data.d.MapTypeId) };
                DrawMap(myOptions, idhidden);
                $.ajax(
                        {
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: getBaseURL() + "/Servizi/ServizioGoogleMap.svc/GetMarkersofMappaGoogle",
                            data: '{ "ID": ' + hidden.value + '}',
                            dataType: "json",
                            success: function (result) {
                                addMarkers(eval(result.d));
                            },
                            error: function () { alert("GetMarkersofMappaGoogle Not Done"); }
                        });
            },
            error: function () { alert("GetMappaGoogle Not Done"); }
        }); 
   }else{
    var latlng = new google.maps.LatLng(41.80, 12.48);
     var myOptions ={zoom: 6, center: latlng, mapTypeId: google.maps.MapTypeId.ROADMAP };
     DrawMap(myOptions, idhidden);
    }
}

function addMarkers(listaMarker) {
   //alert(listaMarker.length);
    for (var i = 0; i < listaMarker.length; i++) {
        if (listaMarker[i].Latitudine != null && listaMarker[i].Longitudine!=null) {
        var latlng = new google.maps.LatLng(listaMarker[i].Latitudine, listaMarker[i].Longitudine);
        var punto = new google.maps.Marker({ map: map, position: latlng, icon: listaMarker[i].Icona, shadow: listaMarker[i].Icona_Ombra, draggable: false });
        createInfoWindowContent(punto, listaMarker[i].Info_Test, listaMarker[i].Zoom, listaMarker[i].StreetView);
        if (listaMarker[i].Circolato) {
            var populationOptions = {
                strokeColor: "#FF0000",
                strokeOpacity: 0.8,
                strokeWeight: 2,
                fillColor: "#FF0000",
                fillOpacity: 0.15,
                map: map,
                center: punto.getPosition(),
                radius: listaMarker[i].RaggioCircolo == null ? 30000 : listaMarker[i].RaggioCircolo
            };
            cityCircle = new google.maps.Circle(populationOptions);
        }
        } else { cercaPosizione(listaMarker[i].Indirizzo, listaMarker[i]); }
    }
}

//mostra un popup al momento dello zoom o dello spostamento mappa
function getBounds(idhidden,evento) {
    var bounds = map.getBounds();
    var southwest = { "Latitudine": bounds.getSouthWest().lat(), "Longitudine": bounds.getSouthWest().lng() };
    var northeast = { "Latitudine": bounds.getNorthEast().lat(), "Longitudine": bounds.getNorthEast().lng() };
    var hidden = document.getElementById(idhidden);
    var data = { "ID": hidden.value,"Zoom":map.getZoom(), "NorthEast": northeast, "SouthWest": southwest };
    $.ajax(
    {
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: getBaseURL() + "/Servizi/ServizioGoogleMap.svc/ChangeBoundsMappaGoogle",
        data: JSON.stringify(data),
        dataType: "json",
        success: function (result) {
            var data = { "ID": hidden.value, "Center": { "Latitudine": bounds.getCenter().lat(), "Longitudine": bounds.getCenter().lng()} };
            $.ajax(
            {
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: getBaseURL() + "Servizi/ServizioGoogleMap.svc/ChangeCenterMappaGoogle",
                data: JSON.stringify(data),
                dataType: "json",
                success: function (result) {
                    //alert('2');
                },
                error: function () { alert("ChangeCenterMappaGoogle Not Done"); }
            }); 
            if (evento == 'Zoom') {
                ZoomEvent();
            } else {
            //alert(document.getElementById('ctl00_CPH_Centrale_GePannello1_GecGoogleMapComponent2_PPHf').checked);
                //document.getElementById('ctl00_CPH_Centrale_GePannello1_GecGoogleMapComponent2_PPHf').checked=!(document.getElementById('ctl00_CPH_Centrale_GePannello1_GecGoogleMapComponent2_PPHf').checked);
                 DragEvent();
                //__doPostBack('ctl00_CPH_Centrale_GePannello1_GecGoogleMapComponent2_PPHf', 'CheckedChanged');
            }
        },
        error: function () { alert("ChangeBoundsMappaGoogle Not Done"); }
    });
}

function DrawMap(Options, idhidden) {
    var myOptions = Options;
    var mapDiv = document.getElementById('map_canvas');
    map = new google.maps.Map(mapDiv, myOptions);
    google.maps.event.addListener(map, 'dragend', function () { getBounds(idhidden,'Drag');  });

    zoomChangeListener = google.maps.event.addListener(map, 'zoom_changed', function () {
        zoomChangeBoundsListener = google.maps.event.addListener(map, 'bounds_changed', function () {
            getBounds(idhidden,'Zoom');
            google.maps.event.removeListener(zoomChangeBoundsListener);
        });
    });
}

//attiva la funzionalità dello street view
function OpenStreetView(lat, lng) {
  
    var fenway = new google.maps.LatLng(lat, lng);
    var panorama = map.getStreetView();

    panorama.setPosition(fenway);
    panorama.setPov({
        heading: 265,
        zoom: 1,
        pitch: 0
    });
    var toggle = panorama.getVisible();
    if (toggle == false) {
        panorama.setVisible(true);
    } else {
        panorama.setVisible(false);
    }
    map.setCenter(fenway);
    map.setZoom(15);
    infowindow.close();
}

function ZommIn(lat, lng) {
    var fenway = new google.maps.LatLng(lat, lng);
    map.setCenter(fenway);
    map.setZoom(15);
    infowindow.close();
}

// apre la finestra con le info relative al marker
function createInfoWindowContent(punto, textInfo, zoom, streetView) {
    var latLng = punto.getPosition();
    var infoWindow;
    var InfoHTML = '<div style="text-align:center;width:100%;margin-top:15px;margin-bottom:5px">';
    var contentString;
    if (textInfo != null && textInfo != '') {
        InfoHTML += textInfo
    } else {
        InfoHTML += '<h3>Posizione:</h3>' + latLng.lat() + ', ' + latLng.lng() ;
    }
    InfoHTML += '<div style="font-size: smaller">'
    if (streetView) {
    //<input type="button" value="street view" onclick="street(\'' + latLng.lat() + '\', \'' + latLng.lng() + '\')"/>
        InfoHTML += '<img src="' + getBaseURL() + 'images/eye.png" alt="Guarda la strada" />&nbsp;';
            InfoHTML += '<a onclick="OpenStreetView(\'' + latLng.lat() + '\', \'' + latLng.lng() + '\');" href="#" >Guarda la strada</a>';
        InfoHTML += '&nbsp;&nbsp;';
        }
    if (zoom) {
        InfoHTML += '<img src="' + getBaseURL() + 'images/zoom.png" alt="Fai Zoom qui"  />&nbsp;';
        InfoHTML += '<a onclick="ZommIn(' + latLng.lat() + ',' + latLng.lng() + ');" href="#">Fai Zoom qui</a>';
    }
    InfoHTML += '</div></div>'
    var onMarkerClick = function () {

        infowindow = new google.maps.InfoWindow({ content: InfoHTML });
        //infowindow.setContent(contentString);
        infowindow.open(map, punto);
    }
    google.maps.event.addListener(punto, 'click', onMarkerClick);
}

//cerca posizione del punto richiesto e fissa il marker
function cercaPosizione(address,puntoGoogle) {
    //var address = document.getElementById("address").value;
    // alert(address);
    geocoder.geocode({ 'address': address }, function (results, status) {
        if (status == google.maps.GeocoderStatus.OK) {
            map.setCenter(results[0].geometry.location);
            alert(results[0].geometry.location.lat());
            var marker2 = new google.maps.Marker({ map: map, position: results[0].geometry.location,icon: listaMarker[i].Icona, shadow: listaMarker[i].Icona_Ombra });
            createInfoWindowContent(marker2, '', true, true);
            puntoGoogle.Latitudine = results[0].geometry.location.lat();
        } else {
            alert("Nessun risultato trovato per: " + address);
        }
    });
    alert(puntoGoogle.Latitudine);
}