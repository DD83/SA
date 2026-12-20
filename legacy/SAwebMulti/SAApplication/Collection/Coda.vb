
Namespace Collezioni
    Public Class Coda
        Inherits Queue
       
        Public Function CodaAttuale(ByVal _object As Object) As Coda
            Dim _CodaAttuale As Coda = Me.Clone
            For Each _Elemento As Object In _CodaAttuale
                If _Elemento.Equals(_object) Then
                    Return _CodaAttuale
                End If
                _CodaAttuale.Dequeue()
            Next
            Return _CodaAttuale
        End Function
        Public Function CodaResidua(ByVal _object As Object) As Coda
            Dim _CodaAttuale As Coda = Me.CodaAttuale(_object)
            _CodaAttuale.Dequeue()
            Return _CodaAttuale
        End Function
    End Class
End Namespace
