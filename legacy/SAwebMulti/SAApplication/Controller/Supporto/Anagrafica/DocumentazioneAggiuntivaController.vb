Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class DocumentazioneAggiuntivaController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _DocumentazioneAggiuntiva As DocumentazioneAggiuntiva) As DocumentazioneAggiuntiva
            Dim _StrSql As StringBuilder
            If _DocumentazioneAggiuntiva.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiDocumentazioniAggiuntive Where IDCollegamentoDocumentazioneAggiuntiva=" & _DocumentazioneAggiuntiva.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _DocumentazioneAggiuntiva.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _DocumentazioneAggiuntiva = Inserisci(DM, _DocumentazioneAggiuntiva)
            End If
            Return _DocumentazioneAggiuntiva
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _DocumentazioneAggiuntiva As DocumentazioneAggiuntiva) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _DocumentazioneAggiuntiva As DocumentazioneAggiuntiva) As DocumentazioneAggiuntiva
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _DocumentazioneAggiuntiva.IdUtenteCreazione.HasValue Then _DocumentazioneAggiuntiva.IdUtenteCreazione = _DocumentazioneAggiuntiva.IDUtente
                If Not _DocumentazioneAggiuntiva.DataCreazione.HasValue Then _DocumentazioneAggiuntiva.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiDocumentazioniAggiuntive Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _DocumentazioneAggiuntiva.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _DocumentazioneAggiuntiva.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _DocumentazioneAggiuntiva
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetDocumentazioniAggiuntive(ByVal IDRichiesta As Integer?, ByVal IDFornitore As Integer?) As List(Of DocumentazioneAggiuntiva)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select * from DocumentazioniAggiuntive s")
            _StrSql.Append(" left outer JOIN CollegamentiDocumentazioniAggiuntive Cs ON s.IdDocumentazioneAggiuntiva=cs.IdDocumentazioneAggiuntiva")
            If IDFornitore.HasValue Then _StrSql.Append(" and cs.IdFornitore=" & IDFornitore.ToString)
            If IDRichiesta.HasValue Then _StrSql.Append(" AND cs.IDDatiDocRichiesta=" & IDRichiesta)
            If Not IDFornitore.HasValue AndAlso Not IDRichiesta.HasValue Then _StrSql.Append(" AND 1=2")

            Return DocumentazioneAggiuntivaController.GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of DocumentazioneAggiuntiva)
            Dim _DocumentazioniAggiuntive As New List(Of DocumentazioneAggiuntiva)
            Dim _DocumentazioneAggiuntiva As DocumentazioneAggiuntiva
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _DocumentazioneAggiuntiva = New DocumentazioneAggiuntiva
                    _DocumentazioneAggiuntiva.GetOggetto(DR)
                    _DocumentazioneAggiuntiva.DocumentazioneAggiuntiva.GetOggetto(DR)
                    _DocumentazioniAggiuntive.Add(_DocumentazioneAggiuntiva)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _DocumentazioniAggiuntive
        End Function


#End Region

    End Class
End Namespace
