Imports System
Imports System.Collections.Generic
Namespace Utility
    Public Class GenericComparer(Of T)
        Implements IComparer(Of T)
        Public Sub New(ByVal NomeProprieta As String, ByVal TipoComparazione As TipiComparazioni)
            Me.Proprieta = New Dictionary(Of String, TipiComparazioni)
            Me.Proprieta.Add(NomeProprieta, TipoComparazione)
        End Sub
        Public Sub New(ByVal NomiProprieta As Dictionary(Of String, TipiComparazioni))
            Me.Proprieta = NomiProprieta
        End Sub
        Private _Proprieta As New Dictionary(Of String, TipiComparazioni)
        Public Enum TipiComparazioni
            ComparazioneDate
            ComparazioneNumeri
            ComparazioneStringhe
        End Enum

        Public Property Proprieta() As Dictionary(Of String, TipiComparazioni)
            Get
                Return _Proprieta
            End Get
            Set(ByVal Value As Dictionary(Of String, TipiComparazioni))
                _Proprieta = Value
            End Set
        End Property
       
        Public Function ComparaProp(ByVal NomeProp As String, ByVal TipoComp As TipiComparazioni, ByVal x As T, ByVal y As T) As Integer
            Select Case TipoComp
                Case GenericComparer(Of T).TipiComparazioni.ComparazioneDate
                    Dim dta As Date? = GestioneOgetti.LeggiProprieta(y, NomeProp)
                    Dim dtda As Date? = GestioneOgetti.LeggiProprieta(x, NomeProp)
                    If dta Is Nothing OrElse dta = Date.MinValue Then Return 1
                    If dtda Is Nothing OrElse dtda = Date.MinValue Then Return -1
                    Return DateDiff(DateInterval.Second, dtda.Value, dta.Value)
                Case GenericComparer(Of T).TipiComparazioni.ComparazioneNumeri
                    Return GestioneOgetti.LeggiProprieta(x, NomeProp) - GestioneOgetti.LeggiProprieta(y, NomeProp)
                Case Else
                    Return DirectCast(GestioneOgetti.LeggiProprieta(x, NomeProp), String).CompareTo(DirectCast(GestioneOgetti.LeggiProprieta(y, NomeProp), String))
            End Select
        End Function

        Public Function Compare(ByVal x As T, ByVal y As T) As Integer Implements System.Collections.Generic.IComparer(Of T).Compare
            Dim result As Integer = 0
            For Each NomeProp As String In Me.Proprieta.Keys
                result = ComparaProp(NomeProp, Me.Proprieta(NomeProp), x, y)
                If result <> 0 Then Return result
            Next
            Return result
        End Function
    End Class
End Namespace
