Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli

    <ToolboxData("<{0}:GeCheckBox runat=server></{0}:GeCheckBox>"), _
    ToolboxBitmap(GetType(CheckBox))> _
    Public Class GeCheckBox
        Inherits WebControl
        Implements IGeControllo

        Const storeValue As String = "function storeValue(chk,Hf) {document.getElementById(Hf).checked = chk.checked;}"

        Dim chk As New CheckBox
        Dim hf As New CheckBox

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
                Return Me.Checked
            End Get
            Set(ByVal value As Object)
                Me.Checked = value
            End Set
        End Property

#End Region

        Public Event CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)

        Protected Sub Chk_OnChange(ByVal sender As Object, ByVal e As EventArgs)
            RaiseEvent CheckedChanged(Me, e)
        End Sub
        Public Property Checked() As Boolean
            Get
                Return hf.Checked
            End Get
            Set(ByVal value As Boolean)

                chk.Checked = value
                hf.Checked = value
            End Set
        End Property
        Public Property AutoPostback() As Boolean
            Get
                Return chk.AutoPostBack
            End Get
            Set(ByVal value As Boolean)
                chk.AutoPostBack = value
                hf.AutoPostBack = value
            End Set
        End Property
        Public Property Text() As String
            Get
                Return chk.Text
            End Get
            Set(ByVal value As String)
                chk.Text = value
            End Set
        End Property
        Public Property ValoreNascosto() As Object
            Get
                Return ViewState("ValoreNascosto")
            End Get
            Set(ByVal value As Object)
                ViewState("ValoreNascosto") = value
            End Set
        End Property
        Public Property Etichetta() As String
            Get
                Return Me.Text
            End Get
            Set(ByVal value As String)
                Me.Text = value
            End Set
        End Property


        Private Sub GeCheckBox_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            Dim Nomechk As String = Me.ID & "Chk"
            Dim NomeH As String = Me.ID & "Hf"

            hf.ID = NomeH
            chk.ID = Nomechk
            hf.Style.Add("display", "none")

            Me.Controls.Add(hf)
            Me.Controls.Add(chk)

            AddHandler chk.CheckedChanged, AddressOf Chk_OnChange
            AddHandler hf.CheckedChanged, AddressOf Chk_OnChange

         
        End Sub

        Private Sub GeCheckBox_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

            If Not Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType, "ChekBoxState") Then
                Page.ClientScript.RegisterClientScriptBlock(Page.GetType, "ChekBoxState", "<script>" & storeValue & "</script>")
            End If

            ScriptManager.RegisterClientScriptBlock( _
            Me, _
            GetType(Page), _
            "ChekBoxState", _
            storeValue, _
            True)

            chk.Attributes.Add("OnClick", "javascript:storeValue(this,'" & hf.ClientID & "')")
        End Sub

        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
            chk.Checked = Me.Checked
            chk.Enabled = Not Me.SolaLettura
            MyBase.Render(writer)

        End Sub

    End Class

End Namespace
