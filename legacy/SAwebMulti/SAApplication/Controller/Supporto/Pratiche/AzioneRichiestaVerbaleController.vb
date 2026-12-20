
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.AzioneRichiestaVerbale
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Controller.Supporto.Pratica

    Public Class AzioneRichiestaVerbaleController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDAzioneRichiestaVerbale As Integer?) As AzioneRichiestaVerbale
            Dim _AzioneRichiestaVerbale As AzioneRichiestaVerbale = Nothing
            Dim Dm As New DataManager
            Try
                _AzioneRichiestaVerbale = getOggetto(Dm, IDAzioneRichiestaVerbale)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _AzioneRichiestaVerbale
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDAzioneRichiestaVerbale As Integer?) As AzioneRichiestaVerbale
            Dim _StrSql As StringBuilder
            Dim _AzioneRichiestaVerbale As AzioneRichiestaVerbale = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.*,ui.cognome+isnull(' '+ui.nome,'') as UtenteInserimento ")
                '_StrSql.Append(" ,ScadenzaChiusa=(select 1 from AzioniRichiesteVerbali where chiudiscadenza=1 and cancellato=0 and IDScadenzaCollegata=a.IDAzioneRichiestaVerbale)")
                _StrSql.Append(" from AzioniRichiesteVerbali m")
                _StrSql.Append(" inner join utenti ui on m.idutenteInserimento=ui.idutente")
                _StrSql.Append(" Where IDAzioneRichiestaVerbale=" & IDAzioneRichiestaVerbale.ToString)

                _AzioneRichiestaVerbale = New AzioneRichiestaVerbale
                _AzioneRichiestaVerbale.ID = IDAzioneRichiestaVerbale
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _AzioneRichiestaVerbale.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("AzioneRichiestaVerbale non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _AzioneRichiestaVerbale
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AzioneRichiestaVerbale As AzioneRichiestaVerbale) As AzioneRichiestaVerbale
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _AzioneRichiestaVerbale.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM AzioniRichiesteVerbali Where IDAzioneRichiestaVerbale=" & _AzioneRichiestaVerbale.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _AzioneRichiestaVerbale.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _AzioneRichiestaVerbale = Inserisci(DM, _AzioneRichiestaVerbale)
                End If
            End If
            Return _AzioneRichiestaVerbale
        End Function


        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _AzioneRichiestaVerbale As AzioneRichiestaVerbale) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _AzioneRichiestaVerbale As AzioneRichiestaVerbale) As AzioneRichiestaVerbale
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _AzioneRichiestaVerbale.IdUtenteCreazione.HasValue Then _AzioneRichiestaVerbale.IdUtenteCreazione = _AzioneRichiestaVerbale.IDUtente
                If Not _AzioneRichiestaVerbale.DataCreazione.HasValue Then _AzioneRichiestaVerbale.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM AzioniRichiesteVerbali Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AzioneRichiestaVerbale.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _AzioneRichiestaVerbale.ID = CInt(DM.ExScalarSql("select @@identity"))

                InserisciRisorse(DM, _AzioneRichiestaVerbale)
            End If
            Return _AzioneRichiestaVerbale
        End Function

        Public Shared Sub InserisciRisorse(ByVal DM As DataManager, ByVal _AzioneRichiestaVerbale As AzioneRichiestaVerbale)
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                For Each r As Risorsa In _AzioneRichiestaVerbale.Risorse

                    r = RisorsaController.Aggiorna(r, False)

                    If r.ID.HasValue Then
                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiAzionRichiesteVerbaliRisorse Where 1=2")

                        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                        Dim DR As DataRow = DT.NewRow
                        DR("IDAzioneRichiestaVerbale") = _AzioneRichiestaVerbale.ID
                        DR("IDRisorsaImmagine") = r.ID
                        DT.Rows.Add(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                Next
            End If

        End Sub
 
        'Public Shared Function AggiungiAllegatiAzione(_IterLiquidativo As IterLiquidativo, _Azione As AzioneRichiestaVerbale, _Chiavi() As String) As AzioneRichiestaVerbale

        '    Dim dm As New DataManager
        '    Try
        '        Return AggiungiAllegatiAzione(dm, _IterLiquidativo, _Azione, _Chiavi)
        '    Catch ex As Exception
        '        Throw ex
        '    Finally
        '        dm.Dispose()
        '    End Try

        'End Function

        'Public Shared Function AggiungiAllegatiAzione(dm As DataManager, _IterLiquidativo As IterLiquidativo, _Azione As AzioneRichiestaVerbale, _Chiavi() As String) As AzioneRichiestaVerbale

        '    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = IterLiquidativoController.GetFascicolo(dm, _IterLiquidativo)

        '    For Each _Chiave As String In _Chiavi
        '        Select Case _Chiave.ToLower
        '            Case "DocAD".ToLower
        '                'recupero la scansione del documento di Scognamiglio dai file collegati al fornitore Sicurezza e Ambiente
        '                Dim _r As New Risorsa
        '                _r = RisorsaController.GetOggetto("964", "", "FileFornitore", "0")
        '                If _r IsNot Nothing Then _Azione.Risorse.Add(_r)

        '            Case "Foto".ToLower
        '                For Each _el As ElementoFascicolo In _Elementi.FindAll(Function(f) f.Evidenza.HasValue AndAlso f.Evidenza AndAlso f.Risorsa.ID.HasValue)
        '                    If _Azione.Risorse.Find(Function(f) f.ID.HasValue AndAlso f.ID = _el.Risorsa.ID) Is Nothing Then
        '                        Dim _r As New Risorsa
        '                        _r = RisorsaController.GetOggetto(_el.Risorsa.ID)
        '                        If _r.RisorsaGrafica Then
        '                            _r = RisorsaController.RidimensionaRisorsa(_r, 600, 600)
        '                            _Azione.Risorse.Add(_r)
        '                        End If
        '                    End If
        '                Next
        '            Case Else
        '                For Each _el As ElementoFascicolo In _Elementi.FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso Not String.IsNullOrWhiteSpace(f.Chiave) AndAlso f.Chiave.ToLower = _Chiave.ToLower AndAlso f.Risorsa.ID.HasValue)
        '                    If _Azione.Risorse.Find(Function(f) f.ID = _el.Risorsa.ID) Is Nothing Then _Azione.Risorse.Add(_el.Risorsa)
        '                Next
        '        End Select
        '    Next
        '    Return _Azione
        'End Function

#End Region


#Region "Lista"
        Public Shared Function getCausaliRichiesteVerbali(IDCausalePadre As Integer?) As DataTable
            Dim dt As DataTable = Nothing
            Dim dm As New DataManager
            Try
                dt = getCausaliRichiesteVerbali(dm, IDCausalePadre)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function

        Public Shared Function getCausaliRichiesteVerbali(ByVal DM As DataManager, IDCausalePadre As Integer?) As DataTable

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder

            _StrSql.Append("SELECT IDCausaleRichiestaVerbale,CausaleRichiestaVerbale")
            _StrSql.Append(" FROM CausaliRichiesteVerbali")
            If IDCausalePadre.HasValue Then
                _StrSql.Append(" where IDCausalePadre=" & IDCausalePadre)
            Else
                _StrSql.Append(" where IDCausalePadre is null")
            End If
            _StrSql.Append(" order by ordine")

            Return DM.GetDataTable(_StrSql.ToString)

        End Function


        Public Shared Function GetAzioni(ByVal _IDDatiDocPratica As Integer?) As List(Of AzioneRichiestaVerbale)
            Dim Dm As New DataManager
            Dim _List As List(Of AzioneRichiestaVerbale) = Nothing
            Try
                _List = AzioneRichiestaVerbaleController.GetAzioni(Dm, _IDDatiDocPratica)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function

        Public Shared Function GetAzioni(ByVal Dm As DataManager, ByVal _IDDatiDocPratica As Integer?) As List(Of AzioneRichiestaVerbale)

            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select a.*,t.*,ui.cognome+isnull(' '+ui.nome,'') as UtenteInserimento ")
            '_StrSql.Append(" ,ScadenzaChiusa=(select top 1 1 from AzioniRichiesteVerbali where chiudiscadenza=1 and cancellato=0 and IDScadenzaCollegata=a.IDAzioneRichiestaVerbale)")
            _StrSql.Append(" from AzioniRichiesteVerbali a")
            _StrSql.Append(" inner join TipiAzioni t on a.IDTipoAzione=t.IDTipoAzione")
            _StrSql.Append(" inner join utenti ui on a.idutenteInserimento=ui.idutente")

            _StrSql.Append(" Where a.cancellato=0 and a.IDDatiDocPratica=" & _IDDatiDocPratica.ToString)
            _StrSql.Append(" order by a.datainserimento desc")
            Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString)

            Return AzioneRichiestaVerbaleController.GetLista(Dm, dt, True)
        End Function


        Private Shared Function GetLista(dm As DataManager, ByVal dt As DataTable, CaricaRisorse As Boolean?) As List(Of AzioneRichiestaVerbale)
            Dim _AzioniRichiesteVerbali As New List(Of AzioneRichiestaVerbale)
            Dim _AzioneRichiestaVerbale As AzioneRichiestaVerbale

            For Each DR As DataRow In dt.Rows
                _AzioneRichiestaVerbale = New AzioneRichiestaVerbale
                _AzioneRichiestaVerbale.GetOggetto(DR)

                If CaricaRisorse Then _AzioneRichiestaVerbale.Risorse = GetRisorse(dm, _AzioneRichiestaVerbale.ID)

                _AzioniRichiesteVerbali.Add(_AzioneRichiestaVerbale)
            Next

            Return _AzioniRichiesteVerbali
        End Function

        Public Shared Function GetRisorse(ByVal _IDAzioneRichiestaVerbale As Integer?, Optional ConByte As Boolean = False) As List(Of Risorsa)

            Dim dm As New DataManager
            Try
                Return GetRisorse(dm, _IDAzioneRichiestaVerbale, ConByte)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try


        End Function

        Public Shared Function GetRisorse(dm As DataManager, ByVal _IDAzioneRichiestaVerbale As Integer?, Optional ConByte As Boolean = False) As List(Of Risorsa)
            Dim dt As DataTable
            Dim l As New List(Of Risorsa)

            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select car.IDRisorsaImmagine ")
            _StrSql.Append(" from CollegamentiAzionRichiesteVerbaliRisorse car")
            _StrSql.Append(" Where car.IDAzioneRichiestaVerbale=" & _IDAzioneRichiestaVerbale.ToString)

            dt = dm.GetDataTable(_StrSql.ToString)

            For Each dr As DataRow In dt.Rows

                Dim r As Risorsa = RisorsaController.GetOggetto(dr("IDRisorsaImmagine"), ConByte)
                l.Add(r)
            Next

            Return l
        End Function

        Public Shared Function GetFascicolo(_pratica As SAApplication.Oggetti.Documenti.Pratica) As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Dim dm As New DataManager
            Dim l As New List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Try
                l = GetFascicolo(dm, _pratica)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Return l
        End Function

        Public Shared Function GetFascicolo(dm As DataManager, _pratica As SAApplication.Oggetti.Documenti.Pratica) As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
            _Fascicolo = FascicoloController.GetOggetto(dm, _pratica.IDUtente, _pratica.ID)
            Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

            '_Elementi.AddRange(_Elementi2)

            'Aggiungo le richieste effattuate


            Return _Elementi
        End Function

#End Region

    End Class
End Namespace
