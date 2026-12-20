Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class DotazioneController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Dotazione As Dotazione) As Dotazione
            Dim _StrSql As StringBuilder
            If (_Dotazione.ID > 0 AndAlso Not _Dotazione.IDPratica.HasValue AndAlso Not _Dotazione.IDFornitore.HasValue) OrElse _Dotazione.IDCollegamento.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    If Not _Dotazione.IDPratica.HasValue Then
                        If _Dotazione.IDFornitore.HasValue Then
                            _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriDotazioni Where IDCollegamentoFornitoreDotazione=" & _Dotazione.IDCollegamento)
                        Else
                            _StrSql = New StringBuilder("SELECT * FROM Dotazioni Where IDDotazione=" & _Dotazione.ID)
                        End If

                    Else
                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheDotazioniFornitori Where IDCollegamentoPraticaDotazioneFornitore=" & _Dotazione.IDCollegamento)
                    End If

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Dotazione.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _Dotazione = Inserisci(DM, _Dotazione)
            End If
            Return _Dotazione
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Dotazione As Dotazione) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Dotazione As Dotazione) As Dotazione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Dotazione.IdUtenteCreazione.HasValue Then _Dotazione.IdUtenteCreazione = _Dotazione.IDUtente
                If Not _Dotazione.DataCreazione.HasValue Then _Dotazione.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                If Not _Dotazione.IDPratica.HasValue Then
                    If _Dotazione.IDFornitore.HasValue Then
                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriDotazioni Where 1=2")
                    Else
                        _StrSql = New StringBuilder("SELECT * FROM Dotazioni Where 1=2")
                    End If
                Else
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheDotazioniFornitori where 1=2")
                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Dotazione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                If Not _Dotazione.IDPratica.HasValue AndAlso Not _Dotazione.IDFornitore.HasValue Then
                    _Dotazione.ID = CInt(DM.ExScalarSql("select @@identity"))
                Else
                    _Dotazione.IDCollegamento = CInt(DM.ExScalarSql("select @@identity"))
                End If

            End If
            Return _Dotazione
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetDotazioniUsate(ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal IdPratica As Integer?, ByVal IDFornitore As Integer?) As List(Of Dotazione)
            Dim _Lista As New List(Of Dotazione)
            Dim Dm As New DataManager
            Try
                GetDotazioniUsate(Dm, IDCollegamentoPraticaFornitore, IdPratica, IDFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Lista
        End Function
        Public Shared Function GetDotazioniUsate(ByVal DM As DataManager, ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal IdPratica As Integer?, ByVal IDFornitore As Integer?) As List(Of Dotazione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from Dotazioni D")
            _StrSql.Append(" INNER JOIN CollegamentiPraticheDotazioniFornitori CPDF ON D.IdDotazione=CPDF.IdDotazione")
            _StrSql.Append(" WHERE CPDF.IdFornitore=" & IDFornitore.ToString)
            _StrSql.Append(" AND CPDF.IDDatiDocPratica=" & IdPratica)
            _StrSql.Append(" AND CPDF.IDCollegamentoPraticaFornitore=" & IDCollegamentoPraticaFornitore)

            Return DotazioneController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetDotazioni() As List(Of Dotazione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from Dotazioni")
            _StrSql.Append(" Order by Dotazione")
            Return DotazioneController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetOggetto(ByVal IDDotazione As Integer) As Dotazione
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select * from Dotazioni WHERE IDDotazione=" & IDDotazione)

            Dim d As List(Of Dotazione) = GetLista(_StrSql.ToString)
            If d.Count = 1 Then
                Return d(0)
            Else
                Return Nothing
            End If

        End Function
        Public Shared Function GetDotazioni(ByVal IDFornitore As Integer?) As List(Of Dotazione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct IDCollegamentoFornitoreDotazione,D.*")
            _StrSql.Append(" from Dotazioni D")
            _StrSql.Append(" INNER JOIN CollegamentiFornitoriDotazioni CFD ON CFD.IDDotazione=D.IDDotazione")
            _StrSql.Append(" INNER JOIN Fornitori F ON CFD.IDFornitore=F.IDFornitore")
            _StrSql.Append(" Where F.IDFornitore=" & IDFornitore)
            _StrSql.Append(" Order by Dotazione")
            Return DotazioneController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetDotazioni(ByVal IDRegione As Integer?, ByVal IDProvincia As Integer?, ByVal IDTratta As Integer?, ByVal IDTipoFornitore As Integer?) As List(Of Dotazione)
            Dim _StrSql As New StringBuilder
            '_StrSql.Append("select distinct F.IDDotazione,D.Codice,D.Dotazione,D.IDTipoTariffario")
            '_StrSql.Append(" from  Dotazioni D")
            '_StrSql.Append(" INNER JOIN ")
            '_StrSql.Append("  (select distinct")
            '_StrSql.Append("  CFD.IDDotazione")
            '_StrSql.Append("  from")
            '_StrSql.Append("  CollegamentiFornitoriZone fz")
            '_StrSql.Append("  inner join tratte t on fz.idTratta=t.idTratta")
            'If IDProvincia.HasValue Or IDRegione.HasValue Then _StrSql.Append("  inner join comuni c on t.idcomune=c.idcomune")
            'If IDRegione.HasValue Then _StrSql.Append("  inner join province p on c.idprovincia=p.idprovincia")
            '_StrSql.Append("  INNER JOIN CollegamentiFornitoriDotazioni CFD  ON CFD.IDFornitore=FZ.IDFornitore")
            '_StrSql.Append("  Where 1=1")
            'If IDProvincia.HasValue Then _StrSql.Append(" AND c.IDProvincia=" & IDProvincia)
            'If IDTratta.HasValue Then _StrSql.Append(" AND t.IDTratta=" & IDTratta)
            'If IDRegione.HasValue Then _StrSql.Append(" AND p.IDRegione=" & IDRegione)
            '_StrSql.Append("  ) F ON D.IDDotazione=F.IDDotazione")
            '_StrSql.Append(" Order by Dotazione")
            Dim _Dotazioni As New List(Of Dotazione)
            Dim _Dotazione As Dotazione
            Dim DM As New DataManager()
            Try
                Dim _Hash As New List(Of SqlClient.SqlParameter)
                If Not GestioneOgetti.NothingOrMinValue(IDRegione) Then
                    _Hash.Add(New SqlClient.SqlParameter("@IDRegione", IDRegione))
                Else
                    _Hash.Add(New SqlClient.SqlParameter("@IDRegione", DBNull.Value))
                End If
                If Not GestioneOgetti.NothingOrMinValue(IDProvincia) Then
                    _Hash.Add(New SqlClient.SqlParameter("@IDProvincia", IDProvincia))
                Else
                    _Hash.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
                End If
                If Not GestioneOgetti.NothingOrMinValue(IDTratta) Then
                    _Hash.Add(New SqlClient.SqlParameter("@IDTratta", IDTratta))
                Else
                    _Hash.Add(New SqlClient.SqlParameter("@IDTratta", DBNull.Value))
                End If
                If Not GestioneOgetti.NothingOrMinValue(IDTipoFornitore) Then
                    _Hash.Add(New SqlClient.SqlParameter("@IDTipoFornitore", IDTipoFornitore))
                Else
                    _Hash.Add(New SqlClient.SqlParameter("@IDTipoFornitore", DBNull.Value))
                End If
                Dim DT As DataTable = DM.GetDataTableByProcedure("up_GetDotazioni", _Hash)
                For Each DR As DataRow In DT.Rows
                    _Dotazione = New Dotazione
                    _Dotazione.GetOggetto(DR)
                    _Dotazioni.Add(_Dotazione)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Dotazioni
            Return DotazioneController.GetLista(_StrSql.ToString)
        End Function
        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of Dotazione)
            Dim _Dotazioni As New List(Of Dotazione)
            Dim _Dotazione As Dotazione
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _Dotazione = New Dotazione
                    _Dotazione.GetOggetto(DR)
                    _Dotazioni.Add(_Dotazione)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Dotazioni
        End Function


#End Region

        'Public GetDota As IEnumerable(Of Dotazione) = _
        '    From dota In GetDotazioni()


        Public Shared Function RicercaDotazioni(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Dotazione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" * from Dotazioni")
            _StrSql.Append(" where 1=1 ")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Dotazione".ToLower
                        _StrSql.Append(" AND Dotazione like '%" & _HashTable(Prop).ToString & "%'")
                End Select
            Next
            _StrSql.Append(" Order by Dotazione")
            Return GetLista(_StrSql.ToString)
        End Function

    End Class
End Namespace
