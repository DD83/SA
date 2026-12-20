Imports System.Text

Namespace Eccezioni
    Public Class ManagerErrori


        Private _Errori As Stack
        Private img As String = System.Web.VirtualPathUtility.ToAbsolute("~/Images/Simboli/attenzione1_16x16.png")
        Private BeginRenderStr As String = "<table><tr><td colspan='2'><hr /></td>"
        Private EndRenderStr As String = "</table>"
        Private BeginStr As String = "<tr><td style='vertical-align:top'><img src='" & img & "'/></td><td>"
        Private EndStr As String = "</td></tr>"

        Public Property Errori() As Stack
            Get
                If _Errori Is Nothing Then _Errori = New Stack
                Return _Errori
            End Get
            Set(ByVal Value As Stack)
                _Errori = Value
            End Set
        End Property
        Public ReadOnly Property InErrore() As Boolean
            Get
                Return _Errori IsNot Nothing AndAlso _Errori.Count > 0
            End Get
        End Property

        Public Function RenderErrori(ByVal Tipo As Eccezioni.Errore.Severity) As String
            Dim l As New List(Of Eccezioni.Errore.Severity)
            l.Add(Tipo)
            Return RenderErrori(l)
        End Function
        Public Function RenderErrori(ByVal Tipi As List(Of Eccezioni.Errore.Severity)) As String
            Dim _RenderString As String = String.Empty

            _RenderString = BeginRenderStr

            For Each e As Errore In _Errori
                If Tipi.Contains(e.Gravita) Then
                    'If e.Gravita = Eccezioni.Errore.Severity.Info Then
                    _RenderString &= Environment.NewLine & BeginStr & e.Testo.WrapStringa() & EndStr
                End If
            Next

            _RenderString &= EndRenderStr
            Return _RenderString
        End Function
        Public Function RenderSegnalazioneEsterna() As String
            Dim s As String = Resources.Reports.ltl_erroreDiSistema & "<br /> " & Resources.Reports.ltl_erroreDiSistema_2

            Dim _RenderString As String = String.Empty
            _RenderString = BeginRenderStr
            _RenderString &= Environment.NewLine & BeginStr & s & EndStr
            _RenderString &= EndRenderStr
            Return _RenderString
        End Function

        Public Function SegnalaErrore() As String
            Dim Risultato As String = String.Empty

            If System.Web.HttpContext.Current.Request.Url.Host = "localhost" Then
                'Segnalazione interna
                Dim l As New List(Of Eccezioni.Errore.Severity)
                l.Add(Errore.Severity.Grave)
                l.Add(Errore.Severity.Sistema)
                Risultato = RenderErrori(l)
            Else
                'Segnalazione esterna (da client)
                ScriviErroriGraviSuDb()
                MandaEmail()
                Risultato = RenderSegnalazioneEsterna()
            End If

            Return Risultato

        End Function
        Private Sub MandaEmail()
            Dim destinatari As New List(Of System.Net.Mail.MailAddress)

            destinatari.Add(New System.Net.Mail.MailAddress("luca.didonato@gmail.com"))

            'destinatari.Add(New System.Net.Mail.MailAddress("pyotty@gmail.com"))
            'destinatari.Add(New System.Net.Mail.MailAddress("luca.sacchini@gmail.com"))
            'destinatari.Add(New System.Net.Mail.MailAddress("giorginha@gmail.com"))
            'destinatari.Add(New System.Net.Mail.MailAddress("esposito@sicurezzaeambientespa.com"))

            Dim dm As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT * FROM ERRORI with(nolock) WHERE (Severity='Grave' OR Severity='Sistema' ) AND Inviato=0")
            Try
                Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim Oggetto As String = ""
                    Dim Testo As String = ""
                    Oggetto = "E' stato riscontrato un nuovo errore con id " & DR("IDErrore").ToString
                    Testo = "Testo Errore :" & vbCrLf & DR("TestoErrore").ToString
                    If DR("IDObject") IsNot DBNull.Value Then Testo += vbCrLf & vbCrLf & "ID Oggetto :" & vbCrLf & DR("IDObject").ToString
                    Testo += vbCrLf & vbCrLf & "Stack delle Chiamate :" & vbCrLf & DR("StackChiamata").ToString
                    Testo += vbCrLf & vbCrLf & "L'Errore è stato riscontrato dall'utente " & DR("Utente").ToString & " (id " & DR("IdUtente").ToString & ")"
                    Testo += vbCrLf & "In data " & DR("Data").ToString

                    'Utility.Varie.SendMail(destinatari, Oggetto, Testo)

                    'DR("Inviato") = True
                    dm.UpdateDataRow(DR, _StrSql.ToString)
                Next
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try

        End Sub

        'Private Function SegnalazioneInterna() As String
        '    Dim dm As New DataManager
        '    Dim _StrSql As New StringBuilder
        '    Dim Testo As String = String.Empty
        '    Testo = "Segnalazione interna<br />"

        '    Testo += "<ul class='Errori'>"

        '    _StrSql.Append("SELECT * FROM ERRORI WHERE (Severity='Grave' OR Severity='Sistema') AND Inviato=0")
        '    Try
        '        Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
        '        For Each DR As DataRow In DT.Rows

        '            Testo += "<li>" & System.Web.HttpUtility.HtmlEncode(DR("TestoErrore")) & "</li>"
        '            DR("Inviato") = True
        '            dm.UpdateDataRow(DR, _StrSql.ToString)
        '        Next
        '    Catch ex As Exception
        '    Finally
        '        dm.Dispose()
        '    End Try

        '    Testo += "</ul>"

        '    Return Testo
        'End Function

        Private Sub ScriviErroriGraviSuDb()
            Dim dm As New DataManager
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT * FROM ERRORI WHERE 1=2")

            Try
                dm.BeginTrans()
                Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
                For Each Errore As Errore In Me.Errori
                    If Errore.Gravita <> Eccezioni.Errore.Severity.Info Then
                        Dim DR As DataRow = DT.NewRow
                        DR("CodiceErrore") = Errore.Codice
                        DR("TestoErrore") = Errore.Testo
                        DR("IDUtente") = Errore.IDUtente
                        DR("Utente") = Errore.Utente
                        DR("Data") = Errore.Data
                        DR("StackChiamata") = Errore.StackChiamate
                        DR("Severity") = Errore.Gravita
                        DR("Inviato") = False
                        If Errore.IDObject.HasValue Then DR("IDObject") = Errore.IDObject
                        DT.Rows.Add(DR)
                    End If
                Next
                dm.UpdateDataTable(DT, _StrSql.ToString)
                dm.CommitTrans()
            Catch ex As Exception
                dm.RollbackTrans()
            Finally
                dm.Dispose()
            End Try
        End Sub

     
    End Class
End Namespace