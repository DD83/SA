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
Partial Public Class StatisticheConsultazioni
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
        End If

    End Sub

    Private Sub geabtn_Ricerca_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles geabtn_Ricerca.Click

        binda()

    End Sub

    Private Sub binda()

        Dim Sql As New StringBuilder
        Dim dm As New DataManager
        Try


            Sql.Append(" Select  ")
            Sql.Append(" u.Cognome+ISNULL(' '+u.nome,'') as Nominativo ")
            Sql.Append(" ,c.Oggetto ")
            Sql.Append(" ,convert(varchar(10),c.IDUtente)+'|'+Oggetto as chiave ")
            Sql.Append(" ,COUNT(*) as Visite ")
            Sql.Append(" from LogConsultazioni c ")
            Sql.Append(" inner join Utenti u on c.IDUtente=u.IDUtente ")
            Sql.Append(" where  ")
            Sql.Append(" CAST(FLOOR(CAST(c.data AS FLOAT)) AS DATETIME) between '" & CDate(txt_dallaData.ValoreDB) & "' and '" & CDate(txt_allaData.ValoreDB) & "'")
            'Sql.Append(" c.data between '" & CDate(txt_dallaData.ValoreDB) & "' and '" & CDate(txt_allaData.ValoreDB) & "' ")
            If Not String.IsNullOrEmpty(ddl_Tipologia.SelectedValue) Then Sql.Append(" and c.IDUtente in (select distinct uc.IDUtente from UtentiCommittenti uc inner join Ruoli r on uc.IDRuolo=r.IDRuolo where CodRuolo='" & ddl_Tipologia.SelectedValue & "') ")
            If Not String.IsNullOrEmpty(txt_Nominativo.Text) Then Sql.Append(" and u.Cognome+ISNULL(' '+u.nome,'') LIKE '" & txt_Nominativo.Text & "%'")
            Sql.Append(" group by  ")
            Sql.Append(" u.Cognome+ISNULL(' '+u.nome,'') ")
            Sql.Append(" ,c.Oggetto ")
            Sql.Append(" ,c.IDUtente ")
            Sql.Append(" order by COUNT(*) desc,u.Cognome+ISNULL(' '+u.nome,''),c.Oggetto ")

            Dim dt As DataTable = dm.GetDataTable(Sql.ToString)

            gv_Riepilogo.DataSource = dt
            gv_Riepilogo.DataBind()
            gv_Riepilogo.SelectedIndex = -1

            gv_Dettaglio.DataSource = Nothing
            gv_Dettaglio.DataBind()
            gv_Dettaglio.SelectedIndex = -1

        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub gv_Riepilogo_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Riepilogo.PageIndexChanging
        gv_Riepilogo.PageIndex = e.NewPageIndex
        binda()
    End Sub


    Private Sub gv_Riepilogo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gv_Riepilogo.RowCommand
        Dim rIndex As Integer = CType(e.CommandArgument, Integer)
        Dim Chiave As String = Me.gv_Riepilogo.DataKeys(rIndex).Value.ToString()
        gv_Riepilogo.SelectedIndex = rIndex


        Dim Chiavi As String() = Chiave.Split("|")
        If Chiavi.Count > 0 Then
            Dim IDUtente As Integer = Chiavi(0)
            Dim Documento As String = Chiavi(1)

            Dim Sql As New StringBuilder
            Dim dm As New DataManager
            Try

                Sql.Append(" Select ")
                Sql.Append(" c.ID ")
                Sql.Append(" ,dd.numero ")
                Sql.Append(" ,dd.Anno ")
                Sql.Append(" ,dd.DataDocumento ")
                Sql.Append(" ,c.Data ")
                Sql.Append(" ,c.IDUtente ")
                Sql.Append(" ,c.IndirizzoIP ")
                Sql.Append(" ,c.Oggetto ")
                Sql.Append(" ,u.Cognome+ISNULL(' '+u.nome,'') as Nominativo ")
                Sql.Append(" from LogConsultazioni c ")
                Sql.Append(" inner join DatiDocumenti dd on c.ID=dd.IDDatiDocumento ")
                Sql.Append(" inner join Utenti u on c.IDUtente=u.IDUtente ")
                Sql.Append(" where  ")
                Sql.Append(" c.IDUtente=" & IDUtente)
                Sql.Append(" and c.Oggetto='" & Documento & "'")
                Sql.Append(" AND CAST(FLOOR(CAST(c.data AS FLOAT)) AS DATETIME) between '" & CDate(txt_dallaData.ValoreDB) & "' and '" & CDate(txt_allaData.ValoreDB) & "'")
                'Sql.Append(" and c.data between '" & CDate(txt_dallaData.ValoreDB) & "' and '" & CDate(txt_allaData.ValoreDB) & "' ")
                Sql.Append(" order by c.Data desc ")

                Dim _ds As DataSet = dm.GetDataSet(Sql.ToString)
                _ds.Tables(0).TableName = "ResocontoConsultazioni_Dettaglio"

                Select Case e.CommandName.ToLower

                    Case "stampa"
                        Dim _Stampa As New Stampa
                        _Stampa.Risorsa.NomeFile = "ResocontoConsultazioni_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
                        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                        _Stampa.Risorsa.Chiave3 = "ResConsu"
                        _Stampa.Risorsa.Chiave4 = "pdf"
                        _Stampa.Risorsa.Versione = 999
                        Dim d As New Controller.DocumentoController
                        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "ResocontoConsultazioni.rdlc", _ds, True)

                        Dim Script As New StringBuilder
                        Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

                        ScriptManager.RegisterClientScriptBlock(gv_Riepilogo, Me.GetType(), "SCRIPT", Script.ToString, True)

                    Case "select"

                        ViewState("DtDettaglio") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_ds.Tables(0))

                        gv_Dettaglio.DataSource = _ds.Tables(0)
                        gv_Dettaglio.DataBind()
                        gv_Dettaglio.SelectedIndex = -1
                End Select

            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
        Else
            gv_Dettaglio.DataSource = Nothing
            gv_Dettaglio.DataBind()
            gv_Dettaglio.SelectedIndex = -1
        End If

    End Sub

    Private Sub gv_Dettaglio_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Dettaglio.PageIndexChanging

        Dim dtDettaglio As DataTable = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(CInt(ViewState("DtDettaglio")))
        gv_Dettaglio.PageIndex = e.NewPageIndex
        gv_Dettaglio.DataSource = dtDettaglio
        gv_Dettaglio.DataBind()

    End Sub
End Class