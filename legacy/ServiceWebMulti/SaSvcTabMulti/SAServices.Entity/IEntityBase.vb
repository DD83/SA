Imports System.ComponentModel

Public Interface IEntityBase
	Inherits IDataErrorInfo
    Property UniqueKey() As Guid?

    Overloads Function GetHashCode() As Integer

	Overloads Function Equals(other As IEntityBase) As Boolean
End Interface
