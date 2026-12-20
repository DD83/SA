Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication.Eccezioni

Namespace Controller.Supporto
    Public Class NotificaController
#Region "GetOggetto"
        Public Shared Function getOggetto(ByVal IDNotifica As Integer?) As Notifica
            Dim Dm As New DataManager
            Try
                Return getOggetto(Dm, IDNotifica)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDNotifica As Integer?) As Notifica
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _Notifica As New Notifica

            _Notifica.ID = IDNotifica
            Dim _StrSql As New StringBuilder("select * from")
            _StrSql.Append(" Notifiche N")
            _StrSql.Append(" WHERE IDNotifica=" & IDNotifica)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _Notifica.GetOggetto(DT.Rows(0))
            Else
                Throw New GretaEasyEccezione("Notifica non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Notifica
        End Function


        Public Shared Function getOggetto(ByVal Protocollo As String) As Notifica
            Dim Dm As New DataManager
            Try
                Return getOggetto(Dm, Protocollo)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal Protocollo As String) As Notifica
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _Notifica As New Notifica

            _Notifica.Protocollo = Protocollo
            Dim _StrSql As New StringBuilder("select * from")
            _StrSql.Append(" Notifiche N")
            _StrSql.Append(" WHERE Protocollo=" & Protocollo)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _Notifica.GetOggetto(DT.Rows(0))
            Else
                Throw New GretaEasyEccezione("Notifica non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Notifica
        End Function
#End Region
#Region "Implementate"
        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _Notifica As Notifica) As Notifica
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _Notifica.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM Notifiche where IDNotifica=" & _Notifica.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Notifica.PutOggetto(DR)
                    _DM.UpdateDataTable(DT, _StrSql.ToString)
                End If
            Else
                _Notifica = Inserisci(_DM, _Notifica)
            End If
            Return _Notifica
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _Notifica As Notifica) As Boolean
            Try
                _Notifica.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Aggiorna(_DM, _Notifica)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _Notifica As Notifica) As Notifica
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            If Not _Notifica.IdUtenteCreazione.HasValue Then _Notifica.IdUtenteCreazione = _Notifica.IDUtente
            If Not _Notifica.DataCreazione.HasValue Then _Notifica.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Dim _StrSql As New StringBuilder("SELECT * FROM Notifiche where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _Notifica.PutOggetto(DR)
            DT.Rows.Add(DR)
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            _Notifica.ID = CInt(_DM.ExScalarSql("select @@identity"))
            Return _Notifica
        End Function

#End Region
#Region "Liste"
        Public Shared Function ListaNotifiche(ByVal IDUtente As Integer) As List(Of Notifica)
            Dim DM As New DataManager
            Try
                Return ListaNotifiche(DM, IDUtente)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return Nothing
        End Function
        Public Shared Function ListaNotifiche(ByVal DM As DataManager, ByVal IDUtente As Integer) As List(Of Notifica)
            Dim _StrSql As String = "SELECT  * FROM NOTIFICHE WHERE (SNDispositivo is null OR SNDispositivo='') AND IDUtenteNotifica=" & IDUtente

            Dim l As New List(Of Notifica)
            Dim DT As DataTable = DM.GetDataTable(_StrSql)

            For Each DR As DataRow In DT.Rows
                Dim _Alert As New Notifica
                _Alert.GetOggetto(DR)
                l.Add(_Alert)
            Next
            Return l
        End Function

#End Region


        Public Shared Function NumeroNotifiche(ByVal IDUtente As Integer) As Integer?
            Dim numero As Integer? = Nothing
            Dim DM As New DataManager
            Try
                numero = NumeroNotifiche(DM, IDUtente)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return numero
        End Function
        Public Shared Function NumeroNotifiche(ByVal DM As DataManager, ByVal IDUtente As Integer) As Integer?
            Dim numero As Integer? = Nothing
            Dim _StrSql As String = "SELECT  Count(*) FROM NOTIFICHE WHERE SNDispositivo is null AND IDUtenteNotifica=" & IDUtente

            numero = DM.ExScalarSql(_StrSql.ToString)
            Return numero
        End Function

    End Class
End Namespace
