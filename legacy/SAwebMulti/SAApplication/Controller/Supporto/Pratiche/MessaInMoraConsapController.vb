
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.MessaInMoraCONSAP
Imports SAApplication.Controller.Documenti
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class MessaInMoraConsapController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDMessaInMoraConsap As Integer?) As MessaInMoraCONSAP
            Dim _MessaInMoraConsap As MessaInMoraCONSAP = Nothing
            Dim Dm As New DataManager
            Try
                _MessaInMoraConsap = getOggetto(Dm, IDMessaInMoraConsap)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _MessaInMoraConsap
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDMessaInMoraConsap As Integer?) As MessaInMoraCONSAP
            Dim _StrSql As StringBuilder
            Dim _MessaInMoraConsap As MessaInMoraCONSAP = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.* ")
                _StrSql.Append(" from MesseInMoraConsap m")
                _StrSql.Append(" Where IDMessaInMoraConsap=" & IDMessaInMoraConsap.ToString)

                _MessaInMoraConsap = New MessaInMoraCONSAP
                _MessaInMoraConsap.ID = IDMessaInMoraConsap
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _MessaInMoraConsap.GetOggetto(DR)
                    _MessaInMoraConsap.Proforma = ProFormaController.GetOggetto(DM, _MessaInMoraConsap.IDUtente, _MessaInMoraConsap.Proforma.ID)
                Else
                    Throw New GretaEasyEccezione("MessaInMoraConsap non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _MessaInMoraConsap
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _MessaInMoraConsap As MessaInMoraCONSAP) As MessaInMoraCONSAP
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _MessaInMoraConsap.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM MesseInMoraConsap Where IDMessaInMoraConsap=" & _MessaInMoraConsap.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _MessaInMoraConsap.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _MessaInMoraConsap = Inserisci(DM, _MessaInMoraConsap)
                End If
            End If
            Return _MessaInMoraConsap
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _MessaInMoraConsap As MessaInMoraCONSAP) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _MessaInMoraConsap As MessaInMoraCONSAP) As MessaInMoraCONSAP
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _MessaInMoraConsap.IdUtenteCreazione.HasValue Then _MessaInMoraConsap.IdUtenteCreazione = _MessaInMoraConsap.IDUtente
                If Not _MessaInMoraConsap.DataCreazione.HasValue Then _MessaInMoraConsap.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM MesseInMoraConsap Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _MessaInMoraConsap.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _MessaInMoraConsap.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _MessaInMoraConsap
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetMesseInMoraConsap(ByVal _IDUtente As Integer?) As List(Of MessaInMoraCONSAP)
            Dim Dm As New DataManager
            Dim _List As List(Of MessaInMoraCONSAP) = Nothing
            Try
                _List = MessaInMoraConsapController.GetMesseInMoraConsap(Dm, _IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function

        Public Shared Function GetMesseInMoraConsap(ByVal Dm As DataManager, ByVal _IDUtente As Integer?) As List(Of MessaInMoraCONSAP)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@IDUtente", _IDUtente))
            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetMesseInMoraConsap", ht)

            Return MessaInMoraConsapController.GetLista(dt)
        End Function
        Private Shared Function GetLista(ByVal dt As DataTable) As List(Of MessaInMoraCONSAP)
            Dim _MesseInMoraConsap As New List(Of MessaInMoraCONSAP)
            Dim _MessaInMoraConsap As MessaInMoraCONSAP

            For Each DR As DataRow In dt.Rows
                _MessaInMoraConsap = New MessaInMoraCONSAP
                _MessaInMoraConsap.GetOggetto(DR)
                _MessaInMoraConsap.Proforma.GetOggetto(DR)
                _MessaInMoraConsap.Proforma.Pratica.GetOggetto(DR)
                _MesseInMoraConsap.Add(_MessaInMoraConsap)
            Next

            Return _MesseInMoraConsap
        End Function

#End Region

        'Public GetConve As IEnumerable(Of MessaInMoraConsap) = From conv In GetMesseInMoraConsap()

        Public Shared Function RicercaMesseInMoraConsap(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of MessaInMoraCONSAP)
            Dim _StrSql As New StringBuilder
            '_StrSql.Append("select ")
            'If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            '_StrSql.Append(" * from MesseInMoraConsap ")
            '_StrSql.Append(" where 1=1 ")
            'For Each Prop As String In _HashTable.Keys
            '    Select Case Prop.ToLower
            '        Case "NumeroMessaInMoraConsap".ToLower
            '            _StrSql.Append(" AND NumeroMessaInMoraConsap like '%" & _HashTable(Prop).ToString & "%'")
            '        Case "DescrizioneMessaInMoraConsap".ToLower
            '            _StrSql.Append(" AND DescrizioneMessaInMoraConsap like '%" & _HashTable(Prop).ToString & "%'")
            '        Case "DataScadenzaDal".ToLower
            '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaDal AS FLOAT)) AS DATETIME) >= '" & _HashTable(Prop).ToString & "'")
            '        Case "DataScadenzaAl".ToLower
            '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaAl AS FLOAT)) AS DATETIME) <= '" & _HashTable(Prop).ToString & "'")
            '    End Select
            'Next
            '_StrSql.Append(" Order by NumeroMessaInMoraConsap")
            Dim dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            Return MessaInMoraConsapController.GetLista(dt)

        End Function
        Public Shared Function GetListaIpotesiRisarcimento() As DataTable
            Dim dm As New DataManager
            Dim dt As DataTable = Nothing
            Try
                dt = dm.GetDataTable("Select IDIpotesiRisarcimento,CodiceIpotesiRisarcimento+' - '+IpotesiRisarcimento from IpotesiRisarcimentoDanni order by CodiceIpotesiRisarcimento")
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function

    End Class
End Namespace