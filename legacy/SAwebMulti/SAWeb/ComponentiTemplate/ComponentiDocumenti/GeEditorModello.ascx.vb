Imports SAApplication
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Eccezioni
Imports SAControl
Imports SAControl.Controlli
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Utility
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti.Componenti


Namespace ComponentiDocumenti
    <ToolboxData("<{0}:GeEditorModello runat=server></{0}:GeEditorModello>")> _
    Partial Public Class GeEditorModello
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo


#Region "Proprietà"
        Private _EditModello As Boolean
        Public Property EditModello() As Boolean
            Get
                Return _EditModello
            End Get
            Set(ByVal Value As Boolean)
                _EditModello = Value
            End Set
        End Property
        Public Property ModelloTesto() As ModelloTesto
            Get
                Return LeggiDatiTemporanei(ViewState("ModelloTesto"))
            End Get
            Set(ByVal Value As ModelloTesto)
                ViewState("ModelloTesto") = SalvaDatiTemporanei(Value)
            End Set
        End Property
#End Region

#Region "Proprietà Interfaccia IGeControllo"
        Private _CampoDB As String = Nothing
        Private _Obbligatorio As Boolean = False
        Private _SolaLettura As Boolean = Nothing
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
                Return Me._Obbligatorio
            End Get
            Set(ByVal value As Boolean)
                Me._Obbligatorio = value
            End Set
        End Property

        Public Property SolaLettura() As Boolean Implements IGeControllo.SolaLettura
            Get
                Return Me._SolaLettura
            End Get
            Set(ByVal value As Boolean)
                Me._SolaLettura = value
            End Set
        End Property

        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get
                Return Me.ModelloTesto
            End Get
            Set(ByVal value As Object)
                Me.ModelloTesto = value
            End Set
        End Property
#End Region

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not IsPostBack Then
                If EditModello Then
                    ghe_Intestazione.Width = 700
                    ghe_Oggetto.Width = 700
                    ghe_Corpo.Width = 700
                    ghe_Corpo.MostraBottomToolBar = True
                    ghe_PièDiPagina.Width = 700
                    If Me.ModelloTesto IsNot Nothing AndAlso Me.ModelloTesto.ID.HasValue Then
                        rp_Variabili.DataSource = VariabileModelloController.GetVariabiliModello(Me.ModelloTesto.TipoModello.ID)
                        rp_Variabili.DataBind()
                    End If
                Else
                    ghe_Intestazione.Width = 800
                    ghe_Oggetto.Width = 800
                    ghe_Corpo.Width = 800
                    ghe_PièDiPagina.Width = 800
                End If
                If Me.ModelloTesto IsNot Nothing Then
                    Select Case Me.ModelloTesto.TipoModello.Codice.ToLower
                        Case "ctr"
                            ghe_Intestazione.Visible = False
                            ghe_Oggetto.Visible = False
                        Case "det"
                            ghe_PièDiPagina.Visible = False
                            ghe_Oggetto.Visible = False
                        Case "ctrman"
                            ghe_PièDiPagina.Visible = False
                            ghe_Oggetto.Visible = False
                            ghe_Intestazione.Visible = False
                        Case "ctrapp"
                            ghe_Oggetto.Visible = False
                            ghe_Intestazione.Visible = False
                            ghe_PièDiPagina.Visible = False
                    End Select
                    StrumentiControllo.Bindatore(Me.ModelloTesto, td_Editori)
                End If
            End If
        End Sub

        Public Sub AggiornaModello(ByVal sender As Object, ByVal e As EventArgs)
            Dim _control As GeHtmlEditor = StrumentiControllo.GetParent(sender, GetType(GeHtmlEditor))
            Dim m As ModelloTesto = Me.ModelloTesto
            m = GestioneOgetti.ScriviProprieta(m, _control.CampoDB, _control.ValoreDB)
            Me.ModelloTesto = m
        End Sub

        Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            ghe_Intestazione.ValoreDB = Me.ModelloTesto.Intestazione
            ghe_Oggetto.ValoreDB = Me.ModelloTesto.Oggetto
            ghe_Corpo.ValoreDB = Me.ModelloTesto.Corpo
            ghe_PièDiPagina.ValoreDB = Me.ModelloTesto.PièDiPagina
        End Sub
    End Class
End Namespace
