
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


Partial Public Class ConfermaAnticipoFatture
    Inherits PaginaBase



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim dm As New DataManager
        Try
            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select n.idnastro as ID ,f.*,cc.descrizione as Banca")
            _StrSql.Append(" from Nastro N")
            _StrSql.Append(" INNER JOIN Step  S ON S.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN Workflow  W ON S.IDWorkflow=W.IDWorkflow")
            _StrSql.Append(" INNER JOIN VistaDestinatariNastro V ON V.IDNAstro=N.IDNAstro")
            _StrSql.Append(" inner join AnticipiFatture f on n.iddatidocumento=f.iddatidocumento")
            _StrSql.Append(" inner join datidocumenti dd on n.iddatidocumento=dd.iddatidocumento")
            _StrSql.Append(" inner join ContiCorrenti cc on f.idContoCorrente=cc.idContoCorrente")
            _StrSql.Append(" Where")
            _StrSql.Append(" S.Nome not in ('Inizio','Fine')")
            _StrSql.Append(" AND Eseguito=0 And Annullato=0")
            _StrSql.Append(" AND dd.cancellato=0")
            _StrSql.Append(" AND V.IDDestinatario=" & Me.IdentitaCorrente.ID)
            _StrSql.Append(" and W.codice='AntFat'")
            _StrSql.Append(" order by cc.descrizione ,f.iddatidocumento")

            dg_Flussi.DataSource = dm.GetDataTable(_StrSql.ToString)
            dg_Flussi.DataBind()

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub

End Class