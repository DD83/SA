
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.AzioneIterLiquidativo
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Controller.Supporto.Pratica

    Public Class AzioneIterLiquidativoController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDAzioneIterLiquidativo As Integer?) As AzioneIterLiquidativo
            Dim _AzioneIterLiquidativo As AzioneIterLiquidativo = Nothing
            Dim Dm As New DataManager
            Try
                _AzioneIterLiquidativo = getOggetto(Dm, IDAzioneIterLiquidativo)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _AzioneIterLiquidativo
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDAzioneIterLiquidativo As Integer?) As AzioneIterLiquidativo
            Dim _StrSql As StringBuilder
            Dim _AzioneIterLiquidativo As AzioneIterLiquidativo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.*,ui.cognome+isnull(' '+ui.nome,'') as UtenteInserimento ")
                '_StrSql.Append(" ,ScadenzaChiusa=(select 1 from AzioniIterLiquidativi where chiudiscadenza=1 and cancellato=0 and IDScadenzaCollegata=a.IDAzioneIterLiquidativo)")
                _StrSql.Append(" from AzioniIterLiquidativi m")
                _StrSql.Append(" inner join utenti ui on m.idutenteInserimento=ui.idutente")
                _StrSql.Append(" Where IDAzioneIterLiquidativo=" & IDAzioneIterLiquidativo.ToString)

                _AzioneIterLiquidativo = New AzioneIterLiquidativo
                _AzioneIterLiquidativo.ID = IDAzioneIterLiquidativo
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _AzioneIterLiquidativo.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("AzioneIterLiquidativo non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _AzioneIterLiquidativo
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AzioneIterLiquidativo As AzioneIterLiquidativo) As AzioneIterLiquidativo
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _AzioneIterLiquidativo.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM AzioniIterLiquidativi Where IDAzioneIterLiquidativo=" & _AzioneIterLiquidativo.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _AzioneIterLiquidativo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _AzioneIterLiquidativo = Inserisci(DM, _AzioneIterLiquidativo)
                End If
            End If
            Return _AzioneIterLiquidativo
        End Function


        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _AzioneIterLiquidativo As AzioneIterLiquidativo) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _AzioneIterLiquidativo As AzioneIterLiquidativo) As AzioneIterLiquidativo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _AzioneIterLiquidativo.IdUtenteCreazione.HasValue Then _AzioneIterLiquidativo.IdUtenteCreazione = _AzioneIterLiquidativo.IDUtente
                If Not _AzioneIterLiquidativo.DataCreazione.HasValue Then _AzioneIterLiquidativo.DataCreazione = Now

                _StrSql = New StringBuilder("SELECT * FROM AzioniIterLiquidativi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AzioneIterLiquidativo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _AzioneIterLiquidativo.ID = CInt(DM.ExScalarSql("select @@identity"))

                InserisciRisorse(DM, _AzioneIterLiquidativo)
            End If
            Return _AzioneIterLiquidativo
        End Function

        Public Shared Sub InserisciRisorse(ByVal DM As DataManager, ByVal _AzioneIterLiquidativo As AzioneIterLiquidativo)
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                For Each r As Risorsa In _AzioneIterLiquidativo.Risorse

                    r = RisorsaController.Aggiorna(r, False)

                    If r.ID.HasValue Then
                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiAzioniIterRisorse Where 1=2")

                        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                        Dim DR As DataRow = DT.NewRow
                        DR("IDAzioneIterLiquidativo") = _AzioneIterLiquidativo.ID
                        DR("IDRisorsaImmagine") = r.ID
                        DT.Rows.Add(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                Next
            End If

        End Sub
        Public Shared Sub InviaPEC(dm As DataManager, _iter As IterLiquidativo, _azione As AzioneIterLiquidativo)
            Dim Allegati As New List(Of Risorsa)
            Dim NominativoLiquidatore As String = ""
            Dim ListaPecLiquidatori As New List(Of Net.Mail.MailAddress)
            Dim ListaPecAssicurazione As New List(Of Net.Mail.MailAddress)
            Dim indirizzi() As String = Nothing

            Dim ListaPec As New List(Of Net.Mail.MailAddress)
            _azione.OggettoPEC += " - Iter: " & _azione.IDIterLiquidativo.ToString & "/" & _azione.ID.ToString

            If Not String.IsNullOrEmpty(_azione.IndirizzoPEC) Then
                indirizzi = _azione.IndirizzoPEC.Trim.Split(";")

                For Each i As String In indirizzi
                    ListaPec.Add(New Net.Mail.MailAddress(i))
                Next
            End If

            Allegati.AddRange(_azione.Risorse.FindAll(Function(f) Not f.Cancellato AndAlso Not String.IsNullOrEmpty(f.NomeFile)))

            Dim sw As Boolean = False

            If indirizzi IsNot Nothing AndAlso indirizzi.Contains(_azione.Veicolo.Assicurazione.Persona.PecPredefinita) Then ListaPecAssicurazione.Add(New Net.Mail.MailAddress(_azione.Veicolo.Assicurazione.Persona.PecPredefinita))

            Try
                ListaPecAssicurazione.Add(New Net.Mail.MailAddress(_azione.Veicolo.Divisione.Persona.PecPredefinita))
            Catch ex As Exception
            End Try


            Dim l As New Hashtable
            If Not String.IsNullOrWhiteSpace(_azione.Veicolo.Liquidatore.Pec) Then
                l.Add(_azione.Veicolo.Liquidatore.Pec, _azione.Veicolo.Liquidatore.Denominazione)
            End If
            If Not String.IsNullOrWhiteSpace(_azione.Veicolo.Liquidatore.Email) Then
                If Not l.ContainsKey(_azione.Veicolo.Liquidatore.Email) Then l.Add(_azione.Veicolo.Liquidatore.Email, _azione.Veicolo.Liquidatore.Denominazione)
            End If
            If Not String.IsNullOrWhiteSpace(_azione.Veicolo.CentroLiquidazione.Persona.PecPredefinita) Then
                If Not l.ContainsKey(_azione.Veicolo.CentroLiquidazione.Persona.PecPredefinita) Then l.Add(_azione.Veicolo.CentroLiquidazione.Persona.PecPredefinita, _azione.Veicolo.CentroLiquidazione.Persona.Denominazione)
            End If
            If Not String.IsNullOrWhiteSpace(_azione.Veicolo.CentroLiquidazione.Persona.EmailPredefinita) Then
                If Not l.ContainsKey(_azione.Veicolo.CentroLiquidazione.Persona.EmailPredefinita) Then l.Add(_azione.Veicolo.CentroLiquidazione.Persona.EmailPredefinita, _azione.Veicolo.CentroLiquidazione.Persona.Denominazione)
            End If


            For i As Integer = 0 To l.Count - 1
                If indirizzi IsNot Nothing AndAlso Not indirizzi.Contains(l.Keys(i)) Then
                    ListaPecLiquidatori.Add(New Net.Mail.MailAddress(l.Keys(i)))
                    NominativoLiquidatore += l.Values(i).ToString + " - "
                    sw = True
                End If
            Next

            'End If





            If sw Then

                'invio le comunicazioni ai liquidatori
                Controller.Comunicazioni.MessaggioController.InviaMessaggioEmailConSpedizioni(Dm:=dm,
                   Destinatari:=ListaPecLiquidatori,
                    Oggetto:=_azione.OggettoPEC,
                    TipoOggettoInviante:=Oggetti.Comunicazioni.Messaggio.TipiOggettiInvianti.AzioneIterLiquidativo,
                    IDOggettoInviante:=_azione.ID,
                    Testo:=_azione.TestoPEC.ToString,
                    Allegati:=Allegati)


                'Controllo UCI aggiunto in data 08/04/2014 come da email del 26/03 e del 02/04 e confermato nel 
                'preventivo del 02/04. Per le pratiche con liquidatore e/o centro liquidazione la pec va inviata 
                'solo a questi ultimi a menochè non si tratti di MOD1, MOD6Cons o MOD6IT 

                Dim UCI As Boolean = _azione.Veicolo.Assicurazione.Persona.Denominazione = "UCI"

                If _azione.Modello.CodiceModello = "MOD1" OrElse _
                    _azione.Modello.CodiceModello = "MOD6IT" OrElse _
                    _azione.Modello.CodiceModello = "MOD6Cons" OrElse _
                    _azione.Modello.CodiceModello = "MOD15" OrElse _
                    _azione.Modello.CodiceModello = "MOD15L" OrElse _
                    Not UCI Then

                    'Questa  condizione è stata aggiunta per il modello di fine Iter
                    If Not _azione.Modello.CodiceModello = "MOD15L" AndAlso Not _azione.Modello.CodiceModello = "MOD15" Then
                        'invio le comunicazioni per conoscenza alle assicurazioni
                        _azione.OggettoPEC = "PER CONOSCENZA - " & _azione.OggettoPEC
                        _azione.TestoPEC = "(ATTENZIONE: Si avvisa che la presente comunicazione è già stata inviata al liquidatore " & NominativoLiquidatore.TrimEnd(" - ") & " e pertanto è da considerarsi in copia conoscenza)." & vbCrLf & _azione.TestoPEC
                    End If

                    Controller.Comunicazioni.MessaggioController.InviaMessaggioPecConSpedizioni(DM:=dm,
                       Destinatari:=ListaPecAssicurazione,
                        Oggetto:=_azione.OggettoPEC,
                        TipoOggettoInviante:=Oggetti.Comunicazioni.Messaggio.TipiOggettiInvianti.AzioneIterLiquidativo,
                        IDOggettoInviante:=_azione.ID,
                        Testo:=_azione.TestoPEC.ToString,
                        Allegati:=Allegati)

                End If

            ElseIf ListaPec.Count > 0 Then

                Controller.Comunicazioni.MessaggioController.InviaMessaggioPecConSpedizioni(DM:=dm,
                                       Destinatari:=ListaPec,
                                        Oggetto:=_azione.OggettoPEC,
                                        TipoOggettoInviante:=Oggetti.Comunicazioni.Messaggio.TipiOggettiInvianti.AzioneIterLiquidativo,
                                        IDOggettoInviante:=_azione.ID,
                                        Testo:=_azione.TestoPEC.ToString,
                                        Allegati:=Allegati)

            End If


            'invio le comunicazioni alle email indicate nel campo "Indirizzo email"

            If Not String.IsNullOrEmpty(_azione.IndirizzoEmail) Then

                Dim indirizziEmail() As String = _azione.IndirizzoEmail.Trim.Split(";")
                Dim ListaEmail As New List(Of Net.Mail.MailAddress)

                For Each i As String In indirizziEmail
                    ListaEmail.Add(New Net.Mail.MailAddress(i))
                Next

                Controller.Comunicazioni.MessaggioController.InviaMessaggioEmailConSpedizioni(Dm:=dm,
                   Destinatari:=ListaEmail,
                    Oggetto:=_azione.OggettoPEC,
                    TipoOggettoInviante:=Oggetti.Comunicazioni.Messaggio.TipiOggettiInvianti.AzioneIterLiquidativo,
                    IDOggettoInviante:=_azione.ID,
                    Testo:=_azione.TestoPEC.ToString,
                    Allegati:=Allegati)

            End If


        End Sub


        Public Shared Sub InviaNotificheLiquidareEmail(dm As DataManager, _Iter As IterLiquidativo, Test As Boolean, TestPEC As String, _azioneiter As AzioneIterLiquidativo)


            'Aggiungere invio email ai Liquidatori qui
            'l'invio va escluso per compagnie a gestione centralizzata:
            'Generali, Fondiaria, Cattolica, RSA. Quixa, Ergo, HDI'
            If Not AssicurazioneController.GestioneCentralizzata(_azioneiter.Veicolo.Assicurazione.ID) Then
                If (_azioneiter.Veicolo.Liquidatore IsNot Nothing AndAlso _azioneiter.Veicolo.Liquidatore.ID AndAlso _azioneiter.Veicolo.Liquidatore.Email IsNot Nothing) OrElse (_azioneiter.Veicolo.CentroLiquidazione IsNot Nothing AndAlso _azioneiter.Veicolo.CentroLiquidazione.ID AndAlso _azioneiter.Veicolo.CentroLiquidazione.Email IsNot Nothing) Then

                    Dim Email As String = If(_azioneiter.Veicolo.Liquidatore.Email, _azioneiter.Veicolo.CentroLiquidazione.Email)

                    If Test Then Email = TestPEC

                    Dim Oggetto As String = ""
                    If Not String.IsNullOrWhiteSpace(_azioneiter.Veicolo.NumeroSinistroCompleto) Then Oggetto += "Vs. sinistro n. " & _azioneiter.Veicolo.NumeroSinistroCompleto + " - "
                    Oggetto += "Sinistro del " & FormatDateTime(_Iter.Pratica.DataCreazione.Value, DateFormat.ShortDate) & " veicolo targa " & _azioneiter.Veicolo.Targa
                    Oggetto += " - Proforma n. " & _Iter.Proforma.Numero

                    Dim Testo As String = _azioneiter.Attività
                    Testo += "<br />"
                    Testo += "<br />"
                    Testo += "Per accedere a Soft utilizzi il seguente link: http://it.sicurezzaeambientespa.com"

                    Dim Allegati As New List(Of Risorsa)
                    Dim ListaMail As New List(Of Net.Mail.MailAddress)
                    Dim indirizzi() As String = Email.Split(";")
                    For Each i As String In indirizzi
                        ListaMail.Add(New Net.Mail.MailAddress(i))
                    Next

                    'Allegati.AddRange(_azione.Risorse.FindAll(Function(f) Not f.Cancellato AndAlso Not String.IsNullOrEmpty(f.NomeFile)))

                    Controller.Comunicazioni.MessaggioController.InviaMessaggioEmailConSpedizioni(Destinatari:=ListaMail,
                                            Oggetto:=Oggetto,
                                            TipoOggettoInviante:=Oggetti.Comunicazioni.Messaggio.TipiOggettiInvianti.AzioneIterLiquidativo,
                                            IDOggettoInviante:=_azioneiter.ID,
                                            Testo:=Testo,
                                            Allegati:=Allegati)


                End If
            End If



        End Sub


        Public Shared Function AggiungiAllegatiAzione(_IterLiquidativo As IterLiquidativo, _Azione As AzioneIterLiquidativo, _Chiavi() As String) As AzioneIterLiquidativo

            Dim dm As New DataManager
            Try
                Return AggiungiAllegatiAzione(dm, _IterLiquidativo, _Azione, _Chiavi)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try

        End Function

        Public Shared Function AggiungiAllegatiAzione(dm As DataManager, _IterLiquidativo As IterLiquidativo, _Azione As AzioneIterLiquidativo, _Chiavi() As String) As AzioneIterLiquidativo

            Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = IterLiquidativoController.GetFascicolo(dm, _IterLiquidativo)


            For Each _Chiave As String In _Chiavi

                Select Case True
                    Case _Chiave.ToLower = "DocAD".ToLower
                        'recupero la scansione del documento di Scognamiglio dai file collegati al fornitore Sicurezza e Ambiente
                        Dim _r As New Risorsa
                        _r = RisorsaController.GetOggetto("964", "DocumentoScognamiglio", "FileFornitore", "0")
                        If _r IsNot Nothing Then _Azione.Risorse.Add(_r)

                    Case _Chiave.ToLower = "ComputoMetrico".ToLower
                        'recupero la scansione del Computo Metrico dai file collegati al fornitore Sicurezza e Ambiente
                        Dim _r As New Risorsa
                        _r = RisorsaController.GetOggetto("964", "ComputoMetrico", "FileFornitore", "0")
                        If _r IsNot Nothing Then _Azione.Risorse.Add(_r)

                    Case _Chiave.ToLower = "Foto".ToLower

                        'Porcata per gestire l'esclusione dell'invio delle foto a "SARA ASSICURAZIONI SPA"
                        'come richiesto da Alessio il 29/04/2013
                        If Not _Azione.Veicolo.Assicurazione.ID = 263 Then

                            For Each _el As ElementoFascicolo In _Elementi.FindAll(Function(f) f.Evidenza.HasValue AndAlso f.Evidenza AndAlso f.Risorsa.ID.HasValue)
                                If _Azione.Risorse.Find(Function(f) f.ID.HasValue AndAlso f.ID = _el.Risorsa.ID) Is Nothing Then
                                    Dim _r As New Risorsa
                                    _r = RisorsaController.GetOggetto(_el.Risorsa.ID)
                                    If _r.RisorsaGrafica Then
                                        _r = RisorsaController.RidimensionaRisorsa(_r, 600, 600)
                                        _Azione.Risorse.Add(_r)
                                    End If
                                End If
                            Next
                        End If
                    Case _Chiave.ToLower = "VerbaleIntegrale".ToLower AndAlso _IterLiquidativo.Pratica.NascondiModuloAllaCompagnia.HasValue AndAlso _IterLiquidativo.Pratica.NascondiModuloAllaCompagnia

                    Case Else
                        For Each _el As ElementoFascicolo In _Elementi.FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso Not String.IsNullOrWhiteSpace(f.Chiave) AndAlso f.Chiave.ToLower = _Chiave.ToLower AndAlso f.Risorsa.ID.HasValue)
                            If _Azione.Risorse.Find(Function(f) f.ID = _el.Risorsa.ID) Is Nothing Then _Azione.Risorse.Add(_el.Risorsa)
                        Next
                End Select
            Next
            Return _Azione
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetAzioniIterLiquidativo(ByVal _IDIterLiquidativo As Integer?) As List(Of AzioneIterLiquidativo)
            Dim Dm As New DataManager
            Dim _List As List(Of AzioneIterLiquidativo) = Nothing
            Try
                _List = AzioneIterLiquidativoController.GetAzioniIterLiquidativo(Dm, _IDIterLiquidativo)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function

        Public Shared Function GetAzioniIterLiquidativo(ByVal Dm As DataManager, ByVal _IDIterLiquidativo As Integer?) As List(Of AzioneIterLiquidativo)

            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select a.*,t.*,ui.cognome+isnull(' '+ui.nome,'') as UtenteInserimento,m.CodiceModello,m.Entrata,Modello=m.attività ")
            '_StrSql.Append(" ,ScadenzaChiusa=(select top 1 1 from AzioniIterLiquidativi where chiudiscadenza=1 and cancellato=0 and IDScadenzaCollegata=a.IDAzioneIterLiquidativo)")
            _StrSql.Append(" from AzioniIterLiquidativi a")
            _StrSql.Append(" inner join TipiAzioniIterLiquidativi t on a.IDTipoAzione=t.IDTipoAzione")
            _StrSql.Append(" inner join utenti ui on a.idutenteInserimento=ui.idutente")
            _StrSql.Append(" left outer join ModelliIterLiquidativi m on a.IDModelloIterLiquidativo=m.IDModelloIterLiquidativo")

            _StrSql.Append(" Where a.IDIterLiquidativo=" & _IDIterLiquidativo.ToString)
            _StrSql.Append(" and a.cancellato=0")
            _StrSql.Append(" order by a.datainserimento desc")
            Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString)

            Return AzioneIterLiquidativoController.GetLista(Dm, dt, True)
        End Function

        Public Shared Function GetAzioniInerti(ByVal RecordDaElaborare As Integer?) As List(Of AzioneIterLiquidativo)
            Dim Dm As New DataManager
            Dim _List As List(Of AzioneIterLiquidativo) = Nothing
            Try
                _List = AzioneIterLiquidativoController.GetAzioniInerti(Dm, RecordDaElaborare)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function

        Public Shared Function GetAzioniInerti(ByVal Dm As DataManager, ByVal RecordDaElaborare As Integer?) As List(Of AzioneIterLiquidativo)

            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select ")
            If RecordDaElaborare.HasValue Then _StrSql.Append(" Top " & RecordDaElaborare.Value)
            _StrSql.Append(" a.IDAzioneIterLiquidativo   ")
            _StrSql.Append(" ,a.IDIterLiquidativo   ")
            _StrSql.Append(" ,a.IDTipoAzione   ")
            _StrSql.Append(" ,a.ChiudiScadenza   ")
            _StrSql.Append(" ,a.IndirizzoPEC   ")
            _StrSql.Append(" ,a.IDVeicolo   ")
            _StrSql.Append(" ,a.Attività   ")
            _StrSql.Append(" ,a.ScadenzaChiusa   ")
            _StrSql.Append(" ,a.IDModelloIterLiquidativo   ")
            _StrSql.Append(" ,m1.CodiceModello  ")
            _StrSql.Append(" ,CodiceModelloCollegato=m.CodiceModello   ")
            _StrSql.Append(" ,vp.IDAssicurazione   ")
            _StrSql.Append(" ,vp.GestioneSoft   ")
            _StrSql.Append(" ,vp.GestioneSoftInTest   ")
            _StrSql.Append(" from AzioniIterLiquidativi a with(nolock)  ")
            _StrSql.Append(" inner join IterLiquidativi i with(nolock) on a.IDIterLiquidativo=i.IDIterLiquidativo and i.DataCancellazione is null ")
            _StrSql.Append(" inner join VistaPratiche pr on i.IDDatiDocPratica=pr.IDDatiDocumento and pr.CodiceStato='2' ")
            _StrSql.Append(" inner join VistaProforme p on i.IDDatiDocProforma=p.IDDatiDocProforma  ")
            _StrSql.Append(" inner join ModelliIterLiquidativi m1 with(nolock) on a.IDModelloIterLiquidativo=m1.IDModelloIterLiquidativo ")
            _StrSql.Append(" inner join CollegamentiModelliIterLiquidativi cm with(nolock) on a.IDModelloIterLiquidativo=cm.IDModelloIterLiquidativo  ")
            _StrSql.Append(" inner join ModelliIterLiquidativi m with(nolock) on cm.IDModelloIterLiquidativoCollegato=m.IDModelloIterLiquidativo and (m.Verbale is null or m.Verbale=case when p.DataAcquisizioneVerbaleIntegrale is not null then 1 else 0 end)  ")
            _StrSql.Append(" inner join (    ")
            _StrSql.Append(" select IDDatiDocPratica,rc=convert(bit,MAX(convert(int,isnull(ResponsabileCivile,0)))) ,Consap=convert(bit,MAX(convert(int,isnull(Consap,0))))   ")
            _StrSql.Append(" from VistaVeicoliPratiche vp  with(nolock)     ")
            _StrSql.Append(" group by IDDatiDocPratica    ")
            _StrSql.Append(" ) rc on p.IDDatiDocPratica=rc.IDDatiDocPratica    ")
            _StrSql.Append(" inner join VistaVeicoliPratiche vp on i.IDDatiDocPratica=vp.IDDatiDocPratica and a.IDVeicolo=vp.IDVeicolo  ")
            _StrSql.Append(" left outer join (  ")
            _StrSql.Append(" select az1.IDScadenzaCollegata,az1.DataInserimento ")
            _StrSql.Append(" from AzioniIterLiquidativi az1 with(nolock) ")
            _StrSql.Append(" inner join messaggi me with(nolock) on az1.IDScadenzaCollegata=me.IDOggettoInviante and me.IDTipoOggettoInviante =9  ")
            _StrSql.Append(" inner join Spedizioni s with(nolock) on me.IDMessaggio=s.IDMessaggio and isnull(s.Letto,0)=0  ")
            _StrSql.Append(" and charINDEX(s.oggetto,az1.Attività)>0  ")
            _StrSql.Append(" and az1.DataInserimento>s.DataSpedizione  ")
            _StrSql.Append(" and left(az1.Attività,10)='CONSEGNA: ' ")
            _StrSql.Append(" ) az1  on a.IDAzioneIterLiquidativo=az1.IDScadenzaCollegata ")
            _StrSql.Append(" where  ")
            _StrSql.Append(" a.IDModelloIterLiquidativo is not null   ")
            '_StrSql.Append(" and (m1.entrata=1 or az1.IDScadenzaCollegata is Not null) ")
            _StrSql.Append(" and a.Cancellato=0   ")
            _StrSql.Append(" and p.CodiceStatoDocumento<>'3'   ")
            _StrSql.Append(" and dateadd(day,cm.GiorniAttivazioneAutomatica,isnull(az1.DataInserimento,a.DataInserimento))<=getdate()   ")
            _StrSql.Append(" and isnull(a.ScadenzaChiusa,0)=0   ")
            _StrSql.Append(" and p.CodiceTipoTariffario ='Nor'  ")
            _StrSql.Append(" and ISNULL(vp.InParcheggio,0)=0   ")
            _StrSql.Append(" and ISNULL(vp.EscludiDaIter,0)=0   ")
            _StrSql.Append(" and (rc.rc=0 or vp.ResponsabileCivile=1)  ")
            '_StrSql.Append(" and rc.CONSAP=0   ")
            _StrSql.Append(" and isnull(vp.CONSAP,0)=0 ")


            '_StrSql.Append(" and p.IDDatiDocPratica=425926   ")

            _StrSql.Append(" order by m1.entrata desc,isnull(az1.DataInserimento,a.DataInserimento) ")

            Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString, 120)

            Return AzioneIterLiquidativoController.GetLista(Dm, dt, True)
        End Function

        'Public Shared Function GetEccezioniIter() As List(Of AzioneIterLiquidativo)
        '    Dim Dm As New DataManager
        '    Dim _List As List(Of AzioneIterLiquidativo) = Nothing
        '    Try
        '        _List = AzioneIterLiquidativoController.GetEccezioniIter(Dm)
        '    Catch ex As Exception
        '        Throw ex
        '    Finally
        '        Dm.Dispose()
        '    End Try
        '    Return _List
        'End Function

        'Public Shared Function GetEccezioniIter(ByVal Dm As DataManager) As List(Of AzioneIterLiquidativo)

        '    Dim _StrSql As New StringBuilder
        '    _StrSql.Append(" select a.*,m1.*,t.* ")
        '    _StrSql.Append(" from AzioniIterLiquidativi a with(nolock)   ")
        '    _StrSql.Append("  inner join ModelliIterLiquidativi m1 with(nolock) on a.IDModelloIterLiquidativo=m1.IDModelloIterLiquidativo  ")
        '    _StrSql.Append("  inner join TipiAzioniIterLiquidativi t with(nolock) on a.IDTipoAzione=t.IDTipoAzione  ")
        '    _StrSql.Append("  inner join IterLiquidativi i with(nolock) on a.IDIterLiquidativo=i.IDIterLiquidativo and i.DataCancellazione is null  ")
        '    _StrSql.Append("  inner join VistaVeicoliPratiche vp on i.IDDatiDocPratica=vp.IDDatiDocPratica and a.IDVeicolo=vp.IDVeicolo   ")
        '    _StrSql.Append("  where  ")
        '    _StrSql.Append("  a.DataCancellazione is null ")
        '    _StrSql.Append("  and isnull(a.ScadenzaChiusa,0)=0 ")
        '    _StrSql.Append("  and ( ")
        '    _StrSql.Append(" 	 isnull(vp.NominativoGruppo,'') = 'GRUPPO GENERALI'    ")
        '    _StrSql.Append(" 	 or (  ")
        '    _StrSql.Append("  			(  ")
        '    _StrSql.Append("  				isnull(vp.NominativoGruppo,'')  IN   ")
        '    _StrSql.Append("  				(   ")
        '    _StrSql.Append("  				'GRUPPO UNIPOL'   ")
        '    _StrSql.Append("  				,'GRUPPO FONDIARIA-SAI'   ")
        '    _StrSql.Append("  				,'GRUPPO HDI'   ")
        '    _StrSql.Append("  				)   ")
        '    _StrSql.Append("  				or isnull(vp.Nominativo,'')  IN   ")
        '    _StrSql.Append("  				(   ")
        '    _StrSql.Append("  				'ROYAL E SUNALLIANCE ASS SPA'   ")
        '    _StrSql.Append("  				,'ERGO ITALIA SPA'   ")
        '    _StrSql.Append("  				,'UCI - ERGO'   ")
        '    _StrSql.Append("  				)   ")
        '    _StrSql.Append("  			)  ")
        '    _StrSql.Append("  		and m1.CodiceModello<>'E011'   ")
        '    _StrSql.Append(" 	 ) ")
        '    _StrSql.Append(" ) ")

        '    Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString, 90)

        '    Return AzioneIterLiquidativoController.GetLista(dt, False)
        'End Function

        Private Shared Function GetLista(dm As DataManager, ByVal dt As DataTable, CaricaRisorse As Boolean?) As List(Of AzioneIterLiquidativo)
            Dim _AzioniIterLiquidativi As New List(Of AzioneIterLiquidativo)
            Dim _AzioneIterLiquidativo As AzioneIterLiquidativo

            For Each DR As DataRow In dt.Rows
                _AzioneIterLiquidativo = New AzioneIterLiquidativo
                _AzioneIterLiquidativo.GetOggetto(DR)
                _AzioneIterLiquidativo.Veicolo.GetOggetto(DR)
                _AzioneIterLiquidativo.Veicolo.Assicurazione.GetOggetto(DR)

                If CaricaRisorse Then _AzioneIterLiquidativo.Risorse = GetRisorse(dm, _AzioneIterLiquidativo.ID)


                'If _AzioneIterLiquidativo.Risorsa.ID.HasValue Then _AzioneIterLiquidativo.Risorsa = RisorsaController.GetOggetto(_AzioneIterLiquidativo.Risorsa.ID)
                _AzioniIterLiquidativi.Add(_AzioneIterLiquidativo)
            Next

            Return _AzioniIterLiquidativi
        End Function

        Public Shared Function GetRisorse(ByVal _IDAzioneIterLiquidativo As Integer?, Optional ConByte As Boolean = False) As List(Of Risorsa)

            Dim dm As New DataManager
            Try
                Return GetRisorse(dm, _IDAzioneIterLiquidativo, ConByte)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try


        End Function

        Public Shared Function GetRisorse(dm As DataManager, ByVal _IDAzioneIterLiquidativo As Integer?, Optional ConByte As Boolean = False) As List(Of Risorsa)
            Dim dt As DataTable
            Dim l As New List(Of Risorsa)

            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select car.IDRisorsaImmagine ")
            _StrSql.Append(" from CollegamentiAzioniIterRisorse car")
            _StrSql.Append(" Where car.IDAzioneIterLiquidativo=" & _IDAzioneIterLiquidativo.ToString)

            dt = dm.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In dt.Rows

                Dim r As Risorsa = RisorsaController.GetOggetto(dr("IDRisorsaImmagine"), ConByte)
                l.Add(r)
            Next

            Return l
        End Function

#End Region

        Public Shared Function CompilaTesto(_testo As String, _parametri As Hashtable) As String ' _azione As AzioneIterLiquidativo, _iter As IterLiquidativo, _ImportoLiquidato As ImportoLiquidato) As String

            For Each de As DictionaryEntry In _parametri
                _testo = _testo.Replace(de.Key.ToString, de.Value)
            Next


            '_testo = _testo.Replace("[DataSinistro]", _iter.Pratica.DataCreazione)
            '_testo = _testo.Replace("[DataProforma]", _iter.Proforma.DataDocumento)
            '_testo = _testo.Replace("[Targa]", _azione.Veicolo.Targa)
            '_testo = _testo.Replace("[NumeroSinistro]", " n. " & _azione.Veicolo.NumeroSinistro)
            'If _ImportoLiquidato IsNot Nothing AndAlso _ImportoLiquidato.ID.HasValue Then
            '    _testo = _testo.Replace("[ImportoResiduo]", " €. " & _iter.Proforma.ImportoTotale - If(_ImportoLiquidato.ImportoLiquidato, 0))
            'End If

            Return _testo
        End Function


        Public Shared Function InserisciSuIter(Dm As DataManager, _ProForma As Proforma, _Veicolo As Veicolo, _CodiceModello As String, _CodiceTipoAzione As String, _parametri As Hashtable, Test As Boolean, TestPEC As String, _DataScadenza As Date?) As AzioneIterLiquidativo
            Return InserisciSuIter(Dm, _ProForma, _Veicolo, _CodiceModello, _CodiceTipoAzione, _parametri, Nothing, Nothing, Test, TestPEC, _DataScadenza)
        End Function

        Public Shared Function InserisciSuIter(Dm As DataManager, _ProForma As Proforma, _Veicolo As Veicolo, _CodiceModello As String, _CodiceTipoAzione As String, DescrizioneAttività As String, Test As Boolean, TestPEC As String, _DataScadenza As Date?) As AzioneIterLiquidativo
            Return InserisciSuIter(Dm, _ProForma, _Veicolo, _CodiceModello, _CodiceTipoAzione, Nothing, Nothing, DescrizioneAttività, Test, TestPEC, _DataScadenza)
        End Function

        Public Shared Function InserisciSuIter(Dm As DataManager, _ProForma As Proforma, _Veicolo As Veicolo, _CodiceModello As String, _CodiceTipoAzione As String, _parametri As Hashtable, _Risorse As List(Of Risorsa), DescrizioneAttività As String, Test As Boolean, TestPEC As String, _DataScadenza As Date?) As AzioneIterLiquidativo

            Dim _IDDatiDocPratica As Integer
            Dim _Iter As IterLiquidativo
            Dim _IDIterLiquidativo As Object
            Dim _AzioneIter As New AzioneIterLiquidativo
            'Dim _CodiceTipoAzione As String



            _IDDatiDocPratica = Dm.ExScalarSql("SELECT TOP 1 IDDatiDocPratica FROM vistaproforme WHERE IDDatiDocumento=" & _ProForma.ID)
            _IDIterLiquidativo = Dm.ExScalarSql("SELECT TOP 1 IDIterLiquidativo FROM IterLiquidativi WHERE IDDatiDocProforma=" & _ProForma.ID & " and IDDatiDocPratica=" & _IDDatiDocPratica & " and datacancellazione is null")

            If IsNumeric(_IDIterLiquidativo) Then
                _Iter = IterLiquidativoController.getOggetto(Dm, _IDIterLiquidativo)
            Else
                _Iter = New IterLiquidativo
                _Iter.IDUtente = -1
                _Iter.Pratica = PraticaController.GetOggetto(Dm, _ProForma.IDUtente, _IDDatiDocPratica)
                _Iter.Proforma = _ProForma
                _Iter = IterLiquidativoController.Aggiorna(Dm, _Iter)
            End If

            Dim _ModelloIter As ModelloIterLiquidativo = ModelloIterLiquidativoController.getOggetto(_CodiceModello, _Iter.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)

            'Se l'assicurazione è in SOFT viene inviata una notifica tranne che per i modelli
            'MOD1 (Invio PROFORMA) e MOD6Cons (Sollecito CONSAP) e MOD6IT (Interruzione dei termini)
            If Not _CodiceTipoAzione = "scadenza" AndAlso _
                Not _CodiceModello = "MOD6IT" AndAlso _
                Not _CodiceModello = "MOD6Cons" AndAlso _
                Not _CodiceModello = "MOD1" AndAlso _
                ( _
                    ( _
                        _Veicolo.Assicurazione.GestioneSoft.HasValue _
                        AndAlso _Veicolo.Assicurazione.GestioneSoft _
                        AndAlso If(_Veicolo.Assicurazione.DataInizioSoft, _Iter.Proforma.DataDocumento) <= _Iter.Proforma.DataDocumento _
                        AndAlso (Not _Veicolo.Assicurazione.GestioneSoftInTest.HasValue OrElse Not _Veicolo.Assicurazione.GestioneSoftInTest) _
                    ) _
                    OrElse _
                    (
                        _Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing _
                        AndAlso _Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft.HasValue _
                        AndAlso _Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoft _
                         AndAlso If(_Veicolo.Assicurazione.GruppoAssicurativo.DataInizioSoft, _Iter.Proforma.DataDocumento) <= _Iter.Proforma.DataDocumento _
                        AndAlso (Not _Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest.HasValue OrElse Not _Veicolo.Assicurazione.GruppoAssicurativo.GestioneSoftInTest) _
                    )
                ) Then
                _CodiceTipoAzione = "notifica"

                If String.IsNullOrEmpty(_ModelloIter.TestoNotifica) Then
                    Return _AzioneIter
                    Exit Function
                End If
            End If

            'Forzo il sistema a mandare notifiche anche per l'invio del primo modelllo 
            'se si tratta del Gruppo Generali
            If _CodiceModello = "MOD1" _
                AndAlso _Veicolo.Assicurazione.GruppoAssicurativo IsNot Nothing _
                AndAlso _Veicolo.Assicurazione.GruppoAssicurativo.Persona.Denominazione = "GRUPPO GENERALI" Then

                _CodiceTipoAzione = "notifica"
            End If


            Dim _TipoAzione As TipoGenerico = TipoGenericoController.GetOggetto(_CodiceTipoAzione, TipoGenerico.TipiGenerici.TipoAzione)

            _AzioneIter.IDUtente = -1
            _AzioneIter.Veicolo = _Veicolo
            _AzioneIter.TipoAzione = _TipoAzione
            _AzioneIter.Attività = _ModelloIter.Attività
            _AzioneIter.Modello = _ModelloIter
            _AzioneIter.IDIterLiquidativo = _Iter.ID
            _AzioneIter.InIngresso = False

            Select Case _TipoAzione.Codice.ToLower
                Case "mailPEC".ToLower
                    _AzioneIter.IndirizzoPEC = String.Join(";", PraticaController.GetPecPratica("", _IDDatiDocPratica, _Veicolo.ID, Nothing))
                    If String.IsNullOrWhiteSpace(_AzioneIter.IndirizzoPEC) Then
                        Throw New Exception("Indirizzo pec non trovato per la pratica " & _IDDatiDocPratica)
                    End If

                    If Test Then _AzioneIter.IndirizzoPEC = TestPEC

                    _AzioneIter.OggettoPEC = _ModelloIter.OggettoPEC & " - Riferimento SA " & _Iter.Pratica.Numero & " sinistro del " & FormatDateTime(_Iter.Pratica.DataCreazione.Value, DateFormat.ShortDate) & " veicolo targa " & _AzioneIter.Veicolo.Targa
                    If _CodiceModello = "MOD1" AndAlso _Veicolo.Assicurazione.Persona.Denominazione = "LINEAR SPA" Then
                        _AzioneIter.OggettoPEC = "APERTURA " + _AzioneIter.OggettoPEC
                    End If

                    If Not String.IsNullOrWhiteSpace(_AzioneIter.Veicolo.NumeroSinistroCompleto) Then _AzioneIter.OggettoPEC += " Vs. sinistro n. " & _AzioneIter.Veicolo.NumeroSinistroCompleto
                    _AzioneIter.TestoPEC = _ModelloIter.TestoPEC
                    If _parametri IsNot Nothing Then
                        _AzioneIter.OggettoPEC = AzioneIterLiquidativoController.CompilaTesto(_AzioneIter.OggettoPEC, _parametri)
                        _AzioneIter.TestoPEC = AzioneIterLiquidativoController.CompilaTesto(_AzioneIter.TestoPEC, _parametri)
                    End If

                    If Not String.IsNullOrWhiteSpace(_ModelloIter.ChiaviAllegati) Then _AzioneIter = AzioneIterLiquidativoController.AggiungiAllegatiAzione(Dm, _Iter, _AzioneIter, _ModelloIter.ChiaviAllegati.Split(";"))
                    If _Risorse IsNot Nothing Then
                        For Each r As Risorsa In _Risorse
                            If _AzioneIter.Risorse.Find(Function(f) f.ID = r.ID) Is Nothing Then
                                Dim r1 As New Risorsa
                                r1.ID = r.ID
                                r1.NomeFile = r.NomeFile
                                r1.ByteData = r.ByteData
                                _AzioneIter.Risorse.Add(r1)
                            End If
                        Next
                    End If

                    _AzioneIter = AzioneIterLiquidativoController.Aggiorna(Dm, _AzioneIter)
                    AzioneIterLiquidativoController.InviaPEC(Dm, _Iter, _AzioneIter)
                Case "Scadenza".ToLower
                    _AzioneIter.DataScadenza = Now
                    If _DataScadenza.HasValue Then _AzioneIter.DataScadenza = _DataScadenza
                    _AzioneIter.Attività = _ModelloIter.Attività & ".<br />" & vbCrLf & _ModelloIter.TestoPEC
                    If _parametri IsNot Nothing Then _AzioneIter.Attività = AzioneIterLiquidativoController.CompilaTesto(_AzioneIter.Attività, _parametri) ' _AzioneIter, _Iter, _il)
                    _AzioneIter = AzioneIterLiquidativoController.Aggiorna(Dm, _AzioneIter)
                Case "notifica".ToLower
                    _AzioneIter.DataScadenza = Now
                    If _DataScadenza.HasValue Then _AzioneIter.DataScadenza = _DataScadenza
                    _AzioneIter.Attività = _ModelloIter.Attività & ".<br />" & vbCrLf & _ModelloIter.TestoNotifica
                    If _parametri IsNot Nothing Then _AzioneIter.Attività = AzioneIterLiquidativoController.CompilaTesto(_AzioneIter.Attività, _parametri) ' _AzioneIter, _Iter, _il)
                    If Not String.IsNullOrWhiteSpace(_ModelloIter.ChiaviAllegati) Then _AzioneIter = AzioneIterLiquidativoController.AggiungiAllegatiAzione(Dm, _Iter, _AzioneIter, _ModelloIter.ChiaviAllegati.Split(";"))

                    _AzioneIter = AzioneIterLiquidativoController.Aggiorna(Dm, _AzioneIter)
                    AzioneIterLiquidativoController.InviaNotificheLiquidareEmail(Dm, _Iter, Test, TestPEC, _AzioneIter)

                Case "attivita".ToLower

                    _AzioneIter.Attività = DescrizioneAttività
                    If _parametri IsNot Nothing Then _AzioneIter.Attività = AzioneIterLiquidativoController.CompilaTesto(_AzioneIter.Attività, _parametri) ' _AzioneIter, _Iter, _il)
                    _AzioneIter = AzioneIterLiquidativoController.Aggiorna(Dm, _AzioneIter)

            End Select

            Return _AzioneIter

        End Function

    End Class
End Namespace