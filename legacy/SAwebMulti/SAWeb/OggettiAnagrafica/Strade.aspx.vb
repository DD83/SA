Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAWeb.Componenti
Imports SAApplication.Eccezioni
Partial Public Class Strade
    Inherits PaginaBase


    Public Property Strada() As Zona
        Get
            Return ViewState("Strada")
        End Get
        Set(ByVal Value As Zona)
            ViewState("Strada") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Request.Params("ID") IsNot Nothing AndAlso IsNumeric(Request.Params("ID")) Then
                Strada = ZonaController.GetStrada(CInt(Request.Params("ID")))
            End If
            If Request.Params("CodFun") IsNot Nothing AndAlso Request.Params("CodFun") = "ModAutStra" Then
                GeSezioneAuto.Visible = True
                GeSezioneTratte.Visible = True
                GeSezioneStra.Visible = False
                GePannello1.Titolo = "Autostrada"
            Else
                GePannello1.Titolo = "Strada"
                GeSezioneAuto.Visible = False
                GeSezioneTratte.Visible = False
                GeSezioneStra.Visible = True
            End If
            Dim dm As New DataManager
            Try


                If Strada IsNot Nothing Then
                    If Strada.TipoStrada <> "A" Then
                        Dim ListaTratte As List(Of Zona) = ZonaController.GetTratte(Nothing, Nothing, Nothing, Strada.IDStrada, Nothing, Nothing, Nothing, Nothing)
                        If ListaTratte IsNot Nothing AndAlso ListaTratte.Count > 0 Then
                            Strada.IdTratta = ListaTratte(0).IdTratta
                            Strada.Tratta = ListaTratte(0).Tratta
                            Strada.Direzione = ListaTratte(0).Direzione
                            Strada.DalKm = ListaTratte(0).DalKm
                            Strada.AlKm = ListaTratte(0).AlKm
                            Strada.IdComune = ListaTratte(0).IdComune
                            Strada.IdCircoscrizione = ListaTratte(0).IdCircoscrizione
                            Dim TipiFornitori As New List(Of TipoGenerico)
                            TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Enti", TipoGenerico.TipiGenerici.Fornitore))
                            Dim gestori As List(Of Fornitore) = FornitoreController.GetFornitori(Nothing, Nothing, Nothing, Strada.IDStrada, Strada.IdTratta, "", TipiFornitori, False)
                            If gestori IsNot Nothing AndAlso gestori.Count > 0 Then
                                If Strada.Fornitori Is Nothing Then Strada.Fornitori = New List(Of Fornitore)
                                Strada.Fornitori.Add(gestori(0))
                                AUT_Gestore.Text = gestori(0).Persona.Denominazione
                                AUT_Gestore.ValoreDB = gestori(0).ID
                            End If
                        End If
                        If Strada.IdRegione.HasValue Then
                            AUT_Gestore.ValoreDB = Strada.IdRegione
                            AUT_Regione.Text = Strada.Regione
                        End If
                        If Strada.IdProvincia.HasValue Then
                            AUT_Provincia.ValoreDB = Strada.IdProvincia
                            AUT_Provincia.Text = Strada.Provincia
                        End If

                        If Strada.IdComune.HasValue Then
                            AUT_Comune.ValoreDB = Strada.IdComune
                            AUT_Comune.Text = Strada.Comune
                            Dim Circos As List(Of Zona) = ZonaController.GetCircoscizioni(Strada.IdComune, False)
                            If Circos IsNot Nothing AndAlso Circos.Count > 0 Then
                                If DDL_Circoscrizione.Attributes("disabled") IsNot Nothing Then
                                    DDL_Circoscrizione.Attributes.Remove("disabled")
                                End If
                                StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, Circos.ToArray, "IDCircoscrizione", "Circoscrizione", True, True)
                                If Strada.IdCircoscrizione.HasValue Then DDL_Circoscrizione.SelectedValue = Strada.IdCircoscrizione.ToString
                            End If
                        End If
                        If Not String.IsNullOrEmpty(Strada.Strada) Then TXT_Denominazione.Text = Strada.Strada
                        StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade().ToArray, "IDTipoStrada", "TipoStrada", False, True)
                        If Strada.IDTipoStrada.HasValue Then DDL_TipoStrada.SelectedValue = Strada.IDTipoStrada
                    Else
                        TXT_AutoStrada.Text = Strada.Strada
                        TXT_NumeroAutoStra.Text = Strada.NumeroStrada
                        Dim ListaTratte As List(Of Zona) = ZonaController.GetTratte(Nothing, Nothing, Nothing, Strada.IDStrada, Nothing, Nothing, Nothing, Nothing)
                        If ListaTratte IsNot Nothing Then
                            ListaTratte.ForEach(AddressOf LeggiTratteFornitori)
                            ViewState("IdListaTratte") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(ListaTratte)
                            ListViewTratte.DataSource = ListaTratte
                            ListViewTratte.DataBind()
                        End If
                    End If

                Else
                    Strada = New Zona
                    If Request.Params("CodFun") IsNot Nothing AndAlso Request.Params("CodFun") = "ModAutStra" Then
                        Strada = ZonaController.GetTipoStrada("A")
                    Else
                        StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade().ToArray, "IDTipoStrada", "TipoStrada", False, True)
                    End If
                End If

            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            If Me.Sicurezza.Modifica Then BTN_Salva.Visible = True
        End If
    End Sub

    Public Sub LeggiTratteFornitori(ByVal Tratta As Zona)
        Tratta.Fornitori = FornitoreController.GetFornitori(Tratta.IdTratta.Value)
    End Sub


    Protected Sub AggiungiElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As GeLinkButton = CType(sender, GeLinkButton)
        Try
            ListViewTratte.EditIndex = -1
            ListViewTratte.InsertItemPosition = InsertItemPosition.LastItem
            'If ListViewTratte.InsertItem Is Nothing Then
            '    ListViewTratte.
            'End If
            'Dim TrattaContr As GeTratta = DirectCast(ListViewTratte.InsertItem.FindControl("GeTratta2"), GeTratta)
            'Dim Tratta As New Zona
            'Tratta.IDStrada = Strada.IDStrada
            'Tratta.Strada = Strada.Strada
            'TrattaContr.ValoreDB = Tratta
            Dim Tratte As List(Of Zona)
            Tratte = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
            ListViewTratte.DataSource = Tratte
            ListViewTratte.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub ListViewTratte_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles ListViewTratte.ItemCanceling
        ListViewTratte.EditIndex = -1
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        Dim Tratte As List(Of Zona)
        Tratte = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
        ListViewTratte.DataSource = Tratte
        ListViewTratte.DataBind()
    End Sub

    Private Sub ListViewTratte_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles ListViewTratte.ItemCreated
        If e.Item.ItemType = ListViewItemType.InsertItem Then
            Dim TrattaContr As GeTratta = DirectCast(e.Item.FindControl("GeTratta2"), GeTratta)
            Dim Tratta As New Zona
            Tratta.IDStrada = Strada.IDStrada
            Tratta.Strada = Strada.Strada
            TrattaContr.ValoreDB = Tratta
        End If
    End Sub

    Private Sub ListViewTratte_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles ListViewTratte.ItemDataBound
        Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        Dim _Tratta As Zona = DirectCast(_dataItem.DataItem, Zona)
        If _dataItem.DisplayIndex = ListViewTratte.EditIndex Then
            Dim Tratta As GeTratta = DirectCast(_dataItem.FindControl("GeTratta1"), GeTratta)
            If Tratta IsNot Nothing Then
                Tratta.ValoreDB = _Tratta
                Tratta.LeggiTratta()
            End If


        End If
    End Sub

    Private Sub ListViewTratte_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles ListViewTratte.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim Tratte As List(Of Zona)
        Tratte = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
        Tratte.RemoveAt(index)
        ViewState("IdListaTratte") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(Tratte)
        ListViewTratte.DataSource = Tratte
        ListViewTratte.DataBind()
    End Sub



    Private Sub ListViewTratte_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles ListViewTratte.ItemEditing
        ListViewTratte.EditIndex = e.NewEditIndex
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        Dim Tratta As GeTratta = DirectCast(ListViewTratte.EditItem.FindControl("GeTratta1"), GeTratta)
        Dim lbl_Tratta As GeLabel = DirectCast(ListViewTratte.EditItem.FindControl("lbl_Tratta"), GeLabel)
        Dim Tratte As List(Of Zona)
        Tratte = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
        ListViewTratte.DataSource = Tratte
        ListViewTratte.DataBind()
    End Sub




    Private Sub ListViewTratte_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles ListViewTratte.ItemInserting
        Dim TrattaContr As GeTratta = DirectCast(e.Item.FindControl("GeTratta2"), GeTratta)
        Dim Tratte As List(Of Zona)
        Tratte = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
        If Tratte Is Nothing Then
            Tratte = New List(Of Zona)
            ViewState("IdListaTratte") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(Tratte)
        End If
        Tratte.Add(TrattaContr.ValoreDB)
        ViewState("IdListaTratte") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(Tratte)
        ListViewTratte.DataSource = Tratte
        ListViewTratte.EditIndex = -1
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        ListViewTratte.DataBind()
    End Sub

    Private Sub ListViewTratte_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles ListViewTratte.ItemUpdating
        Dim index As Integer = e.ItemIndex
        Dim TrattaContr As GeTratta = DirectCast(ListViewTratte.Items(index).FindControl("GeTratta1"), GeTratta)
        Dim Tratte As List(Of Zona)
        Tratte = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
        Tratte(index) = TrattaContr.ValoreDB
        ViewState("IdListaTratte") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(Tratte)
        ListViewTratte.DataSource = Tratte
        ListViewTratte.EditIndex = -1
        ListViewTratte.InsertItemPosition = InsertItemPosition.None
        ListViewTratte.DataBind()

    End Sub
    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Tratta As Zona = Strada
        GestioneOgetti.ScriviProprieta(_Tratta, _control.CampoDB, _control.ValoreDB)
        Strada = _Tratta
    End Sub
    'Protected Sub RicercaCompleter(ByVal sender As Object, ByVal e As EventArgs)
    '    If IsPostBack Then

    '        Dim _aut As GeAutoCompleter = CType(sender, GeAutoCompleter)
    '        If _aut.Text.Trim().Length > 0 Then
    '            Dim TipiFornitori As New List(Of TipoGenerico)
    '            Dim dm As New DataManager
    '            Try


    '                Select Case _aut.ID.ToLower
    '                    Case "AUT_Regione".ToLower
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 ZonaController.GetRegioni(_aut.Text).ToArray, "IDRegione", "Regione")
    '                    Case "AUT_Provincia".ToLower
    '                        Dim IDRegione As Integer? = Nothing
    '                        If IsNumeric(HD_Regione.Value) Then IDRegione = CInt(HD_Regione.Value)
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 ZonaController.GetProvince(IDRegione, _aut.Text, 20).ToArray, "IDProvincia", "Provincia")
    '                    Case "AUT_Comune".ToLower
    '                        Dim IDProvincia As Integer? = Nothing
    '                        If IsNumeric(HD_Provincia.Value) Then IDProvincia = CInt(HD_Provincia.Value)
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 ZonaController.GetComuni(IDProvincia, _aut.Text, 20).ToArray, "IDComune", "Comune")

    '                    Case "AUT_Gestore".ToLower
    '                        TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Enti", TipoGenerico.TipiGenerici.Fornitore))
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 FornitoreController.GetFornitori(_aut.Text, TipiFornitori).ToArray, "ID", "Persona.Denominazione")

    '                End Select

    '            Catch ex As Exception
    '            Finally
    '                dm.Dispose()
    '            End Try
    '        Else
    '            Dim _Strada As Zona = Strada
    '            Select Case _aut.ID.ToLower
    '                Case "AUT_Regione".ToLower
    '                    HD_Regione.Value = ""
    '                    AUT_Provincia.Text = ""
    '                    AUT_Comune.Text = ""
    '                    HD_Provincia.Value = ""
    '                    HD_Comune.Value = ""
    '                    GestioneOgetti.ScriviProprieta(_Strada, "IDRegione", HD_Regione.Value)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "Regione", AUT_Regione.Text)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "IdProvincia", HD_Provincia.Value)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "Provincia", AUT_Provincia.Text)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "IdComune", HD_Comune.Value)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "Comune", AUT_Comune.Text)
    '                Case "AUT_Provincia".ToLower
    '                    HD_Provincia.Value = ""
    '                    AUT_Comune.Text = ""
    '                    HD_Comune.Value = ""
    '                    GestioneOgetti.ScriviProprieta(_Strada, "IdProvincia", HD_Provincia.Value)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "Provincia", AUT_Provincia.Text)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "IdComune", HD_Comune.Value)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "Comune", AUT_Comune.Text)
    '                Case "AUT_Comune".ToLower
    '                    HD_Comune.Value = ""
    '                    GestioneOgetti.ScriviProprieta(_Strada, "IdComune", HD_Comune.Value)
    '                    GestioneOgetti.ScriviProprieta(_Strada, "Comune", AUT_Comune.Text)
    '                Case "AUT_Gestore".ToLower
    '                    If _Strada.Fornitori IsNot Nothing AndAlso _Strada.Fornitori.Count > 0 Then
    '                        _Strada.Fornitori.RemoveAt(0)
    '                    End If
    '            End Select
    '            Strada = _Strada
    '        End If
    '    End If
    'End Sub
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = CType(sender, GeAutoCompleter)
            Dim _ID As Integer? = Nothing
            Dim _Strada As Zona = Strada
            Select Case _aut.ID.ToLower
                Case "AUT_Regione".ToLower
                    AUT_Provincia.Text = ""
                    AUT_Provincia.ValoreDB = ""
                    AUT_Comune.Text = ""
                    AUT_Comune.ValoreDB = ""
                    GestioneOgetti.ScriviProprieta(_Strada, "IDRegione", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Strada, "Regione", AUT_Provincia.Text)
                    GestioneOgetti.ScriviProprieta(_Strada, "IdProvincia", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Strada, "Provincia", AUT_Provincia.Text)
                    GestioneOgetti.ScriviProprieta(_Strada, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Strada, "Comune", AUT_Comune.Text)
                    AUT_Provincia.ContextKey = AUT_Regione.ValoreDB
                Case "AUT_Provincia".ToLower
                    AUT_Comune.Text = ""
                    AUT_Comune.ValoreDB = ""
                    GestioneOgetti.ScriviProprieta(_Strada, "IdProvincia", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Strada, "Provincia", AUT_Provincia.Text)
                    GestioneOgetti.ScriviProprieta(_Strada, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Strada, "Comune", AUT_Comune.Text)
                    AUT_Comune.ContextKey = AUT_Provincia.ValoreDB
                Case "AUT_Comune".ToLower
                    GestioneOgetti.ScriviProprieta(_Strada, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Strada, "Comune", AUT_Comune.Text)
                    Dim Circos As List(Of Zona) = ZonaController.GetCircoscizioni(_Strada.IdComune, False)
                    If Circos IsNot Nothing AndAlso Circos.Count > 0 Then
                        DDL_Circoscrizione.SolaLettura = False
                    StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, Circos.ToArray, "IDCircoscrizione", "Circoscrizione", True, True)
                    If Not GestioneOgetti.NothingOrMinValue(Strada.IdCircoscrizione) Then DDL_Circoscrizione.SelectedValue = Strada.IdCircoscrizione.ToString
                    Else
                    DDL_Circoscrizione.SelectedIndex = -1
                    DDL_Circoscrizione.Items.Clear()
                        DDL_Circoscrizione.SolaLettura = True
                    End If
                    GestioneOgetti.ScriviProprieta(_Strada, "IDCircoscrizione", DDL_Circoscrizione.SelectedValue)
                Case "AUT_Gestore".ToLower
                    Dim NuovoFornitore As Fornitore = FornitoreController.getOggetto(CInt(AUT_Gestore.ValoreDB))
                    If _Strada.Fornitori IsNot Nothing AndAlso _Strada.Fornitori.Count > 0 Then
                        _Strada.Fornitori(0) = NuovoFornitore
                    Else
                        _Strada.Fornitori = New List(Of Fornitore)
                        _Strada.Fornitori.Add(NuovoFornitore)
                    End If
                    ' ModificaFornitori("Enti", _Tratta, CInt(values(0)))
            End Select
            Strada = _Strada
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub
    Protected Sub SalvaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Salva(False)
    End Sub

    Protected Friend Sub MostraErrore()
        Me.PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
        Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
        Me.PopUp.Mostra()
    End Sub


    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)

        MyBase.Salva(_SalvaInBozza)
        If GestioneOgetti.NothingOrMinValue(Strada.IDTipoStrada) Then
            Me.ManagerErrori.Errori.Push(New Errore("Valorizzare il tipo strada", Strada.ID, "Valorizzare il tipo strada", Nothing, Me.IdentitaCorrente, Errore.Severity.Info))
            MostraErrore()
            Return
        End If
        If String.IsNullOrEmpty(Strada.Strada) Then
            Me.ManagerErrori.Errori.Push(New Errore("Valorizzare il nome strada", Strada.ID, "Valorizzare il nome strada", Nothing, Me.IdentitaCorrente, Errore.Severity.Info))
            MostraErrore()
            Return
        End If



        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Strada.IdUtente = Me.IdentitaCorrente.ID
            If Strada.IDTipoStrada = ZonaController.GetTipoStrada("A").IDTipoStrada Then
                Strada.ZoneFiglie = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("IdListaTratte")))
                If Strada.ZoneFiglie Is Nothing OrElse Strada.ZoneFiglie.Count = 0 Then
                    Me.ManagerErrori.Errori.Push(New Errore("Associare almeno una tratta all'autostrada", Strada.ID, "Associare almeno una tratta all'autostrada", Nothing, Me.IdentitaCorrente, Errore.Severity.Info))
                    MostraErrore()
                    Return
                End If
            Else
                Strada.Tratta = Strada.Strada
            End If
            Strada = ZonaController.Aggiorna(DM, Strada)
            DM.CommitTrans()

            Dim CodFun As String = IIf(Request.Params("CodFun") = "ModStrada", "Strada", "AutoStrada")
            Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=" & CodFun
            Me.PopUp.Messaggio = CodFun & "&nbsp;<b>" + Strada.Strada + "</b> correttamente salvata."
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Strada.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try

    End Sub
  
End Class