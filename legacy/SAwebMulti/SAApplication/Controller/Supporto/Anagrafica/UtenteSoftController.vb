Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class UtenteSoftController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _UtenteSoft As UtenteSoft) As UtenteSoft
            Dim _StrSql As StringBuilder
            If _UtenteSoft.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiAssicurazioniUtenti Where IDCollegamentoAssicurazioneUtente=" & _UtenteSoft.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _UtenteSoft.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _UtenteSoft = Inserisci(DM, _UtenteSoft)
            End If
            Return _UtenteSoft
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _UtenteSoft As UtenteSoft) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _UtenteSoft As UtenteSoft) As UtenteSoft
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _UtenteSoft.IdUtenteCreazione.HasValue Then _UtenteSoft.IdUtenteCreazione = _UtenteSoft.IDUtente
                If Not _UtenteSoft.DataCreazione.HasValue Then _UtenteSoft.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiAssicurazioniUtenti where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _UtenteSoft.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                _UtenteSoft.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _UtenteSoft
        End Function

#End Region
#Region "Shared"

        Public Shared Function GetOggetto(ByVal _IDUtente As Integer?, _IDAssicurazione As Integer?) As UtenteSoft
            If Not _IDUtente.HasValue OrElse Not _IDAssicurazione.HasValue Then Return Nothing
            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select * from CollegamentiAssicurazioniUtenti c ")
            _StrSql.Append(" left outer join assicurazioni a on c.IDAssicurazione=a.IDAssicurazionePadre ")
            _StrSql.Append(" WHERE c.IDUtente=" & _IDUtente & " and (c.idassicurazione=" & _IDAssicurazione & " or a.IDAssicurazione= " & _IDAssicurazione & ") ")

            Dim d As List(Of UtenteSoft) = GetLista(_StrSql.ToString)
            If d.Count > 0 Then
                Return d(0)
            Else
                Return Nothing
            End If

        End Function
        Public Shared Function GetUtentiAssicurazione(ByVal IDAssicurazione As Integer?) As List(Of UtenteSoft)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select cau.*,u.cognome,u.nome,s.StatoIter")
            _StrSql.Append(" from CollegamentiAssicurazioniUtenti cau")
            _StrSql.Append(" INNER JOIN utenti u ON cau.IDUtente=u.IDUtente")
            _StrSql.Append(" left outer JOIN StatiIter s ON cau.IDStatoIterPredefinito=s.IDStatoIter")
            _StrSql.Append(" Where cau.IDAssicurazione=" & IDAssicurazione)
            _StrSql.Append(" Order by u.cognome,u.nome")
            Return UtenteSoftController.GetLista(_StrSql.ToString)
        End Function
        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of UtenteSoft)
            Dim _UtentiSOFT As New List(Of UtenteSoft)
            Dim _UtenteSoft As UtenteSoft
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _UtenteSoft = New UtenteSoft
                    _UtenteSoft.GetOggetto(DR)
                    _UtenteSoft.Utente.Persona.GetOggetto(DR)
                    _UtentiSOFT.Add(_UtenteSoft)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _UtentiSOFT
        End Function


#End Region

    End Class
End Namespace
