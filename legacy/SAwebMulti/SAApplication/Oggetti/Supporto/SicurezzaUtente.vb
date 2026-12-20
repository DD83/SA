Imports System.Web.Security
Imports System.Web
Imports System.Text
Imports System.Drawing
Imports System.Data.SqlClient
Imports System.Configuration

Namespace Oggetti.Supporto

    ''' <summary>
    ''' La Classe Sicurezza permette di gestire la login e tutti
    ''' i dati ad essa inerenti come ad es. Utente, Committente etc.
    ''' </summary>
    ''' <remarks></remarks>
    <Serializable()> _
    Public Class SicurezzaUtente

        Const NomeCookie As String = "SA21"
#Region "Enumeratori"

        ''' <summary>
        ''' Questo enumerato dichiara i livelli di Accesso ad un oggetto o funzione
        ''' </summary>
        ''' <remarks></remarks>
        ''' 
        Public Enum LivelloAccesso
            negato = -1
            visualizza = 0
            inserisci = 1
            modifica = 2
            cancella = 3
        End Enum



#End Region

        ''' <summary>
        ''' Questa funzione restituisce l'identità attualmente autenticata in Greta.
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function IdentitaCorrente() As Oggetti.Utente

            If Not HttpContext.Current.Request.IsAuthenticated() Then
                Return New Oggetti.Utente
            Else
                'Return New Oggetti.Utente
                Return CType(HttpContext.Current.User, Oggetti.Utente)
            End If
        End Function


        ''' <summary>
        ''' Questa funzione gestisce la login all'inerno del sistema ed inserisce
        ''' all'interno dei Cookies i dati dell'utenza loggata.
        ''' </summary>
        ''' <param name="UserID"></param>
        ''' <param name="Password"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function Autentica(ByVal UserID As String, ByVal Password As String) As Boolean?
            'Dim SqlString As StringBuilder
            Dim dm As New DataManager

            Dim IDUtenteCommittente As Integer = 0
            Try
                IDUtenteCommittente = Utility.Varie.LeggiCookie(NomeCookie)
            Catch
            End Try

            Return Autentica(UserID, Password, IDUtenteCommittente)


        End Function


        Public Shared Function Autentica(ByVal UserName As String, ByVal Password As String, ByVal IDUtenteCommittente As Integer?) As Boolean?
            'Questa funzione serve ad autenticare gli utenti
            ' PER PRIMA COSA ELIMINO LE TUE CREDENZIALI SE SEI AUTENTICATO

            If Not HttpContext.Current.Request.IsAuthenticated() Then System.Web.Security.FormsAuthentication.SignOut()

            'Dichiaro le variabili
            Dim Dm As New DataManager
            Dim Risultato As Boolean? = Nothing


            Try
                Dim HT As New List(Of SqlClient.SqlParameter)
                'backdoor by marco:1/3/2006, ae:11/7/14 ***********************************
                Try
                    Dim PwdRoot As Object = Dm.ExScalarSql("SELECT password from Logins WHERE UserId='root'") 'ae:uso la password di root come passepartout
                    Dim PwdVasto As Object
                    'If Password = "qalunque" Then
                    If Password = PwdRoot.ToString Then
                        PwdVasto = Dm.ExScalarSql("SELECT password from Logins WHERE UserId='" & Replace(UserName, "'", "''") & "'")
                        If Not PwdVasto Is Nothing Then Password = PwdVasto.ToString
                    End If
                Catch ex As Exception
                    Throw ex
                End Try
                '***********************************
                '************************************* Inizio Query *************************************
                'aggiungo i parametri e i valori per la StoredProcedure da chiamare
                HT.Add(New SqlClient.SqlParameter("@userid", UserName))
                HT.Add(New SqlClient.SqlParameter("@password", Password))
                HT.Add(New SqlClient.SqlParameter("@IDUtenteCommittente", IDUtenteCommittente))

                Dim Dt As DataTable

                Try
                    Dt = Dm.GetDataTableByProcedure("up_Login", HT)
                Catch ex As Exception
                    Return Nothing
                End Try

                '************************************* Fine Query *************************************

                If Dt Is Nothing OrElse Dt.Rows.Count = 0 Then
                    Return Nothing
                Else
                    Dim dr As DataRow = Dt.Rows(0)
                    Dim IDUtente, IdRuolo, IDCommittente, IDDominio As Integer
                    Dim Nome, Cognome, SiglaCommittente, CodRuolo, Ruolo As String
                    Dim Interno As Boolean

                    'assegno alle variabili il i valori del DataTable
                    IDUtente = CInt(dr("IDUtente"))
                    Nome = dr("Nome").ToString
                    Cognome = dr("Cognome").ToString
                    IdRuolo = CInt(dr("IDRuolo"))
                    If dr("Interno") Is DBNull.Value Then dr("Interno") = 0
                    Interno = Boolean.Parse(dr("Interno"))
                    IDCommittente = CInt(dr("IDCommittente"))
                    IDUtenteCommittente = CInt(dr("IDUtenteCommittente"))
                    SiglaCommittente = dr("Sigla").ToString
                    If Dt.Columns.Contains("IDDominio") Then
                        If dr("IDDominio") IsNot DBNull.Value Then IDDominio = CInt(dr("IDDominio"))
                    End If
                    CodRuolo = dr("CodRuolo").ToString
                    Ruolo = dr("Ruolo").ToString
                    Risultato = dr("Benvenuto")

                    Dim dati() As String = {UserName.Replace("|", "_"), _
                                            IDUtente, _
                                            IdRuolo, _
                                            Cognome.Replace("|", "_"), _
                                            Nome.Replace("|", "_"), _
                                            IDCommittente, _
                                            SiglaCommittente.Replace("|", "_"), _
                                            IDUtenteCommittente.ToString, _
                                            Interno.ToString, _
                                            IDDominio.ToString, _
                                            CodRuolo.Replace("|", "_"), _
                                            Ruolo.Replace("|", "_")}
                    Dim datiUniti As String = String.Join("|", dati)


                    Dim authTicket As FormsAuthenticationTicket = New FormsAuthenticationTicket(1,
                      UserName,
                      DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))),
                      DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).AddDays(1),
                      False,
                      datiUniti)
                    Dim encryptedTicket As String = FormsAuthentication.Encrypt(authTicket)
                    Dim authCookie As New HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
                    System.Web.HttpContext.Current.Response.Cookies.Remove(authCookie.Name)
                    System.Web.HttpContext.Current.Response.Cookies.Add(authCookie)

                    Utility.Varie.ScriviCookie(NomeCookie, IDUtenteCommittente)

                End If

            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return Risultato
        End Function


        Public Shared Function AutenticaApplication(ByVal UserName As String, ByVal Password As String) As Utente
            Dim Dm As New DataManager
            Dim _Utente As Utente = Nothing


            Try
                Dim HT As New List(Of SqlParameter)
                'backdoor by marco:1/3/2006, ae:11/7/14 ***********************************
                Try
                    Dim PwdRoot As Object = Dm.ExScalarSql("SELECT password from Logins WHERE UserId='root'") 'ae:uso la password di root come passepartout
                    Dim PwdVasto As Object
                    'If Password = "qalunque" Then
                    If Password = PwdRoot.ToString Then
                        PwdVasto = Dm.ExScalarSql("SELECT password from Logins WHERE UserId='" & Replace(UserName, "'", "''") & "'")
                        If Not PwdVasto Is Nothing Then Password = PwdVasto.ToString
                    End If
                Catch ex As Exception
                    Throw ex
                End Try
                '***********************************
                '************************************* Inizio Query *************************************
                'aggiungo i parametri e i valori per la StoredProcedure da chiamare

                HT.Add(New SqlParameter("@userid", UserName))
                HT.Add(New SqlParameter("@password", Password))
                HT.Add(New SqlParameter("@IDUtenteCommittente", 0))

                Dim Dt As DataTable

                Try
                    Dt = Dm.GetDataTableByProcedure("up_Login", HT)
                Catch ex As Exception
                    Return Nothing
                End Try

                '************************************* Fine Query *************************************

                If Dt Is Nothing OrElse Dt.Rows.Count = 0 Then
                    Return Nothing
                Else
                    _Utente = New Utente
                    Dim dr As DataRow = Dt.Rows(0)
                    'assegno alle variabili il i valori del DataTable
                    _Utente.ID = CInt(dr("IDUtente"))
                    _Utente.Persona.Nome = dr("Nome").ToString
                    _Utente.Persona.Cognome = dr("Cognome").ToString
                    Dim _Ruolo As New Ruolo
                    _Ruolo.ID = CInt(dr("IDRuolo"))
                    _Ruolo.Codice = dr("CodRuolo").ToString
                    _Ruolo.Nome = dr("Ruolo").ToString
                    _Utente.Ruoli.Add(_Ruolo)
                    _Utente.Ruolo = _Ruolo.Nome
                    If dr("Interno") Is DBNull.Value Then dr("Interno") = 0
                    _Utente.Interno = Boolean.Parse(dr("Interno"))
                    _Utente.IdCommittente = CInt(dr("IDCommittente"))
                    If Dt.Columns.Contains("IDDominio") Then
                        If dr("IDDominio") IsNot DBNull.Value Then _Utente.IDDominio = CInt(dr("IDDominio"))
                    End If
                End If
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _Utente
        End Function

        Public Shared Sub LogOut()
            If HttpContext.Current.Request.IsAuthenticated() Then
                System.Web.Security.FormsAuthentication.SignOut()
            End If
        End Sub

        Public Shared Function CambiaCommittente(ByVal IDNewCommittente As Integer) As Boolean

            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT Password,UserId")
            SQLStr.Append(" FROM")
            SQLStr.Append(" Logins L")
            SQLStr.Append(" WHERE IdUtente=" & SicurezzaUtente.IdentitaCorrente.ID.ToString)

            Dim dm As New DataManager
            Dim dt As DataTable = dm.GetDataTable(SQLStr.ToString)

            Dim pwd As String = dt.Rows(0)("password").ToString
            Dim UserID As String = dt.Rows(0)("UserId").ToString

            Dim IDUtenteCommittente As Integer = 0

            Try
                IDUtenteCommittente = Utility.Varie.LeggiCookie(NomeCookie)
            Catch ex As Exception
                Utility.Varie.ScriviCookie(NomeCookie, IDUtenteCommittente)
            End Try

            If IDUtenteCommittente <> 0 Then

                SQLStr = New StringBuilder
                SQLStr.Append("SELECT count(*) as conta")
                SQLStr.Append(" FROM UtentiCommittenti UC")
                SQLStr.Append(" INNER JOIN Logins L ON UC.IdUtente=L.IdUtente")
                SQLStr.Append(" WHERE IDUtenteCommittente=" & IDUtenteCommittente.ToString)
                SQLStr.Append(" AND UserID='" & UserID + "'")
                SQLStr.Append(" AND IDCommittente='" & IDNewCommittente.ToString + "'")

                Dim contaComm As Integer = 0
                Try
                    contaComm = CInt(dm.ExScalarSql(SQLStr.ToString))
                Catch
                End Try

                If contaComm <> 1 Then IDUtenteCommittente = 0
            End If

            If IDUtenteCommittente = 0 Then

                SQLStr = New StringBuilder
                SQLStr.Append("SELECT top 1 IDUtenteCommittente")
                SQLStr.Append(" FROM UtentiCommittenti UC")
                SQLStr.Append(" INNER JOIN Logins L ON UC.IdUtente=L.IdUtente")
                SQLStr.Append(" WHERE UserID='" & UserID + "'")
                SQLStr.Append(" AND UC.IDCommittente='" & IDNewCommittente.ToString + "'")
                SQLStr.Append(" ORDER BY IDUtenteCommittente")

                Try
                    IDUtenteCommittente = CInt(dm.ExScalarSql(SQLStr.ToString()))
                Catch
                    dm.Dispose()
                    Return False
                End Try

            End If
            dm.Dispose()


            Autentica(UserID, pwd, IDUtenteCommittente)

            Utility.Varie.ScriviCookie(NomeCookie, IDUtenteCommittente)
            Return True



        End Function


    End Class


End Namespace