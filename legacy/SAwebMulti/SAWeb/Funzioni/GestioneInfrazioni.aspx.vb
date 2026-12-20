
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


Partial Public Class GestioneInfrazioni
    Inherits PaginaBase



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim NomeStep As String = Request("NomeStep")

        Select Case NomeStep

            Case "Conferma" : sz_generale.Descrizione = "Conferma infrazioni CLO"
            Case "Lavorazione" : sz_generale.Descrizione = "Gestione infrazioni CLO"

        End Select

        Dim dm As New DataManager
        Try

            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select n.idnastro as ID  ")
            _StrSql.Append(" ,dd.Numero ")
            _StrSql.Append(" ,dd.Anno ")
            _StrSql.Append(" ,p.NumeroPratica ")
            _StrSql.Append(" ,p.DataSinistro ")
            _StrSql.Append(" ,p.Comune ")
            _StrSql.Append(" ,f.Nominativo ")
            _StrSql.Append(" from Nastro N ")
            _StrSql.Append(" INNER JOIN Step  S ON S.IDStep=N.IDStep ")
            _StrSql.Append(" INNER JOIN Workflow  W ON S.IDWorkflow=W.IDWorkflow ")
            _StrSql.Append(" inner join Infrazioni i on n.iddatidocumento=i.iddatidocumento ")
            _StrSql.Append(" inner join DatiDocumenti dd on i.iddatidocumento=dd.iddatidocumento ")
            '_StrSql.Append(" inner join DocumentiStati ds on dd.idStatodocumento=ds.idStatodocumento ")
            _StrSql.Append(" inner join VistaFornitori f on i.idfornitore=f.idfornitore ")
            _StrSql.Append(" inner join ( ")
            _StrSql.Append(" select distinct di.IDDatiDocInfrazione,p.Numero as NumeroPratica,p.Comune,p.DataCreazione as DataSinistro ")
            _StrSql.Append(" from DettagliInfrazioni di ")
            _StrSql.Append(" inner join VistaPratiche p on di.IDDatiDocPratica=p.IDDatiDocumento ")
            _StrSql.Append(" ) p on i.IDDatiDocumento=p.IDDatiDocInfrazione ")
            _StrSql.Append(" Where  ")
            _StrSql.Append(" S.Nome ='" & NomeStep & "'")
            _StrSql.Append(" AND Eseguito=0 And Annullato=0 ")
            _StrSql.Append(" AND dd.cancellato=0 ")
            '_StrSql.Append(" AND ds.CodiceStato<>'3' ")
            _StrSql.Append(" and W.codice='Infrazione' ")
            _StrSql.Append(" order by f.Nominativo ")

            dg_Fornitori.DataSource = dm.GetDataTable(_StrSql.ToString)
            dg_Fornitori.DataBind()

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub

    'Private Sub dg_Fornitori_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Fornitori.RowDataBound

    '    Select Case e.Row.RowType
    '        Case DataControlRowType.Footer
    '            Dim lbl_totaleMaturato As GeLabel = CType(e.Row.FindControl("lbl_totaleMaturato"), GeLabel)
    '            lbl_totaleMaturato.Text = FormatCurrency(CType(dg_Fornitori.DataSource, DataTable).Compute("sum(ImportoPagamento)", ""))
    '    End Select
    'End Sub
End Class