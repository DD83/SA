Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica
    Public Class ContoCorrenteController
#Region "Costruttori"
        Public Shared Function getOggetto(ByVal _IDContoCorrente As Integer?) As ContoCorrente
            Dim DM As New DataManager
            Dim _ContoCorrente As ContoCorrente = Nothing
            Try
                _ContoCorrente = getOggetto(DM, _IDContoCorrente)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ContoCorrente
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDContoCorrente As Integer?) As ContoCorrente
            Dim _StrSql As StringBuilder
            Dim _ContoCorrente As ContoCorrente
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM Prop_ContiCorrenti  with(nolock) Where IDContoCorrente=" & _IDContoCorrente)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _ContoCorrente = New ContoCorrente
                    _ContoCorrente.GetOggetto(DT.Rows(0))
                    _ContoCorrente.Banca = BancaController.getOggetto(_ContoCorrente.Banca.ID)
                Else
                    Throw New GretaEasyEccezione("Oggetto non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _ContoCorrente
        End Function
#End Region
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ContoCorrente As ContoCorrente) As ContoCorrente
            If _ContoCorrente.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim _StrSql As StringBuilder
                    _ContoCorrente.Banca = BancaController.Aggiorna(DM, _ContoCorrente.Banca)
                    _StrSql = New StringBuilder("SELECT * FROM Prop_ContiCorrenti Where IDContoCorrente=" & _ContoCorrente.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ContoCorrente.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _ContoCorrente = Inserisci(DM, _ContoCorrente)
            End If
            Return _ContoCorrente
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ContoCorrente As ContoCorrente) As ContoCorrente
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ContoCorrente.IdUtenteCreazione.HasValue Then _ContoCorrente.IdUtenteCreazione = _ContoCorrente.IDUtente
                If Not _ContoCorrente.DataCreazione.HasValue Then _ContoCorrente.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _ContoCorrente.Banca = BancaController.Aggiorna(DM, _ContoCorrente.Banca)
                _StrSql = New StringBuilder("SELECT * FROM Prop_ContiCorrenti Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ContoCorrente.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ContoCorrente.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _ContoCorrente
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ContoCorrente As ContoCorrente) As Boolean
            Return False
        End Function
        Public Shared Function GetListaContiCorrenti() As List(Of ContoCorrente)
            Dim lista As List(Of ContoCorrente) = Nothing
            Dim _ContoCorrente As ContoCorrente = Nothing
            Dim dm As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" SELECT cc.*")
            '_StrSql.Append(",Banche.*")
            _StrSql.Append(" FROM ContiCorrenti cc")
            '_StrSql.Append(" INNER JOIN Banche b ON cc.IDBanca = b.IDBanca ")
            '_StrSql.Append(" WHERE IdCommittente = " & _IDCommittente)
            _StrSql.Append(" ORDER By cc.Predefinito")
            Dim DT As New DataTable
            Try
                DT = dm.GetDataTable(_StrSql.ToString)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                dm.Dispose()
            End Try
            If DT.Rows.Count > 0 Then
                lista = New List(Of ContoCorrente)
                For Each dr As DataRow In DT.Rows
                    _ContoCorrente = New ContoCorrente
                    _ContoCorrente.GetOggetto(dr)
                    '_ContoCorrente.Banca.GetOggetto(dr)
                    lista.Add(_ContoCorrente)
                Next
            Else
                Throw New GretaEasyEccezione("Oggetto non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return lista
        End Function
    End Class
End Namespace