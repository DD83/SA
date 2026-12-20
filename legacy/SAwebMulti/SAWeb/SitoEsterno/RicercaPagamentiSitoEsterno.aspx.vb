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
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication
Partial Public Class RicercaPagamentiSitoEsterno
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        
        If Not IsPostBack Then
            Dim dm As New DataManager
            dm.Dispose()
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, DateAdd(DateInterval.Month, 1, PrimoGiornoDelMese))
            txt_DallaData.Text = PrimoGiornoDelMese
            txt_AllaData.Text = UltimoGiornoDelMese
        End If

    End Sub

    Protected Sub RicercaPagamenti(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Dm As New SAApplication.DataManager()


        Dim ht As New List(Of SqlClient.SqlParameter)

        If IsDate(txt_DallaData.Text) Then
            ht.Add(New SqlClient.SqlParameter("@DataCompetenzaDal", CDate(txt_DallaData.Text)))
        Else
            ht.Add(New SqlClient.SqlParameter("@DataCompetenzaDal", DBNull.Value))
        End If
        If IsDate(txt_AllaData.Text) Then
            ht.Add(New SqlClient.SqlParameter("@DataCompetenzaAl", CDate(txt_AllaData.Text)))
        Else
            ht.Add(New SqlClient.SqlParameter("@DataCompetenzaAl", DBNull.Value))
        End If
        ht.Add(New SqlClient.SqlParameter("@NumeroPratica", IIf(String.IsNullOrEmpty(txt_NumeroPratica.Text), DBNull.Value, txt_NumeroPratica.Text)))
        ht.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))


        Dim DS As DataSet = Dm.GetDataSetByProcedure("up_RicercaPagamentiSitoEsterno", ht)
        Dim ConteggioPratiche As Integer = Integer.Parse(DS.Tables(0).Rows.Count) 'Conteggio
        Dim dtPagamenti As DataTable = DS.Tables(0) 'Pratica

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = "Trovato <b>1</b> pagamento"
        Else
            lbl_msg.Text = "Trovati <b>" & ConteggioPratiche & "</b> pagamenti"
            If ConteggioPratiche > dtPagamenti.Rows.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & dtPagamenti.Rows.Count & "</b>"
            End If
        End If

        lbl_msg.Text += "<br />"
        lbl_msg.Text += "<br />"
        lbl_msg.Text += "Totale Importi Maturati: <b>" & String.Format("{0:c}", DS.Tables(0).Compute("Sum(ImportoPagamento)", "")) & "</b>"




        gv_PagamentiTrovati.DataSource = dtPagamenti
        gv_PagamentiTrovati.DataBind()

        Dm.Dispose()

    End Sub
    <System.Web.Services.WebMethod()> _
<System.Web.Script.Services.ScriptMethod()> _
    Public Shared Function AggiornaEvidenza(ByVal ID As Integer) As String
        Dim DM As New SAApplication.DataManager
        Try
            DM.ExSql("Update Pagamenti set letto=1 where iddatidocumento=" & ID)

        Catch ex As Exception
            Throw New Exception("Errore durante l'aggiornamento dell'evidenza")
        Finally
            DM.Dispose()
        End Try
        Return ""

    End Function


End Class