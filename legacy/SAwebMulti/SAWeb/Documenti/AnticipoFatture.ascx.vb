Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports DocGreta = SAApplication.Oggetti.Documenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.DataUtility.Serializzazione
Partial Public Class AnticipoFatture
    Inherits ControlloDocumentoBase

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.AnticipoFattureController,SAApplication, Version=1.0.0.0"
        End Get
    End Property

#Region "Proprietà"
    Private Property AnticipoFatture As DocGreta.AnticipoFatture
        Get
            Return LeggiDatiTemporanei(ViewState("_AnticipoFatture"))
        End Get
        Set(ByVal Value As DocGreta.AnticipoFatture)
            ViewState("_AnticipoFatture") = SalvaDatiTemporanei(Value)
        End Set
    End Property

#End Region



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim Dm As SAApplication.DataManager = Nothing
        Dim _AnticipoFatture As DocGreta.AnticipoFatture

        Dim sm As ScriptManager = Me.Page.Master.FindControl("ScriptManager1")
        sm.AsyncPostBackTimeout = "900"

        If Not IsPostBack Then
            Try
                Dm = New SAApplication.DataManager
                StrumentiControllo.RiempiListe(ddl_Banca.Items, ContoCorrenteController.GetListaContiCorrenti().ToArray, "ID", "Descrizione", True)

                _AnticipoFatture = New DocGreta.AnticipoFatture

                If Me.IDDatiDocumento.HasValue AndAlso Me.IDDatiDocumento > 0 Then
                    Me.Documento = AnticipoFattureController.GetOggetto(Dm, Me.IdentitaCorrente.ID, Me.IDDatiDocumento)
                End If

                _AnticipoFatture = Me.Documento

                If _AnticipoFatture.ID.HasValue Then
                    With _AnticipoFatture
                        ddl_Banca.SelectedValue = .IDContoCorrente
                        .Fatture = AnticipoFattureController.GetFatture(Dm, .ID)

                    End With
                End If

                Me.AnticipoFatture = _AnticipoFatture

                Binda()

            Catch ex As Exception

            Finally
                Dm.Dispose()
            End Try

            lbl_NumeroFatture.Text = IIf(AnticipoFatture.NumeroFatture.HasValue, AnticipoFatture.NumeroFatture, 0)
            lbl_TotaleFatture.Text = IIf(AnticipoFatture.ImportoTotale.HasValue, AnticipoFatture.ImportoTotale, 0)

            If Not AnticipoFatture.ID.HasValue Then cmd_stampa.Visible = False

            cmd_Elimina.Visible = Not Me.Documento.CodiceStatoDocumento = ""
            cmd_stampa.Visible = Not Me.Documento.CodiceStatoDocumento = ""
            cmd_export.Visible = Not Me.Documento.CodiceStatoDocumento = ""

        End If



    End Sub
    Public Sub AggiornaEsclusione(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Antic As DocGreta.AnticipoFatture = Me.AnticipoFatture
        Dim chk As GeCheckBox = DirectCast(sender, SAControl.Controlli.GeCheckBox)
        Dim fatt As AnticipoFattura = Antic.Fatture(DirectCast(chk.DataItemContainer, System.Web.UI.WebControls.GridViewRow).DataItemIndex)
        If chk.Checked Then
            fatt.DataCancellazione = Nothing
            fatt.IdUtenteCancellazione = Nothing
        Else
            fatt.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            fatt.IdUtenteCancellazione = Me.IdentitaCorrente.ID
        End If
        Me.AnticipoFatture = Antic
    End Sub
    Private Sub ddl_Banca_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Banca.SelectedIndexChanged
        '_AnticipoFatture = Me.Documento
        Dim _AnticipoFatture As DocGreta.AnticipoFatture = Me.AnticipoFatture

        If IsNumeric(ddl_Banca.SelectedValue) Then
            Dim Fatture As List(Of AnticipoFattura) = AnticipoFattureController.GetFatture(ddl_Banca.SelectedValue)
            _AnticipoFatture.Fatture = Fatture
            _AnticipoFatture.Banca = ddl_Banca.SelectedItem.Text
            _AnticipoFatture.IDContoCorrente = ddl_Banca.SelectedValue
        Else
            _AnticipoFatture.Fatture = Nothing
            _AnticipoFatture.Banca = String.Empty
        End If
        Me.AnticipoFatture = _AnticipoFatture

        lbl_NumeroFatture.Text = IIf(AnticipoFatture.NumeroFatture.HasValue, AnticipoFatture.NumeroFatture, 0)
        lbl_TotaleFatture.Text = IIf(AnticipoFatture.ImportoTotale.HasValue, AnticipoFatture.ImportoTotale, 0)


        Binda()


        'Fatture = AnticipoFattureController.GetFatture(ddl_Banca.SelectedValue)
        '_AnticipoFatture.Fatture = Fatture
        'Somma =
        'Conteggio = Fatture.Count
        'lbl_TotaleFatture.Text = Somma
        'lbl_NumeroFatture.Text = Conteggio
        'dg_Fatture.DataSource = Fatture
        'dg_Fatture.DataBind()
    End Sub

    Private Sub Binda()
        dg_Fatture.DataSource = AnticipoFatture.Fatture
        dg_Fatture.DataBind()
    End Sub

    Private Sub dg_Fatture_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dg_Fatture.PageIndexChanging
        dg_Fatture.PageIndex = e.NewPageIndex
        Binda()
    End Sub
    Private Sub dg_Fatture_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Fatture.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Header
                Dim chkAll As HtmlInputCheckBox = DirectCast(e.Row.FindControl("chkAll"), HtmlInputCheckBox)
                chkAll.Visible = Me.Documento.CodiceStatoDocumento = ""
            Case DataControlRowType.DataRow
                Dim chk_Selezione As GeCheckBox = DirectCast(e.Row.FindControl("chk_Selezione"), GeCheckBox)
                If Me.Documento.CodiceStatoDocumento = "" Then
                    'If chk_Selezione.Checked Then progressivo += 1 : lbl_Progressivo.Text = progressivo
                    Dim lbl_Progressivo As GeLabel = DirectCast(e.Row.FindControl("lbl_Progressivo"), GeLabel)
                    lbl_Progressivo.Text = (dg_Fatture.PageIndex * dg_Fatture.PageSize) + e.Row.RowIndex + 2
                    chk_Selezione.Checked = Not DirectCast(e.Row.DataItem, AnticipoFattura).Cancellato
                Else
                    chk_Selezione.Visible = False
                End If
            Case DataControlRowType.Footer
                Dim lbl_totaleFatture As GeLabel = DirectCast(e.Row.FindControl("lbl_totaleFatture"), GeLabel)
                lbl_totaleFatture.Text = Me.AnticipoFatture.ImportoTotale
        End Select

    End Sub

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        Dim progressivo As Integer = 1
        Dim Antic As DocGreta.AnticipoFatture = Me.AnticipoFatture

        Antic.ID = Me.IDDatiDocumento
        'Me.Documento = Me._AnticipoFatture

        MyBase.Salva(DM, _SalvaInBozza)
        Antic.IDUtente = Me.IdentitaCorrente.ID
        Antic.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        '_AnticipoFatture.Fatture = Fatture
        'For Each i As GridViewRow In dg_Fatture.Rows
        '    Dim chk As GeCheckBox = DirectCast(i.FindControl("chk_Selezione"), GeCheckBox)
        '    Dim lbl_IdDatiDocProforma As GeLabel = DirectCast(i.FindControl("lbl_IdDatiDocProforma"), GeLabel)
        '    Dim a As AnticipoFattura = Antic.Fatture.Find(Function(f) f.Proforma.ID = Int32.Parse(lbl_IdDatiDocProforma.Text))
        '    If chk.Checked Then
        '        progressivo += 1
        '        a.Progressivo = progressivo
        '    Else
        '        Antic.Fatture.Remove(a)
        '    End If
        'Next

        For Each i As AnticipoFattura In Antic.Fatture
            If Not i.Cancellato Then
                progressivo += 1
                i.Progressivo = progressivo
            Else
                i.Progressivo = -1
            End If
        Next

        lbl_TotaleFatture.Text = Antic.ImportoTotale
        lbl_NumeroFatture.Text = Antic.NumeroFatture

        Me.AnticipoFatture = AnticipoFattureController.Aggiorna(DM, Antic, _SalvaInBozza)

        If Me.Documento.CodiceStatoDocumento = "" AndAlso Not _SalvaInBozza Then

            'Flusso bancario
            Dim r As New Risorsa

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", Me.AnticipoFatture.ID)
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_FlussoAnticipoFatture", _par)

            r.NomeFile = "Fat_" & Me.AnticipoFatture.DataCreazione.Value.ToString("yyyyMMdd") & "_" & Me.AnticipoFatture.ID & ".TST"
            r.ByteData = Flussi.GetFilePiattoDaDS(_DS)

            Dim ef As New ElementoFascicolo
            With ef
                .Risorsa = r
                .IDDatiDocumento = Me.AnticipoFatture.ID
                .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                .Descrizione = "Flusso Anticipo Fatture Elettroniche"
                .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
            End With
            ElementoFascicoloController.Aggiorna(DM, ef)

        End If

        Me.Documento = Me.AnticipoFatture

        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=ConfAntFat"
    End Sub

    Private Sub cmd_Prosegui_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Prosegui.Click
        DirectCast(Me.Page, PaginaBase).Salva(False)

    End Sub



    Public Overrides Sub Elimina(ByVal dm As DataManager)

        Me.Documento = Me.AnticipoFatture
        MyBase.Elimina(dm)

        If ManagerErrori.InErrore Then
            MostraErrore()
            Return
        End If

        Dim Antic As DocGreta.AnticipoFatture = Me.Documento

        For Each f As AnticipoFattura In Antic.Fatture
            f.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            f.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
        Next

        Me.AnticipoFatture = AnticipoFattureController.Aggiorna(dm, Antic, False)

        DirectCast(Me.Page, PaginaBase).PopUp.Redirect = "~/default.aspx?CodFun=ConfAntFat"
    End Sub
    Private Sub cmd_EliminaAnticipoFatture_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Elimina.Click
        DirectCast(Me.Page, PaginaBase).Elimina()
    End Sub

    Private Sub cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click
        Dim Script As New StringBuilder
        Dim s As New Stampa

        s.FileStampa = "AnticipoFatture.rdlc"
        s.Risorsa.NomeFile = "AnticipoFatture_" & Me.IDDatiDocumento.ToString
        Dim l As New List(Of Stampa)
        l.Add(s)

        Dim dm As New DataManager
        Try
            l = AnticipoFattureController.Stampa(dm, Me.AnticipoFatture, l)
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try

        For Each _stampa As Stampa In l
            Dim Path As String = Varie.RootApplicazione & _stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _stampa.Risorsa.NomeFileSenzaEstensione & "');")
        Next

        If Script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", Script.ToString, True)


    End Sub

    Private Sub cmd_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_export.Click
        Dim _dm As New DataManager
        Dim IdViewState As Integer?
        Try
            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", IDDatiDocumento)
            Dim _DS As DataSet = _dm.GetDataSetByProcedure("up_StampaAnticipoFatture", _par)
            _DS.Tables(0).TableName = "AnticipoFatture"
            IdViewState = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(0))
        Catch
        Finally
            _dm.Dispose()
        End Try

        If IdViewState.HasValue Then
            Dim Path As String = Varie.RootApplicazione & "/Handler/ExportExcel.ashx?Id=" & IdViewState
            Dim Script As String = "PopUp('" & Path & "','" & "AnticipoFatture" & "');"

            System.Web.UI.ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "PopUpExport", Script, True)
        End If


    End Sub


    Public Overrides Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As System.Collections.Generic.List(Of SAApplication.Oggetti.Supporto.Stampa)
        Return Nothing
    End Function
End Class