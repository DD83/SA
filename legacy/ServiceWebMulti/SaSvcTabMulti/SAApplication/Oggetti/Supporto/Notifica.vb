
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Notifica
        Implements IOggetto, IDinamica

        Public Property IDOggetto As Integer?
        Public Property TipoNotifica As String
        Public Property Protocollo As String
        Public Property IDUtenteNotifica As Integer?
        Public Property SNDispositivo As String
        Public Property DataInvio As Date?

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

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDNotifica", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDOggetto", "IDOggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Protocollo", "Protocollo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoNotifica", "TipoNotifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteNotifica", "IDUtenteNotifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IDUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SNDispositivo", "SNDispositivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInvio", "DataInvio")
           
        End Sub


        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDNotifica", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDOggetto", "IDOggetto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Protocollo", "Protocollo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoNotifica", "TipoNotifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteNotifica", "IDUtenteNotifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IDUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SNDispositivo", "SNDispositivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInvio", "DataInvio")
            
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

        Public ReadOnly Property ListaTipologiaCampi As System.Collections.Generic.List(Of Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property
    End Class
End Namespace
