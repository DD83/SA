
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Controller.Comunicazioni
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Utility
Imports System.Xml
Imports System.IO

Namespace Controller.Documenti

    Public Class TrasparenzaController


#Region "GetOggetto"
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As Trasparenza
            Dim _Trasparenza As New Trasparenza
            _Trasparenza.ModelloDocumento.Codice = Codice
            _Trasparenza = DocumentoController.getOggetto(IDUtente, IDCommittente, _Trasparenza)
            Return _Trasparenza
        End Function

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Trasparenza
            Dim _Trasparenza As New Trasparenza
            _Trasparenza.ModelloDocumento.Codice = "Trasparenza"
            _Trasparenza = DocumentoController.getOggetto(IDUtente, IDCommittente, _Trasparenza)
            Return _Trasparenza
        End Function
        Public Shared Function ListaStati(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim dt As DataTable = ModelloDocumentoController.getStati(_IdDocumento)
            Return dt
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Trasparenza
            Dim _Trasparenza As New Trasparenza
            _Trasparenza.ID = IDDatiDocumento

            _Trasparenza = DocumentoController.getOggetto(DM, _Trasparenza, IDUtente)
            _Trasparenza = GetOggetto(DM, IDUtente, _Trasparenza)
            Return _Trasparenza
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal Numero As String) As Trasparenza

            Dim _Trasparenza As New Trasparenza
            _Trasparenza.Numero = Numero
            _Trasparenza.ModelloDocumento.Codice = "Trasparenza"
            _Trasparenza = DocumentoController.getOggetto(DM, _Trasparenza, IDUtente)
            _Trasparenza = GetOggetto(DM, IDUtente, _Trasparenza)
            Return _Trasparenza
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal _Trasparenza As Trasparenza) As Trasparenza
            Dim _StrSql As New StringBuilder
            Try
                _StrSql.Append(" select TR.*,CPF.IDCollegamentoPraticaFornitore,CPF.IDMezzo,CPF.DataChiamata,CPF.DataArrivo,CPF.DataTermineLavori,CPF.IDFornitore")
                _StrSql.Append(",VF.Cognome+isnull(', '+VF.Nome,'') as Fornitore,P.Provincia as ProvinciaOperatore")
                _StrSql.Append(",VC.Comune,VI.NumeroStrada,VI.IDStrada,isnull(TR.IDTipoStrada,VI.IDTipoStrada) as IDTipoStrada,VI.TipoStrada,VI.CIRCOSCRIZIONE,VI.Codice,isnull(VI.IDProvincia,VC.IDProvincia) as IDProvincia")
                _StrSql.Append(",isnull(VI.Provincia,VC.NomeProvincia) as Provincia,isnull(VI.IDRegione,VC.IDRegione) as IDRegione,isnull(VI.Regione,VC.Regione) as Regione,TR.IDTratta,VI.DirezioneTratta")
                _StrSql.Append(",Vi.Codice as CodiceTipoStrada,ccd.Cognome as Chiamante,ccd.Telefono,tc.IDTipoChiamante,tc.TipoChiamante,P.Provincia as ProvinciaOperatore")
                _StrSql.Append(" ,CPF.CompilatoreModulo,VF.CodiceTipoFornitore as CodiceTipoChiamante,ccd.IDChiamante,ccd.IDPersona as IDPersonaChiamante,ccd.IDComune as IDComuneChiamante,ZN.Comune as ComuneChiamante,TR.PuntoGeografico.Lat as Latitudine ,TR.PuntoGeografico.Long as Longitudine,DS.Codice as CodiceStato ")
                _StrSql.Append(" ,UI.Cognome+isnull(', '+UI.Nome,'') as UtenteInserimento")
                _StrSql.Append(" ,UO.Cognome+isnull(', '+UO.Nome,'') as UtenteOperazione")
                _StrSql.Append(" ,UC.Cognome+isnull(', '+UC.Nome,'') as UtenteChiusura")
                _StrSql.Append(" ,GI.Descrizione as GravitaIncidente,ME.Meteo,FS.FondoStradale")
                _StrSql.Append(" from Trasparenza TR")
                _StrSql.Append(" INNER JOIN DatiDocumenti DD ON TR.IDDatiDocumento=DD.IDDatiDocumento")
                _StrSql.Append(" INNER JOIN DocumentiStati DS ON DD.IDStatoDocumento=DS.IDStatoDocumento")
                _StrSql.Append(" LEFT OUTER JOIN CollegamentiPraticheFornitori CPF ON TR.IDDatiDocumento=CPF.IDDatiDocPratica and CPF.Datacancellazione is null")
                _StrSql.Append(" LEFT OUTER JOIN VistaFornitori VF ON CPF.IDFornitore=VF.IDFornitore")
                _StrSql.Append(" LEFT OUTER JOIN CollegamentiChiamantiDocumenti ccd ON TR.IDDatiDocumento=ccd.IDDatiDocumento and ccd.DataCancellazione is null")
                _StrSql.Append(" LEFT OUTER JOIN TipiChiamanti tc on ccd.idTipoChiamante=tc.idTipoChiamante")
                _StrSql.Append(" LEFT OUTER JOIN Utenti u on vf.idutente=u.idutente")
                _StrSql.Append(" LEFT OUTER JOIN VistaComuni ZN ON ccd.IDComune=ZN.IDComune")
                _StrSql.Append(" LEFT OUTER JOIN VistaComuni VC ON TR.IDComune=VC.IDComune")
                _StrSql.Append(" LEFT OUTER JOIN VistaGeografia VI ON TR.IDTratta=VI.IDTratta")
                _StrSql.Append(" LEFT OUTER JOIN Province P ON TR.IDProvinciaOperatore=P.IDProvincia")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UI ON TR.IDUtenteInserimento=UI.IDUtente")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UO ON DD.IDUtenteOperazione=UO.IDUtente")
                _StrSql.Append(" LEFT OUTER JOIN Utenti UC ON TR.IDUtenteChiusura=UC.IDUtente")
                _StrSql.Append(" LEFT OUTER JOIN GravitaIncidente GI ON TR.IDGravitaIncidente=GI.IDGravitaIncidente")
                _StrSql.Append(" LEFT OUTER JOIN Metei ME ON TR.IDMeteo=ME.IDMeteo")
                _StrSql.Append(" LEFT OUTER JOIN FondiStradali FS ON TR.IDFondoStradale=FS.IDFondoStradale")
                _StrSql.Append(" Where TR.IDDatiDocumento=" & _Trasparenza.ID.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Trasparenza.GetOggetto(DT.Rows(0))
                    _Trasparenza.Operatore.GetOggetto(DT.Rows(0))
                    _Trasparenza.Operatore.Fornitore.GetOggetto(DT.Rows(0))
                    If _Trasparenza.Chiamante.ID.HasValue Then
                        If DT.Rows(0)("Chiamante") IsNot DBNull.Value Then _Trasparenza.Chiamante.Persona.Cognome = DT.Rows(0)("Chiamante")
                        If DT.Rows(0)("IDPersonaChiamante") IsNot DBNull.Value Then _Trasparenza.Chiamante.Persona.ID = DT.Rows(0)("IDPersonaChiamante")
                        _Trasparenza.Chiamante.GetOggetto(DT.Rows(0))
                    End If
                    _Trasparenza.Veicoli = VeicoloTrasparenzaController.GetVeicoliTrasparenza(DM, _Trasparenza.ID)
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Trasparenza
        End Function
#End Region

#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Trasparenza As Trasparenza) As Trasparenza
            Dim _StrSql As StringBuilder
            Try
                _Trasparenza = DocumentoController.Inserisci(DM, _Trasparenza)
                _Trasparenza.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.IndirizzoIncidente.IDComune) Then _
                _Trasparenza.IndirizzoIncidente = IndirizzoController.Aggiorna(DM, _Trasparenza.IndirizzoIncidente)
                _StrSql = New StringBuilder("Select * from Trasparenza where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Trasparenza.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Tratta.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Tratta.Longitudine) Then
                    Dim _Str As String = " UPDATE Trasparenza SET PuntoGeografico=  geography::Point(" & _Trasparenza.Tratta.Latitudine.ToString().Replace(",", ".") & ", " & _Trasparenza.Tratta.Longitudine.ToString().Replace(",", ".") & ", 4326) where IDDatiDocumento=" & _Trasparenza.ID
                    DM.ExSql(_Str)
                End If
                If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Operatore.Fornitore.ID) Then
                    _Trasparenza.Operatore.IdUtente = _Trasparenza.IDUtente
                    _Trasparenza.Operatore.IDPratica = _Trasparenza.ID
                    _Trasparenza.Operatore.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Trasparenza.Operatore = InterventoPraticaController.Aggiorna(DM, _Trasparenza.Operatore)
                End If
                If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Chiamante.TipoChiamante.ID) Then
                    _Trasparenza.Chiamante.IDUtente = _Trasparenza.IDUtente
                    _Trasparenza.Chiamante.IDDatiDocumento = _Trasparenza.ID
                    _Trasparenza.Chiamante = ChiamanteController.Aggiorna(DM, _Trasparenza.Chiamante)
                End If
                If _Trasparenza.Veicoli IsNot Nothing Then
                    For Each _VeicoloTrasparenza As VeicoloTrasparenza In _Trasparenza.Veicoli
                        _VeicoloTrasparenza.IDDatiDocumento = _Trasparenza.ID
                        _VeicoloTrasparenza.IdUtenteCreazione = _Trasparenza.IDUtente
                        _VeicoloTrasparenza.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _VeicoloTrasparenza.IdUtente = _Trasparenza.IDUtente
                        _VeicoloTrasparenza.DataOperazione = _Trasparenza.DataOperazione
                        VeicoloTrasparenzaController.Aggiorna(DM, _VeicoloTrasparenza)
                    Next

                End If
            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _Trasparenza
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Trasparenza As Trasparenza) As Trasparenza
            Dim _StrSql As StringBuilder
            If _Trasparenza.ID > 0 Then
                _Trasparenza = DocumentoController.Aggiorna(DM, _Trasparenza)
                _Trasparenza.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Trasparenza where IDDatiDocumento=" & _Trasparenza.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.IndirizzoIncidente.IDComune) Then _
                        _Trasparenza.IndirizzoIncidente = IndirizzoController.Aggiorna(DM, _Trasparenza.IndirizzoIncidente)
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Trasparenza.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                    If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Tratta.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Tratta.Longitudine) Then
                        Dim _Str As String = " UPDATE Trasparenza SET PuntoGeografico=  geography::Point(" & _Trasparenza.Tratta.Latitudine.ToString().Replace(",", ".") & ", " & _Trasparenza.Tratta.Longitudine.ToString().Replace(",", ".") & ", 4326) where IDDatiDocumento=" & _Trasparenza.ID
                        DM.ExSql(_Str)
                    End If
                    If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Operatore.Fornitore.ID) Then
                        If GestioneOgetti.NothingOrMinValue(_Trasparenza.Operatore.ID) Then
                            InterventoPraticaController.EliminaDaDocumento(DM, _Trasparenza.ID, _Trasparenza.IDUtente)
                        End If
                        _Trasparenza.Operatore.IdUtente = _Trasparenza.IDUtente
                        _Trasparenza.Operatore.IDPratica = _Trasparenza.ID
                        _Trasparenza.Operatore.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Trasparenza.Operatore = InterventoPraticaController.Aggiorna(DM, _Trasparenza.Operatore)
                    End If
                    If Not GestioneOgetti.NothingOrMinValue(_Trasparenza.Chiamante.TipoChiamante.ID) Then
                        If GestioneOgetti.NothingOrMinValue(_Trasparenza.Chiamante.ID) Then
                            ChiamanteController.EliminaDaDocumento(DM, _Trasparenza.ID, _Trasparenza.IDUtente)
                        End If
                        _Trasparenza.Chiamante.IDUtente = _Trasparenza.IDUtente
                        _Trasparenza.Chiamante.IDDatiDocumento = _Trasparenza.ID
                        _Trasparenza.Chiamante = ChiamanteController.Aggiorna(DM, _Trasparenza.Chiamante)
                    End If
                    For Each _VeicoloTrasparenza As VeicoloTrasparenza In _Trasparenza.Veicoli
                        _VeicoloTrasparenza.IDDatiDocumento = _Trasparenza.ID
                        _VeicoloTrasparenza.IdUtente = _Trasparenza.IDUtente
                        _VeicoloTrasparenza.DataOperazione = _Trasparenza.DataOperazione
                        VeicoloTrasparenzaController.Aggiorna(DM, _VeicoloTrasparenza)
                    Next
                    Dim DTAppo As DataTable = DM.GetDataTable("select * from VeicoliTrasparenza where IDDatiDocTrasparenza=" & _Trasparenza.ID)
                    For Each DRAppo As DataRow In DTAppo.Rows
                        Dim _ID As Integer = DRAppo("IDVeicoloTrasparenza")
                        If _Trasparenza.Veicoli.FindIndex(Function(Veic) Veic.ID.HasValue AndAlso Veic.ID = _ID) = -1 Then
                            DRAppo("IDUtenteCancellazione") = _Trasparenza.IDUtente
                            DRAppo("DataCancellazione") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            DRAppo("Cancellato") = 1
                        End If
                    Next
                    DM.UpdateDataTable(DTAppo, "select * from VeicoliTrasparenza where IDDatiDocTrasparenza=" & _Trasparenza.ID)
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _Trasparenza = Inserisci(DM, _Trasparenza)
            End If
            Return _Trasparenza


        End Function
        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Trasparenza As Trasparenza, ByVal _Stampa As Stampa) As Stampa

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _Trasparenza.ID)

            Dim _DS As New DataSet
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select VD.IDDatiDocumento,vd.numero,")
            _StrSql.Append(" case TC.CodiceTipoChiamante ")
            _StrSql.Append(" when '3' then")
            _StrSql.Append(" 'SCATOLA NERA '+isnull(VF.Nominativo,'')")
            _StrSql.Append(" when '4' then")
            _StrSql.Append(" 'CITTADINO'")
            _StrSql.Append(" else")
            _StrSql.Append(" VF.TipoFornitore")
            _StrSql.Append(" end as TipoChiamante,")
            _StrSql.Append(" ")
            _StrSql.Append(" case TC.CodiceTipoChiamante")
            _StrSql.Append(" when '3' then")
            _StrSql.Append(" ccd.Cognome")
            _StrSql.Append(" when '4' then")
            _StrSql.Append(" ccd.Cognome")
            _StrSql.Append(" else")
            _StrSql.Append(" VF.Nominativo")
            _StrSql.Append(" end as Chiamante, ")
            _StrSql.Append(" case TC.CodiceTipoChiamante ")
            _StrSql.Append(" when '3' then")
            _StrSql.Append(" ''")
            _StrSql.Append(" when '4' then")
            _StrSql.Append(" ''")
            _StrSql.Append(" else")
            _StrSql.Append(" isnull(VI.Indirizzo+',','')+' '+ VI.Comune +' ('+ VI.SiglaProvincia+')'")
            _StrSql.Append(" end as IndirizzoChiamante,T.DataSinistro,T.IndirizzoIncidente,VG.Comune as ComuneIncidente,VG.Sigla as ProvinciaIncidente")
            _StrSql.Append(" ,T.PertDanneggiate,T.PresenzaPedoni,T.NumeroPedoni,T.Morti,T.NumeroMorti,T.PresenzaFeriti,T.NumeroFeriti, T.PresenzaTestimoni,T.NumeroTestimoni,T.CAI")
            _StrSql.Append("  ,")
            _StrSql.Append("  case FS.FondoStradale when 'Sole' then")
            _StrSql.Append("  'Asciutto'")
            _StrSql.Append("  else")
            _StrSql.Append("  FS.FondoStradale")
            _StrSql.Append("  end as FondoStradale,M.Meteo,GI.Descrizione as GradoDanno,VD.Oggetto as Note, T.NoteGestore")
            _StrSql.Append(" from ")
            _StrSql.Append(" VistaDocumenti VD")
            _StrSql.Append(" INNER JOIN Trasparenza T ON VD.IDDatiDocumento=T.IDDatiDocumento")
            _StrSql.Append(" INNER JOIN CollegamentiChiamantiDocumenti CCD ON T.IDDatiDocumento=CCD.IDDatiDocumento AND CCD.DataCancellazione is null")
            _StrSql.Append(" INNER JOIN TipiChiamanti TC ON CCD.IDTipoChiamante=TC.IDTipoChiamante ")
            _StrSql.Append(" INNER JOIN VistaGeografia VG ON T.IDTratta=VG.IDTratta")
            _StrSql.Append(" LEFT OUTER JOIN Utenti U ON CCD.IDPersona=U.IDUtente")
            _StrSql.Append(" LEFT OUTER JOIN VistaFornitori VF ON U.IDUtente=VF.IDUtente")
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi VI ON U.IDIndirizzoResidenza=VI.IDIndirizzo")
            _StrSql.Append(" LEFT OUTER JOIN FondiStradali FS ON T.IDFondoStradale=FS.IDFondoStradale")
            _StrSql.Append(" LEFT OUTER JOIN Metei M ON T.IDMeteo=M.IDMeteo")
            _StrSql.Append(" LEFT OUTER JOIN GravitaIncidente GI ON T.IDGravitaIncidente=GI.IDGravitaIncidente")
            _StrSql.Append(" WHERE")
            _StrSql.Append(" VD.IDDatiDocumento=" & _Trasparenza.ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            _DS.Tables.Add(DT)
            _DS.Tables(0).TableName = "ModelloTrasparenza"
            _StrSql = New StringBuilder()
            _StrSql.Append(" select VT.IDDatiDocTrasparenza,VT.IDVeicoloTrasparenza, V.Targa,TV.TipoVeicolo,MAV.Marca,MV.Modello,")
            _StrSql.Append(" VA.Nominativo as Assicurazione,ED.CodiceElemento,GD.GradoDanno,vt.TrasportoCarroAttrezzi,vt.VeicoloInSosta,vt.AirBagEsplosi,vt.NumeroOccupanti from ")
            _StrSql.Append(" VeicoliTrasparenza VT")
            _StrSql.Append(" INNER JOIN Veicoli V on VT.IDVeicolo=V.IDVeicolo")
            _StrSql.Append(" LEFT OUTER JOIN VistaAssicurazioni VA ON VT.IDAssicurazione=VA.IDAssicurazione")
            _StrSql.Append(" LEFT OUTER JOIN TipiVeicoli TV ON V.IDTipoVeicolo=TV.IDTipoVeicolo")
            _StrSql.Append(" LEFT OUTER JOIN ModelliVeicoli MV ON V.IDModelloVeicolo=MV.IDModelloVeicolo")
            _StrSql.Append(" LEFT OUTER JOIN MarcheVeicoli MAV ON MV.IDMarcaVeicolo=MAV.IDMarcaVeicolo")
            _StrSql.Append(" LEFT OUTER JOIN ElementiDanneggiati ED ON VT.IDVeicoloTrasparenza=ED.IDVeicoloTrasparenza")
            _StrSql.Append(" LEFT OUTER JOIN GradiDanni GD ON ED.IDGradoDanno=GD.IDGradoDanno")
            _StrSql.Append(" WHERE")
            _StrSql.Append(" VT.IDDatiDocTrasparenza=" & _Trasparenza.ID)
            DT = DM.GetDataTable(_StrSql.ToString)
            _DS.Tables.Add(DT)
            _DS.Tables(1).TableName = "VeicoliTrasparenza"
            _Stampa.Risorsa.Chiave1 = _Trasparenza.ModelloDocumento.Committente.ID.ToString
            _Stampa.Risorsa.Chiave2 = _Trasparenza.ID.ToString
            _Stampa.Risorsa.Chiave3 = "0"
            _Stampa.Risorsa.Chiave4 = "pdf"
            _Stampa.Risorsa.Versione = 999
            Dim d As New DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)

            Return _Stampa

        End Function

        'Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Trasparenza As Trasparenza, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa)

        '    Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _Trasparenza.ID)
        '    Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaTrasparenza", _par)
        '    _DS.Tables(0).TableName = "Trasparenza_Trasparenza"
        '    _DS.Tables(1).TableName = "Trasparenza_Veicoli"

        '    For Each _Stampa As Stampa In _Stampe
        '        Dim d As New DocumentoController
        '        _Stampa.Risorsa.Chiave1 = _Trasparenza.ModelloDocumento.Committente.ID.ToString
        '        _Stampa.Risorsa.Chiave2 = _Trasparenza.ID.ToString
        '        _Stampa.Risorsa.Chiave3 = _Stampa.FileStampa
        '        _Stampa.Risorsa.Chiave4 = "pdf"
        '        _Stampa.Risorsa.Versione = 999
        '        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)
        '    Next


        '    Return _Stampe

        'End Function
#End Region


#Region "MetodiRicerca"
        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _Trasparenza As Trasparenza = TrasparenzaController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_Trasparenza.ModelloDocumento.ID)
        End Function
        Public Shared Function fillAssicurazioni(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim DT As DataTable = Nothing
            Dim DM As New DataManager
            Try
                DT = DM.GetDataTable("select ASS.Cognome+ISNULL(', '+ASS.Nome,'') AS Denominazione,ASS.Cognome+ISNULL(', '+ASS.Nome,'') AS Denominazione1 from VistaAssicurazioni ASS where Cancellato=0 order by ASS.Cognome+ISNULL(', '+ASS.Nome,'')")
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return DT
        End Function
        Public Shared Function fillTipiChiamanti(ByVal _IdDocumento As Integer, ByVal _IDUtente As Integer, ByVal _HashTable As Hashtable) As DataTable
            Dim DT As DataTable = Nothing
            Dim DM As New DataManager
            Try
                DT = DM.GetDataTable("select IDTipoChiamante,TipoChiamante from TipiChiamanti")
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return DT
        End Function
        Public Shared Function RicercaTrasparenza(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As Array
            Dim _StrSql As New StringBuilder
            Dim _StrSqlIntersect As New StringBuilder
            Dim _StrSqlWhere As New StringBuilder
            Dim _objs(3) As Object
            _StrSql.Append("select N.IDNastro as IDTracciaAttiva,NumeroTrasparenze,TR.*,CD.*,VT.* from (")
            _StrSql.Append("select ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP @@TOPRIGHE ")
            _StrSql.Append(" VD.DataDocumento,VD.Numero,VF.Cognome AS Fornitore,Mezz.Targa as TargaMezzo,CPF.DataChiamata,CPF.DataArrivo,DataSinistro,VI.Comune ,VD.IDDatiDocumento,VD.Stato,VD.IDStatoDocumento,VD.CodiceStato  ")
            _StrSql.Append(" ,TR.PresenzaFeriti,TR.NumeroFeriti,TR.PresenzaTestimoni,TR.NumeroTestimoni,TR.NumeroTestimoniRiferiti")
            _StrSql.Append(" ,TR.NumeroTestimoniVerificato,TR.PertDanneggiate,TR.PresenzaPedoni,TR.NumeroPedoni,TR.PRA,TR.DataPresaInCarico,TR.TipoSMSApp,TR.NoteGestore")
            _StrSql.Append(" ,ccd.IDChiamante,ccd.IDPersona,ccd.IDTipoChiamante,ccd.TipoChiamante,ccd.Chiamante,VI.Circoscrizione,VI.Regione,VI.Provincia,TR.DataChiusura as DataChiusura ,COUNT(TR.IDDatiDocumento) over() as NumeroTrasparenze  ,GI.Descrizione as GravitaIncidente,ME.Meteo,FS.FondoStradale,tr.CAI,Mezz.TipoMezzo")
            _StrSql.Append(" from")
            _StrSql.Append(" VistaDocumenti VD")
            _StrSql.Append(" INNER JOIN Trasparenza TR ON VD.IDDatiDocumento=TR.IDDatiDocumento")


            _StrSqlWhere.Append(" where")
            '_StrSqlWhere.Append(" VD.Cancellato=0")
            _StrSqlWhere.Append(" 1=1")
            If _HashTable.ContainsKey("FotoPresenti") Then
                _StrSqlIntersect.Append(" Select IDDatiDocumento as IDDatiDocTrasparenza from Trasparenza")
                If _HashTable("FotoPresenti") Then
                    _StrSqlIntersect.Append(" intersect")
                Else
                    _StrSqlIntersect.Append(" except")
                End If
                _StrSqlIntersect.Append(" select distinct")
                _StrSqlIntersect.Append(" IDDatiDocumento as IDDatiDocTrasparenza")
                _StrSqlIntersect.Append(" from")
                _StrSqlIntersect.Append(" CollegamentiDocumenti CD where CD.Chiave='Allegati Trasparenza' and CD.Cancellato=0")
            End If
            If _HashTable.ContainsKey("IDTipoVeicolo") Or _HashTable.ContainsKey("AirBagEsplosi") Or
                _HashTable.ContainsKey("Targa") Or _HashTable.ContainsKey("Assicurazione") Or _HashTable.ContainsKey("TrasportoCarroAttrezzi") Or
                _HashTable.ContainsKey("SIC") Or
                _HashTable.ContainsKey("IDUtenteAssicurazione") Then
                _StrSqlIntersect.Append(" intersect")
                _StrSqlIntersect.Append(" select distinct")
                _StrSqlIntersect.Append(" IDDatiDocTrasparenza")
                _StrSqlIntersect.Append(" from")
                _StrSqlIntersect.Append(" VeicoliTrasparenza vt")
                If _HashTable.ContainsKey("Targa") And Not _HashTable.ContainsKey("IDUtenteAssicurazione") Then
                    _StrSqlIntersect.Append(" INNER JOIN Veicoli VE ON VT.IDVeicolo=Ve.IDVeicolo  AND VE.Targa = '" & _HashTable("Targa").ToString & "'")
                End If

                If _HashTable.ContainsKey("Assicurazione") Then
                    _StrSqlIntersect.Append(" INNER JOIN (select IDAssicurazione from VistaAssicurazioni ASS ")
                    _StrSqlIntersect.Append("  where  ASS.Nominativo Like '%" & _HashTable("Assicurazione").ToString & "%'")
                    _StrSqlIntersect.Append("  OR  ASS.NominativoGruppo Like '%" & _HashTable("Assicurazione").ToString & "%'")
                    _StrSqlIntersect.Append("  ) ASS ON VT.IDAssicurazione=ASS.IDAssicurazione")
                ElseIf _HashTable.ContainsKey("IDUtenteAssicurazione") And Not _HashTable.ContainsKey("Targa") Then
                    _StrSqlIntersect.Append(" INNER JOIN (select ASS.IDAssicurazione from Assicurazioni ASS ")
                    _StrSqlIntersect.Append(" INNER JOIN  Assicurazioni ASSP ON (ASS.IDAssicurazionePadre=ASSP.IDAssicurazione OR ASS.IDAssicurazione=ASSP.IDAssicurazione)")
                    _StrSqlIntersect.Append(" AND  ASSP.IDUtente=" & _HashTable("IDUtenteAssicurazione").ToString)
                    _StrSqlIntersect.Append("  ) ASS ON VT.IDAssicurazione=ASS.IDAssicurazione")
                ElseIf _HashTable.ContainsKey("IDUtenteAssicurazione") And _HashTable.ContainsKey("Targa") Then
                    _StrSql.Append(" INNER JOIN VeicoliTrasparenza VT ON TR.IDDatiDocumento=VT.IDDatiDocTrasparenza    ")
                    _StrSql.Append(" INNER JOIN Veicoli VE ON VT.IDVeicolo=Ve.IDVeicolo  ")
                    _StrSql.Append(" INNER JOIN (Select VE.Targa from VeicoliTrasparenza VT")
                    _StrSql.Append(" INNER JOIN Veicoli VE ON VT.IDVeicolo=Ve.IDVeicolo  AND VE.Targa = '" & _HashTable("Targa").ToString & "'  ")
                    _StrSql.Append(" INNER JOIN Assicurazioni ASS ON VT.IDAssicurazione=ASS.IDAssicurazione  AND ASS.IDUtente=" & _HashTable("IDUtenteAssicurazione").ToString & " ) VTM ON VE.Targa=VTM.Targa")
                End If
                _StrSqlIntersect.Append(" where VT.Cancellato=0")
                If _HashTable.ContainsKey("IDTipoVeicolo") Then
                    _StrSqlIntersect.Append(" AND VT.IDTipoVeicolo=" & _HashTable("IDTipoVeicolo").ToString)
                End If
                If _HashTable.ContainsKey("AirBagEsplosi") Then
                    _StrSqlIntersect.Append(" AND VT.AirBagEsplosi=" & CBool(_HashTable("AirBagEsplosi")).ToBit)
                End If
                If _HashTable.ContainsKey("TrasportoCarroAttrezzi") Then
                    _StrSqlIntersect.Append(" AND VT.TrasportoCarroAttrezzi=" & CBool(_HashTable("TrasportoCarroAttrezzi")).ToBit)
                End If
                If _HashTable.ContainsKey("SIC") Then
                    _StrSqlIntersect.Append(" AND VT.SIC=" & CBool(_HashTable("SIC")).ToBit)
                End If
            End If

            'If _HashTable.ContainsKey("Assicurazione") Then _StrSqlIntersect.Append(" AND  UASS.Cognome+ISNULL(', '+UASS.Nome,'') Like '%" & _HashTable("Assicurazione").ToString & "%'")
            'If _HashTable.ContainsKey("Targa") Then _StrSql.Append(" AND VE.Targa like '%" & _HashTable("Targa").ToString & "%'")

            For Each Prop As String In _HashTable.Keys

                Select Case Prop.ToLower
                    Case "Numero".ToLower
                        _StrSqlWhere.Append(" AND Numero='" & _HashTable(Prop).ToString & "'")
                    Case "DataIncidenteDal".ToLower
                        _StrSqlWhere.Append(" AND  CAST(FLOOR(CAST(TR.DataSinistro AS FLOAT)) AS DATETIME) >='" & _HashTable(Prop).ToString & " 00:00:00'")

                    Case "DataIncidenteAl".ToLower
                        _StrSqlWhere.Append(" AND  CAST(FLOOR(CAST(TR.DataSinistro AS FLOAT)) AS DATETIME) <='" & _HashTable(Prop).ToString & " 23:59:59'")

                    Case "Operatore.Persona.Denominazione".ToLower
                        _StrSqlWhere.Append(" AND VF.Cognome Like '%" & _HashTable(Prop).ToString & "%'")

                    Case "Operatore.Persona.ID".ToLower
                        _StrSqlWhere.Append(" AND VF.IDUtente=" & _HashTable(Prop).ToString & "")

                    Case "IDStato".ToLower
                        _StrSqlWhere.Append(" AND VD.IDStatoDocumento=" & _HashTable(Prop).ToString)
                    Case "CodiceStatoIn".ToLower
                        _StrSqlWhere.Append(" AND VD.CodiceStato in (" & _HashTable(Prop).ToString & ")")
                    Case "Chiamante.Persona.Denominazione".ToLower
                        _StrSqlWhere.Append(" AND ccd.Chiamante like '%" & _HashTable(Prop).ToString & "%'")

                    Case "Chiamante.TipoChiamante.ID".ToLower
                        _StrSqlWhere.Append(" AND ccd.IDTipoChiamante=" & _HashTable(Prop).ToString)
                    Case "Provincia".ToLower
                        _StrSqlWhere.Append(" AND VI.Provincia='" & _HashTable(Prop).ToString & "'")
                    Case "Regione".ToLower
                        _StrSqlWhere.Append(" AND VI.Regione='" & _HashTable(Prop).ToString & "'")
                    Case "Comune".ToLower
                        _StrSqlWhere.Append(" AND VI.Comune='" & _HashTable(Prop).ToString & "'")
                    Case "Circoscrizione".ToLower
                        _StrSqlWhere.Append(" AND VI.Circoscrizione='" & _HashTable(Prop).ToString & "'")
                    Case "FeritiPresenti".ToLower
                        _StrSqlWhere.Append(" AND TR.PresenzaFeriti=" & CBool(_HashTable(Prop)).ToBit & "")
                    Case "TestimoniPresenti".ToLower
                        _StrSqlWhere.Append(" AND TR.PresenzaTestimoni=" & CBool(_HashTable(Prop)).ToBit & "")
                    Case "PedoniPresenti".ToLower
                        _StrSqlWhere.Append(" AND TR.PresenzaPedoni=" & CBool(_HashTable(Prop)).ToBit & "")
                    Case "PertDanneggiate".ToLower
                        _StrSqlWhere.Append(" AND TR.PertDanneggiate=" & CBool(_HashTable(Prop)).ToBit & "")
                    Case "CAI".ToLower
                        _StrSqlWhere.Append(" AND TR.CAI=" & CBool(_HashTable(Prop)).ToBit & "")
                    Case "PRA".ToLower
                        _StrSqlWhere.Append(" AND TR.PRA=" & CBool(_HashTable(Prop)).ToBit & "")
                    Case "IDUtenteCommerciale".ToLower
                        _StrSqlWhere.Append(" AND TR.IDTratta in (select cfz.IDTratta from CollegamentiFornitoriZone cfz inner join Fornitori f on cfz.IDFornitore=f.IDFornitore where IDUtente=" & _HashTable(Prop).ToString & ")")
                End Select
            Next
            If _StrSqlIntersect.Length > 0 Then
                Dim _Str As String = _StrSqlIntersect.ToString.Trim.TrimStart("intersect".ToArray)
                _Str = " INNER JOIN (" & _Str & " ) INTER ON VD.IDDatiDocumento=INTER.IDDatiDocTrasparenza"
                _StrSql.Append(_Str)
            End If
            _StrSql.Append(" LEFT OUTER JOIN( select ccd.IDDatiDocumento,ccd.IDChiamante,ccd.IDPersona,ccd.IDTipoChiamante,TC.TipoChiamante,ccd.Cognome as Chiamante from CollegamentiChiamantiDocumenti ccd")
            _StrSql.Append(" inner join TipiChiamanti tc on ccd.idTipoChiamante=tc.idTipoChiamante")
            _StrSql.Append("  where ccd.DataCancellazione is null) ccd ON TR.IDDatiDocumento=ccd.IDDatiDocumento")
            _StrSql.Append(" LEFT OUTER JOIN VistaGeografia VI ON TR.IDTratta=VI.IDTratta")
            _StrSql.Append("  LEFT OUTER JOIN CollegamentiPraticheFornitori CPF ON TR.IDDatiDocumento=CPF.IDDatiDocPratica and CPF.Datacancellazione is null")
            _StrSql.Append("  LEFT OUTER JOIN VistaVeicoli Mezz ON CPF.IDMezzo=Mezz.IDVeicolo and Mezz.Datacancellazione is null")
            _StrSql.Append("  LEFT OUTER JOIN VistaFornitori VF ON CPF.IDFornitore=VF.IDFornitore")
            _StrSql.Append("  LEFT OUTER JOIN GravitaIncidente GI ON TR.IDGravitaIncidente=GI.IDGravitaIncidente")
            _StrSql.Append("  LEFT OUTER JOIN Metei ME ON TR.IDMeteo=ME.IDMeteo")
            _StrSql.Append("  LEFT OUTER JOIN FondiStradali FS ON TR.IDFondoStradale=FS.IDFondoStradale")
            _StrSql.Append(_StrSqlWhere)
            If TopRighe.HasValue Then _StrSql.Append(" ORDER BY  VD.Numero desc,TR.DataSinistro desc, TR.IDDatiDocumento desc")
            _StrSql.Append(" ) TR")
            _StrSql.Append(" LEFT OUTER JOIN (")
            _StrSql.Append(" select distinct N.IDNastro,N.IDDatiDocumento ,VDN.IDDestinatario from Nastro N ")
            _StrSql.Append(" INNER JOIN VistaDestinatariNastro VDN ON N.IDNastro=VDN.IDNastro")
            _StrSql.Append(" where")
            _StrSql.Append("  N.Eseguito=0 ")
            _StrSql.Append(" AND N.Annullato=0 AND N.InVerifica=0 AND N.Inoltrata=0 AND VDN.IDDestinatario=" & If(_IDUtente.HasValue, _IDUtente, -1).ToString)
            _StrSql.Append(" )N ON TR.IDDatiDocumento=N.IDDatiDocumento ")
            _StrSql.Append(" LEFT OUTER JOIN Vista_VeicoliTrasparenza VT ON TR.IDDatiDocumento=VT.IDDatiDocTrasparenza and VT.Cancellato=0")
            _StrSql.Append(" LEFT OUTER JOIn CollegamentiDocumenti CD ON TR.IDDatiDocumento=CD.IDDatiDocumento AND CD.Chiave='Allegati Trasparenza' and CD.Cancellato=0")
            _StrSql.Append(" ORDER BY TR.Numero desc,TR.DataSinistro desc, TR.IDDatiDocumento desc")
            Return GetLista(DM, _StrSql.ToString, TopRighe)
        End Function
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String, ByVal TopRighe As Integer?) As Array
            Dim _objs(3) As Object
            Dim _ListaTrasparenza As New List(Of Trasparenza)
            Dim _Trasparenza As Trasparenza = Nothing
            Dim _StrSqlWeb As String = If(TopRighe.HasValue, _StrSql.Replace("@@TOPRIGHE".ToUpper, TopRighe.ToString), _StrSql)
            Dim DT As DataTable = DM.GetDataTable(_StrSqlWeb)
            Dim _StrSqlExcel As String = If(TopRighe.HasValue, _StrSql.Replace("TOP @@TOPRIGHE".ToUpper, ""), _StrSql).Replace("ORDER BY  VD.Numero desc,TR.DataSinistro desc, TR.IDDatiDocumento desc", "")
            _StrSqlExcel = "SELECT DISTINCT TR.*,VT.Assicurazione,VT.Targa,VT.NumeroOccupanti,VT.AirBagEsplosi,VT.TrasportoCarroAttrezzi,isnull(VTT.QtaVeicoli,0) as QtaVeicoli, DataChiusura  " & _StrSqlExcel.Substring(_StrSqlExcel.ToUpper.IndexOf(" FROM ("))
            _StrSqlExcel = _StrSqlExcel.Replace("ORDER BY TR.Numero desc,TR.DataSinistro desc, TR.IDDatiDocumento desc",
                                              "LEFT OUTER JOIN " &
                                            "(select VT.IDDatiDocTrasparenza" &
                                            ",COUNT(*) AS QtaVeicoli from Vista_VeicoliTrasparenza VT" &
                                            " WHERE " &
                                            " VT.Cancellato=0 " &
                                            " group by VT.IDDatiDocTrasparenza" &
                                            " )VTT  ON TR.IDDatiDocumento=VTT.IDDatiDocTrasparenza ORDER BY TR.Numero desc,TR.DataSinistro desc, TR.IDDatiDocumento desc")
            _objs(1) = _StrSqlExcel
            _objs(2) = If(DT.Rows.Count > 0, DT.Rows(0)("NumeroTrasparenze"), 0)
            For Each DR As DataRow In DT.Rows
                Dim IDTrasparenza As Integer = DR("IDDatiDocumento")
                If _Trasparenza Is Nothing OrElse _Trasparenza.ID <> IDTrasparenza Then
                    If _Trasparenza IsNot Nothing Then _ListaTrasparenza.Add(_Trasparenza)
                    _Trasparenza = New Trasparenza
                    _Trasparenza.GetOggetto(DR)
                    _Trasparenza.Chiamante.GetOggetto(DR)
                    _Trasparenza.Operatore.GetOggetto(DR)
                    _Trasparenza.Operatore.Fornitore.GetOggetto(DR)
                    _Trasparenza.Operatore.Fornitore.Persona.GetOggetto(DR)
                    _Trasparenza.Tratta.GetOggetto(DR)

                End If

                If DataUtility.EsisteCampoDBNonDBNull(DR, "IDVeicoloTrasparenza") Then
                    Dim Appo As Integer = DR("IDVeicoloTrasparenza")
                    If _Trasparenza.Veicoli.FindIndex(Function(_Ve) _Ve.ID.HasValue AndAlso _Ve.ID = Appo) = -1 Then
                        Dim _VeicoloTrasparenza = New VeicoloTrasparenza
                        _VeicoloTrasparenza.GetOggetto(DR)
                        _VeicoloTrasparenza.Veicolo.GetOggetto(DR)
                        _Trasparenza.Veicoli.Add(_VeicoloTrasparenza)
                    End If
                End If

                If DataUtility.EsisteCampoDBNonDBNull(DR, "IDCollegamentoDocumenti") Then
                    Dim Appo As Integer = DR("IDCollegamentoDocumenti")
                    If _Trasparenza.Fascicolo.ElementiFascicolo.FindIndex(Function(_Ele) _Ele.ID = Appo) = -1 Then
                        Dim _ElementoFascicolo = New ElementoFascicolo
                        _ElementoFascicolo.GetOggetto(DR)
                        _Trasparenza.Fascicolo.ElementiFascicolo.Add(_ElementoFascicolo)
                    End If
                End If
            Next
            If _Trasparenza IsNot Nothing Then _ListaTrasparenza.Add(_Trasparenza)
            _objs(0) = _ListaTrasparenza
            Return _objs
        End Function
        Private Shared Function GetListaNuovi(ByVal Tipo As String) As Integer
            Dim _Count As Integer = 0
            Dim _StrSql As New StringBuilder("")
            Select Case Tipo.ToUpper
                Case "ASCN".ToUpper
                    _StrSql.Append(" select N.NomeStep,* from ")
                    _StrSql.Append(" VistaNastro N")
                    _StrSql.Append(" INNER JOIN Trasparenza T ON N.IDDatiDocumento=T.IDDatiDocumento")
                    _StrSql.Append(" INNER JOIN VistaDocumenti D ON T.IDDatiDocumento=D.IDDatiDocumento")
                    _StrSql.Append(" where")
                    _StrSql.Append(" N.NomeStep='I Validazione'")
                    _StrSql.Append(" and D.Stato='Inserito da Scatola Nera'")
                    _StrSql.Append(" and n.DataPresaVisione is null")

                Case "ADW".ToUpper
                    _StrSql.Append(" select N.NomeStep,* from ")
                    _StrSql.Append(" VistaNastro N")
                    _StrSql.Append(" INNER JOIN Trasparenza T ON N.IDDatiDocumento=T.IDDatiDocumento")
                    _StrSql.Append(" INNER JOIN VistaDocumenti D ON T.IDDatiDocumento=D.IDDatiDocumento")
                    _StrSql.Append(" where")
                    _StrSql.Append(" N.NomeStep='I Validazione'")
                    _StrSql.Append(" And T.DataImportazioneDigiWrite is not null")
                    _StrSql.Append(" and ( n.DataPresaVisione is null OR T.DataImportazioneDigiWrite>n.DataPresaVisione)")
            End Select

            Dim DM As New DataManager
            Try
                _Count = DM.ExScalarSql(_StrSql.ToString)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _Count
        End Function
#End Region
#Region "Metodi Procedura"
        Private Shared Function CreaSOAPUpdateDigiWrite(ByVal _Token As String, ByVal _Trasparenza As Trasparenza) As String
            Dim _XML As New StringBuilder("")
            _XML.Append(" <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:dig=""http://www.digiwrite.it/"">")
            _XML.Append("    <soapenv:Header/>")
            _XML.Append("    <soapenv:Body>")
            _XML.Append("       <dig:TrasparenzaUpdateRequest>")
            _XML.Append("          <authorizationToken>" & _Token & "</authorizationToken>")
            _XML.Append("          <Trasparenza>")
            _XML.Append("             <Protocollo>" & _Trasparenza.Numero & "</Protocollo>")
            _XML.Append("             <TipoChiamante>" & _Trasparenza.Chiamante.TipoChiamante.DescrizioneTipo & "</TipoChiamante>")
            _XML.Append("             <DenominazioneChiamante>" & If(String.IsNullOrEmpty(_Trasparenza.Chiamante.Persona.Denominazione), "", _Trasparenza.Chiamante.Persona.Denominazione.Replace("&", "&amp;")) & "</DenominazioneChiamante>")
            _XML.Append("             <DataIncidente>" & _Trasparenza.DataIncidente.Value.ToString("yyy-MM-ddTHH:mm:ss") & "</DataIncidente>")
            _XML.Append("             <Indirizzo>" & _Trasparenza.Tratta.Indirizzo.Replace("&", "&amp;") & "</Indirizzo>")
            _XML.Append("             <Comune>" & _Trasparenza.Tratta.Comune & "</Comune>")
            _XML.Append("             <Provincia>" & _Trasparenza.Tratta.Provincia & "</Provincia>")
            _XML.Append("             <ListaVeicoliTrasparenza>")
            For Each _VeicTr As VeicoloTrasparenza In _Trasparenza.Veicoli
                _XML.Append("                <VeicoloTrasparenza>")
                _XML.Append("                   <Veicolo>")
                _XML.Append("                      <TipoMezzo>" & If(String.IsNullOrEmpty(_VeicTr.Veicolo.TipoVeicolo.DescrizioneTipo), "", _VeicTr.Veicolo.TipoVeicolo.DescrizioneTipo.Replace("&", "&amp;")) & "</TipoMezzo>")
                _XML.Append("                      <Targa>" & If(String.IsNullOrEmpty(_VeicTr.Veicolo.Targa), "", _VeicTr.Veicolo.Targa.Replace("&", "&amp;")) & "</Targa>")
                _XML.Append("                      <Assicurazione>" & If(String.IsNullOrEmpty(_VeicTr.Veicolo.Assicurazione.Persona.Denominazione), "", _VeicTr.Veicolo.Assicurazione.Persona.Denominazione.Replace("&", "&amp;")) & "</Assicurazione>")
                _XML.Append("                      <Marca>" & If(String.IsNullOrEmpty(_VeicTr.Veicolo.Marca.DescrizioneTipo), "", _VeicTr.Veicolo.Marca.DescrizioneTipo.Replace("&", "&amp;")) & "</Marca>")
                _XML.Append("                      <Modello>" & If(String.IsNullOrEmpty(_VeicTr.Veicolo.Marca.DescrizioneTipo), "", _VeicTr.Veicolo.Marca.DescrizioneTipo.Replace("&", "&amp;")) & "</Modello>")
                _XML.Append("                   </Veicolo>")
                _XML.Append("                   <ListaElementiDanneggiati>")
                For Each _ElemD As ElementoDanneggiato In _VeicTr.ElementiDanneggiati
                    _XML.Append("                      <ElementoDanneggiato>")
                    _XML.Append("                         <CodiceElemento>" & _ElemD.CodiceElemento & "</CodiceElemento>")
                    _XML.Append("                         <GradoDanno>" & _ElemD.GradoDanno.DescrizioneTipo & "</GradoDanno>")
                    _XML.Append("                      </ElementoDanneggiato>")
                Next
                _XML.Append("                   </ListaElementiDanneggiati>")
                _XML.Append("                   <TrasportoCarroattrezzi>" & _VeicTr.TrasportoCarroAttrezzi.ToString.ToLower & "</TrasportoCarroattrezzi>")
                _XML.Append("                   <VeicoloInSosta>" & _VeicTr.Veicolo.InParcheggio.ToString.ToLower & "</VeicoloInSosta>")
                _XML.Append("                   <NumeroOccupanti>" & _VeicTr.NumeroOccupanti & "</NumeroOccupanti>")
                _XML.Append("                   <NumeroOccupantiRichiesto>" & _VeicTr.NumeroOccupantiRiferiti.ToString.ToLower & "</NumeroOccupantiRichiesto>")
                _XML.Append("                   <NumeroOccupantiVerificato>" & _VeicTr.NumeroOccupantiVerificati.ToString.ToLower & "</NumeroOccupantiVerificato>")
                _XML.Append("                   <AirBagEsplosi>" & _VeicTr.AirBagEsplosi.ToString.ToLower & "</AirBagEsplosi>")
                _XML.Append("                </VeicoloTrasparenza>")
            Next
            _XML.Append("             </ListaVeicoliTrasparenza>")
            _XML.Append("             <PresenzaFeriti>" & _Trasparenza.PresenzaFeriti.ToString.ToLower & "</PresenzaFeriti>")
            _XML.Append("             <NumeroFeriti>" & _Trasparenza.NumeroFeriti & "</NumeroFeriti>")
            _XML.Append("             <PertinenzeDanneggiate>" & _Trasparenza.PertinenzeDanneggiate.ToString.ToLower & "</PertinenzeDanneggiate>")
            _XML.Append("             <PresenzaTestimoni>" & _Trasparenza.PresenzaTestimoni.ToString.ToLower & "</PresenzaTestimoni>")
            _XML.Append("             <NumeroTestimoniRichiesto>" & _Trasparenza.NumeroTestimoniRiferiti.ToString.ToLower & "</NumeroTestimoniRichiesto>")
            _XML.Append("             <NumeroTestimoniVerificato>" & _Trasparenza.NumeroTestimoniVerificato.ToString.ToLower & "</NumeroTestimoniVerificato>")
            _XML.Append("             <NumeroTestimoni>" & _Trasparenza.NumeroTestimoni & "</NumeroTestimoni>")
            _XML.Append("             <PresenzaPedoni>" & _Trasparenza.PresenzaPedoni.ToString.ToLower & "</PresenzaPedoni>")
            _XML.Append("             <NumeroPedoni>" & _Trasparenza.NumeroPedoni & "</NumeroPedoni>")
            _XML.Append("             <Note>" & _Trasparenza.Descrizione & "</Note>")
            _XML.Append("             <FondoStradale>" & _Trasparenza.FondoStradale.DescrizioneTipo & "</FondoStradale>")
            _XML.Append("             <GravitaIncidente>" & _Trasparenza.GravitaIncidente.DescrizioneTipo & "</GravitaIncidente>")
            _XML.Append("             <Meteo>" & _Trasparenza.Meteo.DescrizioneTipo & "</Meteo>")
            _XML.Append("             <Cai>" & _Trasparenza.CAI & "</Cai>")
            _XML.Append("             <PresenzaMorti>" & _Trasparenza.Morti & "</PresenzaMorti>")
            _XML.Append("             <NumeroMorti>" & _Trasparenza.NumeroMorti & "</NumeroMorti>")
            _XML.Append("          </Trasparenza>")
            _XML.Append("       </dig:TrasparenzaUpdateRequest>")
            _XML.Append("    </soapenv:Body>")
            _XML.Append(" </soapenv:Envelope>")
            Return _XML.ToString
        End Function
        Private Shared Function CreaSOAPLoginDigiWrite() As String
            Dim _XML As New StringBuilder("")
            _XML.Append(" <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:dig=""http://www.digiwrite.it/"">")
            _XML.Append("    <soapenv:Header/>")
            _XML.Append("    <soapenv:Body>")
            _XML.Append("       <dig:LoginRequest>")
            _XML.Append("          <username>test</username>")
            _XML.Append("          <password>test</password>")
            _XML.Append("       </dig:LoginRequest>")
            _XML.Append("    </soapenv:Body>")
            _XML.Append(" </soapenv:Envelope>")
            Return _XML.ToString
        End Function
        Public Shared Function GetResponseXML(ByVal HTTPReq As Net.HttpWebRequest) As XDocument

            Dim RispostaXML As New XDocument 'Xml.XmlDocument()

            Try
                Dim HTTPRes As Net.HttpWebResponse = HTTPReq.GetResponse()
                Dim path As System.IO.Stream = HTTPRes.GetResponseStream()
                Dim data As String = New StreamReader(path).ReadToEnd()
                RispostaXML = XDocument.Parse(data)
            Catch e As Net.WebException
                'HTTPRes = e.Response
                'objXML.Load(HTTPRes.GetResponseStream())
                'GetResponse = objXML.OuterXml.ToString
            End Try

            Return RispostaXML

        End Function

        Public Shared Function InvioMailAssicurazioni(ByVal dm As DataManager, ByVal IDTraccia As Integer?, ByVal IDDatiDocumento As Integer, ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Integer
            Dim _Trasparenza As Trasparenza = TrasparenzaController.GetOggetto(dm, IDUtente, IDDatiDocumento)
            Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(dm, IDUtente, IDDatiDocumento)
            Dim Elems As List(Of ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.Chiave = "Allegati Trasparenza" OrElse Ele.Chiave = "Stampa Trasparenza")
            Dim _Mess As New Messaggio()
            _Mess.IDOggettoInviante = IDTraccia
            _Mess.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.Nastro
            _Mess.Committente.ID = IDCommittente
            _Mess.Mittente.ID = IDUtente
            Dim _Spedizione As Spedizione = Nothing
            Dim Zippi As New List(Of Zip.Elemento)
            Dim _Ris As New List(Of Risorsa)

            For Each _Allegato As ElementoFascicolo In Elems
                _Allegato.Risorsa = RisorsaController.GetOggetto(_Allegato.Risorsa.Chiave1, _Allegato.Risorsa.Chiave2, _Allegato.Risorsa.Chiave3, _Allegato.Risorsa.Chiave4, True)
                If _Allegato.Risorsa IsNot Nothing AndAlso Not _Allegato.Risorsa.RisorsaGrafica _
                    AndAlso (_Allegato.Risorsa.NomeFile.Contains("ModuloDefinitivo") Or _
                 _Allegato.Risorsa.NomeFile.Contains("ModuloOriginale") Or _
                _Allegato.Risorsa.NomeFile.Contains("ModuloTrasparenza")) Then
                    _Ris.Add(_Allegato.Risorsa)
                End If
            Next
            If _Ris Is Nothing OrElse _Ris.Count = 0 Then
                Dim _Stmp As Stampa = StampaModulo(dm, _Trasparenza, "StampaTrasparenza.rdlc")
                _Ris.Add(_Stmp.Risorsa)
            End If
            For Each Veicolo As VeicoloTrasparenza In _Trasparenza.Veicoli
                Dim _Testo As New StringBuilder("")


                _Testo.AppendFormat(" In data {0:d} presso il comune di {1} in via {2} si è verificato il sinistro che ha visto coinvolto un vostro assicurato proprietario del veicolo {3} .{4}",
                                    _Trasparenza.DataIncidente, _Trasparenza.Tratta.Comune, _Trasparenza.Tratta.Indirizzo, Veicolo.Veicolo.Targa, vbCrLf)
                _Testo.Append(vbCrLf)
                _Testo.Append(" In allegato alla presente inviamo modulo PROGETTO TRASPARENZA e di seguito riportiamo il link funzionale alla visualizzazione della documentazione del sinistro in oggetto.")
                _Testo.Append(vbCrLf)
                _Testo.AppendFormat("http://2.228.12.74/saweb/default.aspx?CodFun=Turing&IdDatiDoc={0}", _Trasparenza.ID)

                Dim _ListaDestinatari As New List(Of System.Net.Mail.MailAddress)

                If Veicolo.Veicolo.Assicurazione.ID.HasValue Then
                    Dim Ass As Assicurazione = AssicurazioneController.getOggetto(dm, Veicolo.Veicolo.Assicurazione.ID)
                    If Ass.InvioMailTrasparenza AndAlso Not String.IsNullOrEmpty(Ass.EmailTrasparenza) Then
                        _Spedizione = New Spedizione(dm, "Segnalazione Documento Trasparenza Protocollo n° " & _Trasparenza.Numero, _Testo.ToString, _
                                                   Ass.Persona.Titolo.DescrizioneTipo, Ass.Persona.Denominazione, Ass.EmailTrasparenza, _Ris)
                        _Mess.Spedizioni.Add(_Spedizione)
                    End If
                End If
                If _Mess.Spedizioni.Count > 0 Then
                    _Mess = MessaggioController.Aggiorna(dm, _Mess)
                End If
            Next
            Return IDDatiDocumento
        End Function
        Public Shared Function UpdateModulo(ByVal dm As DataManager, ByVal IDTraccia As Integer?, ByVal IDDatiDocumento As Integer, ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Integer
            Dim url As String = "http://192.168.5.98/sea_pt_ws/services/sea_pt_ws"
            Dim StreamInvio As System.IO.StreamWriter = Nothing
            Dim Messaggio As New StringBuilder
            Dim _Trasparenza As Trasparenza = TrasparenzaController.GetOggetto(dm, IDUtente, IDDatiDocumento)
            Try
                Dim HTTPReq As System.Net.HttpWebRequest = CreateRHttpRequest(url)
                Dim soapEnvelopeXml As New XmlDocument()
                soapEnvelopeXml.LoadXml(CreaSOAPLoginDigiWrite().ToString)
                Dim stream As IO.Stream = HTTPReq.GetRequestStream()
                soapEnvelopeXml.Save(stream)
                Dim _RisultatoXml As XDocument = GetResponseXML(HTTPReq)
                Dim ns As XNamespace = "http://www.digiwrite.it/"
                Dim Token As XElement = _RisultatoXml.Descendants(ns + "LoginResponse").First.Element("authorizationToken")
                If Token IsNot Nothing Then
                    HTTPReq = CreateRHttpRequest(url)
                    soapEnvelopeXml = New XmlDocument()
                    Dim xmlReq As String = CreaSOAPUpdateDigiWrite(Token.Value, _Trasparenza).ToString
                    Dim DT As DataTable = dm.GetDataTable("select * from Vista_CHIAMATESOAP where 1=2")
                    Dim DRCALL As DataRow = DT.NewRow
                    DRCALL("CATEGORIA") = "UPDATE MODULO TRASPARENZA"
                    DRCALL("Protocollo") = _Trasparenza.Numero
                    DRCALL("SOAP") = xmlReq
                    DT.Rows.Add(DRCALL)
                    dm.UpdateDataTable(DT, "select * from Vista_CHIAMATESOAP where 1=2")
                    soapEnvelopeXml.LoadXml(xmlReq)
                    stream = HTTPReq.GetRequestStream()
                    soapEnvelopeXml.Save(stream)
                    _RisultatoXml = GetResponseXML(HTTPReq)
                    Dim success As XElement = _RisultatoXml.Descendants(ns + "TrasparenzaUpdateResponse").First.Element("success")
                    If success IsNot Nothing Then
                        Dim _StrSql As New StringBuilder("")
                        _StrSql.Append(" select * from ")
                        _StrSql.Append(" VistaAllegatiTrasparenzaDigiwrite")
                        _StrSql.Append(" where Numero='" & _Trasparenza.Numero & "'")
                        _StrSql.Append(" AND TipoAllegato='PDF' order by  DataInserimento desc")
                        Dim _Fascicolo As Fascicolo = FascicoloController.GetOggetto(dm, IDUtente, _Trasparenza.ID)
                        Dim DTAlle As DataTable = dm.GetDataTable(_StrSql.ToString)
                        If DTAlle.Rows.Count > 0 Then
                            Dim DR As DataRow = DTAlle.Rows(0)
                            Dim _Elem As New ElementoFascicolo
                            _Elem.Chiave = "Allegati Trasparenza"
                            _Elem.Descrizione = "ModuloDefinitivo.pdf"
                            _Elem.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            _Elem.Risorsa = New Risorsa
                            _Elem.Risorsa.ByteData = DR("FileData")
                            _Elem.Risorsa.NomeFile = "ModuloDefinitivo.pdf"
                            _Elem.IDDatiDocumento = _Trasparenza.ID
                            _Elem.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                            _Fascicolo.ElementiFascicolo.Add(_Elem)
                            FascicoloController.Aggiorna(dm, _Fascicolo)
                        End If
                    End If
                End If
            Catch ex As Exception
            Finally
                '  StreamInvio.Close()
                ' StreamInvio = Nothing
            End Try




            Return IDDatiDocumento
        End Function
        Private Shared Function CreateRHttpRequest(ByVal url As String) As System.Net.HttpWebRequest
            Dim HTTPReq As System.Net.HttpWebRequest
            HTTPReq = CType(System.Net.WebRequest.CreateDefault(New System.Uri(url)), Net.HttpWebRequest)
            HTTPReq.Headers.Add("SOAP:Action")
            HTTPReq.ContentType = "text/xml;charset=""utf-8"""
            HTTPReq.Accept = "text/xml"
            HTTPReq.Method = "POST"
            Return HTTPReq
        End Function

#End Region

        Private Shared Function StampaModulo(dm As DataManager, Documento As Trasparenza, ByVal NomeReport As String) As Stampa
            Dim _Stampa As New Stampa
            'Dim redirect As Boolean


            _Stampa.FileStampa = NomeReport
            _Stampa.Risorsa.NomeFile = "ModuloTrasparenza.pdf"
            _Stampa = TrasparenzaController.Stampa(dm, Documento, _Stampa)
            Dim ef As ElementoFascicolo
            Try
                ef = ElementoFascicoloController.getOggetto(dm, Documento.ID, "Stampa Trasparenza")
                RisorsaController.Elimina(ef.Risorsa.ID)

            Catch ex As Exception
                ef = New ElementoFascicolo
                With ef
                    .IDDatiDocumento = Documento.ID
                    .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                    .Descrizione = "Modulo Trasparenza"
                    .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                    .Chiave = "Stampa Trasparenza"
                End With
            End Try

            With ef
                .Risorsa = _Stampa.Risorsa
            End With
            ElementoFascicoloController.Aggiorna(dm, ef)
            Return _Stampa
        End Function

        Public Shared Sub PresaInCarico(ByVal DM As DataManager, ID As Integer, DataPresaInCarico As Date)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select * from Trasparenza Where IDDatiDocumento=" & ID)
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                Dim DR As DataRow = DT.Rows(0)
                DR("DataPresaInCarico") = DataPresaInCarico
                DM.UpdateDataTable(DT, _StrSql.ToString)
            Else
                Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
        End Sub

    End Class
End Namespace

