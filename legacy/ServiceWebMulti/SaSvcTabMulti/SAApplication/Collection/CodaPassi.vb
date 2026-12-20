Imports SAApplication.Oggetti.EntitaWorkFlow
Namespace Collezioni
    Public Class CodaPassi(Of T)
        Inherits Coda
        Public Overloads Sub Enqueue(ByVal _passo As Passo)
            Dim _passi As New List(Of Passo)
            _passi.Add(_passo)
            Me.Enqueue(_passi)
        End Sub

    End Class
End Namespace
