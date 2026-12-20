'Imports System
'Imports System.Web.UI
'Imports System.Web.UI.WebControls
'Imports System.ComponentModel
'Imports System.ComponentModel.Design
'Imports SAApplication.Utility
'Imports SAApplication
'Imports SAControl.Controlli
Imports SAApplication.Controller.Supporto
'Imports SAApplication.Controller.Supporto.Anagrafica
'Imports SAApplication.Oggetti.Supporto
'Imports SAControl.Componenti
'Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione
'Imports SAApplication.Oggetti.Supporto

Namespace Componenti

    Partial Public Class GeFascicoloAnteprima
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo


        Private Shared _css As Literal = New Literal With {.Text = String.Format("<link href='{0}' rel='stylesheet' type='text/css' />", VirtualPathUtility.ToAbsolute("~/App_Themes/slimbox2.css"))}

        Public Property IDDatidocumento As Integer?
        Private Property Elenco() As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Get
                Return LeggiDatiTemporanei(ViewState("ElencoAnteprime"))
            End Get
            Set(ByVal Value As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo))
                ViewState("ElencoAnteprime") = SalvaDatiTemporanei(Value)
            End Set
        End Property

        Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
            If Not Me.Page.Header.Controls.Contains(_css) Then
                Me.Page.Header.Controls.Add(_css)
            End If



        End Sub


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim cs As ClientScriptManager = Me.Page.ClientScript
            If Not cs.IsClientScriptIncludeRegistered("slimbox2.js") Then cs.RegisterClientScriptInclude("slimbox2.js", ResolveUrl("~/js/slimbox2.js"))
            Dim js As New StringBuilder
            js.AppendLine("$(function($) {")
            js.AppendLine(" $(""a[rel^='lightbox']"").slimbox({counterText: 'Foto {x} di {y}',captionAnimationDuration: 1,});")
            js.AppendLine("});")
            If Not cs.IsClientScriptBlockRegistered("slimbox") Then cs.RegisterClientScriptBlock(Me.Page.GetType, "slimbox", js.ToString, True)


            Dim MioElenco As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = Nothing
            If Not IsPostBack Then
                Dim DM As New SAApplication.DataManager
                Try
                    Dim f As SAApplication.Oggetti.Supporto.Fascicolo = SAApplication.Controller.Supporto.FascicoloController.GetOggetto(DM, SAApplication.Oggetti.Supporto.SicurezzaUtente.IdentitaCorrente.ID, Me.IDDatidocumento)
                    MioElenco = f.ElementiFascicolo.FindAll(Function(el) el.Risorsa.RisorsaGrafica)
                    Elenco = MioElenco
                Catch ex As Exception
                    Throw ex
                End Try
            Else
                MioElenco = Me.Elenco
            End If

            rp_Immagini.DataSource = MioElenco
            rp_Immagini.DataBind()

        End Sub

        Public Property CampoDB As String Implements SAControl.IGeControllo.CampoDB
            Get
                Return Nothing
            End Get
            Set(value As String)

            End Set
        End Property

        Public Property Obbligatorio As Boolean Implements SAControl.IGeControllo.Obbligatorio
            Get
                Return False
            End Get
            Set(value As Boolean)

            End Set
        End Property

        Public Property SolaLettura As Boolean Implements SAControl.IGeControllo.SolaLettura
            Get
                Return True
            End Get
            Set(value As Boolean)

            End Set
        End Property

        Public Property ValoreDB As Object Implements SAControl.IGeControllo.ValoreDB
            Get
                Return Me.Elenco
            End Get
            Set(value As Object)

            End Set
        End Property

        Private Sub rp_Immagini_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Immagini.ItemDataBound
            Select Case e.Item.ItemType
                Case ListItemType.AlternatingItem, ListItemType.Item
                    Dim el As SAApplication.Oggetti.Supporto.ElementoFascicolo = e.Item.DataItem
                    Dim hl_Immagine As HyperLink = e.Item.FindControl("hl_Immagine")
                    hl_Immagine.NavigateUrl = String.Format("{0}&Vis={1}&L={2}&A={3}",
                                                    el.Risorsa.GetUrl,
                                                    Convert.ToInt32(SAApplication.Oggetti.Supporto.Risorsa.Visualizzazione.Originale),
                                                    320,
                                                    240
                                                    )

                    If el.Risorsa.AnteprimaPresente Then
                        hl_Immagine.ImageUrl = String.Format("{0}&Vis={1}",
                                                             el.Risorsa.GetUrl,
                                                             Convert.ToInt32(SAApplication.Oggetti.Supporto.Risorsa.Visualizzazione.Miniatura)
                                                             )
                    Else
                        hl_Immagine.ImageUrl = el.Risorsa.LinkIcona
                    End If

            End Select
        End Sub
    End Class
End Namespace
