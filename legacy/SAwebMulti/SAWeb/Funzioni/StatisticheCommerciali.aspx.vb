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
Partial Public Class StatisticheCommerciali
    Inherits PaginaBase

    Dim DallaData As DateTime?
    Dim AllaData As DateTime?
    Dim IDRegione As Integer?
    Dim Commerciale As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim PrimoGiornoDelMese As Date = DateAdd(DateInterval.Day, 1 - Day(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))), Date.Today)
            Dim UltimoGiornoDelMese As Date = DateAdd(DateInterval.Day, -1, PrimoGiornoDelMese)
            PrimoGiornoDelMese = DateAdd(DateInterval.Month, -1, PrimoGiornoDelMese)
            txt_dallaData.Text = PrimoGiornoDelMese
            txt_allaData.Text = UltimoGiornoDelMese

            If IdentitaCorrente.CodRuolo = "Com" Then
                txt_commerciale.Enabled = False
                txt_commerciale.Text = IdentitaCorrente.Persona.Denominazione
                StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioneCommerciale(IdentitaCorrente.ID).ToArray, "IDRegione", "Regione", True)
            Else
                StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "IDRegione", "Regione", True)
            End If
        End If


        DallaData = txt_dallaData.Text
        AllaData = txt_allaData.Text
        Commerciale = txt_commerciale.Text
        If IsNumeric(ddl_Regione.SelectedValue) Then IDRegione = ddl_Regione.SelectedValue


    End Sub
 
    Private Sub geabtn_Ricerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles geabtn_Ricerca.Click
        If IdentitaCorrente.CodRuolo = "Com" Then
            Dim ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, Nothing, Nothing, IdentitaCorrente.ID)

            gv_DettaglioCommerciale.DataSource = ds.Tables(0)
            gv_DettaglioCommerciale.DataBind()

        Else

            Dim ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, Nothing, Nothing, Nothing)

            gv_Commerciali.DataSource = ds.Tables(0)
            gv_Commerciali.DataBind()
            gv_Commerciali.SelectedIndex = -1

            gv_DettaglioCommerciale.DataSource = Nothing
            gv_DettaglioCommerciale.DataBind()
            gv_DettaglioCommerciale.SelectedIndex = -1

        End If

        gv_DettaglioPratiche.DataSource = Nothing
        gv_DettaglioPratiche.DataBind()

    End Sub




    Private Sub gv_Commerciali_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_Commerciali.RowCommand
        If e.CommandName = "Stampa" Then

            Dim rIndex As Integer = CType(e.CommandArgument, Integer)
            Dim IDFornitore As String = Me.gv_Commerciali.DataKeys(rIndex).Value.ToString()
            gv_Commerciali.SelectedIndex = rIndex

            Dim IDProvincia As Integer? = gv_DettaglioCommerciale.SelectedValue
            Dim _ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, Nothing, IDFornitore, Nothing)
            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "ResocontoCommerciale_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "ResCom"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New Controller.DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "ResocontoCommerciale.rdlc", _ds, True)
            
            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(gv_Commerciali, Me.GetType(), "SCRIPT", Script.ToString, True)

        End If
    End Sub

    Private Sub gv_Commerciali_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gv_Commerciali.SelectedIndexChanged

        Dim IDFornitore As Integer? = gv_Commerciali.SelectedValue
        Dim ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, Nothing, IDFornitore, Nothing)
        gv_DettaglioCommerciale.DataSource = ds.Tables(0)
        gv_DettaglioCommerciale.DataBind()
        gv_DettaglioCommerciale.SelectedIndex = -1

        gv_DettaglioPratiche.DataSource = Nothing
        gv_DettaglioPratiche.DataBind()
    End Sub

    Private Sub gv_DettaglioCommerciale_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_DettaglioCommerciale.RowCommand
        If e.CommandName = "Stampa" Then
            Dim rIndex As Integer = CType(e.CommandArgument, Integer)
            Dim IDProvincia As String = Me.gv_DettaglioCommerciale.DataKeys(rIndex).Value.ToString()
            gv_DettaglioCommerciale.SelectedIndex = rIndex

            Dim IdUtenteCommerciale As Integer?
            If IdentitaCorrente.CodRuolo = "Com" Then IdUtenteCommerciale = IdentitaCorrente.ID

            Dim IDFornitore As Integer? = gv_Commerciali.SelectedValue
            Dim _ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, IDProvincia, IDFornitore, IdUtenteCommerciale)
            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = "ResocontoCommercialeDettaglio_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = "ResComDet"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New Controller.DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "ResocontoCommercialeDettaglio.rdlc", _ds, True)

            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(gv_DettaglioCommerciale, Me.GetType(), "SCRIPT", Script.ToString, True)

        End If
    End Sub

    Private Sub gv_DettaglioCommerciale_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gv_DettaglioCommerciale.SelectedIndexChanged
        Dim IdUtenteCommerciale As Integer?
        If IdentitaCorrente.CodRuolo = "Com" Then IdUtenteCommerciale = IdentitaCorrente.ID

        Dim IDFornitore As Integer? = gv_Commerciali.SelectedValue
        Dim IDProvincia As Integer? = gv_DettaglioCommerciale.SelectedValue

        Dim ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, IDProvincia, IDFornitore, IdUtenteCommerciale)
        gv_DettaglioPratiche.DataSource = ds.Tables(0)
        gv_DettaglioPratiche.DataBind()
    End Sub

    Private Sub gv_DettaglioPratiche_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_DettaglioPratiche.PageIndexChanging
        Dim IdUtenteCommerciale As Integer?
        If IdentitaCorrente.CodRuolo = "Com" Then IdUtenteCommerciale = IdentitaCorrente.ID

        gv_DettaglioPratiche.PageIndex = e.NewPageIndex
        Dim IDFornitore As Integer? = gv_Commerciali.SelectedValue
        Dim IDProvincia As Integer? = gv_DettaglioCommerciale.SelectedValue
        Dim ds As DataSet = Statistiche.ResocontoCommerciali(DallaData, AllaData, IDRegione, Commerciale, IDProvincia, IDFornitore, IdUtenteCommerciale)
        gv_DettaglioPratiche.DataSource = ds.Tables(0)
        gv_DettaglioPratiche.DataBind()
    End Sub


End Class