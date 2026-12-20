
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


Partial Public Class ConfermaAttivazioniEnti
    Inherits PaginaBase



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim CodStato As String = Request("CodStato")
        Dim dm As New DataManager
        Try

            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select n.idnastro as ID ,case when numero is null then convert(varchar(20),dd.iddatidocumento) else dd.Numero+'/'+convert(varchar(10),dd.anno) end as Numero ,U.Cognome+isnull(' ' +u.nome,'') as EnteProposto,r.Cognome+isnull(' ' +r.nome,'') as Richiedente ")
            _StrSql.Append(" from Nastro N")
            _StrSql.Append(" INNER JOIN Step  S ON S.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN Workflow  W ON S.IDWorkflow=W.IDWorkflow")
            _StrSql.Append(" inner join AttivazioniEnti A on n.iddatidocumento=A.iddatidocumento")
            _StrSql.Append(" inner join DatiDocumenti dd on A.iddatidocumento=dd.iddatidocumento")
            _StrSql.Append(" left outer join DocumentiStati ds on dd.IDStatoDocumento=ds.IDStatoDocumento")
            _StrSql.Append(" left outer join Utenti U on A.IDUtenteEnte=U.IDUtente")
            _StrSql.Append(" left outer join Utenti r on dd.IDUtente=r.IDUtente")
            _StrSql.Append(" Where")
            _StrSql.Append(" S.Nome not in ('Inizio','Fine')")
            _StrSql.Append(" AND Eseguito=0 And Annullato=0")
            _StrSql.Append(" AND dd.cancellato=0")
            If String.IsNullOrEmpty(CodStato) Then
                _StrSql.Append(" AND dd.IDUtente=" & Me.IdentitaCorrente.ID)
                sz_generale.Descrizione = "Conferma di attivazione ente"
                _StrSql.Append(" AND (ds.Codice='' or ds.Codice is null)")
            Else
                sz_generale.Descrizione = "Conferma richiesta di attivazione ente"
                _StrSql.Append(" AND ds.Codice='" & CodStato & "'")
            End If
            _StrSql.Append(" order by r.Cognome+isnull(' ' +r.nome,''),U.Cognome+isnull(' ' +u.nome,'')")

            dg_Richieste.DataSource = dm.GetDataTable(_StrSql.ToString)
            dg_Richieste.DataBind()

        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try
    End Sub

End Class