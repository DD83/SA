Imports System.Text
Imports System.Reflection
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Campo
#Region "Costruttori"
        Public Sub New(ByVal Label As String, ByVal Nome As String, ByVal TipoCampo As String, ByVal Controllo As String, ByVal Filler As String, ByVal Obbligatorio As Boolean, ByVal Modifica As Boolean)
            Me._Label = Label
            Me._Nome = Nome
            Me._TipoCampo = TipoCampo
            Me._Filler = Filler
            Me._Controllo = Controllo
            Me._Obbligatorio = Obbligatorio
            Me._Modifica = Modifica
            ' Me._DefaultValue = DefaultValue
        End Sub
        Public Sub New()

        End Sub
#End Region
#Region "Proprietà"
        Private _Label As String
        Private _Nome As String
        Private _TipoControllo As String
        Private _TipoCampo As String
        Private _Controllo As String
        Private _Filler As String
        Private _Obbligatorio As Boolean
        Private _Modifica As Boolean
        Private _DefaultValue As String
        Private _Libreria As String
        Private _Versione As String
        Private _ID As Integer?
        Private _Colonne As Integer?
        Private _Ordine As Integer?
        Private _DaVisualizzare As Boolean?
        Private _Daricercare As Boolean?


        Public Property DaVisualizzare() As Boolean?
            Get
                Return _DaVisualizzare
            End Get
            Set(ByVal Value As Boolean?)
                _DaVisualizzare = Value
            End Set
        End Property

        Public Property DaRicercare() As Boolean?
            Get
                Return _Daricercare
            End Get
            Set(ByVal Value As Boolean?)
                _Daricercare = Value
            End Set
        End Property

        Public Property Colonne() As Integer?
            Get
                Return _Colonne
            End Get
            Set(ByVal Value As Integer?)
                _Colonne = Value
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

        Public Property ID() As Integer?
            Get
                Return _ID
            End Get
            Set(ByVal Value As Integer?)
                _ID = Value
            End Set
        End Property

        Public Property Versione() As String
            Get
                Return _Versione
            End Get
            Set(ByVal Value As String)
                _Versione = Value
            End Set
        End Property

        Public Property Libreria() As String
            Get
                Return _Libreria
            End Get
            Set(ByVal Value As String)
                _Libreria = Value
            End Set
        End Property

        Public Property DefaultValue() As String
            Get
                Return _DefaultValue
            End Get
            Set(ByVal Value As String)
                _DefaultValue = Value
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

        Public Property Label() As String
            Get
                Return (Me._Label)
            End Get
            Set(ByVal Value As String)
                Me._Label = Value
            End Set
        End Property

        Public Property Nome() As String
            Get
                Return Me._Nome
            End Get
            Set(ByVal Value As String)
                Me._Nome = Value
            End Set
        End Property

        Public Property TipoCampo() As String
            Get
                Return Me._TipoCampo
            End Get
            Set(ByVal Value As String)
                Me._TipoCampo = Value
            End Set
        End Property

        Public Property TipoControllo() As String
            Get
                Return Me._TipoControllo
            End Get
            Set(ByVal Value As String)
                Me._TipoControllo = Value
            End Set
        End Property

        Public Property Controllo() As String
            Get
                Return Me._Controllo
            End Get
            Set(ByVal Value As String)
                Me._Controllo = Value
            End Set
        End Property

        Public Property Filler() As String
            Get
                Return Me._Filler
            End Get
            Set(ByVal Value As String)
                Me._Filler = Value
            End Set
        End Property
#End Region
    End Class
End Namespace
