Imports SAApplication.Controller
Imports SAControl
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Supporto
Imports System.Data.SqlClient
Imports SAApplication.Utility

Public Class GeneraProspettoContabile
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

        End If
    End Sub

    Private Sub cmd_stampa_Click(sender As Object, e As EventArgs) Handles cmd_stampa.Click

        If Not String.IsNullOrEmpty(txt_DataDal.ValoreDB.ToString) And Not String.IsNullOrEmpty(txt_DataAL.ValoreDB.ToString) Then

            Dim Report As String = "RiepilogoCompensiAgenzie"
            Dim dm As New SAApplication.DataManager
            Dim par As New List(Of SqlParameter)
            par.Add(New SqlClient.SqlParameter("@DallaData", txt_DataDal.ValoreDB))
            par.Add(New SqlClient.SqlParameter("@AllaData", txt_DataAL.ValoreDB))
            Dim _DS As DataSet = dm.GetDataSetByProcedure("up_StampaCompensiAgenzie", par, 300)

            'Generazione Stampa generale
            _DS.Tables(0).TableName = "Dettaglio"

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = Report & "_" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMddHHmmss") & ".pdf"
            _Stampa.Risorsa.Chiave1 = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMddHHmmss")
            _Stampa.Risorsa.Chiave2 = ""
            _Stampa.Risorsa.Chiave3 = Report
            _Stampa.Risorsa.Chiave4 = "pdf"
            Dim d As New Controller.DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)
            'My.Computer.FileSystem.WriteAllBytes("c:/temp/ecco.pdf", _Stampa.Risorsa.ByteData, False)

            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            System.Web.UI.ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)

        End If
    End Sub
End Class