
Namespace Eccezioni
    Public Class GretaEasyEccezione
        Inherits System.Exception

        Private _Type As TipiErrore = TipiErrore.NULL

        Public Enum TipiErrore
            NULL = 0
            SQL = 1
            NULL_POINTER = 2
            NOT_FOUND = 3
            CAST = 4
            TARGET = 5
            GENERIC = 6
            'NOT_FOUND_CONTACT = 7
            NOT_FOUND_PUSH = 8
        End Enum

        Public Sub New(ByVal exce As String, ByVal _type As TipiErrore)
            MyBase.New(exce)

            Me.Type = _type
        End Sub

        Public Property Type() As TipiErrore
            Get
                Return _Type
            End Get
            Set(ByVal value As TipiErrore)
                _Type = value
            End Set
        End Property

    End Class
End Namespace
