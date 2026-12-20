Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli

    <ToolboxData("<{0}:GeDropDownList runat=server></{0}:GeDropDownList>"), _
    ToolboxBitmap(GetType(DropDownList))> _
    Public Class GeDropDownList
        Inherits DropDownList
        Implements IGeControllo

#Region "Proprietà Interfaccia"
        Private _CampoDB As String = String.Empty
        Private _ValoreDB As Object = Nothing

        <Bindable(True), Category("Appearance"), DefaultValue("")> _
        Property CampoDB() As String Implements IGeControllo.CampoDB
            Get
                Return Me._CampoDB.ToString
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
                If Me.Adattabile Then
                    If value.GetType Is GetType(ListItem) Then
                        If Not Me.Items.Contains(DirectCast(value, ListItem)) Then Me.Items.Add(DirectCast(value, ListItem))
                        Me.SelectedValue = DirectCast(value, ListItem).Value
                    Else
                        Throw New Exception("Ricevuto valore quando ci si aspettava ListItem!")
                    End If
                Else
                    Me.SelectedValue = value
                End If
                


            End Set
        End Property


#End Region

        Private _ValidObbligatorio As RequiredFieldValidator
        Private _ImageUrl As String = String.Empty
        Private _ImageToolTip As String = String.Empty
        Private _Adattabile As Boolean

        Public Property Adattabile() As Boolean
            Get
                Return _Adattabile
            End Get
            Set(ByVal Value As Boolean)
                _Adattabile = Value
            End Set
        End Property


        Public Property ImageUrl() As String
            Get
                Return _ImageUrl
            End Get
            Set(ByVal value As String)
                _ImageUrl = value
            End Set
        End Property
        Public Property ImageToolTip() As String
            Get
                Return _ImageToolTip
            End Get
            Set(ByVal value As String)
                _ImageToolTip = value
            End Set
        End Property


        Private Sub GeDropDownList_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            If Me.Obbligatorio Then
                _ValidObbligatorio = New RequiredFieldValidator
                With _ValidObbligatorio
                    .ID = Me.ID & "_ValidRichiesto"
                    .Display = ValidatorDisplay.Dynamic
                    .ControlToValidate = Me.ID
                    .ErrorMessage = "Selezione obbligatoria"
                    '_ValidRichiesto.Text = "*"
                    .SetFocusOnError = True
                    .ForeColor = Color.Red
                    .Style("margin") = "0 5px"
                End With
                Controls.Add(_ValidObbligatorio)
            End If

            'Me.CausesValidation = True
        End Sub
       
        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)

            Me.Enabled = Not Me.SolaLettura
            If Me.Obbligatorio Then writer.AddAttribute("class", "Obbligatorio")

            If Me.ImageUrl <> String.Empty Then
                Dim Img As New WebControls.Image
                Img.Style.Clear()
                Img.ImageUrl = Me.ImageUrl
                Img.Style.Add("padding-right", "4px")
                Img.ToolTip = Me.ImageToolTip
                Img.RenderControl(writer)
                Img.Dispose()
            End If


            MyBase.Render(writer)

            If Not IsNothing(_ValidObbligatorio) Then
                _ValidObbligatorio.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(_ValidObbligatorio))
            End If
        End Sub
    
    
        Protected Overrides Function CreateControlCollection() As System.Web.UI.ControlCollection
            Return New ControlCollection(Me)
        End Function

    End Class

End Namespace
