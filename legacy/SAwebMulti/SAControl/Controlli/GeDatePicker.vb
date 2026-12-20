Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports AjaxControlToolkit
Namespace Controlli

    <ToolboxData("<{0}:GeDatePicker runat=server></{0}:GeDatePicker>"), _
    ToolboxBitmap(GetType(TextBox))> _
Public Class GeDatePicker
        Inherits CalendarExtender

        Private Sub GeDatePicker_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            If Me.Format = "dd/MM/yyyy HH:mm:ss" Then
                Dim cs As ClientScriptManager = Me.Page.ClientScript
                Const csNome = "GestioneDataEstesa"
                Dim csTipo As Type = [GetType]()
                If Not cs.IsClientScriptBlockRegistered(csTipo, csNome) Then
                    Dim csTesto As New StringBuilder()

                    csTesto.Append("function GestioneDataEstesa(sender, args)")
                    csTesto.Append(" {")
                    csTesto.Append("     var d = sender.get_selectedDate();")
                    csTesto.Append("     var adesso = new Date();")
                    csTesto.Append("     var adesso2 = d.format(""dd/MM/yyyy"") + ' ' + adesso.format(""HH:mm:ss"");")
                    csTesto.Append("     sender.get_element().value = adesso2;")
                    csTesto.Append(" }")
                    cs.RegisterClientScriptBlock(csTipo, csNome, csTesto.ToString(), True)

                End If
            End If
        End Sub

        'Private _Visible As Boolean = True


        'Public Overrides Property Visible() As Boolean
        '    Get
        '        Return _Visible
        '    End Get
        '    Set(ByVal Value As Boolean)
        '        _Visible = Value
        '    End Set
        'End Property

        Private Sub GeDatePicker_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


         


            'If Me.Visible Then
            Dim _Image As New System.Web.UI.WebControls.Image
            _Image.ID = "IMG_" & Me.ID
            _Image.ImageUrl = "~/images/simboli/calendar16x16.png"
            Me.Controls.Add(_Image)
            'Me.Format = "dd/MM/yyyy"
            Me.PopupButtonID = _Image.ID
            Me.CssClass = "Calendario"
            'Me.SelectedDate = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            'End If
            If Me.Format = "dd/MM/yyyy HH:mm:ss" Then OnClientDateSelectionChanged = "GestioneDataEstesa"



        End Sub


    End Class
End Namespace
