Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller
    Public Class OrganigrammaController
#Region "GetOggetto"
        Public Shared Function getOggetto(ByVal IDCommittente As Integer?, ByVal IDOrganigramma As Integer?) As Organigramma
            Dim Dm As New DataManager
            Try
                Return getOggetto(Dm, IDCommittente, IDOrganigramma)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDCommittente As Integer?, ByVal IDOrganigramma As Integer?) As Organigramma
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _Organigramma As New Organigramma

            _Organigramma.ID = IDOrganigramma
            _Organigramma.IDCommittente = IDCommittente
            Dim _StrSql As New StringBuilder("SELECT * FROM Organigrammi Where IDOrganigramma=" & IDOrganigramma)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count() > 0 Then
                _Organigramma.GetOggetto(DT.Rows(0))
                _Organigramma.RuoliOrganizzativi = RuoloOrganizzativoController.ListaRuoliOrganizzativi(DM, _Organigramma.ID)
            Else
                Throw New GretaEasyEccezione("Organigramma non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If

            Return _Organigramma
        End Function
#End Region

        Public Shared Function Aggiorna(ByVal _DM As DataManager, ByVal _Organigramma As Organigramma) As Organigramma
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            If _Organigramma.ID > 0 Then
                Dim _StrSql As New StringBuilder("SELECT * FROM Organigrammi where IDOrganigramma=" & _Organigramma.ID)
                Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Organigramma.PutOggetto(DR)
                    _DM.UpdateDataTable(DT, _StrSql.ToString)
                End If
            Else
                _Organigramma = Inserisci(_DM, _Organigramma)
            End If
            Return _Organigramma
        End Function
        Public Shared Function Elimina(ByVal _DM As DataManager, ByVal _Organigramma As Organigramma) As Boolean
            Try
                _Organigramma.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Aggiorna(_DM, _Organigramma)
                Return True
            Catch
                Return False
            End Try
        End Function
        Public Shared Function Inserisci(ByVal _DM As DataManager, ByVal _Organigramma As Organigramma) As Organigramma
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder("SELECT * FROM Organigrammi where 1=2")
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _Organigramma.PutOggetto(DR)
            DT.Rows.Add(DR)
            _DM.UpdateDataTable(DT, _StrSql.ToString)
            _Organigramma.ID = CInt(_DM.ExScalarSql("select @@identity"))
            Return _Organigramma
        End Function
#Region "Liste"
        Public Shared Function ListeOrganigrammi(ByVal IDCommittente As Integer) As List(Of Organigramma)
            Dim ListaOrganigrammi As New List(Of Organigramma)
            Dim DM As New DataManager
            Try
                ListaOrganigrammi = ListeOrganigrammi(DM, IDCommittente)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return ListaOrganigrammi
        End Function
        Public Shared Function ListeOrganigrammi(ByVal DM As DataManager, ByVal IDCommittente As Integer) As List(Of Organigramma)
            Dim ListaOrganigrammi As New List(Of Organigramma)
            Dim _StrSql As New StringBuilder("SELECT * FROM Organigrammi Where IDCommittente=" & IDCommittente & " ORDER BY Nome")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _Organigramma As New Organigramma
                _Organigramma.GetOggetto(DR)
                ListaOrganigrammi.Add(_Organigramma)
            Next
            Return ListaOrganigrammi
        End Function
        Public Shared Function RicercaOrganigramma(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Organigramma)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Organigramma)
            Dim _Organigramma As Organigramma

            Dim _StrSql As New StringBuilder
            _StrSql.Append(" SELECT ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            _StrSql.Append(" *")
            _StrSql.Append(" from")
            _StrSql.Append(" Organigrammi")
            _StrSql.Append(" where")
            _StrSql.Append(" IDCommittente=" & _IDCommittente)
            _StrSql.Append(" and Cancellato=0")

            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Codice".ToLower
                        _StrSql.Append(" AND Codice='" & _HashTable(Prop).ToString & "'")
                    Case "Parametro1".ToLower
                        _StrSql.Append(" AND Nome like '%" & _HashTable(Prop).ToString & "%'")
                End Select
            Next
            _StrSql.Append(" Order By Nome")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In DT.Rows
                _Organigramma = New Organigramma
                _Organigramma.GetOggetto(dr)
                '_TipoWorkFlow.IDUtente = _IDUtente
                l.Add(_Organigramma)
            Next

            Return l
        End Function
#End Region
    End Class
End Namespace