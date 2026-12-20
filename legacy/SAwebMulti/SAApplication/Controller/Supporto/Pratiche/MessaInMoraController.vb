
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.MessaInMora
Imports SAApplication.Controller.Documenti
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class MessaInMoraController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDMessaInMora As Integer?) As MessaInMora
            Dim _MessaInMora As MessaInMora = Nothing
            Dim Dm As New DataManager
            Try
                _MessaInMora = getOggetto(Dm, IDMessaInMora)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _MessaInMora
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDMessaInMora As Integer?) As MessaInMora
            Dim _StrSql As StringBuilder
            Dim _MessaInMora As MessaInMora = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.* ")
                _StrSql.Append(" from MesseInMora m")
                _StrSql.Append(" Where IDMessaInMora=" & IDMessaInMora.ToString)

                _MessaInMora = New MessaInMora
                _MessaInMora.ID = IDMessaInMora
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _MessaInMora.GetOggetto(DR)
                    _MessaInMora.Pratica = PraticaController.GetOggetto(DM, _MessaInMora.IDUtente, _MessaInMora.Pratica.ID)
                    If _MessaInMora.Proforma.ID.HasValue Then _MessaInMora.Proforma = ProFormaController.GetOggetto(DM, _MessaInMora.IDUtente, _MessaInMora.Proforma.ID)
                Else
                    Throw New GretaEasyEccezione("MessaInMora non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _MessaInMora
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _MessaInMora As MessaInMora) As MessaInMora
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _MessaInMora.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM MesseInMora Where IDMessaInMora=" & _MessaInMora.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _MessaInMora.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _MessaInMora = Inserisci(DM, _MessaInMora)
                End If
            End If
            Return _MessaInMora
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _MessaInMora As MessaInMora) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _MessaInMora As MessaInMora) As MessaInMora
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _MessaInMora.IdUtenteCreazione.HasValue Then _MessaInMora.IdUtenteCreazione = _MessaInMora.IDUtente
                If Not _MessaInMora.DataCreazione.HasValue Then _MessaInMora.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM MesseInMora Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _MessaInMora.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _MessaInMora.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _MessaInMora
        End Function

#End Region


        '#Region "Lista"
        '        Public Shared Function GetMesseInMora(ByVal _IDUtente As Integer?) As List(Of MessaInMora)
        '            Dim Dm As New DataManager
        '            Dim _List As List(Of MessaInMora) = Nothing
        '            Try
        '                _List = MessaInMoraController.GetMesseInMora(Dm, _IDUtente)
        '            Catch ex As Exception
        '            Finally
        '                Dm.Dispose()
        '            End Try
        '            Return _List
        '        End Function

        '        Public Shared Function GetMesseInMora(ByVal Dm As DataManager, ByVal _IDUtente As Integer?) As List(Of MessaInMora)

        '            Dim ht As New List(Of SqlClient.SqlParameter)
        '            ht.Add(New SqlClient.SqlParameter("@IDUtente", _IDUtente))
        '            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetMesseInMora", ht)

        '            Return MessaInMoraController.GetLista(dt)
        '        End Function
        '        Private Shared Function GetLista(ByVal dt As DataTable) As List(Of MessaInMora)
        '            Dim _MesseInMora As New List(Of MessaInMora)
        '            Dim _MessaInMora As MessaInMora

        '            For Each DR As DataRow In dt.Rows
        '                _MessaInMora = New MessaInMora
        '                _MessaInMora.GetOggetto(DR)
        '                _MessaInMora.Proforma.GetOggetto(DR)
        '                _MessaInMora.Proforma.Pratica.GetOggetto(DR)
        '                _MesseInMora.Add(_MessaInMora)
        '            Next

        '            Return _MesseInMora
        '        End Function

        '#End Region

        'Public GetConve As IEnumerable(Of MessaInMora) = From conv In GetMesseInMora()

        'Public Shared Function RicercaMesseInMora(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of MessaInMora)
        '    Dim _StrSql As New StringBuilder
        '    '_StrSql.Append("select ")
        '    'If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
        '    '_StrSql.Append(" * from MesseInMora ")
        '    '_StrSql.Append(" where 1=1 ")
        '    'For Each Prop As String In _HashTable.Keys
        '    '    Select Case Prop.ToLower
        '    '        Case "NumeroMessaInMora".ToLower
        '    '            _StrSql.Append(" AND NumeroMessaInMora like '%" & _HashTable(Prop).ToString & "%'")
        '    '        Case "DescrizioneMessaInMora".ToLower
        '    '            _StrSql.Append(" AND DescrizioneMessaInMora like '%" & _HashTable(Prop).ToString & "%'")
        '    '        Case "DataScadenzaDal".ToLower
        '    '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaDal AS FLOAT)) AS DATETIME) >= '" & _HashTable(Prop).ToString & "'")
        '    '        Case "DataScadenzaAl".ToLower
        '    '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaAl AS FLOAT)) AS DATETIME) <= '" & _HashTable(Prop).ToString & "'")
        '    '    End Select
        '    'Next
        '    '_StrSql.Append(" Order by NumeroMessaInMora")
        '    Dim dt As DataTable = DM.GetDataTable(_StrSql.ToString)
        '    Return MessaInMoraController.GetLista(dt)

        'End Function


    End Class
End Namespace