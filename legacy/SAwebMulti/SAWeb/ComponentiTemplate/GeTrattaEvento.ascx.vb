Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAWeb.Componenti
Imports SAApplication.Utility
Imports SAApplication.Controller.Supporto.Anagrafica

Public Class GeTrattaEvento
    Inherits System.Web.UI.UserControl
    Implements SAControl.IGeControllo

    Public Property DataIntervento As Date?
        Get
            Return ViewState("DataIntervento")
        End Get
        Set(ByVal value As Date?)
            ViewState("DataIntervento") = value
        End Set
    End Property
    Private Sub BindaMappa(ByVal _Marker As Entity.GoogleMarker)
        'Dim DM As New SAApplication.DataManager
        'Try
        'Dim _Map As New Controllo.ControllerGoogleMap
        '_Map.MapTypeId = Controllo.ControllerGoogleMap.MapType.ROADMAP
        '    _Map.Zoom = 15
        'Dim _Servizio As New ServizioGoogleMap
        '_Marker.Icona = SAApplication.Utility.Varie.RootApplicazione & "/images/Pick.png" 'SAApplication.Utility.
        '_Marker.Icona_Ombra = SAApplication.Utility.Varie.RootApplicazione & "/images/Pick_bck.png"
        'Dim _StrSql As New StringBuilder("")
        '    _StrSql.Append(" select isnull(VC.PuntoGeografico.Lat,T.PuntoGeografico.Lat) as Latitudine,isnull(VC.PuntoGeografico.Long,T.PuntoGeografico.Long) as Longitudine,T.IndirizzoIncidente ")
        '_StrSql.Append(" from Trasparenza T")
        '_StrSql.Append(" INNER JOIN VistaDocumenti VD ON T.IDDatiDocumento=VD.IDDatiDocumento")
        '_StrSql.Append(" LEFT OUTER JOIN VistaChiamateScatoleTrasparenza VC ON VC.Protocollo=VD.Numero")
        '_StrSql.Append(" where")
        '    _StrSql.Append(" ABS(DATEDIFF(hour,DataSinistro," & If(DataIntervento.HasValue, "convert(datetime, '" & String.Format("{0:yyyy-MM-dd H:mm:ss}", DataIntervento.Value) & "',20)", "dbo.PT_getdate()") & "))<=1")
        '_StrSql.Append(" AND DataSinistro is not null")
        '    _StrSql.Append(" AND   T.PuntoGeografico.STDistance(geography::Point(" & _Marker.Latitudine.ToString.Replace(",", ".") & ", " & _Marker.Longitudine.ToString.Replace(",", ".") & ", 4326))<=1000")
        '    Dim _Markers As New List(Of Entity.GoogleMarker)
        '    _Markers.Add(_Marker)
        '    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
        '    Dim index As Integer = 1
        '    For Each DR As DataRow In DT.Rows
        '        If index > 1 Then
        '            Dim _Adiacenti As New Entity.GoogleMarker
        '            _Adiacenti.Latitudine = DR("Latitudine")
        '            _Adiacenti.Longitudine = DR("Longitudine")
        '            _Marker.Indirizzo = DR("IndirizzoIncidente")
        '            _Marker.Info_Test = DR("IndirizzoIncidente")
        '            _Marker.StreetView = True
        '            _Marker.Zoom = True
        '            _Markers.Add(_Adiacenti)
        '        End If
        '        index += 1
        '    Next

        '_Map.Center = _Marker
        '_Map.MarkList = _Markers
        '    GecGoogleMapComponent2.Map = _Map
        'Catch ex As Exception
        'Finally
        '    DM.Dispose()
        'End Try

    End Sub

    Private Sub BindTrattaEvento()
        Dim _TipoStrada As Zona = Nothing
        If Me.TrattaEvento.IDTipoStrada.HasValue Then
            _TipoStrada = ZonaController.GetTipoStrada(Me.TrattaEvento.IDTipoStrada.Value)
        Else
            _TipoStrada = New Zona
            _TipoStrada.CodiceTipoStrada = ""
        End If
        Visualizzazioni(_TipoStrada.CodiceTipoStrada)
        If _TipoStrada.CodiceTipoStrada = "A" Then
            chk_Autostrada.Checked = True
            If Me.TrattaEvento.IDStrada.HasValue Then
                AUT_NumeroStrada.ValoreDB = Me.TrattaEvento.IDStrada
                AUT_NumeroStrada.Text = Me.TrattaEvento.NumeroStrada
                StrumentiControllo.RiempiListe(DDL_Direzione.Items, ZonaController.GetDirezioni(Me.TrattaEvento.IDStrada).ToArray, "Direzione", "Direzione", True)
                If Not String.IsNullOrEmpty(Me.TrattaEvento.Direzione) Then DDL_Direzione.ValoreDB = Me.TrattaEvento.Direzione.Trim
            End If
            txt_Chilometro.ValoreDB = Me.TrattaEvento.KM

        Else
            If Me.TrattaEvento.IdRegione Then
                AUT_Regione.ValoreDB = Me.TrattaEvento.IdRegione
                AUT_Regione.Text = Me.TrattaEvento.Regione
                AUT_Provincia.ContextKey = Me.TrattaEvento.IdRegione
            End If
            If Me.TrattaEvento.IdProvincia.HasValue Then
                AUT_Provincia.ValoreDB = Me.TrattaEvento.IdProvincia
                AUT_Provincia.Text = Me.TrattaEvento.Provincia
                AUT_Comune.ContextKey = Me.TrattaEvento.IdProvincia
            End If
            If Me.TrattaEvento.IdComune.HasValue Then
                AUT_Comune.ValoreDB = Me.TrattaEvento.IdComune
                AUT_Comune.Text = Me.TrattaEvento.Comune
                Dim _ListaCirco As List(Of Zona) = ZonaController.GetCircoscizioni(Me.TrattaEvento.IdComune)
                StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(Me.TrattaEvento.IdRegione, Me.TrattaEvento.IdProvincia, _
                                                                                                      Me.TrattaEvento.IdComune, Me.TrattaEvento.IdCircoscrizione, False).ToArray, "IDTipoStrada", "TipoStrada", True)
                DDL_TipoStrada.ValoreDB = Me.TrattaEvento.IDTipoStrada
                If _ListaCirco.Count > 0 Then
                    DDL_Circoscrizione.SolaLettura = False
                    StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, _ListaCirco.ToArray, "IDCircoscrizione", "Circoscrizione", True)
                    If Me.TrattaEvento.IdCircoscrizione.HasValue Then DDL_Circoscrizione.ValoreDB = Me.TrattaEvento.IdCircoscrizione
                Else
                    DDL_Circoscrizione.Items.Clear()
                    DDL_Circoscrizione.SolaLettura = True
                End If
            End If
            txt_Indirizzo.ValoreDB = Me.TrattaEvento.Indirizzo
        End If
        If Me.TrattaEvento.Latitudine.HasValue AndAlso Me.TrattaEvento.Longitudine.HasValue Then

            HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", Me.TrattaEvento.Latitudine.ToString, Me.TrattaEvento.Longitudine.ToString)
            HL_apriMappa.Visible = True
            HD_Latitudine.ValoreDB = Me.TrattaEvento.Latitudine
            HD_Longitudine.ValoreDB = Me.TrattaEvento.Longitudine
            If String.IsNullOrEmpty(txt_Indirizzo.ValoreDB) Then
                Dim _Marker As New Entity.GoogleMarker
                _Marker.ID = 0
                Dim _Servizio As New ServizioGoogleMap

                _Marker = _Servizio.GetLocation(Double.Parse(HD_Latitudine.ValoreDB), Double.Parse(HD_Longitudine.ValoreDB))
                If Not String.IsNullOrEmpty(_Marker.Indirizzo) Then _
                txt_Indirizzo.ValoreDB = _Marker.Indirizzo.Substring(0, _Marker.Indirizzo.IndexOf(","))
            End If
        'Dim _Marker As New Entity.GoogleMarker
        '_Marker.ID = 0
        '_Marker.Latitudine = Me.TrattaEvento.Latitudine
        '_Marker.Longitudine = Me.TrattaEvento.Longitudine
        '_Marker.Indirizzo = txt_Indirizzo.ValoreDB
        '_Marker.Info_Test = txt_Indirizzo.ValoreDB
        '_Marker.Circolato = True
        '_Marker.RaggioCircolo = 200
        '_Marker.StreetView = True
        '_Marker.Zoom = True
        'BindaMappa(_Marker)
        End If
        HD_IDTratta.ValoreDB = Me.TrattaEvento.IdTratta
       

    End Sub
    Private Sub SalvaTrattaEvento()
        Dim _Tratta As Zona = Me.TrattaEvento
        GestioneOgetti.ScriviProprieta(_Tratta, "IDRegione", AUT_Regione.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Regione", AUT_Regione.Text)
        GestioneOgetti.ScriviProprieta(_Tratta, "IDProvincia", AUT_Provincia.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Provincia", AUT_Provincia.Text)
        GestioneOgetti.ScriviProprieta(_Tratta, "IDComune", AUT_Comune.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
        GestioneOgetti.ScriviProprieta(_Tratta, "IDStrada", AUT_NumeroStrada.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "NumeroStrada", AUT_NumeroStrada.Text)
        GestioneOgetti.ScriviProprieta(_Tratta, "IDCircoscrizione", DDL_Circoscrizione.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Direzione", DDL_Direzione.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "KM", txt_Chilometro.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Indirizzo", txt_Indirizzo.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "IDTratta", HD_IDTratta.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Latitudine", HD_Latitudine.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Tratta, "Longitudine", HD_Longitudine.ValoreDB)
        'If GecGoogleMapComponent2.Map IsNot Nothing AndAlso GecGoogleMapComponent2.Map.Center.Latitudine.HasValue Then
        '    GestioneOgetti.ScriviProprieta(_Tratta, "Latitudine", GecGoogleMapComponent2.Map.Center.Latitudine)
        '    GestioneOgetti.ScriviProprieta(_Tratta, "Longitudine", GecGoogleMapComponent2.Map.Center.Longitudine)
        'End If
        If chk_Autostrada.Checked Then
            Dim _TipoStrada As Zona = ZonaController.GetTipoStrada("A")
            GestioneOgetti.ScriviProprieta(_Tratta, "IDTipoStrada", _TipoStrada.IDTipoStrada)
        Else
            GestioneOgetti.ScriviProprieta(_Tratta, "IDTipoStrada", DDL_TipoStrada.ValoreDB)
        End If

    End Sub

    Private Sub Visualizzazioni(ByVal CodiceTipoStrada As String)
        If CodiceTipoStrada.ToUpper = "A".ToUpper Then
            AUT_Regione.ValoreDB = ""
            AUT_Regione.Text = ""
            AUT_Provincia.ValoreDB = ""
            AUT_Provincia.Text = ""
            AUT_Comune.ValoreDB = ""
            AUT_Comune.Text = ""
            DDL_Circoscrizione.SelectedIndex = -1
            DDL_Circoscrizione.Items.Clear()
            DDL_TipoStrada.SelectedIndex = -1
            DDL_TipoStrada.Items.Clear()
            txt_Indirizzo.ValoreDB = ""
            NoAutostradale.Visible = False
            Autostradale.Visible = True
        Else
            AUT_NumeroStrada.ValoreDB = ""
            AUT_NumeroStrada.Text = ""
            txt_Chilometro.ValoreDB = ""
            DDL_Direzione.SelectedIndex = -1
            DDL_Direzione.Items.Clear()
            NoAutostradale.Visible = True
            Autostradale.Visible = False
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If Not IsPostBack And GecGoogleMapComponent2.Map Is Nothing Then
        'Dim _Map As New Controllo.ControllerGoogleMap
        '_Map.MapTypeId = Controllo.ControllerGoogleMap.MapType.ROADMAP
        '_Map.Zoom = 5
        'Dim _Servizio As New ServizioGoogleMap
        'Dim _Center As New Entity.GoogleMarker
        '_Center = _Servizio.GetLocation("ROMA")
        '_Map.Center = _Center
        'GecGoogleMapComponent2.Map = _Map
        ' End If
    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Dim _Tratta As Zona = Nothing
            Select Case _aut.ID.ToLower
                Case "AUT_Regione".ToLower
                    AUT_Provincia.ValoreDB = ""
                    AUT_Provincia.Text = ""
                    AUT_Provincia.ContextKey = _aut.ValoreDB
                    AUT_Comune.ContextKey = ""
                    AUT_Comune.ValoreDB = ""
                    AUT_Comune.Text = ""
                    DDL_Circoscrizione.SelectedIndex = -1
                    DDL_Circoscrizione.Items.Clear()
                    DDL_Circoscrizione.SolaLettura = True
                    DDL_Direzione.SelectedIndex = -1
                    DDL_Direzione.Items.Clear()
                    DDL_TipoStrada.SelectedIndex = -1
                    DDL_TipoStrada.Items.Clear()
                    ' CaricaValoriZona(_Tratta)
                Case "AUT_Provincia".ToLower
                    _Tratta = ZonaController.GetProvincia(Integer.Parse(AUT_Provincia.ValoreDB))
                    AUT_Regione.ValoreDB = _Tratta.IdRegione
                    AUT_Regione.Text = _Tratta.Regione
                    AUT_Comune.ContextKey = AUT_Provincia.ValoreDB
                    AUT_Comune.ValoreDB = ""
                    AUT_Comune.Text = ""
                    DDL_Circoscrizione.SelectedIndex = -1
                    DDL_Circoscrizione.Items.Clear()
                    DDL_Circoscrizione.SolaLettura = True
                    DDL_Direzione.SelectedIndex = -1
                    DDL_Direzione.Items.Clear()
                    DDL_TipoStrada.SelectedIndex = -1
                    DDL_TipoStrada.Items.Clear()
                    ' CercaTratta(Nothing, Nothing)
                    'CaricaValoriZona(_Tratta)

                Case "AUT_Comune".ToLower
                    _Tratta = ZonaController.GetComune(Integer.Parse(AUT_Comune.ValoreDB))
                    AUT_Regione.ValoreDB = _Tratta.IdRegione
                    AUT_Regione.Text = _Tratta.Regione
                    AUT_Provincia.ValoreDB = _Tratta.IdProvincia
                    AUT_Provincia.Text = _Tratta.Provincia
                    DDL_Circoscrizione.SelectedIndex = -1
                    DDL_Circoscrizione.Items.Clear()
                    DDL_Direzione.SelectedIndex = -1
                    DDL_Direzione.Items.Clear()
                    DDL_TipoStrada.SelectedIndex = -1
                    DDL_TipoStrada.Items.Clear()
                    StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, ZonaController.GetCircoscizioni(_Tratta.IdComune).ToArray, "IdCircoscrizione", "Circoscrizione", True, True)
                    StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(_Tratta.IdRegione, _Tratta.IdProvincia, _Tratta.IdComune, _Tratta.IdCircoscrizione, False).ToArray, "IDTipoStrada", "TipoStrada", True, True)
                    DDL_Circoscrizione.SolaLettura = Not (DDL_Circoscrizione.Items.Count > 1)
                    ' CercaTratta(Nothing, Nothing)
                    'CaricaValoriZona(_Tratta)
                    Dim _Marker As New Entity.GoogleMarker
                    _Marker.ID = 0
                    Dim _Servizio As New ServizioGoogleMap
                    _Marker = _Servizio.GetLocation(DirectCast(Me.ValoreDB, Zona).Comune & ", Italia")
                    _Marker.Circolato = True
                    _Marker.RaggioCircolo = 200
                    _Marker.StreetView = True
                    _Marker.Zoom = True
                    BindaMappa(_Marker)
                    RaiseEvent TrattaChange(Me.ValoreDB)
                Case "AUT_NumeroStrada".ToLower
                    _Tratta = ZonaController.GetStrada(Integer.Parse(AUT_NumeroStrada.ValoreDB))
                    StrumentiControllo.RiempiListe(DDL_Direzione.Items, ZonaController.GetDirezioni(_Tratta.IDStrada).ToArray, "Direzione", "Direzione", True, True)
                    HD_IDTratta.ValoreDB = _Tratta.IdTratta
                    ' CercaTratta(Nothing, Nothing)
                    ' CaricaValoriZona(_Tratta)
            End Select

        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub

    Private Sub DDL_Circoscrizione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_Circoscrizione.SelectedIndexChanged
        Dim z As List(Of Zona) = ZonaController.GetTratte(Integer.Parse(AUT_Comune.ValoreDB), If(DDL_Circoscrizione.SelectedIndex > 0, Integer.Parse(DDL_Circoscrizione.ValoreDB), Nothing), Nothing, Nothing, Nothing, Nothing, "", 2)
        If z.Count > Obbligatorio Then HD_IDTratta.ValoreDB = z(0).IdTratta
        StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(Nothing, Nothing, Integer.Parse(AUT_Comune.ValoreDB), If(DDL_Circoscrizione.SelectedIndex > 0, Integer.Parse(DDL_Circoscrizione.ValoreDB), Nothing), False).ToArray, "IDTipoStrada", "TipoStrada", True, True)
        RaiseEvent TrattaChange(Me.ValoreDB)
    End Sub
    Private Sub DDL_TipoStrada_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_TipoStrada.SelectedIndexChanged
        Dim _IDCircoscrzione As Integer? = Nothing
        If DDL_Circoscrizione.SelectedIndex > 0 Then _IDCircoscrzione = Integer.Parse(DDL_Circoscrizione.ValoreDB)
        Dim z As List(Of Zona) = ZonaController.GetTratte(Integer.Parse(AUT_Comune.ValoreDB), _IDCircoscrzione, If(DDL_TipoStrada.SelectedIndex > 0, Integer.Parse(DDL_TipoStrada.ValoreDB), Nothing), Nothing, Nothing, Nothing, "", 2)
        If z.Count > Obbligatorio Then HD_IDTratta.ValoreDB = z(0).IdTratta
        RaiseEvent TrattaChange(Me.ValoreDB)

    End Sub
    Private Sub DDL_Direzione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDL_Direzione.SelectedIndexChanged
        Dim z As List(Of Zona) = ZonaController.GetTratte(Nothing, Nothing, Nothing, Integer.Parse(AUT_NumeroStrada.ValoreDB), If(DDL_Direzione.SelectedIndex > 0, DDL_Direzione.ValoreDB, Nothing), Decimal.Parse(txt_Chilometro.ValoreDB), "", 2)
        If z.Count > Obbligatorio Then HD_IDTratta.ValoreDB = z(0).IdTratta
       RaiseEvent TrattaChange(Me.ValoreDB)
    End Sub

    Private Sub chk_Autostrada_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chk_Autostrada.CheckedChanged
        Dim _Tratta As New Zona
        If chk_Autostrada.ValoreDB Then
            _Tratta = ZonaController.GetTipoStrada("A")
        End If
        TrattaEvento = _Tratta
        BindTrattaEvento()
    End Sub
    Public Delegate Sub TrattaChangedHandler(ByVal _Tratta As Zona)
    Public Event TrattaChange As TrattaChangedHandler
    Private Property TrattaEvento As Zona
        Get
            If ViewState("TrattaEvento") Is Nothing Then ViewState("TrattaEvento") = New Zona
            Return ViewState("TrattaEvento")
        End Get
        Set(ByVal value As Zona)
            If value IsNot Nothing Then
                DirectCast(value, Zona).Tratta = DirectCast(value, Zona).Strada & _
                If(String.IsNullOrEmpty(DirectCast(value, Zona).Uscita), "", " Uscita:" & DirectCast(value, Zona).Uscita)
            End If
            ViewState("TrattaEvento") = value
        End Set
    End Property
 
#Region "Inherits"
    Public Property CampoDB As String Implements SAControl.IGeControllo.CampoDB


    Public Property Obbligatorio As Boolean Implements SAControl.IGeControllo.Obbligatorio


    Public Property SolaLettura As Boolean Implements SAControl.IGeControllo.SolaLettura


    Public Property ValoreDB As Object Implements SAControl.IGeControllo.ValoreDB
        Get
            SalvaTrattaEvento()
            Return TrattaEvento
        End Get
        Set(ByVal value As Object)
            TrattaEvento = value
            BindTrattaEvento()
        End Set
    End Property
#End Region

   

    Private Sub txt_Chilometro_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Chilometro.TextChanged
        If Not String.IsNullOrEmpty(AUT_NumeroStrada.ValoreDB) Then
            Dim z As List(Of Zona) = ZonaController.GetTratte(Nothing, Nothing, Nothing, Integer.Parse(AUT_NumeroStrada.ValoreDB), If(DDL_Direzione.SelectedIndex > 0, DDL_Direzione.ValoreDB, Nothing), Decimal.Parse(txt_Chilometro.ValoreDB), "", 2)
            If z.Count > Obbligatorio Then HD_IDTratta.ValoreDB = z(0).IdTratta
            RaiseEvent TrattaChange(Me.ValoreDB)
        End If
    End Sub

    Private Sub txt_Indirizzo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Indirizzo.TextChanged
        Dim _Marker As New Entity.GoogleMarker
        _Marker.ID = 0
        Dim _Servizio As New ServizioGoogleMap
        _Marker = _Servizio.GetLocation(DirectCast(Me.ValoreDB, Zona).Indirizzo & ", " & DirectCast(Me.ValoreDB, Zona).Comune & ", Italia")
        If _Marker IsNot Nothing Then
            _Marker.Circolato = True
            _Marker.RaggioCircolo = 200
            _Marker.StreetView = True
            _Marker.Zoom = True
            BindaMappa(_Marker)
            ' hd_Latitudine.ValoreDB = _Marker.Latitudine
            ' HD_Longitudine.ValoreDB = _Marker.Longitudine
        End If
        RaiseEvent TrattaChange(Me.ValoreDB)
    End Sub
    Protected Sub GeoChange(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not String.IsNullOrEmpty(HD_Latitudine.ValoreDB) OrElse Not String.IsNullOrEmpty(HD_Longitudine.ValoreDB) Then
            HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", HD_Latitudine.ValoreDB, HD_Longitudine.ValoreDB)
            HL_apriMappa.Visible = True
            If String.IsNullOrEmpty(txt_Indirizzo.ValoreDB) Then
                Dim _Marker As New Entity.GoogleMarker
                _Marker.ID = 0
                Dim _Servizio As New ServizioGoogleMap

                _Marker = _Servizio.GetLocation(Double.Parse(HD_Latitudine.ValoreDB), Double.Parse(HD_Longitudine.ValoreDB))
                If Not String.IsNullOrEmpty(_Marker.Indirizzo) Then _
                txt_Indirizzo.ValoreDB = _Marker.Indirizzo.Substring(0, _Marker.Indirizzo.IndexOf(","))
            End If
        End If
    End Sub
End Class