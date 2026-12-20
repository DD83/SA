Imports System.Web.UI
Imports SAApplication.Eccezioni
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports Microsoft.Reporting.WinForms
Imports System.Reflection

Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class ModelloDocumento
        Implements IOggetto, IDinamica

        Dim _StrSql As StringBuilder

#Region "Costruttori"
        Sub New()
            CategoriaModelloDocumento = New TipoGenerico(TipoGenerico.TipiGenerici.CategoriaModelloDocumento)
            Me.Committente = New Committente
            Me.Stampe = New List(Of Stampa)
            Me.StatiDocumento = New List(Of TipoGenerico)
            Me.Organigramma = New Organigramma
        End Sub
#End Region

#Region "Enumeratori"
        Private Enum Azioni
            Inserisci
            Aggiorna
            Elimina
        End Enum
#End Region

#Region "Proprietà"
        Private _IDCommittente As Integer?
        Private _Committente As Committente
        Private _Codice As String
        Private _Nome As String
        Private _IDTipoDocumento As Integer?
        Private _CodiceAutoIncrementanteNellAnno As Boolean?
        Private _PrefissoCodiceAutoIncrementante As String
        Private _SuffissoCodiceAutoIncrementante As String
        Private _CifreCodiceAutoIncrementante As Integer?
        Private _DataAutomatica As Boolean?
        Private _NumeroAutomatico As Boolean?
        Private _StatoAutomatico As Boolean?
        Private _Sezioni As List(Of Sezione)
        Private _PathAscx As String
        Private _PathRicercaAscx As String
        Private _ModelloReport As String
        'Private _Protocollo As Protocollo
        Private _OggettoAutomatico As Boolean?
        Private _WikiHelpID As String
        Private _Entita As String
        Private _Controller As String
        Private _CategoriaModelloDocumento As TipoGenerico
        Private _CodiceRicerca As String
        Private _Fibonacci As String
        Private _Stampe As List(Of Stampa)
        Private _StatiDocumento As List(Of TipoGenerico)
        Private _Organigramma As Organigramma
        Private _IDSicurezzaDocumento As Integer?
        Private _IDAutorizzazioneDocumento As Integer?
        Private _IDRuoloOrganizzativo As Integer?

        Public Property IDRuoloOrganizzativo() As Integer?
            Get
                Return _IDRuoloOrganizzativo
            End Get
            Set(ByVal Value As Integer?)
                _IDRuoloOrganizzativo = Value
            End Set
        End Property


        Public Property IDAutorizzazioneDocumento() As Integer?
            Get
                Return _IDAutorizzazioneDocumento
            End Get
            Set(ByVal Value As Integer?)
                _IDAutorizzazioneDocumento = Value
            End Set
        End Property


        Public Property IDSicurezzaDocumento() As Integer?
            Get
                Return _IDSicurezzaDocumento
            End Get
            Set(ByVal Value As Integer?)
                _IDSicurezzaDocumento = Value
            End Set
        End Property


        Public Property Organigramma() As Organigramma
        	Get
        		Return _Organigramma
        	End Get
        	Set(ByVal Value As Organigramma)
        		_Organigramma = Value
        	End Set
        End Property


        Public Property StatiDocumento() As List(Of TipoGenerico)
            Get
                Return _StatiDocumento
            End Get
            Set(ByVal value As List(Of TipoGenerico))
                _StatiDocumento = value
            End Set
        End Property
        Public Property Stampe() As List(Of Stampa)
            Get
                Return _Stampe
            End Get
            Set(ByVal value As List(Of Stampa))
                _Stampe = value
            End Set
        End Property
        Public Property Fibonacci() As String
            Get
                Return _Fibonacci
            End Get
            Set(ByVal Value As String)
                _Fibonacci = Value
            End Set
        End Property
        Public Property CodiceRicerca() As String
            Get
                Return _CodiceRicerca
            End Get
            Set(ByVal Value As String)
                _CodiceRicerca = Value
            End Set
        End Property
        Public Property CategoriaModelloDocumento() As TipoGenerico
            Get
                Return _CategoriaModelloDocumento
            End Get
            Set(ByVal Value As TipoGenerico)
                _CategoriaModelloDocumento = Value
            End Set
        End Property
        Public Property Controller() As String
            Get
                Return _Controller
            End Get
            Set(ByVal Value As String)
                _Controller = Value
            End Set
        End Property
        Public Property Entita() As String
            Get
                Return _Entita
            End Get
            Set(ByVal Value As String)
                _Entita = Value
            End Set
        End Property
        Public Property StatoAutomatico() As Boolean?
            Get
                Return _StatoAutomatico
            End Get
            Set(ByVal Value As Boolean?)
                _StatoAutomatico = Value
            End Set
        End Property
        Public Property Sezioni() As List(Of Sezione)
            Get
                Return (Me._Sezioni)
            End Get
            Set(ByVal Value As List(Of Sezione))
                Me._Sezioni = Value
            End Set
        End Property
        Public Property WikiHelpID() As String
            Get
                Return (Me._WikiHelpID)
            End Get
            Set(ByVal Value As String)
                Me._WikiHelpID = Value
            End Set
        End Property
        Public Property OggettoAutomatico() As Boolean?
            Get
                Return (Me._OggettoAutomatico)
            End Get
            Set(ByVal Value As Boolean?)
                Me._OggettoAutomatico = Value
            End Set
        End Property
        Public Property ModelloReport() As String
            Get
                Return (Me._ModelloReport)
            End Get
            Set(ByVal Value As String)
                Me._ModelloReport = Value
            End Set
        End Property
        'Public Property Protocollo() As Protocollo
        '    Get
        '        Return (Me._Protocollo)
        '    End Get
        '    Set(ByVal Value As Protocollo)
        '        Me._Protocollo = Value
        '    End Set
        'End Property
        Public Property PathAscx() As String
            Get
                Return (Me._PathAscx)
            End Get
            Set(ByVal Value As String)
                Me._PathAscx = Value
            End Set
        End Property
        Public Property PathRicercaAscx() As String
            Get
                Return (Me._PathRicercaAscx)
            End Get
            Set(ByVal Value As String)
                Me._PathRicercaAscx = Value
            End Set
        End Property
        Public Property NumeroAutomatico() As Boolean?
            Get
                Return (Me._NumeroAutomatico)
            End Get
            Set(ByVal Value As Boolean?)
                Me._NumeroAutomatico = Value
            End Set
        End Property
        Public Property DataAutomatica() As Boolean?
            Get
                Return (Me._DataAutomatica)
            End Get
            Set(ByVal Value As Boolean?)
                Me._DataAutomatica = Value
            End Set
        End Property
        Public Property CifreCodiceAutoIncrementante() As Integer?
            Get
                Return (Me._CifreCodiceAutoIncrementante)
            End Get
            Set(ByVal Value As Integer?)
                Me._CifreCodiceAutoIncrementante = Value
            End Set
        End Property
        Public Property SuffissoCodiceAutoIncrementante() As String
            Get
                Return (Me._SuffissoCodiceAutoIncrementante)
            End Get
            Set(ByVal Value As String)
                Me._SuffissoCodiceAutoIncrementante = Value
            End Set
        End Property
        Public Property PrefissoCodiceAutoIncrementante() As String
            Get
                Return (Me._PrefissoCodiceAutoIncrementante)
            End Get
            Set(ByVal Value As String)
                Me._PrefissoCodiceAutoIncrementante = Value
            End Set
        End Property
        Public Property CodiceAutoIncrementanteNellAnno() As Boolean?
            Get
                Return (Me._CodiceAutoIncrementanteNellAnno)
            End Get
            Set(ByVal Value As Boolean?)
                Me._CodiceAutoIncrementanteNellAnno = Value
            End Set
        End Property
        Public Property IDTipoDocumento() As Integer?
            Get
                Return (Me._IDTipoDocumento)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDTipoDocumento = Value
            End Set
        End Property
        Public Property Nome() As String
            Get
                Return (Me._Nome)
            End Get
            Set(ByVal Value As String)
                Me._Nome = Value
            End Set
        End Property
        Public Property Codice() As String
            Get
                Return (Me._Codice)
            End Get
            Set(ByVal Value As String)
                Me._Codice = Value
            End Set
        End Property
        Public Property Committente() As Committente
            Get
                Return (Me._Committente)
            End Get
            Set(ByVal Value As Committente)
                Me._Committente = Value
            End Set
        End Property
#End Region

#Region "Interfaccia IOggetto"
        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
        Private _IDUtente As Integer?
        Private _IdUtenteCreazione As Integer?
        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return (Me._IDUtente)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDUtente = Value
            End Set
        End Property
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return Me._IdUtenteCreazione
            End Get
            Set(ByVal value As Integer?)
                Me._IdUtenteCreazione = value
            End Set
        End Property
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return (Me._Sicurezza)
            End Get
            Set(ByVal Value As Sicurezza)
                Me._Sicurezza = Value
            End Set
        End Property

        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStato", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeDocumento", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneDocumento", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me.Committente, _dr, "IDCommittente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Committente, _dr, "Sigla", "Sigla")
            DataUtility.PutCampoDBInProprieta(Me.Committente.Persona, _dr, "NomeCommittente", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceDocumento", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoDocumento", "IDTipoDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceAutoIncrementanteNellAnno", "CodiceAutoIncrementanteNellAnno")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PrefissoCodiceAutoIncrementante", "PrefissoCodiceAutoIncrementante")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SuffissoCodiceAutoIncrementante", "SuffissoCodiceAutoIncrementante")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CifreCodiceAutoIncrementante", "CifreCodiceAutoIncrementante")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataAutomatica", "DataAutomatica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroAutomatico", "NumeroAutomatico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StatoAutomatico", "StatoAutomatico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Ascx", "PathAscx")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ModelloReport", "ModelloReport")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RicercheAscx", "PathRicercaAscx")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "OggettoAutomatico", "OggettoAutomatico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "WikiHelpID", "WikiHelpID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Entità", "Entita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Controller", "Controller")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceRicerca", "CodiceRicerca")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fibonacci", "Fibonacci")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDSicurezzaDocumento", "IDSicurezzaDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRuoloOrganizzativo", "IDRuoloOrganizzativo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAutorizzazioneDocumento", "IDAutorizzazioneDocumento")
            DataUtility.PutCampoDBInProprieta(Me.Organigramma, _dr, "IDOrganigramma", "ID")
            DataUtility.PutCampoDBInProprieta(Me.CategoriaModelloDocumento, _dr, "TipoDocumento", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.CategoriaModelloDocumento, _dr, "IdTipoDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodSezione", "Codice")
        End Sub


        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStato", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeDocumento", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneDocumento", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Committente, _dr, "IDCommittente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Committente, _dr, "Sigla", "Sigla")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Committente.Persona, _dr, "NomeCommittente", "Cognome")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Modifica", "Modifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Inserisci", "Inserisci")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Visualizza", "Visualizza")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Sicurezza, _dr, "Elimina", "Elimina")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceDocumento", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoDocumento", "IDTipoDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceAutoIncrementanteNellAnno", "CodiceAutoIncrementanteNellAnno")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PrefissoCodiceAutoIncrementante", "PrefissoCodiceAutoIncrementante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SuffissoCodiceAutoIncrementante", "SuffissoCodiceAutoIncrementante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CifreCodiceAutoIncrementante", "CifreCodiceAutoIncrementante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataAutomatica", "DataAutomatica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroAutomatico", "NumeroAutomatico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StatoAutomatico", "StatoAutomatico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Ascx", "PathAscx")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ModelloReport", "ModelloReport")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RicercheAscx", "PathRicercaAscx")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "OggettoAutomatico", "OggettoAutomatico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "WikiHelpID", "WikiHelpID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Entità", "Entita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Controller", "Controller")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceRicerca", "CodiceRicerca")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fibonacci", "Fibonacci")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDSicurezzaDocumento", "IDSicurezzaDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRuoloOrganizzativo", "IDRuoloOrganizzativo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Organigramma, _dr, "IDOrganigramma", "ID")
            '_dr = DataUtility.PutProprietaInCampoDB(Me.CategoriaModelloDocumento, _dr, "TipoDocumento", "DescrizioneTipo")
            '_dr = DataUtility.PutProprietaInCampoDB(Me.CategoriaModelloDocumento, _dr, "IDTipoDocumento", "ID")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodSezione", "Codice")
            Return _dr
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return Me._DataCancellazione
            End Get
            Set(ByVal value As Date?)
                Me._DataCancellazione = value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return Me._DataCreazione
            End Get
            Set(ByVal value As Date?)
                Me._DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return Me._Descrizione
            End Get
            Set(ByVal value As String)
                Me._Descrizione = value
            End Set
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return Me._ID
            End Get
            Set(ByVal value As Integer?)
                Me._ID = value
            End Set
        End Property
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Me._IDStato
            End Get
            Set(ByVal value As Integer?)
                Me._IDStato = value
            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return Me._IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                Me._IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Me._Stato
            End Get
            Set(ByVal value As String)
                Me._Stato = value
            End Set
        End Property

#End Region

#Region "Metodi Oggetto"

#End Region

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property

        Public ReadOnly Property ListaProprieta() As PropertyInfo()
            Get
                If Not String.IsNullOrEmpty(Me.Entita) Then
                    Dim _TipoDoc As Type = Type.GetType(Me.Entita)
                    Return _TipoDoc.GetProperties
                End If
                Return Nothing
            End Get
        End Property
    End Class
End Namespace
