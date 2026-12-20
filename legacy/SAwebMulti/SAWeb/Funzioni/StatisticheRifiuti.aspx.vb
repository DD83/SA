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
Imports SAWeb.Componenti
Imports System.IO

Partial Public Class StatisticheRifiuti
    Inherits PaginaBase




    Public Property IDFornitore() As Integer?
        Get
            Return ViewState("IDFornitore")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDFornitore") = Value
        End Set
    End Property
    Public Property IDGestore() As Integer?
        Get
            Return ViewState("IDGestore")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDGestore") = Value
        End Set
    End Property

    Public Property IDFornitoreSelezionato() As Integer?
        Get
            Return ViewState("IDFornitoreSelezionato")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDFornitoreSelezionato") = Value
        End Set
    End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
            PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
            txt_dallaData.Text = PrimoGiornoDelMese
            txt_allaData.Text = UltimoGiornoDelMese
        End If


    End Sub

    Private Sub geabtn_Ricerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles geabtn_Ricerca.Click

        If String.IsNullOrWhiteSpace(AUT_CLO.Text) AndAlso String.IsNullOrWhiteSpace(AUT_FE.Text) Then IDFornitore = Nothing
        If String.IsNullOrWhiteSpace(AUT_Gestore.Text) Then IDGestore = Nothing

        Dim ds As DataSet = Statistiche.StatisticheRifiuti(txt_dallaData.ValoreDB, txt_allaData.ValoreDB, IDFornitore, IDGestore)


        ViewState("ds") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(ds)
        gv_Fornitori.DataSource = ds.Tables(1)
        gv_Fornitori.DataBind()
        gv_Fornitori.SelectedIndex = -1


        gv_DettaglioPratiche.DataSource = Nothing
        gv_DettaglioPratiche.DataBind()

        cmd_stampa.Visible = True
        cmd_exportSuExcel.Visible = True

    End Sub

    Private Sub gv_Fornitori_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Fornitori.PageIndexChanging
        Dim ds As DataSet = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("ds"))
        gv_Fornitori.PageIndex = e.NewPageIndex
        gv_Fornitori.DataSource = ds.Tables(1)
        gv_Fornitori.DataBind()
        gv_Fornitori.SelectedIndex = -1
    End Sub



    Private Sub gv_Fornitori_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gv_Fornitori.SelectedIndexChanged


        IDFornitoreSelezionato = gv_Fornitori.SelectedValue
        Dim ds As DataSet = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("ds"))

        gv_DettaglioPratiche.Caption = "Pratiche relative a: " & ds.Tables(2).Select("IDFornitore=" & IDFornitoreSelezionato)(0)("Fornitore")

        gv_DettaglioPratiche.DataSource = ds.Tables(2).Select("IDFornitore=" & IDFornitoreSelezionato)
        gv_DettaglioPratiche.DataBind()
        gv_DettaglioPratiche.SelectedIndex = -1


    End Sub




    Private Sub gv_DettaglioPratiche_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_DettaglioPratiche.PageIndexChanging

        Dim ds As DataSet = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("ds"))

        gv_DettaglioPratiche.PageIndex = e.NewPageIndex

        'gv_DettaglioPratiche.Caption = "Pratiche relative a: " & ds.Tables(2).Select("IDFornitore=" & IDFornitore)(0)("Fornitore")

        gv_DettaglioPratiche.DataSource = ds.Tables(2).Select("IDFornitore=" & IDFornitoreSelezionato)
        gv_DettaglioPratiche.DataBind()

    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        'Dim Dm As New SAApplication.DataManager()
        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Select Case _aut.ID.ToLower
                Case "AUT_CLO".ToLower, "AUT_FE".ToLower
                    IDFornitore = CInt(_aut.ValoreDB)
                Case "AUT_Gestore".ToLower
                    IDGestore = CInt(_aut.ValoreDB)
            End Select
        Catch ex As Exception
        Finally
            'Dm.Dispose()
        End Try
    End Sub


    Private Sub cmd_stampa_Click(sender As Object, e As System.EventArgs) Handles cmd_stampa.Click

        Dim ds As DataSet = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("ds"))



        Dim _Stampa As New Stampa
        _Stampa.FileStampa = "StatisticheRifiuti.rdlc"
        _Stampa.Risorsa.NomeFile = "StatisticheRifiuti_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = "StatRif"
        _Stampa.Risorsa.Chiave4 = "pdf"
        _Stampa.Risorsa.Versione = 999
        Dim d As New Controller.DocumentoController
        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "StatisticheRifiuti.rdlc", ds, True)


        Dim Script As New StringBuilder
        Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

        ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)
    End Sub

    Private Sub cmd_exportSuExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_exportSuExcel.Click


        Dim _MS As New MemoryStream
        Dim _ds As DataSet = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("ds"))
        If _ds IsNot Nothing Then

            SAApplication.Utility.Excel.EsportaInExcel(_ds.Tables("Titolo").Rows(0)(0), _ds.Tables("ListaFornitori"), _MS)
            _MS.Close()

            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "StatisticheRifiuti_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".xls"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "StatRif"
            _Stampa.Risorsa.Chiave4 = "xls"
            _Stampa.Risorsa.Versione = 999
            _Stampa.Risorsa.ByteData = _MS.ToArray

            RisorsaController.Aggiorna(_Stampa.Risorsa, False)


            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)
        End If
    End Sub

End Class