Imports SAApplication
Imports SAApplication.DataUtility.Serializzazione
Imports SAWeb.Entity
Imports System.ComponentModel
Namespace Componenti
    Public Class GecGoogleMapComponent
        Inherits System.Web.UI.UserControl
        Implements IPostBackEventHandler

        Public Delegate Sub DragEventHandler(ByVal sender As Object)
        Public Event DragEvent As DragEventHandler
        Public Delegate Sub ZoomEventHandler(ByVal sender As Object)
        Public Event ZoomEvent As ZoomEventHandler

        Protected Friend Property Width() As String
            Get
                Return ViewState("Width")
            End Get
            Set(ByVal value As String)
                ViewState("Width") = value
            End Set
        End Property

        Protected Friend Property Height() As String
            Get
                Return ViewState("Height")
            End Get
            Set(ByVal value As String)
                ViewState("Height") = value
            End Set
        End Property

        Public Property Center As GoogleMarker
            Get
                Return ViewState("Center")
            End Get
            Set(ByVal value As GoogleMarker)
                ViewState("Center") = value
            End Set
        End Property
        Public Property Map() As Controllo.ControllerGoogleMap
            Get
                If String.IsNullOrEmpty(MappaGoogle.ValoreDB) Then Return Nothing
                Return LeggiDatiTemporanei(Integer.Parse(MappaGoogle.ValoreDB))
            End Get
            Set(ByVal Value As Controllo.ControllerGoogleMap)
                MappaGoogle.ValoreDB = SalvaDatiTemporanei(Value)
            End Set
        End Property
        Protected Friend Property PrimoLoad() As Boolean
            Get
                If ViewState("PrimoLoad") Is Nothing Then ViewState("PrimoLoad") = True
                Return ViewState("PrimoLoad")
            End Get
            Set(ByVal value As Boolean)
                ViewState("PrimoLoad") = value
            End Set
        End Property
        Public Enum GrandezzeMappa
            GRANDE
            MEDIA
            PICCOLA
        End Enum
        Private _GrandezzaMappa As GrandezzeMappa

        <Description("TipoCampo"), DefaultValue(GrandezzeMappa.MEDIA), Category("Appearance")> _
        Public Property GrandezzaMappa() As GrandezzeMappa
            Get
                Return Me._GrandezzaMappa
            End Get
            Set(ByVal value As GrandezzeMappa)
                Me._GrandezzaMappa = value
            End Set
        End Property
        Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If PrimoLoad Then
                ResizeMappa()
                Page.ClientScript.RegisterStartupScript(Page.[GetType](), "onLoadCall", "<script language='javascript' type='text/javascript'> initializeGoogle('" & MappaGoogle.ClientID & "'); </script>")
                PrimoLoad = False
            End If
            Dim js As New HtmlGenericControl("script")
            js.Attributes("type") = "text/javascript"
            js.Attributes("src") = Utility.Varie.RootApplicazione & "/js/GoogleMapScripts.js"
            Page.Header.Controls.Add(js)
            'js = New HtmlGenericControl("script")
            'js.Attributes("type") = "text/javascript"
            'js.Attributes("src") = Utility.Varie.RootApplicazione & "/js/jquery-1.7.1.js"
            'Page.Header.Controls.Add(js)
            js = New HtmlGenericControl("script")
            js.Attributes("type") = "text/javascript"
            js.Attributes("src") = "http://maps.googleapis.com/maps/api/js?sensor=false"
            Page.Header.Controls.Add(js)
            Dim cs As ClientScriptManager = Page.ClientScript
            'Dim ms As String = "function DragEvent(){" & cs.GetPostBackEventReference(Me, "Drag") & "}"
            Dim ms As String = "function DragEvent(){document.getElementById('" & txt_MapEvent.ClientID & "').value='Drag'; " & _
                                "document.getElementById('" & PP.ClientID.TrimEnd("Chk") & "Hf').checked=!(document.getElementById('" & PP.ClientID.TrimEnd("Chk") & "Hf').checked);" & _
                                "__doPostBack('" & PP.ClientID & "', 'CheckedChanged');}"

            ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), _
                                "DragEvent", ms, True)
            ' Dim ms2 As String = "function ZoomEvent(){" & cs.GetPostBackEventReference(Me, "Zoom") & "}"
            Dim ms2 As String = "function ZoomEvent(){document.getElementById('" & txt_MapEvent.ClientID & "').value='Zoom'; " & _
                                "document.getElementById('" & PP.ClientID.TrimEnd("Chk") & "Hf').checked=!(document.getElementById('" & PP.ClientID.TrimEnd("Chk") & "Hf').checked);" & _
                                "__doPostBack('" & PP.ClientID & "', 'CheckedChanged');}"
            ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), _
                                "ZoomEvent", ms2, True)
            If Not PrimoLoad Then _
                ScriptManager.RegisterClientScriptBlock(Me, Me.Page.GetType(), "formatterScript", " initializeGoogle('" & MappaGoogle.ClientID & "');", True)


        End Sub

        Public Sub RaisePostBackEvent(ByVal eventArgument As String) Implements System.Web.UI.IPostBackEventHandler.RaisePostBackEvent
            Select Case eventArgument.ToUpper
                Case "Drag".ToUpper
                    RaiseEvent DragEvent(Me)
                Case "Zoom".ToUpper
                    RaiseEvent ZoomEvent(Me)
            End Select
        End Sub
        Public Colors() As String = {"#FF0000", "#800000", "#000080", "#808000", "#C0C0C0", "#008080", "#FFFF00", _
                                     "00FFFF", "#0000FF", "#FF00FF", "#808080", "#808080", "#008000", " #00FF00"}

        Public Sub ResizeMappa()
            Select Case Me.GrandezzaMappa
                Case GrandezzeMappa.GRANDE
                    Me.Width = "550px"
                    Me.Height = "700px"
                Case GrandezzeMappa.MEDIA
                    Me.Width = "400px"
                    Me.Height = "400px"
                Case GrandezzeMappa.PICCOLA
                    Me.Width = "250px"
                    Me.Height = "250px"
            End Select
        End Sub
        Protected Friend Function setWidth() As String
            Return Me.Width
        End Function
        Protected Friend Function setHeight() As String
            Return Me.Width
        End Function

        Private Sub PP_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PP.CheckedChanged
            Select Case txt_MapEvent.Text.ToUpper
                Case "Drag".ToUpper
                    RaiseEvent DragEvent(Me)
                Case "Zoom".ToUpper
                    RaiseEvent ZoomEvent(Me)
            End Select
        End Sub
    End Class
End Namespace
