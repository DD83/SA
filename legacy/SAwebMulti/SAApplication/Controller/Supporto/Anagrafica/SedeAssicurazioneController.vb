Imports System.Text
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Namespace Controller.Supporto.Anagrafica
    Public Class SedeAssicurazioneController

#Region "Interfaccia IOggetto"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _SedeAssicurazione As SedeAssicurazione) As SedeAssicurazione
            Dim _StrSql As StringBuilder
            If _SedeAssicurazione.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiSediAssicurazione Where IDCollegamentoAssicurazioneSede=" & _SedeAssicurazione.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _SedeAssicurazione.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        _StrSql = New StringBuilder("SELECT * FROM Contatti Where IDContatto=" & _SedeAssicurazione.Contatto.ID)
                        DT = DM.GetDataTable(_StrSql.ToString)
                        DR = DT.Rows(0)
                        DR = _SedeAssicurazione.Contatto.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    Else
                        Throw New GretaEasyEccezione("SedeAssicurazione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                    End If

                End If
            Else
                _SedeAssicurazione = Inserisci(DM, _SedeAssicurazione)
            End If
            Return _SedeAssicurazione
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _SedeAssicurazione As SedeAssicurazione) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _SedeAssicurazione As SedeAssicurazione) As SedeAssicurazione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _SedeAssicurazione.IdUtenteCreazione.HasValue Then _SedeAssicurazione.IdUtenteCreazione = _SedeAssicurazione.IDUtente
                If Not _SedeAssicurazione.DataCreazione.HasValue Then _SedeAssicurazione.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _SedeAssicurazione.Contatto.IdUtenteCreazione = _SedeAssicurazione.IdUtenteCreazione
                _SedeAssicurazione.Contatto.DataCreazione = _SedeAssicurazione.DataCreazione
                _StrSql = New StringBuilder("SELECT * FROM Contatti Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _SedeAssicurazione.Contatto.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _SedeAssicurazione.Contatto.ID = CInt(DM.ExScalarSql("select @@identity"))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiSediAssicurazione Where 1=2")
                DT = DM.GetDataTable(_StrSql.ToString)
                DR = DT.NewRow
                DR = _SedeAssicurazione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _SedeAssicurazione.ID = CInt(DM.ExScalarSql("select @@identity"))
                DT = DM.GetDataTable(_StrSql.ToString)
                DR = DT.NewRow
                DR = _SedeAssicurazione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
            End If
            Return _SedeAssicurazione
        End Function


        Public Shared Function ListaSediAssicurazione(IDAssicurazione As Integer) As List(Of SedeAssicurazione)
            Dim _lista As List(Of SedeAssicurazione) = Nothing

            Dim DM As New DataManager
            Try
                _lista = ListaSediAssicurazione(DM, IDAssicurazione)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _lista
        End Function

        Public Shared Function ListaSediAssicurazione(DM As DataManager, IDAssicurazione As Integer) As List(Of SedeAssicurazione)
            Dim _lista As New List(Of SedeAssicurazione)
            Dim _StringSQL As New StringBuilder
            _StringSQL.Append("SELECT * FROM CollegamentiSediAssicurazione CSA")
            _StringSQL.Append(" INNER JOIN Contatti C ON CSA.IDCONTATTO=C.IDCONTATTO")
            _StringSQL.Append(" WHERE CSA.DataCancellazione is null and CSA.IDASSICURAZIONE=" & IDAssicurazione)
            Dim DT As DataTable = DM.GetDataTable(_StringSQL.ToString())
            For Each DR As DataRow In DT.Rows
                Dim sede As New SedeAssicurazione
                sede.GetOggetto(DR)
                sede.Contatto.GetOggetto(DR)
                sede.Contatto.TipoContatto.GetOggetto(DR)
                _lista.Add(sede)
            Next
            Return _lista
        End Function

#End Region



    End Class
End Namespace
