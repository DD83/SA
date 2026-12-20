Imports System.Collections.Generic
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports System.Text

Namespace Controller.EntitaWorkFlow
    Public Class TracciaController

        Public Shared Function GetOggetto() As Traccia
            Return New Traccia
        End Function
        Public Shared Function GetOggetto(ByVal IDTraccia As Integer?) As Traccia
            Dim dm As New DataManager
            Dim t As Traccia
            Try
                t = GetOggetto(dm, IDTraccia)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                dm.Dispose()
            End Try
            Return t
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDTraccia As Integer?) As Traccia
            Dim _StrSql As New StringBuilder("SELECT * FROM Nastro with(nolock) inner join processi with(nolock) on nastro.idprocesso=processi.idprocesso where IDNastro=" & IDTraccia)
            Return GetTraccia(DM, _StrSql)
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDTraccia As Integer?) As Traccia
            Dim dm As New DataManager

            Dim t As Traccia
            Try
                t = GetOggetto(dm, IDUtente, IDTraccia)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                dm.Dispose()
            End Try
            Return t
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDTraccia As Integer?) As Traccia

            Dim _StrSql As New StringBuilder("")
            _StrSql.Append(" SELECT N.* ")
            _StrSql.Append(" FROM Nastro N with(nolock) ")
            _StrSql.Append(" INNER JOIN (")
            _StrSql.Append("  SELECT ND.IDNastro ")
            _StrSql.Append(" from NastroDestinatari ND with(nolock) ")
            _StrSql.Append(" inner JOIN RuoliOrganizzativi_Ruoli AS ROR  with(nolock) ON ROR.IDRuoloOrganizzativo = ND.IDRuoloOrganizzativoDestinatario and ND.IDNastro=" & IDTraccia)
            _StrSql.Append(" INNER JOIN UtentiCommittenti AS UC  with(nolock) on uc.idutente=" & IDUtente)
            _StrSql.Append("  and ROR.IDRuolo = UC.IDRuolo and ROR.finevalidita  is null ")
            _StrSql.Append(" UNION ")
            _StrSql.Append("  SELECT ND.IDNastro ")
            _StrSql.Append(" FROM NastroDestinatari AS ND with(nolock) ")
            _StrSql.Append(" INNER JOIN RuoliOrganizzativi_Utenti AS ROU  with(nolock) ON ROU.finevalidita is null ")
            _StrSql.Append(" 	and ROU.IDUtente=" & IDUtente & " and ROU.IDRuoloOrganizzativo = ND.IDRuoloOrganizzativoDestinatario and ND.IDNastro=" & IDTraccia)
            _StrSql.Append("  UNION  ")
            _StrSql.Append(" SELECT nd.IDNastro")
            _StrSql.Append("  FROM NastroDestinatari AS ND with(nolock) ")
            _StrSql.Append("  WHERE IDUtenteDestinatario =" & IDUtente & " and ND.IDNastro=" & IDTraccia & ") nd on n.idnastro=nd.IDNastro ")
            _StrSql.Append(" where N.IDNastro=" & IDTraccia)

            Return GetTraccia(DM, _StrSql)

        End Function
        Public Shared Function GetOggetto(ByVal IDDatiDocumento As Integer?, ByVal NomePasso As String, ByVal _TracciaStato As Traccia.StatiTraccia) As Traccia
            Dim dm As New DataManager

            Dim t As Traccia

            Try
                t = GetOggetto(dm, IDDatiDocumento, NomePasso, _TracciaStato)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                dm.Dispose()
            End Try
            Return t
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer, ByVal NomePasso As String, ByVal _TracciaStato As Traccia.StatiTraccia) As Traccia
            Return GetOggetto(DM, IDDatiDocumento, NomePasso, _TracciaStato, True)
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer, ByVal NomePasso As String, ByVal _TracciaStato As Traccia.StatiTraccia, ByVal CaricaTracceWorkflow As Boolean) As Traccia

            Dim _StrSql As New StringBuilder("SELECT Distinct N.* FROM Nastro N with (nolock)")
            _StrSql.Append(" INNER JOIN Step S with (nolock) ON N.IDStep=S.IDStep")
            _StrSql.Append(" INNER JOIN Processi P with (nolock) ON N.IDProcesso=P.IDProcesso")
            _StrSql.Append(" INNER JOIN WorkFlow W with (nolock) ON P.IDWorkFlow=W.IDWorkFlow")
            _StrSql.Append(" Where N.IDDatiDocumento=" & IDDatiDocumento.ToString)
            _StrSql.Append(" AND S.Nome='" & NomePasso & "'")
            Select Case _TracciaStato
                Case Traccia.StatiTraccia.Nuova
                    _StrSql.Append(" AND (N.InVerifica=0 OR N.InVerifica is null)")
                    _StrSql.Append(" AND (N.Inoltrata=0 OR N.Inoltrata is null)")
                    _StrSql.Append(" AND (N.Eseguito=0 OR N.Eseguito is null)")
                    _StrSql.Append(" AND (N.Annullato=0 OR N.Annullato is null)")
                Case Traccia.StatiTraccia.Eseguita
                    _StrSql.Append(" AND N.Eseguito=1")
                Case Traccia.StatiTraccia.Annullata
                    _StrSql.Append(" AND N.Annullato=1")
                Case Traccia.StatiTraccia.InVerifica
                    _StrSql.Append(" AND N.InVerifica=1")
                Case Traccia.StatiTraccia.Inoltrata
                    _StrSql.Append(" AND N.Inoltrata=1")
            End Select
            Dim _Traccia As Traccia = GetTraccia(DM, _StrSql)
            _Traccia.WorkFlow = WorkFlowController.getOggetto(CaricaTracceWorkflow, DM, -1, _Traccia.WorkFlow.ID)
            Return _Traccia
        End Function

        Private Shared Function GetTraccia(ByVal DM As DataManager, ByVal _StrSql As StringBuilder) As Traccia

            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager nullo", GretaEasyEccezione.TipiErrore.NULL)

            Dim _Traccia As Traccia = Nothing
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _Traccia = New Traccia
                _Traccia.GetOggetto(DT.Rows(0))

            Else
                Throw New GretaEasyEccezione("Traccia non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Traccia
        End Function

#Region "metodi shared"
        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _Traccia As Traccia) As Traccia
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            If _Traccia.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM Nastro with(nolock) where IDNastro=" & _Traccia.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Traccia.PutOggetto(DR)
                    _DM.UpdateDataTable(DT, _StrSql.ToString)
                End If
            Else
                _Traccia = Inserisci(_DM, _Traccia)
            End If
            Return _Traccia
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _Traccia As Traccia) As Boolean
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Try
                _Traccia.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Traccia.IdStato = Traccia.StatiTraccia.Annullata
                Aggiorna(_DM, _Traccia)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _Traccia As Traccia) As Traccia
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder("SELECT * FROM Nastro where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _Traccia.PutOggetto(DR)
            DT.Rows.Add(DR)
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            _Traccia.ID = CInt(_DM.ExScalarSql("select @@identity"))
            InserisciDestinatari(_DM, _Traccia)

            Return _Traccia
        End Function


        Private Shared Sub InserisciDestinatari(ByVal _DM As DataManager, ByVal _Traccia As Traccia)
            If _DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _StrSql As New StringBuilder("SELECT * FROM NastroDestinatari where 1=2")
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                For Each IdDestinatario As Integer In _Traccia.IDUtentiDestinatari
                    Dim DR As DataRow = DT.NewRow
                    DR("IDNastro") = _Traccia.ID
                    DR("IDUtenteDestinatario") = IdDestinatario
                    DT.Rows.Add(DR)
                Next
                For Each IdDestinatario As Integer In _Traccia.IDRuoliOrganizzativiDestinatari
                    Dim DR As DataRow = DT.NewRow
                    DR("IDNastro") = _Traccia.ID
                    DR("IDRuoloOrganizzativoDestinatario") = IdDestinatario
                    DT.Rows.Add(DR)
                Next
                _DM.UpdateDataTable(DT, _StrSql.ToString)
            End If
        End Sub
        Public Shared Function CaricaDestinatari(ByVal _IDTraccia As Integer?) As List(Of Integer?)
            Dim DM As New DataManager()
            Dim _ListDestinatari As New List(Of Integer?)
            Try
                _ListDestinatari = CaricaDestinatari(DM, _IDTraccia)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _ListDestinatari
        End Function

        Public Shared Function CaricaDestinatari(ByVal DM As DataManager, ByVal _IDTraccia As Integer?) As List(Of Integer?)

            Dim _StrSql As StringBuilder
            Dim _ListDestinatari As New List(Of Integer?)
            _StrSql = New StringBuilder
            _StrSql.Append("SELECT IDDestinatario From VistaDestinatariNastro Where IDNastro= " & _IDTraccia.ToString)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                If DR("IDDestinatario") IsNot DBNull.Value Then _
                    _ListDestinatari.Add(DR("IDDestinatario"))
            Next
            Return _ListDestinatari
        End Function

        Public Shared Function GetListaTracceProcesso(ByVal IDProcesso As Integer?) As PilaTracce(Of Traccia)
            Dim DM As New DataManager()
            Dim _Tracce As New PilaTracce(Of Traccia)
            Try
                _Tracce = GetListaTracceProcesso(DM, IDProcesso)

            Catch exG As GretaEasyEccezione
                Throw exG
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _Tracce
        End Function
        Public Shared Function GetListaTracceProcesso(ByVal DM As DataManager, ByVal IDProcesso As Integer?) As PilaTracce(Of Traccia)
            If dm Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As StringBuilder

            Dim _Tracce As New PilaTracce(Of Traccia)

            If IDProcesso > 0 Then
                _StrSql = New StringBuilder
                _StrSql.Append("SELECT N.*,S.Nome as NomeStep,UEsec.Nome as NomeUtenteEsecutore, UEsec.Cognome as CognomeUtenteEsecutore")
                _StrSql.Append(" ,W.Codice as WorkflowCodice,W.Descrizione as WorkflowDescrizione,UPresV.Nome as UtentePresaVisioneNome, UPresV.Cognome as UtentePresaVisioneCognome FROM Nastro N with(nolock) ")
                _StrSql.Append(" INNER JOIN Step S  with(nolock)  On N.IDStep=S.IDStep")
                _StrSql.Append(" INNER JOIN WorkFlow W  with(nolock) on s.IdWorkFlow=w.IdWorkFlow")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UEsec  with(nolock) On N.IDUtenteEsecutore=UEsec.IDUtente")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UPresV  with(nolock) On N.IDUtentePresaVisione=UPresV.IDUtente")
                _StrSql.Append(" Where IDProcesso=" & IDProcesso & " Order by IDNastro")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Traccia As New Traccia
                    _Traccia.GetOggetto(DR)
                    _Traccia.IDUtentiDestinatari = TracciaController.CaricaDestinatari(DM, _Traccia.ID)
                    _Tracce.Push(_Traccia)
                Next
            Else
                Throw New GretaEasyEccezione("IDProcesso non valorizzato", GretaEasyEccezione.TipiErrore.NULL)
            End If

            Return _Tracce
        End Function

        Public Shared Function GetListaTracceProcessiDocumento(ByVal IDDatiDocumento As Integer?) As PilaTracce(Of Traccia)
            Dim DM As New DataManager()
            Dim _Tracce As New PilaTracce(Of Traccia)
            Try
                _Tracce = GetListaTracceProcessiDocumento(DM, IDDatiDocumento)

            Catch exG As GretaEasyEccezione
                Throw exG
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _Tracce
        End Function
        Public Shared Function GetListaTracceProcessiDocumento(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer?) As PilaTracce(Of Traccia)
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As StringBuilder

            Dim _Tracce As New PilaTracce(Of Traccia)

            If IDDatiDocumento > 0 Then
                _StrSql = New StringBuilder
                _StrSql.Append("SELECT")
                _StrSql.Append(" N.*,S.Nome as NomeStep,")
                _StrSql.Append(" UEsec.Nome as NomeUtenteEsecutore, UEsec.Cognome as CognomeUtenteEsecutore,")
                _StrSql.Append(" UPresV.Nome as UtentePresaVisioneNome, UPresV.Cognome as UtentePresaVisioneCognome,")
                _StrSql.Append(" W.Codice as WorkflowCodice,W.Descrizione as WorkflowDescrizione")
                _StrSql.Append(" FROM Nastro N")
                _StrSql.Append(" INNER JOIN Step S On N.IDStep=S.IDStep")
                _StrSql.Append(" INNER JOIN WorkFlow W on s.IdWorkFlow=w.IdWorkFlow")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UEsec On N.IDUtenteEsecutore=UEsec.IDUtente")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UPresV On N.IDUtentePresaVisione=UPresV.IDUtente")
                _StrSql.Append(" Where N.IDDatiDocumento=" & IDDatiDocumento)
                _StrSql.Append(" Order by IDProcesso,IDNastro")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Traccia As New Traccia
                    _Traccia.GetOggetto(DR)
                    _Traccia.IDUtentiDestinatari = TracciaController.CaricaDestinatari(DM, _Traccia.ID)
                    _Tracce.Push(_Traccia)
                Next
            Else
                Throw New GretaEasyEccezione("IDProcesso non valorizzato", GretaEasyEccezione.TipiErrore.NULL)
            End If

            Return _Tracce
        End Function


        Public Shared Function GetListaTracceEseguite(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As List(Of Traccia)
            If Not IDUtente.HasValue Then Throw New GretaEasyEccezione("IDUtente non valorizzato", GretaEasyEccezione.TipiErrore.NULL)

            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select *")
            _StrSql.Append(" from Nastro N with(nolock) ")
            _StrSql.Append(" INNER JOIN Step S  with(nolock) ON S.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN WorkFlow w  with(nolock) ON s.IDWorkflow=w.IDWorkflow")
            _StrSql.Append(" Where")
            _StrSql.Append(" S.Nome<>'Inizio'")
            _StrSql.Append(" AND S.Nome<>'Fine'")
            _StrSql.Append(" AND Eseguito=1 And Annullato=0")
            _StrSql.Append(" AND N.IDUtente=" & IDUtente)
            _StrSql.Append(" AND w.IDCommittente=" & IDCommittente)

            Return GetListaTracce(_StrSql)

        End Function
        Public Shared Function GetListaTracceDaEseguire(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As List(Of Traccia)
            If Not IDUtente.HasValue Then Throw New GretaEasyEccezione("IDUtente non valorizzato", GretaEasyEccezione.TipiErrore.NULL)

            Dim _StrSql As New StringBuilder
            '_StrSql.Append("SELECT * from VistaAttivitaDaEseguire")
            '_StrSql.Append(" WHERE 1=1")
            '_StrSql.Append(" AND IDDestinatario=" & IDUtente)
            '_StrSql.Append(" AND IDCommittente=" & IDCommittente)
            '_StrSql.Append(" order by NomeTipoWorkFlow asc,IDStep asc,DataInserimento Desc")

            _StrSql.Append(" SELECT")
            _StrSql.Append(" N.IDNastro, ")
            _StrSql.Append(" N.DataPresaVisione, ")
            _StrSql.Append(" N.IDStep, ")
            _StrSql.Append(" N.DataInserimento, ")
            _StrSql.Append(" N.Star, ")
            _StrSql.Append(" N.Eseguito, ")
            _StrSql.Append(" N.Annullato, ")
            _StrSql.Append(" N.Inoltrata, ")
            _StrSql.Append(" N.InVerifica, ")
            _StrSql.Append(" N.Note, ")
            _StrSql.Append(" W.Nome as NomeTipoWorkFlow, ")
            _StrSql.Append(" W.IDWorkflow, ")
            _StrSql.Append(" W.Descrizione, ")
            _StrSql.Append(" DD.IDDatiDocumento, ")
            _StrSql.Append(" DD.IDDocumento, ")
            _StrSql.Append(" W.IDCommittente, ")
            _StrSql.Append(" D.Codice AS CodiceDocumento, ")
            _StrSql.Append(" D.Nome AS NomeDocumento, ")
            _StrSql.Append(" D.Fibonacci, ")
            _StrSql.Append(" S.Nome as NomeStep,")
            _StrSql.Append(" " & IDUtente & " as iddestinatario")
            _StrSql.Append(" from")
            _StrSql.Append(" (")
            _StrSql.Append(" SELECT ND.IDNastro ")
            _StrSql.Append(" FROM UtentiCommittenti AS UC  with(nolock) ")
            _StrSql.Append(" inner JOIN RuoliOrganizzativi_Ruoli AS ROR  with(nolock) ON uc.idutente=" & IDUtente & " and uc.idcommittente=" & IDCommittente & " and ROR.IDRuolo = UC.IDRuolo and ROR.finevalidita is null")
            _StrSql.Append(" inner JOIN NastroDestinatari AS ND with(nolock) ON ROR.IDRuoloOrganizzativo = ND.IDRuoloOrganizzativoDestinatario")
            _StrSql.Append(" UNION ")
            _StrSql.Append(" SELECT ND.IDNastro")
            _StrSql.Append(" FROM ")
            _StrSql.Append(" RuoliOrganizzativi_Utenti AS ROU  with(nolock) ")
            _StrSql.Append(" inner JOIN NastroDestinatari AS ND with(nolock) ON ROU.finevalidita is null and ROU.IDUtente=" & IDUtente & " and ROU.IDRuoloOrganizzativo = ND.IDRuoloOrganizzativoDestinatario")
            _StrSql.Append(" UNION ")
            _StrSql.Append(" SELECT nd.IDNastro")
            _StrSql.Append(" FROM NastroDestinatari AS ND with(nolock) ")
            _StrSql.Append(" WHERE IDUtenteDestinatario =" & IDUtente & "")
            _StrSql.Append(" ) nd")
            _StrSql.Append(" inner join VistaNastroDaEseguire AS N with(nolock) on nd.idnastro=n.IDNastro")
            _StrSql.Append(" INNER JOIN dbo.Step AS S  with(nolock) ON N.IDStep = S.IDStep")
            _StrSql.Append(" INNER JOIN dbo.Workflow AS W  with(nolock) ON s.IDWorkFlow = W.IDWorkflow and w.idcommittente=" & IDCommittente & "")
            _StrSql.Append(" INNER JOIN dbo.DatiDocumenti AS DD with(nolock) ON DD.Cancellato=0 and N.IDDatiDocumento = DD.IDDatiDocumento ")
            _StrSql.Append(" INNER JOIN dbo.Documenti AS D  with(nolock) ON DD.IDDocumento = D.IDDocumento")
            _StrSql.Append(" where S.IdTipoStep<>1")
            _StrSql.Append(" order by NomeTipoWorkFlow asc,IDStep asc,DataInserimento Desc")


            Return GetListaTracce(_StrSql)
        End Function
      
        
        Public Shared Function GetRicercaTracce(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Traccia)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Traccia)
            Dim _Traccia As Traccia

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" *")
            _StrSql.Append(" from VistaNastro ")
            _StrSql.Append(" where 1=1")

            If _IDUtente.HasValue Then
                _StrSql.Append(" AND (IDUtenteNastro=" & _IDUtente & " OR IDUtentePresaVisione=" & _IDUtente & ")")
            End If

            If _IDCommittente.HasValue Then _StrSql.Append("AND IDCommittente=" & _IDCommittente)

            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Eseguito".ToLower
                        _StrSql.Append(" AND Eseguito=" & Utility.Varie.CBoolean(_HashTable(Prop)).ToBit)
                    Case "Riferimento".ToLower
                        _StrSql.Append(" AND IDDatiDocumento='" & _HashTable(Prop).ToString & "'")
                    Case "CategoriaTipoWorkFlow".ToLower
                        _StrSql.Append(" AND IDCategoriaWorkflow=" & _HashTable(Prop).ToString & "")
                    Case "TipoWorkFlow".ToLower
                        _StrSql.Append(" AND IDWorkflow=" & _HashTable(Prop).ToString & "")
                    Case "CategoriaModelloDocumento".ToLower
                        _StrSql.Append(" AND IDTipoDocumento=" & _HashTable(Prop).ToString)
                    Case "ModelloDocumento".ToLower
                        _StrSql.Append(" AND IDDocumento=" & _HashTable(Prop).ToString)
                    Case "DataInserimentoDa".ToLower
                        _StrSql.Append(" AND CAST(FLOOR(CAST(DataInserimento AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & "'")
                    Case "DataInserimentoA".ToLower
                        _StrSql.Append(" AND CAST(FLOOR(CAST(DataInserimento AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            _StrSql.Append(" Order By DataInserimento desc")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _Traccia = New Traccia
                _Traccia.GetOggetto(dr)
                _Traccia.Documento.GetOggetto(dr)
                l.Add(_Traccia)
            Next

            Return l
        End Function


        Private Shared Function GetListaTracce(ByVal _StrSql As StringBuilder) As List(Of Traccia)
            Dim DM As New DataManager()
            Dim _Tracce As New List(Of Traccia)
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Traccia As New Traccia
                    _Traccia.GetOggetto(DR)
                    _Traccia.Documento.GetOggetto(DR)
                    _Traccia.Documento.ModelloDocumento.GetOggetto(DR)
                    _Traccia.WorkFlow.GetOggetto(DR)
                    _Traccia.WorkFlow.TipoWorkFlow.GetOggetto(DR)
                    _Traccia.Passo.GetOggetto(DR)
                    _Tracce.Add(_Traccia)
                Next
            Catch exG As GretaEasyEccezione
                Throw exG
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try

            Return _Tracce

        End Function
#End Region




    End Class
End Namespace
