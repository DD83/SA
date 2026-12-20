Imports SAApplication.Controller
Imports SAControl
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Supporto

Public Class RegistrazioneSIC
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindaSIC(txt_DataSICDal.ValoreDB, txt_DataSICAL.ValoreDB)
        End If
    End Sub

#Region "Pagination"
    Private Sub gv_SIC_PageIndexChanged(sender As Object, e As EventArgs) Handles gv_SIC.PageIndexChanged
        gv_SIC.EditIndex = -1
        BindaSIC(txt_DataSICDal.ValoreDB, txt_DataSICAL.ValoreDB)
    End Sub

    Private Sub gv_SIC_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gv_SIC.PageIndexChanging
        gv_SIC.PageIndex = e.NewPageIndex
    End Sub
#End Region

    Public Sub BindaSIC(ByVal dateStart As String, ByVal dateEnd As String)
        gv_SIC.DataSource = SAApplication.Controller.Documenti.Componenti.VeicoloController.GetListaSIC(dateStart, dateEnd)
        gv_SIC.DataBind()
    End Sub

    Private Sub gv_SIC_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gv_SIC.RowCommand

        Select Case e.CommandName
            Case "Salva"
                Dim grv As GridViewRow = DirectCast(e.CommandSource, SAControl.Controlli.GeLinkButton).NamingContainer
                Dim chk_SIC As Controlli.GeCheckBox = grv.FindControl("chk_SIC")
                Dim chk_CONSAP As Controlli.GeCheckBox = grv.FindControl("chk_CONSAP")
                Dim ddl_Ass As Controlli.GeDropDownList = grv.FindControl("ddl_Ass")
                Dim txt_noteSversamento As Controlli.GeTextBox = grv.FindControl("txt_noteSversamento")
                Dim txt_noteTrasparenza As Controlli.GeTextBox = grv.FindControl("txt_noteTrasparenza")
                Dim hf_iddatidoctrasparenza As Controlli.GeHidden = grv.FindControl("hf_iddatidoctrasparenza")
                Dim hf_iddatidocsversamento As Controlli.GeHidden = grv.FindControl("hf_iddatidocsversamento")
                Dim hf_idveicolotrasparenza As Controlli.GeHidden = grv.FindControl("hf_idveicolotrasparenza")
                Dim hf_idveicolosversamento As Controlli.GeHidden = grv.FindControl("hf_idveicolosversamento")

                SAApplication.Controller.Documenti.Componenti.VeicoloController.SalvaSIC(If(String.IsNullOrEmpty(hf_iddatidoctrasparenza.Value), Nothing, CInt(hf_iddatidoctrasparenza.Value)),
                                                                                         If(String.IsNullOrEmpty(hf_iddatidocsversamento.Value), Nothing, CInt(hf_iddatidocsversamento.Value)),
                                                                                         chk_SIC.Checked,
                                                                                         ddl_Ass.SelectedValue,
                                                                                         Me.IdentitaCorrente.ID,
                                                                                         If(String.IsNullOrEmpty(hf_idveicolotrasparenza.Value), Nothing, CInt(hf_idveicolotrasparenza.Value)),
                                                                                         If(String.IsNullOrEmpty(hf_idveicolosversamento.Value), Nothing, CInt(hf_idveicolosversamento.Value)),
                                                                                         txt_noteTrasparenza.Text, txt_noteSversamento.Text,
                                                                                         chk_CONSAP.Checked)
                Dim iddd As Integer
                Dim fileStampa As String
                Dim nomeFile As String
                Dim chiave As String


                If Not String.IsNullOrEmpty(hf_iddatidoctrasparenza.Value) Then

                    iddd = CInt(hf_iddatidoctrasparenza.Value)
                    fileStampa = "StampaTrasparenza.rdlc"
                    nomeFile = "Modulo Trasparenza"
                    chiave = "Stampa Trasparenza"

                    Dim _T As New Oggetti.Documenti.Trasparenza With {
                      .ID = iddd,
                      .ModelloDocumento = New SAApplication.Oggetti.Supporto.ModelloDocumento With {
                      .Committente = New SAApplication.Oggetti.Committente With {.ID = 1}}
                  }

                    Using dm As New DataManager
                        Dim _Stampa As New Stampa
                        _Stampa.FileStampa = fileStampa
                        _Stampa.Risorsa.NomeFile = nomeFile
                        _Stampa.Risorsa.NomeFile += _T.ID.ToString
                        _Stampa = TrasparenzaController.Stampa(dm, _T, _Stampa)

                        Dim ef As ElementoFascicolo
                        Try
                            ef = ElementoFascicoloController.getOggetto(dm, _T.ID, chiave)
                            If Not IsNothing(ef.Risorsa) Then
                                RisorsaController.Elimina(ef.Risorsa.ID)
                            End If
                        Catch ex As Exception
                            ef = New ElementoFascicolo
                        End Try

                        With ef
                            .IDDatiDocumento = _T.ID
                            .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                            .Descrizione = nomeFile
                            .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                            .Chiave = chiave
                            .Risorsa = _Stampa.Risorsa
                        End With

                        ElementoFascicoloController.Aggiorna(dm, ef)
                    End Using
                End If

                If Not String.IsNullOrEmpty(hf_iddatidocsversamento.Value) Then
                    iddd = CInt(hf_iddatidocsversamento.Value)
                    fileStampa = "StampaSversamento.rdlc"
                    nomeFile = "Modulo Sversamento"
                    chiave = "Verbale"

                    Dim _P As New Oggetti.Documenti.Pratica With {
                    .ID = iddd,
                    .ModelloDocumento = New SAApplication.Oggetti.Supporto.ModelloDocumento With {
                    .Committente = New SAApplication.Oggetti.Committente With {.ID = 1}}
                    }

                    Using dm As New DataManager
                        Dim _Stampa As New Stampa
                        _Stampa.FileStampa = fileStampa
                        _Stampa.Risorsa.NomeFile = nomeFile
                        _Stampa.Risorsa.NomeFile += _P.ID.ToString
                        _Stampa = PraticaController.Stampa(dm, _P, _Stampa)

                        Dim ef As ElementoFascicolo
                        Try
                            ef = ElementoFascicoloController.getOggetto(dm, _P.ID, chiave)
                            If Not IsNothing(ef.Risorsa) Then
                                RisorsaController.Elimina(ef.Risorsa.ID)
                            End If
                        Catch ex As Exception
                            ef = New ElementoFascicolo
                        End Try

                        With ef
                            .IDDatiDocumento = _P.ID
                            .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                            .Descrizione = nomeFile
                            .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                            .Chiave = chiave
                            .Risorsa = _Stampa.Risorsa
                        End With

                        ElementoFascicoloController.Aggiorna(dm, ef)
                    End Using
                End If

                BindaSIC(txt_DataSICDal.ValoreDB, txt_DataSICAL.ValoreDB)
        End Select
    End Sub

    Private Sub gv_SIC_RowCreated(sender As Object, e As GridViewRowEventArgs) Handles gv_SIC.RowCreated
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim ddl_Ass As Controlli.GeDropDownList = e.Row.FindControl("ddl_Ass")
                Dim drv As DataRowView = e.Row.DataItem
                ddl_Ass.DataSource = AssicurazioneController.GetListAssicurazioni()
                ddl_Ass.DataBind()
        End Select
    End Sub

    Private Sub gv_SIC_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gv_SIC.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim ddl_Ass As Controlli.GeDropDownList = e.Row.FindControl("ddl_Ass")
                Dim drv As DataRowView = e.Row.DataItem
                ddl_Ass.SelectedValue = drv("IDAssicurazione")

                Dim chk_CONSAP As Controlli.GeCheckBox = e.Row.FindControl("chk_CONSAP")
                Dim hf_iddatidocsversamento As Controlli.GeHidden = e.Row.FindControl("hf_iddatidocsversamento")

                If String.IsNullOrEmpty(hf_iddatidocsversamento.Value) Then
                    chk_CONSAP.Visible = False
                Else
                    If chk_CONSAP.Checked Then
                        ddl_Ass.SolaLettura = True
                    End If
                End If

        End Select
    End Sub

    Private Sub cmd_cerca_Click(sender As Object, e As EventArgs) Handles cmd_cerca.Click
        BindaSIC(txt_DataSICDal.ValoreDB, txt_DataSICAL.ValoreDB)
    End Sub

    Protected Sub chk_CONSAP_CheckedChanged(sender As Object, e As EventArgs)
        Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
        Dim chk_CONSAP As Controlli.GeCheckBox = _row.FindControl("chk_CONSAP")
        Dim ddl_Ass As Controlli.GeDropDownList = _row.FindControl("ddl_Ass")

        If chk_CONSAP.Checked Then
            Dim hf_iddatidocsversamento As Controlli.GeHidden = _row.FindControl("hf_iddatidocsversamento")
            Dim ass As Oggetti.Supporto.Anagrafica.Assicurazione = AssicurazioneController.getAssicurazioneConsap(CInt(hf_iddatidocsversamento.Value))
            If IsNothing(ass) Then
                ddl_Ass.SelectedValue = 219
                ddl_Ass.SolaLettura = False
            Else
                ddl_Ass.SelectedValue = ass.ID
                ddl_Ass.SolaLettura = True
            End If
        Else
            Dim hf_IDAssicurazione As Controlli.GeHidden = _row.FindControl("hf_IDAssicurazione")
            ddl_Ass.SelectedValue = CInt(hf_IDAssicurazione.Value)
            ddl_Ass.SolaLettura = False
        End If
    End Sub

    Private Sub cmd_export_Click(sender As Object, e As EventArgs) Handles cmd_export.Click
        Dim _MS As New System.IO.MemoryStream
        SAApplication.Utility.Excel.EsportaInExcel("Dettaglio SIC", SAApplication.Controller.Documenti.Componenti.VeicoloController.GetListaSIC(txt_DataSICDal.ValoreDB, txt_DataSICAL.ValoreDB), _MS)
        _MS.Close()


        Dim _Stampa As New Stampa
        _Stampa.Risorsa.NomeFile = "SIC.xls"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = "SIC"
        _Stampa.Risorsa.Chiave4 = "xls"
        _Stampa.Risorsa.Versione = 999
        _Stampa.Risorsa.ByteData = _MS.ToArray

        RisorsaController.Aggiorna(_Stampa.Risorsa, False)


        Dim Script As New StringBuilder
        Dim Path As String = SAApplication.Utility.Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

        ScriptManager.RegisterClientScriptBlock(UPdatep, Me.GetType(), "SCRIPT", Script.ToString, True)

    End Sub
End Class