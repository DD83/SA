Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports DocGreta = SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication


Partial Public Class EntiGestori
    Inherits PaginaBase
    Dim iddatidocpagamento As Integer = -1
    Dim Visualizza As Boolean = False
    Dim Letto As Boolean = False
    Dim PubblicaStampa As Boolean = False
    Dim CompetenzaDal As Date
    Dim CompetenzaAl As Date

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        
        rp_Pratica.Visible = False
        tbl_testa.Visible = False

        'Controllo credito di servizio

        Dim Testo As String = ""
        Dim ImageUrl As String = "~/images/simboli/new_message.png"


        Dim Dm As New SAApplication.DataManager()
        Try

            Dim dt As DataTable
            Dim ht As New SqlClient.SqlParameter("@IdUtenteEnteGestore", SicurezzaUtente.IdentitaCorrente.ID)
            dt = Dm.GetDataTableByProcedure("Up_ControlloCreditoServizio", ht)

            If dt.Rows.Count > 0 Then
                Visualizza = True
                PubblicaStampa = CDbl(dt.Rows(0)("PubblicaStampa"))
                Letto = CDbl(dt.Rows(0)("Letto"))
                iddatidocpagamento = dt.Rows(0)("iddatidocumento")
                CompetenzaDal = dt.Rows(0)("CompetenzaDal")
                CompetenzaAl = dt.Rows(0)("CompetenzaAl")
                If PubblicaStampa Then
                    If Letto Then
                        Testo = "Clicca qui per visualizzare la stampa del credito di servizio maturato nel periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & "."
                    Else
                        Testo = "Attenzione! Sono stati elaborati i nuovi crediti di servizio per il periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & ". <br />Clicca qui per visualizzare la stampa."
                    End If
                Else
                    If Letto Then
                        Visualizza = False
                    Else
                        Testo = "Attenzione! Non sono stati maturati nuovi crediti di servizio per il periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & ". <br />Clicca qui per cancellare il messaggio."
                    End If
                End If

                If Letto Then
                    ImageUrl = "~/images/simboli/message_already_read.png"
                End If
            End If

        Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try

        pnl_Messaggi.Visible = Visualizza
        img_messaggio.ImageUrl = ImageUrl
        cmd_messaggio.Text = Testo

    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True
        Try

            Dim ht As New List(Of SqlClient.SqlParameter)

            ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.ValoreDB), DBNull.Value, getxt_DataSinistroDal.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.ValoreDB), DBNull.Value, getxt_DataSinistroAL.ValoreDB)))
            '******Da Eliminare ************
            'ht.Add(New SqlClient.SqlParameter("@Targa", DBNull.Value))

            '********* Da Scommentare *********
            ht.Add(New SqlClient.SqlParameter("@Targa", IIf(String.IsNullOrEmpty(txt_Targa.ValoreDB), DBNull.Value, txt_Targa.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@IdUtenteEnteGestore", SicurezzaUtente.IdentitaCorrente.ID))

            Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaEntiGestori", ht)
            Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
            Dim dtPratiche As DataTable = DS.Tables(1) 'Pratica
            Dim DtExport As DataTable = DS.Tables(2) 'Export
            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

            dtPratiche.PrimaryKey = New DataColumn() {dtPratiche.Columns("IDdatiDocumento")}

            If ConteggioPratiche = 1 Then
                lbl_msg.Text = "Trovata 1 pratica"
            Else
                lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
                If ConteggioPratiche > dtPratiche.Rows.Count Then
                    lbl_msg.Text += "<br />Mostrate <b>" & dtPratiche.Rows.Count & "</b>"
                End If
            End If

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState


            rp_Pratica.DataSource = dtPratiche
            rp_Pratica.DataBind()

        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try

    End Sub



    Private Sub cmd_messaggio_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_messaggio.Click

        Dim Dm As New DataManager
        Try
            Dm.ExSql("update pagamenti set letto=1 where iddatidocumento=" & iddatidocpagamento)
            img_messaggio.ImageUrl = "~/images/simboli/message_already_read.png"

            If Not PubblicaStampa Then
                Visualizza = False
                iddatidocpagamento = -1
            Else
                cmd_messaggio.Text = "Clicca qui per visualizzare la stampa del credito di servizio maturato nel periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & "."
            End If

        Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try

        pnl_Messaggi.Visible = Visualizza


        If Not iddatidocpagamento = -1 Then
            Dm = New DataManager
            Dim script As New StringBuilder
            Try
                Dim _Pagamento As New DocGreta.Pagamento
                _Pagamento.ID = iddatidocpagamento
                _Pagamento.ModelloDocumento.Committente.ID = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                Dim _Stampa As New Stampa
                _Stampa.FileStampa = "PagamentoEnti.rdlc"
                _Stampa.Risorsa.NomeFile = "Pagamento " & iddatidocpagamento.ToString & ".pdf"
                _Stampa = PagamentoController.Stampa(Dm, _Pagamento, _Stampa)


                Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try

            If script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", script.ToString, True)

        End If

    End Sub
End Class