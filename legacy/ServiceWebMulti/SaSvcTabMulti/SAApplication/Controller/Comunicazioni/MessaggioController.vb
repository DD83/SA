Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Comunicazioni
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Comunicazioni.Messaggio
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto
Namespace Controller.Comunicazioni
    Public Class MessaggioController


        Public Shared Function getOggetto(ByVal _IDMessaggio As Integer) As Messaggio
            Dim Dm As New DataManager
            Dim _Messaggio As Messaggio = Nothing
            Try

                _Messaggio = getOggetto(Dm, _IDMessaggio)

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                Dm.Dispose()
            End Try
            Return _Messaggio
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDMessaggio As Integer) As Messaggio

            Dim _StrSql As StringBuilder
            Dim _Messaggio As Messaggio
            Try
                _StrSql = New StringBuilder
                _StrSql.Append("Select * from Messaggi  with(nolock) ")
                _StrSql.Append(" Where IDMessaggio = " & _IDMessaggio)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Messaggio = New Messaggio
                    _Messaggio.GetOggetto(DT.Rows(0))
                    _Messaggio.Spedizioni = SpedizioneController.GetListaSpedizioniMessaggio(DM, _Messaggio.ID)

                Else
                    Throw New GretaEasyEccezione("Protocollo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Messaggio
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Messaggio As SAApplication.Oggetti.Comunicazioni.Messaggio) As SAApplication.Oggetti.Comunicazioni.Messaggio

            If _Messaggio.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim _StrSql As StringBuilder
                    _StrSql = New StringBuilder("SELECT * FROM Messaggi with(nolock)  Where IDMessaggio=" & _Messaggio.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Messaggio.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        For Each _Spedizione As Oggetti.Comunicazioni.Spedizione In _Messaggio.Spedizioni
                            _Spedizione.IDUtente = _Messaggio.IDUtente
                            _Spedizione.IDMessaggio = _Messaggio.ID
                            SpedizioneController.Aggiorna(DM, _Spedizione)
                        Next
                        _StrSql = New StringBuilder("SELECT * FROM Spedizioni  with(nolock) Where IDMessaggio=" & _Messaggio.ID)
                        DT = DM.GetDataTable(_StrSql.ToString)
                        For Each DR2 As DataRow In DT.Rows
                            Dim Valore As Integer? = Integer.Parse(DR2("IDSpedizione"))
                            Dim index As Integer = _Messaggio.Spedizioni.FindIndex(Function(_Sped) _Sped.ID = Valore)
                            If index = -1 Then
                                DR2.Delete()
                            End If
                        Next
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Messaggio = Inserisci(DM, _Messaggio)
            End If
            Return _Messaggio
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Messaggio As SAApplication.Oggetti.Comunicazioni.Messaggio) As SAApplication.Oggetti.Comunicazioni.Messaggio
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Messaggio.IdUtenteCreazione.HasValue Then _Messaggio.IdUtenteCreazione = _Messaggio.IDUtente
                If Not _Messaggio.DataCreazione.HasValue Then _Messaggio.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM Messaggi Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Messaggio.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Messaggio.ID = CInt(DM.ExScalarSql("select @@identity"))
                For Each _Spedizione As Oggetti.Comunicazioni.Spedizione In _Messaggio.Spedizioni
                    _Spedizione.IDUtente = _Messaggio.IDUtente
                    _Spedizione.IDMessaggio = _Messaggio.ID
                    SpedizioneController.Aggiorna(DM, _Spedizione)
                Next
            End If
            Return _Messaggio
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Messaggio As SAApplication.Oggetti.Comunicazioni.Messaggio) As Boolean
            Return False
        End Function
        Public Shared Function GetListaMessaggi(ByVal _IDOggettoGenerante As Integer, ByVal _TipoOggettoGenerante As Messaggio.TipiOggettiInvianti) As List(Of Messaggio)
            Dim Dm As New DataManager
            Dim _Messaggi As List(Of Messaggio) = Nothing
            Try

                _Messaggi = GetListaMessaggi(Dm, _IDOggettoGenerante, _TipoOggettoGenerante)

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                Dm.Dispose()
            End Try
            Return _Messaggi
        End Function
        Public Shared Function GetListaMessaggi(ByVal DM As DataManager, ByVal _IDOggettoGenerante As Integer, ByVal _TipoOggettoGenerante As Messaggio.TipiOggettiInvianti) As List(Of Messaggio)

            Dim _StrSql As StringBuilder
            Dim _Messaggi As New List(Of Messaggio)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append("Select * from Messaggi with(nolock)  ")
                _StrSql.Append(" Where IDOggettoInviante = " & _IDOggettoGenerante)
                _StrSql.Append(" AND IDTipoOggettoInviante = " & _TipoOggettoGenerante)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Messaggio As New Messaggio
                    _Messaggio.GetOggetto(DR)
                    _Messaggio.Spedizioni = SpedizioneController.GetListaSpedizioniMessaggio(DM, _Messaggio.ID)
                    _Messaggi.Add(_Messaggio)
                Next
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Messaggi
        End Function


        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal Destinatario As System.Net.Mail.MailAddress, _
                                                          ByVal Oggetto As String, _
                                                          ByVal Testo As String, _
                                                          ByVal Allegati As List(Of Risorsa), _
                                                          ByVal IDOggettoInviante As Integer?, _
                                                          ByVal TipoOggettoInviante As TipiOggettiInvianti)

            Dim Destinatari As New List(Of Net.Mail.MailAddress)
            Destinatari.Add(Destinatario)

            Try
                InviaMessaggioEmailConSpedizioni(Destinatari, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub
        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal Destinatari As List(Of System.Net.Mail.MailAddress), _
                                                           ByVal Oggetto As String, _
                                                           ByVal Testo As String, _
                                                           ByVal Allegati As List(Of Risorsa), _
                                                           ByVal IDOggettoInviante As Integer?, _
                                                           ByVal TipoOggettoInviante As TipiOggettiInvianti)
            Dim Persone As New List(Of Persona)

            Dim p As Persona
            Dim c As Contatto

            Dim tipi As List(Of TipoGenerico) = TipoGenericoController.GetTipiContatti()
            Dim TipoEmail As TipoGenerico = tipi.Find(Function(f) f.DescrizioneTipo.ToLower = "Email".ToLower)

            For Each Destinatario As System.Net.Mail.MailAddress In Destinatari
                p = New Persona
                p.Cognome = Destinatario.DisplayName
                c = New Contatto
                c.Predefinito = True
                c.TipoContatto = TipoEmail
                c.Valore = Destinatario.Address
                p.Contatti.Add(c)

                Persone.Add(p)
            Next

            Try
                InviaMessaggioEmailConSpedizioni(Persone, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub

        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal Dm As DataManager, _
                                                          ByVal Destinatario As System.Net.Mail.MailAddress, _
                                                          ByVal Oggetto As String, _
                                                          ByVal Testo As String, _
                                                          ByVal Allegati As List(Of Risorsa), _
                                                          ByVal IDOggettoInviante As Integer?, _
                                                          ByVal TipoOggettoInviante As TipiOggettiInvianti)

            Dim Destinatari As New List(Of Net.Mail.MailAddress)
            Destinatari.Add(Destinatario)

            Try
                InviaMessaggioEmailConSpedizioni(Dm, Destinatari, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub
        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal Dm As DataManager, _
                                                           ByVal Destinatari As List(Of System.Net.Mail.MailAddress), _
                                                           ByVal Oggetto As String, _
                                                           ByVal Testo As String, _
                                                           ByVal Allegati As List(Of Risorsa), _
                                                           ByVal IDOggettoInviante As Integer?, _
                                                           ByVal TipoOggettoInviante As TipiOggettiInvianti)
            Dim Persone As New List(Of Persona)

            Dim p As Persona
            Dim c As Contatto

            Dim tipi As List(Of TipoGenerico) = TipoGenericoController.GetTipiContatti()
            Dim TipoEmail As TipoGenerico = tipi.Find(Function(f) f.DescrizioneTipo.ToLower = "Email".ToLower)

            For Each Destinatario As System.Net.Mail.MailAddress In Destinatari
                p = New Persona
                p.Cognome = Destinatario.DisplayName
                c = New Contatto
                c.Predefinito = True
                c.TipoContatto = TipoEmail
                c.Valore = Destinatario.Address
                p.Contatti.Add(c)

                Persone.Add(p)
            Next

            Try
                InviaMessaggioEmailConSpedizioni(Dm, Persone, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub

        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal Destinatario As Persona, _
                                                           ByVal Oggetto As String, _
                                                           ByVal Testo As String, _
                                                           ByVal Allegati As List(Of Risorsa), _
                                                           ByVal IDOggettoInviante As Integer?, _
                                                           ByVal TipoOggettoInviante As TipiOggettiInvianti)

            Dim Persone As New List(Of Persona)
            Persone.Add(Destinatario)

            Try
                InviaMessaggioEmailConSpedizioni(Persone, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub
        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal Destinatari As List(Of Persona), _
                                              ByVal Oggetto As String, _
                                              ByVal Testo As String, _
                                              ByVal Allegati As List(Of Risorsa), _
                                              ByVal IDOggettoInviante As Integer?, _
                                              ByVal TipoOggettoInviante As TipiOggettiInvianti)



            Dim dm As New DataManager
            Try
                InviaMessaggioEmailConSpedizioni(dm, Destinatari, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try


        End Sub

        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal DM As DataManager, _
                                                          ByVal Destinatario As Persona, _
                                                          ByVal Oggetto As String, _
                                                          ByVal Testo As String, _
                                                          ByVal Allegati As List(Of Risorsa), _
                                                          ByVal IDOggettoInviante As Integer?, _
                                                          ByVal TipoOggettoInviante As TipiOggettiInvianti)
            Dim Persone As New List(Of Persona)
            Persone.Add(Destinatario)
            Try
                InviaMessaggioEmailConSpedizioni(DM, Persone, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub
        Public Shared Sub InviaMessaggioEmailConSpedizioni(ByVal DM As DataManager, _
                                                           ByVal Destinatari As List(Of Persona), _
                                                           ByVal Oggetto As String, _
                                                           ByVal Testo As String, _
                                                           ByVal Allegati As List(Of Risorsa), _
                                                           ByVal IDOggettoInviante As Integer?, _
                                                           ByVal TipoOggettoInviante As TipiOggettiInvianti)
            Dim dmSenzaTransazione As Boolean = DM.GetTransazione Is Nothing

            If Allegati IsNot Nothing Then Allegati.ForEach(Sub(r As Risorsa) If Not r.ID.HasValue Then RisorsaController.Inserisci(r))

            Dim messaggio As New Messaggio
            messaggio.IDOggettoInviante = IDOggettoInviante
            messaggio.TipoOggettoInviante = TipoOggettoInviante

            Dim Spedizione As Spedizione

            If dmSenzaTransazione Then DM.BeginTrans()
            Try
                For Each p As Persona In Destinatari
                    Spedizione = New Spedizione(DM, Spedizione.TipiInvio.Email, Oggetto, Testo, p, Allegati)
                    messaggio.Spedizioni.Add(Spedizione)
                Next
                messaggio = MessaggioController.Aggiorna(DM, messaggio)
                If dmSenzaTransazione Then DM.CommitTrans()
            Catch ex As Exception
                If dmSenzaTransazione Then DM.RollbackTrans()
                Throw ex
            End Try

        End Sub

        Public Shared Sub InviaMessaggioPecConSpedizioni(ByVal DM As DataManager, _
                                                        ByVal Destinatario As System.Net.Mail.MailAddress, _
                                                          ByVal Oggetto As String, _
                                                          ByVal Testo As String, _
                                                          ByRef Allegati As List(Of Risorsa), _
                                                          ByVal IDOggettoInviante As Integer?, _
                                                          ByVal TipoOggettoInviante As TipiOggettiInvianti)

            Dim Destinatari As New List(Of Net.Mail.MailAddress)
            Destinatari.Add(Destinatario)

            Try
                InviaMessaggioPecConSpedizioni(DM, Destinatari, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub
        Public Shared Sub InviaMessaggioPECConSpedizioni(ByVal DM As DataManager, _
                                                         ByVal Destinatari As List(Of System.Net.Mail.MailAddress), _
                                                           ByVal Oggetto As String, _
                                                           ByVal Testo As String, _
                                                           ByRef Allegati As List(Of Risorsa), _
                                                           ByVal IDOggettoInviante As Integer?, _
                                                           ByVal TipoOggettoInviante As TipiOggettiInvianti)
            Dim Persone As New List(Of Persona)

            Dim p As Persona
            Dim c As Contatto

            Dim tipi As List(Of TipoGenerico) = TipoGenericoController.GetTipiContatti()
            Dim TipoPEC As TipoGenerico = tipi.Find(Function(f) f.DescrizioneTipo.ToLower = "PEC".ToLower)

            For Each Destinatario As System.Net.Mail.MailAddress In Destinatari
                p = New Persona
                p.Cognome = Destinatario.DisplayName
                c = New Contatto
                c.Predefinito = True
                c.TipoContatto = TipoPEC
                c.Valore = Destinatario.Address
                p.Contatti.Add(c)

                Persone.Add(p)
            Next

            Try
                InviaMessaggioPecConSpedizioni(DM, Persone, Oggetto, Testo, Allegati, IDOggettoInviante, TipoOggettoInviante)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub





        Public Shared Sub InviaMessaggioPecConSpedizioni(ByVal DM As DataManager, _
                                                   ByVal Destinatari As List(Of Persona), _
                                                   ByVal Oggetto As String, _
                                                   ByVal Testo As String, _
                                                   ByRef Allegati As List(Of Risorsa), _
                                                   ByVal IDOggettoInviante As Integer?, _
                                                   ByVal TipoOggettoInviante As TipiOggettiInvianti)

            If Allegati IsNot Nothing Then Allegati.ForEach(Sub(r As Risorsa) If Not r.ID.HasValue Then RisorsaController.Inserisci(r))

            Dim messaggio As New Messaggio
            messaggio.IDOggettoInviante = IDOggettoInviante
            messaggio.TipoOggettoInviante = TipoOggettoInviante

            Dim Spedizione As Spedizione


            For Each p As Persona In Destinatari
                Spedizione = New Spedizione(DM, Spedizione.TipiInvio.PEC, Oggetto, Testo, p, Allegati)
                messaggio.Spedizioni.Add(Spedizione)
            Next
            messaggio = MessaggioController.Aggiorna(DM, messaggio)

        End Sub

        Public Shared Sub InviaMessaggioSMSConSpedizioni(ByVal DM As DataManager, _
                                                         ByVal Denominazione As String, _
                                                         ByVal GsmNumero As String, _
                                                         ByVal Testo As String)

            Dim messaggio As New Messaggio
            'messaggio.IDOggettoInviante = IDOggettoInviante
            'messaggio.TipoOggettoInviante = TipoOggettoInviante

            Dim c As New Oggetti.Supporto.Anagrafica.Contatto
            c.TipoContatto.Codice = "Sms"
            c.Valore = GsmNumero

            Dim p As New Persona With {.Cognome = Denominazione}
            p.Contatti.Add(c)

            Dim Spedizione As New Spedizione(DM, Spedizione.TipiInvio.Sms, String.Empty, Testo, p, Nothing)
            messaggio.Spedizioni.Add(Spedizione)
            messaggio = MessaggioController.Aggiorna(DM, messaggio)


        End Sub
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Public Shared Function GetCityPostRaggruppata(ByVal IdCommittente As Integer?, _
                          ByVal Spedito As Boolean?, _
                          ByVal DataInvioACityPostDal As Date?, _
                          ByVal DataInvioACityPostAl As Date?, _
                          ByVal DataElaborazioneCityPostDal As Date?, _
                          ByVal DataElaborazioneCityPostAl As Date?, _
                          ByVal DataPostalizzazioneCityPostDal As Date?, _
                          ByVal DataPostalizzazioneCityPostAl As Date?, _
                          ByVal VettoreCityPost As String, _
                          ByVal ArticoloCityPost As String, _
                          ByVal NumeroProtocollo As String, _
                          ByVal AnnoProtocollo As String, _
                          ByVal Oggetto As String) As DataTable
            Dim dt As New DataTable
            Try
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select	count(*) as Conteggio, ")
                _StrSql.Append(" sigla, ")
                _StrSql.Append(" DataInvioACitypost, ")
                _StrSql.Append(" DataElaborazioneCityPost, ")
                _StrSql.Append(" DataPostalizzazioneCityPost, ")
                _StrSql.Append(" VettoreCityPost ")
                '_StrSql.Append(" ,p.Oggetto")
                _StrSql.Append(" from ")
                _StrSql.Append(" VistaCityPost ")
                _StrSql.Append(" where ")
                _StrSql.Append(" 1=1")
                If IdCommittente.HasValue Then _StrSql.Append(" and idcommittente = " & IdCommittente)
                _StrSql.Append(" and Spedito = '" & Spedito & "'")
                If DataInvioACityPostDal.HasValue Then _StrSql.Append(" and datediff(day,'" & DataInvioACityPostDal & "' ,DataInvioACityPost) >= 0")
                If DataInvioACityPostAl.HasValue Then _StrSql.Append(" and datediff(day ,DataInvioACityPost, '" & DataInvioACityPostAl & "') >= 0")
                If DataElaborazioneCityPostDal.HasValue Then _StrSql.Append(" and datediff(day,'" & DataElaborazioneCityPostDal & "' ,DataElaborazioneCityPost) >= 0")
                If DataElaborazioneCityPostAl.HasValue Then _StrSql.Append(" and datediff(day ,DataElaborazioneCityPost , '" & DataElaborazioneCityPostAl & "') >= 0")
                If DataPostalizzazioneCityPostDal.HasValue Then _StrSql.Append(" and datediff(day,'" & DataPostalizzazioneCityPostDal & "' ,DataPostalizzazioneCityPost) >= 0")
                If DataPostalizzazioneCityPostAl.HasValue Then _StrSql.Append(" and datediff(day ,DataPostalizzazioneCityPost  , '" & DataPostalizzazioneCityPostAl & "') >= 0")
                If Not String.IsNullOrEmpty(VettoreCityPost) Then _StrSql.Append(" and VettoreCityPost = '" & VettoreCityPost & "'")
                If Not String.IsNullOrEmpty(ArticoloCityPost) Then _StrSql.Append(" and ArticoloCityPost = '" & ArticoloCityPost & "'")
                If Not String.IsNullOrEmpty(NumeroProtocollo) Then _StrSql.Append(" and Numero = '" & NumeroProtocollo & "'")
                If Not String.IsNullOrEmpty(AnnoProtocollo) Then _StrSql.Append(" and Anno = '" & AnnoProtocollo & "'")
                If Not String.IsNullOrEmpty(Oggetto) Then _StrSql.Append(" and Oggetto like '%" & Oggetto & "%'")
                _StrSql.Append(" group by ")
                _StrSql.Append(" sigla, ")
                _StrSql.Append(" DataInvioACitypost, ")
                _StrSql.Append(" DataElaborazioneCityPost, ")
                _StrSql.Append(" DataPostalizzazioneCityPost, ")
                _StrSql.Append(" VettoreCityPost ")
                '_StrSql.Append(" p.Oggetto ")
                _StrSql.Append(" order by ")
                _StrSql.Append(" DataInvioACitypost desc, sigla desc")
                '_StrSql.Append(" ,p.Oggetto desc ")
                Dim dm As New DataManager
                dt = dm.GetDataTable(_StrSql.ToString)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return dt
        End Function
        Public Shared Function GetListaCityPostNonRaggruppata(ByVal IdCommittente As Integer?, _
                          ByVal Spedito As Boolean?, _
                          ByVal DataInvioACityPostDal As Date?, _
                          ByVal DataInvioACityPostAl As Date?, _
                          ByVal DataElaborazioneCityPostDal As Date?, _
                          ByVal DataElaborazioneCityPostAl As Date?, _
                          ByVal DataPostalizzazioneCityPostDal As Date?, _
                          ByVal DataPostalizzazioneCityPostAl As Date?, _
                          ByVal VettoreCityPost As String, _
                          ByVal ArticoloCityPost As String, _
                          ByVal NumeroProtocollo As String, _
                          ByVal AnnoProtocollo As String, _
                          ByVal Oggetto As String) As List(Of Messaggio)

            Dim _StrSql As StringBuilder
            Dim _SituazioneCityPost As List(Of Messaggio) = Nothing
            Try
                _SituazioneCityPost = New List(Of Messaggio)
                _StrSql = New StringBuilder
                _StrSql.Append(" select * FROM VistaCityPost")
                _StrSql.Append(" where 1=1 ")
                If IdCommittente.HasValue Then _StrSql.Append(" and idcommittente = " & IdCommittente)
                _StrSql.Append(" and spedito = '" & Spedito & "'")
                If DataInvioACityPostDal.HasValue Then _StrSql.Append(" and datediff(day,'" & DataInvioACityPostDal & "' ,DataInvioACityPost) >= 0")
                If DataInvioACityPostAl.HasValue Then _StrSql.Append(" and datediff(day ,DataInvioACityPost, '" & DataInvioACityPostAl & "') >= 0")
                If DataElaborazioneCityPostDal.HasValue Then _StrSql.Append(" and datediff(day,'" & DataElaborazioneCityPostDal & "' ,DataElaborazioneCityPost) >= 0")
                If DataElaborazioneCityPostAl.HasValue Then _StrSql.Append(" and datediff(day ,DataElaborazioneCityPost , '" & DataElaborazioneCityPostAl & "') >= 0")
                If DataPostalizzazioneCityPostDal.HasValue Then _StrSql.Append(" and datediff(day,'" & DataPostalizzazioneCityPostDal & "' ,DataPostalizzazioneCityPost) >= 0")
                If DataPostalizzazioneCityPostAl.HasValue Then _StrSql.Append(" and datediff(day ,DataPostalizzazioneCityPost  , '" & DataPostalizzazioneCityPostAl & "') >= 0")
                If Not String.IsNullOrEmpty(VettoreCityPost) Then _StrSql.Append(" and VettoreCityPost = '" & VettoreCityPost & "'")
                If Not String.IsNullOrEmpty(ArticoloCityPost) Then _StrSql.Append(" and ArticoloCityPost = '" & ArticoloCityPost & "'")
                If Not String.IsNullOrEmpty(NumeroProtocollo) Then _StrSql.Append(" and Numero = '" & NumeroProtocollo & "'")
                If Not String.IsNullOrEmpty(AnnoProtocollo) Then _StrSql.Append(" and Anno = '" & AnnoProtocollo & "'")
                If Not String.IsNullOrEmpty(Oggetto) Then _StrSql.Append(" and Oggetto like '%" & Oggetto & "%'")
                _StrSql.Append(" order by idmessaggio desc")
                Dim dm As New DataManager
                Dim dt As DataTable = dm.GetDataTable(_StrSql.ToString)

                If dt.Rows.Count > 0 Then
                    Dim id_appo As String = ""
                    For Each dr As DataRow In dt.Rows
                        Dim _Messaggio As Messaggio = Nothing
                        If Not dr.Item("idmessaggio").ToString = id_appo Then
                            _Messaggio = New Messaggio
                            _Messaggio.GetOggetto(dr)
                            _Messaggio.Committente.GetOggetto(dr)
                        End If
                        Dim _spedizioneApp As New Spedizione
                        _spedizioneApp.GetOggetto(dr)
                        _Messaggio.Spedizioni.Add(_spedizioneApp)
                        _SituazioneCityPost.Add(_Messaggio)
                        id_appo = dr.Item("idmessaggio")
                    Next
                End If

            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _SituazioneCityPost
        End Function

        Public Enum TipologiaInvioPlugin
            MessaggiCorpi = 1
            MessaggiCLO = 2
            MessaggiEnti = 3
        End Enum
    End Class
End Namespace