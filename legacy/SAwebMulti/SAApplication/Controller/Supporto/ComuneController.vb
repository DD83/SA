Imports System.Text
Imports SAApplication.Oggetti.Supporto.Property
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto
Namespace Controller.Supporto
    Public Class ComuneController
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IdComune As Integer?) As Comune

            If DM Is Nothing Then
                Throw New Eccezioni.GretaEasyEccezione("DataManager non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Return GetComuni(DM, _IdComune).First
            End If

        End Function
        Public Shared Function GetComuni(ByVal prefixText As String, ByVal count As Integer) As List(Of Comune)
            If count = 0 Then count = 10
            Dim DM As New DataManager()
            Dim _StrSql As String = "SELECT TOP " & count.ToString & " * FROM VistaComuni " & _
                " WHERE Comune like '" & prefixText.Replace("'", "''") & "%'" & _
                " ORDER By Comune"
            Dim l As List(Of Comune) = GetComuni(DM, _StrSql.ToString)
            DM.Dispose()
            Return l
        End Function
        Public Shared Function GetComuni() As List(Of Comune)
            Dim DM As New DataManager()
            Dim l As List(Of Comune) = GetComuni(DM)
            DM.Dispose()
            Return l
        End Function
        Public Shared Function GetComune(ByVal _IdComune As Integer?) As Comune
            Dim DM As New DataManager()
            Dim c As Comune = GetComuni(DM, _IdComune).First
            DM.Dispose()
            Return c
        End Function

        Public Shared Function GetComuni(ByVal DM As DataManager) As List(Of Comune)
            Dim _StrSql As String = "SELECT * FROM VistaComuni"
            Return GetComuni(DM, _StrSql.ToString)
        End Function
        Public Shared Function GetComuni(ByVal DM As DataManager, ByVal _IdComune As Integer?) As List(Of Comune)
            Dim _StrSql As String = "SELECT * FROM VistaComuni WHERE IdComune=" & _IdComune.Value
            Return GetComuni(DM, _StrSql.ToString)
        End Function
        Private Shared Function GetComuni(ByVal dm As DataManager, ByVal _strSql As String) As List(Of Comune)
            Dim DT As New DataTable
            Dim _Comuni As New List(Of Comune)


            Try
                DT = dm.GetDataTable(_strSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Comune As New Comune
                    Dim _Provincia As New Provincia
                    Dim _Regione As New Regione
                    _Comune.GetOggetto(DR)
                    _Provincia.GetOggetto(DR)
                    _Regione.GetOggetto(DR)
                    _Provincia.Regione = _Regione
                    _Comune.Provincia = _Provincia
                    _Comuni.Add(_Comune)
                Next
            Catch ex As Exception

            End Try

            Return _Comuni
        End Function

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Comune As Comune) As Comune
            Dim _StrSql As New StringBuilder
            If Not GestioneOgetti.NothingOrMinValue(_Comune.ID) Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM Comuni WHERE IDComune=" & _Comune.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Comune.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Comune = ComuneController.Inserisci(DM, _Comune)
            End If
            Return _Comune
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Comune As Comune) As Comune
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Comune.IdUtenteCreazione.HasValue Then _Comune.IdUtenteCreazione = _Comune.IDUtente
                If Not _Comune.DataCreazione.HasValue Then _Comune.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM Comuni WHERE 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Comune.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Comune.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Comune
        End Function

    End Class
End Namespace