Imports GretaEasyApplication.Eccezioni
Imports System.Text
Imports System.Reflection
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Campo
#Region "Costruttori"
        Public Sub New(ByVal Label As String, ByVal Nome As String, ByVal Tipo As String, ByVal Controllo As String, ByVal Filler As String, ByVal Obbligatorio As Boolean, ByVal Modifica As Boolean)
            Me._Label = Label
            Me._Nome = Nome
            Me._Tipo = Tipo
            Me._Filler = Filler
            Me._Controllo = Controllo
            Me._Obbligatorio = Obbligatorio
            Me._Modifica = Modifica
        End Sub
#End Region
#Region "Proprietà"
        Private _Label As String
        Private _Nome As String
        Private _Tipo As String
        Private _Controllo As String
        Private _Filler As String
        Private _Obbligatorio As Boolean
        Private _Modifica As Boolean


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

        Public ReadOnly Property Nome() As String
            Get
                Return Me._Nome
            End Get
        End Property

        Public ReadOnly Property Tipo() As String
            Get
                Return Me._Tipo
            End Get
        End Property

        Public ReadOnly Property Controllo() As String
            Get
                Return Me._Controllo
            End Get
        End Property

        Public ReadOnly Property Filler() As String
            Get
                Return Me._Filler
            End Get
        End Property

#End Region
    End Class
End Namespace
