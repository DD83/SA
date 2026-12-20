Imports SAControl
Imports SAControl.Controlli
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication
Imports SAApplication.Utility
Imports System.Reflection
Namespace Componenti
    Partial Public Class Azione_Conferma
        Inherits System.Web.UI.UserControl
        Implements IControlloPasso, IGeControllo

        Private _IdentitaCorrente As Utente
        Private _Passo As Passo
        Private Property ListaSezioni() As List(Of Sezione)
            Get
                Return LeggiDatiTemporanei(ViewState("ListaSezioni"))
            End Get
            Set(ByVal value As List(Of Sezione))
                ViewState("ListaSezioni") = SalvaDatiTemporanei(value)
            End Set
        End Property
        Private Property ListaStampe() As List(Of Stampa)
            Get
                Return LeggiDatiTemporanei(ViewState("ListaStampe"))
            End Get
            Set(ByVal value As List(Of Stampa))
                ViewState("ListaStampe") = SalvaDatiTemporanei(value)
            End Set
        End Property
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not IsPostBack Then
                AutoCompleteExtender1.ContextKey = Me.IdentitaCorrente.IdCommittente
                Dim DM As New SAApplication.DataManager
                Try
                    txt_Descrizione.Text = Me.Passo.Descrizione
                    Dim _Azione As Azione = DirectCast(Me.Passo, Azione)
                    If _Azione.StepNecessario.HasValue Then _
                        chk_Necessario.ValoreDB = _Azione.StepNecessario
                    If _Azione.Automatico.HasValue Then _
                        chk_automatico.ValoreDB = _Azione.Automatico
                    If _Azione.Visibile.HasValue Then _
                        chk_Visibile.ValoreDB = _Azione.Visibile
                    If _Azione.DocumentoEsistente.HasValue Then _
                    chk_DocEsistente.ValoreDB = _Azione.DocumentoEsistente


                    txt_Giorni.ValoreDB = _Azione.TempoMassimo
                    txt_MetodoProcedura.ValoreDB = _Azione.MetodoProcedura
                    If _Azione.IniziaNumerazioneSi.HasValue Then chk_IniziaNumerazioneSi.Checked = _Azione.IniziaNumerazioneSi
                    If TryCast(_Azione, Conferma) IsNot Nothing AndAlso DirectCast(_Azione, Conferma).IniziaNumerazioneNo.HasValue Then _
                    chk_IniziaNumerazioneNo.Checked = DirectCast(_Azione, Conferma).IniziaNumerazioneNo
                    If _Azione.Annullabile.HasValue Then chk_PulsanteAnnulla.Checked = _Azione.Annullabile
                    If _Azione.RimandaInVerifica.HasValue Then chk_PulsanteIndietro.Checked = _Azione.RimandaInVerifica
                    If _Azione.AvvisoPerSms.HasValue Then chk_Sms.Checked = _Azione.AvvisoPerSms
                    If _Azione.AvvisoPerPagina.HasValue Then chk_Sms.Checked = _Azione.AvvisoPerSms
                    If _Azione.AvvisoPerSms.HasValue Then chk_Pagina.Checked = _Azione.AvvisoPerPagina
                    If _Azione.AvvisoPerEmail.HasValue Then chk_Email.Checked = _Azione.AvvisoPerEmail
                    If _Azione.AvvisoPerCtesibio.HasValue Then chk_Ctsebio.Checked = _Azione.AvvisoPerCtesibio
                    If _Azione.Fasc_Modifica.HasValue Then chk_ModificaFasc.ValoreDB = _Azione.Fasc_Modifica
                    If _Azione.Fasc_MostraPulsanti.HasValue Then chk_InserisciFasc.ValoreDB = _Azione.Fasc_MostraPulsanti
                    If _Azione.Fasc_Visualizza.HasValue Then chk_VisualizzaFasc.ValoreDB = _Azione.Fasc_Visualizza
                    If _Azione.Fasc_ProteggiVecchi.HasValue Then chk_ProteggiVecchiFasc.ValoreDB = _Azione.Fasc_ProteggiVecchi
                    If _Azione.Fasc_SoloGenerati.HasValue Then chk_SoloGenerati.ValoreDB = _Azione.Fasc_SoloGenerati
                    txt_TestoSms.ValoreDB = _Azione.testoSms
                    txt_OggettoEmail.ValoreDB = _Azione.testoOggetto
                    ghe_TestoEmail.ValoreDB = _Azione.testoEmail
                    If _Passo.IdTipoStep = SAApplication.Oggetti.EntitaWorkFlow.Passo.TipiPasso.Conferma Then
                        tr_pulsantesi.Visible = True
                        Sez_StatoNo.Visible = True
                        Sez_StatoSi.Descrizione = "In caso affermativo"
                    End If
                    If _Azione.Documento.ID.HasValue Then
                        Dim _Modello As ModelloDocumento = ModelloDocumentoController.getOggetto(_Azione.Documento.ID, Me.IdentitaCorrente.ID, Me.Passo.ID, DM)
                        _IDModelloDocumento.Text = _Modello.Nome
                        _IDModelloDocumento_Hidden.Value = _Modello.ID
                        Me.ListaSezioni = SezioneController.GetSezioniDocumento(_Modello.ID, _Azione.ID)
                        BindaSezioni()
                        Me.ListaStampe = StampaController.GetStampePasso(_Azione.ID)
                        Dim _Lis As List(Of Stampa) = StampaController.GetStampeDocumento(_Modello.ID)
                        _Lis.ForEach(AddressOf SettaStampa)
                        Me.ListaStampe = _Lis
                        BindaStampe()
                        'ddl_CampoDestinatario.Items.Add(New ListItem(""))
                        'ddl_CampoRuoloOrg.Items.Add(New ListItem(""))
                        'For Each _Prop As PropertyInfo In _Modello.ListaProprieta
                        '    ddl_CampoDestinatario.Items.Add(New ListItem(_Prop.Name))
                        '    ddl_CampoRuoloOrg.Items.Add(New ListItem(_Prop.Name))
                        'Next
                        _Modello.StatiDocumento = TipoGenericoController.GetListaStati(_Modello.ID)
                        StrumentiControllo.RiempiListe(ddl_StatiSi.Items, _Modello.StatiDocumento.ToArray, "ID", "Stato", True)
                        If _Azione.IDStatoDocumentoSi.HasValue Then ddl_StatiSi.SelectedValue = _Azione.IDStatoDocumentoSi
                        If _Passo.IdTipoStep = SAApplication.Oggetti.EntitaWorkFlow.Passo.TipiPasso.Conferma Then
                            txt_PulsanteSi.ValoreDB = DirectCast(_Passo, Conferma).TestoBottoneSi
                            txt_PulsanteNo.ValoreDB = DirectCast(_Passo, Conferma).TestoBottoneNo
                            StrumentiControllo.RiempiListe(ddl_StatiNo.Items, _Modello.StatiDocumento.ToArray, "ID", "Stato", True)
                            If DirectCast(_Azione, Conferma).IDStatoDocumentoNo.HasValue Then ddl_StatiNo.SelectedValue = DirectCast(_Azione, Conferma).IDStatoDocumentoNo
                        End If

                    End If
                    Dim _Passi As List(Of Passo) = PassoController.ListaPassiPadri(_Passo.ID)
                    StrumentiControllo.RiempiListe(ddl_EsecutorePasso.Items, _Passi.ToArray, "ID", "Nome", True)
                    Dim _TipWork As TipoWorkFlow = TipoWorkFlowController.GetOggetto(Me.Passo.IDWorkflow, False)
                    Dim _listaRuoOrg As List(Of RuoloOrganizzativo) = RuoloOrganizzativoController.ListaRuoliOrganizzativi(_TipWork.Organigramma.ID)
                    StrumentiControllo.RiempiListe(LSB_RuoliOrganizzativo.Items, _listaRuoOrg.ToArray, "ID", "Nome", False)
                    _Azione.StepRuoliOrganizzativi = AzioneController.CaricaDestinatari(_Passo.ID)
                    For Each _Item As ListItem In LSB_RuoliOrganizzativo.Items
                        If _Azione.StepRuoliOrganizzativi.Contains(Integer.Parse(_Item.Value)) Then _
                        _Item.Selected = True
                    Next
                    If _Azione.IDPassoSorgenteDestinatario.HasValue Then ddl_EsecutorePasso.SelectedValue = _Azione.IDPassoSorgenteDestinatario
                    If Not String.IsNullOrEmpty(_Azione.CampoDestinatario) Then txt_CampoDestinatario.ValoreDB = _Azione.CampoDestinatario
                    If Not String.IsNullOrEmpty(_Azione.CampoRuoloOrg) Then txt_CampoRuoloOrg.ValoreDB = _Azione.CampoRuoloOrg
                Catch ex As Exception
                    Throw ex
                Finally
                    DM.Dispose()
                End Try

            End If
        End Sub

        Protected Sub SettaStampa(ByVal _Stampa As Stampa)
            If Me.ListaStampe IsNot Nothing Then
                Dim _index As Integer = Me.ListaStampe.FindIndex(Function(_Sta) _Sta.ID = _Stampa.ID)
                If _index > -1 Then
                    _Stampa.Sicurezza.Visualizza = Me.ListaStampe(_index).Sicurezza.Visualizza
                    _Stampa.Sicurezza.GenerazioneAutomatica = Me.ListaStampe(_index).Sicurezza.GenerazioneAutomatica
                    _Stampa.Sicurezza.GenerazioneManuale = Me.ListaStampe(_index).Sicurezza.GenerazioneManuale
                End If
            End If
        End Sub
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

                Return Nothing
            End Get
            Set(ByVal value As Object)

            End Set
        End Property


#End Region

        Private Sub BindaSezioni()
            gv_Sezioni.DataSource = Me.ListaSezioni
            gv_Sezioni.DataBind()
        End Sub
        Private Sub BindaStampe()
            gv_Stampe.DataSource = Me.ListaStampe
            gv_Stampe.DataBind()
        End Sub


        Public Property Passo() As SAApplication.Oggetti.EntitaWorkFlow.Passo Implements IControlloPasso.Passo
            Get
                Return _Passo
            End Get
            Set(ByVal value As SAApplication.Oggetti.EntitaWorkFlow.Passo)

                _Passo = value
            End Set
        End Property

        Public Sub Salva(ByVal DM As DataManager) Implements IControlloPasso.Salva
            Dim _Passo As Azione = Me.Passo
            _Passo.SalvataggioTotale = True
            Dim isConferma As Boolean = (TryCast(_Passo, Conferma) IsNot Nothing)
            GestioneOgetti.ScriviProprieta(_Passo, "Documento.ID", _IDModelloDocumento_Hidden.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Descrizione", txt_Descrizione.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "StepNecessario", chk_Necessario.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Automatico", chk_automatico.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Visibile", chk_Visibile.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "DocumentoEsistente", chk_DocEsistente.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "TempoMassimo", txt_Giorni.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "MetodoProcedura", txt_MetodoProcedura.ValoreDB)
            Dim stringaRuoli As String = LSB_RuoliOrganizzativo.ValoreDB
            For Each IDRuolo As String In stringaRuoli.Split(",")
                If Not String.IsNullOrEmpty(IDRuolo) Then
                    _Passo.StepRuoliOrganizzativi.Add(Integer.Parse(IDRuolo))
                End If
            Next
            GestioneOgetti.ScriviProprieta(_Passo, "DestinatarioAperto", Chk_DestinatarioAperto.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "IDPassoSorgenteDestinatario", ddl_EsecutorePasso.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "CampoDestinatario", txt_CampoDestinatario.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "CampoRuoloOrg", txt_CampoRuoloOrg.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "IDStatoDocumentoSi", ddl_StatiSi.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "IniziaNumerazioneSi", chk_IniziaNumerazioneSi.ValoreDB)

            If isConferma Then
                GestioneOgetti.ScriviProprieta(_Passo, "IDStatoDocumentoNo", ddl_StatiNo.ValoreDB)
                GestioneOgetti.ScriviProprieta(_Passo, "IniziaNumerazioneNo", chk_IniziaNumerazioneNo.ValoreDB)
                GestioneOgetti.ScriviProprieta(_Passo, "TestoBottoneNo", txt_PulsanteNo.ValoreDB)
                GestioneOgetti.ScriviProprieta(_Passo, "TestoBottoneSi", txt_PulsanteSi.ValoreDB)
            End If
            GestioneOgetti.ScriviProprieta(_Passo, "Annullabile", chk_PulsanteAnnulla.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "RimandaInVerifica", chk_PulsanteIndietro.ValoreDB)
            _Passo.Stampe = Me.ListaStampe
            _Passo.Sezioni = Me.ListaSezioni
            GestioneOgetti.ScriviProprieta(_Passo, "InvioMassivo", chk_InvioMassivo.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Sicurezza.Modifica", Not chk_SolaLettura.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Fasc_Visualizza", chk_VisualizzaFasc.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Fasc_Modifica", chk_ModificaFasc.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Fasc_MostraPulsanti", chk_InserisciFasc.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Fasc_ProteggiVecchi", chk_ProteggiVecchiFasc.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Fasc_SoloGenerati", chk_SoloGenerati.ValoreDB)
            _Passo = PassoController.Aggiorna(DM, _Passo)
        End Sub

        Public Property IdentitaCorrente() As SAApplication.Oggetti.Utente Implements IControlloPasso.IdentitaCorrente
            Get
                Return (Me._IdentitaCorrente)
            End Get
            Set(ByVal Value As Utente)
                Me._IdentitaCorrente = Value
            End Set
        End Property

        Protected Sub OnCheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
            Dim _Gv As GridView = StrumentiControllo.GetParent(_row, GetType(GridView))
            Select Case _Gv.ID.ToLower
                Case "gv_Sezioni".ToLower
                    Dim _Lista As List(Of Sezione) = Me.ListaSezioni
                    Dim _IDSez As Integer = Integer.Parse(DirectCast(_row.FindControl("HF_IdSezione"), GeHidden).ValoreDB)
                    Dim _index As Integer = _Lista.FindIndex(Function(_Sezione) _Sezione.ID = _IDSez)
                    GestioneOgetti.ScriviProprieta(_Lista(_index), DirectCast(sender, GeCheckBox).CampoDB, DirectCast(sender, GeCheckBox).ValoreDB)
                    Me.ListaSezioni = _Lista
                Case "gv_Stampe".ToLower
                    Dim _Lista As List(Of Stampa) = Me.ListaStampe
                    Dim _IDStamp As Integer = Integer.Parse(DirectCast(_row.FindControl("HF_IdStampa"), GeHidden).ValoreDB)
                    Dim _index As Integer = _Lista.FindIndex(Function(_Stamp) _Stamp.ID = _IDStamp)
                    GestioneOgetti.ScriviProprieta(_Lista(_index), DirectCast(sender, GeCheckBox).CampoDB, DirectCast(sender, GeCheckBox).ValoreDB)
                    Me.ListaStampe = _Lista
            End Select
            
        End Sub

        Private Sub _IDModelloDocumento_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles _IDModelloDocumento.TextChanged
            If Not String.IsNullOrEmpty(_IDModelloDocumento.Text) AndAlso IsNumeric(_IDModelloDocumento_Hidden.Value) Then
                Dim DM As New SAApplication.DataManager
                Try
                    Dim _Modello As ModelloDocumento = ModelloDocumentoController.getOggetto(DM, Integer.Parse(_IDModelloDocumento_Hidden.Value))
                    Me.ListaSezioni = _Modello.Sezioni
                    gv_Sezioni.PageIndex = 0
                    BindaSezioni()
                    Me.ListaStampe = StampaController.GetStampeDocumento(_Modello.ID)
                    BindaStampe()
                    txt_CampoDestinatario.ValoreDB = ""
                    txt_CampoRuoloOrg.ValoreDB = ""
                    'ddl_CampoDestinatario.Items.Add(New ListItem(""))
                    'ddl_CampoRuoloOrg.Items.Add(New ListItem(""))
                    'For Each _Prop As PropertyInfo In _Modello.ListaProprieta
                    '    ddl_CampoDestinatario.Items.Add(New ListItem(_Prop.Name))
                    '    ddl_CampoRuoloOrg.Items.Add(New ListItem(_Prop.Name))
                    'Next
                    _Modello.StatiDocumento = TipoGenericoController.GetListaStati(_Modello.ID)
                    StrumentiControllo.RiempiListe(ddl_StatiSi.Items, _Modello.StatiDocumento.ToArray, "ID", "Stato", True)
                    If _Passo.IdTipoStep = SAApplication.Oggetti.EntitaWorkFlow.Passo.TipiPasso.Conferma Then
                        StrumentiControllo.RiempiListe(ddl_StatiNo.Items, _Modello.StatiDocumento.ToArray, "ID", "DescrizioneTipo", True)
                    End If
                    Me.ListaStampe = StampaController.GetStampeDocumento(_Modello.ID)
                    BindaStampe()
                Catch ex As Exception
                Finally
                    DM.Dispose()
                End Try

            End If
        End Sub

        Private Sub gv_Sezioni_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Sezioni.PageIndexChanging
            gv_Sezioni.PageIndex = e.NewPageIndex
            BindaSezioni()
        End Sub
    End Class
End Namespace