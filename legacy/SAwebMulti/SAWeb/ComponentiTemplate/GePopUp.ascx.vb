Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAControl.Controlli
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Componenti
Imports SAControl
Namespace Componenti
    <ToolboxData("<{0}:GePopUp runat=server></{0}:GePopup>")> _
    Partial Public Class GePopUp
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo
        Implements INamingContainer
#Region "Interfaccia"
        Private _CampoDB As String
        Private _SolaLettura As Boolean = False

        Public Property CampoDB() As String Implements SAControl.IGeControllo.CampoDB
            Get
                Return _CampoDB
            End Get
            Set(ByVal value As String)
                _CampoDB = value
            End Set
        End Property
        Public Property Obbligatorio() As Boolean Implements SAControl.IGeControllo.Obbligatorio
            Get
                Return Nothing
            End Get
            Set(ByVal value As Boolean)

            End Set
        End Property

        Public Property SolaLettura() As Boolean Implements SAControl.IGeControllo.SolaLettura
            Get
                Return _SolaLettura
            End Get
            Set(ByVal value As Boolean)
                _SolaLettura = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements SAControl.IGeControllo.ValoreDB
            Get


                Return Nothing
            End Get
            Set(ByVal value As Object)

            End Set
        End Property


#End Region

        Private _TipoFinestra As Tipo = Tipo.Messaggio

        Public Event Ok_Click As EventHandler
        Public Event Si_Click As EventHandler
        Public Event No_Click As EventHandler

        Private _Errori As Stack

        Public Property TipoFinestra() As Tipo
            Get
                If ViewState("TipoFinestra") Is Nothing Then ViewState("TipoFinestra") = Tipo.Messaggio
                Return ViewState("TipoFinestra")
            End Get
            Set(ByVal Value As Tipo)
                ViewState("TipoFinestra") = Value
            End Set
        End Property
        Public Property Messaggio() As String
            Get
                Return ViewState("Messaggio")
            End Get
            Set(ByVal Value As String)
                ViewState("Messaggio") = Value
            End Set
        End Property
        Public Property Redirect() As String
            Get
                Return ViewState("Redirect")
            End Get
            Set(ByVal Value As String)
                ViewState("Redirect") = Value
            End Set
        End Property

        'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'lnk_close.NavigateUrl = "javascript:$find('GePopup_ModalPopupExtenderBehaviour').hide();"
        ' End Sub
        Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            cmd_close.OnClientClick = "javascript:$find('" & GePopup_ModalPopupExtender.ClientID & "').hide();return false;"
        End Sub

        Public Sub Mostra(ByVal _Messaggio As String)
            Mostra(_Messaggio, Tipo.Messaggio)
        End Sub
        Public Sub Mostra(ByVal _Messaggio As String, ByVal _Tipo As Tipo)
            Me.Messaggio = _Messaggio
            Me.TipoFinestra = _Tipo
            Mostra()
        End Sub
        Public Sub Mostra()

            Select Case Me.TipoFinestra
                Case Tipo.Conferma
                    cmd_Si.Visible = True
                    cmd_No.Visible = True
                    cmd_Ok.Visible = False
                    cmd_close.Visible = False
                    lbl_Titolo.Text = "Conferma"
                    lbl_Titolo.ImageUrl = "~/Images/Simboli/question.png"
                    Me.Messaggio = "<table><tr><td>" & Me.Messaggio.WrapStringa() & "</td></tr></table>"
                Case Tipo.Errore
                    cmd_Si.Visible = False
                    cmd_No.Visible = False
                    cmd_Ok.Visible = True
                    cmd_close.Visible = True
                    lbl_Titolo.Text = "Errore"
                    lbl_Titolo.ImageUrl = "~/Images/Simboli/dialog-error.png"

                Case Tipo.Messaggio
                    cmd_Si.Visible = False
                    cmd_No.Visible = False
                    cmd_Ok.Visible = True
                    cmd_close.Visible = False
                    lbl_Titolo.Text = Resources.Common.ltl_Messaggio
                    lbl_Titolo.ImageUrl = "~/Images/Simboli/info.png"
                    cmd_Ok.OnClientClick = cmd_close.OnClientClick
            End Select

            lnk_Ok.Visible = False

            If Not String.IsNullOrEmpty(Me.Redirect) Then
                cmd_Ok.Visible = False
                lnk_Ok.Visible = True
                lnk_Ok.NavigateUrl = Me.Redirect
            End If



            lbl_messaggio.Text = Me.Messaggio
            GePopup_ModalPopupExtender.Show()


        End Sub

        Private Sub cmd_No_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_No.Click
            GePopup_ModalPopupExtender.Hide()
            RaiseEvent No_Click(sender, e)
        End Sub
        Private Sub cmd_Ok_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Ok.Click
            GePopup_ModalPopupExtender.Hide()
            If Me.TipoFinestra = Tipo.Messaggio Then RaiseEvent Ok_Click(sender, e)
        End Sub
        Private Sub cmd_Si_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Si.Click
            GePopup_ModalPopupExtender.Hide()
            RaiseEvent Si_Click(sender, e)
        End Sub
        Private Sub cmd_close_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles cmd_close.Click
            GePopup_ModalPopupExtender.Hide()
        End Sub


        Public Enum Tipo
            Messaggio
            Conferma
            Errore
        End Enum


    End Class
End Namespace