Imports GretaEasyApplication.Eccezioni
Imports GretaEasyApplication.Oggetti.Supporto.Anagrafica
Imports GretaEasyApplication.Oggetti.Supporto
Imports GretaEasyApplication.Controller.Supporto
Imports GretaEasyApplication.Controller.Supporto.Anagrafica
Imports GretaEasyApplication.Oggetti.Documenti
Imports GretaEasyApplication.Oggetti
Imports GretaEasyApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports GretaEasyApplication.Utility

Namespace Controller.Documenti.Componenti
    Public Class ModelloController

        Public Shared Function GetOggetto(ByVal ID As Integer?, ByVal Modello As Boolean) As Modello
            Dim _Modello As New Modello
            Dim Dm As New GretaEasyApplication.DataManager
            _Modello = GetOggetto(Dm, ID, Modello)
            Dm.Dispose()
            Return _Modello
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal ID As Integer?, ByVal Modello As Boolean) As Modello
            Dim _StrSql As StringBuilder
            Dim _Modello As New Modello
            _Modello.ID = ID
            Try
                If Modello Then
                    _StrSql = New StringBuilder
                    _StrSql.Append(" select  *")
                    _StrSql.Append(" from")
                    _StrSql.Append(" Modelli m")
                    _StrSql.Append(" inner join TipiModelli tm on m.IDTipoModello=tm.IDTipoModello")
                    _StrSql.Append(" Where IDModello=" & ID.ToString)

                Else
                    _StrSql = New StringBuilder
                    _StrSql = New StringBuilder
                    _StrSql.Append(" select  *")
                    _StrSql.Append(" from")
                    _StrSql.Append(" TestiCompilati tc")
                    _StrSql.Append(" inner join TipiModelli tm on tc.IDTipoModello=tm.IDTipoModello")
                    _StrSql.Append(" Where IDTestoCompilato=" & ID.ToString)

                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Modello.GetOggetto(DT.Rows(0))
                    If _Modello.TipoModello.ID.HasValue Then
                        _Modello.VariabiliModello = VariabileModelloController.GetVariabiliModello(_Modello.TipoModello.ID)
                    End If
                Else
                    Throw New GretaEasyEccezione("Modello non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try

            Return _Modello
        End Function


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Modello As Modello) As Modello
            Dim _StrSql As StringBuilder
            Try
                _Modello.IdUtenteCreazione = _Modello.IDUtente
                _Modello.DataCreazione = Now
                If _Modello.IDDatiDocumento.HasValue Then
                    _StrSql = New StringBuilder("Select * from TestiCompilati where 1=2")
                Else
                    _StrSql = New StringBuilder("Select * from Modelli where 1=2")
                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Modello.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try

            Return _Modello
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Modello As Modello) As Modello
            Dim _StrSql As StringBuilder
            If _Modello.ID > 0 Then
                If _Modello.IDDatiDocumento.HasValue Then
                    _StrSql = New StringBuilder("Select * from TestiCompilati where IDTestoCompilato=" & _Modello.ID)
                Else
                    _StrSql = New StringBuilder("Select * from Modelli where IDModello=" & _Modello.ID)
                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Modello.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New GretaEasyEccezione("Modello non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _Modello = Inserisci(DM, _Modello)
            End If
            Return _Modello
        End Function

        Public Shared Function GetTestoCompilato(ByVal _IDDatiDocumento As Integer?, ByVal _TipoModello As TipoGenerico) As Modello

            Dim DM As New DataManager
            Dim _TestoCompilato As Modello = Nothing
            Try
                _TestoCompilato = GetTestoCompilato(DM, _IDDatiDocumento, _TipoModello)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TestoCompilato
        End Function

        Public Shared Function GetTestoCompilato(ByVal DM As DataManager, ByVal _IDDatiDocumento As Integer?, ByVal _TipoModello As TipoGenerico) As Modello
            Dim _StrSql As StringBuilder
            Dim _Modello As Modello = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                _StrSql = New StringBuilder()
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" TestiCompilati tc")
                _StrSql.Append(" inner join TipiModelli tm on tc.IDTipoModello=tm.IDTipoModello")
                _StrSql.Append(" Where IDDatiDocumento=" & _IDDatiDocumento & " and tc.idTipoModello=" & _TipoModello.ID)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

                _Modello = GetOggetto(DT.Rows(0)("IDTestoCompilato"), True)
                If _Modello.TipoModello.ID.HasValue Then
                    _Modello.VariabiliModello = VariabileModelloController.GetVariabiliModello(_Modello.TipoModello.ID)
                End If

            End If
            Return _Modello
        End Function

    End Class
End Namespace