Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class DelegaIncassoController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _DelegaIncasso As DelegaIncasso) As DelegaIncasso
            Dim _StrSql As StringBuilder
            If _DelegaIncasso.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiDelegheIncassi Where IDCollegamentoDelegaIncasso=" & _DelegaIncasso.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _DelegaIncasso.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _DelegaIncasso = Inserisci(DM, _DelegaIncasso)
            End If
            Return _DelegaIncasso
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _DelegaIncasso As DelegaIncasso) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _DelegaIncasso As DelegaIncasso) As DelegaIncasso
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _DelegaIncasso.IdUtenteCreazione.HasValue Then _DelegaIncasso.IdUtenteCreazione = _DelegaIncasso.IDUtente
                If Not _DelegaIncasso.DataCreazione.HasValue Then _DelegaIncasso.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiDelegheIncassi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _DelegaIncasso.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _DelegaIncasso.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _DelegaIncasso
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetDelegheIncassi(ByVal IDRichiesta As Integer?, ByVal IDFornitore As Integer?) As List(Of DelegaIncasso)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select * from DelegheIncassi s")
            _StrSql.Append(" left outer JOIN CollegamentiDelegheIncassi Cs ON s.IdDelegaIncasso=cs.IdDelegaIncasso")
            If IDFornitore.HasValue Then _StrSql.Append(" and cs.IdFornitore=" & IDFornitore.ToString)
            If IDRichiesta.HasValue Then _StrSql.Append(" AND cs.IDDatiDocRichiesta=" & IDRichiesta)
            If Not IDFornitore.HasValue AndAlso Not IDRichiesta.HasValue Then _StrSql.Append(" AND 1=2")

            Return DelegaIncassoController.GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of DelegaIncasso)
            Dim _DelegheIncassi As New List(Of DelegaIncasso)
            Dim _DelegaIncasso As DelegaIncasso
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _DelegaIncasso = New DelegaIncasso
                    _DelegaIncasso.GetOggetto(DR)
                    _DelegaIncasso.Delega.GetOggetto(DR)
                    _DelegheIncassi.Add(_DelegaIncasso)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _DelegheIncassi
        End Function


#End Region

    End Class
End Namespace
