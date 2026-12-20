Imports System.Text
Imports SAApplication.Eccezioni
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports SAApplication.Oggetti.Documenti.Componenti
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Fornitore
        Inherits OggettoAnagrafica

        Public Sub New()
            Me.Persona = New Persona
            Me.TipoFornitore = New TipoGenerico
            Me.Veicoli = New List(Of Veicolo)
            Me.Acconti = New List(Of Acconto)
            Me.DelegheIncasso = New List(Of DelegaIncasso)
            Me.Contratti = New List(Of ContrattoFornitore)
            Me.ServiziAggiuntivi = New List(Of ServizioAggiuntivo)
            Me.DocumentazioniAggiuntive = New List(Of DocumentazioneAggiuntiva)
            Me.TipoConvenzione = New TipoGenerico
            Me.ListaPenne = New List(Of PennaFornitore)
            Me.Allegati = New List(Of Risorsa)
            Me.AllegatiDeleghe = New List(Of Risorsa)
            Me.ContrattiConvenzione = New List(Of Risorsa)
            Me.Dotazioni = New List(Of Dotazione)

            Me.Richiami = New List(Of RichiamoFornitore)
            Me.Rateizzazioni = New List(Of RateizzazioneFornitore)
            Me.Liquidatori = New List(Of Liquidatore)
            Me.TipoAgenzia = New TipoGenerico
            Me.RegimeFiscale = New TipoGenerico
            Me.FrequenzaCompensi = New TipoGenerico



        End Sub
        Public Sub New(ByVal Tipo As TipoGenerico)
            MyClass.New()
            Me.TipoFornitore = Tipo
        End Sub

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("Tipo Fornitore", "IDTipoFornitore", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Utente", "IDUtente", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Inizio Attività", "DataInizioAttività", "DataBreve", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Fine Attività", "DataFineAttività", "DataBreve", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Numero Iscrizione REA", "NumeroIscrizioneREA", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Numero Iscrizione CC", "NumeroIscrizioneCC", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Codici Ateco", "CodiciAteco", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Numero Iscrizione Albo", "NumeroIscrizioneAlbo", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Scadenza Iscrizione Albo", "DataScadenzaIscrizioneAlbo", "DataBreve", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Note", "Note", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("IBAN", "IBAN", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Abilitato", "Abilitato", "Boolean", "SAControl.Controlli.GeCheckBox", Nothing, False, True))

                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "IDTipoFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoFornitore", "IDTipoFornitore")
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "CodiceTipoFornitore", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.TipoFornitore, _dr, "TipoFornitore", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "Fornitore", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Utente", "Utente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizioAttività", "DataInizioAttività")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFineAttività", "DataFineAttività")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroIscrizioneREA", "NumeroIscrizioneREA")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroIscrizioneCC", "NumeroIscrizioneCC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiciAteco", "CodiciAteco")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroIscrizioneAlbo", "NumeroIscrizioneAlbo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenzaIscrizioneAlbo", "DataScadenzaIscrizioneAlbo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IBAN", "IBAN")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Abilitato", "Abilitato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Trasparenza", "Trasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NonOperativo", "NonOperativo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteSalaOperativa", "NoteSalaOperativa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Email", "Email")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telefono", "Telefono")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fax", "Fax")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cellulare", "Cellulare")
            'Queste proprietà servono solo per la ricerca nell'anagrafica dei CLO
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telaio", "Telaio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GPSAttivo", "GPSAttivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroSerialeGPS", "NumeroSerialeGPS")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadConvenzione", "DataScadConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataProssimaScadenzaConvenzione", "DataProssimaScadenzaConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CreditoDiServizio", "CreditoDiServizio")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "Buche", "Buche")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "DM460", "DM460")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoIntervento", "IDTipoIntervento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoIntervento", "TipoIntervento")
            DataUtility.PutCampoDBInProprieta(Me.VeicoloPratica, _dr, "IDVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.VeicoloPratica, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoIntervento", "IDTipoIntervento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoIntervento", "TipoIntervento")
            DataUtility.PutCampoDBInProprieta(Me.ZonaPredefinita, _dr, "IDComune", "IDComune")
            DataUtility.PutCampoDBInProprieta(Me.ZonaPredefinita, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataConvenzione", "DataConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DurataConvenzione", "DurataConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FirmatarioConvenzione", "FirmatarioConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RuoloFirmatarioConvenzione", "RuoloFirmatarioConvenzione")
            DataUtility.PutCampoDBInProprieta(Me.TipoConvenzione, _dr, "IDTipoConvenzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoConvenzione, _dr, "TipoConvenzione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRinnovo", "DataRinnovo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Rinnovo", "Rinnovo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DocumentazioneAggiuntiva", "DocumentazioneAggiuntivaAttiva")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DelegaIncasso", "DelegaIncassoAttiva")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ServizioAggiuntivo", "ServizioAggiuntivoAttivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InvioRiepilogo", "Riepilogo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDComando", "IDComando")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "CartellaFTP", "CartellaFTP")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CIG", "CIG")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Bonifica", "Bonifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Infrastruttura", "Infrastruttura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Consip", "Consip")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "Consip", "Consip")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IntestazioneCC", "IntestazioneCC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceFiscaleCC", "CodiceFiscaleCC")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataPrimaRata", "DataPrimaRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataUltimaRata", "DataUltimaRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroRate", "NumeroRate")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoTotale", "ImportoTotale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoRata", "ImportoRata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AllineamentoRidInviato", "AllineamentoRidInviato")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "BonusAutoattivazioni", "BonusAutoattivazioni")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "BonusAutoattivazioniDal", "BonusAutoattivazioniDal")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "BonusAutoattivazioniAl", "BonusAutoattivazioniAl")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTariffario", "IDTariffario")
            DataUtility.PutCampoDBInProprieta(Me.TipoAgenzia, _dr, "IdTipoAgenzia", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdFornitoreCollegato", "IdFornitoreCollegato")

            DataUtility.PutCampoDBInProprieta(Me.RegimeFiscale, _dr, "IdTipoRegimeFiscale", "ID")
            DataUtility.PutCampoDBInProprieta(Me.FrequenzaCompensi, _dr, "IdFrequenzaCompensi", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EnteCS", "EnteCS")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RichiestaVerbali", "RichiestaVerbali")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoFornitore, _dr, "IDTipoFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoFornitore, _dr, "CodiceTipoFornitore", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoFornitore, _dr, "TipoFornitore", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Utente", "Utente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizioAttività", "DataInizioAttività")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFineAttività", "DataFineAttività")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroIscrizioneREA", "NumeroIscrizioneREA")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroIscrizioneCC", "NumeroIscrizioneCC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiciAteco", "CodiciAteco")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroIscrizioneAlbo", "NumeroIscrizioneAlbo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenzaIscrizioneAlbo", "DataScadenzaIscrizioneAlbo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IBAN", "IBAN")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Abilitato", "Abilitato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Trasparenza", "Trasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NonOperativo", "NonOperativo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteSalaOperativa", "NoteSalaOperativa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Email", "Email")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telefono", "Telefono")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fax", "Fax")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cellulare", "Cellulare")

            'Queste proprietà servono solo per la ricerca nell'anagrafica dei CLO
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Targa", "Targa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telaio", "Telaio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GPSAttivo", "GPSAttivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroSerialeGPS", "NumeroSerialeGPS")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadConvenzione", "DataScadConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataProssimaScadenzaConvenzione", "DataProssimaScadenzaConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CreditoDiServizio", "CreditoDiServizio")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Buche", "Buche")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DM460", "DM460")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoIntervento", "IDTipoIntervento")
            _dr = DataUtility.PutProprietaInCampoDB(Me.VeicoloPratica, _dr, "IDVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.ZonaPredefinita, _dr, "IDComune", "IDComune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataConvenzione", "DataConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DurataConvenzione", "DurataConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FirmatarioConvenzione", "FirmatarioConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RuoloFirmatarioConvenzione", "RuoloFirmatarioConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoConvenzione, _dr, "IDTipoConvenzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRinnovo", "DataRinnovo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Rinnovo", "Rinnovo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InvioRiepilogo", "Riepilogo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDComando", "IDComando")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CartellaFTP", "CartellaFTP")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CIG", "CIG")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Bonifica", "Bonifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Infrastruttura", "Infrastruttura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Consip", "Consip")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IntestazioneCC", "IntestazioneCC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceFiscaleCC", "CodiceFiscaleCC")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataPrimaRata", "DataPrimaRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataUltimaRata", "DataUltimaRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroRate", "NumeroRate")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoTotale", "ImportoTotale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoRata", "ImportoRata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AllineamentoRidInviato", "AllineamentoRidInviato")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BonusAutoattivazioni", "BonusAutoattivazioni")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BonusAutoattivazioniDal", "BonusAutoattivazioniDal")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BonusAutoattivazioniAl", "BonusAutoattivazioniAl")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTariffario", "IDTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAgenzia, _dr, "IdTipoAgenzia", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdFornitoreCollegato", "IdFornitoreCollegato")

            _dr = DataUtility.PutProprietaInCampoDB(Me.RegimeFiscale, _dr, "IdTipoRegimeFiscale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.FrequenzaCompensi, _dr, "IdFrequenzaCompensi", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EnteCS", "EnteCS")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RichiestaVerbali", "RichiestaVerbali")

            Return _dr
        End Function

#End Region

#Region "Property"
        Public Property ListaPenne As List(Of PennaFornitore)
        Public Property Riepilogo As Boolean?
        Public Property IDComando As Integer?
        Public Property Allegati As List(Of Risorsa)
        Public Property AllegatiDeleghe As List(Of Risorsa)
        Public Property ContrattiConvenzione As List(Of Risorsa)
        Public Property InidirizziOperativi As List(Of Indirizzo)
        Public Property CIG() As String
        Public Property CartellaFTP As String
        Public Property DocumentazioneAggiuntivaAttiva() As String
        Public Property DelegaIncassoAttiva() As String
        Public Property ServizioAggiuntivoAttivo() As String
        Public Property Rinnovo() As Boolean?
        Public Property DataRinnovo() As Date?
        Public Property DocumentazioniAggiuntive() As List(Of DocumentazioneAggiuntiva)
        Public Property DelegheIncasso() As List(Of DelegaIncasso)
        Public Property Contratti() As List(Of ContrattoFornitore)

        Public Property Richiami() As List(Of RichiamoFornitore)
        Public Property Rateizzazioni() As List(Of RateizzazioneFornitore)
        Public Property Liquidatori() As List(Of Liquidatore)


        Public Property ServiziAggiuntivi() As List(Of ServizioAggiuntivo)
        Public Property RuoloFirmatarioConvenzione() As String
        Public Property FirmatarioConvenzione() As String
        Public Property DurataConvenzione() As Integer?
        Public Property DataConvenzione() As Date?
        Public Property TipoConvenzione() As TipoGenerico
        Public Property Trasparenza As Boolean?
        Public Property NonOperativo As Boolean?
        Public Property BonusAutoattivazioni As Boolean?
        Public Property BonusAutoattivazioniDal As Date?

        Public Property BonusAutoattivazioniAl As Date?

        Public Property TipoAgenzia As TipoGenerico
        Public Property IdFornitoreCollegato As Integer?
        Public Property RegimeFiscale As TipoGenerico
        Public Property FrequenzaCompensi As TipoGenerico

        Private _ZonaPredefinita As New Zona
        Public Property ZonaPredefinita() As Zona
            Get
                If Zone IsNot Nothing AndAlso Zone.Count > 0 Then _ZonaPredefinita = _Zone(0)
                Return _ZonaPredefinita
            End Get
            Set(ByVal Value As Zona)
                If Zone.Count = 0 Then
                    _ZonaPredefinita = New Zona
                    _ZonaPredefinita = Value
                    Zone.Add(_ZonaPredefinita)
                Else
                    Zone(0) = Value
                End If
            End Set
        End Property
        Public Property VeicoloPratica() As Veicolo
        Public Property TipoIntervento() As String
        Public Property IDTipoIntervento() As Integer?
        Public Property DM460() As Boolean?
        Public Property Buche() As Boolean?
        Public Property CreditoDiServizio() As Boolean?
        Public Property DataScadConvenzione() As Date?
        Public Property DataProssimaScadenzaConvenzione() As Date?
        Public Property Acconti() As List(Of Acconto)
        Public Property Email() As String
        Public Property Telefono() As String
        Public Property Fax() As String
        Public Property Cellulare() As String
        Public Property Materiali() As List(Of Materiale)
        Public Property EnteCS As String


        <UIHint("SAControl.Controlli.GeHidden", "SAControl.Controlli.GeTextBox")> _
        <DisplayName("Tipo")> _
        <DefaultValue(False)> _
        <Category("Nessuno")> _
        Public Property IDTipoFornitore() As Integer?
        Public Property NoteSalaOperativa() As String
        Public Property IDCollegamentoPraticaFornitore() As Integer?
        Public Property IDPratica() As Integer?
        Public Property Persona() As Persona
        Private _Zone As New List(Of Zona)
        Public Property Zone() As List(Of Zona)
            Get
                Return _Zone
            End Get
            Set(ByVal Value As List(Of Zona))
                _Zone = Value
            End Set
        End Property
        Public Property Dotazioni() As List(Of Dotazione)
        Public Property Veicoli() As List(Of Veicolo)
        Public Property TipoFornitore() As TipoGenerico
        Public Property DataInizioAttività() As Date?
        Public Property DataFineAttività() As Date?
        Public Property NumeroIscrizioneREA() As Integer?
        Public Property NumeroIscrizioneCC() As Integer?
        Public Property CodiciAteco() As Integer?
        Public Property NumeroIscrizioneAlbo() As String
        Public Property DataScadenzaIscrizioneAlbo() As Date?
        Public Property Note() As String
        Public Property IBAN() As String
        Public ReadOnly Property CodicePaese() As String
            Get
                Return IBAN.Substring(0, 2).PadLeft(2, " ")
            End Get
        End Property
        Public ReadOnly Property CheckDigitBanca() As String
            Get
                Return IBAN.Substring(2, 2).PadLeft(2, " ")
            End Get
        End Property

        Public ReadOnly Property CIN() As String
            Get
                Return IBAN.Substring(4, 1).PadLeft(1, " ")
            End Get
        End Property
        Public ReadOnly Property ABI() As String
            Get
                Return IBAN.Substring(5, 5).PadLeft(5, " ")
            End Get
        End Property

        Public ReadOnly Property CAB() As String
            Get
                Return IBAN.Substring(10, 5).PadLeft(5, " ")
            End Get
        End Property

        Public ReadOnly Property ContoCorrente() As String
            Get
                Return IBAN.Substring(15, 12).PadLeft(12, " ")
            End Get
        End Property
        Public ReadOnly Property Denominazione() As String
            Get
                If Me.Persona IsNot Nothing Then
                    Return Me.Persona.Denominazione
                Else
                    Return String.Empty
                End If
            End Get
        End Property


        <UIHint("SAControl.Controlli.GeCheckBox")> _
        <DisplayName("Abilitato")> _
        <Category("Nessuno")> _
        Public Property Abilitato() As Boolean?

        'Queste proprietà servono solo per la ricerca nell'anagrafica dei CLO
        Public Property Targa() As String
        Public Property Telaio() As String
        Public Property NumeroSerialeGPS() As String
        Public Property GPSAttivo() As Boolean?
        Public Property CancellaCollegamentoPraticaFornitore() As Boolean
        Public Property Bonifica As Boolean
        Public Property Infrastruttura As Boolean
        Public Property CONSIP As Boolean?

        Public Property IntestazioneCC As String
        Public Property CodiceFiscaleCC As String

        'Public Property DataPrimaRata As Date?
        'Public Property DataUltimaRata As Date?
        'Public Property NumeroRate As Integer?
        'Public Property ImportoTotale As Decimal?
        'Public Property ImportoRata As Decimal?
        'Public Property AllineamentoRidInviato As Boolean?

        Public Property IDTariffario As Integer?
        Public Property Tariffari As New List(Of Tariffario)

        Public ReadOnly Property StringaMatricoleVeicoli() As String
            Get
                Dim _Stringa As String = ""
                For Each _Vec As Veicolo In Me.Veicoli
                    If Not String.IsNullOrEmpty(_Vec.MatricolaDotazione) Then
                        _Stringa += _Vec.MatricolaDotazione & ";"
                    End If

                Next
                If Not String.IsNullOrEmpty(_Stringa) Then _Stringa = _Stringa.TrimEnd(";")
                Return _Stringa
            End Get

        End Property
        Public ReadOnly Property StringaDocumentazioneAggiuntiva() As String
            Get
                Dim _Stringa As String = ""
                For Each _Doc In Me.DocumentazioniAggiuntive
                    _Stringa += _Doc.DocumentazioneAggiuntiva.DescrizioneTipo & ";"
                Next
                If Not String.IsNullOrEmpty(_Stringa) Then _Stringa = _Stringa.TrimEnd(";")
                Return _Stringa
            End Get

        End Property
        Public ReadOnly Property StringaDelegaIncasso() As String
            Get
                Dim _Stringa As String = ""
                For Each _Doc In Me.DelegheIncasso
                    _Stringa += _Doc.Delega.DescrizioneTipo & ";"
                Next
                If Not String.IsNullOrEmpty(_Stringa) Then _Stringa = _Stringa.TrimEnd(";")
                Return _Stringa
            End Get

        End Property
        Public ReadOnly Property StringaServizioAggiuntivo() As String
            Get
                Dim _Stringa As String = ""
                For Each _Doc In Me.ServiziAggiuntivi
                    _Stringa += _Doc.Servizio.DescrizioneTipo & ";"
                Next
                If Not String.IsNullOrEmpty(_Stringa) Then _Stringa = _Stringa.TrimEnd(";")
                Return _Stringa
            End Get

        End Property

        Public Property RichiestaVerbali As Boolean?
#End Region

#Region "Shared"


#End Region
    End Class
End Namespace