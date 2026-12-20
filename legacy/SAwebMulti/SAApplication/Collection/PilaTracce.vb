Imports SAApplication.Oggetti.EntitaWorkFlow
Namespace Collezioni
    <Serializable()> _
    Public Class PilaTracce(Of T)
        Inherits Pila
        Public Overloads Sub Push(ByVal _Traccia As Traccia)
            Dim _Tracce As New List(Of Traccia)
            _Tracce.Add(_Traccia)
            Me.Push(_Tracce)
        End Sub
        Public Function GetTraccia(ByVal _Traccia As Traccia) As Traccia
            For Each _Traccie As List(Of Traccia) In Me
                Dim _TracciaRet As Traccia = _Traccie.FindLast(Function(TR) TR.ID = _Traccia.ID)
                If _TracciaRet IsNot Nothing Then Return _TracciaRet
            Next
            Return Nothing
        End Function

        Public Function GetTraccia(ByVal _Passo As Passo) As Traccia

            For Each _Traccie As List(Of Traccia) In Me
                Dim _Traccia As Traccia = _Traccie.Find(Function(TR) TR.IDPasso = _Passo.ID)
                If _Traccia IsNot Nothing Then Return _Traccia
            Next
            Return Nothing
        End Function
        Public Function GetTraccia(ByVal _IDPasso As Integer) As Traccia

            For Each _Traccie As List(Of Traccia) In Me
                Dim _Traccia As Traccia = _Traccie.FindLast(Function(TR) TR.IDPasso = _IDPasso)
                If _Traccia IsNot Nothing Then Return _Traccia
            Next
            Return Nothing
        End Function

        Public Function GetTraccia(ByVal _IDPasso As Integer, ByVal Stato As String) As Traccia

            For Each _Traccie As List(Of Traccia) In Me
                Dim _Traccia As Traccia = _Traccie.FindLast(Function(TR) TR.IDPasso = _IDPasso And TR.Stato = Stato)
                If _Traccia IsNot Nothing Then Return _Traccia
            Next
            Return Nothing
        End Function
        Public Function GetTracciaFiglie(ByVal _IDTraccia As Integer) As List(Of Traccia)
            Dim _TraccieFiglie As New List(Of Traccia)
            For Each _Traccie As List(Of Traccia) In Me
                Dim _TraccieF As List(Of Traccia) = _Traccie.FindAll(Function(TR) TR.IDTracciaPrecedente.HasValue AndAlso TR.IDTracciaPrecedente = _IDTraccia)
                If _TraccieF IsNot Nothing Then
                    _TraccieFiglie.AddRange(_TraccieF)
                End If
            Next
            Return _TraccieFiglie
        End Function

        Public Function ToList() As List(Of Traccia)
            Dim _TraccieFiglie As New List(Of Traccia)
            For Each _Traccie As List(Of Traccia) In Me
                _TraccieFiglie.AddRange(_Traccie)
            Next
            Return _TraccieFiglie
        End Function

    End Class
End Namespace
