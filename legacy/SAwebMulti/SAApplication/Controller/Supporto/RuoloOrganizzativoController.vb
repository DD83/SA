Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Eccezioni
Imports System.Configuration

Namespace Controller.Supporto
    Public Class RuoloOrganizzativoController
#Region "GetOggetto"
        Public Shared Function getOggetto(ByVal IDRuoloOrganizzativo As Integer?) As RuoloOrganizzativo
            Dim Dm As New DataManager
            Try
                Return getOggetto(Dm, IDRuoloOrganizzativo)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDRuoloOrganizzativo As Integer?) As RuoloOrganizzativo
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _RuoloOrganizzativo As New RuoloOrganizzativo

            _RuoloOrganizzativo.ID = IDRuoloOrganizzativo
            Dim _StrSql As New StringBuilder("select * from")
            _StrSql.Append(" VistaRuoliOrganizzativi V")
            _StrSql.Append(" LEFT OUTER JOIN Logins L ON V.IDUtente=L.IDUtente")
            _StrSql.Append(" Where IDRuoloOrganizzativo =" & IDRuoloOrganizzativo)
            _StrSql.Append("  and (FineValidita>=dbo.PT_getdate() OR FineValidita is null)")
            '_StrSql.Append(" and datainizio is not null") 'By Marco prende anche quelli che non hanno date!
            _StrSql.Append(" and (DataFine>=dbo.PT_getdate() OR DataFine is null) Order by IDRuolo")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _RuoloOrganizzativo.GetOggetto(DT.Rows(0))
                Dim _Appo As Integer? = Nothing
                For Each DR As DataRow In DT.Rows
                    Dim _Utente As New Utente
                    _Utente.GetOggetto(DR)
                    _Utente.Persona.GetOggetto(DR)
                    If DR("IDRuolo") Is DBNull.Value Then
                        If DR("IDUtente") IsNot DBNull.Value Then
                            Dim IDUtente As Integer = DR("IDUtente")
                            If _RuoloOrganizzativo.Utenti.FindIndex(Function(u) u.Persona.ID = IDUtente) = -1 Then
                                _RuoloOrganizzativo.Utenti.Add(_Utente)
                            End If
                        End If
                    Else
                        If _Appo Is Nothing OrElse _Appo <> Integer.Parse(DR("IDRuolo")) Then
                            Dim _Ruolo As New Ruolo
                            _Ruolo.GetOggetto(DR)
                            _RuoloOrganizzativo.Ruoli.Add(_Ruolo)
                            _Appo = DR("IDRuolo")
                        End If
                        _RuoloOrganizzativo.Ruoli.Find(Function(R) R.ID = _Appo).Utenti.Add(_Utente)

                    End If

                Next


            Else
                Throw New GretaEasyEccezione("RuoloOrganizzativo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If

            Return _RuoloOrganizzativo
        End Function
#End Region
#Region "Implementate"
        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _RuoloOrganizzativo As RuoloOrganizzativo) As RuoloOrganizzativo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _RuoloOrganizzativo.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM RuoliOrganizzativi where IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _RuoloOrganizzativo.PutOggetto(DR)
                    _DM.UpdateDataTable(DT, _StrSql.ToString)

                    If _RuoloOrganizzativo.SalvataggioCompleto Then
                        _StrSql = New StringBuilder("SELECT * FROM RuoliOrganizzativi_Utenti where IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID & " AND FineValidita is null")
                        DT = _DM.GetDataTable(_StrSql.ToString)
                        DR = Nothing
                        For Each _utente As Utente In _RuoloOrganizzativo.Utenti
                            Dim DRArray() As DataRow = DT.Select("IDUtente=" & _utente.ID)
                            If DRArray Is Nothing OrElse DRArray.Count = 0 Then
                                DR = DT.NewRow
                                DR("IDUtente") = _utente.ID
                                DR("IDRuoloOrganizzativo") = _RuoloOrganizzativo.ID
                                DR("InizioValidita") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                DT.Rows.Add(DR)
                            End If
                        Next
                        For Each DR In DT.Rows
                            Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDutente"))
                            Dim index As Integer = _RuoloOrganizzativo.Utenti.FindIndex(Function(_utente) _utente.ID = ValoreDaCercare)
                            If index = -1 Then
                                DR("FineValidita") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            End If
                        Next
                        _DM.UpdateDataTable(DT, _StrSql.ToString)

                        _StrSql = New StringBuilder("SELECT * FROM RuoliOrganizzativi_Ruoli where IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID & " AND FineValidita is null")
                        DT = _DM.GetDataTable(_StrSql.ToString)
                        DR = Nothing

                        For Each _ruolo As Ruolo In _RuoloOrganizzativo.Ruoli
                            Dim DRArray() As DataRow = DT.Select("IDRuolo=" & _ruolo.ID)
                            If DRArray Is Nothing OrElse DRArray.Count = 0 Then
                                DR = DT.NewRow
                                DR("IDRuolo") = _ruolo.ID
                                DR("IDRuoloOrganizzativo") = _RuoloOrganizzativo.ID
                                DR("InizioValidita") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                DT.Rows.Add(DR)
                            End If
                        Next
                        For Each DR In DT.Rows
                            Dim ValoreDaCercare As Integer? = Integer.Parse(DR("IDRuolo"))
                            Dim index As Integer = _RuoloOrganizzativo.Ruoli.FindIndex(Function(_ruolo) _ruolo.ID = ValoreDaCercare)
                            If index = -1 Then
                                DR("FineValidita") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            End If
                        Next
                        _DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _RuoloOrganizzativo = Inserisci(_DM, _RuoloOrganizzativo)
            End If
            Return _RuoloOrganizzativo
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _RuoloOrganizzativo As RuoloOrganizzativo) As Boolean
            Try
                _RuoloOrganizzativo.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Aggiorna(_DM, _RuoloOrganizzativo)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _RuoloOrganizzativo As RuoloOrganizzativo) As RuoloOrganizzativo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder("SELECT * FROM RuoliOrganizzativi where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _RuoloOrganizzativo.PutOggetto(DR)
            DT.Rows.Add(DR)
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            _RuoloOrganizzativo.ID = CInt(_DM.ExScalarSql("select @@identity"))

            _StrSql = New StringBuilder("SELECT * FROM RuoliOrganizzativi_Utenti where IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID)
            DT = _DM.GetDataTable(_StrSql.ToString)
            DR = Nothing
            For Each _utente As Utente In _RuoloOrganizzativo.Utenti
                DR = DT.NewRow
                DR("IDUtente") = _utente.ID
                DR("IDRuoloOrganizzativo") = _RuoloOrganizzativo.ID
                DR("InizioValidita") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                DT.Rows.Add(DR)
            Next
            _DM.UpdateDataTable(DT, _StrSql.ToString)

            _StrSql = New StringBuilder("SELECT * FROM RuoliOrganizzativi_Ruoli where IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID)
            DT = _DM.GetDataTable(_StrSql.ToString)
            DR = Nothing
            For Each _ruolo As Ruolo In _RuoloOrganizzativo.Ruoli
                DR = DT.NewRow
                DR("IDRuolo") = _ruolo.ID
                DR("IDRuoloOrganizzativo") = _RuoloOrganizzativo.ID
                DR("InizioValidita") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                DT.Rows.Add(DR)
            Next
            _DM.UpdateDataTable(DT, _StrSql.ToString)

            Return _RuoloOrganizzativo
        End Function
        Public Shared Function AggiornaCollegamenti(ByVal DM As DataManager, ByVal _IDOrganigramma As Integer, ByVal ListaRuoli As List(Of RuoloOrganizzativo)) As List(Of RuoloOrganizzativo)
            Dim _StrSql As New StringBuilder("select CRO.*  from CollegamentoRuoloOrganizzativo CRO")
            _StrSql.Append(" where CRO.IDOrganigramma=" & _IDOrganigramma)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim IdStepDa As Integer = CInt(DR("IDCollegamentoDa"))
                Dim IdStepA As Integer = CInt(DR("IDCollegamentoA"))
                Dim index As Integer = ListaRuoli.FindIndex(Function(P) P.ID = IdStepDa)
                Dim indexFiglio As Integer = ListaRuoli.FindIndex(Function(P) P.ID = IdStepA)
                If index = -1 Then
                    DR.Delete()
                Else
                    If ListaRuoli(index).RuoliOrganizzativiFigli.Contains(CInt(DR("IDCollegamentoA"))) Then
                        DR("LatoInizio") = "A"
                        DR("LatoFine") = "B"
                    Else
                        DR.Delete()
                    End If
                End If

            Next
            For Each _RuoloOrganizzativo As RuoloOrganizzativo In ListaRuoli
                For Each _IDRuoloOrganizzativoFiglio As Integer In _RuoloOrganizzativo.RuoliOrganizzativiFigli
                    Dim DRArr() As DataRow = DT.Select(" IDCollegamentoDa=" & _RuoloOrganizzativo.ID & " AND IDCollegamentoA=" & _IDRuoloOrganizzativoFiglio)
                    If DRArr.Length = 0 Then
                        Dim pIdRuoloOrganizzativoFiglio As Integer = _IDRuoloOrganizzativoFiglio
                        Dim _RuoloOrganizzativoFiglio As RuoloOrganizzativo = ListaRuoli.Find(Function(P) P.ID = pIdRuoloOrganizzativoFiglio)
                        Dim DR As DataRow = DT.NewRow
                        DR("IDCollegamentoDa") = _RuoloOrganizzativo.ID
                        DR("IDCollegamentoA") = _IDRuoloOrganizzativoFiglio
                        DR("LatoInizio") = "A"
                        DR("LatoFine") = "B"
                        DR("IDOrganigramma") = _IDOrganigramma
                        DT.Rows.Add(DR)
                    End If
                Next
            Next
            DM.UpdateDataTable(DT, _StrSql.ToString)
            Return ListaRuoli
        End Function
#End Region
#Region "Liste"
        Public Shared Function ListaRuoliOrganizzativi(ByVal IDOrganigramma As Integer) As List(Of RuoloOrganizzativo)
            Dim DM As New DataManager
            Try
                Return ListaRuoliOrganizzativi(DM, IDOrganigramma)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return Nothing
        End Function
        Public Shared Function ListaRuoliOrganizzativi(ByVal DM As DataManager, ByVal IDOrganigramma As Integer) As List(Of RuoloOrganizzativo)
            Dim _StrSql As String = "SELECT  RO.*,CRO.IDCollegamentoDa,CRO.IDCollegamentoA FROM RuoliOrganizzativi RO " &
                " LEFT OUTER JOIN CollegamentoRuoloOrganizzativo CRO ON RO.IDRuoloOrganizzativo=CRO.IDCollegamentoDa  AND  CRO.IDOrganigramma=" & IDOrganigramma &
                " WHERE RO.IDTipo NOT IN (2, 3) AND RO.IDOrganigramma=" & IDOrganigramma

            Dim l As New List(Of RuoloOrganizzativo)
            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            Dim RuoloOrg As New RuoloOrganizzativo
            For Each DR As DataRow In DT.Rows
                If Not RuoloOrg.ID.HasValue OrElse Not RuoloOrg.ID.Equals(DR("IDRuoloOrganizzativo")) Then
                    If RuoloOrg.ID.HasValue Then l.Add(RuoloOrg)
                    RuoloOrg = New RuoloOrganizzativo
                    RuoloOrg.GetOggetto(DR)
                End If
                If DR("IDCollegamentoA") IsNot DBNull.Value Then RuoloOrg.RuoliOrganizzativiFigli.Add(DR("IDCollegamentoA"))
            Next
            If RuoloOrg.ID.HasValue Then l.Add(RuoloOrg)
            Return l
        End Function
        Public Shared Function CaricaRuoliUtenti(ByVal DM As DataManager, ByVal _RuoloOrganizzativo As RuoloOrganizzativo) As RuoloOrganizzativo
            Dim _StrSql As String = "SELECT distinct  * FROM RuoliOrganizzativi_Ruoli ROR " &
            " INNER JOIN Ruoli R ON ROR.IDRuolo=R.IDRuolo" &
                " WHERE  IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID
            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                Dim _Ruolo As New Ruolo
                _Ruolo.GetOggetto(DR)
                _RuoloOrganizzativo.Ruoli.Add(_Ruolo)
            Next
            _StrSql = "SELECT  * FROM RuoliOrganizzativi_Utenti ROU " &
            " Inner join Utenti U on ROU.IDUtente=U.IDUtente" &
                " WHERE  IDRuoloOrganizzativo=" & _RuoloOrganizzativo.ID & " and (FineValidita>=dbo.PT_getdate() OR FineValidita is null)"
            DT = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                Dim _Utente As New Utente
                _Utente.GetOggetto(DR)
                _Utente.Persona.GetOggetto(DR)
                _RuoloOrganizzativo.Utenti.Add(_Utente)
            Next
            Return _RuoloOrganizzativo
        End Function
#End Region
    End Class
End Namespace
