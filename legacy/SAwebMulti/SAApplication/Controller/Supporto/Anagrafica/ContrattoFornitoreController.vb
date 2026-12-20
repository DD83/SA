Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class ContrattoFornitoreController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ContrattoFornitore As ContrattoFornitore) As ContrattoFornitore
            Dim _StrSql As StringBuilder
            If _ContrattoFornitore.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriTipiContratti Where IDCollegamentoFornitoreTipoContratto=" & _ContrattoFornitore.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ContrattoFornitore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _ContrattoFornitore = Inserisci(DM, _ContrattoFornitore)
            End If
            Return _ContrattoFornitore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ContrattoFornitore As ContrattoFornitore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ContrattoFornitore As ContrattoFornitore) As ContrattoFornitore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ContrattoFornitore.IdUtenteCreazione.HasValue Then _ContrattoFornitore.IdUtenteCreazione = _ContrattoFornitore.IDUtente
                If Not _ContrattoFornitore.DataCreazione.HasValue Then _ContrattoFornitore.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriTipiContratti Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ContrattoFornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ContrattoFornitore.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _ContrattoFornitore
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetContrattiFornitore(ByVal IDFornitore As Integer?) As List(Of ContrattoFornitore)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select * from TipiContratti tc")
            _StrSql.Append(" left outer JOIN CollegamentiFornitoriTipiContratti Cft ON tc.IdTipoContratto=Cft.IdTipoContratto")
            If IDFornitore.HasValue Then _StrSql.Append(" and Cft.IdFornitore=" & IDFornitore.ToString)


            Return ContrattoFornitoreController.GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of ContrattoFornitore)
            Dim _ContrattiFornitore As New List(Of ContrattoFornitore)
            Dim _ContrattoFornitore As ContrattoFornitore
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _ContrattoFornitore = New ContrattoFornitore
                    _ContrattoFornitore.GetOggetto(DR)
                    _ContrattoFornitore.TipoContratto.GetOggetto(DR)
                    _ContrattiFornitore.Add(_ContrattoFornitore)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _ContrattiFornitore
        End Function


#End Region

    End Class
End Namespace
