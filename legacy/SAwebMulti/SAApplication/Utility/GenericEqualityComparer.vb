Imports System.Reflection
Imports System
Imports System.Collections.Generic
Namespace Utility
    Public Class GenericEqualityComparer(Of T)
        Implements IEqualityComparer(Of T)
        Public Sub New()

        End Sub
        Public Sub New(ByVal NomeProprieta As String)
            Me.Proprieta = NomeProprieta
        End Sub
        Private _Proprieta As String
        Public Enum TipiComparazioni
            ComparazioneDate
            ComparazioneNumeri
            ComparazioneStringhe
        End Enum
        Private _TipoComparazione As TipiComparazioni

        Public Property Proprieta() As String
            Get
                Return _Proprieta
            End Get
            Set(ByVal Value As String)
                _Proprieta = Value
            End Set
        End Property
        Public Function Equals1(ByVal x As T, ByVal y As T) As Boolean Implements System.Collections.Generic.IEqualityComparer(Of T).Equals
            If String.IsNullOrEmpty(Me.Proprieta) Then Me.Proprieta = "ID"
            'Return GestioneOgetti.LeggiProprieta(y, Me.Proprieta) = GestioneOgetti.LeggiProprieta(x, Me.Proprieta)
            Return GestioneOgetti.LeggiProprieta(y, Me.Proprieta).Equals(GestioneOgetti.LeggiProprieta(x, Me.Proprieta))

        End Function

        Public Function GetHashCode1(ByVal obj As T) As Integer Implements System.Collections.Generic.IEqualityComparer(Of T).GetHashCode
            Return Nothing
        End Function
    End Class
End Namespace


