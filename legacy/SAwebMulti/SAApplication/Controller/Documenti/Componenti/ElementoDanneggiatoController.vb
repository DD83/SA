Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Documenti.Componenti
    Public Class ElementoDanneggiatoController
#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ElementoDanneggiato As ElementoDanneggiato) As ElementoDanneggiato
            Dim _StrSql As StringBuilder
            If _ElementoDanneggiato.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM ElementiDanneggiati Where IDElementoDanneggiato=" & _ElementoDanneggiato.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ElementoDanneggiato.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _ElementoDanneggiato = Inserisci(DM, _ElementoDanneggiato)
            End If
            Return _ElementoDanneggiato
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ElementoDanneggiato As ElementoDanneggiato) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ElementoDanneggiato As ElementoDanneggiato) As ElementoDanneggiato
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ElementoDanneggiato.IdUtenteCreazione.HasValue Then _ElementoDanneggiato.IdUtenteCreazione = _ElementoDanneggiato.IdUtente
                If Not _ElementoDanneggiato.DataCreazione.HasValue Then _ElementoDanneggiato.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM ElementiDanneggiati Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ElementoDanneggiato.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ElementoDanneggiato.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _ElementoDanneggiato
        End Function

#End Region
#Region "Liste"

        Public Shared Function GetElementiDanneggiati(ByVal IDVeicoloTrasparenza As Integer?) As List(Of ElementoDanneggiato)
            Dim _ElementiDanneggiati As New List(Of ElementoDanneggiato)

            Dim DM As New DataManager
            Try
                _ElementiDanneggiati = GetElementiDanneggiati(DM, IDVeicoloTrasparenza)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
                
            Return _ElementiDanneggiati
        End Function

        Public Shared Function GetElementiDanneggiati(ByVal DM As DataManager, ByVal IDVeicoloTrasparenza As Integer?) As List(Of ElementoDanneggiato)
            Dim _ElementiDanneggiati As New List(Of ElementoDanneggiato)

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If IDVeicoloTrasparenza.HasValue Then
                    Dim _StrSql As New StringBuilder
                    _StrSql.Append(" Select Vt.*,GD.GradoDanno from")
                    _StrSql.Append(" ElementiDanneggiati vt")
                    _StrSql.Append(" INNER JOIN GradiDanni GD ON Vt.IDGradoDanno=GD.IDGradoDanno ")
                    _StrSql.Append(" where vt.DataCancellazione is null and IDVeicoloTrasparenza=" & IDVeicoloTrasparenza.ToString)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    Dim _ElementoDanneggiato As ElementoDanneggiato
                    For Each DR As DataRow In DT.Rows
                        _ElementoDanneggiato = New ElementoDanneggiato
                        _ElementoDanneggiato.GetOggetto(DR)
                        _ElementiDanneggiati.Add(_ElementoDanneggiato)
                    Next
                End If
            End If
            Return _ElementiDanneggiati
        End Function

#End Region
    End Class
End Namespace
