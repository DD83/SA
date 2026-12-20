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
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports SAWeb.Componenti
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Pratica


Partial Public Class Assicurazioni
    Inherits PaginaBase

    Public Property AllegatiAssicurativi() As List(Of Risorsa)
        Get
            Return LeggiDatiTemporanei(ViewState("AllegatiAssicurativi"))
        End Get
        Set(ByVal Value As List(Of Risorsa))
            ViewState("AllegatiAssicurativi") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property Sedi() As List(Of SedeAssicurazione)
        Get
            Return LeggiDatiTemporanei(ViewState("Sedi"))
        End Get
        Set(ByVal Value As List(Of SedeAssicurazione))
            ViewState("Sedi") = SalvaDatiTemporanei(Value)
        End Set
    End Property


    Public Property Tariffari() As List(Of Tariffario)
        Get
            Return LeggiDatiTemporanei(ViewState("Tariffari"))
        End Get
        Set(ByVal Value As List(Of Tariffario))
            ViewState("Tariffari") = SalvaDatiTemporanei(Value)
        End Set
    End Property


    Public Property CentriLiquidazione() As List(Of Fornitore)
        Get
            Return LeggiDatiTemporanei(CInt(ViewState("IDCentriLiquidazione")))
        End Get
        Set(ByVal value As List(Of Fornitore))
            ViewState("IDCentriLiquidazione") = SalvaDatiTemporanei(value)
        End Set
    End Property

    Public Property UtentiSoft() As List(Of UtenteSoft)
        Get
            Return LeggiDatiTemporanei(CInt(ViewState("UtentiSoft")))
        End Get
        Set(ByVal value As List(Of UtenteSoft))
            ViewState("UtentiSoft") = SalvaDatiTemporanei(value)
        End Set
    End Property

    Public Property Liquidatori() As List(Of Fornitore)
        Get
            Return LeggiDatiTemporanei(CInt(ViewState("IDLiquidatori")))
        End Get
        Set(ByVal value As List(Of Fornitore))
            ViewState("IDLiquidatori") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Property ZoneConsap() As List(Of ZonaConsap)
        Get
            Return LeggiDatiTemporanei(CInt(ViewState("ZoneConsap")))
        End Get
        Set(ByVal value As List(Of ZonaConsap))
            ViewState("ZoneConsap") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Property Assicurazione() As Assicurazione
        Get
            Return LeggiDatiTemporanei(ViewState("Assicurazione"))
        End Get
        Set(ByVal Value As Assicurazione)
            ViewState("Assicurazione") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property CodTipoGenericoAss() As String
        Get
            Return LeggiDatiTemporanei(ViewState("CodTipoGenericoAss"))
        End Get
        Set(ByVal Value As String)
            ViewState("CodTipoGenericoAss") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim _Assicurazione As Assicurazione = Me.Assicurazione


            If (Request("CodFun").ToLower = "modgrupass") Then
                CodTipoGenericoAss = "GrupAss"
                GeSezionegruppo.Visible = False
            Else
                CodTipoGenericoAss = "Ass"
                GeSezionegruppo.Visible = True
                StrumentiControllo.RiempiListe(ddl_gruppo.Items, AssicurazioneController.GetAssicurazioni("GrupAss").ToArray, "ID", "Persona.Denominazione", True, True)
            End If

            If Request.Params("ID") IsNot Nothing AndAlso IsNumeric(Request.Params("ID")) Then
                _Assicurazione = AssicurazioneController.getOggetto(CInt(Request.Params("ID")))
                If _Assicurazione.Persona.IDRappresentanteLegale.HasValue Then _Assicurazione.Persona.RappresentanteLegale = PersonaController.getOggetto(_Assicurazione.Persona.IDRappresentanteLegale)
            Else
                _Assicurazione = New Assicurazione
                _Assicurazione.GruppoAssicurativo = New Assicurazione
                _Assicurazione.TipoAssicurazione = TipoGenericoController.GetOggetto(CodTipoGenericoAss, TipoGenerico.TipiGenerici.Assicurazione)
            End If

            With _Assicurazione
                GePersona1.ValoreDB = .Persona
                Me.CentriLiquidazione = .CentriLiquidazioni
                Me.Liquidatori = .Liquidatori
                Me.AllegatiAssicurativi = .Allegati
                Me.UtentiSoft = .UtentiSoft
                Me.ZoneConsap = .ZoneConsap
                Me.Tariffari = .Tariffari
                txt_Note.Text = .Note
                txt_EmailTrasparenza.ValoreDB = .EmailTrasparenza
                txt_InvioResocontoTrasparenza.ValoreDB = .EmailResocontiTrasparenza
                txt_CodiceANIA.ValoreDB = .CodiceAnia
                chk_InvioMailTrasparenza.ValoreDB = .InvioMailTrasparenza
                If .GruppoAssicurativo IsNot Nothing AndAlso .GruppoAssicurativo.ID.HasValue Then ddl_gruppo.SelectedValue = .GruppoAssicurativo.ID
                Dim _ListaSedi As List(Of SedeAssicurazione) = .SediAssicurazioni
                Me.Sedi = If(_ListaSedi IsNot Nothing, _ListaSedi, New List(Of SedeAssicurazione))
                chk_SOFT.ValoreDB = .GestioneSoft
                chk_SOFTInTest.ValoreDB = .GestioneSoftInTest

                If .DataInizioSoft.HasValue Then txt_DataInizioSoft.ValoreDB = .DataInizioSoft
                divSoft.Visible = .GestioneSoft.HasValue AndAlso .GestioneSoft.Value
                'lv_Soft.Visible = .GestioneSoft.HasValue AndAlso .GestioneSoft.Value
                'cmd_AggiungiUtenteSoft.Visible = lv_Soft.Visible

            End With
            Me.Assicurazione = _Assicurazione


            BindaAllegatiAssicurativi()
            BindaCentri()
            BindaLiquidatori()
            BindaZoneCONSAP()
            BindaUtentiSOFT()
            bindaTariffari()
            BindaSedi()

            If Me.Sicurezza.Modifica Then cmd_Salva.Visible = True

        End If

        If CodTipoGenericoAss = "Ass" Then GePannello1.Titolo = "Assicurazione" Else GePannello1.Titolo = "Gruppo Assicurativo"

    End Sub


#Region "Allegati Assicurativi"

    Private Sub BindaAllegatiAssicurativi()
        gv_ListaAllegati.DataSource = Me.AllegatiAssicurativi.FindAll(Function(All) All.Cancellato = False)
        gv_ListaAllegati.DataBind()
    End Sub

    Private Sub gv_ListaAllegati_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_ListaAllegati.RowCommand
        If e.CommandName = "Cancella" Then
            Dim _AllegatiAssicurativi As List(Of Risorsa) = Me.AllegatiAssicurativi
            Dim IndiceRisorsa As Integer = _AllegatiAssicurativi.FindIndex(Function(f) f.ID = e.CommandArgument)
            Dim r As Risorsa = _AllegatiAssicurativi.Find(Function(f) f.ID = e.CommandArgument)
            r.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            r.IdUtenteCancellazione = Me.IdentitaCorrente.ID
            '_AllegatiAssicurativi.RemoveAt(IndiceRisorsa)
            Me.AllegatiAssicurativi = _AllegatiAssicurativi
            BindaAllegatiAssicurativi()
        End If
    End Sub

    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim r As Risorsa = DirectCast(e.Row.DataItem, Risorsa)
                If r.DataCancellazione.HasValue Then
                    e.Row.Visible = False
                Else
                    Dim Risorsa_Allegata As GeRisorsaManager = e.Row.FindControl("Risorsa_Allegata")
                    Dim cmd_RimuoviAllegato As GeLinkButton = e.Row.FindControl("cmd_RimuoviAllegato")
                    Risorsa_Allegata.ValoreDB = r
                    cmd_RimuoviAllegato.CommandArgument = r.ID
                End If
        End Select
    End Sub

    Private Sub cmd_AggAllegato_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggAllegato.Click
        Dim _AllegatiAssicurativi As List(Of Risorsa) = Me.AllegatiAssicurativi
        Try
            If Agg_Allegato.ValoreDB IsNot Nothing AndAlso DirectCast(Agg_Allegato.ValoreDB, Risorsa).ID.HasValue Then
                Dim r As Risorsa = Agg_Allegato.ValoreDB
                _AllegatiAssicurativi.Add(r)
                Agg_Allegato.ValoreDB = New Risorsa
            End If
            Me.AllegatiAssicurativi = _AllegatiAssicurativi
            BindaAllegatiAssicurativi()
        Catch ex As Exception
        End Try
    End Sub

#End Region


    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Assicurazione As Assicurazione = Me.Assicurazione
        GestioneOgetti.ScriviProprieta(_Assicurazione, _control.CampoDB, _control.ValoreDB)
        Me.Assicurazione = _Assicurazione
    End Sub

    Private Sub cmd_Salva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Salva.Click
        Salva(False)
    End Sub
    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Dim _Assicurazione As Assicurazione = Me.Assicurazione


            _Assicurazione.Persona = GePersona1.ValoreDB
            _Assicurazione.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Assicurazione.IDUtente = Me.IdentitaCorrente.ID
            _Assicurazione.CentriLiquidazioni = Me.CentriLiquidazione
            _Assicurazione.Liquidatori = Me.Liquidatori
            _Assicurazione.Allegati = Me.AllegatiAssicurativi
            _Assicurazione.Tariffari = Me.Tariffari
            _Assicurazione.ZoneConsap = Me.ZoneConsap
            _Assicurazione.SediAssicurazioni = Me.Sedi
            _Assicurazione.UtentiSoft = Me.UtentiSoft
            Assicurazione = AssicurazioneController.Aggiorna(DM, _Assicurazione)


            DM.CommitTrans()
            Dim codfun As String = IIf(Request.Params("codfun").ToLower = "ModAss".ToLower, "Assicura", "GrupAss")
            Me.PopUp.Redirect = ("~/Ricerche/ListeDinamiche.aspx?CodFun=" & codfun)

            Me.PopUp.Messaggio = String.Format("L'assicurazione <b>{0}</b><br />è stata salvata correttamente.", Assicurazione.Persona.Denominazione)
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()

        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Assicurazione.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()

        Finally
            DM.Dispose()
        End Try
    End Sub


    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
        If _aut.ID = "AUT_Utente" Then
            Dim lvi As ListViewItem = DirectCast(StrumentiControllo.GetParent(_aut, GetType(ListViewItem)), ListViewItem)
            If lvi.ItemType = ListViewItemType.DataItem Then
                Dim index As Integer = DirectCast(StrumentiControllo.GetParent(_aut, GetType(ListViewItem)), ListViewItem).DataItemIndex
                Dim _us As List(Of UtenteSoft) = Me.UtentiSoft.FindAll(Function(f) Not f.Cancellato)
                'Dim _u As UtenteSoft = _us.Find(Function(f) f.ID = DirectCast(_dataItem.DataItem, UtenteSoft).ID)
                Dim _u As UtenteSoft = _us(index)

                GestioneOgetti.ScriviProprieta(_u, _aut.CampoDB, _aut.ValoreDB)
                GestioneOgetti.ScriviProprieta(_u, "Utente.persona.cognome", _aut.Text)
                GestioneOgetti.ScriviProprieta(_u, "Utente.persona.nome", "")

                Me.UtentiSoft = _us

            End If
        End If
    End Sub

#Region "Centri di Liquidazione"
    Private Sub BindaCentri()
        LV_Centri.DataSource = Me.CentriLiquidazione
        LV_Centri.DataBind()
    End Sub
    Private Sub cmd_NewCentro_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_NewCentro.Click
        Try
            LV_Centri.EditIndex = -1
            LV_Centri.InsertItemPosition = InsertItemPosition.LastItem
            BindaCentri()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub LV_Centri_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles LV_Centri.ItemCanceling
        LV_Centri.EditIndex = -1
        LV_Centri.InsertItemPosition = InsertItemPosition.None
        BindaCentri()
    End Sub
    Private Sub LV_Centri_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles LV_Centri.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim _Centri As List(Of Fornitore) = Me.CentriLiquidazione
        _Centri.RemoveAt(index)
        Me.CentriLiquidazione = _Centri
        BindaCentri()
    End Sub
    Private Sub LV_Centri_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles LV_Centri.ItemEditing
        LV_Centri.EditIndex = e.NewEditIndex
        LV_Centri.InsertItemPosition = InsertItemPosition.None
        BindaCentri()
    End Sub
    Private Sub LV_Centri_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles LV_Centri.ItemInserting
        Dim AUT_Centro As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Centro"), GeAutoCompleter)
        Dim _Centri As List(Of Fornitore) = Me.CentriLiquidazione
        If Not String.IsNullOrEmpty(AUT_Centro.ValoreDB) Then
            Dim _Centro As New Fornitore
            GestioneOgetti.ScriviProprieta(_Centro, "Persona.Cognome", AUT_Centro.Text)
            GestioneOgetti.ScriviProprieta(_Centro, "ID", AUT_Centro.ValoreDB)
            _Centri.Add(_Centro)
            Me.CentriLiquidazione = _Centri
            LV_Centri.EditIndex = -1
            LV_Centri.InsertItemPosition = InsertItemPosition.None
            BindaCentri()
        Else
            Me.PopUp.Messaggio = "Il centro deve essere scelto tra quelli esistenti"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If
    End Sub
    Private Sub LV_Centri_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles LV_Centri.ItemUpdating
        Dim index As Integer = e.ItemIndex

        Dim AUT_Centro As GeAutoCompleter = DirectCast(LV_Centri.Items(index).FindControl("AUT_Centro"), GeAutoCompleter)
        Dim _Centri As List(Of Fornitore) = Me.CentriLiquidazione
        If Not String.IsNullOrEmpty(AUT_Centro.ValoreDB) Then
            GestioneOgetti.ScriviProprieta(_Centri(index), "Persona.Cognome", AUT_Centro.Text)
            GestioneOgetti.ScriviProprieta(_Centri(index), "ID", AUT_Centro.ValoreDB)
            Me.CentriLiquidazione = _Centri
            LV_Centri.EditIndex = -1
            LV_Centri.InsertItemPosition = InsertItemPosition.None
            BindaCentri()
        Else
            Me.PopUp.Messaggio = "Il centro deve essere scelto tra quelli esistenti"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If
    End Sub

#End Region

#Region "Liquidatori"

    Private Sub LV_Liq_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles LV_Liq.ItemCanceling
        LV_Liq.EditIndex = -1
        LV_Liq.InsertItemPosition = InsertItemPosition.None
        BindaLiquidatori()
    End Sub

    Private Sub LV_Liq_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles LV_Liq.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim _Liq As List(Of Fornitore) = Me.Liquidatori
        _Liq.RemoveAt(index)
        Me.Liquidatori = _Liq
        BindaLiquidatori()
    End Sub
    Private Sub LV_Liq_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles LV_Liq.ItemEditing
        LV_Liq.EditIndex = e.NewEditIndex
        LV_Liq.InsertItemPosition = InsertItemPosition.None
        BindaLiquidatori()
    End Sub
    Private Sub LV_Liq_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles LV_Liq.ItemInserting
        Dim AUT_Liqui As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Liqui"), GeAutoCompleter)
        Dim _Liq As List(Of Fornitore) = Me.Liquidatori
        If Not String.IsNullOrEmpty(AUT_Liqui.ValoreDB) Then
            Dim _Liquidatore As New Fornitore
            GestioneOgetti.ScriviProprieta(_Liquidatore, "Persona.Cognome", AUT_Liqui.Text)
            GestioneOgetti.ScriviProprieta(_Liquidatore, "ID", AUT_Liqui.ValoreDB)
            _Liq.Add(_Liquidatore)
            Me.Liquidatori = _Liq
            LV_Liq.EditIndex = -1
            LV_Liq.InsertItemPosition = InsertItemPosition.None
            BindaLiquidatori()
        Else
            Me.PopUp.Messaggio = "Il liquidatore deve essere scelto tra quelli esistenti"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If

    End Sub
    Private Sub LV_Liq_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles LV_Liq.ItemUpdating
        Dim index As Integer = e.ItemIndex

        Dim AUT_Liqui As GeAutoCompleter = DirectCast(LV_Liq.Items(index).FindControl("AUT_Liqui"), GeAutoCompleter)

        Dim _Liq As List(Of Fornitore) = Me.Liquidatori
        If Not String.IsNullOrEmpty(AUT_Liqui.ValoreDB) Then
            GestioneOgetti.ScriviProprieta(_Liq(index), "Persona.Cognome", AUT_Liqui.Text)
            GestioneOgetti.ScriviProprieta(_Liq(index), "ID", AUT_Liqui.ValoreDB)
            Me.CentriLiquidazione = _Liq
            LV_Liq.EditIndex = -1
            LV_Liq.InsertItemPosition = InsertItemPosition.None
            BindaLiquidatori()
        Else
            Me.PopUp.Messaggio = "Il liquidatore deve essere scelto tra quelli esistenti"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If

    End Sub

    Protected Sub AggiungiLiquidatore(ByVal sender As Object, ByVal e As EventArgs)
        Try
            LV_Liq.EditIndex = -1
            LV_Liq.InsertItemPosition = InsertItemPosition.LastItem
            BindaLiquidatori()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub BindaLiquidatori()
        LV_Liq.DataSource = Me.Liquidatori
        LV_Liq.DataBind()
    End Sub

#End Region

#Region "CONSAP"
    Private Sub lv_CONSAP_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles lv_CONSAP.ItemCanceling
        lv_CONSAP.EditIndex = -1
        lv_CONSAP.InsertItemPosition = InsertItemPosition.None
        BindaZoneCONSAP()
    End Sub

    Private Sub lv_CONSAP_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles lv_CONSAP.ItemDataBound
        Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        Dim _Zona As ZonaConsap = DirectCast(_dataItem.DataItem, ZonaConsap)
        If _dataItem.ItemType = ListViewItemType.DataItem Then
            If _Zona.Cancellato Then
                _dataItem.Visible = False
            End If
        End If
    End Sub

    Private Sub lv_CONSAP_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles lv_CONSAP.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim _zc As List(Of ZonaConsap) = Me.ZoneConsap
        _zc(index).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _zc(index).IdUtenteCancellazione = Me.IdentitaCorrente.ID
        Me.ZoneConsap = _zc
        BindaZoneCONSAP()
    End Sub

    Private Sub lv_CONSAP_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles lv_CONSAP.ItemEditing
        lv_CONSAP.EditIndex = e.NewEditIndex
        lv_CONSAP.InsertItemPosition = InsertItemPosition.None
        BindaZoneCONSAP()
    End Sub
    Private Sub lv_CONSAP_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles lv_CONSAP.ItemInserting
        Dim AUT_Regione As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Regione"), GeAutoCompleter)
        Dim txt_DataInizio As GeTextBox = DirectCast(e.Item.FindControl("txt_DataInizio"), GeTextBox)
        Dim txt_Datafine As GeTextBox = DirectCast(e.Item.FindControl("txt_Datafine"), GeTextBox)
        Dim Errore As String = Nothing
        If String.IsNullOrEmpty(AUT_Regione.ValoreDB) Then
            Errore = "Scegliere una regione esistente"
        End If
        If Not IsDate(txt_DataInizio.Text) Then
            Errore = "Indicare la data di inizio"
        End If


        Dim _zc As List(Of ZonaConsap) = Me.ZoneConsap
        If String.IsNullOrEmpty(Errore) Then
            Dim _ZonaConsap As New ZonaConsap
            GestioneOgetti.ScriviProprieta(_ZonaConsap, "Regione", AUT_Regione.Text)
            GestioneOgetti.ScriviProprieta(_ZonaConsap, "IDRegione", AUT_Regione.ValoreDB)
            GestioneOgetti.ScriviProprieta(_ZonaConsap, "DataInizio", txt_DataInizio.ValoreDB)
            GestioneOgetti.ScriviProprieta(_ZonaConsap, "Datafine", txt_Datafine.ValoreDB)
            _zc.Add(_ZonaConsap)
            Me.ZoneConsap = _zc
            lv_CONSAP.EditIndex = -1
            lv_CONSAP.InsertItemPosition = InsertItemPosition.None
            BindaZoneCONSAP()
        Else
            Me.PopUp.Messaggio = Errore
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If

    End Sub
    Private Sub lv_CONSAP_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles lv_CONSAP.ItemUpdating
        Dim index As Integer = e.ItemIndex

        Dim AUT_Regione As GeAutoCompleter = DirectCast(lv_CONSAP.Items(index).FindControl("AUT_Regione"), GeAutoCompleter)
        Dim txt_DataInizio As GeTextBox = DirectCast(lv_CONSAP.Items(index).FindControl("txt_DataInizio"), GeTextBox)
        Dim txt_Datafine As GeTextBox = DirectCast(lv_CONSAP.Items(index).FindControl("txt_Datafine"), GeTextBox)
        Dim _zc As List(Of ZonaConsap) = Me.ZoneConsap

        Dim Errore As String = Nothing
        If String.IsNullOrEmpty(AUT_Regione.ValoreDB) Then
            Errore = "Scegliere una regione esistente"
        End If
        If Not IsDate(txt_DataInizio.Text) Then
            Errore = "Indicare la data di inizio"
        End If

        If String.IsNullOrEmpty(Errore) Then
            GestioneOgetti.ScriviProprieta(_zc(index), "Regione", AUT_Regione.Text)
            GestioneOgetti.ScriviProprieta(_zc(index), "IDRegione", AUT_Regione.ValoreDB)
            GestioneOgetti.ScriviProprieta(_zc(index), "DataInizio", txt_DataInizio.ValoreDB)
            GestioneOgetti.ScriviProprieta(_zc(index), "Datafine", txt_Datafine.ValoreDB)

            Me.ZoneConsap = _zc
            lv_CONSAP.EditIndex = -1
            lv_CONSAP.InsertItemPosition = InsertItemPosition.None
            BindaZoneCONSAP()
        Else
            Me.PopUp.Messaggio = Errore
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If

    End Sub


    Protected Sub AggiungiRegioneConsap(ByVal sender As Object, ByVal e As EventArgs)
        Try
            lv_CONSAP.EditIndex = -1
            lv_CONSAP.InsertItemPosition = InsertItemPosition.LastItem
            BindaZoneCONSAP()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub BindaZoneCONSAP()
        lv_CONSAP.DataSource = Me.ZoneConsap
        lv_CONSAP.DataBind()
    End Sub

#End Region

#Region "SOFT"
    Private Sub lv_SOFT_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles lv_Soft.ItemCanceling
        lv_Soft.EditIndex = -1
        lv_Soft.InsertItemPosition = InsertItemPosition.None
        BindaUtentiSOFT()
    End Sub

    Private Sub lv_Soft_ItemCreated(sender As Object, e As ListViewItemEventArgs) Handles lv_Soft.ItemCreated
        'Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        'Dim _us As UtenteSoft = DirectCast(_dataItem.DataItem, UtenteSoft)
        Dim ddl_StatoIter As GeDropDownList = DirectCast(e.Item.FindControl("ddl_StatoIter"), GeDropDownList)
        Dim ddl_Regione As GeDropDownList = DirectCast(e.Item.FindControl("ddl_Regione"), GeDropDownList)

        If e.Item.ItemType = ListViewItemType.InsertItem Then

            StrumentiControllo.RiempiListe(ddl_StatoIter.Items, IterLiquidativoController.getStatiIter, True)
            StrumentiControllo.RiempiListe(ddl_Regione.Items, RegioneController.GetRegioni().ToArray, "ID", "Regione", True)

            'If _us.IDStatoIterPredefinito.HasValue Then
            '    ddl_StatoIter.SelectedValue = _us.IDStatoIterPredefinito
            'End If

            'If _us.Cancellato Then
            '    _dataItem.Visible = False
            'End If
        End If
    End Sub

    Private Sub lv_Soft_ItemDataBound(sender As Object, e As ListViewItemEventArgs) Handles lv_Soft.ItemDataBound
        Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        Dim _us As UtenteSoft = DirectCast(_dataItem.DataItem, UtenteSoft)
        
        If e.Item.ItemType = ListViewItemType.DataItem Then
            Dim ddl_StatoIter As GeDropDownList = DirectCast(e.Item.FindControl("ddl_StatoIter"), GeDropDownList)
            Dim ddl_Regione As GeDropDownList = DirectCast(e.Item.FindControl("ddl_Regione"), GeDropDownList)

            StrumentiControllo.RiempiListe(ddl_StatoIter.Items, IterLiquidativoController.getStatiIter, True)
            StrumentiControllo.RiempiListe(ddl_Regione.Items, RegioneController.GetRegioni().ToArray, "ID", "Regione", True)
            If _us.IDStatoIterPredefinito.HasValue Then
                ddl_StatoIter.SelectedValue = _us.IDStatoIterPredefinito
            End If

            If _us.IDRegioneCompetenza.HasValue Then
                ddl_Regione.SelectedValue = _us.IDRegioneCompetenza
            End If

            'If _us.Cancellato Then
            '    _dataItem.Visible = False
            'End If
        End If

    End Sub

 

    Private Sub lv_SOFT_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles lv_Soft.ItemDeleting
        Dim _us As List(Of UtenteSoft) = Me.UtentiSoft.FindAll(Function(f) Not f.Cancellato)
        Dim index As Integer = e.ItemIndex

        'Dim _u As Utente = DirectCast(sender.DataKeys(0).Value, Utente)
        '_us.Find(Function(f) f.Utente.ID = _u.ID).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        '_us.Find(Function(f) f.Utente.ID = _u.ID).IdUtenteCancellazione = Me.IdentitaCorrente.ID

        _us(index).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _us(index).IdUtenteCancellazione = Me.IdentitaCorrente.ID

        Me.UtentiSoft = _us
        BindaUtentiSOFT()
    End Sub

    Private Sub lv_SOFT_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles lv_Soft.ItemEditing
        lv_Soft.EditIndex = e.NewEditIndex
        lv_Soft.InsertItemPosition = InsertItemPosition.None
        BindaUtentiSOFT()
    End Sub
    Private Sub lv_SOFT_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles lv_Soft.ItemInserting
        Dim AUT_Utente As GeAutoCompleter = DirectCast(e.Item.FindControl("AUT_Utente"), GeAutoCompleter)
        Dim ddl_StatoIter As GeDropDownList = DirectCast(e.Item.FindControl("ddl_StatoIter"), GeDropDownList)
        Dim txt_CompetenzaDal As GeTextBox = DirectCast(e.Item.FindControl("txt_CompetenzaDal"), GeTextBox)
        Dim txt_CompetenzaAl As GeTextBox = DirectCast(e.Item.FindControl("txt_CompetenzaAl"), GeTextBox)
        Dim chk_BloccoAperturaPratica As GeCheckBox = DirectCast(e.Item.FindControl("chk_BloccoAperturaPratica"), GeCheckBox)
        Dim ddl_Regione As GeDropDownList = DirectCast(e.Item.FindControl("ddl_Regione"), GeDropDownList)

        Dim Errore As String = Nothing
        If String.IsNullOrEmpty(AUT_Utente.ValoreDB) Then
            Errore = "Scegliere un utente esistente"
        End If



        Dim _US As List(Of UtenteSoft) = Me.UtentiSoft.FindAll(Function(f) Not f.Cancellato)
        If String.IsNullOrEmpty(Errore) Then
            Dim _UtenteSOFT As New UtenteSoft
            GestioneOgetti.ScriviProprieta(_UtenteSOFT.Utente.Persona, "Cognome", AUT_Utente.Text)
            GestioneOgetti.ScriviProprieta(_UtenteSOFT.Utente, "ID", AUT_Utente.ValoreDB)
            GestioneOgetti.ScriviProprieta(_UtenteSOFT, "IDStatoIterPredefinito", ddl_StatoIter.ValoreDB)
            If IsNumeric(ddl_StatoIter.ValoreDB) Then GestioneOgetti.ScriviProprieta(_UtenteSOFT, "StatoIter", ddl_StatoIter.SelectedItem.Text)
            GestioneOgetti.ScriviProprieta(_UtenteSOFT, "CompetenzaDal", txt_CompetenzaDal.ValoreDB)
            GestioneOgetti.ScriviProprieta(_UtenteSOFT, "CompetenzaAl", txt_CompetenzaAl.ValoreDB)
            GestioneOgetti.ScriviProprieta(_UtenteSOFT, "BloccoAperturaPratica", chk_BloccoAperturaPratica.ValoreDB)
            GestioneOgetti.ScriviProprieta(_UtenteSOFT, "IDRegioneCompetenza", ddl_Regione.ValoreDB)
            If IsNumeric(ddl_Regione.ValoreDB) Then GestioneOgetti.ScriviProprieta(_UtenteSOFT, "RegioneCompetenza", ddl_Regione.SelectedItem.Text)

            _US.Add(_UtenteSOFT)
            Me.UtentiSoft = _US
            lv_Soft.EditIndex = -1
            lv_Soft.InsertItemPosition = InsertItemPosition.None
            BindaUtentiSOFT()
        Else
            Me.PopUp.Messaggio = Errore
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If

    End Sub
    Private Sub lv_SOFT_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles lv_Soft.ItemUpdating
        Dim index As Integer = e.ItemIndex

        Dim AUT_Utente As GeAutoCompleter = DirectCast(lv_Soft.Items(index).FindControl("AUT_Utente"), GeAutoCompleter)
        Dim ddl_StatoIter As GeDropDownList = DirectCast(lv_Soft.Items(index).FindControl("ddl_StatoIter"), GeDropDownList)
        Dim txt_CompetenzaDal As GeTextBox = DirectCast(lv_Soft.Items(index).FindControl("txt_CompetenzaDal"), GeTextBox)
        Dim txt_CompetenzaAl As GeTextBox = DirectCast(lv_Soft.Items(index).FindControl("txt_CompetenzaAl"), GeTextBox)
        Dim chk_BloccoAperturaPratica As GeCheckBox = DirectCast(lv_Soft.Items(index).FindControl("chk_BloccoAperturaPratica"), GeCheckBox)
        Dim ddl_Regione As GeDropDownList = DirectCast(lv_Soft.Items(index).FindControl("ddl_Regione"), GeDropDownList)


        Dim _US As List(Of UtenteSoft) = Me.UtentiSoft.FindAll(Function(f) Not f.Cancellato)

        Dim Errore As String = Nothing
        If String.IsNullOrEmpty(AUT_Utente.ValoreDB) Then
            Errore = "Scegliere un utente esistente"
        End If

        If String.IsNullOrEmpty(Errore) Then
            If Not _US(index).ID.HasValue Then GestioneOgetti.ScriviProprieta(_US(index).Utente.Persona, "Cognome", AUT_Utente.Text)
            GestioneOgetti.ScriviProprieta(_US(index).Utente, "ID", AUT_Utente.ValoreDB)
            GestioneOgetti.ScriviProprieta(_US(index), "IDStatoIterPredefinito", ddl_StatoIter.ValoreDB)
            GestioneOgetti.ScriviProprieta(_US(index), "CompetenzaDal", txt_CompetenzaDal.ValoreDB)
            GestioneOgetti.ScriviProprieta(_US(index), "CompetenzaAl", txt_CompetenzaAl.ValoreDB)
            GestioneOgetti.ScriviProprieta(_US(index), "BloccoAperturaPratica", chk_BloccoAperturaPratica.ValoreDB)
            If IsNumeric(ddl_StatoIter.ValoreDB) Then GestioneOgetti.ScriviProprieta(_US(index), "StatoIter", ddl_StatoIter.SelectedItem.Text)

            GestioneOgetti.ScriviProprieta(_US(index), "IDRegioneCompetenza", ddl_Regione.ValoreDB)
            If IsNumeric(ddl_Regione.ValoreDB) Then GestioneOgetti.ScriviProprieta(_US(index), "RegioneCompetenza", ddl_Regione.SelectedItem.Text)

            Me.UtentiSoft = _US
            lv_Soft.EditIndex = -1
            lv_Soft.InsertItemPosition = InsertItemPosition.None
            BindaUtentiSOFT()
        Else
            Me.PopUp.Messaggio = Errore
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        End If

    End Sub


    Protected Sub AggiungiUtenteSOFT(ByVal sender As Object, ByVal e As EventArgs)
        Try
            lv_Soft.EditIndex = -1
            lv_Soft.InsertItemPosition = InsertItemPosition.LastItem
            BindaUtentiSOFT()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub BindaUtentiSOFT()
        lv_Soft.DataSource = Me.UtentiSoft.FindAll(Function(f) Not f.Cancellato)
        lv_Soft.DataBind()
        'lv_Soft.Visible = lv_Soft.DataSource.count > 0
    End Sub

#End Region

#Region "Tariffari"
    Protected Sub AggiungiTariffario(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim t As Tariffario = TariffarioController.GetOggetto(Tariffario.Tipologie.Tariffario, "Tariffario Proforma")

            Dim lt As List(Of Tariffario) = TariffarioController.GetTariffari(t.ID, Tariffario.Tipologie.Tariffario)
            For Each dt As Tariffario In lt
                dt.ID = Nothing
                dt.IDTariffario = Nothing
            Next
            Me.Tariffari = lt
            bindaTariffari()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub bindaTariffari()
        dg_Tariffario.DataSource = Me.Tariffari
        dg_Tariffario.DataBind()
        lnk_AggiungiTariffa.Visible = Not Me.Assicurazione.IDTariffario.HasValue
    End Sub

    Protected Sub AggiornaTariffario(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Tariffari As List(Of Tariffario) = Me.Tariffari

        Try
            Dim _Index As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
            Dim _tariffario As Tariffario = _Tariffari(_Index)

            GestioneOgetti.ScriviProprieta(_tariffario, _control.CampoDB, _control.ValoreDB)

            Me.Tariffari = _Tariffari

        Catch ex As Exception
        End Try
    End Sub
#End Region

#Region "Sedi"


    Private Sub BindaSedi()
        gv_Sedi.DataSource = Me.Sedi
        gv_Sedi.DataBind()
    End Sub
    Private Sub gv_Sedi_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Sedi.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim _Sede As SedeAssicurazione = DirectCast(e.Row.DataItem, SedeAssicurazione)
            Dim _ddlTipoContatto As GeDropDownList = DirectCast(e.Row.FindControl("ddl_TipoContatto"), GeDropDownList)
            StrumentiControllo.RiempiListe(_ddlTipoContatto.Items, TipoGenericoController.GetTipiContatti().ToArray, "ID", "DescrizioneTipo", True, True)
            If _Sede.Contatto.TipoContatto IsNot Nothing AndAlso _Sede.Contatto.TipoContatto.ID.HasValue Then
                _ddlTipoContatto.SelectedValue = _Sede.Contatto.TipoContatto.ID
            End If
        End If
    End Sub

    Protected Sub ValueChangedSede(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _control As IGeControllo = DirectCast(sender, IGeControllo)
        Dim _Lista As List(Of SedeAssicurazione) = Me.Sedi
        Try
            Dim _DgItemIndex As Integer = Riga.RowIndex
            GestioneOgetti.ScriviProprieta(_Lista(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
            Me.Sedi = _Lista
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub EliminaSede(ByVal sender As Object, ByVal e As EventArgs)
        Dim Riga As GridViewRow = DirectCast(sender.Parent.Parent, GridViewRow)
        Dim _DgItemIndex As Integer = Riga.RowIndex
        Dim _Lista As List(Of SedeAssicurazione) = Sedi
        _Lista.RemoveAt(_DgItemIndex)
        Sedi = _Lista
        BindaSedi()
    End Sub

    Protected Sub AggiungiSede(ByVal sender As Object, ByVal e As EventArgs)
        Dim _Lista As List(Of SedeAssicurazione) = Me.Sedi
        Dim _Sede As New SedeAssicurazione
        _Sede.Contatto = New Contatto
        _Sede.Contatto.Predefinito = True
        _Lista.Add(_Sede)
        Me.Sedi = _Lista
        BindaSedi()
    End Sub
#End Region

    Private Sub chk_SOFT_CheckedChanged(sender As Object, e As EventArgs) Handles chk_SOFT.CheckedChanged
        divSoft.Visible = chk_SOFT.Checked
        'lv_Soft.Visible = chk_SOFT.Checked
        'cmd_AggiungiUtenteSoft.Visible = chk_SOFT.Checked
        'txt_DataInizioSoft.Visible = chk_SOFT.Checked
    End Sub
End Class