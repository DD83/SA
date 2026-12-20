Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.DataUtility.Serializzazione
Imports System.Data.SqlClient
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Pratiche

Partial Public Class ProForma
    Inherits ControlloDocumentoBase
    Const AltezzaCarattere As Integer = 14

    Private Property ProForma() As SAApplication.Oggetti.Documenti.Proforma
        Get
            Return ViewState("_ProForma")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Documenti.Proforma)
            ViewState("_ProForma") = Value
        End Set
    End Property

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.ProFormaController,SAApplication, Version=1.0.0.0"
        End Get
    End Property
    Public Property ListaInformazioniAggiuntive() As List(Of Tariffario)
        Get
            Return LeggiDatiTemporanei(ViewState("IdListaInformazioniAggiuntive"))
        End Get
        Set(ByVal Value As List(Of Tariffario))
            ViewState("IdListaInformazioniAggiuntive") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    'Public Property ListaImportiProforme() As List(Of Tariffario)
    '    Get
    '        Return LeggiDatiTemporanei(ViewState("IdListaImportiProforme"))
    '    End Get
    '    Set(ByVal Value As List(Of Tariffario))
    '        ViewState("IdListaImportiProforme") = SalvaDatiTemporanei(Value)
    '    End Set
    'End Property
    'Public Property listaImportiLiquidati() As List(Of ImportoLiquidato)
    '    Get
    '        Return LeggiDatiTemporanei(ViewState("idlistaImportiLiquidati"))
    '    End Get
    '    Set(ByVal Value As List(Of ImportoLiquidato))
    '        ViewState("idlistaImportiLiquidati") = SalvaDatiTemporanei(Value)
    '    End Set
    'End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Me.ProForma = Me.Documento
            Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma


            Dim IntestazioneDocumento1 As IntestazioneDocumento = DirectCast(Me.Parent.Parent.Parent.FindControl("intestazionedocumento1"), IntestazioneDocumento)
            Dim lbl_anno As GeLabel = DirectCast(IntestazioneDocumento1.FindControl("lbl_anno"), GeLabel)
            Dim txt_anno As GeTextBox = DirectCast(IntestazioneDocumento1.FindControl("txt_anno"), GeTextBox)
            lbl_anno.Visible = False
            txt_anno.Visible = False
            Dim Dm As New SAApplication.DataManager()

            StrumentiControllo.RiempiListe(ddl_Banca.Items, ContoCorrenteController.GetListaContiCorrenti().ToArray, "iban", "Descrizione", True)
            'StrumentiControllo.RiempiListe(ddl_Banca.Items, Dm.GetDataTable("Select iban,descrizione from conticorrenti order by predefinito desc"), True)



            Try

                If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                    ' Me.Documento = ProFormaController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                    _ProForma = Me.Documento
                    cmd_Inserisci.Visible = False
                Else
                    _ProForma = Me.Documento
                    If Not String.IsNullOrEmpty(Request.QueryString("IdDatiDocPratica")) Then _ProForma.Pratica.ID = Request.QueryString("IdDatiDocPratica")
                End If

                cmd_SavaInBozza.Visible = Not cmd_Inserisci.Visible

                If _ProForma.Pratica.ID.HasValue Then
                    SetVisibilita(Me, True)

                    _ProForma.Pratica = PraticaController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _ProForma.Pratica.ID)

                    StrumentiControllo.RiempiListe(rbl_TipoIncidente.Items, TariffarioController.GetTariffari(Tariffario.Tipologie.TipoIncidente).ToArray, "IDTipoTariffario", "TipoTariffario.Nome", False, True)
                    If _ProForma.Pratica.IDTipoTariffarioTipoIncidente.HasValue Then rbl_TipoIncidente.SelectedValue = _ProForma.Pratica.IDTipoTariffarioTipoIncidente

                    Dim _InformazioniAggiuntive As List(Of Tariffario) = TariffarioController.GetTariffari(_ProForma.Pratica.ID, Tariffario.Tipologie.Pratica)
                    Me.ListaInformazioniAggiuntive = _InformazioniAggiuntive
                    GeGridViewInformazioniAggiuntive.DataSource = _InformazioniAggiuntive
                    GeGridViewInformazioniAggiuntive.DataBind()

                    GestioneVeicoliProForma.IDPratica = _ProForma.Pratica.ID
                    GestioneVeicoliProForma.DataSinistro = If(_ProForma.Pratica.DataCreazione, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))

                    Dim _ImportiProForme As List(Of Tariffario) = TariffarioController.GetTariffari(_ProForma.ID, Tariffario.Tipologie.Proforma)

                    'Calcolo le tariffe della proforma
                    If Not _ProForma.ID.HasValue Then
                        Dim Importoroforma As Decimal = TariffarioController.GetTariffaProforma(_ProForma.Pratica.ID, _ProForma.DataDocumento)
                        _ImportiProForme.Find(Function(t) t.TipoTariffario.Codice.ToLower = "imp").Valore = Importoroforma
                    End If

                    _ProForma.Tariffari = _ImportiProForme
                    dg_ImportiProForme.DataSource = _ImportiProForme
                    dg_ImportiProForme.DataBind()

                    Dim _ImportiLiquidati As List(Of ImportoLiquidato)
                    If _ProForma.ID.HasValue AndAlso _ProForma.ID > 0 Then
                        _ImportiLiquidati = ImportoLiquidatoController.GetImportiLiquidatiProForma(_ProForma.ID, Nothing)
                    Else
                        _ImportiLiquidati = ImportoLiquidatoController.GetImportiLiquidatiProForma(Nothing, _ProForma.Pratica.ID)
                    End If
                    _ProForma.Importi = _ImportiLiquidati
                    dg_Liquidazione.DataSource = _ImportiLiquidati
                    dg_Liquidazione.DataBind()

                    StrumentiControllo.RiempiListe(ddl_TipoPagamento.Items, TipoGenericoController.GetTipiPagamenti(Dm).ToArray, "ID", "DescrizioneTipo", False, True)
                    If _ProForma.TipoPagamento.ID.HasValue Then ddl_TipoPagamento.SelectedValue = _ProForma.TipoPagamento.ID

                    txt_RiferimentoPagamento.Text = _ProForma.RiferimentoPagamento
                    Ltr_IBAN.Text = _ProForma.IBAN
                    ddl_Banca.SelectedValue = _ProForma.IBAN

                    'If _ProForma.Pratica.DataRicezioneAttestazioneServizio.HasValue Then Txt_DataRicezioneAttestazioneServizio.Text = _ProForma.Pratica.DataRicezioneAttestazioneServizio
                    'If _ProForma.Pratica.DataRichiestaAttestazioneServizio.HasValue Then Txt_DataRichiestaAttestazioneServizio.Text = _ProForma.Pratica.DataRichiestaAttestazioneServizio
                    'chk_InterventoComplesso.Checked = (_ProForma.Pratica.InterventoComplesso.HasValue AndAlso _ProForma.Pratica.InterventoComplesso)
                    chk_EscludiRichiestaVerbale.ValoreDB = _ProForma.Pratica.EscludiRichiestaVerbale
                    'Tb_InterventoComplesso.Visible = Me.IdentitaCorrente.CodRuolo = "Amm"
                    cmd_InviaProformaViaPec.Visible = Me.IdentitaCorrente.CodRuolo = "Amm" 'Tolto su richiesta di Pamela AndAlso Not ProFormaController.AccodataViaPec(_ProForma.ID)

                    cmd_GeneraIterLiquidativo.Visible = (Me.IdentitaCorrente.CodRuolo = "Amm" OrElse Me.IdentitaCorrente.CodRuolo = "Mark") AndAlso Not ProFormaController.InseritaInIterLiquidativo(_ProForma.ID) AndAlso Not _ProForma.CodiceStatoDocumento = "3"
                    Dim fun As New Funzione
                    Try
                        fun = FunzioneController.getOggetto(Dm, "DelPro", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                    Catch ex As Exception

                    End Try


                    If (_ProForma.CodiceStatoDocumento = "3" AndAlso Not fun.Sicurezza.Visualizza) Then
                        'Me.Sicurezza.Modifica = False
                        cmd_Inserisci.Visible = False
                        ' cmd_SavaInBozza.Visible = False
                        'cmd_EliminaProforma.Visible = False
                    Else
                        If _ProForma Is Nothing OrElse Not _ProForma.ID.HasValue Then
                            cmd_stampa.Visible = False
                        End If
                        Me.Sicurezza.Modifica = True
                    End If


                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _ProForma.Pratica.ID)

                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

                    If _ProForma.ID.HasValue Then

                        Dim _i As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.getOggetto(Dm, Nothing, _ProForma.Pratica.ID, _ProForma.ID)
                        If _i IsNot Nothing Then

                            For Each _a As AzioneIterLiquidativo In _i.Azioni.FindAll(Function(f) f.Modello.CodiceModello IsNot Nothing AndAlso f.Modello.CodiceModello.ToUpper <> "E011" AndAlso ((f.Modello.Entrata.HasValue AndAlso f.Modello.Entrata) OrElse (f.InIngresso.HasValue AndAlso f.InIngresso)))
                                Dim _e As New ElementoFascicolo
                                For Each _r As Risorsa In _a.Risorse
                                    _e.Risorsa = _r
                                    _e.Descrizione = _a.Attività
                                    _e.DataCreazione = _a.DataCreazione
                                    _Elementi.Add(_e)
                                Next
                            Next

                            fun = Nothing
                            Try
                                fun = FunzioneController.getOggetto(Dm, "GestIterLiq", Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                            Catch ex As Exception
                            End Try
                            If fun IsNot Nothing AndAlso fun.Sicurezza.Visualizza Then
                                lnk_Iter.Visible = True
                                lnk_Iter.NavigateUrl = "~/default.aspx?CodFun=GestIterLiq&Id=" & _i.ID
                            End If

                        End If
                    End If

                    gv_ListaAllegati.DataSource = _Elementi.OrderByDescending(Function(f) f.DataCreazione)
                    gv_ListaAllegati.DataBind()
                Else
                    SetVisibilita(Me, False)
                    Me.Testata.Visible = False
                End If


                Me.ProForma = _ProForma
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        Else
            Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma
        End If

        If ProForma IsNot Nothing Then Me.Documento = ProForma

        Me.Documento.ModelloDocumento.Sezioni.Single(Function(sez) sez.Codice = "ImpLiqui").Sicurezza.Visualizza = Not cmd_Inserisci.Visible

        cmd_eliminastima.Visible = False
        cmd_InviaProformaViaPec.Visible = False
        cmd_GeneraIterLiquidativo.Visible = False
        cmd_stampaFattura.Visible = True
        cmd_stampaStima.Visible = False
    End Sub


    Private Sub cmd_cerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_cerca.Click

        Dim IdDatiDocPratica As Integer? = PraticaController.GetIdDaNumero(txt_pratica.Text.Trim)

        If Not IdDatiDocPratica.HasValue Then
            Me.ManagerErrori.Errori.Push(New Errore("Dato assente", "Documento Pratica non trovato", Errore.Severity.Info))
            Me.MostraErrore()
        Else
            Dim _p As SAApplication.Oggetti.Documenti.Pratica = Nothing
            Dim Dm As New SAApplication.DataManager()
            Try
                _p = PraticaController.GetOggetto(Dm, Me.IdentitaCorrente.ID, IdDatiDocPratica)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try

            If _p IsNot Nothing Then
                If _p.Stato <> "Chiusa" Then
                    Me.ManagerErrori.Errori.Push(New Errore("Dato incongruente", "Pratica non chiusa", Errore.Severity.Info))
                    Me.MostraErrore()
                ElseIf _p.IDProforma.HasValue Then
                    Me.ManagerErrori.Errori.Push(New Errore("Dato incongruente", "Pratica già legata ad una Proforma", Errore.Severity.Info))
                    Me.MostraErrore()
                Else
                    Dim q As New QueryString(Me.Page)
                    q.SetParameter("IdDatiDocPratica", IdDatiDocPratica)
                    Response.Redirect(q.All)
                End If
            End If
        End If

    End Sub



    Private Sub GeGridViewInformazioniAggiuntive_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GeGridViewInformazioniAggiuntive.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow

                Dim Tp As Tariffario = DirectCast(e.Row.DataItem, Tariffario)

                Dim chk_Tariffario_Valore As GeCheckBox = DirectCast(e.Row.FindControl("chk_Tariffario_Valore"), GeCheckBox)
                Dim txt_Tariffario_Valore As GeTextBox = DirectCast(e.Row.FindControl("txt_Tariffario_Valore"), GeTextBox)

                e.Row.Visible = Not Tp.TipoTariffario.Codice = "DM460"

                txt_Tariffario_Valore.ValoreDB = Tp.Valore
                chk_Tariffario_Valore.ValoreDB = (Tp.Valore > 0)
                txt_Tariffario_Valore.Visible = Tp.TipoTariffario.Numerico
                chk_Tariffario_Valore.Visible = Not txt_Tariffario_Valore.Visible

        End Select
    End Sub

    Protected Sub ValueChangedDG(ByVal sender As Object, ByVal e As EventArgs)
        Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma


        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Try
            Dim _dg As GridView = CType(sender.Parent.parent.parent.parent, GridView)
            Dim _DgItemIndex As Integer = CType(sender.Parent.parent, GridViewRow).RowIndex

            Select Case _dg.ID.ToLower
                Case "dg_ImportiProForme".ToLower
                    Dim _ImportiProForme As List(Of Tariffario) = _ProForma.Tariffari

                    If IsNumeric(TryCast(sender, GeTextBox).Text) Then
                        _ImportiProForme(_DgItemIndex).Valore = CDec(DirectCast(sender, GeTextBox).Text)
                    Else
                        _ImportiProForme(_DgItemIndex).Valore = Nothing
                    End If
                    _ProForma.Tariffari = _ImportiProForme

                    Dim Ltr_totale As GeLiteral = DirectCast(_dg.FooterRow.FindControl("Ltr_totale"), GeLiteral)
                    Ltr_totale.Text = _ImportiProForme.Sum(Function(cc) cc.Valore)

                Case "dg_Liquidazione".ToLower

                    Dim _ImportiLiquidati As List(Of ImportoLiquidato) = _ProForma.Importi

                    GestioneOgetti.ScriviProprieta(_ImportiLiquidati(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
                    If _control.CampoDB.ToLower = "Veicolo.ID".ToLower Then
                        Dim i As Veicolo = _ImportiLiquidati.Find(Function(f) f.Veicolo.ID = _control.ValoreDB).Veicolo
                        GestioneOgetti.ScriviProprieta(_ImportiLiquidati(_DgItemIndex), "Veicolo.id", i.ID)
                        GestioneOgetti.ScriviProprieta(_ImportiLiquidati(_DgItemIndex), "Veicolo.Assicurazione.id", i.Assicurazione.ID)

                    End If
                    _ProForma.Importi = _ImportiLiquidati

                    Dim Ltr_totale As GeLiteral = DirectCast(_dg.FooterRow.FindControl("Ltr_totale"), GeLiteral)
                    Ltr_totale.Text = _ImportiLiquidati.Sum(Function(cc) cc.ImportoLiquidato)

                Case "GeGridViewInformazioniAggiuntive".ToLower
                    Dim _InformazioniAggiuntive As List(Of Tariffario) = Me.ListaInformazioniAggiuntive

                    Select Case DirectCast(_control, Control).ID
                        Case "chk_Tariffario_Valore".ToLower
                            GestioneOgetti.ScriviProprieta(_InformazioniAggiuntive(_DgItemIndex), _control.CampoDB, Varie.CBoolean(_control.ValoreDB).ToBit)
                        Case Else
                            GestioneOgetti.ScriviProprieta(_InformazioniAggiuntive(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
                    End Select
                    Me.ListaInformazioniAggiuntive = _InformazioniAggiuntive

            End Select

        Catch ex As Exception
        End Try
        Me.ProForma = _ProForma
    End Sub

#Region "Pagamenti"


    Protected Sub AggiungiPagamento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma

        Dim _ImportiLiquidati As List(Of ImportoLiquidato) = _ProForma.Importi
        Dim _ImportoLiquidato As New ImportoLiquidato

        _ImportoLiquidato.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _ImportoLiquidato.IdUtente = IdentitaCorrente.ID
        _ImportoLiquidato.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _ImportoLiquidato.IdUtenteCreazione = IdentitaCorrente.ID

        _ImportiLiquidati.Add(_ImportoLiquidato)

        _ProForma.Importi = _ImportiLiquidati

        dg_Liquidazione.DataSource = _ImportiLiquidati
        dg_Liquidazione.DataBind()

        Me.ProForma = _ProForma
    End Sub

    Protected Sub RimuoviPagamento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma

        Dim _DgItem As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))

        Dim _ImportiLiquidati As List(Of ImportoLiquidato) = _ProForma.Importi
        Dim _ImportoLiquidato As ImportoLiquidato = _ImportiLiquidati(_DgItem.RowIndex)

        If _ImportoLiquidato.ID.HasValue Then
            _ImportoLiquidato.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _ImportoLiquidato.IdUtenteCancellazione = IdentitaCorrente.ID
        Else
            _ImportiLiquidati.Remove(_ImportoLiquidato)
        End If

        _ProForma.Importi = _ImportiLiquidati

        dg_Liquidazione.DataSource = _ImportiLiquidati
        dg_Liquidazione.DataBind()
        Me.ProForma = _ProForma
    End Sub
#End Region

#Region "veicoli"
    Private Sub GestioneVeicoliProForma_EliminaVeicolo(ByVal _VeicoloEliminato As SAApplication.Oggetti.Documenti.Componenti.Veicolo) Handles GestioneVeicoliProForma.EliminaVeicolo
        Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma
        If Me.ManagerErrori.Errori.Count > 0 Then
            MostraErrore()
            Exit Sub
        End If
        Dim _ListaVeicoli As IEnumerable(Of Veicolo) = From _veicolo In GestioneVeicoliProForma.ListaVeicoli Where _veicolo.IDAssicurazione = _VeicoloEliminato.IDAssicurazione And _veicolo.DataCancellazione Is Nothing
        If _ListaVeicoli.Count < 1 Then
            Dim _ImportiLiquidati As List(Of ImportoLiquidato) = _ProForma.Importi

            For Each _ImportoLiquidato As ImportoLiquidato In _ImportiLiquidati.FindAll(Function(f) f.Veicolo.ID = _VeicoloEliminato.ID)
                If _ImportoLiquidato.ID.HasValue Then
                    _ImportoLiquidato.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _ImportoLiquidato.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
                Else
                    _ImportiLiquidati.Remove(_ImportoLiquidato)
                End If
            Next
            _ProForma.Importi = _ImportiLiquidati
            dg_Liquidazione.DataSource = _ImportiLiquidati
            dg_Liquidazione.DataBind()
        End If
        Me.ProForma = _ProForma
    End Sub
    Private Sub GestioneVeicoliProForma_ModificaVeicolo(ByVal _VeicoloModificato As SAApplication.Oggetti.Documenti.Componenti.Veicolo) Handles GestioneVeicoliProForma.ModificaVeicolo
        Dim _ProForma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma
        Dim _ImportiLiquidati As List(Of ImportoLiquidato) = _ProForma.Importi

        If _VeicoloModificato.IDAssicurazione.HasValue Then
            Dim ListaVeic As IEnumerable(Of Veicolo) = From _veicolo In GestioneVeicoliProForma.ListaVeicoli _
                                          Where Not (From _ImportoLiquidato In _ImportiLiquidati _
                                                    Select _ImportoLiquidato.Veicolo.ID).Contains(_veicolo.ID) _
                                                    Select _veicolo
            For Each _veic As Veicolo In ListaVeic
                Dim _ImportoLiquidato As New ImportoLiquidato
                _ImportoLiquidato.Veicolo = _veic
                _ImportiLiquidati.Add(_ImportoLiquidato)
            Next

            Dim ListaImp As IEnumerable(Of ImportoLiquidato) = From _ImportoLiquidato In _ImportiLiquidati _
                                         Where Not (From _veicolo In GestioneVeicoliProForma.ListaVeicoli _
                                                   Select _veicolo.ID).Contains(_ImportoLiquidato.Veicolo.ID) _
                                                   Select _ImportoLiquidato
            If _ImportiLiquidati.Count > 0 AndAlso ListaImp.Count > 0 Then
                Dim _ImportoLiquidato As ImportoLiquidato = ListaImp(0)
                Dim index As Integer = _ImportiLiquidati.IndexOf(_ImportoLiquidato)
                If _ImportiLiquidati(index).ID.HasValue Then
                    _ImportiLiquidati(index).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _ImportiLiquidati(index).IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
                Else
                    _ImportiLiquidati.Remove(_ImportoLiquidato)
                End If
            End If
            _ProForma.Importi = _ImportiLiquidati
            dg_Liquidazione.DataSource = _ImportiLiquidati
            dg_Liquidazione.DataBind()
        End If
        Me.ProForma = _ProForma
    End Sub

#End Region

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)

        Dim _proforma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma

        MyBase.Salva(DM, _SalvaInBozza)

        If ManagerErrori.InErrore Then
            Me.MostraErrore()
            Return
        End If


        _proforma = Me.Documento
        _proforma.ID = Me.IDDatiDocumento

        _proforma.IDUtente = Me.IdentitaCorrente.ID
        _proforma.Pratica.IDUtente = Me.IdentitaCorrente.ID

        'GestioneOgetti.ScriviProprieta(_proforma, "Tariffari", Me.ListaImportiProforme)
        'GestioneOgetti.ScriviProprieta(_proforma, "Importi", Me.listaImportiLiquidati)
        GestioneOgetti.ScriviProprieta(_proforma, "Pratica.IDTipoTariffarioTipoIncidente", rbl_TipoIncidente.SelectedValue)
        GestioneOgetti.ScriviProprieta(_proforma, "Pratica.FornitoriIntervenuti", New List(Of Fornitore))
        GestioneOgetti.ScriviProprieta(_proforma, "Pratica.Veicoli", GestioneVeicoliProForma.ListaVeicoli)
        GestioneOgetti.ScriviProprieta(_proforma, "Pratica.Tariffari", Me.ListaInformazioniAggiuntive)

        'GestioneOgetti.ScriviProprieta(_proforma, "Pratica.InterventoComplesso", chk_InterventoComplesso.ValoreDB)
        GestioneOgetti.ScriviProprieta(_proforma, "Pratica.EscludiRichiestaVerbale", chk_EscludiRichiestaVerbale.ValoreDB)
        'GestioneOgetti.ScriviProprieta(_proforma, "Pratica.DataRichiestaAttestazioneServizio", Txt_DataRichiestaAttestazioneServizio.ValoreDB)
        'GestioneOgetti.ScriviProprieta(_proforma, "Pratica.DataRicezioneAttestazioneServizio", Txt_DataRicezioneAttestazioneServizio.ValoreDB)


        If ddl_TipoPagamento.Items.Count > 0 AndAlso ddl_TipoPagamento.SelectedValue <> "" Then
            GestioneOgetti.ScriviProprieta(_proforma, "TipoPagamento.ID", ddl_TipoPagamento.SelectedValue)
        End If
        GestioneOgetti.ScriviProprieta(_proforma, "IBAN", ddl_Banca.SelectedValue)
        GestioneOgetti.ScriviProprieta(_proforma, "Banca", ddl_Banca.SelectedItem.Text)
        GestioneOgetti.ScriviProprieta(_proforma, "RiferimentoPagamento", txt_RiferimentoPagamento.Text)


        Dim TotLiquidati As Decimal = (From Imp In _proforma.Importi _
                        Where Not Imp.Cancellato And Imp.DataLiquidazione.HasValue _
                        Select Imp.ImportoLiquidato).Sum()

        Dim TotaleProforma As Decimal = _proforma.Tariffari.Sum(Function(Importo) Importo.Valore)
        GestioneOgetti.ScriviProprieta(_proforma, "ImportoTotale", TotaleProforma)
        If TotLiquidati < 1 Then
            _proforma.IDStato = ModelloDocumentoController.getStato(Me.Documento.ModelloDocumento.ID, "1")
        ElseIf _proforma.ImportoTotale = TotLiquidati Then
            _proforma.IDStato = ModelloDocumentoController.getStato(Me.Documento.ModelloDocumento.ID, "3")
        ElseIf TotLiquidati > 0 And _proforma.ImportoTotale > TotLiquidati Then
            _proforma.IDStato = ModelloDocumentoController.getStato(Me.Documento.ModelloDocumento.ID, "2")
        Else
            Me.ManagerErrori.Errori.Push(New Errore(Resources.Common.ltl_ErroreDatiInseriti, Resources.Common.ltl_ErroreImportiLiquidatiMaggiori, Errore.Severity.Info))
            MostraErrore()
            Return
        End If


        _proforma = ProFormaController.Aggiorna(DM, _proforma)

        Me.ProForma = _proforma
        Me.Documento = _proforma

    End Sub

    Private Sub dg_Liquidazione_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Liquidazione.RowDataBound
        Dim _proforma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim _impLiq As ImportoLiquidato = DirectCast(e.Row.DataItem, ImportoLiquidato)

                If _impLiq.Cancellato Then
                    e.Row.Visible = False
                Else
                    Dim ddl_Veicolo As GeDropDownList = DirectCast(e.Row.FindControl("ddl_Veicolo"), GeDropDownList)
                    Dim il As List(Of ImportoLiquidato) = dg_Liquidazione.DataSource
                    Dim assi As New List(Of Veicolo)
                    For Each i As ImportoLiquidato In il
                        Dim importo As ImportoLiquidato = i
                        If Not importo.Veicolo Is Nothing AndAlso importo.Veicolo.ID.HasValue AndAlso assi.Find(Function(a) a.ID = importo.Veicolo.ID) Is Nothing Then
                            assi.Add(importo.Veicolo)
                        End If

                    Next

                    StrumentiControllo.RiempiListe(ddl_Veicolo.Items, assi.ToArray, "ID", "TargaConAssicurazione", True, True)
                    If Not _impLiq.Veicolo Is Nothing AndAlso _impLiq.Veicolo.ID.HasValue Then ddl_Veicolo.SelectedValue = _impLiq.Veicolo.ID

                End If
            Case DataControlRowType.Footer
                Dim Ltr_totale As GeLiteral = DirectCast(e.Row.FindControl("Ltr_totale"), GeLiteral)

                Dim _ImportiLiquidati As List(Of ImportoLiquidato) = _proforma.Importi
                Dim TotaleLiquidato As Decimal = 0
                If IsNumeric(_ImportiLiquidati.Sum(Function(Importo) Importo.ImportoLiquidato)) Then TotaleLiquidato = _ImportiLiquidati.Sum(Function(Importo) Importo.ImportoLiquidato)
                Ltr_totale.Text = TotaleLiquidato

        End Select
        Me.ProForma = _proforma
    End Sub


    Private Sub cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click
        Dim s As New Stampa

        s.FileStampa = "Proforma.rdlc"
        s.Risorsa.NomeFile = "Riepilogo proforma"
        s.Stato = String.Empty 'Il parametro StampaFattura passa nello stato
        MostraStampe(s)

    End Sub
    Private Sub cmd_stampaFattura_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampaFattura.Click
        Dim _stampe As New List(Of Stampa)
        Dim s As Stampa

        s = New Stampa
        s.FileStampa = "LetteraControlloRifiuti.rdlc"
        s.Risorsa.NomeFile = "Lettera Controllo Rifiuti"
        s.Stato = "StampaFattura" 'StampaFattura passa nello stato
        _stampe.Add(s)

        s = New Stampa
        s.FileStampa = "FatturaProforma.rdlc"
        s.Risorsa.NomeFile = "Fattura proforma"
        s.Stato = "StampaFattura" 'StampaFattura passa nello stato
        _stampe.Add(s)

        MostraStampe(_stampe)

    End Sub
    Private Sub cmd_stampaStima_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampaStima.Click
        Dim s As New Stampa

        s.FileStampa = "StimaProforma.rdlc"
        s.Risorsa.NomeFile = "Stima proforma"
        s.Stato = String.Empty 'StampaFattura passa nello stato

        MostraStampe(s)
    End Sub
    Private Sub cmd_stampaFatturaGestore_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampaFatturaGestore.Click
        Dim s As New Stampa

        s.FileStampa = "FatturaGestore.rdlc"
        s.Risorsa.NomeFile = "Fattura Gestore"
        s.Stato = String.Empty 'StampaFattura passa nello stato

        MostraStampe(s)
    End Sub



    Private Sub MostraStampe(ByVal _Stampa As Stampa)
        MostraStampe(New List(Of Stampa)({_Stampa}))
    End Sub
    Private Sub MostraStampe(ByVal _Lista As List(Of Stampa))
        'CType(Me.Page, PaginaBase).Salva(True)
        Dim Script As New StringBuilder
        Dim dm As New DataManager
        dm.BeginTrans()
        Try
            Salva(dm, True)

            _Lista = ProFormaController.Stampa(dm, Me.ProForma, _Lista)

            For Each _stampa As Stampa In _Lista
                Try
                    _stampa.Risorsa.NomeFile = _stampa.Risorsa.NomeFileSenzaEstensione & "_" & Me.Documento.Numero.Trim.Replace("/", "_") & "." & _stampa.Risorsa.Estensione
                Catch ex As Exception
                    _stampa.Risorsa.NomeFile = _stampa.Risorsa.NomeFileSenzaEstensione & "_" & IDDatiDocumento & "." & _stampa.Risorsa.Estensione
                End Try

                'Porcata che serve solo al gruppo Fondiaria
                Dim Fondiaria As Boolean = Me.ProForma.Importi.Exists(Function(i) i.Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing AndAlso i.Veicolo.Assicurazione.GruppoAssicurativo.ID.HasValue AndAlso i.Veicolo.Assicurazione.GruppoAssicurativo.ID = 314 AndAlso i.ImportoLiquidato.HasValue AndAlso i.ImportoLiquidato.Value > 0)

                If _stampa.FileStampa.ToLower = "FatturaProforma.rdlc".ToLower OrElse _
                    _stampa.FileStampa.ToLower = "StimaProforma.rdlc".ToLower OrElse _
                    _stampa.FileStampa.ToLower = "LetteraControlloRifiuti.rdlc".ToLower OrElse _
                    (_stampa.FileStampa.ToLower = "FatturaGestore.rdlc".ToLower AndAlso Fondiaria) Then
                    'l'ultima riga serve solo al gruppo Fondiaria

                    Dim ef As New ElementoFascicolo
                    With ef
                        .Chiave = System.IO.Path.GetFileNameWithoutExtension(_stampa.FileStampa)
                        .Risorsa = _stampa.Risorsa
                        .IDDatiDocumento = Me.ProForma.ID
                        .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                        .Descrizione = _stampa.Risorsa.NomeFile

                        .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                    End With
                    ElementoFascicoloController.Aggiorna(dm, ef)
                End If
                Dim Path As String = Varie.RootApplicazione & _stampa.Risorsa.GetUrl(True)
                Script.AppendLine("PopUp('" & Path & "','" & _stampa.Risorsa.NomeFileSenzaEstensione & "');")
            Next
            dm.CommitTrans()
        Catch ex As Exception
            dm.RollbackTrans()
            Throw
        Finally
            dm.Dispose()
        End Try

        If Script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", Script.ToString, True)

    End Sub


    Public Overrides Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As System.Collections.Generic.List(Of SAApplication.Oggetti.Supporto.Stampa)
        Return Nothing
    End Function


    Private Sub cmd_SavaInBozza_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_SavaInBozza.Click
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub

    Private Sub cmd_Inserisci_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Inserisci.Click
        CType(Me.Page, PaginaBase).Salva(False)
    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        If Me.ProForma IsNot Nothing AndAlso Not Me.ProForma.Pratica.ID.HasValue Then
            SetVisibilita(Me, False)
            Me.Testata.Visible = False
        End If

    End Sub

#Region "Elimina proforma"

    Private Sub cmd_EliminaProforma_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_EliminaProforma.Click
        GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Conferma
        GePopUp1.Messaggio = Resources.Common.ltl_ConfermaEliminaProforma
        GePopUp1.Mostra()

    End Sub
    Public Overrides Sub Elimina(ByVal dm As DataManager)
        Dim _proforma As SAApplication.Oggetti.Documenti.Proforma = Me.ProForma
        MyBase.Elimina(dm)

        If ManagerErrori.InErrore Then
            MostraErrore()
            Return
        End If
        _proforma = Me.Documento

        _proforma.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _proforma.IDUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        '_ProForma.Importi = Me.listaImportiLiquidati
        '_ProForma.Tariffari = Me.ListaImportiProforme


        For Each il As ImportoLiquidato In _proforma.Importi
            il.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            il.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        For Each t As Tariffario In _proforma.Tariffari
            t.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            t.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        _proforma = ProFormaController.Aggiorna(dm, _proforma)

        Dim iter As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.CercaIter(_proforma.Pratica.ID, _proforma.ID)
        If iter.ID.HasValue Then
            iter.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
            IterLiquidativoController.Elimina(dm, iter)
        End If
        Me.ProForma = _proforma
    End Sub
    Private Sub GePopUp1_Si_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GePopUp1.Si_Click
        CType(Me.Page, PaginaBase).Elimina()
    End Sub

#End Region

    Private Sub dg_ImportiProForme_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_ImportiProForme.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim Ltr_totale As GeLiteral = DirectCast(e.Row.FindControl("Ltr_totale"), GeLiteral)

                Dim _ImportiProForme As List(Of Tariffario) = Me.ProForma.Tariffari
                Dim TotaleProforma As Decimal = 0
                If IsNumeric(_ImportiProForme.Sum(Function(Importo) Importo.Valore)) Then TotaleProforma = _ImportiProForme.Sum(Function(Importo) Importo.Valore)
                Ltr_totale.Text = TotaleProforma
        End Select
    End Sub

    Private Sub ddl_Banca_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Banca.SelectedIndexChanged
        Ltr_IBAN.Text = ddl_Banca.SelectedValue
    End Sub

    Private Sub cmd_eliminastima_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_eliminastima.Click

        Dim all As List(Of ElementoFascicolo) = FascicoloController.GetElementi(SicurezzaUtente.IdentitaCorrente.ID, Me.Documento.ID).FindAll(Function(a) a.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato AndAlso a.Descrizione = "Stima proforma ")

        Dim dm As New DataManager
        Try

            For Each allegato As ElementoFascicolo In all
                allegato.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                allegato.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID

                ElementoFascicoloController.Aggiorna(dm, allegato)
            Next
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try

    End Sub
    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim link As GeLabel = DirectCast(e.Row.FindControl("LinkAll"), GeLabel)
                Dim Nota As GeTextBox = DirectCast(e.Row.FindControl("NotaAll"), GeTextBox)
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    If el.ID.HasValue OrElse el.Risorsa IsNot Nothing Then
                        If el.Risorsa.ID.HasValue Then
                            link.Text = "<a href='" & SAApplication.Utility.Varie.RootApplicazione & el.Risorsa.GetUrl(True) & "' target='_blank'>" & el.Risorsa.NomeFileTroncato & "</a>"
                        End If
                    Else
                        If el.Risorsa IsNot Nothing Then link.Text = el.Risorsa.NomeFile
                    End If
                End If

                Dim Ritorni As Integer = Nota.Text.Split(vbCrLf).Length - 1
                Dim altezza As Integer = CInt(((Nota.Text.Length + 20) / Nota.Columns) + 0.5) * AltezzaCarattere
                If altezza < AltezzaCarattere Then altezza = AltezzaCarattere
                altezza += Ritorni * AltezzaCarattere
                Nota.Height = altezza
        End Select
    End Sub

    Private Sub SetVisibilita(ByVal _Parent As Control, ByVal _Visibile As Boolean)
        For Each _Control As Control In _Parent.Controls
            If TypeOf _Control Is GeSezione Then
                _Control.Visible = If(Not String.IsNullOrEmpty(DirectCast(_Control, GeSezione).CodiceSezione) AndAlso DirectCast(_Control, GeSezione).CodiceSezione = "RICERCA", Not _Visibile, _Visibile)
            Else
                SetVisibilita(_Control, _Visibile)
            End If
        Next
    End Sub
    Protected Sub SetNow(ByVal sender As Object, ByVal e As EventArgs)
        Dim _btn As GeLinkButton = DirectCast(sender, GeLinkButton)
        Dim _txt As GeTextBox = DirectCast(_btn.Parent.FindControl(_btn.CommandArgument), GeTextBox)
        _txt.ValoreDB = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy HH:mm:ss")
    End Sub

    Private Sub cmd_InviaProformaViaPec_Click(sender As Object, e As System.EventArgs) Handles cmd_InviaProformaViaPec.Click
        CType(Me.Page, PaginaBase).Salva(True)
        '    Response.Redirect("~/default.aspx?codfun=InvPFPec&IdDatiDoc=" & Me.ProForma.ID)


        Dim dm As New SAApplication.DataManager
        Try
            dm.BeginTrans()

            Dim DTProforme As DataTable = dm.GetDataTable("Select * from ProformeViaPEC where 1=2")

            Dim ResponsabileCivilePresente As Boolean = False
            If Me.ProForma.Pratica.Veicoli.FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso (Not f.InParcheggio.HasValue OrElse Not f.InParcheggio) AndAlso f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile).Count > 0 Then
                ResponsabileCivilePresente = True
            End If


            For Each v As Veicolo In Me.ProForma.Pratica.Veicoli.FindAll(Function(f) _
                                                                           Not f.DataCancellazione.HasValue _
                                                                           AndAlso (Not f.InParcheggio.HasValue OrElse Not f.InParcheggio) _
                                                                           AndAlso ( _
                                                                                    (f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile) _
                                                                                    OrElse Not ResponsabileCivilePresente _
                                                                                    ) _
                                                                           AndAlso Not f.Assicurazione.GruppoAssicurativo.Persona.Denominazione = "GRUPPO GENERALI" _
                                                                           AndAlso (Not f.CONSAP.HasValue OrElse Not f.CONSAP) _
                                                                        )



                Dim EmailPEC As Contatto = v.Assicurazione.Persona.Contatti.Find(Function(f) Not f.Cancellato And f.TipoContatto.Codice = "PEC" And f.Predefinito)

                If EmailPEC Is Nothing Then
                    Throw New GretaEasyEccezione("Pec non censita per la compagnia assicurativa: " & v.Assicurazione.Persona.Denominazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                    Return
                End If

                Dim dr As DataRow = DTProforme.NewRow
                dr("IdAssicurazione") = v.Assicurazione.ID
                dr("IdUtenteInserimento") = Me.IdentitaCorrente.ID
                dr("DataInserimento") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                dr("idveicolo") = v.ID
                dr("IdDatiDocProforma") = Me.ProForma.ID


                DTProforme.Rows.Add(dr)
                dm.UpdateDataRow(dr, "Select * from ProformeViaPEC where 1=2")

                Dim IDProformaViaPEC As Integer = dm.ExScalarSql("select @@identity")

                Dim _CodiceModello As String = "MOD1"

                Dim _AzioneIter As AzioneIterLiquidativo
                Dim _Parametri As New Hashtable
                _Parametri.Add("[DataProforma]", Me.ProForma.DataDocumento)
                _Parametri.Add("[NumeroProforma]", Me.ProForma.Numero)
                _Parametri.Add("[AnnoProforma]", Me.ProForma.Anno)

                _AzioneIter = AzioneIterLiquidativoController.InserisciSuIter(dm, Me.ProForma, v, _CodiceModello, "mailPEC", _Parametri, False, "", Nothing)

                Console.WriteLine("Accodato messaggio per la proforma: " & Me.ProForma.Numero)

                dm.ExSql("update ProformeViaPEC set DataLavorazione=dbo.PT_getdate() where IDProformaViaPEC=" & IDProformaViaPEC)

            Next

            dm.CommitTrans()

            Me.GePopUp1.Redirect = ("~/default.aspx?codfun=Turing&IdDatiDoc=" & Me.ProForma.ID)

            Me.GePopUp1.Messaggio = "Il messaggio PEC è stato correttamente creato ed è in fase di spedizione."
            Me.GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.GePopUp1.Mostra()

        Catch ex As Exception
            dm.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Nothing, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.GePopUp1.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.GePopUp1.Mostra()
        Finally
            dm.Dispose()
        End Try

    End Sub





    Private Sub cmd_GeneraIterLiquidativo_Click(sender As Object, e As System.EventArgs) Handles cmd_GeneraIterLiquidativo.Click
        Dim dm As New DataManager
        Try
            CType(Me.Page, PaginaBase).Salva(True)
            Dim par As New List(Of SqlParameter)
            par.Add(New SqlClient.SqlParameter("@IDUtente", Me.IdentitaCorrente.ID))
            par.Add(New SqlClient.SqlParameter("@IDDatiDocProforma", Me.ProForma.ID))
            par.Add(New SqlClient.SqlParameter("@IDDistintaProformeViaPEC", DBNull.Value))
            par.Add(New SqlClient.SqlParameter("@IDRisorsa", DBNull.Value))

            dm.ExNonQueryByProcedure("up_GeneraIterLiquidativoStandard", par)


            Me.GePopUp1.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.GePopUp1.Messaggio = "La proforma è stata correttamente inserita tra gli iter liquidativi aperti."
            Me.GePopUp1.Mostra()

        Catch ex As Exception
            Me.ManagerErrori.Errori.Push(New Errore("Inserimento Iter liquidativo", ex.Message, Errore.Severity.Info))
        Finally
            dm.Dispose()
        End Try
    End Sub
End Class
