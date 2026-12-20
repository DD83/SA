Imports System.Runtime.Serialization
Namespace Base
    <DataContract()> _
       <Serializable()> _
    Public MustInherit Class EntityBase
        Implements IEntityBase

        <DataMember()>
        Public Property ID() As Integer?
        <DataMember()>
        Public Property IDUtenteOperatore() As Integer?
        <DataMember()>
        Public Property DataOperazione() As DateTime?
        <DataMember()>
        Public Property IDUtenteInserimento() As Integer?
        <DataMember()>
        Public Property DataInserimento() As DateTime?
        <DataMember()>
        Public Property IDUtenteCancellazione() As Integer?
        <DataMember()>
        Public Property DataCancellazione() As DateTime?
#Region "IEntityBase Members"
        Public Property UniqueKey() As Guid? Implements IEntityBase.UniqueKey
        Public ReadOnly Property [Error]() As String Implements System.ComponentModel.IDataErrorInfo.[Error]
            Get
                Return String.Empty
            End Get
        End Property
        Default Public ReadOnly Property Item(ByVal columnName As String) As String Implements System.ComponentModel.IDataErrorInfo.Item
            Get
                Return String.Empty
            End Get
        End Property

        Public Overrides Function GetHashCode() As Integer Implements IEntityBase.GetHashCode
            Return UniqueKey.GetHashCode()
        End Function

        Public Overloads Function Equals(ByVal other As IEntityBase) As Boolean Implements IEntityBase.Equals
            If ReferenceEquals(Nothing, other) Then
                Return False
            End If
            If ReferenceEquals(Me, other) Then
                Return True
            End If
            Return other.UniqueKey.Equals(UniqueKey)
        End Function

#End Region

        Public Overrides Function Equals(ByVal obj As Object) As Boolean
            Return MyBase.Equals(obj)
        End Function

    End Class
End Namespace
