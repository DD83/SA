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
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione

Namespace Componenti

    <ToolboxData("<{0}:GePersona runat=server></{0}:GePersona>")> _
    Partial Public Class GePersona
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
                Dim _Persona As Persona = GeControlloPersonaPrincipale.ValoreDB
                If _Persona.TipoPersona = Persona.Tipo.Giuridica Then
                    Dim rl As Persona = DirectCast(GeControlloPersonaRappresentante.ValoreDB, Persona)
                    If String.IsNullOrEmpty(rl.Cognome) Then
                        _Persona.RappresentanteLegale = Nothing
                    Else
                        _Persona.RappresentanteLegale = rl
                    End If
                End If
                Me.Persona = _Persona
                Return Persona
            End Get
            Set(ByVal value As Object)
                Me.Persona = value
                Leggi(False)
            End Set
        End Property


#End Region
        Public Event PersonaSelezionata(ByVal _Persona As Persona)

        Public Event Condoleezza(ByVal _Persona As Persona)

        Private Property Persona() As Persona
            Get
                Return LeggiDatiTemporanei(ViewState("Persona"))
            End Get
            Set(ByVal Value As Persona)
                ViewState("Persona") = SalvaDatiTemporanei(Value)
            End Set
        End Property

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If ViewState("Persona") Is Nothing Then ViewState("Persona") = SalvaDatiTemporanei(Persona)

            If Not IsPostBack Then
                Leggi(True)
            End If

        End Sub
        Public Sub Leggi()
            Leggi(False)
        End Sub
        Private Sub Leggi(ByVal DaLoad As Boolean)
            If Me.Persona Is Nothing Then Me.Persona = New Persona
            If DaLoad Then
                GeControlloPersonaPrincipale.Persona = Me.Persona
                If Me.Persona.RappresentanteLegale IsNot Nothing Then
                    GeControlloPersonaRappresentante.Persona = Me.Persona.RappresentanteLegale
                Else
                    Dim p As New Persona
                    p.SpecificaIndirizzoRecapito = False
                    GeControlloPersonaRappresentante.Persona = p
                End If
            Else
                GeControlloPersonaPrincipale.ValoreDB = Me.Persona
                If Me.Persona.RappresentanteLegale IsNot Nothing Then
                    GeControlloPersonaRappresentante.ValoreDB = Me.Persona.RappresentanteLegale
                Else
                    Dim p As New Persona
                    p.SpecificaIndirizzoRecapito = False
                    GeControlloPersonaRappresentante.ValoreDB = p
                End If
            End If

        End Sub


        Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            TabPanelIntestatario.Visible = True

            If GeControlloPersonaPrincipale.Persona.TipoPersona = Persona.Tipo.Fisica Then
                TabPanelRappresentante.Visible = False
            Else
                TabPanelRappresentante.Visible = True
            End If

        End Sub

        Private Sub GeRicercaPersoneEsistenti_PersonaSelezionata(ByVal _Persona As Persona) Handles GeRicercaPersoneEsistenti.PersonaSelezionata
            GeRicercaPersone_ModalPopupExtender.Hide()

            Select Case TabContainerPersona.ActiveTab.ID

                Case TabPanelIntestatario.ID
                    Me.Persona = GeRicercaPersoneEsistenti.ValoreDB
                    GeControlloPersonaPrincipale.ValoreDB = Me.Persona
                    If Me.Persona.RappresentanteLegale IsNot Nothing Then
                        GeControlloPersonaRappresentante.ValoreDB = Me.Persona.RappresentanteLegale
                    End If
                Case TabPanelRappresentante.ID
                    GeControlloPersonaRappresentante.ValoreDB = GeRicercaPersoneEsistenti.ValoreDB
                    Me.Persona = GestioneOgetti.ScriviProprieta(Me.Persona, "RappresentanteLegale", GeControlloPersonaRappresentante.ValoreDB)
            End Select

            RaiseEvent PersonaSelezionata(Me.Persona)
        End Sub


        Private Sub TabContainerPersona_ActiveTabChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabContainerPersona.ActiveTabChanged

            Dim TabPanelSelezionata As AjaxControlToolkit.TabPanel = TabContainerPersona.ActiveTab

            Select Case TabContainerPersona.ActiveTab.ID
                Case TabPanelRappresentante.ID
                    GeRicercaPersoneEsistenti.Fisica = True
                Case TabPanelIntestatario.ID
                    GeRicercaPersoneEsistenti.Fisica = Nothing
            End Select
            GeRicercaPersoneEsistenti.PulisciRicerca()

        End Sub

        Private Sub cmd_close_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_close.Click
            GeRicercaPersoneEsistenti.PulisciRicerca()
            GeRicercaPersone_ModalPopupExtender.Hide()
        End Sub

        Private Sub cmd_CercaEsistente_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_CercaEsistente.Click

            GeRicercaPersoneEsistenti.StringaDiRicerca = txt_CercaEsistente.Text
            GeRicercaPersone_ModalPopupExtender.Show()
            'GeRicercaPersoneEsistenti.FaiRicerca()
        End Sub

        Private Sub cmd_CercaEsistente_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_CercaEsistente.PreRender
            pnl_CercaEsistente.Visible = Not Me.SolaLettura
        End Sub

        Private Sub CondoleezzaRaise(ByVal _Persona As SAApplication.Oggetti.Supporto.Anagrafica.Persona) Handles GeControlloPersonaPrincipale.Condoleezza, GeControlloPersonaRappresentante.Condoleezza
            RaiseEvent Condoleezza(_Persona)
        End Sub
    End Class
End Namespace