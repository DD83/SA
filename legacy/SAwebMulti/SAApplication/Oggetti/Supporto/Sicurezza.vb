Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Sicurezza
        Implements IOggetto


        Private _Visualizza As Boolean = False
        Private _Obbligatorio As Boolean = False
        Private _Modifica As Boolean = False
        Private _Inserisci As Boolean = False
        Private _Prosegui As Boolean = False
        Private _Annulla As Boolean = False
        Private _Indietro As Boolean = False
        Private _SalvaInBozza As Boolean = False
        Private _Inoltra As Boolean = False
        Private _InVisione As Boolean = False
        Private _Elimina As Boolean = False
        Private _GenerazioneAutomatica As Boolean = False
        Private _GenerazioneManuale As Boolean = False
        Private _Generati As Boolean = False
        Private _Lavorati As Boolean = False
        Private _ProteggiVecchi As Boolean = False

        Public Property ProteggiVecchi() As Boolean
            Get
                Return _ProteggiVecchi
            End Get
            Set(ByVal Value As Boolean)
                _ProteggiVecchi = Value
            End Set
        End Property


        Public Property Lavorati() As Boolean
            Get
                Return _Lavorati
            End Get
            Set(ByVal Value As Boolean)
                _Lavorati = Value
            End Set
        End Property

        Public Property Generati() As Boolean
            Get
                Return _Generati
            End Get
            Set(ByVal Value As Boolean)
                _Generati = Value
            End Set
        End Property

        Public Property Prosegui() As Boolean
            Get
                Return (Me._Prosegui)
            End Get
            Set(ByVal Value As Boolean)
                Me._Prosegui = Value
            End Set
        End Property

        Public Property Indietro() As Boolean
            Get
                Return (Me._Indietro)
            End Get
            Set(ByVal Value As Boolean)
                Me._Indietro = Value
            End Set
        End Property

        Public Property SalvaInBozza() As Boolean
            Get
                Return (Me._SalvaInBozza)
            End Get
            Set(ByVal Value As Boolean)
                Me._SalvaInBozza = Value
            End Set
        End Property

        Public Property Inoltra() As Boolean
            Get
                Return (Me._Inoltra)
            End Get
            Set(ByVal Value As Boolean)
                Me._Inoltra = Value
            End Set
        End Property

        Public Property InVisione() As Boolean
            Get
                Return (Me._InVisione)
            End Get
            Set(ByVal Value As Boolean)
                Me._InVisione = Value
            End Set
        End Property

        Public Property Elimina() As Boolean
            Get
                Return (Me._Elimina)
            End Get
            Set(ByVal Value As Boolean)
                Me._Elimina = Value
            End Set
        End Property

        Public Property GenerazioneAutomatica() As Boolean
            Get
                Return (Me._GenerazioneAutomatica)
            End Get
            Set(ByVal Value As Boolean)
                Me._GenerazioneAutomatica = Value
            End Set
        End Property
        Public Property GenerazioneManuale() As Boolean
            Get
                Return (Me._GenerazioneManuale)
            End Get
            Set(ByVal Value As Boolean)
                Me._GenerazioneManuale = Value
            End Set
        End Property
        Public Property Annulla() As Boolean
            Get
                Return (Me._Annulla)
            End Get
            Set(ByVal Value As Boolean)
                Me._Annulla = Value
            End Set
        End Property

        Public Property Inserisci() As Boolean
            Get
                Return (Me._Inserisci)
            End Get
            Set(ByVal Value As Boolean)
                Me._Inserisci = Value
            End Set
        End Property

        Public Property Modifica() As Boolean
            Get
                Return (Me._Modifica)
            End Get
            Set(ByVal Value As Boolean)
                Me._Modifica = Value
            End Set
        End Property

        Public Property Obbligatorio() As Boolean
            Get
                Return (Me._Obbligatorio)
            End Get
            Set(ByVal Value As Boolean)
                Me._Obbligatorio = Value
            End Set
        End Property

        Public Property Visualizza() As Boolean
            Get
                Return (Me._Visualizza)
            End Get
            Set(ByVal Value As Boolean)
                Me._Visualizza = Value
            End Set
        End Property

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Visualizza", "Visualizza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Inserisci", "Inserisci")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Inserimento", "Inserisci")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Modifica", "Modifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Annulla", "Annulla")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Obbligatorio", "Obbligatorio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Elimina", "Elimina")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SoloGenerati", "Generati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Lavorati", "Lavorati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InVisione", "InVisione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SalvaInBozza", "SalvaInBozza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Inoltra", "Inoltra")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Prosegui", "Prosegui")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ProteggiVecchi", "ProteggiVecchi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_Visualizza", "Visualizza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_MostraPulsanti", "Inserisci")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MostraPulsanti", "Inserisci")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_Modifica", "Modifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_ProteggiVecchi", "ProteggiVecchi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_SoloGenerati", "Generati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_AggiuntaObbligatoria", "Obbligatorio")
        End Sub
        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_Visualizza", "Visualizza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Inserisci", "Inserisci")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Inserimento", "Inserisci")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_MostraPulsanti", "Inserisci")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_Modifica", "Modifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Annulla", "Annulla")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_AggiuntaObbligatoria", "Obbligatorio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Elimina", "Elimina")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_SoloGenerati", "Generati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Lavorati", "Lavorati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InVisione", "InVisione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SalvaInBozza", "SalvaInBozza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Inoltra", "Inoltra")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Prosegui", "Prosegui")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_ProteggiVecchi", "ProteggiVecchi")
            Return _dr
        End Function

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

       
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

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


    End Class
End Namespace
