Imports SAServices.ServiceManager.Errors
Imports SAApplication.Utility
Namespace Utility
    Public Class ManageAuthorizationToken
        Private _SecurityToken As String
        Private Function CryptToken(ByVal s As String) As String
            Dim crytoken As String = Crypt.Encrypt(s)
            Return crytoken
        End Function
        Private Function DecryptToken(ByVal s As String) As String
            Dim decrytoken As String = Crypt.Decrypt(s)
            Return decrytoken
        End Function
        Private Sub TokenScaduto()
            If DateDiff(DateInterval.Day, Me.TimeStampToken, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 1 Then
                Throw New AuthorizationException("Token scaduto")
            End If
        End Sub
        Public Sub New(ByVal _AuthorToken As Entity.Model.Security.AuthorizationToken, ByVal _Crypted As Boolean)
            If _AuthorToken Is Nothing Then
                Throw New AuthorizationException("Non è accettato il valore Nothing per AuthorizationToken")
            End If
            Me.SecurityToken(_Crypted) = If(_AuthorToken Is Nothing, Nothing, _AuthorToken.SecurityToken)
            TokenScaduto()
        End Sub
        Public Sub New(ByVal SecurityToken As String, ByVal _Crypted As Boolean)
           
            Me.SecurityToken(_Crypted) = If(SecurityToken Is Nothing, Nothing, SecurityToken)
            TokenScaduto()
        End Sub
        Public Property SecurityToken(ByVal _Crypted As Boolean) As String
            Get
                Return If(_Crypted, CryptToken(_SecurityToken), _SecurityToken)
            End Get
            Set(ByVal value As String)
                _SecurityToken = If(_Crypted, DecryptToken(value), value)
            End Set
        End Property
        Public Property IDDominio() As Integer?
            Get
                If TokenConforme() Then
                    Dim app As String = SecurityToken(False).Split("|"c)(0)
                    Dim _Integer As Integer
                    Try
                        _Integer = Integer.Parse(app)
                    Catch ex As Exception
                        Throw New AuthorizationException("Il parametro IDDominio del SecurityToken è non conforme")
                    End Try

                    Return If(app <> "", _Integer, Nothing)
                Else
                    Throw New AuthorizationException("Token non conforme")
                End If

            End Get
            Set(ByVal value As Integer?)
                Dim sic As String = Me.SecurityToken(False)
                Dim arrsic() As String = sic.Split("|"c)
                arrsic(0) = value.ToString
                Me.SecurityToken(False) = Join(arrsic, "|"c)
            End Set
        End Property

        Public Property IDCommittente() As Integer?
            Get
                If TokenConforme() Then
                    Dim app As String = SecurityToken(False).Split("|"c)(1)
                    Dim _Integer As Integer
                    Try
                        _Integer = Integer.Parse(app)
                    Catch ex As Exception
                        Throw New AuthorizationException("Il parametro IDCommittente del SecurityToken è non conforme")
                    End Try
                    Return If(app <> "", _Integer, Nothing)
                Else
                    Throw New Exception("Token non conforme")
                End If
            End Get
            Set(ByVal value As Integer?)
                Dim sic As String = Me.SecurityToken(False)
                Dim arrsic() As String = sic.Split("|"c)
                arrsic(1) = value.ToString
                Me.SecurityToken(False) = Join(arrsic, "|"c)
            End Set
        End Property

        Public Property IDUtente() As Integer?
            Get
                If TokenConforme() Then
                    Dim app As String = SecurityToken(False).Split("|"c)(2)
                    Dim _Integer As Integer
                    Try
                        _Integer = Integer.Parse(app)
                    Catch ex As Exception
                        Throw New AuthorizationException("Il parametro IDUtente del SecurityToken è non conforme")
                    End Try
                    Return If(app <> "", _Integer, Nothing)
                Else
                    Throw New Exception("Token non conforme")
                End If
            End Get
            Set(ByVal value As Integer?)
                Dim sic As String = Me.SecurityToken(False)
                Dim arrsic() As String = sic.Split("|"c)
                arrsic(2) = value.ToString
                Me.SecurityToken(False) = Join(arrsic, "|"c)
            End Set
        End Property

        Public Property IndirizzoIP() As String
            Get
                If TokenConforme() Then
                    Dim app As String = SecurityToken(False).Split("|"c)(3)
                    Return If(app <> "", app, Nothing)
                Else
                    Throw New Exception("Token non conforme")
                End If
            End Get
            Set(ByVal value As String)
                Dim sic As String = Me.SecurityToken(False)
                Dim arrsic() As String = sic.Split("|"c)
                arrsic(3) = value.ToString
                Me.SecurityToken(False) = Join(arrsic, "|"c)
            End Set
        End Property

        Public Property TimeStampToken As DateTime
            Get
                If TokenConforme() Then
                    Dim app As String = SecurityToken(False).Split("|"c)(4)

                    Dim _DateTime As DateTime
                    Try
                        _DateTime = DateTime.Parse(app)
                    Catch ex As Exception
                        Throw New AuthorizationException("Il parametro TimeStamp del SecurityToken è non conforme")
                    End Try
                    Return If(IsDate(app), _DateTime, Nothing)
                Else
                    Throw New Exception("Token non conforme")
                End If
            End Get
            Set(ByVal value As DateTime)
                Dim sic As String = Me.SecurityToken(False)
                Dim arrsic() As String = sic.Split("|"c)
                arrsic(4) = value.ToString
                Me.SecurityToken(False) = Join(arrsic, "|"c)
            End Set
        End Property
        Public Function TokenConforme() As Boolean
            Return (SecurityToken(False) IsNot Nothing AndAlso SecurityToken(False).Split("|"c).Length = 5)
        End Function
        Public Function RenewToken() As String
            Me.TimeStampToken = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Return Me.SecurityToken(True)
        End Function
        Public Function RenewToken(ByVal IDCommittente As Integer) As String
            Me.IDCommittente = IDCommittente
            RenewToken()
            Return Me.SecurityToken(True)
        End Function
    End Class
End Namespace
