
Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Controller
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAControl.Controlli


Partial Public Class ConfermaPagamenti
    Inherits PaginaBase



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim CodiceWF As String = Request("CodWF")
        Dim dm As New DataManager
        Try

            Select Case CodiceWF

                Case "InsPagCLO" : sz_generale.Descrizione = "Conferma pagamenti CLO"
                Case "InsPagCom" : sz_generale.Descrizione = "Conferma pagamenti Commerciali"
                Case "InsPagEnti" : sz_generale.Descrizione = "Conferma pagamenti Enti Proprietari"
                Case "InsPagCLOTra" : sz_generale.Descrizione = "Conferma pagamenti CLO progetto trasparenza"
                Case "InsPag118" : sz_generale.Descrizione = "Conferma pagamenti 118"
                Case "InsPagACI" : sz_generale.Descrizione = "Conferma pagamenti ACI"

            End Select

            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select n.idnastro as ID ,p.*,f.TipoFornitore as Tipo,Nominativo=f.Nominativo")
            If CodiceWF = "InsPag118" Then _StrSql.Append(" +isnull(' - '+Regione,'')+isnull(' - '+comune,'') ")
            _StrSql.Append(" from Nastro N")
            _StrSql.Append(" INNER JOIN Step  S ON S.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN Workflow  W ON S.IDWorkflow=W.IDWorkflow")
            _StrSql.Append(" INNER JOIN VistaDestinatariNastro V ON V.IDNAstro=N.IDNAstro")
            _StrSql.Append(" inner join Pagamenti p on n.iddatidocumento=p.iddatidocumento")
            _StrSql.Append(" inner join DatiDocumenti dd on p.iddatidocumento=dd.iddatidocumento")
            _StrSql.Append(" left outer join VistaFornitori f on p.idfornitore=f.idfornitore")
            _StrSql.Append(" left outer join VistaIndirizzi i on f.IDIndirizzoResidenza=i.IDIndirizzo ")
            _StrSql.Append(" Where")
            _StrSql.Append(" S.Nome not in ('Inizio','Fine')")
            _StrSql.Append(" AND Eseguito=0 And Annullato=0")
            _StrSql.Append(" AND dd.cancellato=0")
            _StrSql.Append(" AND V.IDDestinatario=" & Me.IdentitaCorrente.ID)
            _StrSql.Append(" and W.codice='" & CodiceWF & "'")
            _StrSql.Append(" order by f.Nominativo")

            dg_Fornitori.DataSource = dm.GetDataTable(_StrSql.ToString)
            dg_Fornitori.DataBind()

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub dg_Fornitori_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Fornitori.RowDataBound

        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim lbl_totaleMaturato As GeLabel = CType(e.Row.FindControl("lbl_totaleMaturato"), GeLabel)
                lbl_totaleMaturato.Text = FormatCurrency(CType(dg_Fornitori.DataSource, DataTable).Compute("sum(ImportoPagamento)", ""))
        End Select
    End Sub
End Class