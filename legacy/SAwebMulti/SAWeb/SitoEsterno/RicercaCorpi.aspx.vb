Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Documenti
Imports DocGreta = SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication
Imports System.IO


Partial Public Class RicercaCorpi
    Inherits PaginaBase
    Dim iddatidocpagamento As Integer = -1
    Dim Visualizza As Boolean = False
    Dim Letto As Boolean = False
    Dim PubblicaStampa As Boolean = False
    Dim CompetenzaDal As Date
    Dim CompetenzaAl As Date

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        'Controllo credito di servizio

        Dim Testo As String = ""
        Dim ImageUrl As String = "~/images/simboli/new_message.png"


        Dim Dm As New SAApplication.DataManager()
        Try

            Dim dt As DataTable
            Dim ht As New SqlClient.SqlParameter("@IdUtenteFornitore", SicurezzaUtente.IdentitaCorrente.ID)
            dt = Dm.GetDataTableByProcedure("Up_ControlloComunicazioneFornitore", ht)

            If dt.Rows.Count > 0 Then
                Visualizza = True
                PubblicaStampa = CDbl(dt.Rows(0)("PubblicaStampa"))
                Letto = CDbl(dt.Rows(0)("Letto"))
                iddatidocpagamento = dt.Rows(0)("iddatidocumento")
                CompetenzaDal = dt.Rows(0)("CompetenzaDal")
                CompetenzaAl = dt.Rows(0)("CompetenzaAl")
                If PubblicaStampa Then
                    If Letto Then
                        Testo = "Clicca qui per visualizzare la stampa dei compensi maturati nel periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & "."
                    Else
                        Testo = "Attenzione! Sono stati elaborati i nuovi compensi per il periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & ". <br />Clicca qui per visualizzare la stampa."
                    End If
                Else
                    If Letto Then
                        Visualizza = False
                    Else
                        Testo = "Attenzione! Non sono stati maturati nuovi compensi per il periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & ". <br />Clicca qui per cancellare il messaggio."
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


        rp_Pratica.Visible = True
        Try

            Dim _DS As DataSet = CaricaDS()
            Dim ConteggioPratiche As Integer = Integer.Parse(_DS.Tables(0).Rows(0)(0)) 'Conteggio
            Dim dtPratiche As DataTable = _DS.Tables(1) 'Pratica

            dtPratiche.PrimaryKey = New DataColumn() {dtPratiche.Columns("IDdatiDocumento")}

            If ConteggioPratiche = 1 Then
                lbl_msg.Text = "Trovata 1 pratica"
            Else
                lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
                If ConteggioPratiche > dtPratiche.Rows.Count Then
                    lbl_msg.Text += "<br />Mostrate <b>" & dtPratiche.Rows.Count & "</b>"
                End If
            End If

            rp_Pratica.DataSource = dtPratiche
            rp_Pratica.DataBind()

        Catch ex As Exception
            Throw ex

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
                cmd_messaggio.Text = "Clicca qui per visualizzare la stampa dei compensi maturati nel periodo dal " & FormatDateTime(CompetenzaDal, DateFormat.ShortDate) & " al " & FormatDateTime(CompetenzaAl, DateFormat.ShortDate) & "."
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
                _Stampa.FileStampa = "PagamentoCorpi.rdlc"
                _Stampa.Risorsa.NomeFile = "Pagamento " & iddatidocpagamento.ToString & ".pdf"
                _Stampa = PagamentoController.Stampa(Dm, _Pagamento, _Stampa)

                Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            If script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", script.ToString, True)


        End If


    End Sub

    Private Sub cmd_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_export.Click
    Dim _MS As New MemoryStream
        Dim _DS As DataSet = CaricaDS()
        If _DS IsNot Nothing Then


            SAApplication.Utility.Excel.EsportaInExcel("Ricerca Pratiche", _DS.Tables(1), _MS)
            _MS.Close()

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "Ricerca_Pratiche_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".xls"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "RicercaPratiche"
            _Stampa.Risorsa.Chiave4 = "xls"
            _Stampa.Risorsa.Versione = 999
            _Stampa.Risorsa.ByteData = _MS.ToArray

            RisorsaController.Aggiorna(_Stampa.Risorsa, False)


            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(tbl_testa, Me.GetType(), "SCRIPT", Script.ToString, True)
        End If
    End Sub

    Private Function CaricaDS() As DataSet
        Dim _DS As DataSet = Nothing
        Dim Dm As New SAApplication.DataManager()
        Try
        Dim ht As New List(Of SqlClient.SqlParameter)

            ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.Text), DBNull.Value, getxt_DataSinistroDal.Text)))
            ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.Text), DBNull.Value, getxt_DataSinistroAL.Text)))
            ht.Add(New SqlClient.SqlParameter("@IdUtenteFornitore", SicurezzaUtente.IdentitaCorrente.ID))

            _DS = Dm.GetDataSetByProcedure("up_RicercaFornitoriIntervenuti", ht)


        Catch ex As Exception
            Throw ex
        Finally
            Dm.dispose()
        End Try


        Return _DS
    End Function
End Class