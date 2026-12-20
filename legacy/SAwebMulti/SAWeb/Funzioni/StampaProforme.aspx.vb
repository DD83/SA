Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility

Partial Public Class StampaProforme
    Inherits PaginaBase

    Dim PathFile As String = "C:\appfolder\NuovaSA\StampeProforma\"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
            PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
            txt_dallaData.Text = PrimoGiornoDelMese
            txt_allaData.Text = UltimoGiornoDelMese

            Try
                StrumentiControllo.RiempiListe(ddl_Banca.Items, ContoCorrenteController.GetListaContiCorrenti().ToArray, "iban", "Descrizione", True)
            Catch ex As Exception
            End Try

        End If
    End Sub

    Private Sub cmd_Cerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Cerca.Click

        Dim Dm As New SAApplication.DataManager()

        Try
            Dim sql As New StringBuilder
            sql.Append(" SELECT  ")
            sql.Append(" IDDatiDocProforma ")
            sql.Append(" ,IDDatiDocPratica ")
            sql.Append(" ,Numero ")
            sql.Append(" ,Anno ")
            sql.Append(" ,stato ")
            sql.Append(" ,DataDocumento as DataProforma ")
            sql.Append(" ,NumeroPratica ")
            sql.Append(" ,DataSinistro ")
            sql.Append(" ,ImportoTotale ")
            sql.Append(" ,IBAN ")
            sql.Append(" ,Banca ")
            sql.Append(" ,Regione ")
            sql.Append(" ,Provincia ")
            sql.Append(" ,SiglaProvincia ")
            sql.Append(" ,Comune ")
            sql.Append(" ,circoscrizione ")
            sql.Append(" ,tipostrada ")
            sql.Append(" ,NomeStrada ")
            sql.Append(" ,IndirizzoIncidente ")
            sql.Append(" ,TipoTariffario as TipoSinistro ")
            sql.Append(" ,r.IDRisorsaImmagine ")
            sql.Append(" FROM VistaProforme p ")
            sql.Append(" inner join CollegamentiDocumenti cd on p.IDDatiDocumento=cd.IDDatiDocumento and Cancellato=0 ")
            sql.Append(" inner join dbo.VistaRisorseImmagini r on r.chiave1='-1' and r.chiave2='CollegamentiDocumenti' and r.chiave3='Allegato' and r.chiave4=convert(varchar(20),cd.IDCollegamentoDocumenti) ")
            sql.Append(" where DataDocumento between '" & txt_dallaData.Text & "' and '" & txt_allaData.Text & "'")
            sql.Append(" and IBAN='" & ddl_Banca.SelectedValue & "'")
            sql.Append(" and CodiceStatoDocumento='1'")
            sql.Append(" and (r.nomefile like 'Fattura proforma%' or r.nomefile like 'Stima proforma%') ")
            sql.Append(" order by p.anno,convert(int,p.numero) ")



            Dim dt As DataTable = Dm.GetDataTable(sql.ToString)

            If dt.Rows.Count > 0 Then


                Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dt)
                ViewState("DtExport") = IdViewState

                DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

                cmd_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState

                ltr_messaggio.Text = "Trovate " & dt.Rows.Count & " proforme. <br>"
                ltr_messaggio2.Text = "Verranno creati " & CInt((dt.Rows.Count / 100) + 0.4) & " files nella cartella" & _
                    PathFile & " del server ""Venere"""
            Else
                ltr_messaggio.Text = "Nessuna proforma trovata"
                ltr_messaggio2.Text = String.Empty
            End If

            cmd_export.Visible = dt.Rows.Count
            cmd_Stampa.Visible = cmd_export.Visible


        Catch ex As Exception
            ltr_messaggio.Text = String.Empty
            ltr_messaggio2.Text = String.Empty
        Finally
            Dm.Dispose()
        End Try

    End Sub

    Private Sub cmd_Stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Stampa.Click

        Dim dtorigine As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("DtExport"))
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Dim Dt As DataTable = DM.GetDataTable("Select * from ProformeDaStampare where 1=2")
            For Each dro As DataRow In dtorigine.Rows
                Dim dr As DataRow = Dt.NewRow
                dr("IDDatiDocProforma") = dro("IDDatiDocProforma")
                dr("IBAN") = dro("IBAN")
                dr("Richiedente") = SicurezzaUtente.IdentitaCorrente.UserName
                dr("DataRichiesta") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                dr("IDUtente") = SicurezzaUtente.IdentitaCorrente.ID
                dr("DallaData") = txt_dallaData.Text
                dr("AllaData") = txt_allaData.Text
                dr("IDRisorsaImmagine") = dro("IDRisorsaImmagine")

                Dt.Rows.Add(dr)
            Next

            DM.UpdateDataTable(Dt, "Select * from ProformeDaStampare")

            'DM.ExSql("EXEC msdb.dbo.sp_start_job N'StampaProforme' ;")

            ltr_messaggio.Text = "I files sono stati presi in carico con successo."
            ltr_messaggio.Visible = True
            cmd_Stampa.Visible = False
            cmd_export.Visible = False
            ltr_messaggio2.Text = String.Empty

            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
            Throw ex
        Finally
            DM.Dispose()
        End Try

    End Sub
End Class
