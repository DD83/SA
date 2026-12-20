Imports System
Namespace Utility
    Public Class BinderAttribute
        Inherits Attribute
        Private _Binder As String

        Public Sub New()

        End Sub

        Public Sub New(ByVal Binder As String)
            Me.Binder = Binder
        End Sub
        Public Property Binder() As String
            Get
                Return _Binder
            End Get
            Set(ByVal Value As String)
                _Binder = Value
            End Set
        End Property



    End Class
End Namespace
