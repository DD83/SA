Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class ZonaConsapController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ZonaConsap As ZonaConsap) As ZonaConsap
            Dim _StrSql As StringBuilder
            If _ZonaConsap.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiAssicurazioniRegioni Where IDCollegamentoAssicurazioneRegione=" & _ZonaConsap.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ZonaConsap.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
            _ZonaConsap = Inserisci(DM, _ZonaConsap)
            End If
            Return _ZonaConsap
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ZonaConsap As ZonaConsap) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ZonaConsap As ZonaConsap) As ZonaConsap
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ZonaConsap.IdUtenteCreazione.HasValue Then _ZonaConsap.IdUtenteCreazione = _ZonaConsap.IDUtente
                If Not _ZonaConsap.DataCreazione.HasValue Then _ZonaConsap.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiAssicurazioniRegioni where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ZonaConsap.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                _ZonaConsap.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _ZonaConsap
        End Function

#End Region
#Region "Shared"

        Public Shared Function GetOggetto(ByVal IDZonaConsap As Integer) As ZonaConsap
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select * from ZoneConsap WHERE IDZonaConsap=" & IDZonaConsap)

            Dim d As List(Of ZonaConsap) = GetLista(_StrSql.ToString)
            If d.Count = 1 Then
                Return d(0)
            Else
                Return Nothing
            End If

        End Function
        Public Shared Function GetZoneConsap(ByVal IDAssicurazione As Integer?) As List(Of ZonaConsap)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select car.*,r.regione")
            _StrSql.Append(" from CollegamentiAssicurazioniRegioni car")
            _StrSql.Append(" INNER JOIN Regioni r ON car.IDRegione=r.IDRegione")
            _StrSql.Append(" Where car.IDAssicurazione=" & IDAssicurazione)
            _StrSql.Append(" Order by r.regione,car.datainizio")
            Return ZonaConsapController.GetLista(_StrSql.ToString)
        End Function
        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of ZonaConsap)
            Dim _ZoneConsap As New List(Of ZonaConsap)
            Dim _ZonaConsap As ZonaConsap
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _ZonaConsap = New ZonaConsap
                    _ZonaConsap.GetOggetto(DR)
                    _ZoneConsap.Add(_ZonaConsap)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _ZoneConsap
        End Function


#End Region

    End Class
End Namespace
