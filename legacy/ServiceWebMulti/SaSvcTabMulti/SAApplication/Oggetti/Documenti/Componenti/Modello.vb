Imports GretaEasyApplication.Oggetti.Supporto
Imports GretaEasyApplication.Oggetti.Supporto.Elementi
Imports GretaEasyApplication.Oggetti.Supporto.Anagrafica

Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class Modello
        Implements IOggetto

#Region "Proprietà"

        Private _TipoModello As TipoGenerico        Private _IDDatiDocumento As Integer?        Private _Intestazione As String        Private _Oggetto As String        Private _Corpo As String        Private _PièDiPagina As String        Private _IntestazioneCompilata As String        Private _OggettoCompilato As String        Private _CorpoCompilato As String        Private _PièDiPaginaCompilato As String
        Private _VariabiliModello As List(Of VariabileModello)

        Public Property TipoModello() As TipoGenerico
            Get
                Return _TipoModello
            End Get
            Set(ByVal Value As TipoGenerico)
                _TipoModello = Value
            End Set
        End Property

        Public Property IDDatiDocumento() As Integer?
            Get
                Return _IDDatiDocumento
            End Get
            Set(ByVal Value As Integer?)
                _IDDatiDocumento = Value
            End Set
        End Property

        Public Property Intestazione() As String
            Get
                Return _Intestazione
            End Get
            Set(ByVal Value As String)
                _Intestazione = Value
            End Set
        End Property

        Public Property Oggetto() As String
            Get
                Return _Oggetto
            End Get
            Set(ByVal Value As String)
                _Oggetto = Value
            End Set
        End Property

        Public Property Corpo() As String
            Get
                Return _Corpo
            End Get
            Set(ByVal Value As String)
                _Corpo = Value
            End Set
        End Property

        Public Property PièDiPagina() As String
            Get
                Return _PièDiPagina
            End Get
            Set(ByVal Value As String)
                _PièDiPagina = Value
            End Set
        End Property

        Public Property IntestazioneCompilata() As String
            Get
                Return _IntestazioneCompilata
            End Get
            Set(ByVal Value As String)
                _IntestazioneCompilata = Value
            End Set
        End Property

        Public Property OggettoCompilato() As String
            Get
                Return _OggettoCompilato
            End Get
            Set(ByVal Value As String)
                _OggettoCompilato = Value
            End Set
        End Property

        Public Property CorpoCompilato() As String
            Get
                Return _CorpoCompilato
            End Get
            Set(ByVal Value As String)
                _CorpoCompilato = Value
            End Set
        End Property

        Public Property PièDiPaginaCompilato() As String
            Get
                Return _PièDiPaginaCompilato
            End Get
            Set(ByVal Value As String)
                _PièDiPaginaCompilato = Value
            End Set
        End Property

        Public Property VariabiliModello() As List(Of VariabileModello)
            Get
                Return _VariabiliModello
            End Get
            Set(ByVal Value As List(Of VariabileModello))
                _VariabiliModello = Value
            End Set
        End Property


        Public ReadOnly Property DataOperazione() As Date?
            Get
                Return DateTime.Now
            End Get
        End Property

#End Region

#Region "Ereditati"

        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
        Private _DM As DataManager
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
        Public Property IDStato() As Integer? Implements IOggetto.IdStato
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
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return Nothing
            End Get
            Set(ByVal value As Sicurezza)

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

#Region "Metodi Ereditati"


        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTestoCompilato", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDModello", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "IDTipoModello", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "TipoModello", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IntestazioneDaModello", "Intestazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "OggettoDaModello", "Oggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CorpoDaModello", "Corpo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PièDiPaginaDaModello", "PièDiPagina")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoIntestazione", "Intestazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoCorpo", "Oggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CorpoDaModello", "Corpo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoPièDiPagina", "PièDiPagina")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IntestazioneCompilata", "IntestazioneCompilata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "OggettoCompilato", "OggettoCompilato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CorpoCompilato", "CorpoCompilato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PièDiPaginaCompilato", "PièDiPaginaCompilato")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperazione", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTestoCompilato", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDModello", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoModello, _dr, "IDTipoModello", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IntestazioneDaModello", "Intestazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "OggettoDaModello", "Oggetto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CorpoDaModello", "Corpo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PièDiPaginaDaModello", "PièDiPagina")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoIntestazione", "Intestazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoCorpo", "Oggetto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CorpoDaModello", "Corpo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoPièDiPagina", "PièDiPagina")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IntestazioneCompilata", "IntestazioneCompilata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "OggettoCompilato", "OggettoCompilato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CorpoCompilato", "CorpoCompilato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PièDiPaginaCompilato", "PièDiPaginaCompilato")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperazione", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")


            Return _dr
        End Function

#End Region

        Public Sub New()
            Me.TipoModello = New TipoGenerico
        End Sub
    End Class
End Namespace
