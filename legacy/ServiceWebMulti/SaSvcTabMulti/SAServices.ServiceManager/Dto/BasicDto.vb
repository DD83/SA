Imports SAApplication
Imports SAServices.Entity.Base
Imports SAServices.ServiceManager.Converter
Imports System.Reflection
Imports System.Data.SqlClient

Namespace Dto
    Public MustInherit Class BasicDto
        Public Property DM As DataManager
        Public Sub New(ByVal _DM As DataManager)
            Me.DM = _DM
        End Sub

       

        Public Function FromDataRowToObject(ByVal _DR As DataRow, ByVal _Aobj As EntityBase, ByVal _Converter As IConverter) As EntityBase
            Dim _MapFields As Dictionary(Of String, String) = _Converter.MapField()
            For Each _key As String In _MapFields.Keys
                _Aobj = Utility.GestioneOggetti.PutCampoDBInProprieta(_Aobj, _DR, _MapFields(_key), _key)
            Next
            Return _Aobj
        End Function
        Public Function FromObjectToDataRow(ByVal _DR As DataRow, ByVal _Aobj As EntityBase, ByVal _Converter As IConverter) As DataRow
            Dim _MapFields As Dictionary(Of String, String) = _Converter.MapField()
            For Each _key As String In _MapFields.Keys
                _DR = Utility.GestioneOggetti.PutProprietaInCampoDB(_Aobj, _DR, _MapFields(_key), _key)
            Next
            Return _DR
        End Function
        Public MustOverride Function Insert(ByVal _ServObj As EntityBase) As EntityBase
        Public MustOverride Function Update(ByVal _ServObj As EntityBase) As EntityBase
        Public MustOverride Function Delete(ByVal _ServObj As EntityBase) As EntityBase
        Public MustOverride Function GetObject(ByVal _IDUtente As Integer, ByVal _IDServObj As Integer) As EntityBase
    End Class
End Namespace