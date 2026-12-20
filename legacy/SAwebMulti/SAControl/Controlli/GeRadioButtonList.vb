Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli
    <ToolboxData("<{0}:GeRadioButtonList runat=server></{0}:GeRadioButtonList>"), _
        ToolboxBitmap(GetType(RadioButtonList))> _
Public Class GeRadioButtonList
        Inherits RadioButtonList
        Implements IGeControllo

        Private _ValidObbligatorio As RequiredFieldValidator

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
                Return Me.SelectedValue
            End Get
            Set(ByVal value As Object)
                Me.SelectedValue = value
            End Set
        End Property

#End Region

        Private Sub GeRadioButtonList_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Me.Obbligatorio Then
                _ValidObbligatorio = New RequiredFieldValidator
                With _ValidObbligatorio
                    .ID = Me.ID & "_ValidRichiesto"
                    .Display = ValidatorDisplay.Dynamic
                    .ControlToValidate = Me.ID
                    .ErrorMessage = "Selezione obbligatoria"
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

            writer.Write(sb.ToString())

            If Not IsNothing(_ValidObbligatorio) Then
                writer.Write(Utility.DisegnoControlli.getRenderControl(_ValidObbligatorio))
            End If

        End Sub


    End Class
End Namespace
