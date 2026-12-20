Imports SAApplication.Oggetti.Supporto

'Imports SAControl.Controlli
'Imports SAControl
'Imports SAControl.Componenti
'Imports SAApplication.Oggetti
'Imports SAApplication.Oggetti.Documenti.Componenti
'Imports SAApplication.Controller
'Imports SAApplication.Controller.Documenti
'Imports SAApplication.Controller.Documenti.Componenti
'Imports SAApplication.Controller.Supporto.Anagrafica
'Imports SAApplication.Oggetti.Supporto.Anagrafica
'Imports SAApplication.Utility
'Imports SAApplication.Eccezioni
'Imports DocGreta = SAApplication.Oggetti.Documenti
'Imports System.Text
'Imports SAApplication


Partial Public Class RicercaFAI
    Inherits PaginaBase
    'Dim iddatidocpagamento As Integer = -1
    'Dim Visualizza As Boolean = False
    'Dim Letto As Boolean = False
    'Dim PubblicaStampa As Boolean = False
    'Dim CompetenzaDal As Date
    'Dim CompetenzaAl As Date

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        rp_Pratica.Visible = False
        tbl_testa.Visible = False
        'Dim Dm As New SAApplication.DataManager()
        'Try

        'Catch ex As Exception
        'Finally
        '    Dm.Dispose()
        'End Try

    End Sub

    Protected Sub RicercaPratica(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        rp_Pratica.Visible = True
        tbl_testa.Visible = True

        Try

            Dim ht As New List(Of SqlClient.SqlParameter)

            ht.Add(New SqlClient.SqlParameter("@DataSinistroDal", IIf(String.IsNullOrEmpty(getxt_DataSinistroDal.ValoreDB), DBNull.Value, getxt_DataSinistroDal.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@DataSinistroAl", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.ValoreDB), DBNull.Value, getxt_DataSinistroAL.ValoreDB)))
            ht.Add(New SqlClient.SqlParameter("@Targa", IIf(String.IsNullOrEmpty(getxt_DataSinistroAL.ValoreDB), DBNull.Value, getxt_DataSinistroAL.ValoreDB)))

            Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaFAI", ht)
            Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
            Dim dtPratiche As DataTable = DS.Tables(1) 'Pratica
            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(dtPratiche)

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


End Class