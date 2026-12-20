Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAControl.Utility

' Per consentire la chiamata di questo servizio Web dallo script utilizzando ASP.NET AJAX, rimuovere il commento dalla riga seguente.
<System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")> _
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class ServiziWeb
    Inherits System.Web.Services.WebService

#Region "Gestione Fornitori Intervenuti"

    <WebMethod()> _
    Public Function getContattiFornitori(ByVal contextKey As String) As String

        Dim forni As Fornitore = FornitoreController.getOggetto(CInt(contextKey))
        Dim _Contatti As List(Of Contatto) = forni.Persona.Contatti
        Dim indirizzo As Indirizzo = forni.Persona.IndirizzoResidenza

        Dim s As New StringBuilder
        s.Append("<b>" & forni.Persona.Denominazione & "</b>")

        If indirizzo IsNot Nothing AndAlso indirizzo.ID.HasValue Then
            With indirizzo
                s.Append("<br/>")
                s.Append(.Indirizzo)
                If .Civico <> "" Then s.Append(", " & indirizzo.Civico)
                s.Append(" " & indirizzo.Cap)
                s.Append(" " & indirizzo.Comune)
                s.Append(" (" & indirizzo.SiglaProvincia & ")")
            End With
        End If
        s.Append("<hr />")

        If forni.TipoFornitore.Codice = "CLO" Then
            s.Append("Numero iscrizione albo: " & forni.NumeroIscrizioneAlbo)
            s.Append("<hr />")
            If forni.Trasparenza.HasValue AndAlso forni.Trasparenza.Value Then
                s.Append("CLO <b>Abilitato</b> Trasparenza")
            Else
                s.Append("CLO <b>NON Abilitato</b> Trasparenza")
            End If
            s.Append("<hr />")
        End If

        For Each c As Contatto In _Contatti
            Dim i As System.Web.UI.WebControls.Image = Nothing
            Select Case c.TipoContatto.Codice.ToLower
                Case "tel"
                    i = New Image
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/tel.png")
                    i.ToolTip = "Telefono"
                Case "fax"
                    i = New Image
                    i.ToolTip = "Fax"
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/fax.png")
                Case "cel"
                    i = New Image
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/cell.png")
                    i.ToolTip = "Cellulare"
                Case "email"
                    i = New Image
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/email.png")
                    i.ToolTip = "email"
            End Select
            If i IsNot Nothing Then
                i.Style.Add("margin", "1px 0")
                s.Append(DisegnoControlli.getRenderControl(i))
            End If

            s.Append("&nbsp;<b>" & c.TipoContatto.DescrizioneTipo.Trim & "</b>: " + c.Valore.Trim())
            s.Append("<br />")
        Next
        Dim risultato As String = s.ToString

        If risultato.EndsWith("<br />") Then risultato = risultato.Substring(0, risultato.Length - 6)

        Return risultato

    End Function



    '<WebMethod()> _
    'Public Function getNoteFornitoriSalaOperativa(ByVal contextKey As String) As String
    '    Dim id As Integer = CInt(contextKey)
    '    Dim o As Fornitore = FornitoreController.getOggetto(id)

    '    Return "<b>Note sala operativa</b><hr />" & o.NoteSalaOperativa
    'End Function

#End Region



#Region "Gestione Assicurazioni"

    <WebMethod()> _
    Public Function getContattiAssicurazione(ByVal contextKey As String) As String

        Dim _Assi As Assicurazione = AssicurazioneController.getOggetto(CInt(contextKey))
        Dim _Contatti As List(Of Contatto) = _Assi.Persona.Contatti
        Dim indirizzo As Indirizzo = _Assi.Persona.IndirizzoResidenza

        Dim s As New StringBuilder
        s.Append("<b>" & _Assi.Persona.Denominazione & "</b>")

        If indirizzo IsNot Nothing AndAlso indirizzo.ID.HasValue Then
            With indirizzo
                s.Append("<br/>")
                s.Append(.Indirizzo)
                If .Civico <> "" Then s.Append(", " & indirizzo.Civico)
                s.Append(" " & indirizzo.Cap)
                s.Append(" " & indirizzo.Comune)
                s.Append(" (" & indirizzo.SiglaProvincia & ")")
            End With
        End If
        s.Append("<hr />")

        For Each c As Contatto In _Contatti
            Dim i As System.Web.UI.WebControls.Image = Nothing
            Select Case c.TipoContatto.Codice.ToLower
                Case "tel"
                    i = New Image
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/tel.png")
                    i.ToolTip = "Telefono"
                Case "fax"
                    i = New Image
                    i.ToolTip = "Fax"
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/fax.png")
                Case "cel"
                    i = New Image
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/cell.png")
                    i.ToolTip = "Cellulare"
                Case "email"
                    i = New Image
                    i.ImageUrl = i.ResolveUrl("~/images/Contatti/email.png")
                    i.ToolTip = "email"
            End Select
            If i IsNot Nothing Then
                i.Style.Add("margin", "1px 0")
                s.Append(DisegnoControlli.getRenderControl(i))
            End If

            s.Append("&nbsp;<b>" & c.TipoContatto.DescrizioneTipo.Trim & "</b>: " + c.Valore.Trim())
            s.Append("<br />")
        Next
        Dim risultato As String = s.ToString

        If risultato.EndsWith("<br />") Then risultato = risultato.Substring(0, risultato.Length - 6)

        Return risultato

    End Function
#End Region

#Region "Gestione Liquidatore pratica"

    <WebMethod()> _
    Public Function getContattiLiquidatore(ByVal contextKey As String) As String

        Dim _liquidatore As Liquidatore = LiquidatoreController.getOggetto(CInt(contextKey))

        Dim _Contatti As List(Of Contatto) = _liquidatore.Fornitore.Persona.Contatti
        Dim indirizzo As Indirizzo = _liquidatore.Fornitore.Persona.IndirizzoResidenza

        Dim s As New StringBuilder
        s.Append("Liquidatore: <b>" & _liquidatore.Cognome & " " & _liquidatore.Nome & "</b>")
        s.Append("<br /><br />")

        If Not String.IsNullOrEmpty(_liquidatore.Cellulare) Then
            ScriviContatto(s, "cel", "Cellulare", _liquidatore.Cellulare)
        End If
        If Not String.IsNullOrEmpty(_liquidatore.Telefono) Then
            ScriviContatto(s, "tel", "Telefono", _liquidatore.Telefono)
        End If
        If Not String.IsNullOrEmpty(_liquidatore.Fax) Then
            ScriviContatto(s, "fax", "Fax", _liquidatore.Fax)
        End If
        If Not String.IsNullOrEmpty(_liquidatore.Email) Then
            ScriviContatto(s, "email", "Email", _liquidatore.Email)
        End If
        If Not String.IsNullOrEmpty(_liquidatore.Pec) Then
            ScriviContatto(s, "pec", "Pec", _liquidatore.Pec)
        End If

        If Not String.IsNullOrEmpty(_liquidatore.Note) Then

            s.Append("<br/>")
            s.Append("<b>Note:</b>")
            s.Append("<br/>")
            s.Append(_liquidatore.Note)
        End If
        s.Append("<hr />")
        s.Append("Centro liquidazione: <b>" & _liquidatore.Fornitore.Persona.Denominazione & "</b>")

        If indirizzo IsNot Nothing AndAlso indirizzo.ID.HasValue Then
            With indirizzo
                s.Append("<br/><br />")
                s.Append(.Indirizzo)
                If .Civico <> "" Then s.Append(", " & indirizzo.Civico)
                s.Append(" " & indirizzo.Cap)
                s.Append(" " & indirizzo.Comune)
                s.Append(" (" & indirizzo.SiglaProvincia & ")")
            End With
        End If
        s.Append("<br/><br />")


        For Each c As Contatto In _Contatti
            ScriviContatto(s, c.TipoContatto.Codice, c.TipoContatto.DescrizioneTipo, c.Valore)
        Next
        Dim risultato As String = s.ToString

        If risultato.EndsWith("<br />") Then risultato = risultato.Substring(0, risultato.Length - 6)

        Return risultato

    End Function
    Private Sub ScriviContatto(ByRef s As StringBuilder, Codice As String, TipoContatto As String, Valore As String)
        Dim i As System.Web.UI.WebControls.Image = Nothing
        Select Case Codice.ToLower
            Case "tel"
                i = New Image
                i.ImageUrl = i.ResolveUrl("~/images/Contatti/tel.png")
                i.ToolTip = "Telefono"
            Case "fax"
                i = New Image
                i.ToolTip = "Fax"
                i.ImageUrl = i.ResolveUrl("~/images/Contatti/fax.png")
            Case "cel"
                i = New Image
                i.ImageUrl = i.ResolveUrl("~/images/Contatti/cell.png")
                i.ToolTip = "Cellulare"
            Case "email"
                i = New Image
                i.ImageUrl = i.ResolveUrl("~/images/Contatti/email.png")
                i.ToolTip = "email"
            Case "pec"
                i = New Image
                i.ImageUrl = i.ResolveUrl("~/images/Simboli/pec.png")
                i.ToolTip = "Pec"
        End Select
        If i IsNot Nothing Then
            i.Style.Add("margin", "1px 0")
            s.Append(DisegnoControlli.getRenderControl(i))
        End If

        s.Append("&nbsp;<b>" & TipoContatto.Trim & "</b>: " + Valore.Trim())
        s.Append("<br />")
    End Sub


    '<WebMethod()> _
    'Public Function getNoteFornitoriSalaOperativa(ByVal contextKey As String) As String
    '    Dim id As Integer = CInt(contextKey)
    '    Dim o As Fornitore = FornitoreController.getOggetto(id)

    '    Return "<b>Note sala operativa</b><hr />" & o.NoteSalaOperativa
    'End Function

#End Region



    '<WebMethod()> _
    'Public Function ZoomImmagine(ByVal contextKey As String) As String
    '    Dim s As New StringBuilder
    '    Dim i As System.Web.UI.WebControls.Image = Nothing
    '    Select Case contextKey.ToLower
    '        Case "Macchina".ToLower
    '            i = New Image
    '            i.ImageUrl = i.ResolveUrl("~/images/simboli/Macchina.PNG")
    '            i.ToolTip = "Macchina"
    '        Case "Moto".ToLower
    '            i = New Image
    '            i.ToolTip = "Moto"
    '            i.ImageUrl = i.ResolveUrl("~/images/simboli/MOTO.PNG")
    '    End Select
    '    If i IsNot Nothing Then
    '        i.Style.Add("margin", "1px 0")
    '        s.Append(DisegnoControlli.getRenderControl(i))
    '    End If

    '    Dim risultato As String = s.ToString


    '    Return risultato

    'End Function

#Region "Google Maps"


    <WebMethod(EnableSession:=False)> _
    Public Sub SetLatLon(ByVal pID As String, ByVal pLatitude As Double, ByVal pLongitude As Double, ByVal IdNuovo As Integer, ByVal IdVecchio As Integer)
        'Dim objGoogleNew As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT"), GoogleObject)
        'Dim objGoogleOld As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT_OLD"), GoogleObject)

        Dim objGoogleNew As GoogleObject = DirectCast(LeggiDatiTemporanei(IdNuovo), GoogleObject)
        Dim objGoogleOld As GoogleObject = DirectCast(LeggiDatiTemporanei(IdVecchio), GoogleObject)

        objGoogleNew.Points(pID).Latitude = pLatitude
        objGoogleNew.Points(pID).Longitude = pLongitude
        objGoogleOld.Points(pID).Latitude = pLatitude
        objGoogleOld.Points(pID).Longitude = pLongitude
    End Sub

    'This method will be used once map centering is complete. This will set RecenterMap flag to false. So next time map will not recenter automatically.
    <WebMethod(EnableSession:=False)> _
    Public Sub RecenterMapComplete(ByVal IdNuovo As Integer, ByVal IdVecchio As Integer)
        'Dim objGoogleNew As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT"), GoogleObject)
        'Dim objGoogleOld As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT_OLD"), GoogleObject)
        Dim objGoogleNew As GoogleObject = DirectCast(LeggiDatiTemporanei(IdNuovo), GoogleObject)
        Dim objGoogleOld As GoogleObject = DirectCast(LeggiDatiTemporanei(IdVecchio), GoogleObject)

        objGoogleNew.RecenterMap = False
        objGoogleOld.RecenterMap = False
    End Sub

    <WebMethod(EnableSession:=False)> _
    Public Function GetGoogleObject(ByVal IdNuovo As Integer, ByVal IdVecchio As Integer) As GoogleObject
        'Dim objGoogle As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT"), GoogleObject)
        Dim objGoogle As GoogleObject = DirectCast(LeggiDatiTemporanei(IdNuovo), GoogleObject)

        IdVecchio = SalvaDatiTemporanei(New GoogleObject(objGoogle))
        'System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT_OLD") = New GoogleObject(objGoogle)
        Return objGoogle
    End Function

    <WebMethod(EnableSession:=False)> _
    Public Function GetOptimizedGoogleObject(ByVal IdNuovo As Integer, ByVal IdVecchio As Integer) As GoogleObject
        'Dim objGoogleNew As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT"), GoogleObject)
        'Dim objGoogleOld As GoogleObject = DirectCast(System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT_OLD"), GoogleObject)
        Dim objGoogleNew As GoogleObject = DirectCast(LeggiDatiTemporanei(IdNuovo), GoogleObject)
        Dim objGoogleOld As GoogleObject = DirectCast(LeggiDatiTemporanei(IdVecchio), GoogleObject)

        Dim objGoogle As New GoogleObject()

        If objGoogleOld IsNot Nothing Then
            For i As Integer = 0 To objGoogleNew.Points.Count - 1
                Dim pointStatus As String = ""
                Dim NewPoint As GooglePoint = objGoogleNew.Points(i)
                Dim OldPoint As GooglePoint = objGoogleOld.Points(NewPoint.ID)
                'if old point not found, means this is a new point.
                If OldPoint Is Nothing Then
                    'New
                    pointStatus = "N"
                Else
                    'If old point found and old not equal to new point, means it's value is changed.
                    If Not OldPoint.Equals(NewPoint) Then
                        'Changed
                        pointStatus = "C"
                    End If
                    'Remove found point from old object. This is to reduce iteration in next loop.
                    objGoogleOld.Points.Remove(OldPoint.ID)
                End If
                If pointStatus <> "" Then
                    'If new point is changed, add it in list which is to be sent to client.
                    NewPoint.PointStatus = pointStatus
                    objGoogle.Points.Add(NewPoint)
                End If
            Next
            'Loop through rest of old points to mark them as deleted.
            For i As Integer = 0 To objGoogleOld.Points.Count - 1
                Dim OldPoint As GooglePoint = objGoogleOld.Points(i)
                OldPoint.PointStatus = "D"
                objGoogle.Points.Add(OldPoint)
            Next

            '********************************************
            For i As Integer = 0 To objGoogleNew.Polylines.Count - 1
                Dim lineStatus As String = ""
                Dim NewLine As GooglePolyline = objGoogleNew.Polylines(i)
                Dim OldLine As GooglePolyline = objGoogleOld.Polylines(NewLine.ID)
                'if old point not found, means this is a new point.
                If OldLine Is Nothing Then
                    'New
                    lineStatus = "N"
                Else
                    'If old point found and old not equal to new point, means it's value is changed.
                    If Not OldLine.Equals(NewLine) Then
                        'Changed
                        lineStatus = "C"
                    End If
                    'Remove found point from old object. This is to reduce iteration in next loop.
                    objGoogleOld.Polylines.Remove(OldLine.ID)
                End If
                If lineStatus <> "" Then
                    'If new point is changed, add it in list which is to be sent to client.
                    NewLine.LineStatus = lineStatus
                    objGoogle.Polylines.Add(NewLine)
                End If
            Next
            'Loop through rest of old points to mark them as deleted.
            For i As Integer = 0 To objGoogleOld.Polylines.Count - 1
                Dim OldPolyline As GooglePolyline = objGoogleOld.Polylines(i)
                OldPolyline.LineStatus = "D"
                objGoogle.Polylines.Add(OldPolyline)
            Next

            '********************************************
            For i As Integer = 0 To objGoogleNew.Polygons.Count - 1
                Dim gonStatus As String = ""
                Dim NewGon As GooglePolygon = objGoogleNew.Polygons(i)
                Dim OldGon As GooglePolygon = objGoogleOld.Polygons(NewGon.ID)
                'if old point not found, means this is a new point.
                If OldGon Is Nothing Then
                    'New
                    gonStatus = "N"
                Else
                    'If old point found and old not equal to new point, means it's value is changed.
                    If Not OldGon.Equals(NewGon) Then
                        'Changed
                        gonStatus = "C"
                    End If
                    'Remove found point from old object. This is to reduce iteration in next loop.
                    objGoogleOld.Polygons.Remove(OldGon.ID)
                End If
                If gonStatus <> "" Then
                    'If new point is changed, add it in list which is to be sent to client.
                    NewGon.Status = gonStatus
                    objGoogle.Polygons.Add(NewGon)
                End If
            Next
            'Loop through rest of old points to mark them as deleted.
            For i As Integer = 0 To objGoogleOld.Polygons.Count - 1
                Dim OldPolygon As GooglePolygon = objGoogleOld.Polygons(i)
                OldPolygon.Status = "D"
                objGoogle.Polygons.Add(OldPolygon)
            Next
        End If

        objGoogle.CenterPoint = objGoogleNew.CenterPoint
        objGoogle.ZoomLevel = objGoogleNew.ZoomLevel
        objGoogle.ShowTraffic = objGoogleNew.ShowTraffic
        objGoogle.RecenterMap = objGoogleNew.RecenterMap
        objGoogle.MapType = objGoogleNew.MapType
        objGoogle.AutomaticBoundaryAndZoom = objGoogleNew.AutomaticBoundaryAndZoom
        'Save new Google object state in session variable.
        'System.Web.HttpContext.Current.Session["GOOGLE_MAP_OBJECT_OLD"] = objGoogleNew;
        'System.Web.HttpContext.Current.Session("GOOGLE_MAP_OBJECT_OLD") = New GoogleObject(objGoogleNew)
        IdVecchio = SalvaDatiTemporanei(New GoogleObject(objGoogleNew))


        Return objGoogle
    End Function

#End Region


End Class