Imports System.Text
Imports SAServices.ServiceManager.Converter
Imports SAServices.Entity.Model.Anagrafica

Namespace Dto.Anagrafica
    Public Class ElementoDanneggiatoDto
        Inherits BasicDto

        Public Sub New(ByVal _DM)
            MyBase.New(_DM)
        End Sub

        Public Overrides Function Delete(ByVal _ServObj As Entity.Base.EntityBase) As Entity.Base.EntityBase
            If Me.DM IsNot Nothing Then

            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _ServObj
        End Function

        Public Overrides Function Insert(ByVal _ServObj As Entity.Base.EntityBase) As Entity.Base.EntityBase
            If Me.DM IsNot Nothing Then
                Dim _StrSql As New StringBuilder
                _StrSql.Append("Select * from CROSS_ELEMENTIDANNEGGIATI where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim _DR As DataRow = DT.NewRow
                Dim _converter As New VeicoloConverter
                _DR = FromObjectToDataRow(_DR, _ServObj, _converter)
                DT.Rows.Add(_DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ServObj.ID = CInt(DM.ExScalarSql("select @@identity"))
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _ServObj
        End Function

        Public Overrides Function Update(ByVal _ServObj As Entity.Base.EntityBase) As Entity.Base.EntityBase
            If Me.DM IsNot Nothing Then

            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _ServObj
        End Function
        Public Overrides Function GetObject(ByVal _IDUtente As Integer, ByVal _IDServObj As Integer) As Entity.Base.EntityBase
            Dim _Veicolo As New Veicolo
            If Me.DM IsNot Nothing Then

            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Veicolo
        End Function
    End Class
End Namespace
