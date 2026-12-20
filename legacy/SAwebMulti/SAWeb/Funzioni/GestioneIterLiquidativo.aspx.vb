Imports SAApplication
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAWeb.Componenti
Imports CTRL = SAApplication.Controller
Imports Obj = SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Pratica
Imports Microsoft.Reporting.WinForms
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports AjaxControlToolkit

Public Class GestioneIterLiquidativo
    Inherits PaginaBase
#Region "Proprietà"
    Private Property IterLiquidativo() As SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo
        Get
            Return ViewState("IterLiquidativo")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.IterLiquidativo)
            ViewState("IterLiquidativo") = Value
        End Set
    End Property
    Private Property AzioneIterLiquidativo() As SAApplication.Oggetti.Supporto.Pratiche.AzioneIterLiquidativo
        Get
            Return ViewState("AzioneIterLiquidativo")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Pratiche.AzioneIterLiquidativo)
            ViewState("AzioneIterLiquidativo") = Value
        End Set
    End Property



#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim IdVeicolo As Integer?
        If Not Request("IdVeicolo") Is Nothing AndAlso IsNumeric(Request("IdVeicolo")) Then IdVeicolo = CInt(Request("IdVeicolo"))

        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                If Not Request("ID") Is Nothing Then
                    Dim IDIterLiquidativo As Integer? = CInt(Request("ID"))
                    Dim _IterLiquidativo As Oggetti.Supporto.Pratiche.IterLiquidativo
                    _IterLiquidativo = IterLiquidativoController.getOggetto(IDIterLiquidativo)

                    lbl_NumeroPratica.Text = _IterLiquidativo.Pratica.Numero
                    lbl_DataSinistro.Text = _IterLiquidativo.Pratica.DataCreazione
                    If _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue Then lbl_DataAcquisizioneVerbale.Text = _IterLiquidativo.Pratica.DataAcquisizioneVerbaleIntegrale
                    lbl_costoPratica.Text = 0
                    lbl_importoProforma.Text = 0
                    lbl_Totale.Text = 0
                    If _IterLiquidativo.Proforma.ID.HasValue Then
                        lbl_NumeroProforma.Text = _IterLiquidativo.Proforma.Numero
                        lbl_DataProforma.Text = _IterLiquidativo.Proforma.DataDocumento
                        If _IterLiquidativo.Proforma.ImportoTotale.HasValue Then lbl_importoProforma.Text = _IterLiquidativo.Proforma.ImportoTotale
                        lbl_StatoProforma.Text = _IterLiquidativo.Proforma.Stato
                        Dim l As List(Of ImportoLiquidato) = ImportoLiquidatoController.GetImportiLiquidatiProForma(_IterLiquidativo.Proforma.ID, Nothing)
                        If l.Count > 0 Then
                            lbl_Totale.Text = l.FindAll(Function(f) f.ImportoLiquidato.HasValue).Sum(Function(f) f.ImportoLiquidato)
                            Rp_Liquidazioni.DataSource = l.FindAll(Function(f) f.ImportoLiquidato.HasValue AndAlso f.ImportoLiquidato > 0)
                            Rp_Liquidazioni.DataBind()
                        End If
                    End If

                    lbl_comune.Text = _IterLiquidativo.Pratica.Zona.Comune
                    lbl_Indirizzo.Text = _IterLiquidativo.Pratica.Zona.Indirizzo

                    If _IterLiquidativo.Pratica.Costo.HasValue Then lbl_costoPratica.Text += _IterLiquidativo.Pratica.Costo
                    If _IterLiquidativo.Pratica.CostoFornitoriEsterni.HasValue Then lbl_costoPratica.Text += _IterLiquidativo.Pratica.CostoFornitoriEsterni

                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, _IterLiquidativo.Pratica.ID)
                    _IterLiquidativo.Pratica.Veicoli = Veicoli

                    rp_Veicoli.DataSource = _IterLiquidativo.Pratica.Veicoli
                    rp_Veicoli.DataBind()

                    Me.IterLiquidativo = _IterLiquidativo




                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = IterLiquidativoController.GetFascicolo(Dm, _IterLiquidativo)

                    gv_ListaAllegati.DataSource = _Elementi
                    gv_ListaAllegati.DataBind()

                End If
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
        'Creo i tab Per ogni veicolo della pratica
        Dim tc As New TabContainer
        tc.ID = "TabContainerVeicoli"
        tc.CssClass = "Tab"
        tc.Attributes.Item("OnActiveTabChanged") = "TabContainerVeicoli_ActiveTabChanged"
        For Each v As Veicolo In IterLiquidativo.Pratica.Veicoli
            Dim t As New TabPanel
            t.HeaderText = v.Targa & " - " & v.Assicurazione.Persona.Denominazione
            t.ID = "tab_" & v.ID
            t.Visible = True
            Dim ascx As DettaglioIterLiquidativo
            ascx = DirectCast(Me.LoadControl("~/ComponentiTemplate/DettaglioIterLiquidativo.ascx"), DettaglioIterLiquidativo)
            ascx.Veicolo = v
            t.Controls.Add(ascx)
            tc.Tabs.Add(t)
        Next
        GeSezione1.Controls.Add(tc)
        If IdVeicolo.HasValue Then tc.ActiveTabIndex = IterLiquidativo.Pratica.Veicoli.FindIndex(Function(f) f.ID.HasValue AndAlso f.ID = IdVeicolo)

    End Sub

    Public Sub TabContainerVeicoli_ActiveTabChanged(sender As Object, e As System.EventArgs)
        Dim ascx As DettaglioIterLiquidativo
        ascx = DirectCast(Me.LoadControl("~/ComponentiTemplate/DettaglioIterLiquidativo.ascx"), DettaglioIterLiquidativo)

    End Sub

    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)
                Dim chk_Star As CheckBox = DirectCast(e.Row.FindControl("chk_Star"), CheckBox)
                If el.ID.HasValue Then chk_Star.Attributes.Add("onclick", "AggiornaStar(" & el.ID & ",this.checked,this)")
                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    Risorsa_Allegata.ValoreDB = el.Risorsa
                End If
        End Select
    End Sub

    <System.Web.Services.WebMethod()> _
    <System.Web.Script.Services.ScriptMethod()> _
    Public Shared Function AggiornaEvidenza(ByVal ID As Integer, ByVal Evidenza As Boolean) As String
        Dim DM As New SAApplication.DataManager
        Try

            Dim _el As ElementoFascicolo = ElementoFascicoloController.getOggetto(DM, ID)
            _el.Evidenza = Evidenza
            ElementoFascicoloController.Aggiorna(DM, _el)
        Catch ex As Exception
            Throw New Exception("Errore durante l'aggiornamento dell'evidenza")
        Finally
            DM.Dispose()
        End Try
        Return ""
    End Function

    Private Sub rp_Veicoli_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Veicoli.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim _Veicolo As Veicolo = DirectCast(e.Item.DataItem, Veicolo)

                Dim img_contatti_CentroLiquidazione As Image = DirectCast(e.Item.FindControl("img_contatti_CentroLiquidazione"), Image)
                img_contatti_CentroLiquidazione.Visible = Not GestioneOgetti.NothingOrMinValue(_Veicolo.CentroLiquidazione.ID)

                Dim img_contatti_Liquidatore As Image = DirectCast(e.Item.FindControl("img_contatti_Liquidatore"), Image)
                img_contatti_Liquidatore.Visible = Not GestioneOgetti.NothingOrMinValue(_Veicolo.Liquidatore.ID)

        End Select

    End Sub
End Class