Namespace Collezioni
    <Serializable()> _
    Public Class Pila
        Inherits Stack

        Public Function PilaAttuale(ByVal _object As Object) As Pila
            Dim _PilaAttuale As Pila = Me.Clone
            For Each _Elemento As Object In _PilaAttuale
                If _Elemento.Equals(_object) Then
                    Return _PilaAttuale
                End If
                _PilaAttuale.Pop()
            Next
            Return _PilaAttuale
        End Function
        Public Function PilaResidua(ByVal _object As Object) As Pila
            Dim _PilaAttuale As Pila = Me.PilaAttuale(_object)
            _PilaAttuale.Pop()
            Return _PilaAttuale
        End Function
    End Class
End Namespace
