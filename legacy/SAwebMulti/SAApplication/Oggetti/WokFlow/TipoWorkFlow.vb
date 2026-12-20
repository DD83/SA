Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports System.Text
Imports System.Reflection

Namespace Oggetti.EntitaWorkFlow
    <Serializable()> _
    Public Class TipoWorkFlow
        Implements ICloneable, IOggetto, IDinamica

        Dim _StrSql As StringBuilder

#Region "Costruttori"
        Sub New()
            Me.Categoria = New TipoGenerico(TipoGenerico.TipiGenerici.CategoriaWorkFlow)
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

        Private _Codice As String
        Private _Nome As String
        Private _IDCommittente As Integer?
        Private _Organigramma As Organigramma
        'Private _IDCategoriaWorkflow As Integer?
        Private _Visibile As Boolean?
        Private _WikiHelpID As String
        Private _Passi As CollezionePassi(Of Passo)
        Private _TempoMassimo As Integer?
        Private _Categoria As TipoGenerico

        Public Property Categoria() As TipoGenerico
            Get
                Return _Categoria
            End Get
            Set(ByVal Value As TipoGenerico)
                _Categoria = Value
            End Set
        End Property





        Public Property TempoMassimo() As Integer?
            Get
                Return (Me._TempoMassimo)
            End Get
            Set(ByVal Value As Integer?)
                Me._TempoMassimo = Value
            End Set
        End Property

        Public Property Passi() As CollezionePassi(Of Passo)
            Get
                Return Me._Passi
            End Get
            Set(ByVal value As CollezionePassi(Of Passo))
                Me._Passi = value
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
        Public Property Nome() As String
            Get
                Return (Me._Nome)
            End Get
            Set(ByVal Value As String)
                Me._Nome = Value
            End Set
        End Property
        Public Property IDCommittente() As Integer?
            Get
                Return (Me._IDCommittente)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDCommittente = Value
            End Set
        End Property
        Public Property Organigramma() As Organigramma
            Get
                Return (Me._Organigramma)
            End Get
            Set(ByVal Value As Organigramma)
                Me._Organigramma = Value
            End Set
        End Property
        'Public Property IDCategoriaWorkflow() As Integer?
        '    Get
        '        Return (Me._IDCategoriaWorkflow)
        '    End Get
        '    Set(ByVal Value As Integer?)
        '        Me._IDCategoriaWorkflow = Value
        '    End Set
        'End Property
        Public Property Visibile() As Boolean?
            Get
                Return (Me._Visibile)
            End Get
            Set(ByVal Value As Boolean?)
                Me._Visibile = Value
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

        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDWorkflow", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStato", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeTipoWorkFlow", "Nome")
            DataUtility.PutCampoDBInProprieta(Me.Organigramma, _dr, "IDOrganigramma", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "IDCategoriaWorkFlow", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "CategoriaWorkFlow", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneTipoWorkFlow", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceTipoWorkFlow", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Visibile", "Visibile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "WikiHelpID", "WikiHelpID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TempoMassimo", "TempoMassimo")
        End Sub
        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDWorkflow", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStato", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Organigramma, _dr, "IDOrganigramma", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Categoria, _dr, "IDCategoriaWorkFlow", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Categoria, _dr, "CategoriaWorkFlow", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Visibile", "Visibile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "WikiHelpID", "WikiHelpID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TempoMassimo", "TempoMassimo")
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
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return Me._Sicurezza
            End Get
            Set(ByVal value As Sicurezza)
                Me._Sicurezza = value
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
        Private _ListaTipologiaCampi As List(Of Campo)
#End Region


#Region "Metodi Oggetto"
#End Region

#Region "Interfaccia ICloneable"

        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As TipoWorkFlow = DirectCast(Activator.CreateInstance(t), TipoWorkFlow)
            newObject.Codice = Me.Codice
            newObject.Nome = Me.Nome
            newObject.Descrizione = Me.Descrizione
            newObject.DataCreazione = Me.DataCreazione
            newObject.DataCancellazione = Me.DataCancellazione
            newObject.Visibile = Me.Visibile
            newObject.WikiHelpID = Me.WikiHelpID
            Return newObject
        End Function

#End Region


#Region "Metodi Shared"

#End Region

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property
    End Class


End Namespace