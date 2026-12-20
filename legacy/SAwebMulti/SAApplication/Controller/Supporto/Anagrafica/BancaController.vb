Imports System.Text
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Namespace Controller.Supporto.Anagrafica
    Public Class BancaController
        Public Shared Function getOggetto(ByVal _IDBanca As Integer?) As Banca
            Dim _banca As Banca = Nothing
            Dim DM As New DataManager
            Try
                _banca = getOggetto(DM, _IDBanca)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _banca
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDBanca As Integer?) As Banca
            Dim _StrSql As StringBuilder
            Dim _banca As Banca
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM Banche Where IDBanca=" & _IDBanca)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _banca = New Banca
                    _banca.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Oggetto non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _banca
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Banca As Banca) As Banca
            If _Banca.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim _StrSql As StringBuilder
                    _StrSql = New StringBuilder("SELECT * FROM Banche Where IDBanca=" & _Banca.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Banca.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Banca = Inserisci(DM, _Banca)
            End If
            Return _Banca
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _banca As Banca) As Boolean
            Return False
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _banca As Banca) As Banca
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _banca.IdUtenteCreazione.HasValue Then _banca.IdUtenteCreazione = _banca.IDUtente
                If Not _banca.DataCreazione.HasValue Then _banca.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM Banche Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _banca.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _banca.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _banca
        End Function
    End Class
End Namespace