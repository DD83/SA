Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli


    <ToolboxData("<{0}:GeLinkButton runat=server></{0}:GeLinkButton>"), _
    ToolboxBitmap(GetType(LinkButton))> _
    Public Class GeLinkButton
        Inherits LinkButton
        Implements IGeControllo

        Dim _ImageUrl As String = String.Empty
        Dim _ImageRight As Boolean = False
        Dim _SingoloClickContainer As String = String.Empty
        Dim lblWait As GeLabel = Nothing
       

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Content), _
PersistenceMode(PersistenceMode.InnerProperty), _
Bindable(True), Category("Appearance")> _
        Property ImageUrl() As String
            Get
                Return _ImageUrl
            End Get
            Set(ByVal value As String)
                _ImageUrl = value
            End Set
        End Property
        Property ImageRight() As Boolean
            Get
                Return _ImageRight
            End Get
            Set(ByVal value As Boolean)
                _ImageRight = value
            End Set

        End Property
        Property SingoloClickContainer() As String
            Get
                Return _SingoloClickContainer
            End Get
            Set(ByVal value As String)
                _SingoloClickContainer = value
            End Set
        End Property
      
#Region "Proprietà Interfaccia"
        Private _CampoDB As String = Nothing
        Private _ValoreDB As Object = Nothing

        Public Property CampoDB() As String Implements IGeControllo.CampoDB
            Get
                Return Me._CampoDB
            End Get
            Set(ByVal value As String)
                Me._CampoDB = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get
                Return Nothing
            End Get
            Set(ByVal value As Object)

            End Set
        End Property
        Public Property Obbligatorio() As Boolean Implements IGeControllo.Obbligatorio
            Get
                Return ViewState("_Obbligatorio")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_Obbligatorio") = value
            End Set
        End Property


        Public Property SolaLettura() As Boolean Implements IGeControllo.SolaLettura
            Get
                Return ViewState("_SolaLettura")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_SolaLettura") = value
            End Set
        End Property
#End Region

     
        Private Sub GeLinkButton_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            If Not String.IsNullOrEmpty(Me.SingoloClickContainer) Then

                If Not Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType, "SingoloClick") Then
                    Dim js As New StringBuilder

                    js.AppendLine("function SingoloClick(link) {")
                    'js.AppendLine("alert('in');")
                    js.AppendLine(" if(Page_ClientValidate() == true) {")
                    js.AppendLine("     var ul = document.getElementById('" & Me.SingoloClickContainer & "');")
                    'js.AppendLine("     alert(ul.id);")
                    js.AppendLine("     var arr = new Array();")
                    js.AppendLine("     arr = ul.getElementsByTagName('li');")
                    'js.AppendLine("     alert(arr.size());")
                    js.AppendLine("     for(var j=0;j<arr.length;j++) {")
                    js.AppendLine("         if (arr(j).innerText!='')")
                    js.AppendLine("         {")
                    'js.AppendLine("             alert(ul.id);")
                    js.AppendLine("             var aa = arr(j).getElementsByTagName('a');")
                    'js.AppendLine("             alert(aa.length);")
                    js.AppendLine("             var ai = arr(j).getElementsByTagName('img');")
                    'js.AppendLine("             alert(ai.length);")
                    js.AppendLine("             var as = arr(j).getElementsByTagName('span');")
                    'js.AppendLine("             alert(as.length);")
                    js.AppendLine("             if (aa.length>0 && ai.length>0 && as.length>0){")
                    'js.AppendLine("                 alert('entratel');")
                    js.AppendLine("                 var a = aa(0);")
                    js.AppendLine("                 var i = ai(0);")
                    js.AppendLine("                 var s = as(0);")
                    'js.AppendLine("                 alert(i.id);")
                    'js.AppendLine("                 alert(s.id);")
                    js.AppendLine("                 if (a.id==link.id) {")
                    js.AppendLine("                     var indi=i.src.substring(0, i.src.lastIndexOf('images/'));")
                    js.AppendLine("                     i.src=indi+'/images/ajax-loader.gif';")
                    js.AppendLine("                 }")
                    js.AppendLine("                 i.style.display = '';")
                    js.AppendLine("                 a.style.display = 'none';")
                    js.AppendLine("                 s.style.display = '';")
                    js.AppendLine("             }")
                    js.AppendLine("         }")
                    js.AppendLine("     }")
                    js.AppendLine("     return true;")
                    js.AppendLine(" }")
                    js.AppendLine(" else {")
                    'js.AppendLine(" alert('out');")
                    js.AppendLine(" return false;")
                    js.AppendLine(" }")
                    js.AppendLine("}")

                    Page.ClientScript.RegisterClientScriptBlock(Page.GetType, "SingoloClick", js.ToString, True)

                End If
                If Me.OnClientClick <> String.Empty Then
                    Me.OnClientClick = " if (" & Me.OnClientClick & ") return SingoloClick(this); else return false;"
                Else
                    Me.OnClientClick = "return SingoloClick(this)"
                End If


                lblWait = New GeLabel
                With lblWait
                    .ID = Me.ID & "_LblWait"
                    .Text = Me.Text
                    .ImageUrl = Me.ImageUrl '"~/images/ajax-loader.gif"
                    .ToolTip = "In elaborazione"
                    .ImageToolTip = .ToolTip
                    .Style("display") = "none"
                End With

                Me.Controls.AddAt(0, lblWait)


            End If
        End Sub
        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
            Dim TestoOriginale As String = String.Empty

            Me.Enabled = Not Me.SolaLettura
            'If Not Me.Enabled Then Me.Style.Add("display", "none")
            If Not Me.Enabled Then Me.Font.Strikeout = True

            If Me.ToolTip = "" Then Me.ToolTip = Me.Text

            If Me.Text IsNot Nothing Then
                Me.Text = Me.Text.Trim(vbLf).Trim
                Me.Text = Me.Text.Replace(vbLf, "<br />")
            End If
            TestoOriginale = Me.Text

            If Not String.IsNullOrEmpty(SingoloClickContainer) Then writer.Write(Utility.DisegnoControlli.getRenderControl(lblWait))

            If Me.ImageUrl <> String.Empty Then

                Dim img As New System.Web.UI.WebControls.Image
                img.Style.Clear()
                img.BorderStyle = WebControls.BorderStyle.None
                img.ImageUrl = Me.ImageUrl

                If Me.ImageRight Then
                    If Me.Text <> "" Then img.Style.Add("padding-left", "4px")
                Else
                    If Me.Text <> "" Then img.Style.Add("padding-right", "4px")
                End If

                Dim renderImg As String = Utility.DisegnoControlli.getRenderControl(img)
                renderImg = renderImg.Replace("style=""border-width:0px;""", "")

                If Me.ImageRight Then
                    Me.Text = Me.Text & renderImg
                Else
                    Me.Text = renderImg & Me.Text
                End If

            End If

          
            If Me.ImageUrl <> String.Empty Then
                writer.Write("<span style='white-space:nowrap'>")
                MyBase.Render(writer)
                writer.Write("</span>")
            Else
                MyBase.Render(writer)
            End If

        End Sub



    End Class

End Namespace