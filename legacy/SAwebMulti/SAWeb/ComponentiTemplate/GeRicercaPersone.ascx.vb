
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
Imports SAControl
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione
Namespace Componenti


    <ToolboxData("<{0}:GeRicercaPersone runat=server></{0}:GeRicercaPersone>")> _
    Partial Public Class GeRicercaPersone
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
                Return Me.Persona
            End Get
            Set(ByVal value As Object)
                Me.Persona = value
            End Set
        End Property

#End Region

#Region "Proprietà"


        Public Property Fisica() As Boolean?
            Get
                Return ViewState("Fisica")
            End Get
            Set(ByVal Value As Boolean?)
                ViewState("Fisica") = Value
            End Set
        End Property

        Public Property ListaPersone() As List(Of Persona)
            Get
                Return LeggiDatiTemporanei(ViewState("IdListapersone"))
            End Get
            Set(ByVal value As List(Of Persona))
                ViewState("IdListapersone") = SalvaDatiTemporanei(value)
            End Set
        End Property

        Public Property Persona() As Persona
            Get
                Return LeggiDatiTemporanei(ViewState("Persona"))
            End Get
            Set(ByVal Value As Persona)
                ViewState("Persona") = SalvaDatiTemporanei(Value)
            End Set
        End Property

        Public Property StringaDiRicerca() As String
            Get
                Return txt_Denominazione.Text
            End Get
            Set(ByVal Value As String)
                If Not String.IsNullOrEmpty(Value) Then
                    txt_Denominazione.Text = Value
                    FaiRicerca()
                End If
            End Set
        End Property
#End Region

        Public Event PersonaSelezionata(ByVal _Persona As Persona)

        Public Sub FaiRicerca()
            BindGv(False)
        End Sub

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If ViewState("IdListapersone") Is Nothing Then ViewState("IdListapersone") = SalvaDatiTemporanei(New List(Of Persona))
            If ViewState("Persona") Is Nothing Then ViewState("Persona") = SalvaDatiTemporanei(New Persona)
        End Sub

        Private Sub BindGv(ByVal UsaListaCaricata As Boolean)
            If Not UsaListaCaricata Then Me.ListaPersone = PersonaController.ListaPersonePerRicerca(SicurezzaUtente.IdentitaCorrente.ID, Fisica, txt_Denominazione.Text, txt_CFPIVA.Text)

            GV_Ricerca.DataSource = ListaPersone.ToList
            GV_Ricerca.DataBind()
        End Sub

        Public Sub PulisciRicerca()
            txt_CFPIVA.Text = ""
            txt_Denominazione.Text = ""
            Me.Persona = Nothing
            ViewState("IdListapersone") = Nothing
            Me.ListaPersone = Nothing

        End Sub

        Private Sub GV_Ricerca_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV_Ricerca.PageIndexChanging
            GV_Ricerca.PageIndex = e.NewPageIndex
            BindGv(True)
        End Sub

        Public Sub GV_Ricerca_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GV_Ricerca.RowCommand
            Select Case e.CommandName
                Case "SelezionePersona"
                    Me.Persona = PersonaController.getOggetto(CInt(e.CommandArgument))
                    RaiseEvent PersonaSelezionata(Me.Persona)
                    PulisciRicerca()
            End Select
        End Sub
    End Class
End Namespace