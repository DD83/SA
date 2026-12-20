Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica

Imports System.Text

Namespace Controller

    Public Class CommittenteController

#Region "GetOggetto"
        Public Shared Function GetOggetto(ByVal IDCommittente As Integer?) As Committente
            Dim DM As New DataManager
            Dim _Committente As Committente = Nothing
            Try
                _Committente = CommittenteController.GetOggetto(DM, IDCommittente)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Committente
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDCommittente As Integer?) As Committente
            Dim _StrSql As StringBuilder
            Dim _Committente As Committente = Nothing
            Try
                _Committente = New Committente
                _Committente.ID = IDCommittente
                _StrSql = New StringBuilder

                _StrSql.Append("Select")
                _StrSql.Append(" c.*")
                '_StrSql.Append(" c.IDCommittente")
                '_StrSql.Append(" ,c.Sigla")
                '_StrSql.Append(" ,c.IDUltimaModifica")
                '_StrSql.Append(" ,c.DataUltimaModifica")
                '_StrSql.Append(" ,c.IDGestore")
                '_StrSql.Append(" ,c.CodiceSIA")
                '_StrSql.Append(" ,c.IDUfficioRegistro")
                '_StrSql.Append(" ,c.UltimoAnnoConsolidato")
                '_StrSql.Append(" ,c.Protocollazione")
                '_StrSql.Append(" ,c.IDDominio")
                '_StrSql.Append(" ,c.SoggettoIva")
                '_StrSql.Append(" ,c.PercentualeProRata")
                '_StrSql.Append(" ,c.TettoRataConguaglio")
                '_StrSql.Append(" ,c.TettoNumeroRate")
                '_StrSql.Append(" ,c.RipartFattureAttive")
                '_StrSql.Append(" ,c.IdCommittente_EstrattoConto")
                '_StrSql.Append(" ,c.Fatt_SoloRicarico")
                '_StrSql.Append(" ,c.RegistrazioneContrattiTelematica")
                '_StrSql.Append(" ,c.SoloCondominio")
                '_StrSql.Append(" ,c.InizioUltimoConsuntivoOneri")
                '_StrSql.Append(" ,c.FineUltimoConsuntivoOneri")
                '_StrSql.Append(" ,c.ConsuntiviDiversiOneriRiscaldamento")
                '_StrSql.Append(" ,c.InizioUltimoConsuntivoRiscaldamento")
                '_StrSql.Append(" ,c.FineUltimoConsuntivoRiscaldamento")
                '_StrSql.Append(" ,c.UsaCityPost")
                '_StrSql.Append(" ,c.IDUtente")
                '_StrSql.Append(" ,c.EstremiFatturazione")
                '_StrSql.Append(" ,c.InviaFatture")
                _StrSql.Append(" from")
                _StrSql.Append(" Committenti C")
                _StrSql.Append(" Where C.IDCommittente=" & IDCommittente.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Committente.GetOggetto(DT.Rows(0))
                    If _Committente.Persona.ID.HasValue Then
                        _Committente.Persona = PersonaController.getOggetto(_Committente.Persona.ID)
                    End If
                    SetChiavi(_Committente)
                Else
                    Throw New GretaEasyEccezione("Committente non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Committente
        End Function
        Public Shared Function GetOggetto(ByVal IdUtente As Integer?, ByVal IDCommittente As Integer?) As Committente
            Dim DM As New DataManager
            Dim _Committente As Committente = Nothing
            Try
                _Committente = CommittenteController.GetOggetto(DM, IdUtente, IDCommittente)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Committente
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDCommittente As Integer?) As Committente
            Dim _StrSql As StringBuilder
            Dim _Committente As Committente = Nothing
            Try
                _Committente = New Committente
                _Committente.IDUtente = IdUtente
                _Committente.ID = IDCommittente
                _StrSql = New StringBuilder
                _StrSql.Append(" select distinct c.*, u.*")
                _StrSql.Append(" from")
                _StrSql.Append(" Committenti C with(nolock)")
                _StrSql.Append(" INNER JOIN UtentiCommittenti UC  with(nolock) on C.IDCommittente=UC.IDCommittente")
                _StrSql.Append(" INNER JOIN Utenti U  with(nolock) on c.IDUtente=U.IDUtente")
                _StrSql.Append(" Where C.IDCommittente=" & IDCommittente.ToString & " AND UC.IDUtente=" & IdUtente.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Committente.GetOggetto(DT.Rows(0))
                    If _Committente.Persona.ID.HasValue Then _Committente.Persona = PersonaController.getOggetto(_Committente.Persona.ID)
                Else
                    Throw New GretaEasyEccezione("Committente non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Committente
        End Function
#End Region

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Committente As Committente) As Committente
            Dim _StrSql As StringBuilder
            If _Committente.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _Committente.Persona = PersonaController.Aggiorna(DM, _Committente.Persona)

                    _StrSql = New StringBuilder("SELECT * FROM Committenti Where IDCommittente=" & _Committente.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Committente.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
                SetChiavi(_Committente)
                RisorsaController.Aggiorna(_Committente.LogoCartaIntestata, False)
                RisorsaController.Aggiorna(_Committente.LogoCertificazione, False)
                RisorsaController.Aggiorna(_Committente.LogoFirma, False)

            Else
                _Committente = Inserisci(DM, _Committente)
            End If
            Return _Committente
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Committente As Committente) As Boolean
            Return False
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Committente As Committente) As Committente
            Dim _StrSql As StringBuilder
            Dim DT As DataTable
            Dim DR As DataRow
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM Committenti Where 1=2")

                If Not _Committente.IdUtenteCreazione.HasValue Then _Committente.IdUtenteCreazione = _Committente.IDUtente
                If Not _Committente.DataCreazione.HasValue Then _Committente.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _Committente.Persona = PersonaController.Aggiorna(DM, _Committente.Persona)


                DT = DM.GetDataTable(_StrSql.ToString)
                DR = DT.NewRow
                DR = _Committente.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Committente.ID = CInt(DM.ExScalarSql("select @@identity"))
                SetChiavi(_Committente)
                RisorsaController.Aggiorna(_Committente.LogoCartaIntestata, False)
                RisorsaController.Aggiorna(_Committente.LogoCertificazione, False)
                RisorsaController.Aggiorna(_Committente.LogoFirma, False)

                'If Utility.Varie.SA Then
                'Dim Par As New List(Of SqlClient.SqlParameter)
                'Par.Add(New SqlClient.SqlParameter("@IDCommittenteOrigine", DBNull.Value))
                'Par.Add(New SqlClient.SqlParameter("@IDCommittenteDestinazione", _Committente.ID))
                'Par.Add(New SqlClient.SqlParameter("@IDUtente", SicurezzaUtente.IdentitaCorrente.ID))
                'DM.ExNonQueryByProcedure("up_CopiaAmbiente", Par)
                'End If
            End If

            Return _Committente
        End Function
        Public Shared Sub SetChiavi(ByVal _Committente As Committente)
            With _Committente.LogoCartaIntestata
                .Chiave1 = _Committente.ID
                .Chiave2 = "Committente"
                .Chiave3 = "LogoCartaIntestata"
                .Chiave4 = ""
            End With

            With _Committente.LogoCertificazione
                .Chiave1 = _Committente.ID
                .Chiave2 = "Committente"
                .Chiave3 = "LogoCertificazione"
                .Chiave4 = ""
            End With

            With _Committente.LogoFirma
                .Chiave1 = _Committente.ID
                .Chiave2 = "Committente"
                .Chiave3 = "LogoFirma"
                .Chiave4 = ""
            End With

        End Sub


#Region "Liste"
        Public Shared Function ListaCommittenti(ByVal IdUtente As Integer?) As List(Of Committente)
            Dim DM As New DataManager
            Dim _Committenti As List(Of Committente) = Nothing
            Try
                _Committenti = CommittenteController.ListaCommittenti(DM, IdUtente)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Committenti
        End Function

        Public Shared Function ListaCommittenti(ByVal DM As DataManager, ByVal IdUtente As Integer?) As List(Of Committente)
            Dim _StrSql As StringBuilder
            Dim _Committenti As List(Of Committente) = Nothing
            Try
                _Committenti = New List(Of Committente)
                _StrSql = New StringBuilder
                _StrSql.Append(" select distinct c.*,u.*")
                _StrSql.Append(" from")
                _StrSql.Append(" Committenti C with(nolock) ")
                _StrSql.Append(" INNER JOIN UtentiCommittenti UC  with(nolock) on C.IDCommittente=UC.IDCommittente")
                _StrSql.Append(" INNER JOIN Utenti U  with(nolock) on C.idUtente=U.IDUtente")
                _StrSql.Append(" Where UC.IDUtente=" & IdUtente.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Committente As New Committente
                    _Committente.GetOggetto(DR)
                    _Committente.Persona.GetOggetto(DR)
                    _Committenti.Add(_Committente)
                Next
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Committenti
        End Function

        Public Shared Function RicercaCommittenti(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Committente)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Committente)
            Dim _Committente As Committente

            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select ")
            _StrSql.Append(" C.IDCommittente ,")
            _StrSql.Append(" C.Sigla ,")
            _StrSql.Append(" U.IDUtente ,")
            _StrSql.Append(" U.Cognome ,")
            _StrSql.Append(" U.Nome ,")
            _StrSql.Append(" VI.Indirizzo,")
            _StrSql.Append(" VI.Comune,")
            _StrSql.Append(" VI.Provincia,")
            _StrSql.Append(" VI.Cap")
            _StrSql.Append(" from Committenti C with(nolock) ")
            _StrSql.Append(" INNER JOIN Committenti C2 with(nolock) ON C.IDDominio=C2.IDDominio ")
            _StrSql.Append(" left outer join Utenti U  with(nolock) on U.IDUtente = C.IDUtente")
            _StrSql.Append(" left outer join VistaIndirizzi VI on VI.IDIndirizzo = U.IDIndirizzoResidenza")
            _StrSql.Append(" where 1 =1 ")
            _StrSql.Append(" and C2.IDCommittente = " & _IDCommittente.Value.ToString)
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Persona.Denominazione".ToLower
                        _StrSql.Append(" AND U.Cognome+isnull(', '+U.Nome,'') like '" & _HashTable(Prop).ToString & "%'")
                    Case "Sigla".ToLower
                        _StrSql.Append(" AND C.Sigla like '" & _HashTable(Prop).ToString & "%'")
                End Select
            Next
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _Committente = New Committente
                _Committente.GetOggetto(dr)
                _Committente.Persona.GetOggetto(dr)
                _Committente.Persona.IndirizzoResidenza.GetOggetto(dr)
                l.Add(_Committente)
            Next

            Return l
        End Function
#End Region

    End Class
End Namespace