Imports SAServices.Entity.Base
Imports SAApplication.Oggetti

Namespace Converter
    Public Interface IConverter
        Function ImportEntity(ByVal _Aobj As EntityBase, ByVal _Gobj As IOggetto) As IOggetto
        Function ExportEntity(ByVal _Gobj As IOggetto, ByVal _Aobj As EntityBase) As EntityBase
        Function ExportEntityLite(ByVal _Gobj As IOggetto, ByVal _Aobj As EntityBase) As EntityBase
        Function MapField() As Dictionary(Of String, String)
    End Interface
End Namespace
