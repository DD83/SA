Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Partial Public Class ResocontoCompensiACI
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        link_export.Visible = False
        If Not IsPostBack Then
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
            PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
            txt_dallaData.Text = PrimoGiornoDelMese
            txt_allaData.Text = UltimoGiornoDelMese
        End If
    End Sub


    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmd_stampa.Click

        Dim _DS As DataSet = CaricaDS()
        If _DS IsNot Nothing Then

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "Resoconto_CompensiACI_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "ResComACI"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New Controller.DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "ResocontoCompensiACI.rdlc", _DS, True)

            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_DS.Tables(1))
            ViewState("DtExport") = IdViewState

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState
            link_export.Visible = True


            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")
            ScriptManager.RegisterClientScriptBlock(UPdatep, Me.GetType(), "SCRIPT", Script.ToString, True)
        End If
    End Sub
    Private Function CaricaDS() As DataSet
        Dim _DS As DataSet = Nothing
        Try
            ltr_messaggio.Text = ""
            _DS = Statistiche.ResocontoCompensiACI(txt_dallaData.Text, txt_allaData.Text)
        Catch ex As Exception
            ltr_messaggio.Text = "le date indicate non sono valide."
        End Try

        Return _DS
    End Function

   End Class