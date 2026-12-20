Imports System

Namespace DynamicData
    ''' <summary> 
    ''' An attribute used to specify the filtering behavior for a column. 
    ''' </summary> 
    <AttributeUsage(AttributeTargets.[Property] Or AttributeTargets.Field, AllowMultiple:=False)> _
    Public NotInheritable Class FilterAttribute
        Inherits Attribute
        Implements IComparable(Of FilterAttribute)


        Friend Shared [Default] As New FilterAttribute()

        Public Sub New()
            Enabled = True
            Order = 0
        End Sub

        ''' <summary> 
        ''' Value indicating which filter control to use. 
        ''' </summary> 
        Private _FilterControl As String
        Public Property FilterControl() As String
            Get
                Return _FilterControl
            End Get
            Set(ByVal value As String)
                _FilterControl = value
            End Set
        End Property

        ''' <summary> 
        ''' The ordering of a filter. Negative values are allowed. 
        ''' </summary> 
        Private _Order As Integer
        Public Property Order() As Integer
            Get
                Return _Order
            End Get
            Set(ByVal value As Integer)
                _Order = value
            End Set
        End Property

        ''' <summary> 
        ''' Enable or disable filtering on this column. 
        ''' </summary> 
        Private _Enabled As Boolean
        Public Property Enabled() As Boolean
            Get
                Return _Enabled
            End Get
            Set(ByVal value As Boolean)
                _Enabled = value
            End Set
        End Property

#Region "IComparable Members"

        Public Function CompareTo(ByVal other As FilterAttribute) As Integer Implements System.IComparable(Of FilterAttribute).CompareTo
            Return Order - DirectCast(other, FilterAttribute).Order
        End Function

#End Region


    End Class
End Namespace
