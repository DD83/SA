Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAControl
Imports SAApplication.Oggetti.Supporto
Imports SAWeb.Componenti

Partial Public Class GestioneFornitoriIntervenuti
    Inherits System.Web.UI.UserControl
    Private _IDPratica As Integer?

    Public Property Fornitori() As List(Of Fornitore)
        Get
            Return SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("FornitoriIntervenuti")))
        End Get
        Set(ByVal value As List(Of Fornitore))
            ViewState("FornitoriIntervenuti") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property

    Public Property IDPratica() As Integer?
        Get
            If Not _IDPratica.HasValue Then IDPratica = ViewState("IDPratica")
            Return _IDPratica
        End Get
        Set(ByVal Value As Integer?)
            _IDPratica = Value
            ViewState("IDPratica") = _IDPratica

        End Set
    End Property

    Public Property IdComune() As Integer?
        Get
            Return ViewState("IdComune")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IdComune") = Value
        End Set
    End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim _FornitoriIntervenuti As List(Of Fornitore) = FornitoreController.GetFornitoriIntervenuti(_IDPratica)
            Me.Fornitori = _FornitoriIntervenuti
            rp_FornitoriIntervenuti.DataSource = _FornitoriIntervenuti
            rp_FornitoriIntervenuti.DataBind()
        End If
    End Sub

    Public Sub PulisciFornitori()
        If Me.Fornitori IsNot Nothing Then
            Dim _FornitoriIntervenuti As List(Of Fornitore) = Me.Fornitori  'FornitoreController.GetFornitoriIntervenuti(Nothing)
            Dim _ListaVecchi As List(Of Fornitore) = Me.Fornitori
            Dim index As Integer = 0
            For Each c As Fornitore In _ListaVecchi
                If c.Zone.Count = 0 OrElse (Not c.Zone(0).IdComune.HasValue OrElse c.Zone(0).IdComune <> IdComune) Then
                    If Not c.DataCancellazione.HasValue Then
                        If c.IDCollegamentoPraticaFornitore.HasValue Then
                            c.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            c.CancellaCollegamentoPraticaFornitore = True
                            c.IdUtenteCancellazione = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
                            _FornitoriIntervenuti.Add(c)
                        End If
                        Dim _NuovoFornitore As New Fornitore
                        _NuovoFornitore.IDTipoIntervento = c.IDTipoIntervento
                        _NuovoFornitore.TipoIntervento = c.TipoIntervento
                        _NuovoFornitore.IDTipoIntervento = c.IDTipoIntervento
                        _NuovoFornitore.IDPratica = c.IDPratica

                        Dim z As New Zona
                        If IdComune IsNot Nothing Then z = ZonaController.GetComune(IdComune)
                        _NuovoFornitore.Zone.Add(z)
                        _NuovoFornitore.TipoFornitore = Nothing
                        _NuovoFornitore.Persona = Nothing
                        _FornitoriIntervenuti(index) = _NuovoFornitore

                    End If
                Else
                    _FornitoriIntervenuti(index) = c
                End If
                index += 1
            Next

            Me.Fornitori = _FornitoriIntervenuti
            rp_FornitoriIntervenuti.DataSource = _FornitoriIntervenuti
            rp_FornitoriIntervenuti.DataBind()
        End If

    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try

            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Dim Ri As RepeaterItem = DirectCast(_aut.Parent, RepeaterItem)
            Dim RpIndex As Integer = Ri.ItemIndex

            Dim _ddl As GeDropDownList = DirectCast(Ri.FindControl("ddl_TipoFornitore"), GeDropDownList)
            Dim img_Contatti As Image = DirectCast(Ri.FindControl("img_Contatti"), Image)
            Dim img_NoteSalaOperativa As Image = DirectCast(Ri.FindControl("img_NoteSalaOperativa"), Image)
            Dim ltr_NoteSalaOperativa As Literal = DirectCast(Ri.FindControl("ltr_NoteSalaOperativa"), Literal)
            Dim hm_contatti As AjaxControlToolkit.HoverMenuExtender = DirectCast(Ri.FindControl("hm_contatti"), AjaxControlToolkit.HoverMenuExtender)

            Select Case _aut.ID.ToLower

                Case "AUT_Comune".ToLower
                    StrumentiControllo.RiempiListe(_ddl.Items, TipoGenericoController.GetTipiFornitori(If(_aut.ValoreDB = "", Nothing, Integer.Parse(_aut.ValoreDB))).ToArray, "ID", "DescrizioneTipo", True, True)
                    Dim _AUT_Fornitore As GeAutoCompleter = DirectCast(Ri.FindControl("AUT_Fornitore"), GeAutoCompleter)
                    _AUT_Fornitore.Text = ""
                    _AUT_Fornitore.ValoreDB = ""
                    ValuesChanged(RpIndex, _AUT_Fornitore.CampoDB, _AUT_Fornitore.ValoreDB)
                    ValuesChanged(RpIndex, "Persona.Cognome", _AUT_Fornitore.Text)
                    ValuesChanged(RpIndex, _ddl.CampoDB, _ddl.ValoreDB)
                    If IsNumeric(_aut.ValoreDB) Then IdComune = Integer.Parse(_aut.ValoreDB)
                    _AUT_Fornitore.ContextKey = _aut.ValoreDB & "," & _ddl.ValoreDB
                    img_Contatti.Visible = False
                    img_NoteSalaOperativa.Visible = False
                Case "AUT_Fornitore".ToLower
                    Dim CP As List(Of Fornitore) = Me.Fornitori
                    Dim _NuovoFornitore As Fornitore = FornitoreController.getOggetto(Integer.Parse(_aut.ValoreDB))

                    Dim z As New Zona
                    If IdComune.HasValue Then z = ZonaController.GetComune(IdComune)
                    _NuovoFornitore.Zone.Add(z)

                    _NuovoFornitore.IDTipoIntervento = CP(RpIndex).IDTipoIntervento
                    _NuovoFornitore.TipoIntervento = CP(RpIndex).TipoIntervento
                    _NuovoFornitore.IDCollegamentoPraticaFornitore = CP(RpIndex).IDCollegamentoPraticaFornitore
                    hm_contatti.DynamicContextKey = _NuovoFornitore.ID.ToString
                    img_Contatti.Visible = True
                    If String.IsNullOrEmpty(_NuovoFornitore.NoteSalaOperativa) Then
                        img_NoteSalaOperativa.Visible = False
                    Else
                        ltr_NoteSalaOperativa.Text = "<b" & System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_NoteSalaOperativa") & "</b><hr />" & _NuovoFornitore.NoteSalaOperativa
                        img_NoteSalaOperativa.Visible = True
                    End If

                    CP(RpIndex) = _NuovoFornitore

                    Me.Fornitori = CP

                    Dim AUT_Targa As GeAutoCompleter = CType(_aut.Parent.FindControl("AUT_Targa"), GeAutoCompleter)
                    AUT_Targa.ContextKey = _NuovoFornitore.ID
                    AUT_Targa.SolaLettura = False

                Case "AUT_Targa".ToLower
                    Dim CP As List(Of Fornitore) = Me.Fornitori
                    Dim _Veicolo As Veicolo = VeicoloController.GetVeicolo(_aut.Text)
                    CP(RpIndex).VeicoloPratica = _Veicolo
                    Me.Fornitori = CP
            End Select

            ValuesChanged(RpIndex, _aut.CampoDB, _aut.ValoreDB)

        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub


    Private Sub ValuesChanged(ByVal Index As Integer, ByVal CampoDB As String, ByVal Valore As String)
        Dim _FornitoriIntervenuti As List(Of Fornitore) = Me.Fornitori
        GestioneOgetti.ScriviProprieta(_FornitoriIntervenuti(Index), CampoDB, Valore)
        Me.Fornitori = _FornitoriIntervenuti
    End Sub

  

    Private Sub rp_FornitoriIntervenuti_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_FornitoriIntervenuti.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                If DirectCast(e.Item.DataItem, Fornitore).DataCancellazione.HasValue Then
                    e.Item.Visible = False
                Else
                    Dim _Fornitore As Fornitore = e.Item.DataItem
                    Dim _ddl As GeDropDownList = DirectCast(e.Item.FindControl("ddl_TipoFornitore"), GeDropDownList)
                    Dim AUT_Comune As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Comune"), GeAutoCompleter)
                    Dim Txt_Fornitore As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Fornitore"), GeAutoCompleter)
                    Dim Txt_Targa As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Targa"), GeAutoCompleter)
                    Dim img_Contatti As Image = DirectCast(e.Item.FindControl("img_Contatti"), Image)
                    Dim img_NoteSalaOperativa As Image = DirectCast(e.Item.FindControl("img_NoteSalaOperativa"), Image)

                    If _Fornitore.Zone.Count > 0 AndAlso _Fornitore.Zone(0).IdComune.HasValue Then
                        AUT_Comune.ValoreDB = _Fornitore.Zone(0).IdComune
                        AUT_Comune.Text = _Fornitore.Zone(0).Comune
                        StrumentiControllo.RiempiListe(_ddl.Items, TipoGenericoController.GetTipiFornitori(_Fornitore.Zone(0).IdComune).ToArray, "ID", "DescrizioneTipo", True, True)
                        If _Fornitore.TipoFornitore IsNot Nothing AndAlso _Fornitore.TipoFornitore.ID.HasValue Then _ddl.SelectedValue = _Fornitore.TipoFornitore.ID
                        Txt_Fornitore.ContextKey = AUT_Comune.ValoreDB & "," & _ddl.ValoreDB
                    Else
                        AUT_Comune.Text = ""
                        AUT_Comune.ValoreDB = ""
                        _ddl.Items.Clear()
                    End If

                    If Not GestioneOgetti.NothingOrMinValue(_Fornitore.ID) Then
                        Txt_Fornitore.ValoreDB = _Fornitore.ID
                        Txt_Targa.SolaLettura = False
                        Txt_Fornitore.Text = _Fornitore.Persona.Denominazione
                        img_Contatti.Visible = True
                        img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(_Fornitore.NoteSalaOperativa)
                    Else
                        img_Contatti.Visible = False
                        img_NoteSalaOperativa.Visible = False
                        Txt_Fornitore.ValoreDB = ""
                        Txt_Fornitore.Text = ""
                    End If

                    If _Fornitore.VeicoloPratica IsNot Nothing AndAlso _Fornitore.VeicoloPratica.ID.HasValue Then
                        Txt_Fornitore.ValoreDB = _Fornitore.VeicoloPratica.ID
                        Txt_Targa.ValoreDB = _Fornitore.VeicoloPratica.Targa
                    End If
                End If
        End Select

    End Sub
    Protected Sub CambioFornitore(ByVal sender As Object, ByVal e As EventArgs)
        Dim _ddl As GeDropDownList = CType(sender, GeDropDownList)
        Dim Ri As RepeaterItem = DirectCast(_ddl.Parent, RepeaterItem)

        Dim _AUT_Fornitore As GeAutoCompleter = DirectCast(Ri.FindControl("AUT_Fornitore"), GeAutoCompleter)
        Dim _AUT_Comune As GeAutoCompleter = DirectCast(Ri.FindControl("AUT_Comune"), GeAutoCompleter)
        Dim img_contatti As Image = DirectCast(Ri.FindControl("img_contatti"), Image)
        Dim img_NoteSalaOperativa As Image = DirectCast(Ri.FindControl("img_NoteSalaOperativa"), Image)
        Dim RpIndex As Integer = Ri.ItemIndex

        _AUT_Fornitore.Text = ""
        _AUT_Fornitore.ValoreDB = ""
        _AUT_Fornitore.ContextKey = _AUT_Comune.ValoreDB & "," & _ddl.ValoreDB
        img_contatti.Visible = False
        img_NoteSalaOperativa.Visible = False

        ValuesChanged(RpIndex, _ddl.CampoDB, _ddl.ValoreDB)
        ValuesChanged(RpIndex, _AUT_Fornitore.CampoDB, _AUT_Fornitore.ValoreDB)
        ValuesChanged(RpIndex, "Persona.Cognome", _AUT_Fornitore.Text)

    End Sub

    Protected Sub CancellaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim Ri As RepeaterItem = DirectCast(sender.Parent, RepeaterItem)

        Dim _FornitoriIntervenuti As List(Of Fornitore) = Me.Fornitori
        Dim RpIndex As Integer = Ri.ItemIndex

        Dim _Fornitore As Fornitore = _FornitoriIntervenuti(RpIndex)
        _Fornitore.CancellaCollegamentoPraticaFornitore = True
        Me.Fornitori = _FornitoriIntervenuti

        Dim _aut As GeAutoCompleter = DirectCast(Ri.FindControl("AUT_Fornitore"), GeAutoCompleter)
        Dim img_contatti As Image = DirectCast(Ri.FindControl("img_contatti"), Image)
        Dim img_NoteSalaOperativa As Image = DirectCast(Ri.FindControl("img_NoteSalaOperativa"), Image)

        _aut.ValoreDB = ""
        _aut.Text = ""
        img_contatti.Visible = False
        img_NoteSalaOperativa.Visible = False

        ValuesChanged(RpIndex, _aut.CampoDB, _aut.ValoreDB)
        ValuesChanged(RpIndex, "Persona.Cognome", _aut.Text)
    End Sub



End Class