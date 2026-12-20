Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Controller.Supporto
Imports SAApplication.DataUtility.Serializzazione

Namespace Componenti

    Partial Public Class GeCard
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo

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
                Return LeggiDatiTemporanei(ViewState("Persona"))
            End Get
            Set(ByVal value As Object)
                ViewState("Persona") = SalvaDatiTemporanei(value)
                Carica()
            End Set
        End Property

#End Region

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        End Sub

        Public Sub Carica()
            Dim p As Persona = DirectCast(Me.ValoreDB, Persona)
            If p Is Nothing Then Return

            Dim r As Risorsa = RisorsaController.GetOggetto(p.Risorsa.Chiave1, p.Risorsa.Chiave2, p.Risorsa.Chiave3, p.Risorsa.Chiave4, False)
            If r IsNot Nothing Then
                Dim LinkImmagine As String = r.GetUrl
                hl_Foto.ImageUrl = LinkImmagine & "&Vis=" & Risorsa.Visualizzazione.Miniatura
                hl_Foto.NavigateUrl = LinkImmagine
            End If


            hl_Card.Text = p.Denominazione
            ltr_Titolo.Text = p.Titolo.DescrizioneTipo
            lbl_Persona.Text = p.Denominazione

            Select Case p.Sesso
                Case "M" : lbl_Persona.ImageUrl = "~/images/simboli/SessoM.png"
                Case "F" : lbl_Persona.ImageUrl = "~/images/simboli/SessoF.png"
            End Select

            If Not String.IsNullOrEmpty(p.EmailPredefinita) Then
                hl_Email.Text = p.EmailPredefinita
                hl_Email.NavigateUrl = "mailto:" & p.EmailPredefinita
                hl_Card.ToolTip = "invia email..."
                hl_Card.NavigateUrl = hl_Email.NavigateUrl
            Else
                hl_Email.Text = "nd"
            End If

            If Not String.IsNullOrEmpty(p.WebPredefinito) Then
                hl_Web.Text = p.WebPredefinito
                hl_Web.NavigateUrl = p.WebPredefinito
            Else
                hl_Web.Text = "nd"
            End If

            lbl_Tel.Text = IIf(String.IsNullOrEmpty(p.TelefonoPredefinito), "nd", p.TelefonoPredefinito)
            lbl_Cell.Text = IIf(String.IsNullOrEmpty(p.CellularePredefinito), "nd", p.CellularePredefinito)
            lbl_Fax.Text = IIf(String.IsNullOrEmpty(p.FaxPredefinito), "nd", p.FaxPredefinito)

        End Sub
     
    End Class
End Namespace