Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports System.ComponentModel.Component

Namespace Componenti


    <ToolboxData("<{0}:GePannello runat=server></{0}:GePannello>"), _
    System.Drawing.ToolboxBitmap(GetType(System.Web.UI.WebControls.Panel))> _
    <ParseChildren(False)> _
    <PersistChildren(True)> _
    Public Class GePannello
        Inherits Panel
        Implements INamingContainer


        Private _Titolo As String = String.Empty
        Private _StileCentrale As Boolean = False
        Private _ImageUrl As String = String.Empty
        Private _MarginBottom As Integer = 10
        Public Property MarginBottom() As Integer
            Get
                Return Me._MarginBottom
            End Get
            Set(ByVal value As Integer)
                Me._MarginBottom = value
            End Set
        End Property

        <Description("Testo di Titolo del pannello"), DefaultValue(""), Category("Appearance"), _
        DesignerSerializationVisibility(DesignerSerializationVisibility.Content), _
        PersistenceMode(PersistenceMode.InnerProperty)> _
        Public Property Titolo() As String
            Get
                Return Me._Titolo
            End Get
            Set(ByVal value As String)
                Me._Titolo = value
            End Set
        End Property
        <Description("Stile Centrale"), DefaultValue(False), Category("Appearance")> _
        Public Property StileCentrale() As Boolean
            Get
                Return Me._StileCentrale
            End Get
            Set(ByVal value As Boolean)
                Me._StileCentrale = value

            End Set
        End Property
        <Description("Immagine del pannello"), DefaultValue(""), Category("Appearance")> _
        Public Property ImageUrl() As String
            Get
                Return Me._ImageUrl
            End Get
            Set(ByVal value As String)
                Me._ImageUrl = value
            End Set
        End Property


        Private Sub GePannello_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            Me.CssClass = "Box"
        End Sub


        Protected Overrides Sub RenderContents(ByVal writer As HtmlTextWriter)

            Dim sbOut As New StringBuilder
            Dim img As New System.Web.UI.WebControls.Image

            Dim Css As String = IIf(Me.StileCentrale, "BoxCentrale", "Box")

            sbOut.Append("<table class='" & Css & "' style='margin-bottom:" & Me.MarginBottom & "px'>" & vbCr)
            sbOut.Append("<tr>" & vbCr)
            sbOut.Append("<td class='Testa1'></td>" & vbCrLf)
            sbOut.Append("<td class='Testa2'>" & vbCrLf)
            If Me.ImageUrl <> String.Empty Then
                Dim PathFisico As String = System.Web.HttpContext.Current.Server.MapPath(Me.ImageUrl)
                If System.IO.File.Exists(PathFisico) Then
                    img.AlternateText = Me.Titolo
                    img.ToolTip = Me.Titolo
                    img.ImageUrl = Me.ImageUrl
                    img.Height = Unit.Pixel(12)
                    Dim sbImg As New StringBuilder
                    img.RenderControl(New HtmlTextWriter(New StringWriter(sbImg)))
                    sbOut.Append(sbImg.ToString & vbCrLf)
                End If
            End If
            sbOut.Append(_Titolo & vbCrLf)
            sbOut.Append("</td>" & vbCrLf)
            sbOut.Append("<td class='Testa3'></td>" & vbCrLf)
            sbOut.Append("</tr>" & vbCrLf)
            sbOut.Append("<tr>" & vbCrLf)
            sbOut.Append("<td class='Centro1'></td>" & vbCrLf)
            sbOut.Append("<td class='Centro2'>" & vbCrLf)

            writer.Write(sbOut.ToString)

            If HasControls() Then
                Me.RenderChildren(writer)
            End If

            sbOut = New StringBuilder
            sbOut.Append("</td>" & vbCrLf)
            sbOut.Append("<td class='Centro3'></td>" & vbCrLf)
            sbOut.Append("</tr>" & vbCrLf)
            sbOut.Append("<tr>" & vbCrLf)
            sbOut.Append("<td class='Piede1'></td>" & vbCrLf)
            sbOut.Append("<td class='Piede2'></td>" & vbCrLf)
            sbOut.Append("<td class='Piede3'></td>" & vbCrLf)
            sbOut.Append("</tr>" & vbCrLf)
            sbOut.Append("</table>" & vbCrLf)

            writer.Write(sbOut.ToString)


        End Sub



    End Class
End Namespace