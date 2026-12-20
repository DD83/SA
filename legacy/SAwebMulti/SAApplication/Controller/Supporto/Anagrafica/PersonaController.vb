Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Supporto.Anagrafica
    Public Class PersonaController
#Region "Costruttori"

        Public Shared Function getOggetto(ByVal _IDPersona As Integer?) As Persona

            Dim DM As New DataManager
            Dim _Persona As Persona = Nothing
            Try
                _Persona = getOggetto(DM, _IDPersona)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Persona
        End Function
        Private Shared Sub SetChiavi(ByVal _Persona As Persona)
            _Persona.Risorsa.Chiave1 = _Persona.ID
            _Persona.Risorsa.Chiave2 = "Persona"
            _Persona.Risorsa.Chiave3 = "Logo"
            _Persona.Risorsa.Chiave4 = ""
        End Sub
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDPersona As Integer?) As Persona
            Dim _StrSql As StringBuilder
            Dim _Persona As Persona = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _Persona = New Persona
                _Persona.ID = _IDPersona
                _StrSql.Append("Select u.*,tp.*,vc.comune as ComuneNascita,vc.provincia as ProvinciaNascitaSigla,vc.idprovincia as IdProvinciaNascita, NomeProvincia as ProvinciaNascita,Titolo")
                _StrSql.Append(" from Utenti U")
                _StrSql.Append(" INNER JOIN TipiPersone TP ON U.IdTipoPersona=TP.IdTipoPersona")
                _StrSql.Append(" LEFT OUTER JOIN Titoli TI ON U.IdTitolo=Ti.IdTitolo")
                _StrSql.Append(" left outer join vistacomuni vc on u.idcomunenascita=vc.idcomune")
                _StrSql.Append(" Where U.IDUtente = " & _Persona.ID.ToString)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Persona.GetOggetto(DR)
                    _Persona.Contatti = ContattoController.GetListaContatti(_Persona.ID)
                    If DR("IDIndirizzoRecapito") IsNot DBNull.Value Then _Persona.IndirizzoRecapito = IndirizzoController.getOggetto(DM, DR("IDIndirizzoRecapito"))
                    If DR("IDIndirizzoResidenza") IsNot DBNull.Value Then _Persona.IndirizzoResidenza = IndirizzoController.getOggetto(DM, DR("IDIndirizzoResidenza"))
                    If IsDBNull(DR("SpecificaIndirizzoRecapito")) Then _Persona.SpecificaIndirizzoRecapito = False

                    If _Persona.TipoPersona = Persona.Tipo.Giuridica AndAlso _Persona.IDRappresentanteLegale.HasValue Then _Persona.RappresentanteLegale = getOggetto(_Persona.IDRappresentanteLegale)
                    SetChiavi(_Persona)
                Else
                    Throw New GretaEasyEccezione("Persona non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If



            End If
            Return _Persona
        End Function
#End Region

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Persona As Persona) As Persona
            If _Persona.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    If Not String.IsNullOrEmpty(_Persona.IndirizzoResidenza.Indirizzo) Then
                        _Persona.IndirizzoResidenza = IndirizzoController.Aggiorna(DM, _Persona.IndirizzoResidenza)
                        If Not _Persona.SpecificaIndirizzoRecapito Then
                            _Persona.IndirizzoRecapito = _Persona.IndirizzoResidenza.Clone
                        End If
                    End If
                    If Not String.IsNullOrEmpty(_Persona.IndirizzoRecapito.Indirizzo) Then _Persona.IndirizzoRecapito = IndirizzoController.Aggiorna(DM, _Persona.IndirizzoRecapito)
                    _Persona = AggiornaPersona(DM, _Persona)
                    For Each _Contatto As Contatto In _Persona.Contatti
                        _Contatto.DataOperazione = _Persona.DataOperazione
                        _Contatto.IDUtente = _Persona.IDUtente
                        _Contatto.IDPersona = _Persona.ID
                        ContattoController.Aggiorna(DM, _Contatto)
                    Next
                    SetChiavi(_Persona)
                    RisorsaController.Aggiorna(_Persona.Risorsa, False)
                    Dim DT As DataTable = DM.GetDataTable("SELECT * FROM CollegamentiContattiUtenti  with(nolock) where IDUtente= " & _Persona.ID)
                    For Each DR As DataRow In DT.Rows
                        Dim IDContatto As Integer = DR("IDContatto")
                        Dim index As Integer = _Persona.Contatti.FindIndex(Function(Cont) Cont.ID = IDContatto)
                        If index < 0 Then
                            DR.Delete()
                        End If
                    Next
                    DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiContattiUtenti  with(nolock) where IDUtente= " & _Persona.ID)
                    If _Persona.TipoPersona = Persona.Tipo.Giuridica AndAlso _Persona.RappresentanteLegale IsNot Nothing AndAlso Not String.IsNullOrEmpty(_Persona.RappresentanteLegale.Cognome) Then
                        _Persona.RappresentanteLegale = PersonaController.Aggiorna(DM, _Persona.RappresentanteLegale)
                        AggiornaPersona(DM, _Persona)
                    End If
                End If
            Else
                _Persona = Inserisci(DM, _Persona)
            End If
            Return _Persona
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Persona As Persona) As Boolean
            Return False
        End Function

        Private Shared Function AggiornaPersona(ByVal DM As DataManager, ByVal _Persona As Persona) As Persona
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder("SELECT * FROM Utenti with(nolock)  Where IDUtente=" & _Persona.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                Dim DR As DataRow = DT.Rows(0)
                DR = _Persona.PutOggetto(DR)
                Controlli(DM, _Persona)
                Try
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Catch sqlex As SqlClient.SqlException
                    If sqlex.Number = 2601 Then
                        If sqlex.Message.Contains("IX_Utenti_4") Then
                            Dim gec As New GretaEasyEccezione("Codice fiscale o Partita Iva duplicato", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                            Throw gec
                        Else
                            Throw sqlex
                        End If
                    End If
                Catch ex As Exception
                End Try

            End If

            Return _Persona
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Persona As Persona) As Persona
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Persona.IdUtenteCreazione.HasValue Then _Persona.IdUtenteCreazione = _Persona.IDUtente
                If Not _Persona.DataCreazione.HasValue Then _Persona.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Persona.IDDominio = SicurezzaUtente.IdentitaCorrente.IDDominio
                _StrSql = New StringBuilder("SELECT * FROM Utenti Where 1=2")

                If Not String.IsNullOrEmpty(_Persona.IndirizzoResidenza.Indirizzo) Then
                    _Persona.IndirizzoResidenza = IndirizzoController.Aggiorna(DM, _Persona.IndirizzoResidenza)
                    If Not _Persona.SpecificaIndirizzoRecapito Then
                        _Persona.IndirizzoRecapito = _Persona.IndirizzoResidenza.Clone
                    End If
                End If

                If Not String.IsNullOrEmpty(_Persona.IndirizzoRecapito.Indirizzo) Then _Persona.IndirizzoRecapito = IndirizzoController.Aggiorna(DM, _Persona.IndirizzoRecapito)


                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Persona.PutOggetto(DR)

                Controlli(DM, _Persona)

                DT.Rows.Add(DR)
                Try
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Catch ex As System.Data.SqlClient.SqlException
                    If ex.Number = 2601 Then
                        Dim gec As New GretaEasyEccezione("Codice fiscale o Partita Iva duplicato", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                        Throw gec
                    Else
                        Throw ex
                    End If
                End Try

                _Persona.ID = CInt(DM.ExScalarSql("select @@identity"))
                SetChiavi(_Persona)
                RisorsaController.Aggiorna(_Persona.Risorsa, False)

                For Each _Contatto As Contatto In _Persona.Contatti
                    _Contatto.DataOperazione = _Persona.DataOperazione
                    _Contatto.IDUtente = _Persona.IDUtente
                    _Contatto.IdUtenteCreazione = _Persona.IdUtenteCreazione
                    _Contatto.IDPersona = _Persona.ID
                    _Contatto.DataCreazione = _Persona.DataCreazione
                    ContattoController.Aggiorna(DM, _Contatto)
                Next
                If _Persona.TipoPersona = Persona.Tipo.Giuridica AndAlso _Persona.RappresentanteLegale IsNot Nothing AndAlso Not String.IsNullOrEmpty(_Persona.Cognome) Then
                    PersonaController.Aggiorna(DM, _Persona.RappresentanteLegale)
                    AggiornaPersona(DM, _Persona)
                End If
            End If
            Return _Persona
        End Function
        Private Shared Sub Controlli(ByVal dm As DataManager, ByVal _Persona As Persona)

            With _Persona
                'If String.IsNullOrEmpty(.CodiceFiscale) AndAlso _
                '    String.IsNullOrEmpty(.PartitaIva) Then
                '    Throw New GretaEasyEccezione("Inserire il Codice Fiscale o la partita iva per l'utente: " & .Denominazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                'End If

                If .TipoPersona = Persona.Tipo.Fisica AndAlso _
                    Not String.IsNullOrEmpty(.CodiceFiscale) AndAlso _
                    Not String.IsNullOrEmpty(.Cognome) AndAlso _
                    Not String.IsNullOrEmpty(.Nome) AndAlso _
                    .DataNascita.HasValue AndAlso _
                    Not String.IsNullOrEmpty(.Sesso) AndAlso _
                    Not String.IsNullOrEmpty(.ComuneNascita) AndAlso _
                    Not String.IsNullOrEmpty(.ProvinciaNascitaSigla) AndAlso _
                    Not Utility.CodiceFiscale.ControllaCodiceFiscale(.Cognome, .Nome, .DataNascita.Value, .Sesso, _
                                                                     .ComuneNascita, .ProvinciaNascitaSigla, _
                                                                     .CodiceFiscale) Then
                    Throw New GretaEasyEccezione("Il Codice Fiscale inserito per l'utente: " & _Persona.Denominazione & " è errato", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                End If
            End With




            'Dim Obj As Object
            'Dim Sql As String

            'If Not String.IsNullOrEmpty(_Persona.CodiceFiscale) Then

            '    If Not String.IsNullOrEmpty(_Persona.Cognome) AndAlso Not String.IsNullOrEmpty(_Persona.Nome) AndAlso Not GestioneOgetti.NothingOrMinValue(_Persona.DataNascita) AndAlso Not String.IsNullOrEmpty(_Persona.Sesso) AndAlso Not String.IsNullOrEmpty(_Persona.ComuneNascita) AndAlso Not String.IsNullOrEmpty(_Persona.ProvinciaNascitaSigla) Then
            '        Dim CFControllato As String = Utility.CodiceFiscale.CalcolaCodiceFiscale(_Persona.Cognome, _Persona.Nome, _Persona.DataNascita, _Persona.Sesso, _Persona.ComuneNascita, _Persona.ProvinciaNascitaSigla)
            '        If CFControllato.ToLower <> _Persona.CodiceFiscale.ToLower Then
            '            Throw New GretaEasyEccezione("Il codice fiscale " & _Persona.CodiceFiscale & " non è corretto. In base ai dati selezionati, il codice fiscale corretto è il seguente: " & CFControllato, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
            '        End If
            '    End If
            '    Sql = "Select idutente from Utenti  with(nolock) where CodiceFiscale='" & _Persona.CodiceFiscale & "'"
            '    If _Persona.ID.HasValue Then Sql += " and IDUtente<>" & _Persona.ID

            '    Obj = dm.ExScalarSql(Sql)
            '    If IsNumeric(Obj) Then
            '        Dim _p As Persona = PersonaController.getOggetto(CInt(Obj))
            '        Throw New GretaEasyEccezione("Il codice fiscale " & _Persona.CodiceFiscale & " è già stato assegnato all'utente " & _p.Denominazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
            '    End If
            'End If

            'If Not String.IsNullOrEmpty(_Persona.PartitaIva) Then
            '    Sql = "Select idutente from Utenti  with(nolock) where PartitaIva='" & _Persona.PartitaIva & "'"
            '    If _Persona.ID.HasValue Then Sql += " and IDUtente<>" & _Persona.ID

            '    Obj = dm.ExScalarSql(Sql)
            '    If IsNumeric(Obj) Then
            '        Dim _p As Persona = PersonaController.getOggetto(CInt(Obj))
            '        Throw New GretaEasyEccezione("La partita iva " & _Persona.PartitaIva & " è già stata indicata nell'utente " & _p.Denominazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
            '    End If
            'End If

        End Sub

        Public Shared Function ListaPersonePerRicerca(ByVal IDUtente As Integer, ByVal Fisica As Boolean?, ByVal Denominazione As String, ByVal CF_Piva As String) As List(Of Persona)
            Dim listPersone As New List(Of Persona)
            Dim Dm As New DataManager
            Try
                listPersone = ListaPersonePerRicerca(IDUtente, Dm, Fisica, Denominazione, CF_Piva)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listPersone
        End Function


        Public Shared Function ListaPersonePerRicerca(ByVal IDUtente As Integer, ByVal DM As DataManager, ByVal Fisica As Boolean?, ByVal Denominazione As String, ByVal CF_Piva As String) As List(Of Persona)
            Dim listUtenti As New List(Of Persona)
            Dim _StrSql As New StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select distinct u.idutente, u.Cognome,u.nome,u.codicefiscale,u.partitaiva")
                _StrSql.Append(" from Utenti u with(nolock)  ")
                _StrSql.Append(" inner join utenti uu on u.IDDominio=uu.IDDominio and uu.idutente=" & IDUtente)
                _StrSql.Append(" where 1=1")
                If Fisica.HasValue Then
                    If Fisica Then
                        _StrSql.Append(" and u.idtipopersona =1")
                    Else
                        _StrSql.Append(" and u.idtipopersona =2")
                    End If
                End If

                If Not String.IsNullOrEmpty(Denominazione) Then
                    _StrSql.Append(" and u.cognome +isnull(' '+u.nome,'') like '%" & Denominazione & "%'")
                End If
                If Not String.IsNullOrEmpty(CF_Piva) Then
                    _StrSql.Append(" and (u.CodiceFiscale like '%" & CF_Piva & "%'")
                    _StrSql.Append(" or u.partitaiva like '%" & CF_Piva & "%')")
                End If
                _StrSql.Append(" order by u.cognome,u.nome")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Persona As New Persona
                    _Persona.GetOggetto(DR)
                    listUtenti.Add(_Persona)
                Next
            End If
            Return listUtenti
        End Function

        Public Shared Function ListaMittenti(ByVal _IDDominio As Integer, ByVal _Denominazione As String, ByVal _count As Integer?) As List(Of Persona)
            Dim listPersone As New List(Of Persona)
            Dim Dm As New DataManager
            Try
                listPersone = ListaMittenti(Dm, _IDDominio, _Denominazione, _count)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listPersone
        End Function
        Public Shared Function ListaMittenti(ByVal DM As DataManager, ByVal _IDDominio As Integer, ByVal _Denominazione As String, ByVal _count As Integer?) As List(Of Persona)
            Dim listUtenti As New List(Of Persona)
            Dim _StrSql As New StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append(" select ")
                If _count.HasValue Then _StrSql.Append(" Top 10  ")
                _StrSql.Append(" * from (select IDUtente,Cognome+isnull(' '+Nome,'')as  Cognome")
                _StrSql.Append(" from")
                _StrSql.Append(" Utenti with(nolock) ")
                _StrSql.Append(" where IDDominio=" & _IDDominio)
                _StrSql.Append(" Union")
                _StrSql.Append(" (select null,DenominazioneMittente as  Cognome")
                _StrSql.Append(" from Protocolli P with(nolock) ")
                _StrSql.Append(" INNER JOIN Committenti C  with(nolock) ON P.IDCommittente=C.IDCommittente AND C.IDDominio=" & _IDDominio)
                _StrSql.Append(" where")
                _StrSql.Append(" Entrata=0")
                _StrSql.Append(" Except")
                _StrSql.Append(" select null,Cognome+isnull(' '+Nome,'')")
                _StrSql.Append(" from")
                _StrSql.Append(" Utenti with(nolock) )) a")
                _StrSql.Append(" Where 1=1")

                If Not String.IsNullOrEmpty(_Denominazione) Then
                    _StrSql.Append(" and Cognome like '%" & _Denominazione & "%'")
                End If

                _StrSql.Append(" order by Cognome")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Persona As New Persona
                    _Persona.GetOggetto(DR)
                    listUtenti.Add(_Persona)
                Next
            End If
            Return listUtenti
        End Function

        Public Shared Function ListaPersoneFornitoriCommittente(ByVal _IDCommittente As Integer, ByVal _Denominazione As String, ByVal _count As Integer?) As List(Of Persona)
            Dim listPersone As New List(Of Persona)
            Dim Dm As New DataManager
            Try
                listPersone = ListaPersoneFornitoriCommittente(Dm, _IDCommittente, _Denominazione, _count)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listPersone
        End Function
        Public Shared Function ListaPersoneFornitoriCommittente(ByVal DM As DataManager, ByVal _IDCommittente As Integer, ByVal _Denominazione As String, ByVal _count As Integer?) As List(Of Persona)
            Dim listUtenti As New List(Of Persona)
            Dim _StrSql As New StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append(" select distinct")
                If _count.HasValue Then _StrSql.Append(" Top 10  ")
                _StrSql.Append(" IDUtente,Fornitore as  Cognome")
                _StrSql.Append(" from")
                _StrSql.Append(" VistaFornitori")
                _StrSql.Append(" where IDCommittente=" & _IDCommittente)

                If Not String.IsNullOrEmpty(_Denominazione) Then _StrSql.Append(" and Fornitore like '%" & _Denominazione & "%'")

                _StrSql.Append(" order by Fornitore")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Persona As New Persona
                    _Persona.GetOggetto(DR)
                    listUtenti.Add(_Persona)
                Next
            End If
            Return listUtenti
        End Function
        Public Shared Function ListaDestinatari(ByVal _IDDominio As Integer, ByVal _Denominazione As String, ByVal _count As Integer?) As List(Of Persona)
            Dim listPersone As New List(Of Persona)
            Dim Dm As New DataManager
            Try
                listPersone = ListaMittenti(Dm, _IDDominio, _Denominazione, _count)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return listPersone
        End Function
        Public Shared Function ListaDestinatari(ByVal DM As DataManager, ByVal _IDDominio As Integer, ByVal _Denominazione As String, ByVal _count As Integer?) As List(Of Persona)
            Dim listUtenti As New List(Of Persona)
            Dim _StrSql As New StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append(" select ")
                If _count.HasValue Then _StrSql.Append(" Top 10  ")
                _StrSql.Append(" * from (")
                _StrSql.Append(" select IDUtente,Cognome+isnull(', '+nome,'') as Cognome")
                _StrSql.Append(" from")
                _StrSql.Append(" Utenti with(nolock) ")
                _StrSql.Append(" union")
                _StrSql.Append(" select -1*Max(IDSpedizione) as IDUtente,Denominazione as Cognome")
                _StrSql.Append(" from Spedizioni S with(nolock) ")
                _StrSql.Append(" Inner Join Messaggi M  with(nolock) ON S.IDMessaggio=M.IDMessaggio")
                _StrSql.Append(" Where Denominazione is not null and IDUtenteDestinatario is null")
                _StrSql.Append(" Group by Denominazione) a Where 1=1")

                If Not String.IsNullOrEmpty(_Denominazione) Then
                    _StrSql.Append(" and Cognome like '%" & _Denominazione & "%'")
                End If

                _StrSql.Append(" order by Cognome")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Persona As New Persona
                    _Persona.GetOggetto(DR)
                    listUtenti.Add(_Persona)
                Next
            End If
            Return listUtenti
        End Function
        Public GetPersone As IEnumerable(Of Persona) = From Pers In ListaPersonePerRicerca(SicurezzaUtente.IdentitaCorrente.ID, Nothing, Nothing, Nothing)
    End Class
End Namespace
