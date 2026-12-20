
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class IterLiquidativoController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDIterLiquidativo As Integer?) As IterLiquidativo
            Dim _IterLiquidativo As IterLiquidativo = Nothing
            Dim Dm As New DataManager
            Try
                _IterLiquidativo = getOggetto(Dm, IDIterLiquidativo, Nothing, Nothing)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _IterLiquidativo
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDIterLiquidativo As Integer?) As IterLiquidativo
            Return getOggetto(DM, IDIterLiquidativo, Nothing, Nothing)
        End Function


        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDIterLiquidativo As Integer?, IDDatiDocPratica As Integer?, IDDatiDocProforma As Integer?) As IterLiquidativo
            Dim _StrSql As StringBuilder
            Dim _IterLiquidativo As IterLiquidativo = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select i.* ")
                _StrSql.Append(" from IterLiquidativi i")
                _StrSql.Append(" Where 1=1")
                If IDIterLiquidativo.HasValue Then _StrSql.Append(" and i.IDIterLiquidativo=" & IDIterLiquidativo.ToString)
                If IDDatiDocPratica.HasValue Then _StrSql.Append(" and i.cancellato=0 and i.iddatidocPratica=" & IDDatiDocPratica.ToString)
                If IDDatiDocProforma.HasValue Then _StrSql.Append(" and i.cancellato=0 and i.IDDatiDocProforma=" & IDDatiDocProforma.ToString)


                '_IterLiquidativo.ID = IDIterLiquidativo
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _IterLiquidativo = New IterLiquidativo
                    Dim DR As DataRow = DT.Rows(0)
                    _IterLiquidativo.GetOggetto(DR)
                    _IterLiquidativo.Pratica = PraticaController.GetOggetto(DM, _IterLiquidativo.IDUtente, _IterLiquidativo.Pratica.ID)
                    If _IterLiquidativo.Proforma.ID.HasValue Then _IterLiquidativo.Proforma = ProFormaController.GetOggetto(DM, _IterLiquidativo.IDUtente, _IterLiquidativo.Proforma.ID)
                    _IterLiquidativo.Azioni = AzioneIterLiquidativoController.GetAzioniIterLiquidativo(DM, _IterLiquidativo.ID)
                Else
                    If IDIterLiquidativo.HasValue Then Throw New GretaEasyEccezione("IterLiquidativo non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _IterLiquidativo
        End Function
#End Region

#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _IterLiquidativo As IterLiquidativo) As IterLiquidativo
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _IterLiquidativo.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM IterLiquidativi Where IDIterLiquidativo=" & _IterLiquidativo.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _IterLiquidativo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        For Each a As AzioneIterLiquidativo In _IterLiquidativo.Azioni
                            a.IDIterLiquidativo = _IterLiquidativo.ID
                            a.IDUtente = _IterLiquidativo.IDUtente
                            a = AzioneIterLiquidativoController.Aggiorna(DM, a)
                        Next
                    End If
                Else
                    _IterLiquidativo = Inserisci(DM, _IterLiquidativo)
                End If
            End If
            Return _IterLiquidativo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _IterLiquidativo As IterLiquidativo) As Boolean

            For Each _a As AzioneIterLiquidativo In _IterLiquidativo.Azioni
                _a.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _a.IdUtenteCancellazione = _IterLiquidativo.IDUtente
            Next
            _IterLiquidativo.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _IterLiquidativo.IdUtenteCancellazione = _IterLiquidativo.IDUtente

            Aggiorna(DM, _IterLiquidativo)

            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _IterLiquidativo As IterLiquidativo) As IterLiquidativo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _IterLiquidativo.IdUtenteCreazione.HasValue Then _IterLiquidativo.IdUtenteCreazione = _IterLiquidativo.IDUtente
                If Not _IterLiquidativo.DataCreazione.HasValue Then _IterLiquidativo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM IterLiquidativi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _IterLiquidativo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _IterLiquidativo.ID = CInt(DM.ExScalarSql("select @@identity"))
                For Each a As AzioneIterLiquidativo In _IterLiquidativo.Azioni
                    a.IDIterLiquidativo = _IterLiquidativo.ID
                    a.IDUtente = _IterLiquidativo.IDUtente
                    a = AzioneIterLiquidativoController.Aggiorna(DM, a)
                Next
            End If
            Return _IterLiquidativo
        End Function

#End Region

        Public Shared Function CercaIter(ByVal IDDatiDocPratica As Integer?, ByVal IDDatiDocProforma As Integer?) As IterLiquidativo
            Dim _IterLiquidativo As New IterLiquidativo
            Dim Dm As New DataManager
            Try
                _IterLiquidativo = CercaIter(Dm, IDDatiDocPratica, IDDatiDocProforma)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _IterLiquidativo
        End Function
        Public Shared Function CercaIter(ByVal DM As DataManager, ByVal IDDatiDocPratica As Integer?, ByVal IDDatiDocProforma As Integer?) As IterLiquidativo
            Dim _StrSql As StringBuilder
            Dim _IterLiquidativo As New IterLiquidativo
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.* ")
                _StrSql.Append(" from IterLiquidativi m")
                _StrSql.Append(" Where cancellato=0 ")
                If IDDatiDocPratica.HasValue Then _StrSql.Append(" and IDDatiDocPratica=" & IDDatiDocPratica.ToString)
                If IDDatiDocProforma.HasValue Then _StrSql.Append(" and IDDatiDocProforma=" & IDDatiDocProforma.ToString)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _IterLiquidativo.GetOggetto(DR)
                    '_IterLiquidativo.Pratica = PraticaController.GetOggetto(DM, _IterLiquidativo.IDUtente, _IterLiquidativo.Pratica.ID)
                    'If _IterLiquidativo.Proforma.ID.HasValue Then _IterLiquidativo.Proforma = ProFormaController.GetOggetto(DM, _IterLiquidativo.IDUtente, _IterLiquidativo.Proforma.ID)
                    _IterLiquidativo.Azioni = AzioneIterLiquidativoController.GetAzioniIterLiquidativo(DM, _IterLiquidativo.ID)

                End If
            End If
            Return _IterLiquidativo
        End Function

        Public Shared Sub ChiudiAzioniIterAperte(dm As DataManager, _IDIterLiquidativo As Integer?, _IDAzioneIterLiquidativo As Integer?, _IDVeicolo As Integer?)

            Dim sql As New StringBuilder
            sql.Append(" update a ")
            sql.Append(" set ScadenzaChiusa=1 ")
            sql.Append(" ,IDScadenzaCollegata= " & _IDAzioneIterLiquidativo)
            sql.Append(" from AzioniIterLiquidativi a ")
            sql.Append(" inner join ModelliIterLiquidativi m on a.IDModelloIterLiquidativo=m.IDModelloIterLiquidativo and m.entrata=0 ")
            sql.Append(" where a.IDIterLiquidativo= " & _IDIterLiquidativo)
            sql.Append(" and a.IDVeicolo= " & _IDVeicolo)
            sql.Append(" and isnull(ScadenzaChiusa,0)=0 ")
            sql.Append(" and a.IDAzioneIterLiquidativo<> " & _IDAzioneIterLiquidativo)

            dm.ExSql(sql.ToString)

        End Sub

        Public Shared Function GetFascicolo(_IterLiquidativo As IterLiquidativo) As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Dim dm As New DataManager
            Dim l As New List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            Try
                dm.BeginTrans()
                l = GetFascicolo(dm, _IterLiquidativo)
                dm.CommitTrans()
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
            Return l
        End Function

        Public Shared Function GetFascicolo(dm As DataManager, _IterLiquidativo As IterLiquidativo) As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)
            'Dim dm As New DataManager
            Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
            Dim _Elementi As New List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

            _Fascicolo = FascicoloController.GetOggetto(dm, _IterLiquidativo.IDUtente, _IterLiquidativo.Proforma.ID)
            _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
            Dim _AggiornaFascicolo As Boolean = False
            Try

                Dim _Fornitore As Fornitore = FornitoreController.GetFornitori(_IterLiquidativo.Pratica.Zona.IdTratta.Value).Find(Function(f) f.TipoFornitore.Codice = "Enti" And f.Cancellato = False)
                If _Fornitore IsNot Nothing Then
                    Dim deleghe As List(Of Risorsa) = RisorsaController.GetRisorse(_Fornitore.ID, String.Empty, "DelegaFornitore", "0")
                    For Each r As Risorsa In deleghe
                        If _Elementi.Find(Function(f) f.Descrizione = "Delega incasso" And f.Risorsa.NomeFile = r.NomeFile) Is Nothing Then
                            Dim _ef As New ElementoFascicolo
                            _ef.Descrizione = "Delega incasso"
                            _ef.Risorsa = r
                            _ef.Risorsa.ID = Integer.MinValue
                            _ef.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                            _ef.Chiave = "DelegaFornitore"
                            _ef.IDDatiDocumento = _IterLiquidativo.Proforma.ID
                            'ElementoFascicoloController.SetChiavi(_ef)
                            '_ef = ElementoFascicoloController.Aggiorna(dm, _ef)

                            _Elementi.Add(_ef)
                            _AggiornaFascicolo = True

                        End If
                    Next
                End If
            Catch ex As Exception
            End Try


            If _AggiornaFascicolo Then
                _Fascicolo.ElementiFascicolo = _Elementi
                'dm.BeginTrans()
                _Fascicolo = FascicoloController.Aggiorna(dm, _Fascicolo)
                'dm.CommitTrans()
            End If

            _Fascicolo = FascicoloController.GetOggetto(dm, _IterLiquidativo.IDUtente, _IterLiquidativo.Pratica.ID)
            Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

            If _IterLiquidativo.Pratica.NascondiModuloAllaCompagnia.HasValue AndAlso _IterLiquidativo.Pratica.NascondiModuloAllaCompagnia Then
                _Elementi2.RemoveAll(Function(f) f.Chiave = "VerbaleIntegrale")
            End If
            _Elementi.AddRange(_Elementi2)
            Return _Elementi
        End Function
#Region "Soft"

        Public Shared Function getCausaliSoft(IDCausalePadre As Integer?) As DataTable
            Dim dt As DataTable = Nothing
            Dim dm As New DataManager
            Try
                dt = getCausaliSoft(dm, IDCausalePadre)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function

        Public Shared Function getCausaliSoft(ByVal DM As DataManager, IDCausalePadre As Integer?) As DataTable

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder

            _StrSql.Append("SELECT IDCausaleSoft,CausaleSoft")
            _StrSql.Append(" FROM CausaliSoft")
            If IDCausalePadre.HasValue Then
                _StrSql.Append(" where IDCausalePadre=" & IDCausalePadre)
            Else
                _StrSql.Append(" where IDCausalePadre is null")
            End If
            _StrSql.Append(" order by ordine")

            Return DM.GetDataTable(_StrSql.ToString)

        End Function

        Public Shared Function getStatiIter() As DataTable
            Dim dt As DataTable = Nothing
            Dim dm As New DataManager
            Try
                dt = getStatiIter(dm)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function

        Public Shared Function getStatiIter(ByVal DM As DataManager) As DataTable

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder

            _StrSql.Append("SELECT IDStatoIter,StatoIter")
            _StrSql.Append(" FROM StatiIter")

            _StrSql.Append(" order by StatoIter")

            Return DM.GetDataTable(_StrSql.ToString)

        End Function


        Public Shared Function getAssicurazioniUtente(IDUtente As Integer) As DataTable
            Dim dt As DataTable = Nothing
            Dim dm As New DataManager
            Try
                dt = getAssicurazioniUtente(dm, IDUtente)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function

        Public Shared Function getAssicurazioniUtente(ByVal DM As DataManager, IDUtente As Integer) As DataTable

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select distinct a.IDAssicurazione,nominativo=isnull(right('000'+convert(varchar(5),a.codiceania),3)+' - ','')+ a.nominativo ")
            _StrSql.Append(" from VistaAssicurazioni a  ")
            _StrSql.Append(" inner join CollegamentiAssicurazioniUtenti c on (a.IDAssicurazione=c.idassicurazione or a.IDAssicurazionePadre=c.idassicurazione)  ")
            _StrSql.Append(" where c.datacancellazione is null and c.idutente=" & IDUtente)
            _StrSql.Append(" order by 2 ")


            Return DM.GetDataTable(_StrSql.ToString)

        End Function


        Public Shared Function getCodiciAniaUtente(IDUtente As Integer) As DataTable
            Dim dt As DataTable = Nothing
            Dim dm As New DataManager
            Try
                dt = getCodiciAniaUtente(dm, IDUtente)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return dt
        End Function

        Public Shared Function getCodiciAniaUtente(ByVal DM As DataManager, IDUtente As Integer) As DataTable

            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)

            Dim _StrSql As New StringBuilder

            _StrSql.Append(" select distinct a.codiceAnia,codiceAniaFormattato=right('000'+convert(varchar(5),a.codiceania),3) ")
            _StrSql.Append(" from Assicurazioni a  ")
            _StrSql.Append(" inner join CollegamentiAssicurazioniUtenti c on (a.IDAssicurazione=c.idassicurazione or a.IDAssicurazionePadre=c.idassicurazione)  ")
            _StrSql.Append(" where a.codiceania is not null and c.datacancellazione is null and c.idutente=" & IDUtente)
            _StrSql.Append(" order by a.codiceania ")


            Return DM.GetDataTable(_StrSql.ToString)

        End Function

#End Region

    End Class
End Namespace