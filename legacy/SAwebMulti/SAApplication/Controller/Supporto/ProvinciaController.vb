Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Controller.Supporto
    Public Class ProvinciaController
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IdProvincia As Integer?) As Provincia


            If DM Is Nothing Then
                Throw New Eccezioni.GretaEasyEccezione("DataManager non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Return GetProvince(DM, _IdProvincia).First
            End If

        End Function
        Public Shared Function GetProvincia(ByVal _IdProvincia As Integer?) As Provincia
            Dim DM As New DataManager()
            Dim l As List(Of Provincia) = GetProvince(DM, _IdProvincia)
            DM.Dispose()
            Return l.First()
        End Function
        Public Shared Function GetProvince() As List(Of Provincia)
            Dim DM As New DataManager()
            Dim l As List(Of Provincia) = GetProvince(DM, Nothing)
            DM.Dispose()
            Return l
        End Function
        Public Shared Function GetProvince(ByVal DM As DataManager, ByVal _IdProvincia As Integer?) As List(Of Provincia)
            Dim DT As New DataTable
            Dim _StrSql As New StringBuilder
            Dim _Province As New List(Of Provincia)


            _StrSql.Append("SELECT * FROM VistaProvince")
            If _IdProvincia.HasValue Then _StrSql.Append(" WHERE IdProvincia=" & _IdProvincia.Value)

            Try
                DT = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Provincia As New Provincia
                    Dim _Regione As New Regione
                    _Provincia.GetOggetto(DR)
                    _Regione.GetOggetto(DR)
                    _Provincia.Regione = _Regione
                    _Province.Add(_Provincia)
                Next
            Catch ex As Exception

            End Try

            Return _Province
        End Function
    End Class
End Namespace