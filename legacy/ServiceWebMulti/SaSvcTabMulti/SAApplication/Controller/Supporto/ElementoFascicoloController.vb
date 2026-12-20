Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Supporto
    Public Class ElementoFascicoloController

#Region "GetOggetto"
        Public Shared Function getOggetto(ByVal IDCollegamentoDocumenti As Integer?) As ElementoFascicolo
            Dim _ElementoFascicolo As ElementoFascicolo = Nothing
            Dim Dm As New DataManager
            Try
                _ElementoFascicolo = getOggetto(Dm, IDCollegamentoDocumenti)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _ElementoFascicolo
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDCollegamentoDocumenti As Integer?) As ElementoFascicolo
            Dim _StrSql As StringBuilder
            Dim _ElementoFascicolo As ElementoFascicolo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select * ")
                _StrSql.Append(" from CollegamentiDocumenti ")
                _StrSql.Append(" Where IDCollegamentoDocumenti=" & IDCollegamentoDocumenti.ToString)

                _ElementoFascicolo = New ElementoFascicolo
                _ElementoFascicolo.ID = IDCollegamentoDocumenti
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _ElementoFascicolo.GetOggetto(DR)


                Else
                    Throw New GretaEasyEccezione("ElementoFascicolo non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
                Return _ElementoFascicolo
        End Function
        Public Shared Function getOggettoConRisorsa(ByVal IDCollegamentoDocumenti As Integer?) As ElementoFascicolo
            Dim _ElementoFascicolo As ElementoFascicolo = Nothing
            Dim Dm As New DataManager
            Try
                _ElementoFascicolo = getOggetto(Dm, IDCollegamentoDocumenti)
                _ElementoFascicolo.Risorsa = RisorsaController.GetOggetto("-1", "CollegamentiDocumenti", "Allegato", _ElementoFascicolo.ID)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _ElementoFascicolo
        End Function


        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDDatiDocumentoDocumenti As Integer?, Chiave As String) As ElementoFascicolo
            Dim _StrSql As StringBuilder
            Dim _ElementoFascicolo As ElementoFascicolo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select * ")
                _StrSql.Append(" from CollegamentiDocumenti ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumentoDocumenti.ToString)
                _StrSql.Append(" AND Cancellato=0")
                _StrSql.Append(" AND Chiave='" & Chiave & "'")

                _ElementoFascicolo = New ElementoFascicolo
                _ElementoFascicolo.IDDatiDocumento = IDDatiDocumentoDocumenti
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _ElementoFascicolo.GetOggetto(DR)
                    _ElementoFascicolo.Risorsa = RisorsaController.GetOggetto("-1", "CollegamentiDocumenti", "Allegato", _ElementoFascicolo.ID)
                Else
                    Throw New GretaEasyEccezione("ElementoFascicolo non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _ElementoFascicolo
        End Function
#End Region

#Region "Interfaccia IOggetto"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ElementoFascicolo As ElementoFascicolo) As ElementoFascicolo

            Dim _StrSql As New StringBuilder
            If _ElementoFascicolo.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiDocumenti with(nolock) WHERE IDCollegamentoDocumenti=" & _ElementoFascicolo.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ElementoFascicolo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        If Not String.IsNullOrEmpty(_ElementoFascicolo.Risorsa.NomeFile) Then
                            PutRisorsa(_ElementoFascicolo)
                            'My.Computer.FileSystem.WriteAllText("c:\temp\logApp.log", "PutRisorsa", True)
                        End If
                    End If
                End If
            Else
                _ElementoFascicolo = ElementoFascicoloController.Inserisci(DM, _ElementoFascicolo)
            End If

            Return _ElementoFascicolo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ElementoFascicolo As ElementoFascicolo) As Boolean
            _ElementoFascicolo.DataCancellazione = Date.Now
            _ElementoFascicolo = ElementoFascicoloController.Aggiorna(DM, _ElementoFascicolo)
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ElementoFascicolo As ElementoFascicolo) As ElementoFascicolo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ElementoFascicolo.IdUtenteCreazione.HasValue Then _ElementoFascicolo.IdUtenteCreazione = _ElementoFascicolo.IDUtente
                If Not _ElementoFascicolo.DataCreazione.HasValue Then _ElementoFascicolo.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM CollegamentiDocumenti WHERE 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ElementoFascicolo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ElementoFascicolo.ID = CInt(DM.ExScalarSql("select @@identity"))
                If Not String.IsNullOrEmpty(_ElementoFascicolo.Risorsa.NomeFile) Then
                    PutRisorsa(_ElementoFascicolo)
                End If
            End If
            Return _ElementoFascicolo
        End Function
        Public Shared Sub SetChiavi(ByVal _ElementoFascicolo As ElementoFascicolo)
            Select Case _ElementoFascicolo.TipoCollegamentoDocumenti
                Case ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                    _ElementoFascicolo.Risorsa.Chiave1 = "-1"
                    _ElementoFascicolo.Risorsa.Chiave2 = "CollegamentiDocumenti"
                    _ElementoFascicolo.Risorsa.Chiave3 = "Allegato"
                    _ElementoFascicolo.Risorsa.Chiave4 = _ElementoFascicolo.ID
                Case ElementoFascicolo.TipiCollegamentoDocumenti.Protocollo
                    '_ElementoFascicolo.Protocollo.SetChiavi()
                    '_ElementoFascicolo.Risorsa = _ElementoFascicolo.Protocollo.Risorsa
            End Select

        End Sub
        Private Shared Function PutRisorsa(ByVal _ElementoFascicolo As ElementoFascicolo) As ElementoFascicolo
            Try
                SetChiavi(_ElementoFascicolo)
                _ElementoFascicolo.Risorsa.Versione = 0
                _ElementoFascicolo.Risorsa = RisorsaController.Aggiorna(_ElementoFascicolo.Risorsa, False)
            Catch ex As Exception
                Throw New Exception("Errore durante il salvataggio della risorsa")
            End Try
            Return _ElementoFascicolo
        End Function


#End Region


    End Class
End Namespace