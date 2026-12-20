Imports GretaEasyApplication.Eccezioni
Imports System.Text
Imports System.Reflection
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class OggettoAnagrafica
        Implements IOggetto, IDinamica

        Dim _StrSql As StringBuilder

#Region "Costruttori"
        Public Sub New()

        End Sub
        Public Sub New(ByVal DM As DataManager, ByVal IDOggetto As Integer?)
            Me.DM = DM
            If Me.DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Me.ID = IDOggetto
            End If
        End Sub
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
        Public Property DM() As DataManager Implements IOggetto.DM
            Get
                Return _DM
            End Get
            Set(ByVal Value As DataManager)
                _DM = Value
            End Set
        End Property

        Public Overridable Sub Aggiorna() Implements IOggetto.Aggiorna

        End Sub
        Public Overridable Sub Elimina() Implements IOggetto.Elimina

        End Sub
        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto



        End Sub
        Public Overridable Sub Inserisci() Implements IOggetto.Inserisci

        End Sub
        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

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
        Public Overridable ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo) Implements IDinamica.ListaTipologiaCampi
            Get

            End Get
        End Property

        Public Overridable Function Ricerca() As System.Collections.Generic.List(Of IOggetto) Implements IDinamica.Ricerca

            If Me.DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
        End Function
#End Region


#Region "Shared Metodi"
        Public Shared Function GetOggettoAnagrafica(ByVal Codice As String, ByVal IDCommittente As Integer) As OggettoAnagrafica
            Dim DM As New DataManager
            Dim _AnagObject As OggettoAnagrafica = Nothing
            Try
                Dim _StrSql As New StringBuilder("")
                _StrSql.Append("SELECT * from OggettiAnagrafica Where CodiceOggetto='" & Codice & "' AND IDCommittente=" & IDCommittente)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    Dim _TipoOggetto As Type = Type.GetType(DR("ClasseOggetto").ToString)
                    Dim _ctr As ConstructorInfo = _TipoOggetto.GetConstructor(Type.EmptyTypes)
                    _AnagObject = DirectCast(_ctr.Invoke(New Object() {}), OggettoAnagrafica)
                    _AnagObject.Descrizione = DR("Nome").ToString
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _AnagObject
        End Function

#End Region


    End Class
End Namespace
