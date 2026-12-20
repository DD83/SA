
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.ModelloIterLiquidativo
Imports SAApplication.Controller.Documenti
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class ModelloIterLiquidativoController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDModelloIterLiquidativo As Integer?, ByVal ConVerbale As Boolean?) As ModelloIterLiquidativo
            Dim _ModelloIterLiquidativo As ModelloIterLiquidativo = Nothing
            Dim Dm As New DataManager
            Try
                _ModelloIterLiquidativo = getOggetto(Dm, IDModelloIterLiquidativo, Nothing, ConVerbale)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _ModelloIterLiquidativo
        End Function

        Public Shared Function getOggetto(ByVal CodiceModello As String, ByVal ConVerbale As Boolean?) As ModelloIterLiquidativo
            Dim _ModelloIterLiquidativo As ModelloIterLiquidativo = Nothing
            Dim Dm As New DataManager
            Try
                _ModelloIterLiquidativo = getOggetto(Dm, Nothing, CodiceModello, ConVerbale)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _ModelloIterLiquidativo
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDModelloIterLiquidativo As Integer?, ByVal CodiceModello As String, ByVal ConVerbale As Boolean?) As ModelloIterLiquidativo
            Dim _StrSql As StringBuilder
            Dim _ModelloIterLiquidativo As ModelloIterLiquidativo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.*")
                _StrSql.Append(" from ModelliIterLiquidativi m")
                _StrSql.Append(" Where 1=1")
                If ConVerbale.HasValue Then _StrSql.Append(" and (Verbale is null or Verbale=" & ConVerbale.ToBit & ")")
                If IDModelloIterLiquidativo.HasValue Then _StrSql.Append(" and IDModelloIterLiquidativo = " & IDModelloIterLiquidativo.ToString)
                If Not String.IsNullOrWhiteSpace(CodiceModello) Then _StrSql.Append(" and CodiceModello = '" & CodiceModello & "'")

                _ModelloIterLiquidativo = New ModelloIterLiquidativo

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _ModelloIterLiquidativo.GetOggetto(DR)
                    _ModelloIterLiquidativo.ModelliCollegati = GetModelliCollegati(_ModelloIterLiquidativo.ID, Nothing)
                Else
                    Throw New GretaEasyEccezione("ModelloIterLiquidativo non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _ModelloIterLiquidativo
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _ModelloIterLiquidativo As ModelloIterLiquidativo) As ModelloIterLiquidativo
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _ModelloIterLiquidativo.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM ModelliIterLiquidativi Where IDModelloIterLiquidativo=" & _ModelloIterLiquidativo.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _ModelloIterLiquidativo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _ModelloIterLiquidativo = Inserisci(DM, _ModelloIterLiquidativo)
                End If
            End If
            Return _ModelloIterLiquidativo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _ModelloIterLiquidativo As ModelloIterLiquidativo) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _ModelloIterLiquidativo As ModelloIterLiquidativo) As ModelloIterLiquidativo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _ModelloIterLiquidativo.IdUtenteCreazione.HasValue Then _ModelloIterLiquidativo.IdUtenteCreazione = _ModelloIterLiquidativo.IDUtente
                If Not _ModelloIterLiquidativo.DataCreazione.HasValue Then _ModelloIterLiquidativo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM ModelliIterLiquidativi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _ModelloIterLiquidativo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ModelloIterLiquidativo.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _ModelloIterLiquidativo
        End Function
#End Region


#Region "Lista"
        Public Shared Function GetListaModelliIterLiquidativo() As List(Of ModelloIterLiquidativo)
            Dim Dm As New DataManager
            Dim _List As List(Of ModelloIterLiquidativo) = Nothing
            Try
                _List = ModelloIterLiquidativoController.GetListaModelliIterLiquidativo(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function

        Public Shared Function GetListaModelliIterLiquidativo(ByVal Dm As DataManager) As List(Of ModelloIterLiquidativo)

            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select m.* ")
            _StrSql.Append(" from ModelliIterLiquidativi m")
            _StrSql.Append(" order by m.codicemodello")
            Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString)

            Return ModelloIterLiquidativoController.GetLista(dt, Nothing)
        End Function
        Private Shared Function GetLista(ByVal dt As DataTable, ByVal ConVerbale As Boolean?) As List(Of ModelloIterLiquidativo)
            Dim _ModelliIterLiquidativi As New List(Of ModelloIterLiquidativo)
            Dim _ModelloIterLiquidativo As ModelloIterLiquidativo

            For Each DR As DataRow In dt.Rows
                _ModelloIterLiquidativo = New ModelloIterLiquidativo
                _ModelloIterLiquidativo.GetOggetto(DR)

                _ModelloIterLiquidativo.ModelliCollegati = GetModelliCollegati(_ModelloIterLiquidativo.ID, ConVerbale)

                _ModelliIterLiquidativi.Add(_ModelloIterLiquidativo)
            Next

            Return _ModelliIterLiquidativi
        End Function


        Public Shared Function GetModelliCollegati(ByVal _IDModelloIterLiquidativo As Integer?, ByVal ConVerbale As Boolean?) As List(Of ModelloIterLiquidativo)
            Dim dm As New DataManager
            Dim l As New List(Of ModelloIterLiquidativo)
            Try

                Dim _StrSql As New StringBuilder
                _StrSql.Append("Select m.*,c.GiorniAttivazioneAutomatica ")
                _StrSql.Append(" from CollegamentiModelliIterLiquidativi c")
                _StrSql.Append(" inner join ModelliIterLiquidativi m on c.IDModelloIterLiquidativoCollegato=m.IDModelloIterLiquidativo")
                _StrSql.Append(" Where c.IDModelloIterLiquidativo=" & _IDModelloIterLiquidativo.ToString)
                If ConVerbale.HasValue Then _StrSql.Append(" and (Verbale is null or Verbale=" & ConVerbale.ToBit & ")")
                Dim dt As DataTable = dm.GetDataTable(_StrSql.ToString)
                l = GetLista(dt, ConVerbale)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return l
        End Function

#End Region

    End Class
End Namespace