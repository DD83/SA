Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class ServizioAggiuntivoController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ServizioAggiuntivo As ServizioAggiuntivo) As ServizioAggiuntivo
            Dim _StrSql As StringBuilder
            If _ServizioAggiuntivo.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiServiziAggiuntivi Where IDCollegamentoServizioAggiuntivo=" & _ServizioAggiuntivo.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ServizioAggiuntivo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _ServizioAggiuntivo = Inserisci(DM, _ServizioAggiuntivo)
            End If
            Return _ServizioAggiuntivo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ServizioAggiuntivo As ServizioAggiuntivo) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ServizioAggiuntivo As ServizioAggiuntivo) As ServizioAggiuntivo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ServizioAggiuntivo.IdUtenteCreazione.HasValue Then _ServizioAggiuntivo.IdUtenteCreazione = _ServizioAggiuntivo.IDUtente
                If Not _ServizioAggiuntivo.DataCreazione.HasValue Then _ServizioAggiuntivo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiServiziAggiuntivi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ServizioAggiuntivo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ServizioAggiuntivo.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _ServizioAggiuntivo
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetServiziAggiuntivi(ByVal IDRichiesta As Integer?, ByVal IDFornitore As Integer?) As List(Of ServizioAggiuntivo)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select * from ServiziAggiuntivi s")
            _StrSql.Append(" left outer JOIN CollegamentiServiziAggiuntivi Cs ON s.IdServizioAggiuntivo=cs.IdServizioAggiuntivo")
            If IDFornitore.HasValue Then _StrSql.Append(" and cs.IdFornitore=" & IDFornitore.ToString)
            If IdRichiesta.HasValue Then _StrSql.Append(" AND cs.IDDatiDocRichiesta=" & IdRichiesta)
            If Not IDFornitore.HasValue AndAlso Not IDRichiesta.HasValue Then _StrSql.Append(" AND 1=2")

            Return ServizioAggiuntivoController.GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of ServizioAggiuntivo)
            Dim _ServiziAggiuntivi As New List(Of ServizioAggiuntivo)
            Dim _ServizioAggiuntivo As ServizioAggiuntivo
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _ServizioAggiuntivo = New ServizioAggiuntivo
                    _ServizioAggiuntivo.GetOggetto(DR)
                    _ServizioAggiuntivo.Servizio.GetOggetto(DR)
                    _ServiziAggiuntivi.Add(_ServizioAggiuntivo)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _ServiziAggiuntivi
        End Function


#End Region

    End Class
End Namespace
