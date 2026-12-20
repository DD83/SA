Imports SAApplication.Eccezioni
Imports System.Text
Imports SAApplication.Oggetti
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Zona
        Implements IOggetto, IDinamica


#Region "Proprietà"

        Private _ID As Integer?
        Private _IdRegione As Integer?
        Private _IdProvincia As Integer?
        Private _IdComune As Integer?
        Private _IdCircoscrizione As Integer?
        Private _IdTratta As Integer?
        Private _Ordine As Integer?
        Private _Regione As String
        Private _Provincia As String
        Private _Comune As String
        Private _Circoscrizione As String
        Private _Strada As String
        Private _IDStrada As Integer?
        Private _NumeroStrada As String
        Private _KM As Decimal?
        Private _Direzione As String
        Private _Tratta As String
        Private _TipoStrada As String
        Private _IDTipoStrada As Integer?
        Private _CodiceTipoStrada As String
        Private _ZoneFiglie As List(Of Zona)
        Private _Fornitori As List(Of Fornitore)
        Private _DalKm As Integer?
        Private _AlKm As Integer?
        Private _Uscita As String
        Private _IDCollegamentoFornitoreZona As Integer?
        Public Property Indirizzo As String
        Public Property Latitudine As Double?
        Public Property Longitudine As Double?
        Public Property IDCollegamentoFornitoreZona() As Integer?
            Get
                Return _IDCollegamentoFornitoreZona
            End Get
            Set(ByVal Value As Integer?)
                _IDCollegamentoFornitoreZona = Value
            End Set
        End Property

        Public Property Uscita() As String
            Get
                Return _Uscita
            End Get
            Set(ByVal Value As String)
                _Uscita = Value
            End Set
        End Property


        Public Property AlKm() As Integer?
            Get
                Return _AlKm
            End Get
            Set(ByVal Value As Integer?)
                _AlKm = Value
            End Set
        End Property


        Public Property DalKm() As Integer?
            Get
                Return _DalKm
            End Get
            Set(ByVal Value As Integer?)
                _DalKm = Value
            End Set
        End Property


        Public Property Fornitori() As List(Of Fornitore)
            Get
                Return _Fornitori
            End Get
            Set(ByVal Value As List(Of Fornitore))
                _Fornitori = Value
            End Set
        End Property


        Public Property ZoneFiglie() As List(Of Zona)
            Get
                Return _ZoneFiglie
            End Get
            Set(ByVal Value As List(Of Zona))
                _ZoneFiglie = Value
            End Set
        End Property


        Public Property CodiceTipoStrada() As String
            Get
                Return _CodiceTipoStrada
            End Get
            Set(ByVal Value As String)
                _CodiceTipoStrada = Value
            End Set
        End Property


        Public Property Regione() As String
            Get
                Return _Regione
            End Get
            Set(ByVal Value As String)
                _Regione = Value
            End Set
        End Property

        Public Property Provincia() As String
            Get
                Return _Provincia
            End Get
            Set(ByVal Value As String)
                _Provincia = Value
            End Set
        End Property

        Public Property Comune() As String
            Get
                Return _Comune
            End Get
            Set(ByVal Value As String)
                _Comune = Value
            End Set
        End Property

        Public Property Circoscrizione() As String
            Get
                Return _Circoscrizione
            End Get
            Set(ByVal Value As String)
                _Circoscrizione = Value
            End Set
        End Property
        '   <UIHint("SAControl.Controlli.GeTextBox")> _
        '<DisplayName("Nome Strada")> _
        ' <DefaultValue("")> _
        ' <Utility.Binder("")> _
        ' <Category("Nessuno")> _
        Public Property Strada() As String
            Get
                Return _Strada
            End Get
            Set(ByVal Value As String)
                _Strada = Value
            End Set
        End Property

        Public Property IDStrada() As Integer?
            Get
                Return _IDStrada
            End Get
            Set(ByVal Value As Integer?)
                _IDStrada = Value
            End Set
        End Property

        Public Property NumeroStrada() As String
            Get
                Return _NumeroStrada
            End Get
            Set(ByVal Value As String)
                _NumeroStrada = Value
            End Set
        End Property

        Public Property KM() As Decimal?
            Get
                Return _KM
            End Get
            Set(ByVal Value As Decimal?)
                _KM = Value
            End Set
        End Property

        Public Property Direzione() As String
            Get
                Return _Direzione
            End Get
            Set(ByVal Value As String)
                _Direzione = Value
            End Set
        End Property

        Public Property Tratta() As String
            Get
                Return _Tratta
            End Get
            Set(ByVal Value As String)
                _Tratta = Value
            End Set
        End Property

        Public Property TipoStrada() As String
            Get
                Return _TipoStrada
            End Get
            Set(ByVal Value As String)
                _TipoStrada = Value
            End Set
        End Property

        Public Property IDTipoStrada() As Integer?
            Get
                Return _IDTipoStrada
            End Get
            Set(ByVal Value As Integer?)
                _IDTipoStrada = Value
            End Set
        End Property

        Public Property Ordine() As Integer?
            Get
                Return _Ordine
            End Get
            Set(ByVal Value As Integer?)
                _Ordine = Value
            End Set
        End Property
        Public Property IdTratta() As Integer?
            Get
                Return _IdTratta
            End Get
            Set(ByVal Value As Integer?)
                _IdTratta = Value
            End Set
        End Property
        Public Property IdCircoscrizione() As Integer?
            Get
                Return _IdCircoscrizione
            End Get
            Set(ByVal Value As Integer?)
                _IdCircoscrizione = Value
            End Set
        End Property
        Public Property IdComune() As Integer?
            Get
                Return _IdComune
            End Get
            Set(ByVal Value As Integer?)
                _IdComune = Value
            End Set
        End Property
        Public Property IdProvincia() As Integer?
            Get
                Return _IdProvincia
            End Get
            Set(ByVal Value As Integer?)
                _IdProvincia = Value
            End Set
        End Property
        Public Property IdRegione() As Integer?
            Get
                Return _IdRegione
            End Get
            Set(ByVal Value As Integer?)
                _IdRegione = Value
            End Set
        End Property
#End Region

#Region "Eraditati"
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return Nothing
            End Get
        End Property

        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return Nothing
            End Get
            Set(ByVal value As Date?)

            End Set
        End Property

        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return Nothing
            End Get
            Set(ByVal value As Date?)

            End Set
        End Property

        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property




        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdTratta", "IdTratta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DenominazioneTratta", "Tratta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DirezioneTratta", "Direzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Km", "KM")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chilometro", "KM")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DalKm", "DalKm")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AlKm", "AlKm")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InizioTratta", "Uscita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoStrada", "IDTipoStrada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoStrada", "TipoStrada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "CodiceTipoStrada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStrada", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoFornitoreZona", "IDCollegamentoFornitoreZona")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStrada", "IDStrada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroStrada", "NumeroStrada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeStrada", "Strada")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdRegione", "IdRegione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Regione", "Regione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdProvincia", "IdProvincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Provincia", "Provincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdComune", "IdComune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdCircoscrizione", "IdCircoscrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Circoscrizione", "Circoscrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Ordine", "Ordine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IndirizzoIncidente", "Indirizzo")

        End Sub

        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return _ID
            End Get
            Set(ByVal value As Integer?)
                _ID = value
            End Set
        End Property

        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property

        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property

        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property

        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property



        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdTratta", "IdTratta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Direzione", "Direzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Km", "KM")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chilometro", "KM")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Dal", "DalKm")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Al", "AlKm")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Inizio", "Uscita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoStrada", "IDTipoStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoStrada", "TipoStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "CodiceTipoStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStrada", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStrada", "IDStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroStrada", "NumeroStrada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeStrada", "Strada")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdRegione", "IdRegione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Regione", "Regione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdProvincia", "IdProvincia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Provincia", "Provincia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdComune", "IdComune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Comune", "Comune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdCircoscrizione", "IdCircoscrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Circoscrizione", "Circoscrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Ordine", "Ordine")
            Return _dr
        End Function

        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return Nothing
            End Get
            Set(ByVal value As Sicurezza)

            End Set
        End Property

        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property
#End Region

#Region "Shared"


#End Region

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property
    End Class
End Namespace