Imports System.IO
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class ElementoFascicolo
        Implements IOggetto


        Public Sub New()
            Me.Risorsa = New Risorsa
            Me.DocumentoAllegato = New Documento
            '  Me.Protocollo = New Protocollo
        End Sub
        Private _Nota As String
        Private _DocumentoAllegato As Documento
        Private _IDDatiDocumentoAllegato As Integer?
        Private _IDDatiDocumento As Integer?
        Private _Risorsa As Risorsa
        Public Property Chiave As String
        Public Property Evidenza As Boolean?

        'Private _Protocollo As Protocollo

        'Public Property Protocollo() As Protocollo
        '    Get
        '        Return _Protocollo
        '    End Get
        '    Set(ByVal Value As Protocollo)
        '        _Protocollo = Value
        '    End Set
        'End Property


        Public Property Risorsa() As Risorsa
            Get
                Return _Risorsa
            End Get
            Set(ByVal Value As Risorsa)
                _Risorsa = Value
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

        Public Property IDDatiDocumentoAllegato() As Integer?
            Get
                Return _IDDatiDocumentoAllegato
            End Get
            Set(ByVal Value As Integer?)
                _IDDatiDocumentoAllegato = Value
            End Set
        End Property

        Public Property DocumentoAllegato() As Documento
            Get
                Return _DocumentoAllegato
            End Get
            Set(ByVal Value As Documento)
                _DocumentoAllegato = Value
            End Set
        End Property

        'Public Property Nota() As String
        '    Get
        '        Return _Nota
        '    End Get
        '    Set(ByVal Value As String)
        '        _Nota = Value
        '    End Set
        'End Property





#Region "Interfaccia IOggetto"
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
        Private _TipoCollegamentoDocumenti As TipiCollegamentoDocumenti



        Public Property TipoCollegamentoDocumenti() As TipiCollegamentoDocumenti
            Get
                Return _TipoCollegamentoDocumenti
            End Get
            Set(ByVal Value As TipiCollegamentoDocumenti)
                _TipoCollegamentoDocumenti = Value
            End Set
        End Property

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

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoDocumenti", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chiave", "Chiave")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Evidenza", "Evidenza")
            'DataUtility.PutCampoDBInProprieta(Me.Protocollo, _dr, "IDDatiDocumentoCollegato", "ID")
            'DataUtility.PutCampoDBInProprieta(Me.Protocollo, _dr, "EntrataProtocollo", "Entrata")
            'DataUtility.PutCampoDBInProprieta(Me.Protocollo, _dr, "NumeroProtocollo", "Numero")
            'DataUtility.PutCampoDBInProprieta(Me.Protocollo, _dr, "OggettoProtocollo", "Oggetto")
            'DataUtility.PutCampoDBInProprieta(Me.Protocollo.TipoProtocollo, _dr, "TipoProtocollo", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumentoCollegato", "IDDatiDocumentoAllegato")
            DataUtility.PutCampoDBInProprieta(Me.DocumentoAllegato, _dr, "IDDatiDocumentoCollegato", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "Nota", "Nota")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "NomeAllegato", "NomeFile")
            DataUtility.PutCampoDBInProprieta(Me.Risorsa, _dr, "IDRisorsaImmagine", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoCollegamentoDocumenti", "TipoCollegamentoDocumenti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")



        End Sub

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoDocumenti", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chiave", "Chiave")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Evidenza", "Evidenza")
            '_dr = DataUtility.PutProprietaInCampoDB(Me.Protocollo, _dr, "IDDatiDocumentoCollegato", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocumentoCollegato", "IDDatiDocumentoAllegato")
            _dr = DataUtility.PutProprietaInCampoDB(Me.DocumentoAllegato, _dr, "IDDatiDocumentoCollegato", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            ' _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nota", "Nota")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Risorsa, _dr, "NomeAllegato", "NomeFile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoCollegamentoDocumenti", "TipoCollegamentoDocumenti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")


            Return _dr
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return _DataCancellazione
            End Get
            Set(ByVal value As Date?)
                _DataCancellazione = value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return _DataCreazione
            End Get
            Set(ByVal value As Date?)
                _DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return _Descrizione
            End Get
            Set(ByVal value As String)
                _Descrizione = value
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
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IDUtenteCancellazione = value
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
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property

#End Region
        Public Enum TipiCollegamentoDocumenti
            Documento = 1
            Protocollo = 2
            Allegato = 3
            Nota = 4
        End Enum

    End Class
End Namespace