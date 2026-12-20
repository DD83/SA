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
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports System.IO
Imports SAApplication.DataUtility.Serializzazione

Partial Public Class Pagamento
    Inherits ControlloDocumentoBase

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.PagamentoController,SAApplication, Version=1.0.0.0"
        End Get
    End Property
    Public Property ListaAdempimenti() As List(Of AdempimentoPagamento)
        Get
            Return LeggiDatiTemporanei(ViewState("ListaAdempimenti"))
        End Get
        Set(ByVal Value As List(Of AdempimentoPagamento))
            ViewState("ListaAdempimenti") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Public Property Pagamento() As SAApplication.Oggetti.Documenti.Pagamento
        Get
            Return LeggiDatiTemporanei(ViewState("_Pagamento"))
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Documenti.Pagamento)
            ViewState("_Pagamento") = SalvaDatiTemporanei(Value)
        End Set
    End Property



    Structure Riepilogo
        Public Property Oggetto() As String
        Public Property Conteggio() As String
        Public Property Importo() As String
    End Structure

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not IsPostBack Then

            DirectCast(Me.Page.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            Dim Dm As New SAApplication.DataManager()
            Try
                'If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                '    Me.Documento = PagamentoController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                'End If

                Dim _Pagamento As SAApplication.Oggetti.Documenti.Pagamento = Me.Documento


                _Pagamento.Tariffari = TariffarioController.GetTariffari(_Pagamento.ID, Tariffario.Tipologie.Pagamento)
                If _Pagamento.IDFornitore.HasValue Then
                    _Pagamento.Fornitore = FornitoreController.getOggetto(_Pagamento.IDFornitore)
                    _Pagamento.Acconti = AccontoController.GetAccontiFornitoriPagamento(_Pagamento.IDFornitore, _Pagamento.ID)
                    _Pagamento.AdempimentiPagamenti = AdempimentoPagamentoController.GetAdempimentiPagamento(_Pagamento.ID)
                    Me.ListaAdempimenti = _Pagamento.AdempimentiPagamenti
                    _Pagamento.DettagliInfrazioni = DettaglioInfrazioneController.GetDettagliInfrazionePagamento(_Pagamento.IDFornitore, _Pagamento.ID)
                End If


                Me.Pagamento = _Pagamento


                If _Pagamento.PubblicaStampa.HasValue Then chk_PubblicaStampa.Checked = _Pagamento.PubblicaStampa
                lbl_nominativo.Text = _Pagamento.Fornitore.Persona.Denominazione
                txt_note.Text = _Pagamento.Note
                txt_ImportoPagamento.Text = _Pagamento.ImportoPagamento


                bindaRiepilogo()

 
                Dim P = From t In _Pagamento.Tariffari _
                           Select t.IDPratica, _
                            Numero = t.DocumentoRelazionato.Numero, _
                            Data = t.DocumentoRelazionato.DataDocumento, _
                            Oggetto = t.TipoTariffario.Nome & " " & t.Descrizione, _
                            t.ImportoMaturato, _
                            t.CIG


                dg_DettaglioTariffari.DataSource = P
                dg_DettaglioTariffari.DataBind()

                If _Pagamento.Acconti.Count > 0 Then
                    dg_acconti.DataSource = _Pagamento.Acconti
                    dg_acconti.DataBind()
                    GeSezioneAcconti.Visible = True
                Else
                    GeSezioneAcconti.Visible = False
                End If

                BindaAdempimenti()

                If _Pagamento.DettagliInfrazioni.Count > 0 Then
                    dg_Infrazioni.DataSource = _Pagamento.DettagliInfrazioni
                    dg_Infrazioni.DataBind()
                    GeSezioneInfrazioni.Visible = True
                Else
                    GeSezioneInfrazioni.Visible = False
                End If

                If _Pagamento Is Nothing OrElse Not _Pagamento.ID.HasValue Then
                    cmd_stampa.Visible = False
                End If

                cmd_ChiudiPagamento.Visible = Not _Pagamento.Stato = "Pagato"

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try

        End If

    End Sub
    Private Sub bindariepilogo()

        Dim tar = From ta In Me.Pagamento.Tariffari _
    Group By Oggetto = ta.TipoTariffario.Nome _
    Into Group, Conteggio = Count(), Importo = Sum(ta.ImportoMaturato) _
    Order By Oggetto

        Dim acc = From a In Me.Pagamento.Acconti _
           Group By Oggetto = "Acconti" _
           Into Group, Conteggio = Count(), Importo = Sum(a.Importo)

        Dim Inf = From a In Me.Pagamento.DettagliInfrazioni _
           Group By Oggetto = "Infrazioni" _
           Into Group, Conteggio = Count(), Importo = Sum(a.ImportoSanzione)

        Dim ade = From a In Me.ListaAdempimenti.FindAll(Function(f) Not f.Cancellato) _
            Group By Oggetto = "Adempimenti/addebiti" _
            Into Group, Conteggio = Count(), Importo = Sum(a.Importo)


        Dim lr As New List(Of Riepilogo)

        For Each t As Object In tar
            Dim r As New Riepilogo
            r.Oggetto = t.Oggetto()
            r.Importo = t.Importo()
            r.Conteggio = t.conteggio()
            lr.Add(r)
        Next

        For Each a As Object In acc
            Dim r As New Riepilogo
            r.Oggetto = a.Oggetto()
            r.Importo = -a.Importo()
            r.Conteggio = a.conteggio()
            lr.Add(r)
        Next

        For Each i As Object In Inf
            Dim r As New Riepilogo
            r.Oggetto = i.Oggetto()
            r.Importo = -i.Importo()
            r.Conteggio = i.conteggio()
            lr.Add(r)
        Next

        For Each i As Object In ade
            Dim r As New Riepilogo
            r.Oggetto = i.Oggetto()
            r.Importo = i.Importo()
            r.Conteggio = i.conteggio()
            lr.Add(r)
        Next


        dg_RiepilogoTariffari.DataSource = lr.ToArray
        dg_RiepilogoTariffari.DataBind()

    End Sub
    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)

        Dim _Pagamento As Oggetti.Documenti.Pagamento = Me.Pagamento
        _Pagamento.ID = Me.IDDatiDocumento
        MyBase.Salva(DM, _SalvaInBozza)
        _Pagamento.IDUtente = Me.IdentitaCorrente.ID
        _Pagamento.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _Pagamento.AdempimentiPagamenti = Me.ListaAdempimenti


        'Dim txt_ImportoPagamento As GeTextBox = DirectCast(fw_Pagamento.FindControl("txt_ImportoPagamento"), GeTextBox)
        'Dim txt_note As GeTextBox = DirectCast(fw_Pagamento.FindControl("txt_note"), GeTextBox)
        'Dim chk_PubblicaStampa As GeCheckBox = DirectCast(fw_Pagamento.FindControl("chk_PubblicaStampa"), GeCheckBox)

        If IsNumeric(txt_ImportoPagamento.Text) Then GestioneOgetti.ScriviProprieta(_Pagamento, "ImportoPagamento", CDec(txt_ImportoPagamento.Text))
        GestioneOgetti.ScriviProprieta(_Pagamento, "Note", txt_note.Text)
        GestioneOgetti.ScriviProprieta(_Pagamento, "PubblicaStampa", chk_PubblicaStampa.Checked)

        _Pagamento = PagamentoController.Aggiorna(DM, _Pagamento, _SalvaInBozza)

        Me.ListaAdempimenti = _Pagamento.AdempimentiPagamenti
        Me.Pagamento = _Pagamento
        Me.Documento = _Pagamento



    End Sub
    Private Sub cmd_SavaInBozza_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_SavaInBozza.Click
        CType(Me.Page, PaginaBase).Salva(True)
    End Sub
    Private Sub cmd_ChiudiPagamento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_ChiudiPagamento.Click
        CType(Me.Page, PaginaBase).Salva(False)
        Dim CodFun As String
        Dim CodWF As String
        Dim Trasparenza As Boolean = Me.Pagamento.Tariffari.Count > 0 AndAlso Me.Pagamento.Tariffari(0).Trasparenza
        Select Case Me.Pagamento.Fornitore.TipoFornitore.Codice
            Case "CLO"
                If Trasparenza Then
                    CodFun = "ConfPagCLOTra"
                    CodWF = "InsPagCLOTra"
                Else
                    CodFun = "ConfPagCLO"
                    CodWF = "InsPagCLO"
                End If

            Case "Enti" : CodFun = "ConfPagEnt" : CodWF = "InsPagEnti"
            Case "Sup", "Ref", "Com" : CodFun = "ConfPagCom" : CodWF = "InsPagCom"
            Case "EntConv" : CodFun = "ConfPagACI" : CodWF = "InsPagACI"
            Case Else : CodFun = "ConfPagCor" : CodWF = "InsPagCorpi"
        End Select
        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=" & CodFun & "&CodWf=" & CodWF
    End Sub

    Public Overrides Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa)
        Return Nothing
    End Function
    Private Sub cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click
        Dim _Pagamento As Oggetti.Documenti.Pagamento = Me.Pagamento
        Dim _Stampa As New Stampa
        Dim Trasparenza As Boolean = _Pagamento.Tariffari.Count > 0 AndAlso _Pagamento.Tariffari(0).Trasparenza

        Select Case _Pagamento.Fornitore.TipoFornitore.Codice

            Case "CLO"
                If Trasparenza Then
                    _Stampa.FileStampa = "PagamentoCLOTrasparenza.rdlc"
                Else
                    _Stampa.FileStampa = "PagamentoCLO.rdlc"
                End If

            Case "Enti" : _Stampa.FileStampa = "PagamentoEnti.rdlc"
            Case "EntConv" : _Stampa.FileStampa = "PagamentoACI.rdlc"
            Case "Sup", "Ref", "Com" : _Stampa.FileStampa = "PagamentoCommerciali.rdlc"
            Case "Agenzia" : _Stampa.FileStampa = "PagamentoAgenzia.rdlc"
            Case Else : _Stampa.FileStampa = "PagamentoCorpi.rdlc"
        End Select

        Dim Script As New StringBuilder
        Dim dm As New DataManager
        Try
            dm.BeginTrans()
            Salva(dm, True)
            dm.CommitTrans()
            _Stampa = PagamentoController.Stampa(dm, _Pagamento, _Stampa)
            _Stampa.Risorsa.NomeFile = "Pagamento " & Me.IDDatiDocumento.ToString & ".pdf"

            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")
            
            DirectCast(Me.Page, Turing).DataModifica = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        Catch ex As Exception
            dm.RollbackTrans()
            Throw ex
        Finally
            dm.Dispose()
        End Try

        If Script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", Script.ToString, True)

    End Sub



    Private Sub dg_RiepilogoTariffari_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_RiepilogoTariffari.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim _Pagamento As Oggetti.Documenti.Pagamento = Me.Pagamento
                Dim lbl_totaleMaturato As GeLabel = DirectCast(e.Row.FindControl("lbl_totaleMaturato"), GeLabel)
                'Dim txt_ImportoPagamento As GeTextBox = DirectCast(fw_Pagamento.FindControl("txt_ImportoPagamento"), GeTextBox)
                Dim Somma As Decimal = 0

                Somma = _Pagamento.Tariffari.Sum(Function(ta) ta.ImportoMaturato)
                Somma -= _Pagamento.Acconti.Sum(Function(a) a.Importo)
                Somma -= _Pagamento.DettagliInfrazioni.Sum(Function(a) a.ImportoSanzione)
                Somma += Me.ListaAdempimenti.FindAll(Function(f) Not f.Cancellato).Sum(Function(a) a.Importo)

                _Pagamento.ImportoPagamento = Somma
                lbl_totaleMaturato.Text = Somma
                txt_ImportoPagamento.Text = Somma
                Me.Pagamento = _Pagamento

        End Select

    End Sub

    Private Sub dg_DettaglioTariffari_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_DettaglioTariffari.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim lnk_Turing As GeHyperLink = DirectCast(e.Row.FindControl("lnk_Turing"), GeHyperLink)
                
                lnk_Turing.Visible = Not lnk_Turing.Text = ""
            Case DataControlRowType.Footer


                Dim lbl_totaleMaturato As GeLabel = DirectCast(e.Row.FindControl("lbl_totaleMaturato"), GeLabel)
                Dim Somma As Decimal = Me.Pagamento.Tariffari.Sum(Function(ta) ta.ImportoMaturato)

                lbl_totaleMaturato.Text = Somma
        End Select

    End Sub

    Public Overrides Sub Elimina(ByVal dm As DataManager)
        Dim _Pagamento As Oggetti.Documenti.Pagamento = Me.Pagamento
        MyBase.Elimina(dm)

        If ManagerErrori.InErrore Then
            MostraErrore()
            Return
        End If
        _Pagamento = Me.Documento

        _Pagamento.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _Pagamento.IDUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID

        _Pagamento.Tariffari = TariffarioController.GetTariffari(_Pagamento.ID, Tariffario.Tipologie.Pagamento)

        For Each t As Tariffario In _Pagamento.Tariffari
            t.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            t.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        If _Pagamento.IDFornitore.HasValue Then _Pagamento.Acconti = AccontoController.GetAccontiFornitoriPagamento(_Pagamento.IDFornitore, _Pagamento.ID)

        For Each A As Acconto In _Pagamento.Acconti
            A.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            A.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        _Pagamento = PagamentoController.Aggiorna(dm, _Pagamento, True)


        'Ricreo gli eventuali acconti collegati al pagamento
        For Each A As Acconto In _Pagamento.Acconti
            Dim ac As New Acconto
            ac = A.Clone
            ac.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
            ac.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            ac.IdUtente = SicurezzaUtente.IdentitaCorrente.ID
            ac.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            AccontoController.Aggiorna(dm, ac)
        Next

        'Elimino gli eventuali residui generati dal pagamento
        Dim AccRes As Acconto = AccontoController.GetAccontoResiduo(dm, _Pagamento.ID)
        If Not AccRes Is Nothing Then
            AccRes.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            AccRes.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
            AccontoController.Aggiorna(dm, AccRes)
        End If

        'Elimino il collegamento tra il pagamento e le infrazione
        For Each i As DettaglioInfrazione In _Pagamento.DettagliInfrazioni
            i.IDDatiDocPagamento = Integer.MinValue
            DettaglioInfrazioneController.Aggiorna(dm, i)
        Next




        Dim Trasparenza As Boolean = _Pagamento.Tariffari.Count > 0 AndAlso _Pagamento.Tariffari(0).Trasparenza

        Me.Pagamento = _Pagamento
        Dim CodFun As String
        Dim CodWF As String
        Select Case _Pagamento.Fornitore.TipoFornitore.Codice
            Case "CLO" : CodFun = "ConfPagCLO" : CodWF = "InsPagCLO"
                If Trasparenza Then
                    CodFun = "ConfPagCLOTra"
                    CodWF = "InsPagCLOTra"
                Else
                    CodFun = "ConfPagCLO"
                    CodWF = "InsPagCLO"
                End If
            Case "Enti" : CodFun = "ConfPagEnt" : CodWF = "InsPagEnti"
            Case "Sup", "Ref", "Com" : CodFun = "ConfPagCom" : CodWF = "InsPagCom"
            Case "EntConv" : CodFun = "ConfPagACI" : CodWF = "InsPagACI"
            Case Else : CodFun = "ConfPagCor" : CodWF = "InsPagCorpi"
        End Select
        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=" & CodFun & "&CodWf=" & CodWF

    End Sub


    Private Sub cmd_EliminaPagamento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_EliminaPagamento.Click
        CType(Me.Page, PaginaBase).Elimina()
    End Sub

    Private Sub dg_acconti_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_acconti.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim lbl_totaleMaturato As GeLabel = DirectCast(e.Row.FindControl("lbl_totaleAcconto"), GeLabel)
                Dim Somma As Decimal = Me.Pagamento.Acconti.Sum(Function(a) a.Importo)

                lbl_totaleMaturato.Text = Somma
        End Select
    End Sub

    Private Sub dg_Infrazioni_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Infrazioni.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim lbl_totaleSanzione As GeLabel = DirectCast(e.Row.FindControl("lbl_totaleSanzione"), GeLabel)
                Dim Somma As Decimal = Me.Pagamento.DettagliInfrazioni.Sum(Function(a) a.ImportoSanzione)

                lbl_totaleSanzione.Text = Somma
        End Select
    End Sub


    Private Sub cmd_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_export.Click
        Dim _dm As New DataManager

        Try

            CType(Me.Page, PaginaBase).Salva(True)
            Dim _MS As New MemoryStream
            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", IDDatiDocumento)
            Dim _DS As DataSet = _dm.GetDataSetByProcedure("up_StampaPagamento", _par, 900)
            Dim dt As DataTable = _DS.Tables(2)
            dt.TableName = "Pagamenti_Dettaglio"
            dt.Columns.Remove("NumeroProforma")
            dt.Columns.Remove("DataProforma")


            SAApplication.Utility.Excel.EsportaInExcel("Dettaglio pagamento", _DS.Tables("Pagamenti_Dettaglio"), _MS)
            _MS.Close()


            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "Pagamento_" & IDDatiDocumento & ".xls"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "Pagamento"
            _Stampa.Risorsa.Chiave4 = "xls"
            _Stampa.Risorsa.Versione = 999
            _Stampa.Risorsa.ByteData = _MS.ToArray

            RisorsaController.Aggiorna(_Stampa.Risorsa, False)


            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(UPdatep, Me.GetType(), "SCRIPT", Script.ToString, True)
        Catch
        Finally
            _dm.Dispose()
        End Try

    End Sub


#Region "Adempimenti"
    Protected Sub AggiungiAdempimento(ByVal sender As Object, ByVal e As EventArgs)
        Try
            LV_Adempimenti.EditIndex = -1
            LV_Adempimenti.InsertItemPosition = InsertItemPosition.LastItem
            BindaAdempimenti()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub LV_Adempimenti_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles LV_Adempimenti.ItemCanceling
        LV_Adempimenti.EditIndex = -1
        LV_Adempimenti.InsertItemPosition = InsertItemPosition.None
        BindaAdempimenti()
    End Sub
    Private Sub LV_Adempimenti_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles LV_Adempimenti.ItemDataBound
        Dim _dataItem As ListViewDataItem = DirectCast(e.Item, ListViewDataItem)
        Dim _Adempimento As AdempimentoPagamento = DirectCast(_dataItem.DataItem, AdempimentoPagamento)
        If _dataItem.ItemType = ListViewItemType.DataItem Then
            If _Adempimento.Cancellato Then
                _dataItem.Visible = False
            End If
        End If


    End Sub
    Private Sub LV_Adempimenti_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles LV_Adempimenti.ItemDeleting
        Dim index As Integer = e.ItemIndex
        Dim _Adempimenti As List(Of AdempimentoPagamento) = Me.ListaAdempimenti

        If _Adempimenti(index).ID.HasValue Then
            _Adempimenti(index).DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _Adempimenti(index).IdUtenteCancellazione = Me.IdentitaCorrente.ID
        Else
            _Adempimenti.RemoveAt(index)
        End If
        Me.ListaAdempimenti = _Adempimenti
        BindaAdempimenti()
    End Sub
    Private Sub LV_Adempimenti_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles LV_Adempimenti.ItemEditing
        LV_Adempimenti.EditIndex = e.NewEditIndex
        LV_Adempimenti.InsertItemPosition = InsertItemPosition.None
        BindaAdempimenti()
    End Sub
    Private Sub LV_Adempimenti_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles LV_Adempimenti.ItemInserting
        'Dim _Data As GeTextBox = DirectCast(e.Item.FindControl("txt_DataAdempimento"), GeTextBox)
        Dim _DescrizioneAdempimento As GeTextBox = DirectCast(e.Item.FindControl("txt_DescrizioneAdempimento"), GeTextBox)
        Dim _Importo As GeTextBox = DirectCast(e.Item.FindControl("txt_Importo"), GeTextBox)
        Dim _Adempimenti As List(Of AdempimentoPagamento) = Me.ListaAdempimenti

        If _Adempimenti Is Nothing Then
            _Adempimenti = New List(Of AdempimentoPagamento)
            Me.ListaAdempimenti = _Adempimenti
        End If
        Dim _Adempimento As New AdempimentoPagamento
        'GestioneOgetti.ScriviProprieta(_Adempimento, "DataAdempimento", _Data.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Adempimento, "Descrizione", _DescrizioneAdempimento.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Adempimento, "Importo", _Importo.ValoreDB)
        _Adempimenti.Add(_Adempimento)
        Me.ListaAdempimenti = _Adempimenti
        LV_Adempimenti.EditIndex = -1
        LV_Adempimenti.InsertItemPosition = InsertItemPosition.None
        BindaAdempimenti()
    End Sub
    Private Sub LV_Adempimenti_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles LV_Adempimenti.ItemUpdating
        Dim index As Integer = e.ItemIndex

        'Dim _Data As GeTextBox = DirectCast(LV_Adempimenti.Items(index).FindControl("txt_DataAdempimento"), GeTextBox)
        Dim _DescrizioneAdempimento As GeTextBox = DirectCast(LV_Adempimenti.Items(index).FindControl("txt_DescrizioneAdempimento"), GeTextBox)
        Dim _Importo As GeTextBox = DirectCast(LV_Adempimenti.Items(index).FindControl("txt_Importo"), GeTextBox)
        Dim _Adempimenti As List(Of AdempimentoPagamento) = Me.ListaAdempimenti

        'GestioneOgetti.ScriviProprieta(_Adempimenti(index), "DataAdempimento", _Data.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Adempimenti(index), "Descrizione", _DescrizioneAdempimento.ValoreDB)
        GestioneOgetti.ScriviProprieta(_Adempimenti(index), "Importo", _Importo.ValoreDB)
        Me.ListaAdempimenti = _Adempimenti
        LV_Adempimenti.EditIndex = -1
        LV_Adempimenti.InsertItemPosition = InsertItemPosition.None
        BindaAdempimenti()

    End Sub
    Private Sub BindaAdempimenti()
        If Me.ListaAdempimenti IsNot Nothing AndAlso Me.ListaAdempimenti.FindAll(Function(f) Not f.Cancellato).Count > 0 Then


            LV_Adempimenti.DataSource = Me.ListaAdempimenti
            LV_Adempimenti.DataBind()
            Dim lbl_TotaleAdempimenti As GeLabel = LV_Adempimenti.FindControl("lbl_TotaleAdempimenti")
            If lbl_TotaleAdempimenti IsNot Nothing Then

                lbl_TotaleAdempimenti.Text = Me.ListaAdempimenti.FindAll(Function(f) Not f.Cancellato).Sum(Function(f) f.Importo)
            Else
                lbl_TotaleAdempimenti.Text = 0
            End If
        Else
            LV_Adempimenti.DataSource = Nothing
            LV_Adempimenti.DataBind()
        End If
        bindariepilogo()
    End Sub
#End Region


End Class