Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Namespace Controller
    Public Class UtenteController
#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdUtente As Integer?) As Utente
            Dim Dm As New DataManager
            Dim _Utente As Utente = Nothing
            Try

                _Utente = getOggetto(Dm, IdUtente)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Utente
        End Function
        Public Shared Function getOggetto(ByVal IdUtente As Integer?, ByVal IdCommittente As Integer?) As Utente
            Dim Dm As New DataManager
            Dim _Utente As Utente = Nothing
            Try

                _Utente = getOggetto(Dm, IdUtente, IdCommittente)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Utente
        End Function
        Public Shared Function getOggetto(ByVal username As String, ByVal pswd As String) As Utente
            Dim Dm As New DataManager
            Dim _Utente As Utente = Nothing
            Try

                _Utente = getOggetto(Dm, username, pswd)

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Utente
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?) As Utente
            Dim _StrSql As StringBuilder
            Dim _Utente As Utente = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select *")
                _StrSql.Append(" from Logins  with(nolock) ")
                _StrSql.Append(" Where IDUtente=" & IdUtente.ToString)
                _Utente = New Utente
                _Utente.ID = IdUtente
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Utente.GetOggetto(DR)
                    _Utente.Persona = PersonaController.getOggetto(DM, _Utente.ID)
                Else
                    Throw New GretaEasyEccezione("Utente non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Utente
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IdCommittente As Integer?) As Utente
            Dim _StrSql As StringBuilder
            Dim _Utente As Utente = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select *")
                _StrSql.Append(" from Logins l  with(nolock) ")
                _StrSql.Append(" Left outer JOIN UtentiCommittenti uc  with(nolock) on l.IDUtente=uc.IDUtente AND UC.IDCommittente=" & IdCommittente.ToString)
                _StrSql.Append(" Left outer JOIN Ruoli r  with(nolock) on uc.IDRuolo=r.IDRuolo")
                _StrSql.Append(" Where l.IDUtente=" & IdUtente.ToString)
                _Utente = New Utente
                _Utente.ID = IdUtente
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count < 1 Then
                    Throw New GretaEasyEccezione("Utente non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim index As Integer = 0
                    For Each DR As DataRow In DT.Rows
                        If index = 0 Then
                            _Utente.GetOggetto(DR)
                            _Utente.Persona = PersonaController.getOggetto(DM, _Utente.ID)
                        End If
                        If _Utente.Ruoli Is Nothing Then
                            _Utente.Ruoli = New List(Of Ruolo)
                        End If
                        Dim _Ruolo As New Ruolo
                        _Ruolo.GetOggetto(DR)
                        If _Ruolo.ID.HasValue Then _Utente.Ruoli.Add(_Ruolo)
                        index += 1
                    Next
                End If
            End If
            Return _Utente
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal username As String, ByVal pswd As String) As Utente
            Dim _StrSql As StringBuilder
            Dim _Utente As Utente = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select *")
                _StrSql.Append(" from Logins l  with(nolock) ")
                _StrSql.Append(" INNER JOIN UtentiCommittenti uc  with(nolock) on l.IDUtente=uc.IDUtente")
                _StrSql.Append(" INNER JOIN Ruoli r  with(nolock) on uc.IDRuolo=r.IDRuolo")
                _StrSql.Append(" Where l.Userid=" & username & " AND l.password=" & pswd)
                _Utente = New Utente
                _Utente.UserName = username
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count < 1 Then
                    Throw New GretaEasyEccezione("Utente non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim index As Integer = 0
                    For Each DR As DataRow In DT.Rows
                        If index = 0 Then
                            _Utente.GetOggetto(DR)
                            _Utente.Persona = PersonaController.getOggetto(DM, _Utente.ID)
                        End If
                        If _Utente.Ruoli Is Nothing Then
                            _Utente.Ruoli = New List(Of Ruolo)
                        End If
                        Dim _Ruolo As New Ruolo
                        _Ruolo.GetOggetto(DR)
                        _Utente.Ruoli.Add(_Ruolo)
                        index += 1
                    Next
                End If
            End If
            Return _Utente
        End Function
#End Region

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Utente As Utente) As Utente
            Dim _StrSql As StringBuilder
            If _Utente.ID.HasValue AndAlso _Utente.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _Utente.Persona = PersonaController.Aggiorna(DM, _Utente.Persona)

                    _StrSql = New StringBuilder("SELECT * FROM Logins with(nolock) Where IDUtente=" & _Utente.ID)

                    Dim DT As DataTable
                    DT = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        If DR("UserID").ToString <> _Utente.UserName Or DR("Password").ToString <> _Utente.Password Then
                            DR = _Utente.PutOggetto(DR)
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                        End If
                    Else
                        _Utente = Inserisci(DM, _Utente)
                    End If
                    AggiornaRuoli(DM, _Utente)
                End If
            Else
                _Utente = Inserisci(DM, _Utente)
            End If
            Return _Utente
        End Function

        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Utente As Utente) As Boolean
            Return Nothing
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Utente As Utente) As Utente
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim p As Persona = PersonaController.Aggiorna(DM, _Utente.Persona)
                _Utente.Persona = p
                _Utente.IDUtenteOperatore = p.IDUtente
                _Utente.DataOperazione = p.DataOperazione
                _Utente.ID = p.ID
                '_Utente.Persona.ID =_Utente.ID
                _StrSql = New StringBuilder("SELECT * FROM Logins Where 1=2")
                Dim DT As DataTable
                DT = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Utente.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                AggiornaRuoli(DM, _Utente)
            End If
            Return _Utente
        End Function
        Private Shared Sub AggiornaRuoli(ByVal dm As DataManager, ByVal _Utente As Utente)
            Dim _StrSql As StringBuilder

            Dim TuttiRuoli As List(Of Ruolo) = RuoloController.ListaRuoli(SicurezzaUtente.IdentitaCorrente.IdCommittente)

            _StrSql = New StringBuilder("SELECT * FROM UtentiCommittenti with(nolock) Where IDUtente=" & _Utente.ID)
            Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
            DT.PrimaryKey = New DataColumn() {DT.Columns("IdRuolo")}

            For Each r2 As Ruolo In TuttiRuoli
                Dim r As Ruolo = r2
                Dim dr As DataRow = DT.Rows.Find(r.ID)

                If _Utente.Ruoli IsNot Nothing AndAlso _Utente.Ruoli.FindIndex(Function(ru) ru.ID = r.ID) > -1 Then
                    If dr Is Nothing Then
                        dr = DT.NewRow
                        dr("IdUtente") = _Utente.ID
                        dr("IdRuolo") = r.ID
                        dr("IdCommittente") = SicurezzaUtente.IdentitaCorrente.IdCommittente
                        DT.Rows.Add(dr)
                    End If
                Else
                    If dr IsNot Nothing Then dr.Delete()
                End If
            Next
            dm.UpdateDataTable(DT, _StrSql.ToString)
        End Sub
        Public Shared Function ListaUtenti(ByVal IDCommittente As Integer?) As List(Of Utente)
            Dim listUtenti As New List(Of Utente)
            Dim Dm As New DataManager
            Try
                listUtenti = ListaUtenti(Dm, Nothing, IDCommittente, False, String.Empty, Nothing)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listUtenti
        End Function
        Public Shared Function ListaUtenti(ByVal IDCommittente As Integer?, ByVal SoloInterni As Boolean, ByVal Denominazione As String, ByVal count As Integer?) As List(Of Utente)
            Dim listUtenti As New List(Of Utente)
            If IDCommittente.HasValue Then
                Dim Dm As New DataManager
                Try
                    listUtenti = ListaUtenti(Dm, Nothing, IDCommittente, SoloInterni, Denominazione, count)
                Catch ex As Exception
                    Throw ex
                Finally
                    Dm.Dispose()
                End Try
            End If
            Return listUtenti
        End Function

        Public Shared Function ListaUtenti(ByVal CodRuolo As String, ByVal SoloInterni As Boolean, ByVal Denominazione As String, ByVal count As Integer?) As List(Of Utente)
            Dim listUtenti As New List(Of Utente)

            Dim Dm As New DataManager
            Try
                listUtenti = ListaUtenti(Dm, CodRuolo, Nothing, SoloInterni, Denominazione, count)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listUtenti
        End Function

        Public Shared Function ListaUtenti(ByVal DM As DataManager, CodRuolo As String, ByVal IDCommittente As Integer?, ByVal SoloInterni As Boolean, ByVal Denominazione As String, ByVal count As Integer?) As List(Of Utente)
            Dim listUtenti As New List(Of Utente)
            Dim _StrSql As New StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select distinct")
                If count.HasValue Then _StrSql.Append(" TOP " & count.ToString)
                _StrSql.Append(" l.*,U.*")
                _StrSql.Append(" from Logins l  with(nolock)")
                _StrSql.Append(" INNER JOIN Utenti u  with(nolock) on l.IDUtente=u.IDUtente")
                _StrSql.Append(" left OUTER JOIN UtentiCommittenti uc  with(nolock) on l.IDUtente=uc.IDUtente")
                _StrSql.Append(" left OUTER JOIN Ruoli r  with(nolock) on uc.IDruolo=r.IDruolo")
                _StrSql.Append(" WHERE ( DataFine is null OR DataFine>=getdate() )")

                If IDCommittente.HasValue Then _StrSql.Append(" AND UC.IDCommittente=" & IDCommittente.ToString)
                If Not String.IsNullOrWhiteSpace(CodRuolo) Then _StrSql.Append(" AND r.codruolo='" & CodRuolo & "'")

                If SoloInterni Then _StrSql.Append(" AND u.Interno=1")
                If Not String.IsNullOrEmpty(Denominazione) Then _StrSql.Append(" and cognome +isnull(' '+nome,'') like '%" & Denominazione & "%'")
                _StrSql.Append(" order by U.Cognome,U.Nome")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Utente As New Utente
                    _Utente.GetOggetto(DR)
                    _Utente.Persona.GetOggetto(DR)
                    listUtenti.Add(_Utente)
                Next
            End If
            Return listUtenti
        End Function
        Public Shared Function ListaUtentiDominio(ByVal IDDominio As Integer?, ByVal SoloInterni As Boolean, ByVal Denominazione As String, ByVal count As Integer?) As List(Of Utente)
            Dim listUtenti As New List(Of Utente)
            Dim Dm As New DataManager
            Try
                listUtenti = ListaUtentiDominio(Dm, IDDominio, SoloInterni, Denominazione, count)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listUtenti
        End Function
        Public Shared Function ListaUtentiDominio(ByVal DM As DataManager, ByVal IDDominio As Integer, ByVal SoloInterni As Boolean, ByVal Denominazione As String, ByVal count As Integer?) As List(Of Utente)
            Dim listUtenti As New List(Of Utente)
            Dim _StrSql As New StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select distinct ")
                If count.HasValue Then _StrSql.Append(" TOP " & count.ToString)
                _StrSql.Append(" l.*,U.*")
                _StrSql.Append(" from Logins l with(nolock) ")
                _StrSql.Append(" INNER JOIN Utenti u with(nolock) on l.IDUtente=u.IDUtente")
                _StrSql.Append(" WHERE ( DataFine is null OR DataFine>=getdate() )")
                _StrSql.Append(" AND U.IDDominio=" & IDDominio.ToString)
                If SoloInterni Then _StrSql.Append(" AND u.Interno=1")
                If Not String.IsNullOrEmpty(Denominazione) Then _StrSql.Append(" and cognome +isnull(' '+nome,'') like '%" & Denominazione & "%'")
                _StrSql.Append(" order by U.Cognome,U.Nome")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Utente As New Utente
                    _Utente.GetOggetto(DR)
                    _Utente.Persona.GetOggetto(DR)
                    listUtenti.Add(_Utente)
                Next
            End If
            Return listUtenti
        End Function

        Public Shared Function RicercaUtenti(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Utente)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Utente)
            Dim _Utente As Utente
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select Distinct U.*,L.*,VI.*")
            _StrSql.Append(" from Utenti U with(nolock)")
            _StrSql.Append(" INNER JOIN Logins L  with(nolock) ON U.IDUtente=L.IDUtente")
            _StrSql.Append(" INNER JOIN UtentiCommittenti UC  with(nolock) ON U.IDUtente=UC.IDUtente")
            _StrSql.Append(" INNER JOIN Ruoli R  with(nolock) ON UC.IDRuolo=R.IDRuolo")
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi VI  with(nolock) ON U.IDIndirizzoResidenza=VI.IDIndirizzo")
            _StrSql.Append(" Where 1=1 ")
            _StrSql.Append(" and UC.IdCommittente=" & _IDCommittente.Value.ToString)
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Persona.Denominazione".ToLower
                        _StrSql.Append(" AND U.Cognome+isnull(', '+U.Nome,'') like '" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                    Case "Interno".ToLower
                        _StrSql.Append(" AND U.Interno=" & Varie.CBoolean(_HashTable(Prop)).ToBit)
                    Case "Ruolo".ToLower
                        _StrSql.Append(" AND UC.IDRuolo=" & _HashTable(Prop).ToString)
                    Case "CodRuolo".ToLower
                        _StrSql.Append(" AND R.CodRuolo='" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each dr As DataRow In DT.Rows
                _Utente = New Utente
                _Utente.GetOggetto(dr)
                _Utente.Persona.GetOggetto(dr)
                _Utente.Persona.IndirizzoResidenza.GetOggetto(dr)
                '_Utente.IDUtente = _IDUtente
                l.Add(_Utente)
            Next

            Return l
        End Function
        Public Shared Function ListaRuoliUtente(ByVal _IdUtente As Integer, ByVal _IdCommittente As Integer) As List(Of Ruolo)
            Dim ruoli As New List(Of Ruolo)
            Dim _ruolo As Ruolo
            Dim dm As New DataManager
            Dim dt As New DataTable
            dt = dm.GetDataTable("select * from UtentiCommittenti with(nolock) where IdUtente=" & _IdUtente & " and IdCommittente = " & _IdCommittente)
            If dt.Rows.Count > 0 Then
                For Each dr As DataRow In dt.Rows
                    _ruolo = New Ruolo
                    _ruolo.GetOggetto(dr)
                    ruoli.Add(_ruolo)
                Next
            End If
            Return ruoli
        End Function

        Public Shared Function UserIsInRole(ByVal _IdUtente As Integer, ByVal _CodRuolo As String) As Boolean
            Dim _IsInRole As Boolean = False
            Dim dm As New DataManager
            Dim dt As New DataTable

            ' Split string based on spaces
            Dim roles As String() = _CodRuolo.Split(New Char() {","c})
            ' Use For Each loop over words and display them
            Dim rolesToSearch As String = ""
            For Each role In roles
                rolesToSearch = rolesToSearch + "'" + role + "',"
            Next
            rolesToSearch = rolesToSearch.Substring(0, rolesToSearch.Length - 1)

            dt = dm.GetDataTable("Select * from UtentiCommittenti UC inner join Ruoli R on UC.IDRuolo = R.IDRuolo where UC.IdUtente=" & _IdUtente & " and CodRuolo in (" & rolesToSearch & ")")

            If dt.Rows.Count > 0 Then
                _IsInRole = True
            End If

            Return _IsInRole
        End Function
    End Class
End Namespace
