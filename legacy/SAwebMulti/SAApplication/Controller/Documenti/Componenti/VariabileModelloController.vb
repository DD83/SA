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

Namespace Controller.Documenti.Componenti

    Public Class VariabileModelloController

        Public Shared Function GetOggetto(ByVal ID As Integer?) As VariabileModello
            Dim _VariabileModello As New VariabileModello
            Dim Dm As New SAApplication.DataManager
            _VariabileModello = GetOggetto(Dm, ID)
            Dm.Dispose()
            Return _VariabileModello
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal ID As Integer?) As VariabileModello
            Dim _StrSql As StringBuilder
            Dim _VariabileModello As New VariabileModello
            _VariabileModello.ID = ID
            Try

                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" VariabiliModelli vm")
                _StrSql.Append(" inner join TipiModelli tm on vm.IDTipoModello=tm.IDTipoModello")
                _StrSql.Append(" Where IDVariabile=" & ID.ToString)


                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _VariabileModello.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Variabile Modello non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try

            Return _VariabileModello
        End Function


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _VariabileModello As VariabileModello) As VariabileModello
            Dim _StrSql As StringBuilder
            Try
                _VariabileModello.IdUtenteCreazione = _VariabileModello.IDUtente
                _VariabileModello.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("Select * from VariabiliModelli where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _VariabileModello.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try

            Return _VariabileModello
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _VariabileModello As VariabileModello) As VariabileModello
            Dim _StrSql As StringBuilder
            If _VariabileModello.ID > 0 Then
                _StrSql = New StringBuilder("Select * from VariabiliModelli where IDVariabile=" & _VariabileModello.ID)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _VariabileModello.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New GretaEasyEccezione("Variabile Modello non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _VariabileModello = Inserisci(DM, _VariabileModello)
            End If
            Return _VariabileModello
        End Function

        Public Shared Function GetVariabiliModello(ByVal _IDTipoModello As Integer?) As List(Of VariabileModello)

            Dim DM As New DataManager
            Dim _Variabili As List(Of VariabileModello) = Nothing
            Try
                _Variabili = GetVariabiliModello(DM, _IDTipoModello)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Variabili
        End Function

        Public Shared Function GetVariabiliModello(ByVal DM As DataManager, ByVal _IDTipoModello As Integer?) As List(Of VariabileModello)
            Dim _StrSql As StringBuilder
            Dim _Variabili As New List(Of VariabileModello)
            Dim _VariabileModello As VariabileModello = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" VariabiliModelli vm")
                _StrSql.Append(" inner join TipiModelli tm on vm.IDTipoModello=tm.IDTipoModello")
                _StrSql.Append(" Where vm.IDTipoModello=" & _IDTipoModello.ToString)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    _VariabileModello = GetOggetto(DR("IDVariabile"))
                    _Variabili.Add(_VariabileModello)
                Next
            End If
            Return _Variabili
        End Function

    End Class
End Namespace