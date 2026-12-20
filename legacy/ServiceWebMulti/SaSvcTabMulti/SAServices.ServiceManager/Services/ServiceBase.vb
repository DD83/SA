Imports SAServices.ServiceManager.Converter
Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports SAApp = SAApplication.Oggetti

Namespace Services
    Public MustInherit Class ServiceBase
       
        MustOverride Function CreateConverter() As IConverter
        MustOverride Function CreateServEnt() As Entity.Base.EntityBase
        MustOverride Function CreateGreta() As SAApplication.Oggetti.IOggetto
       
        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase) As SAApplication.Oggetti.IOggetto
            Dim Converter As IConverter = CreateConverter()
            Dim _Gobj As SAApplication.Oggetti.IOggetto = CreateGreta()
            _Gobj = Converter.ImportEntity(_Aobj, _Gobj)
            Converter = Nothing
            Return _Gobj
        End Function
        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto) As Entity.Base.EntityBase
            Dim Dto As IConverter = CreateConverter()
            Dim _Aobj As Entity.Base.EntityBase = CreateServEnt()
            _Aobj = Dto.ExportEntity(_Gobj, _Aobj)
            Dto = Nothing
            Return _Aobj
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto) As Entity.Base.EntityBase
            Dim Dto As IConverter = CreateConverter()
            Dim _Aobj As Entity.Base.EntityBase = CreateServEnt()
            _Aobj = Dto.ExportEntityLite(_Gobj, _Aobj)
            Dto = Nothing
            Return _Aobj
        End Function
    End Class
End Namespace
