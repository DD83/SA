Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAControl
Imports SAWeb.Componenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Documenti
Imports SAApplication
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Pratica
Imports System.Data.SqlClient

Partial Public Class GestioneVeicoli
    Inherits System.Web.UI.UserControl

    Public Event ModificaVeicolo(ByVal _Veicolo As Veicolo)
    Public Event EliminaVeicolo(ByVal _Veicolo As Veicolo)
    Public Event AggiungiVeicolo(ByVal _Veicolo As Veicolo)


    Public Property ListaVeicoli() As List(Of Veicolo)
        Get
            Dim _ListaVeicoli As List(Of Veicolo)
            If ViewState("IdListaVeicoli") Is Nothing Then
                _ListaVeicoli = New List(Of Veicolo)
            Else
                _ListaVeicoli = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("IdListaVeicoli"))
            End If
            Return _ListaVeicoli
        End Get
        Set(ByVal Value As List(Of Veicolo))
            ViewState("IdListaVeicoli") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(Value)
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

    Public Property IDLiquidatore() As Integer?
        Get
            Return ViewState("IDLiquidatore")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDLiquidatore") = Value
        End Set
    End Property
    Public Property IDCentroLiquidazione() As Integer?
        Get
            Return ViewState("IDCentroLiquidazione")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDCentroLiquidazione") = Value
        End Set
    End Property
    Public Property IdVeicoloSaMob() As Integer?
        Get
            Return ViewState("IdVeicoloSaMob")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IdVeicoloSaMob") = Value
        End Set
    End Property
    Public Property DataSinistro() As Date?
        Get
            Return ViewState("DataSinistro")
        End Get
        Set(ByVal Value As Date?)
            ViewState("DataSinistro") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager
            Try
                Dim listaVeicoliPratica As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, Me.IDPratica, Me.IdVeicoloSaMob)
                Me.ListaVeicoli = listaVeicoliPratica
                rp_Veicoli.DataSource = listaVeicoliPratica
                rp_Veicoli.DataBind()
            Catch ex As Exception
                Console.Write(ex.Message)
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub
    Protected Sub GeneraNotifica(ByVal sender As Object, ByVal e As EventArgs)

        Dim dm As New DataManager
        Try

            Dim i As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.CercaIter(Me.IDPratica, Nothing)
            If i Is Nothing Then
                DirectCast(Me.Page, PaginaBase).ManagerErrori.Errori.Push(New Errore("Errore invio notifica", "Si sta tentando di inviare una notifica ad una pratica non inserita nell'iter liquidativo.", Errore.Severity.Info))
            Else


                dm.BeginTrans()

                Dim _control As IGeControllo = CType(sender, IGeControllo)
                Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
                Dim RepItem As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
                Dim _RowIndex As Integer = RepItem.ItemIndex
                Dim _veicolo As Veicolo = DirectCast(_ListaVeicoli(_RowIndex), Veicolo)

                Dim _Proforma As Oggetti.Documenti.Proforma = i.Proforma
                Dim _Parametri As New Hashtable
                _Parametri.Add("[Targa]", _veicolo.Targa)

                AzioneIterLiquidativoController.InserisciSuIter(dm, _Proforma, _veicolo, "S008", "notifica", _Parametri, False, Nothing, Nothing)
                dm.CommitTrans()
            End If
        Catch ex As Exception
            dm.RollbackTrans()

        Finally
            dm.Dispose()
        End Try


    End Sub

    Protected Sub ModificaElementoVeicoli(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        Dim RepItem As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
        Dim _RowIndex As Integer = RepItem.ItemIndex
        Dim _veicolo As Veicolo = DirectCast(_ListaVeicoli(_RowIndex), Veicolo)
        GestioneOgetti.ScriviProprieta(_ListaVeicoli(_RowIndex), _control.CampoDB, _control.ValoreDB)

        Select Case DirectCast(_control, Control).ID.ToLower
            Case "GeaAjaxDDL_Marca".ToLower
                Dim _ddl As GeDropDownList = DirectCast(RepItem.FindControl("GeaAjaxDDL_Modello"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddl.Items, TipoGenericoController.GetModelliVeicoli(_ListaVeicoli(_RowIndex).Marca.ID).ToArray, "ID", "DescrizioneTipo", True, True)

                Dim GeaAjaxDDL_Marca As GeDropDownList = DirectCast(_control, GeDropDownList)
                Dim chk_ConvenzionatoFAI As GeCheckBox = DirectCast(RepItem.FindControl("chk_ConvenzionatoFAI"), GeCheckBox)
                Dim lbl_CheckFai As GeLabel = DirectCast(RepItem.FindControl("lbl_CheckFai"), GeLabel)
                If GeaAjaxDDL_Marca.Items.FindByValue(_ListaVeicoli(_RowIndex).Marca.ID).Text.ToLower = "autocarro" Then
                    chk_ConvenzionatoFAI.Visible = True
                    lbl_CheckFai.Visible = True
                    If _veicolo.DataCheckFAI.HasValue Then
                        lbl_CheckFai.Text = _veicolo.DataCheckFAI.Value
                        lbl_CheckFai.ForeColor = Drawing.Color.Green
                    Else
                        lbl_CheckFai.Text = "Non ancora verificato"
                        lbl_CheckFai.ForeColor = Drawing.Color.Red
                    End If
                Else
                    chk_ConvenzionatoFAI.Visible = False
                    lbl_CheckFai.Visible = False
                End If
            Case "GeTextBox_Targa".ToLower

                If Not String.IsNullOrEmpty(_veicolo.Targa) Then _veicolo = VeicoloController.GetVeicolo(_veicolo.Targa, Me.DataSinistro)
                Dim img_CheckCartaServizi As Image = DirectCast(RepItem.FindControl("img_CheckCartaServizi"), Image)
                Dim chk_EscludiDaIter As GeCheckBox = DirectCast(RepItem.FindControl("chk_EscludiDaIter"), GeCheckBox)

                If _veicolo.IdAgCliente.HasValue Then
                    _veicolo.EscludiDaIter = True
                    img_CheckCartaServizi.Visible = True
                    chk_EscludiDaIter.Checked = True
                    chk_EscludiDaIter.SolaLettura = True
                Else
                    img_CheckCartaServizi.Visible = False
                End If


                If _veicolo.ID.HasValue Then
                    Dim GeaAjaxDDL_Marca As GeDropDownList = DirectCast(RepItem.FindControl("GeaAjaxDDL_Marca"), GeDropDownList)
                    Dim GeaAjaxDDL_Modello As GeDropDownList = DirectCast(RepItem.FindControl("GeaAjaxDDL_Modello"), GeDropDownList)
                    Dim GeTextBox_Telaio As GeTextBox = DirectCast(RepItem.FindControl("GeTextBox_Telaio"), GeTextBox)

                    StrumentiControllo.RiempiListe(GeaAjaxDDL_Marca.Items, TipoGenericoController.GetMarcheVeicoli().ToArray, "ID", "DescrizioneTipo", True, True)
                    GeaAjaxDDL_Marca.SelectedValue = _veicolo.Marca.ID
                    GestioneOgetti.ScriviProprieta(_ListaVeicoli(_RowIndex).Marca, "ID", _veicolo.Marca.ID)

                    StrumentiControllo.RiempiListe(GeaAjaxDDL_Modello.Items, TipoGenericoController.GetModelliVeicoli(_veicolo.Marca.ID).ToArray, "ID", "DescrizioneTipo", True, True)
                    GeaAjaxDDL_Modello.SelectedValue = _veicolo.Modello.ID
                    GestioneOgetti.ScriviProprieta(_ListaVeicoli(_RowIndex).Modello, "ID", _veicolo.Modello.ID)

                    GeTextBox_Telaio.Text = _veicolo.Telaio
                    If Not GestioneOgetti.NothingOrMinValue(_veicolo.Telaio) Then GestioneOgetti.ScriviProprieta(_ListaVeicoli(_RowIndex), "Telaio", _veicolo.Telaio)


                End If
                'Case "ddl_CentroLiquidazione".ToLower
                '    Dim img_contatti_CentroLiquidazione As Image = DirectCast(RepItem.FindControl("img_contatti_CentroLiquidazione"), Image)
                '    Dim hm_contatti_CentroLiquidazione As AjaxControlToolkit.HoverMenuExtender = DirectCast(RepItem.FindControl("hm_contatti_CentroLiquidazione"), AjaxControlToolkit.HoverMenuExtender)
                '    img_contatti_CentroLiquidazione.Visible = Not GestioneOgetti.NothingOrMinValue(_veicolo.CentroLiquidazione.ID)
                '    hm_contatti_CentroLiquidazione.DynamicContextKey = _veicolo.CentroLiquidazione.ID
                'Case "ddl_Liquidatore".ToLower
                '    Dim img_contatti_Liquidatore As Image = DirectCast(RepItem.FindControl("img_contatti_Liquidatore"), Image)
                '    Dim hm_contatti_Liquidatore As AjaxControlToolkit.HoverMenuExtender = DirectCast(RepItem.FindControl("hm_contatti_Liquidatore"), AjaxControlToolkit.HoverMenuExtender)
                '    img_contatti_Liquidatore.Visible = Not GestioneOgetti.NothingOrMinValue(_veicolo.Liquidatore.ID)
                '    hm_contatti_Liquidatore.DynamicContextKey = _veicolo.Liquidatore.ID
                'Case "ddl_Perito".ToLower
                '    Dim img_contatti_Perito As Image = DirectCast(RepItem.FindControl("img_contatti_Perito"), Image)
                '    Dim hm_contatti_Perito As AjaxControlToolkit.HoverMenuExtender = DirectCast(RepItem.FindControl("hm_contatti_Perito"), AjaxControlToolkit.HoverMenuExtender)
                '    img_contatti_Perito.Visible = Not GestioneOgetti.NothingOrMinValue(_veicolo.Perito.ID)
                '    hm_contatti_Perito.DynamicContextKey = _veicolo.Perito.ID
            Case "GeaAjaxDDL_Assicurazione".ToLower
                Dim _ddl As GeDropDownList = DirectCast(RepItem.FindControl("GeaAjaxDDL_Assicurazione"), GeDropDownList)
                Dim _lbl As GeLabel = DirectCast(RepItem.FindControl("lbl_gruppoassicurativo"), GeLabel)
                If IsNumeric(_ddl.SelectedValue) Then
                    Dim ass As Assicurazione = AssicurazioneController.getOggetto(_ddl.SelectedValue)
                    _lbl.Text = ass.GruppoAssicurativo.Persona.Denominazione
                    GestioneOgetti.ScriviProprieta(_veicolo.Assicurazione, "ID", ass.ID)
                    GestioneOgetti.ScriviProprieta(_veicolo, "IDAssicurazione", ass.ID)
                Else
                    _lbl.Text = ""
                End If
            Case "chk_CONSAP".ToLower
                If DirectCast(_control, GeCheckBox).Checked Then
                    Dim _ddl As GeDropDownList = DirectCast(RepItem.FindControl("GeaAjaxDDL_Assicurazione"), GeDropDownList)
                    Dim _lbl As GeLabel = DirectCast(RepItem.FindControl("lbl_gruppoassicurativo"), GeLabel)
                    Dim ass As Assicurazione = AssicurazioneController.getAssicurazioneConsap(IDPratica)
                    If ass IsNot Nothing Then
                        _lbl.Text = ass.GruppoAssicurativo.Persona.Denominazione
                        _ddl.SelectedValue = ass.ID
                        GestioneOgetti.ScriviProprieta(_veicolo.Assicurazione, "ID", ass.ID)
                        GestioneOgetti.ScriviProprieta(_veicolo, "IDAssicurazione", ass.ID)
                    Else
                        _lbl.Text = ""
                        _ddl.SelectedIndex = -1

                    End If
                End If
        End Select

        Me.ListaVeicoli = _ListaVeicoli

        RaiseEvent ModificaVeicolo(_veicolo)

    End Sub

    Protected Sub ModificaElementoVeicoliSp(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        Dim RepItem As RepeaterItem = DirectCast(DirectCast(sender, Control).Parent.Parent.Parent, RepeaterItem)
        Dim _RowIndex As Integer = RepItem.ItemIndex
        GestioneOgetti.ScriviProprieta(_ListaVeicoli(_RowIndex), _control.CampoDB, _control.ValoreDB)
        Me.ListaVeicoli = _ListaVeicoli
        Dim _veicolo As Veicolo = _ListaVeicoli(_RowIndex) 'DirectCast(RepItem.DataItem, Veicolo)


        RaiseEvent ModificaVeicolo(_veicolo)

    End Sub

    Protected Sub EliminaElementi(ByVal sender As Object, ByVal e As EventArgs)

        Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        Dim RepItem As RepeaterItem = DirectCast(DirectCast(sender, Control).Parent, RepeaterItem)

        Dim _RowIndex As Integer = RepItem.ItemIndex

        Dim _veicolo As Veicolo = _ListaVeicoli(_RowIndex)

        Dim dm As New DataManager
        Dim _ImportiLiquidati As List(Of ImportoLiquidato) = Nothing

        Dim _Pratica As Oggetti.Documenti.Pratica = Nothing
        Try
            _Pratica = PraticaController.GetOggetto(dm, DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID, Me.IDPratica)
            _ImportiLiquidati = ImportoLiquidatoController.GetImportiLiquidatiProForma(_Pratica.IDProforma, Nothing)

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try

        If _ImportiLiquidati IsNot Nothing Then
            Dim _ImportoLiquidato As ImportoLiquidato = _ImportiLiquidati.Find(Function(f) f.Veicolo.ID = _veicolo.ID)

            If _ImportoLiquidato IsNot Nothing AndAlso Not _ImportoLiquidato.DataCancellazione.HasValue AndAlso _ImportoLiquidato.DataLiquidazione.HasValue Then

                DirectCast(Me.Page, PaginaBase).ManagerErrori.Errori.Push(New Errore("Errore dati Inseriti", "Si sta tentando di eliminare un veicolo per il quale è già stato registrata una liquidazione.", Errore.Severity.Info))
                RaiseEvent EliminaVeicolo(_veicolo)
                'Throw New GretaEasyEccezione("Si sta tentando di eliminare un veicolo per il quale è già stato registrata una liquidazione.", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                Exit Sub
            End If
        End If

        If _ListaVeicoli(_RowIndex).ID Is Nothing Then
            _ListaVeicoli.RemoveAt(_RowIndex)
        Else
            _ListaVeicoli(_RowIndex).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _ListaVeicoli(_RowIndex).IdUtenteCancellazione = DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID
        End If

        Me.ListaVeicoli = _ListaVeicoli
        rp_Veicoli.DataSource = _ListaVeicoli
        rp_Veicoli.DataBind()

        RaiseEvent EliminaVeicolo(_veicolo)
    End Sub
    Protected Sub AggiungiElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As GeLinkButton = DirectCast(sender, GeLinkButton)
        Try
            Select Case _control.ID.ToLower
                Case "GeLinkButton_AggiungiVeicolo".ToLower
                    Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
                    Dim _Veicolo As New Veicolo
                    _Veicolo.Marca = New TipoGenerico(TipoGenerico.TipiGenerici.MarcaVeicolo)
                    _Veicolo.Marca.DescrizioneTipo = "Scegliere Marca"
                    _Veicolo.Modello = New TipoGenerico(TipoGenerico.TipiGenerici.ModelloVeicolo)


                    _ListaVeicoli.Add(_Veicolo)
                    Me.ListaVeicoli = _ListaVeicoli
                    rp_Veicoli.DataSource = _ListaVeicoli
                    rp_Veicoli.DataBind()

                    RaiseEvent AggiungiVeicolo(_Veicolo)
            End Select
        Catch ex As Exception
        End Try
    End Sub

    Private Sub rp_Veicoli_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Veicoli.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item

                'ae
                Dim _cmd_aePEC As GeLinkButton = DirectCast(e.Item.FindControl("cmd_aePEC"), GeLinkButton)

                If SAApplication.Oggetti.Supporto.SicurezzaUtente.IdentitaCorrente.CodRuolo = "Op" Then
                    Dim tr1 As HtmlTableRow = DirectCast(e.Item.FindControl("tr1"), HtmlTableRow)
                    Dim tr2 As HtmlTableRow = DirectCast(e.Item.FindControl("tr2"), HtmlTableRow)
                    Dim tr3 As HtmlTableRow = DirectCast(e.Item.FindControl("tr3"), HtmlTableRow)
                    Dim tr4 As HtmlTableRow = DirectCast(e.Item.FindControl("tr4"), HtmlTableRow)
                    tr1.Visible = False
                    tr2.Visible = False
                    tr3.Visible = False
                    tr4.Visible = False
                    _cmd_aePEC.Visible = False    'ae
                End If

                Dim _Veicolo As Veicolo = DirectCast(e.Item.DataItem, Veicolo)
                If _Veicolo.DataCancellazione.HasValue Then
                    e.Item.Visible = False
                Else
                    Dim _ddlMarca As GeDropDownList = DirectCast(e.Item.FindControl("GeaAjaxDDL_Marca"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddlMarca.Items, TipoGenericoController.GetMarcheVeicoli().ToArray, "ID", "DescrizioneTipo", True, True)
                    Dim rdl_TipoMezzo As GeRadioButtonList = DirectCast(e.Item.FindControl("rdl_TipoMezzo"), GeRadioButtonList)
                    Dim chk_ConvenzionatoFAI As GeCheckBox = DirectCast(e.Item.FindControl("chk_ConvenzionatoFAI"), GeCheckBox)


                    Dim lbl_CheckFai As GeLabel = DirectCast(e.Item.FindControl("lbl_CheckFai"), GeLabel)
                    chk_ConvenzionatoFAI.Visible = False
                    lbl_CheckFai.Visible = False

                    If _Veicolo.Marca.ID.HasValue Then
                        _ddlMarca.SelectedValue = _Veicolo.Marca.ID
                        If _ddlMarca.SelectedItem.Text.ToLower = "autocarro".ToLower Then
                            chk_ConvenzionatoFAI.Visible = True
                            lbl_CheckFai.Visible = True
                            If _Veicolo.ConvenzionatoFAI.HasValue Then chk_ConvenzionatoFAI.Checked = _Veicolo.ConvenzionatoFAI
                            If _Veicolo.DataCheckFAI.HasValue Then
                                lbl_CheckFai.Text = _Veicolo.DataCheckFAI.Value
                                lbl_CheckFai.ForeColor = Drawing.Color.Green
                            Else
                                lbl_CheckFai.Text = "Non ancora verificato"
                                lbl_CheckFai.ForeColor = Drawing.Color.Red
                            End If
                        End If
                        Dim _ddlModello As GeDropDownList = DirectCast(e.Item.FindControl("GeaAjaxDDL_Modello"), GeDropDownList)
                        StrumentiControllo.RiempiListe(_ddlModello.Items, TipoGenericoController.GetModelliVeicoli(_Veicolo.Marca.ID).ToArray, "ID", "DescrizioneTipo", True, True)
                        If _Veicolo.Modello.ID.HasValue Then _ddlModello.SelectedValue = _Veicolo.Modello.ID.ToString
                    End If
                    StrumentiControllo.RiempiListe(rdl_TipoMezzo.Items, TipoGenericoController.GetTipiVeicoli().ToArray, "ID", "DescrizioneTipo", False)
                    rdl_TipoMezzo.ValoreDB = _Veicolo.TipoVeicolo.ID
                    Dim _ddlAssicurazioni As GeDropDownList = DirectCast(e.Item.FindControl("GeaAjaxDDL_Assicurazione"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddlAssicurazioni.Items, AssicurazioneController.GetAssicurazioni("Ass").ToArray, "ID", "Persona.Denominazione", True, True)
                    If _Veicolo.IDAssicurazione.HasValue Then _ddlAssicurazioni.SelectedValue = _Veicolo.IDAssicurazione
                    Dim chk_ResponsabileCivile As GeCheckBox = DirectCast(e.Item.FindControl("chk_ResponsabileCivile"), GeCheckBox)
                    If _Veicolo.ResponsabileCivile.HasValue Then chk_ResponsabileCivile.Checked = _Veicolo.ResponsabileCivile

                    Dim chk_InParcheggio As GeCheckBox = DirectCast(e.Item.FindControl("chk_InParcheggio"), GeCheckBox)
                    If _Veicolo.InParcheggio.HasValue Then chk_InParcheggio.Checked = _Veicolo.InParcheggio
                    Dim chk_Infragruppo As GeCheckBox = DirectCast(e.Item.FindControl("chk_Infragruppo"), GeCheckBox)
                    If _Veicolo.Infragruppo.HasValue Then chk_Infragruppo.Checked = _Veicolo.Infragruppo

                    Dim chk_SIC As GeCheckBox = DirectCast(e.Item.FindControl("chk_SIC"), GeCheckBox)
                    If _Veicolo.SIC.HasValue Then chk_SIC.Checked = _Veicolo.SIC

                    Dim chk_CONSAP As GeCheckBox = DirectCast(e.Item.FindControl("chk_CONSAP"), GeCheckBox)
                    If _Veicolo.CONSAP.HasValue Then chk_CONSAP.Checked = _Veicolo.CONSAP


                    Dim chk_ResponsabilePresunto As GeCheckBox = DirectCast(e.Item.FindControl("chk_ResponsabilePresunto"), GeCheckBox)
                    If _Veicolo.ResponsabilePresunto.HasValue Then chk_ResponsabilePresunto.Checked = _Veicolo.ResponsabilePresunto

                    Dim txt_PercentualeRC As GeTextBox = DirectCast(e.Item.FindControl("txt_PercentualeRC"), GeTextBox)
                    Dim txt_NoteEsclusioneDaIter As GeTextBox = DirectCast(e.Item.FindControl("txt_NoteEsclusioneDaIter"), GeTextBox)

                    If _Veicolo.PercentualeRC.HasValue Then txt_PercentualeRC.Text = _Veicolo.PercentualeRC

                    Dim img_contatti_CentroLiquidazione As Image = DirectCast(e.Item.FindControl("img_contatti_CentroLiquidazione"), Image)
                    img_contatti_CentroLiquidazione.Visible = Not GestioneOgetti.NothingOrMinValue(_Veicolo.CentroLiquidazione.ID)

                    Dim img_contatti_Liquidatore As Image = DirectCast(e.Item.FindControl("img_contatti_Liquidatore"), Image)
                    img_contatti_Liquidatore.Visible = Not GestioneOgetti.NothingOrMinValue(_Veicolo.Liquidatore.ID)

                    Dim chk_EscludiDaIter As GeCheckBox = DirectCast(e.Item.FindControl("chk_EscludiDaIter"), GeCheckBox)
                    If _Veicolo.EscludiDaIter.HasValue Then chk_EscludiDaIter.Checked = _Veicolo.EscludiDaIter

                    Dim fun As New Funzione
                    Try
                        fun = FunzioneController.getOggetto("EscludiIter", DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID, DirectCast(Me.Page, PaginaBase).IdentitaCorrente.IdCommittente)
                    Catch ex As Exception
                    End Try

                    chk_EscludiDaIter.SolaLettura = fun.Sicurezza Is Nothing OrElse Not fun.Sicurezza.Visualizza
                    txt_NoteEsclusioneDaIter.SolaLettura = chk_EscludiDaIter.SolaLettura

                    Dim chk_ForseCAI As GeCheckBox = DirectCast(e.Item.FindControl("chk_ForseCAI"), GeCheckBox)
                    If _Veicolo.ForseCAI.HasValue Then chk_ForseCAI.Checked = _Veicolo.ForseCAI

                    Dim cmd_GeneraNotifica As GeLinkButton = DirectCast(e.Item.FindControl("cmd_GeneraNotifica"), GeLinkButton)
                    Dim Check As Boolean = False
                    If _Veicolo.Assicurazione IsNot Nothing AndAlso _Veicolo.Assicurazione.GestioneSoft.HasValue AndAlso _Veicolo.Assicurazione.GestioneSoft Then Check = True
                    If _Veicolo.Assicurazione IsNot Nothing AndAlso _Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing AndAlso _Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft.HasValue AndAlso _Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft Then Check = True
                    If Not PraticaController.InseritaInIterLiquidativo(Me.IDPratica) Then Check = False
                    If _Veicolo.EscludiDaIter.HasValue AndAlso _Veicolo.EscludiDaIter Then Check = False


                    cmd_GeneraNotifica.Visible = Check

                    Dim img_CheckCartaServizi As Image = DirectCast(e.Item.FindControl("img_CheckCartaServizi"), Image)
                    img_CheckCartaServizi.Visible = _Veicolo.IdAgCliente.HasValue
                    If Not chk_EscludiDaIter.SolaLettura Then chk_EscludiDaIter.SolaLettura = _Veicolo.IdAgCliente.HasValue

                End If
        End Select

    End Sub
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        'Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)

            Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
            Dim _RpItemIndex As Integer = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
            Dim _Veicolo As Veicolo = _ListaVeicoli(_RpItemIndex)
            Select Case _aut.ID.ToLower

                Case "AUT_Liquidatori".ToLower
                    IDLiquidatore = Integer.Parse(_aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Veicolo, _aut.CampoDB, _aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Veicolo, "Liquidatore.denominazione", _aut.Text)
                    Dim z As Liquidatore = LiquidatoreController.getOggetto(IDLiquidatore)

                    Dim RepItem As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
                    Dim img_contatti_Liquidatore As Image = DirectCast(RepItem.FindControl("img_contatti_Liquidatore"), Image)
                    Dim hm_contatti_Liquidatore As AjaxControlToolkit.HoverMenuExtender = DirectCast(RepItem.FindControl("hm_contatti_Liquidatore"), AjaxControlToolkit.HoverMenuExtender)
                    img_contatti_Liquidatore.Visible = Not GestioneOgetti.NothingOrMinValue(_Veicolo.Liquidatore.ID)
                    hm_contatti_Liquidatore.DynamicContextKey = _Veicolo.Liquidatore.ID

                Case "AUT_CentriLiquidazione".ToLower
                    IDCentroLiquidazione = Integer.Parse(_aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Veicolo, _aut.CampoDB, _aut.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Veicolo, "CentroLiquidazione.denominazione", _aut.Text)
                    Dim z As Fornitore = FornitoreController.getOggetto(IDCentroLiquidazione)

                    Dim RepItem As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
                    Dim img_contatti_CentroLiquidazione As Image = DirectCast(RepItem.FindControl("img_contatti_CentroLiquidazione"), Image)
                    Dim hm_contatti_CentroLiquidazione As AjaxControlToolkit.HoverMenuExtender = DirectCast(RepItem.FindControl("hm_contatti_CentroLiquidazione"), AjaxControlToolkit.HoverMenuExtender)
                    img_contatti_CentroLiquidazione.Visible = Not GestioneOgetti.NothingOrMinValue(_Veicolo.CentroLiquidazione.ID)
                    hm_contatti_CentroLiquidazione.DynamicContextKey = _Veicolo.CentroLiquidazione.ID

            End Select

            _ListaVeicoli(_RpItemIndex) = _Veicolo
            Me.ListaVeicoli = _ListaVeicoli
        Catch ex As Exception
        Finally
            'Dm.Dispose()
        End Try
    End Sub

    Protected Sub CancellaItemCompleter(ByVal sender As Object, ByVal e As Object)
        'Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)

            Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
            Dim _RpItemIndex As Integer = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
            Dim _Veicolo As Veicolo = _ListaVeicoli(_RpItemIndex)
            Select Case _aut.ID.ToLower

                Case "AUT_Liquidatori".ToLower

                    GestioneOgetti.ScriviProprieta(_Veicolo, _aut.CampoDB, Integer.MinValue)
                    GestioneOgetti.ScriviProprieta(_Veicolo, "Liquidatore.denominazione", "")

                Case "AUT_CentriLiquidazione".ToLower
                    GestioneOgetti.ScriviProprieta(_Veicolo, _aut.CampoDB, Integer.MinValue)
                    GestioneOgetti.ScriviProprieta(_Veicolo, "CentroLiquidazione.denominazione", "")

            End Select

            Dim RepItem As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
            Dim img_contatti_Liquidatore As Image = DirectCast(RepItem.FindControl("img_contatti_Liquidatore"), Image)
            Dim hm_contatti_Liquidatore As AjaxControlToolkit.HoverMenuExtender = DirectCast(RepItem.FindControl("hm_contatti_Liquidatore"), AjaxControlToolkit.HoverMenuExtender)
            img_contatti_Liquidatore.Visible = False

            _ListaVeicoli(_RpItemIndex) = _Veicolo
            Me.ListaVeicoli = _ListaVeicoli
        Catch ex As Exception
        Finally
            'Dm.Dispose()
        End Try
    End Sub

    Protected Sub aeInviaPEC(sender As Object, e As EventArgs)
        'ae:24/7/13 pulsante fatto per re-inviare la Proforma via PEC per singolo veicolo

        Dim _ListaVeicoli As List(Of Veicolo) = Me.ListaVeicoli
        Dim RepItem As RepeaterItem = DirectCast(DirectCast(sender, Control).Parent, RepeaterItem)
        Dim _RowIndex As Integer = RepItem.ItemIndex
        Dim _veicolo As Veicolo = _ListaVeicoli(_RowIndex)

        If Not _veicolo.ID.HasValue Then Return

        Dim _aeLabelPec As GeLabel = RepItem.FindControl("lb_aePEC")

        _aeLabelPec.Visible = False

        Dim tmpSP As String = "pInsertVeicoloInPecDaInviare"

        Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            Using cmd As New SqlCommand With {
                                            .Connection = conn,
                                            .CommandText = tmpSP,
                                            .CommandType = CommandType.StoredProcedure
                                            }
                cmd.Parameters.Add("@IdUtente", SqlDbType.BigInt).Value = SicurezzaUtente.IdentitaCorrente.ID
                cmd.Parameters.Add("@idDatiDocPratica", SqlDbType.VarChar).Value = Me.IDPratica
                cmd.Parameters.Add("@idVeicolo", SqlDbType.Int).Value = _veicolo.ID.Value


                _aeLabelPec.Visible = True
                Try
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    _aeLabelPec.Text = "Re-Invio Accodato"

                Catch ex As Exception
                    _aeLabelPec.Text = "ERRORE"
                    Throw
                End Try

            End Using
        End Using
    End Sub


End Class