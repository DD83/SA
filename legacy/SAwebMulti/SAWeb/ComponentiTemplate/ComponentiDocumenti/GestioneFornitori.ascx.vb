Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports obj = SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAControl
Imports SAApplication
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports SAWeb.Componenti
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller

Partial Public Class GestioneFornitori
    Inherits System.Web.UI.UserControl

    Public Event OnScatenaErrore As EventHandler


    Protected Property ApertoBoxRifiuti() As Boolean


    Public Property ListaInterventiPratica() As List(Of InterventoPratica)
        Get
            Dim _ListaInterventi As List(Of InterventoPratica)
            If ViewState("IdListaInterventiPratica") Is Nothing Then
                _ListaInterventi = New List(Of InterventoPratica)
            Else
                _ListaInterventi = LeggiDatiTemporanei(ViewState("IdListaInterventiPratica"))
            End If
            Return _ListaInterventi
        End Get
        Private Set(ByVal value As List(Of InterventoPratica))
            ViewState("IdListaInterventiPratica") = SalvaDatiTemporanei(value)
        End Set

    End Property
    Public Property TipoFornitore() As obj.TipoGenerico
        Get
            Return ViewState("TipoFornitore")
        End Get
        Set(ByVal Value As obj.TipoGenerico)
            ViewState("TipoFornitore") = Value
        End Set
    End Property
    Public Property IDPratica() As Integer?
        Get
            Return ViewState("IDPratica")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDPratica") = Value
        End Set
    End Property
    Public Property Nome() As Nomi
        Get
            Return ViewState("NomeFornitore")
        End Get
        Set(ByVal Value As Nomi)
            ViewState("NomeFornitore") = Value
        End Set
    End Property
    Public Property IDProvincia() As Integer?
        Get
            Return ViewState("IDProvincia")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDProvincia") = Value
        End Set
    End Property
    Public Property IDRegione() As Integer?
        Get
            Return ViewState("IDRegione")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDRegione") = Value
        End Set
    End Property
    Public Property Provincia() As String
        Get
            Return ViewState("Provincia")
        End Get
        Set(ByVal Value As String)
            ViewState("Provincia") = Value
        End Set
    End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim dm As New SAApplication.DataManager
        Try

            If Not IsPostBack Then

                Dim listaLavoroPra As List(Of InterventoPratica) = InterventoPraticaController.GetInterventiPratica(dm, Me.IDPratica, Me.TipoFornitore.ID)
                Me.ListaInterventiPratica = listaLavoroPra
                rp_CLO.DataSource = listaLavoroPra
                rp_CLO.DataBind()
                Select Case Me.Nome
                    Case Nomi.CLO : cmd_AggiungiFornitore.Text += " CLO"
                    Case Nomi.FornitoreEsterno : cmd_AggiungiFornitore.Text += " " + Resources.Common.ltl_FornitoreEsterno
                End Select

            End If

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub

    Public Sub CaricaInterventi(ByVal _Intervento As InterventoPratica, ByVal Indice As Integer?)
        Dim _listaInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica

        If Not Indice.HasValue OrElse Indice > _listaInterventi.Count - 1 Then
            _listaInterventi.Add(_Intervento)
        Else
            Dim Esiste As Integer = _listaInterventi.FindIndex(Function(int) int.Fornitore IsNot Nothing AndAlso int.Fornitore.ID.HasValue AndAlso int.Fornitore.ID = _Intervento.Fornitore.ID)
            If Esiste < 0 Then
                If _listaInterventi.Item(Indice).ID.HasValue Then
                    Dim count As Integer = _listaInterventi.Count - 1
                    For i As Integer = count To Indice
                        If i = count Then
                            _listaInterventi.Add(_listaInterventi.Item(i))
                        Else
                            _listaInterventi(i + 1) = _listaInterventi(i)
                        End If
                    Next
                End If
                _listaInterventi.Item(Indice) = _Intervento
            End If
        End If
        Me.ListaInterventiPratica = _listaInterventi
        rp_CLO.DataSource = _listaInterventi
        rp_CLO.DataBind()
    End Sub

    Public Sub CaricaFornitore(ByVal _Fornitore As obj.Fornitore)

        Dim _InterventoPratica As New InterventoPratica
        If Me.ListaInterventiPratica.Count = 0 Then _InterventoPratica.Principale = True
        _InterventoPratica.IDFornitore = _Fornitore.ID
        _InterventoPratica.IDPratica = Me.IDPratica
        _InterventoPratica.Fornitore = _Fornitore
        _InterventoPratica.Zona.IdProvincia = IDProvincia
        _InterventoPratica.Zona.Provincia = Provincia
        _InterventoPratica.Zona.IdRegione = IDRegione

        _InterventoPratica.Tariffari = TariffarioController.GetTariffari(Tariffario.Tipologie.Fornitore)
        CaricaInterventi(_InterventoPratica, Nothing)

    End Sub

    Private Sub rp_CLO_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_CLO.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim _Intervento As InterventoPratica = DirectCast(e.Item.DataItem, InterventoPratica)
                If _Intervento.Cancellato Then
                    e.Item.Visible = False
                Else
                    Dim _ddl As GeDropDownList = DirectCast(e.Item.FindControl("DDL_Regioni"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddl.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True, True)
                    Dim AUT_Provincia As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Provincia"), GeAutoCompleter)
                    If Not GestioneOgetti.NothingOrMinValue(_Intervento.Zona.IdRegione) Then
                        _ddl.SelectedValue = _Intervento.Zona.IdRegione
                        AUT_Provincia.ContextKey = _Intervento.Zona.IdRegione
                    End If

                    If Not GestioneOgetti.NothingOrMinValue(_Intervento.Zona.IdProvincia) Then
                        AUT_Provincia.ValoreDB = _Intervento.Zona.IdProvincia
                        AUT_Provincia.Text = _Intervento.Zona.Provincia
                    Else
                        AUT_Provincia.Text = ""
                        AUT_Provincia.ValoreDB = ""
                    End If
                    Dim _ddl2 As GeDropDownList = DirectCast(e.Item.FindControl("DDL_DotazioniDisponibili"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddl2.Items, DotazioneController.GetDotazioni(_Intervento.Zona.IdRegione, If(GestioneOgetti.NothingOrMinValue(_Intervento.Zona.IdProvincia), Nothing, _Intervento.Zona.IdProvincia), _Intervento.Zona.IdTratta, Me.TipoFornitore.ID).ToArray, "ID", "Dotazione", True, True)
                    If _Intervento.Dotazione IsNot Nothing AndAlso Not GestioneOgetti.NothingOrMinValue(_Intervento.Dotazione.ID) Then _ddl2.SelectedValue = _Intervento.Dotazione.ID

                    Dim _ddl3 As GeDropDownList = DirectCast(e.Item.FindControl("DDL_CLO"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddl3.Items, FornitoreController.GetFornitori(_Intervento.Zona.IdRegione, If(GestioneOgetti.NothingOrMinValue(_Intervento.Zona.IdProvincia), Nothing, _Intervento.Zona.IdProvincia), Nothing, Nothing, _Intervento.Zona.IdTratta, If(GestioneOgetti.NothingOrMinValue(_Intervento.Dotazione.ID), Nothing, _Intervento.Dotazione.ID), Me.TipoFornitore.ID, Nothing, Nothing).ToArray, "ID", "Persona.Denominazione", True, True)
                    If _Intervento.Fornitore IsNot Nothing AndAlso Not GestioneOgetti.NothingOrMinValue(_Intervento.IDFornitore) Then
                        _ddl3.SelectedValue = _Intervento.IDFornitore
                        If _Intervento.Latitudine.HasValue AndAlso _Intervento.Longitudine.HasValue Then
                            If _Intervento.LatitudineTermine.HasValue AndAlso _Intervento.LongitudineTermine.HasValue Then
                                Dim hl_Mappa As GeHyperLink = DirectCast(e.Item.FindControl("hl_Termine"), GeHyperLink)
                                hl_Mappa.Visible = True
                                hl_Mappa.NavigateUrl = String.Format("https://maps.google.com/maps?saddr={0},{1}&daddr={2},{3}", _Intervento.Latitudine.ToString.Replace(",", "."), _Intervento.LongitudineTermine.ToString.Replace(",", "."), _Intervento.LatitudineTermine.ToString.Replace(",", "."), _Intervento.Longitudine.ToString.Replace(",", "."))
                            Else
                                Dim hl_Mappa As GeHyperLink = DirectCast(e.Item.FindControl("hl_arrivo"), GeHyperLink)
                                hl_Mappa.Visible = True
                                hl_Mappa.NavigateUrl = String.Format("http://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:green%7Clabel:CL%7C{0},{1}&zoom=17&size=400x400&sensor=false", _Intervento.Latitudine.ToString.Replace(",", "."), _Intervento.Longitudine.ToString.Replace(",", "."))
                            End If
                        End If

                        Dim ddl_mezzo As GeDropDownList = DirectCast(e.Item.FindControl("ddl_mezzo"), GeDropDownList)
                        StrumentiControllo.RiempiListe(ddl_mezzo.Items, VeicoloController.GetVeicoliFornitore(_Intervento.IDFornitore).ToArray, "ID", "MatricolaConMezzo", True, True)
                        If Not GestioneOgetti.NothingOrMinValue(_Intervento.Mezzo.ID) Then ddl_mezzo.ValoreDB = _Intervento.Mezzo.ID

                        BindaInfrazioni(e.Item, _Intervento)

                    End If


                    If _Intervento.DotazioniUsate IsNot Nothing Then
                        Dim gv As GeGridView = DirectCast(e.Item.FindControl("dg_Dotazioni"), GeGridView)
                        gv.DataSource = _Intervento.DotazioniUsate
                        AddHandler gv.RowDataBound, New GridViewRowEventHandler(AddressOf Dg_ItemDataBound)
                        gv.DataBind()
                    End If

                    If _Intervento.Tariffari IsNot Nothing Then
                        Dim gv As GeGridView = DirectCast(e.Item.FindControl("dg_AccessoriCLO"), GeGridView)
                        gv.DataSource = _Intervento.Tariffari
                        AddHandler gv.RowDataBound, New GridViewRowEventHandler(AddressOf Dg_ItemDataBound)
                        gv.DataBind()
                    End If

                    If _Intervento.Materiali IsNot Nothing Then
                        Dim gv As GeGridView = DirectCast(e.Item.FindControl("dg_Materiali"), GeGridView)
                        gv.DataSource = _Intervento.Materiali
                        gv.DataBind()
                    End If
                    If Me.IDPratica.HasValue Then
                        e.Item.FindControl("img_rifiuti").Visible = True
                        Dim gv As GeGridView = DirectCast(e.Item.FindControl("GV_RifiutiNonPericolosi"), GeGridView)
                        AddHandler gv.RowDataBound, New GridViewRowEventHandler(AddressOf Dg_ItemDataBound)
                        gv.DataSource = _Intervento.RifiutiNonPericolosi
                        gv.DataBind()
                        gv = DirectCast(e.Item.FindControl("GV_RifiutiPericolosi"), GeGridView)
                        AddHandler gv.RowDataBound, New GridViewRowEventHandler(AddressOf Dg_ItemDataBound)
                        gv.DataSource = _Intervento.RifiutiPericolosi
                        gv.DataBind()
                        Select Case Me.Nome
                            Case Nomi.FornitoreEsterno
                                Dim bt As GeLinkButton = e.Item.FindControl("bt_AggiungiRifiutoPer")
                                bt.Visible = True
                                bt = e.Item.FindControl("bt_AggiungiRifiutoNonPer")
                                bt.Visible = True
                        End Select
                    End If
                    Dim ltr_Nome As Literal = DirectCast(e.Item.FindControl("ltr_Nome"), Literal)
                    Dim cmd_RimuoviFornitore As GeLinkButton = DirectCast(e.Item.FindControl("cmd_RimuoviFornitore"), GeLinkButton)
                    Select Case Me.Nome
                        Case Nomi.CLO
                            ltr_Nome.Text = "CLO"
                            cmd_RimuoviFornitore.ToolTip = System.Web.HttpContext.GetGlobalResourceObject("Common", "ltl_RimuoviCLO")
                        Case Nomi.FornitoreEsterno
                            ltr_Nome.Text = "Fornitore"
                            cmd_RimuoviFornitore.ToolTip = "Rimuovi questo Fornitore"
                    End Select
                    Dim ck_Principale As GeCheckBox = DirectCast(e.Item.FindControl("ck_Principale"), GeCheckBox)
                    If _Intervento.Principale.HasValue Then ck_Principale.Checked = _Intervento.Principale

                    Dim img_Contatti As Image = DirectCast(e.Item.FindControl("img_Contatti"), Image)
                    Dim img_NoteSalaOperativa As Image = DirectCast(e.Item.FindControl("img_NoteSalaOperativa"), Image)

                    If Not GestioneOgetti.NothingOrMinValue(_Intervento.IDFornitore) Then
                        img_Contatti.Visible = True
                        img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(_Intervento.Fornitore.NoteSalaOperativa)
                    Else
                        img_Contatti.Visible = False
                        img_NoteSalaOperativa.Visible = False
                    End If
                    End If
        End Select
    End Sub

    Protected Sub DDLSelectedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _ddl As GeDropDownList = CType(sender, GeDropDownList)
        Dim _IDRegioneLavoro As Integer? = Nothing
        Dim _IDProvinciaLavoro As Integer? = Nothing
        Dim _IDDotazioneLavoro As Integer? = Nothing
        Dim _IDFornitoreLavoro As Integer? = Nothing
        'Dim Dm As New SAApplication.DataManager()
        Dim ListInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica
        Dim _RpItemIndex As Integer = CType(CType(sender, Control).Parent, RepeaterItem).ItemIndex
        Dim _Intervento As InterventoPratica = ListInterventi(_RpItemIndex)
        GestioneOgetti.ScriviProprieta(_Intervento, _ddl.CampoDB, _ddl.ValoreDB)
        ' ValueChanged(_ddl, e)
        Try
            Select Case _ddl.ID.ToLower
                Case "DDL_DotazioniDisponibili".ToLower
                    Dim Ri As RepeaterItem = DirectCast(DirectCast(sender, Control).Parent, RepeaterItem)
                    Dim _ddl1 As GeDropDownList = DirectCast(Ri.FindControl("DDL_DotazioniDisponibili"), GeDropDownList)
                    Dim _ddl2 As GeDropDownList = DirectCast(Ri.FindControl("DDL_CLO"), GeDropDownList)
                    Dim _ddl3 As GeDropDownList = DirectCast(Ri.FindControl("ddl_Regioni"), GeDropDownList)
                    Dim AUT_IDProvincia As GeAutoCompleter = DirectCast(Ri.FindControl("AUT_Provincia"), GeAutoCompleter)

                    If IsNumeric(AUT_IDProvincia.ValoreDB) Then _IDProvinciaLavoro = Integer.Parse(AUT_IDProvincia.ValoreDB)
                    If _ddl3.SelectedValue IsNot Nothing AndAlso IsNumeric(_ddl3.SelectedValue) Then _IDRegioneLavoro = CInt(_ddl3.SelectedValue)
                    If _ddl1.SelectedValue IsNot Nothing AndAlso IsNumeric(_ddl1.SelectedValue) Then _IDDotazioneLavoro = CInt(_ddl1.SelectedValue)
                    If _ddl2.SelectedValue IsNot Nothing AndAlso IsNumeric(_ddl2.SelectedValue) Then _IDFornitoreLavoro = CInt(_ddl2.SelectedValue)
                    StrumentiControllo.RiempiListe(_ddl2.Items, FornitoreController.GetFornitori(_IDRegioneLavoro, _IDProvinciaLavoro, Nothing, Nothing, _Intervento.Zona.IdTratta, _IDDotazioneLavoro, Me.TipoFornitore.ID, Nothing, Nothing).ToArray, "ID", "Persona.Denominazione", True, True)
                    Try
                        _ddl2.SelectedValue = _IDFornitoreLavoro.ToString
                    Catch ex As Exception
                        _ddl2.SelectedIndex = -1
                        GestioneOgetti.ScriviProprieta(_Intervento, _ddl2.CampoDB, _ddl2.ValoreDB)
                    End Try
                Case "DDL_Regioni".ToLower
                    Dim RI As RepeaterItem = DirectCast(DirectCast(sender, Control).Parent, RepeaterItem)
                    Dim _AUT_IDProvincia As GeAutoCompleter = DirectCast(RI.FindControl("AUT_Provincia"), GeAutoCompleter)
                    Dim _ddl2 As GeDropDownList = DirectCast(RI.FindControl("DDL_CLO"), GeDropDownList)
                    Dim _ddl1 As GeDropDownList = DirectCast(RI.FindControl("DDL_DotazioniDisponibili"), GeDropDownList)
                    _AUT_IDProvincia.ValoreDB = ""
                    _AUT_IDProvincia.Text = ""
                    _AUT_IDProvincia.ContextKey = _ddl.ValoreDB
                    _ddl2.SelectedIndex = -1
                    _ddl1.SelectedIndex = -1
                    If IsNumeric(_ddl.SelectedValue) Then
                        StrumentiControllo.RiempiListe(_ddl2.Items, FornitoreController.GetFornitori(CInt(_ddl.SelectedValue), Nothing, Nothing, Nothing, Nothing, Nothing, Me.TipoFornitore.ID, Nothing, Nothing).ToArray, "ID", "Persona.Denominazione", True, True)
                        StrumentiControllo.RiempiListe(_ddl1.Items, DotazioneController.GetDotazioni(CInt(_ddl.SelectedValue), Nothing, Nothing, Me.TipoFornitore.ID).ToArray, "ID", "Dotazione", True, True)
                    Else
                        _ddl2.Items.Clear()
                        _ddl1.Items.Clear()
                    End If
                    ValueChanged(_ddl1, e)
                    ValueChanged(_ddl2, e)
                    GestioneOgetti.ScriviProprieta(_Intervento, "Zona.Provincia", _AUT_IDProvincia.Text)
                    GestioneOgetti.ScriviProprieta(_Intervento, "Zona.IdProvincia", _AUT_IDProvincia.ValoreDB)
                    _Intervento.Zona.IdTratta = Nothing
                    ValueChanged(_AUT_IDProvincia, e)
            End Select
            Me.ListaInterventiPratica = ListInterventi
        Catch ex As Exception
        Finally
            'Dm.Dispose()
        End Try



    End Sub

    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim ListInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica
        ' Dim Dm As New SAApplication.DataManager()
        Try
            Dim _RpItemIndex As Integer = CType(CType(sender, Control).Parent, RepeaterItem).ItemIndex
            Dim _Intervento As InterventoPratica = ListInterventi(_RpItemIndex)
            If CType(sender, Control).ID = "DDL_CLO" Then
                GestioneOgetti.ScriviProprieta(_Intervento, "Fornitore", FornitoreController.getOggetto(CInt(_control.ValoreDB)))
                _Intervento.IDFornitore = _Intervento.Fornitore.ID
                _Intervento.Mezzo.ID = Integer.MinValue
                _Intervento.Materiali = MaterialeController.GetMateriali(_Intervento.ID, _Intervento.IDPratica, _Intervento.IDFornitore)
                If _Intervento.ID.HasValue And _Intervento.RifiutiNonPericolosi IsNot Nothing Then
                    For Each _Rifiuto As obj.Rifiuto In _Intervento.RifiutiNonPericolosi
                        _Rifiuto.Fornitore = _Intervento.Fornitore
                    Next
                    For Each _Rifiuto As obj.Rifiuto In _Intervento.RifiutiPericolosi
                        _Rifiuto.Fornitore = _Intervento.Fornitore
                    Next
                Else
                    _Intervento.RifiutiNonPericolosi = RifiutoController.GetRifiuti(_Intervento.IDFornitore.Value, _Intervento.ID, False)
                    _Intervento.RifiutiPericolosi = RifiutoController.GetRifiuti(_Intervento.IDFornitore.Value, _Intervento.ID, True)
                End If
            Else
                GestioneOgetti.ScriviProprieta(_Intervento, _control.CampoDB, _control.ValoreDB)
            End If

            ListInterventi(_RpItemIndex) = _Intervento
            Me.ListaInterventiPratica = ListInterventi
            If CType(sender, Control).ID = "DDL_CLO" Then
                rp_CLO.DataSource = ListInterventi
                rp_CLO.DataBind()
            End If

        Catch ex As Exception
        Finally
            'Dm.Dispose()
        End Try
    End Sub

    Protected Sub SetNow(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim _btn As GeLinkButton = DirectCast(sender, GeLinkButton)
            Dim _rpItem As RepeaterItem = DirectCast(_btn.Parent, RepeaterItem)
            Dim _txt As GeTextBox = DirectCast(_rpItem.FindControl(_btn.CommandArgument), GeTextBox)
            _txt.ValoreDB = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy HH:mm:ss")
            ValueChanged(_txt, e)
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub ValueChangedDG(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim ListInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica
        Try
            Dim dg As GridView = StrumentiControllo.GetParent(sender, GetType(GeGridView))
            Dim RigaDg As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
            Dim _DgItemIndex As Integer = RigaDg.RowIndex
            Dim RigaRp As RepeaterItem = DirectCast(StrumentiControllo.GetParent(dg, GetType(RepeaterItem)), RepeaterItem)
            Dim _RpItemIndex As Integer = RigaRp.ItemIndex
            Dim _Intervento As InterventoPratica = ListInterventi(_RpItemIndex)

            Select Case dg.ID.ToLower
                Case "dg_Dotazioni".ToLower
                    Try
                        _Intervento.DotazioniUsate.Item(_DgItemIndex).ID = Integer.Parse(_control.ValoreDB)
                    Catch
                        _Intervento.DotazioniUsate.Item(_DgItemIndex).ID = Nothing
                    End Try
                Case "dg_AccessoriCLO".ToLower
                    Try
                        _Intervento.Tariffari(_DgItemIndex).Valore = Decimal.Parse(_control.ValoreDB)
                    Catch
                        _Intervento.Tariffari(_DgItemIndex).Valore = 0
                    End Try
                Case "dg_Materiali".ToLower
                    Try
                        _Intervento.Materiali(_DgItemIndex).ValoreScaricato = Decimal.Parse(_control.ValoreDB)
                    Catch
                        _Intervento.Materiali(_DgItemIndex).ValoreScaricato = 0
                    End Try
                Case "GV_RifiutiNonPericolosi".ToLower
                    Select Case CType(sender, Control).ID.ToLower
                        Case "txt_Valore".ToLower
                            Try
                                _Intervento.RifiutiNonPericolosi(_DgItemIndex).KgCaricati = Decimal.Parse(_control.ValoreDB)
                            Catch
                                _Intervento.RifiutiNonPericolosi(_DgItemIndex).KgCaricati = 0
                            End Try
                        Case "AUT_CodiceRif".ToLower, "HD_IDTipoRifiuto".ToLower, "lbl_TipoRifiuto".ToLower
                            GestioneOgetti.ScriviProprieta(_Intervento.RifiutiNonPericolosi(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
                    End Select
                Case "GV_RifiutiPericolosi".ToLower
                    Select Case CType(sender, Control).ID.ToLower
                        Case "txt_Valore".ToLower
                            Try
                                _Intervento.RifiutiPericolosi(_DgItemIndex).KgCaricati = Decimal.Parse(_control.ValoreDB)
                            Catch ex As Exception
                                _Intervento.RifiutiPericolosi(_DgItemIndex).KgCaricati = 0
                            End Try
                            Dim Tot As Decimal = _Intervento.RifiutiPericolosi.Sum(Function(RP) RP.KgCaricati)
                            If Tot > 30000 Then
                                If StrumentiControllo.GetParent(Me, GetType(ControlloDocumentoBase)) IsNot Nothing Then
                                    DirectCast(StrumentiControllo.GetParent(Me, GetType(ControlloDocumentoBase)), ControlloDocumentoBase).ManagerErrori.Errori.Push(New Errore("Errore in inserimento dati", "I Kg dei rifiuti pericolosi superano il limite consentito", Errore.Severity.Info))
                                    Me.ScatenaErrore(Nothing)
                                End If
                            End If
                        Case "AUT_CodiceRif".ToLower, "HD_IDTipoRifiuto".ToLower, "lbl_TipoRifiuto".ToLower
                            GestioneOgetti.ScriviProprieta(_Intervento.RifiutiPericolosi(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
                    End Select

            End Select

            ListInterventi(_RpItemIndex) = _Intervento
            Me.ListaInterventiPratica = ListInterventi
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub AggiungiElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As Control = CType(sender, Control)
        Try
            Dim ListaInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica
            Select Case _control.ID.ToLower
                Case "cmd_AggiungiDotazioneCLO".ToLower
                    Dim _RowIndex As Integer = CType(CType(sender, Control).Parent, RepeaterItem).ItemIndex
                    Dim ListDotazioni As List(Of obj.Dotazione)
                    If ListaInterventi.Item(_RowIndex).DotazioniUsate IsNot Nothing Then
                        ListDotazioni = ListaInterventi.Item(_RowIndex).DotazioniUsate
                    Else
                        ListDotazioni = New List(Of obj.Dotazione)
                    End If
                    Dim _Dot As New obj.Dotazione
                    _Dot.IDFornitore = ListaInterventi.Item(_RowIndex).IDFornitore
                    ListDotazioni.Add(_Dot)
                    ListaInterventi.Item(_RowIndex).DotazioniUsate = ListDotazioni
                    Me.ListaInterventiPratica = ListaInterventi
                    rp_CLO.DataSource = ListaInterventi
                    rp_CLO.DataBind()
                Case "cmd_AggiungiFornitore".ToLower
                    Me.CaricaFornitore(New obj.Fornitore)
                Case "bt_AggiungiRifiutoNonPer".ToLower
                    Me.ApertoBoxRifiuti = True
                    Dim _RowIndex As Integer = CType(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
                    Dim _RifiutiNonPericolosi As List(Of obj.Rifiuto)
                    If ListaInterventi.Item(_RowIndex).RifiutiNonPericolosi IsNot Nothing Then
                        _RifiutiNonPericolosi = ListaInterventi.Item(_RowIndex).RifiutiNonPericolosi
                    Else
                        _RifiutiNonPericolosi = New List(Of obj.Rifiuto)
                    End If
                    Dim _Rifiuto As New obj.Rifiuto
                    _Rifiuto.Fornitore.ID = ListaInterventi.Item(_RowIndex).IDFornitore
                    _RifiutiNonPericolosi.Add(_Rifiuto)
                    ListaInterventi.Item(_RowIndex).RifiutiNonPericolosi = _RifiutiNonPericolosi
                    Me.ListaInterventiPratica = ListaInterventi
                    Dim dg As GridView = CType(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).FindControl("GV_RifiutiNonPericolosi")
                    AddHandler dg.RowDataBound, New GridViewRowEventHandler(AddressOf Dg_ItemDataBound)
                    dg.DataSource = _RifiutiNonPericolosi
                    dg.DataBind()
                Case "bt_AggiungiRifiutoPer".ToLower
                    Me.ApertoBoxRifiuti = True
                    Dim _RowIndex As Integer = CType(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
                    Dim _RifiutiPericolosi As List(Of obj.Rifiuto)
                    If ListaInterventi.Item(_RowIndex).RifiutiPericolosi IsNot Nothing Then
                        _RifiutiPericolosi = ListaInterventi.Item(_RowIndex).RifiutiPericolosi
                    Else
                        _RifiutiPericolosi = New List(Of obj.Rifiuto)
                    End If
                    Dim _Rifiuto As New obj.Rifiuto
                    _Rifiuto.Fornitore.ID = ListaInterventi.Item(_RowIndex).IDFornitore
                    _RifiutiPericolosi.Add(_Rifiuto)
                    ListaInterventi.Item(_RowIndex).RifiutiPericolosi = _RifiutiPericolosi
                    Me.ListaInterventiPratica = ListaInterventi
                    Dim dg As GridView = CType(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).FindControl("GV_RifiutiPericolosi")
                    AddHandler dg.RowDataBound, New GridViewRowEventHandler(AddressOf Dg_ItemDataBound)
                    dg.DataSource = _RifiutiPericolosi
                    dg.DataBind()

            End Select
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub Dg_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow

                Select Case CType(sender, GeGridView).ID.ToLower
                    Case "dg_Dotazioni".ToLower
                        Dim d As obj.Dotazione = e.Row.DataItem
                        If d.DataCancellazione IsNot Nothing Then
                            e.Row.Visible = False
                        Else
                            Dim _ddl As GeDropDownList = DirectCast(e.Row.FindControl("ddl_Dotazione"), GeDropDownList)
                            StrumentiControllo.RiempiListe(_ddl.Items, DotazioneController.GetDotazioni(d.IDFornitore).ToArray, "ID", "Dotazione", True, True)
                            If d.ID.HasValue Then _ddl.SelectedValue = d.ID
                        End If

                    Case "dg_AccessoriCLO".ToLower
                        Dim TipoTariffario As obj.TipoTariffario = DirectCast(e.Row.DataItem, Tariffario).TipoTariffario
                        Select Case Me.Nome
                            Case Nomi.CLO
                                If TipoTariffario.Codice = "StrFor" Then
                                    e.Row.Visible = SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm" Or SicurezzaUtente.IdentitaCorrente.CodRuolo = "TecCon"
                                End If
                            Case Nomi.FornitoreEsterno
                                If TipoTariffario.Codice = "StrFor" Then
                                    e.Row.Visible = SicurezzaUtente.IdentitaCorrente.CodRuolo = "Amm" Or SicurezzaUtente.IdentitaCorrente.CodRuolo = "TecCon"
                                Else
                                    e.Row.Visible = False
                                End If
                        End Select

                    Case "GV_RifiutiPericolosi".ToLower, "GV_RifiutiNonPericolosi".ToLower
                        Select Case Me.Nome
                            Case Nomi.CLO
                                Dim lbl As GeLabel = e.Row.FindControl("lbl_CodiceTipoRifiuto")
                                lbl.Visible = True
                            Case Nomi.FornitoreEsterno
                                Dim auto As GeAutoCompleter = e.Row.FindControl("AUT_CodiceRif")
                                auto.Visible = True
                        End Select

                End Select


        End Select
    End Sub

    Protected Sub EliminaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As Control = DirectCast(sender, Control)
        Dim ListaInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica

        Select Case _control.ID.ToLower
            Case "cmd_EliminaDotazioneCLO".ToLower
                Dim _DgItemIndex As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
                Dim dg As GridView = CType(CType(sender, Control).Parent.Parent.Parent.Parent, GridView)
                Dim _RpItemIndex As Integer = CType(dg.Parent, RepeaterItem).ItemIndex
                Dim _Intervento As InterventoPratica = ListaInterventi(_RpItemIndex)
                If _Intervento.DotazioniUsate(_DgItemIndex).ID Is Nothing Then
                    _Intervento.DotazioniUsate.RemoveAt(_DgItemIndex)
                Else
                    _Intervento.DotazioniUsate(_DgItemIndex).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Intervento.DotazioniUsate(_DgItemIndex).IdUtenteCancellazione = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
                End If
                ListaInterventi(_RpItemIndex) = _Intervento
                Me.ListaInterventiPratica = ListaInterventi
            Case "cmd_RimuoviFornitore".ToLower
                Dim _RpItemIndex As Integer = CType(sender.Parent, RepeaterItem).ItemIndex
                Dim _Principale As Boolean = ListaInterventi(_RpItemIndex).Principale
                If ListaInterventi(_RpItemIndex).ID Is Nothing Then
                    ListaInterventi.RemoveAt(_RpItemIndex)
                Else
                    ListaInterventi(_RpItemIndex).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    ListaInterventi(_RpItemIndex).IdUtenteCancellazione = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
                End If
                If _Principale And ListaInterventi.Count > 0 Then ListaInterventi(0).Principale = True
                Me.ListaInterventiPratica = ListaInterventi
        End Select
        rp_CLO.DataSource = ListaInterventi
        rp_CLO.DataBind()
    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        'Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Dim _IDDotazioneLavoro As Integer? = Nothing

            Dim ListInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica
            Dim _RpItemIndex As Integer = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
            Dim _Intervento As InterventoPratica = ListInterventi(_RpItemIndex)
            Select Case _aut.ID.ToLower

                Case "AUT_Provincia".ToLower
                    IDProvincia = Integer.Parse(_aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Intervento, _aut.CampoDB, _aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Intervento, "Zona.Provincia", _aut.Text)
                    Dim z As obj.Zona = ZonaController.GetProvincia(IDProvincia)
                    IDRegione = z.IdRegione
                    Dim _ddl As GeDropDownList = DirectCast(_aut.Parent.FindControl("ddl_Regioni"), GeDropDownList)
                    _ddl.SelectedValue = IDRegione
                    GestioneOgetti.ScriviProprieta(_Intervento, _ddl.CampoDB, _ddl.ValoreDB)

                    Dim _ddl2 As GeDropDownList = CType(CType(CType(sender, Control).Parent, RepeaterItem).FindControl("DDL_CLO"), GeDropDownList)
                    Dim _ddl1 As GeDropDownList = CType(CType(CType(sender, Control).Parent, RepeaterItem).FindControl("DDL_DotazioniDisponibili"), GeDropDownList)
                    If _ddl1.SelectedValue IsNot Nothing AndAlso IsNumeric(_ddl1.SelectedValue) Then _IDDotazioneLavoro = CInt(_ddl1.SelectedValue)
                    StrumentiControllo.RiempiListe(_ddl1.Items, DotazioneController.GetDotazioni(z.IdRegione, z.IdProvincia, Nothing, Me.TipoFornitore.ID).ToArray, "ID", "Dotazione", True, True)
                    StrumentiControllo.RiempiListe(_ddl2.Items, FornitoreController.GetFornitori(IDRegione, IDProvincia, Nothing, Nothing, Nothing, _IDDotazioneLavoro, Me.TipoFornitore.ID, Nothing, Nothing).ToArray, "ID", "Persona.Denominazione", True, True)
                    _Intervento.Zona.IdTratta = Nothing
                Case "AUT_CodiceRif".ToLower
                    Dim IDObj As Integer = Integer.Parse(_aut.ValoreDB)
                    Dim Rifiuti As List(Of obj.Rifiuto) = Nothing
                    If _aut.ContextKey = "True" Then
                        Rifiuti = _Intervento.RifiutiPericolosi
                    Else
                        Rifiuti = _Intervento.RifiutiNonPericolosi
                    End If
                    Dim _index As Integer = CType(StrumentiControllo.GetParent(sender, GetType(GridViewRow)), GridViewRow).RowIndex
                    GestioneOgetti.ScriviProprieta(Rifiuti(_index), _aut.CampoDB, _aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(Rifiuti(_index), "TipoRifiuto.Codice", _aut.Text)
                    Dim _Tipo As obj.TipoRifiuto = TipoRifiutoController.GetOggetto(IDObj)
                    Dim _lbl As GeLabel = CType(_aut.Parent.FindControl("lbl_TipoRifiuto"), GeLabel)
                    _lbl.Text = _Tipo.Descrizione
                    GestioneOgetti.ScriviProprieta(Rifiuti(_index), "TipoRifiuto.DescrizioneTipo", _lbl.Text)
            End Select

            ListInterventi(_RpItemIndex) = _Intervento
            Me.ListaInterventiPratica = ListInterventi
        Catch ex As Exception
        Finally
            'Dm.Dispose()
        End Try
    End Sub


    Public Enum Nomi
        CLO = 1
        FornitoreEsterno = 2
    End Enum

    Protected Sub SetPrincipale(ByVal sender As Object, ByVal e As EventArgs)
        Dim ListInterventi As List(Of InterventoPratica) = Me.ListaInterventiPratica
        Dim _RpItemIndex As Integer = CType(CType(sender, Control).Parent, RepeaterItem).ItemIndex
        ListInterventi.ForEach(AddressOf UnSetPrincipale)
        ListInterventi(_RpItemIndex).Principale = True
        Me.ListaInterventiPratica = ListInterventi
        rp_CLO.DataSource = ListInterventi
        rp_CLO.DataBind()


    End Sub
    Public Sub UnSetPrincipale(ByVal ip As InterventoPratica)
        ip.Principale = False
    End Sub

    Protected Sub VisualizzaRifiuti(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As Control = CType(sender, Control)
        Dim tb As HtmlTable = CType(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).FindControl("TabellaRifiuti")
        Dim img As GeLinkButton = CType(_control, GeLinkButton)
        Dim s As String = tb.Attributes.Item("style")
        If s.Contains("none") Then
            tb.Attributes.Item("style") = "display:block;"
            img.ImageUrl = "~/images/simboli/uparrow16x16.png"
        Else
            tb.Attributes.Item("style") = "display:none;"
            img.ImageUrl = "~/images/simboli/downarrow16x16.png"
        End If
    End Sub

    Protected Sub ScatenaErrore(ByVal e As EventArgs)
        RaiseEvent OnScatenaErrore(Me, e)
    End Sub

    Protected Sub GeneraInfrazione(ByVal sender As Object, ByVal e As EventArgs)

        Dim RigaRp As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
        Dim ls_infrazioni As GeCheckBoxList = RigaRp.FindControl("ls_infrazioni")
        Dim DDL_CLO As GeDropDownList = DirectCast(RigaRp.FindControl("DDL_CLO"), GeDropDownList)

        Dim _ListaInterventiPratica As List(Of InterventoPratica) = Me.ListaInterventiPratica
        Dim _Intervento As InterventoPratica = _ListaInterventiPratica(RigaRp.ItemIndex)

        Dim IDFornitore As Integer? = Nothing
        If String.IsNullOrEmpty(DDL_CLO.SelectedValue) Then
            DirectCast(StrumentiControllo.GetParent(Me, GetType(ControlloDocumentoBase)), ControlloDocumentoBase).ManagerErrori.Errori.Push(New Errore("Errore in inserimento dati", "Indicare il CLO per il quale si vuole avviare una pratice di infrazione", Errore.Severity.Info))
            Me.ScatenaErrore(Nothing)
            Return
        Else
            IDFornitore = DDL_CLO.SelectedValue
        End If

        Dim _DettaglioInfrazione As New DettaglioInfrazione
        Dim _DettagliInfrazione As New List(Of DettaglioInfrazione)
        _DettagliInfrazione = New List(Of DettaglioInfrazione)

        For Each l As ListItem In ls_infrazioni.Items
            If l.Enabled AndAlso l.Selected Then
                _DettaglioInfrazione = DettaglioInfrazioneController.GetDettaglioInfrazione(IDFornitore, l.Value)
                _DettaglioInfrazione.Pratica.ID = IDPratica
                _DettaglioInfrazione.TipoTariffario.Nome = l.Text
                _DettagliInfrazione.Add(_DettaglioInfrazione)
            End If
        Next

        If _DettagliInfrazione.Count = 0 Then
            DirectCast(StrumentiControllo.GetParent(Me, GetType(ControlloDocumentoBase)), ControlloDocumentoBase).ManagerErrori.Errori.Push(New Errore("Errore in inserimento dati", "Indicare almeno una causale di infrazione", Errore.Severity.Info))
            Me.ScatenaErrore(Nothing)
            Return
        End If

        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            _Intervento.IDDatiDocInfrazione = InfrazioneController.GeneraInfrazione(dm, SicurezzaUtente.IdentitaCorrente.ID, IDFornitore, _DettagliInfrazione).ID
            Me.ListaInterventiPratica = _ListaInterventiPratica
            dm.CommitTrans()
        Catch ex As Exception
            dm.RollbackTrans()
            Throw ex
        Finally
            dm.Dispose()
        End Try
        BindaInfrazioni(RigaRp, _Intervento)
    End Sub

    Private Sub BindaInfrazioni(ByVal e As RepeaterItem, ByVal _Intervento As InterventoPratica)

        Dim cmd_GeneraInfrazione As GeLinkButton = DirectCast(e.FindControl("cmd_GeneraInfrazione"), GeLinkButton)
        Dim lnk_Infrazione As GeHyperLink = DirectCast(e.FindControl("lnk_Infrazione"), GeHyperLink)
        Dim ls_infrazioni As GeCheckBoxList = DirectCast(e.FindControl("ls_infrazioni"), GeCheckBoxList)


        Dim ls As List(Of DettaglioInfrazione) = DettaglioInfrazioneController.GetDettagliInfrazione(_Intervento.IDDatiDocInfrazione, IDPratica).FindAll(Function(f) f.TipoTariffario.Visibile Or f.Infrazione.ID.HasValue)
        If SicurezzaUtente.IdentitaCorrente.CodRuolo <> "Amm" Then
            ls = ls.FindAll(Function(f) f.TipoTariffario.Codice = "MancPart" Or f.TipoTariffario.Codice = "FalsaCom" Or f.TipoTariffario.Codice = "Rit")
        End If
        StrumentiControllo.RiempiListe(ls_infrazioni.Items, ls.ToArray, "TipoTariffario.Codice", "TipoTariffario.Nome", False, True)

        For Each l As DettaglioInfrazione In ls.FindAll(Function(f) f.Infrazione.ID.HasValue)
            ls_infrazioni.Items.FindByValue(l.TipoTariffario.Codice).Selected = True
            ls_infrazioni.Items.FindByValue(l.TipoTariffario.Codice).Enabled = False
        Next

        If GestioneOgetti.NothingOrMinValue(_Intervento.IDDatiDocInfrazione) Then
            cmd_GeneraInfrazione.Visible = True
            lnk_Infrazione.Visible = False
        Else
            Dim dm As New DataManager
            Try
                Dim _infrazione As Oggetti.Documenti.Infrazione = Nothing
                Try
                    _infrazione = InfrazioneController.GetOggetto(dm, SicurezzaUtente.IdentitaCorrente.ID, _Intervento.IDDatiDocInfrazione)


                    If _infrazione.CodiceStatoDocumento = "3" Then
                        cmd_GeneraInfrazione.Visible = False
                        lnk_Infrazione.Visible = True
                        ls_infrazioni.Enabled = False
                        If SicurezzaUtente.IdentitaCorrente.CodRuolo <> "Amm" Then
                            lnk_Infrazione.Text = "Pratica di infrazione n." & _infrazione.Numero & "/" & _infrazione.Anno
                            lnk_Infrazione.SolaLettura = True
                        Else
                            lnk_Infrazione.Text = " Visualizza la pratica di infrazione n." & _infrazione.Numero & "/" & _infrazione.Anno
                            lnk_Infrazione.Enabled = True
                            lnk_Infrazione.NavigateUrl = "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & _Intervento.IDDatiDocInfrazione
                        End If
                    Else
                        lnk_Infrazione.Visible = False
                        cmd_GeneraInfrazione.Text = "Aggiorna pratica di infrazione n." & _infrazione.Numero & "/" & _infrazione.Anno
                    End If
                Catch ex As Exception
                    ls_infrazioni.Visible = False
                    lnk_Infrazione.Text = "Dato riservato"
                    lnk_Infrazione.SolaLettura = True
                    cmd_GeneraInfrazione.Visible = False
                End Try

            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try

        End If
    End Sub


End Class