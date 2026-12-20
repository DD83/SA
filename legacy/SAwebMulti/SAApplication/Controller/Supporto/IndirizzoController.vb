Imports System.Reflection
Imports System.Collections
Imports System.ComponentModel
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication.Eccezioni
Namespace Controller.Supporto
    Public Class IndirizzoController




#Region "Interfaccia IOggetto"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Indirizzo As Indirizzo) As Indirizzo
            Dim _StrSql As StringBuilder
            If _Indirizzo.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM Indirizzi  with(nolock) Where IDIndirizzo=" & _Indirizzo.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Indirizzo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Indirizzo = Inserisci(DM, _Indirizzo)
            End If
            Return _Indirizzo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Indirizzo As Indirizzo) As Boolean
            Return False
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Indirizzo As Indirizzo) As Indirizzo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Indirizzo.IdUtenteCreazione.HasValue Then _Indirizzo.IdUtenteCreazione = _Indirizzo.IDUtente
                If Not _Indirizzo.DataCreazione.HasValue Then _Indirizzo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM Indirizzi Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Indirizzo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Indirizzo.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Indirizzo
        End Function


#End Region

        Public Shared Function getOggetto(ByVal _IDIndirizzo As Integer?) As Indirizzo
            Dim _Indirizzo As Indirizzo = Nothing
            Dim Dm As New DataManager
            Try
                _Indirizzo = IndirizzoController.getOggetto(Dm, _IDIndirizzo)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _Indirizzo
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDIndirizzo As Integer?) As Indirizzo
            Dim _StrSql As StringBuilder
            Dim _Indirizzo As Indirizzo = Nothing
            If DM Is Nothing Then
                Throw New Eccezioni.GretaEasyEccezione("DataManager non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _Indirizzo = New Indirizzo
                _Indirizzo.ID = _IDIndirizzo
                _StrSql.Append("Select * from VistaIndirizzi Where IDIndirizzo=" & _IDIndirizzo.ToString)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Indirizzo.GetOggetto(DR)
                Else
                    Throw New Eccezioni.GretaEasyEccezione("Indirizzo non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Indirizzo
        End Function

     

    End Class
End Namespace