Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli
    <ToolboxData("<{0}:GeSiNoForse runat=server></{0}:GeGeSiNoForse>"), _
        ToolboxBitmap(GetType(RadioButtonList))> _
    Public Class GeSiNoForse
        Inherits RadioButtonList
        Implements IGeControllo

        Private _ValidObbligatorio As RequiredFieldValidator
        Public Property Etichetta As String
            Get
                Return ViewState("Etichetta")
            End Get
            Set(ByVal value As String)
                ViewState("Etichetta") = value
            End Set
        End Property
        Public Property Wrap As Boolean
            Get
                Return ViewState("Wrap")
            End Get
            Set(ByVal value As Boolean)
                ViewState("Wrap") = value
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
        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get
                Select Case Me.SelectedValue
                    Case "0" : Return False
                    Case "1" : Return True
                    Case Else : Return Nothing
                End Select
            End Get
            Set(ByVal value As Object)
                If value Is Nothing OrElse String.IsNullOrEmpty(value) Then
                    Me.SelectedValue = ""
                    'ElseIf DirectCast(value, Boolean) Then
                ElseIf CType(value, Boolean) Then
                    Me.SelectedValue = "1"
                Else
                    Me.SelectedValue = "0"
                End If
            End Set
        End Property

#End Region

        Private Sub GeSiNoForse_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            Me.Items.Add(New ListItem(System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_Tutti"), String.Empty))
            Me.Items.Add(New ListItem(System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_Si"), "1"))
            Me.Items.Add(New ListItem(System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_No"), "0"))
            Me.RepeatDirection = RepeatDirection.Horizontal
            Me.RepeatLayout = WebControls.RepeatLayout.Flow

            Me.SelectedIndex = 0

        End Sub

        Private Sub GeSiNoForse_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Me.Obbligatorio Then
                _ValidObbligatorio = New RequiredFieldValidator
                With _ValidObbligatorio
                    .ID = Me.ID & "_ValidRichiesto"
                    .Display = ValidatorDisplay.Dynamic
                    .ControlToValidate = Me.ID
                    .ErrorMessage = System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_SelezioneObbligatoria")
                    '_ValidRichiesto.Text = "*"
                End With
                Controls.Add(_ValidObbligatorio)
            End If
        End Sub

        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)

            Me.Enabled = Not Me.SolaLettura
            If Me.SolaLettura Then Me.Obbligatorio = False

            Dim sb As StringBuilder = New StringBuilder()
            Dim sw As StringWriter = New StringWriter(sb)
            Dim htmlw As HtmlTextWriter = New HtmlTextWriter(sw)

            MyBase.Render(htmlw)


            If Obbligatorio Then
                sb.Replace("input", "input style='border:none;' class='Obbligatorio'")
            Else
                sb.Replace("input", "input style='border:none;'")
            End If

            If Me.Wrap Then writer.Write("<span style='white-space:nowrap'>")
            writer.Write(Etichetta)
            writer.Write("<span style='white-space:nowrap'>")
            writer.Write(sb.ToString())
            writer.Write("</span>")
            If Me.Wrap Then writer.Write("</span>")

            If Not IsNothing(_ValidObbligatorio) Then
                writer.Write(Utility.DisegnoControlli.getRenderControl(_ValidObbligatorio))
            End If
        End Sub
    End Class
End Namespace
