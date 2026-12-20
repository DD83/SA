Imports SAApplication.Controller.Supporto.Anagrafica

'Imports SAApplication
'Imports SAApplication.Utility
'Imports SAApplication.Oggetti.Supporto.Elementi
'Imports SAApplication.Controller.Supporto.Elementi
'Imports SAControl.Controlli
'Imports SAControl.Componenti
'Imports SAControl
'Imports SAApplication.Eccezioni
'Imports SAApplication.Oggetti
'Imports SAApplication.Oggetti.Documenti.Componenti
'Imports SAApplication.Controller.Supporto.Anagrafica
'Imports SAApplication.Oggetti.Supporto.Anagrafica
'Imports SAApplication.Oggetti.Supporto
'Imports Doc = SAApplication.Oggetti.Documenti
'Imports SAApplication.Controller.Documenti
'Imports SAApplication.Controller
'Imports System.IO
'Imports iTextSharp.text
'Imports iTextSharp.text.html
'Imports iTextSharp.text.html.simpleparser
'Imports iTextSharp.text.pdf

'Imports SAApplication.Controller.Supporto
'Imports SAApplication.Oggetti.Documenti
'Imports System.Text

'Imports SAApplication.DataUtility.Serializzazione
''Imports PDFBuilder
Imports SAWeb.Componenti
Imports SAApplication



Partial Public Class ProveInMaster
    Inherits PaginaBase

    Private Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        'If Not IsPostBack Then prova.Checked = True
        'If Not IsPostBack Then
        '    'Ge_Auto.ValoreDB = 214
        '    'Ge_Auto.Text = "ALA ASSICURAZIONI SPA"
        '    Dim _Map As New Controllo.ControllerGoogleMap
        '    _Map.MapTypeId = Controllo.ControllerGoogleMap.MapType.ROADMAP
        '    Dim _Center As New Entity.GoogleMarker
        '    'If Me.ListaindirizziOperativi.Count > 0 Then
        '    '    _Center.Latitudine = Me.ListaindirizziOperativi(0).Latitudine
        '    '    _Center.Longitudine = Me.ListaindirizziOperativi(0).Longitudine
        '    '    _Map.Zoom = 8
        '    'Else
        '    Dim _Servizio As New ServizioGoogleMap
        '    _Center = _Servizio.GetLocation("ROMA")
        '    _Map.Zoom = 15
        '    'End If
        '    _Map.Center = _Center
        '    Dim _Markers As New List(Of Entity.GoogleMarker)
        '    Dim _Marker As New Entity.GoogleMarker
        '    _Marker.ID = 0
        '    _Marker.Latitudine = 41.883971
        '    _Marker.Longitudine = 12.517273
        '    _Marker.Indirizzo = "Via Taranto, 13"
        '    _Marker.Info_Test = "Sede in " & "Via Taranto, 13"
        '    _Marker.Circolato = True
        '    _Marker.RaggioCircolo = 10
        '    _Marker.StreetView = True
        '    _Marker.Zoom = True
        '    _Markers.Add(_Marker)
        '    '
        '    'For Each _indirizzo As Indirizzo In Me.ListaindirizziOperativi
        '    '    Dim _Marker As New Entity.GoogleMarker
        '    '    _Marker.ID = _indirizzo.ID
        '    '    _Marker.Latitudine = _indirizzo.Latitudine
        '    '    _Marker.Longitudine = _indirizzo.Longitudine
        '    '    _Marker.Indirizzo = _indirizzo.TestualePostaleHTML
        '    '    _Marker.Info_Test = "Sede in " & _indirizzo.TestualePostaleHTML
        '    '    _Marker.Circolato = True
        '    '    _Marker.StreetView = True
        '    '    _Markers.Add(_Marker)
        '    'Next
        '    _Map.MarkList = _Markers
        '    GecGoogleMapComponent2.Map = _Map
        '    ' aaa.ValoreDB = PersonaController.getOggetto(1331)
        'End If

        'GeRicercaFogliaPopUp1.CodiceTipoElementoPredefinito = "unita"
    End Sub


    'Private Sub AsyncFileUpload1_UploadedComplete(ByVal sender As Object, ByVal e As AjaxControlToolkit.AsyncFileUploadEventArgs) Handles AsyncFileUpload1.UploadedComplete
    '    'Dim b As Byte() = AsyncFileUpload1.FileBytes
    '    'Dim s As System.IO.Stream = AsyncFileUpload1.FileContent
    '    'Response.Write(b.Length)
    '    'Dim r As New SAApplication.Oggetti.Supporto.Risorsa
    '    'r.ByteData = b
    '    'r.NomeFile = AsyncFileUpload1.FileName
    '    'AsyncFileUpload1
    '    'If AsyncFileUpload1.GetBytesFromStream.Lenght > 0 Then
    '    'If AsyncFileUpload1.FileBytes.PostedFile IsNot Nothing Then

    '    '        End If
    '    'System.Threading.Thread.Sleep(5000)
    '    'If AsyncFileUpload1.HasFile Then
    '    '    Response.Write(e.filename)
    '    'End If

    'End Sub

    'Private Sub cmd_vai_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_vai.Click
    '    Dim b As Byte() = AsyncFileUpload1.FileBytes
    '    Response.Write(b.Length)
    'End Sub

    'Private Sub prova_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles prova.CheckedChanged
    '    Dim i As Integer = 1
    'End Sub


    'Private Sub AutoCompleteExtender1_ValoreSettato(ByVal sender As Object, ByVal Value As Object) Handles AutoCompleteExtender1.ValoreSettato
    '    Dim pp As String = sender.ID
    'End Sub





    'Private Sub Ge_Auto_ValoreSettato(ByVal sender As Object, ByVal Value As Object) Handles Ge_Auto.ValoreSettato
    '    Dim pp As String = DirectCast(sender, GeAutoCompleter).ValoreDB
    'End Sub

    'Private Sub GeAutoCompleter1_ValoreSettato(ByVal sender As Object, ByVal Value As Object) Handles GeAutoCompleter1.ValoreSettato
    '    Dim pp As String = DirectCast(sender, GeAutoCompleter).ValoreDB
    'End Sub

    'Private Sub chk_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chk.CheckedChanged
    '    Dim _pippo As String = "bt_pippo2"
    'End Sub

    'Private Sub txt_Data_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Data.TextChanged
    '    ' Dim _Pra As New SAApplication.Oggetti.Documenti.Componenti.InterventoPratica
    '    ' SAApplication.Utility.GestioneOgetti.ScriviProprieta(_Pra, "DataChiamata", txt_Data.ValoreDB)
    '    'txt_Data.ValoreDB = _Pra.DataChiamata
    'End Sub

    'Private Sub GecGoogleMapComponent2_DragEvent(ByVal sender As Object) Handles GecGoogleMapComponent2.DragEvent
    '    Dim pippo152 As String = ""
    'End Sub

    'Private Sub bt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bt.Click
    '    Dim DM As New DataManager
    '    Try
    '        DM.BeginTrans()
    '        SAApplication.Controller.Documenti.TrasparenzaController.UpdateModulo(DM, 1, 153474, 1340, 1)
    '        DM.CommitTrans()
    '    Catch ex As Exception
    '    Finally
    '        DM.Dispose()
    '    End Try

    'End Sub
End Class


