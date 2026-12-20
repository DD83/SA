Imports System.Text
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class TipoGenerico
        Inherits OggettoAnagrafica

        Public Sub New()

        End Sub
        Public Sub New(ByVal TipoGenerico As TipiGenerici)
            Me.Tipo = TipoGenerico
        End Sub
        Private _DescrizioneTipo As String
        Private _Codice As String
        Private _Tipo As TipiGenerici
        Private _Tabella As String
        Private _IDPadre As Integer?
        Private _DescrizionePadre As String
        Private _IDCommittente As Integer?
        Private _CodicePadre As String

        Public Property CodicePadre() As String
            Get
                Return _CodicePadre
            End Get
            Set(ByVal Value As String)
                _CodicePadre = Value
            End Set
        End Property

        Public Property IDCommittente() As Integer?
            Get
                Return _IDCommittente
            End Get
            Set(ByVal Value As Integer?)
                _IDCommittente = Value
            End Set
        End Property


        Public Property DescrizionePadre() As String
            Get
                Return _DescrizionePadre
            End Get
            Set(ByVal Value As String)
                _DescrizionePadre = Value
            End Set
        End Property


        Public Property IDPadre() As Integer?
            Get
                Return _IDPadre
            End Get
            Set(ByVal Value As Integer?)
                _IDPadre = Value
            End Set
        End Property


        Public ReadOnly Property Tabella() As String
            Get
                Select Case Me.Tipo
                    Case TipiGenerici.TipoPersona : _Tabella = "TipiPersone"
                    Case TipiGenerici.TitoloPersona : _Tabella = "Titoli"
                    Case TipiGenerici.Contatto : _Tabella = "TipiContatti"
                    Case TipiGenerici.TipiPagamenti : _Tabella = "TipiPagamenti"
                    Case TipiGenerici.CategoriaWorkFlow : _Tabella = "CategorieWorkFlow"

                    Case TipiGenerici.DestinazioneContratto : _Tabella = "DestinazioniContratto"
                    Case TipiGenerici.PercentualeIstat : _Tabella = "PercentualiIstat"
                    Case TipiGenerici.TipoNotifica : _Tabella = "TipiNotifica"
                    Case TipiGenerici.TipoInteresse : _Tabella = "TipiInteressi"
                    Case TipiGenerici.TipoIndice : _Tabella = "TipiIndici"
                    Case TipiGenerici.CategoriaFascicolo : _Tabella = "Elem_Categorie"
                    Case TipiGenerici.CategoriaDocumentoFascicolo : _Tabella = "Elem_ElementiCatDoc"
                    Case TipiGenerici.TipoBollettazione : _Tabella = "TipiBollettazione"
                    Case TipiGenerici.TipoSpedizione : _Tabella = "TipiSpedizioni"
                    Case TipiGenerici.TipoModello : _Tabella = "TipiModelli"
                    Case TipiGenerici.MezzoTrasmissione : _Tabella = "MezziTrasmissione"
                    Case TipiGenerici.CategoriaModelloDocumento : _Tabella = "TipiDocumenti"
                    Case TipiGenerici.QualitàCatastali : _Tabella = "QualitàCatastali"
                    Case TipiGenerici.TipoIncasso : _Tabella = "Prop_TipiIncasso"
                    Case TipiGenerici.TipoSpese : _Tabella = "Faci_TipiCL"
                    Case TipiGenerici.Mesi : _Tabella = "Mesi"
                    Case TipiGenerici.AliquotaIVA : _Tabella = "Faci_AliquoteIVA"
                    Case TipiGenerici.Arretrati : _Tabella = "Arretrati"
                    Case TipiGenerici.Conguagli : _Tabella = "Conguagli"
                    Case TipiGenerici.Stati : _Tabella = "DocumentiStati"

                    Case TipiGenerici.TipoVeicolo : _Tabella = "TipiVeicoli"
                    Case TipiGenerici.Fornitore : _Tabella = "TipiFornitori"
                    Case TipiGenerici.Strada : _Tabella = "TipiStrada"
                    Case TipiGenerici.ModelloVeicolo : _Tabella = "ModelliVeicoli"
                    Case TipiGenerici.MarcaVeicolo : _Tabella = "MarcheVeicoli"
                    Case TipiGenerici.Materiale : _Tabella = "TipiMateriali"
                    Case TipiGenerici.Assicurazione : _Tabella = "TipiAssicurazioni"
                    Case TipiGenerici.TipoConvenzione : _Tabella = "TipiConvenzioni"
                    Case TipiGenerici.DelegaIncasso : _Tabella = "DelegheIncasso"
                    Case TipiGenerici.ServizioAggiuntivo : _Tabella = "ServiziAggiuntivi"
                    Case TipiGenerici.DocumentazioneAggiuntiva : _Tabella = "DocumentazioniAggiuntive"
                    Case TipiGenerici.GradoDanno : _Tabella = "GradiDanni"
                    Case TipiGenerici.CasualitaIncidenti : _Tabella = "CasualitaIncidenti"
                    Case TipiGenerici.TipoChiamante : _Tabella = "TipiChiamanti"
                    Case TipiGenerici.StatoAmministrativo : _Tabella = "StatiAmministrativi"
                    Case TipiGenerici.DettaglioStatoAmministrativo : _Tabella = "DettagliStatiAmministrativi"
                    Case TipiGenerici.GravitaIncidente : _Tabella = "GravitaIncidente"
                    Case TipiGenerici.Meteo : _Tabella = "Metei"
                    Case TipiGenerici.FondoStradale : _Tabella = "FondiStradali"

                    Case TipiGenerici.TipoAzione : _Tabella = "TipiAzioniIterLiquidativi"
                    Case TipiGenerici.Richiami : _Tabella = "TipiRichiami"
                    Case TipiGenerici.TipoSoccorsoVeicolo : _Tabella = "TipiSoccorsoVeicolo"
                    Case TipiGenerici.TipoRateizzazione : _Tabella = "TipiRateizzazioni"
                    Case TipiGenerici.TipoAnnullamento : _Tabella = "TipiAnnullamenti"


                End Select
                Return _Tabella
            End Get

        End Property
        Public ReadOnly Property IDTabella() As String
            Get
                Select Case Me.Tipo
                    Case TipiGenerici.TipoPersona : _Tabella = "IDTipoPersona"
                    Case TipiGenerici.TitoloPersona : _Tabella = "IDTitolo"
                    Case TipiGenerici.Contatto : _Tabella = "IDTipoContatto"
                    Case TipiGenerici.TipiPagamenti : _Tabella = "IDTipoPagamento"
                    Case TipiGenerici.CategoriaWorkFlow : _Tabella = "IDCategoriaWorkFlow"

                    Case TipiGenerici.DestinazioneContratto : _Tabella = "IDDestinazioneContratto"
                    Case TipiGenerici.PercentualeIstat : _Tabella = "IDPercentualeIstat"
                    Case TipiGenerici.TipoNotifica : _Tabella = "IDTipoNotifica"
                    Case TipiGenerici.TipoInteresse : _Tabella = "IDTipoInteresse"
                    Case TipiGenerici.TipoIndice : _Tabella = "IDTipoIndice"
                    Case TipiGenerici.CategoriaFascicolo : _Tabella = "IDCategoria"
                    Case TipiGenerici.CategoriaDocumentoFascicolo : _Tabella = "IDElementiCatDoc"
                    Case TipiGenerici.TipoVeicolo : _Tabella = "IDTipoVeicolo"

                    Case TipiGenerici.TipoBollettazione : _Tabella = "IDTipoBollettazione"
                    Case TipiGenerici.TipoSpedizione : _Tabella = "IDTipoSpedizione"
                    Case TipiGenerici.TipoModello : _Tabella = "IDTipoModello"
                    Case TipiGenerici.MezzoTrasmissione : _Tabella = "IDMezzoTrasmissione"
                    Case TipiGenerici.CategoriaModelloDocumento : _Tabella = "IDTipoDocumento"
                    Case TipiGenerici.QualitàCatastali : _Tabella = "IDQualitàCatastale"
                    Case TipiGenerici.TipoIncasso : _Tabella = "IDTipoIncasso"
                    Case TipiGenerici.TipoSpese : _Tabella = "IDTipoCl"
                    Case TipiGenerici.Mesi : _Tabella = "Identita"
                    Case TipiGenerici.AliquotaIVA : _Tabella = "IDAliquotaIva"
                    Case TipiGenerici.Arretrati : _Tabella = "CodiceArretrati"
                    Case TipiGenerici.Conguagli : _Tabella = "CodiceConguagli"
                    Case TipiGenerici.Stati : _Tabella = "IDStatoDocumento"

                    Case TipiGenerici.Fornitore : _Tabella = "IDTipoFornitore"
                    Case TipiGenerici.Strada : _Tabella = "IDTipoStrada"
                    Case TipiGenerici.ModelloVeicolo : _Tabella = "IDModelloVeicolo"
                    Case TipiGenerici.MarcaVeicolo : _Tabella = "IDMarcaVeicolo"

                    Case TipiGenerici.Materiale : _Tabella = "IDTipoMateriale"

                    Case TipiGenerici.Assicurazione : _Tabella = "IDTipoAssicurazione"
                    Case TipiGenerici.TipoConvenzione : _Tabella = "IDTipoConvenzione"
                    Case TipiGenerici.DelegaIncasso : _Tabella = "IDDelegaIncasso"
                    Case TipiGenerici.ServizioAggiuntivo : _Tabella = "IDServizioAggiuntivo"
                    Case TipiGenerici.DocumentazioneAggiuntiva : _Tabella = "IDDocumentazioneAggiuntiva"
                    Case TipiGenerici.GradoDanno : _Tabella = "IDGradoDanno"
                    Case TipiGenerici.CasualitaIncidenti : _Tabella = "IDCasualitaIncidente"
                    Case TipiGenerici.TipoChiamante : _Tabella = "IDTipoChiamante"

                    Case TipiGenerici.StatoAmministrativo : _Tabella = "IDStatoAmministrativo"
                    Case TipiGenerici.DettaglioStatoAmministrativo : _Tabella = "IDDettaglioStatoAmministrativo"
                    Case TipiGenerici.GravitaIncidente : _Tabella = "IDGravitaIncidente"
                    Case TipiGenerici.Meteo : _Tabella = "IDMeteo"
                    Case TipiGenerici.FondoStradale : _Tabella = "IDFondoStradale"

                    Case TipiGenerici.TipoAzione : _Tabella = "IDTipoAzione"
                    Case TipiGenerici.Richiami : _Tabella = "IDTipoRichiamo"
                    Case TipiGenerici.TipoSoccorsoVeicolo : _Tabella = "IdTipoSoccorsoVeicolo"
                    Case TipiGenerici.TipoRateizzazione : _Tabella = "IdTipoRateizzazione"
                    Case TipiGenerici.TipoAnnullamento : _Tabella = "idTipoAnnullamento"

                End Select
                Return _Tabella
            End Get

        End Property

        Public Property Tipo() As TipiGenerici
            Get
                Return _Tipo
            End Get
            Set(ByVal Value As TipiGenerici)
                _Tipo = Value
            End Set
        End Property

        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
            End Set
        End Property
        <DisplayName("Tipo")> _
        Public Property DescrizioneTipo() As String
            Get
                Return _DescrizioneTipo
            End Get
            Set(ByVal Value As String)
                _DescrizioneTipo = Value
            End Set
        End Property

        Public Enum TipiGenerici
            Contatto
            TitoloPersona
            TipoPersona
            TipiPagamenti
            CategoriaWorkFlow
            DestinazioneContratto
            PercentualeIstat
            TipoNotifica
            TipoInteresse
            TipoIndice
            Ruolo
            Funzione
            TipoDeposito
            CategoriaFascicolo
            CategoriaDocumentoFascicolo
            TipoBollettazione
            TipoSpedizione
            TipoModello
            Comune
            MezzoTrasmissione
            CategoriaModelloDocumento
            QualitàCatastali
            TipoIncasso
            TipoSpese
            Mesi
            AliquotaIVA
            Arretrati
            Conguagli
            Stati
            Strada
            Fornitore
            MarcaVeicolo
            ModelloVeicolo
            Materiale
            Assicurazione
            TipoConvenzione
            ServizioAggiuntivo
            DelegaIncasso
            DocumentazioneAggiuntiva
            GradoDanno
            CasualitaIncidenti
            TipoChiamante
            StatoAmministrativo
            DettaglioStatoAmministrativo
            TipoVeicolo
            GravitaIncidente
            Meteo
            FondoStradale
            TipoAzione
            Richiami
            TipoAgenzia
            TipoSoccorsoVeicolo
            RegimeFiscale
            FrequenzaCompensi
            TipoRateizzazione
            TipoAnnullamento
            CauseSversamento
        End Enum

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDContoCorrente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ContoCorrente", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDComune", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Comune", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRuolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Ruolo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFunzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneEstesa", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoContatto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoContatto", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTitolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Titolo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoPagamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoPagamento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCategoriaWorkFlow", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CategoriaWorkFlow", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoBollettazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoBollettazione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDestinazioneContratto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DestinazioneContratto", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDPercentualeIstat", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PercentualeIstat", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoNotifica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoNotifica", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoInteresse", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoInteresse", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoIndice", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoIndice", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCategoria", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDElementiCatDoc", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCategoria", "IDPadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizionePadre", "DescrizionePadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoSpedizione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoSpedizione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDQualitàCatastale", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoModello", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoModello", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMezzoTrasmissione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MezzoTrasmissione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoDocumento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoIncasso", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoIncasso", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoCl", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoCL", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceTipoCL", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "identita", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAliquotaIva", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceArretrati", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Arretrati", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceConguagli", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Conguagli", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDocumento", "IDPadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Decrizione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoFornitore", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceTipoFornitore", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMarcaVeicolo", "IDPadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMarcaVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Marca", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Marca", "DescrizionePadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Soccorso", "DescrizionePadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDModelloVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Modello", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoContatto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoContatto", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTitolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Titolo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoMateriale", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoMateriale", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoPagamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoPagamento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoAssicurazione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoConvenzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoConvenzione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDServizioAggiuntivo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ServizioAggiuntivo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDelegaIncasso", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DelegaIncasso", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDocumentazioneAggiuntiva", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DocumentazioneAggiuntiva", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDGradoDanno", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GradoDanno", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCasualitaIncidente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceCasualita", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CasualitaIncidente", "DescrizioneTipo")


            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoChiamante", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoChiamante", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoAmministrativo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StatoAmministrativo", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDettaglioStatoAmministrativo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DettaglioStatoAmministrativo", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoVeicolo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMeteo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Meteo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFondoStradale", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FondoStradale", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDGravitaIncidente", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoAzione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoAzione", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoRichiamo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceTipoRichiamo", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoRichiamo", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "idTipoAgenzia", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoAgenzia", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdTipoSoccorsoVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneTipoSoccorsoVeicolo", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoRegimeFiscale", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneTipoRegimeFiscale", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "idFrequenzaCompensi", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "FrequenzaCompensi", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneTipoRegimeFiscale", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "idTipoRateizzazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoRateizzazione", "DescrizioneTipo")


            DataUtility.PutCampoDBInProprieta(Me, _dr, "idTipoAnnullamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoAnnullamento", "DescrizioneTipo")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdTipoCausaSversamento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoCausaSversamento", "DescrizioneTipo")

        End Sub


        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRuolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Ruolo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFunzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneEstesa", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDContoCorrente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ContoCorrente", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoPagamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoPagamento", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCategoriaWorkFlow", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CategoriaWorkFlow", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDestinazioneContratto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DestinazioneContratto", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDPercentualeIstat", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PercentualeIstat", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoNotifica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoNotifica", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoInteresse", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoInteresse", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoIndice", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoIndice", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCategoria", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDElementiCatDoc", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCategoria", "IDPadre")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizionePadre", "DescrizionePadre")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoBollettazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoBollettazione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoSpedizione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoSpedizione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoIncasso", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoIncasso", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDQualitàCatastale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoModello", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoModello", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMezzoTrasmissione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MezzoTrasmissione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoCl", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoCL", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "identita", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAliquota", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Aliquota", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceArretrati", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Arretrati", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceConguagli", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Conguagli", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDocumento", "IDPadre")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Decrizione", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMarcaVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMarcaVeicolo", "IDPadre")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Marca", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Soccorso", "DescrizionePadre")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDModelloVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Modello", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoMateriale", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoMateriale", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoPagamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoPagamento", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoConvenzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoConvenzione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDServizioAggiuntivo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ServizioAggiuntivo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDelegaIncasso", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DelegaIncasso", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDocumentazioneAggiuntiva", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DocumentazioneAggiuntiva", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDGradoDanno", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GradoDanno", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCasualitaIncidente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceCasualita", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CasualitaIncidente", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoChiamante", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoChiamante", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoAmministrativo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StatoAmministrativo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDettaglioStatoAmministrativo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DettaglioStatoAmministrativo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoVeicolo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMeteo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Meteo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFondoStradale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FondoStradale", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDGravitaIncidente", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoAzione", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoAzione", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoRichiamo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceTipoRichiamo", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoRichiamo", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "idTipoAgenzia", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoAgenzia", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdTipoSoccorsoVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneTipoSoccorsoVeicolo", "DescrizioneTipo")


            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoRegimeFiscale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneTipoRegimeFiscale", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "idFrequenzaCompensi", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "FrequenzaCompensi", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "idTipoRateizzazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoRateizzazione", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "idTipoAnnullamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoAnnullamento", "DescrizioneTipo")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdTipoCausaSversamento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoCausaSversamento", "DescrizioneTipo")

            Return _dr
        End Function
#Region "Shared"


#End Region
    End Class
End Namespace
