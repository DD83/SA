Imports System.Text
Imports SAServices.ServiceManager.Converter
Imports SAServices.Entity.Model.Anagrafica

Namespace Dto.Anagrafica
    Public Class VeicoloDto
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
                _StrSql.Append("Select * from CROSS_VEICOLI where 1=2")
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
                Dim _StrSql As New StringBuilder
                _StrSql.Append("Select * from CROSS_VEICOLI where IDVeicolo=" & _ServObj.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim _DR As DataRow = DT.Rows(0)
                    Dim _converter As New VeicoloConverter
                    _DR = FromObjectToDataRow(_DR, _ServObj, _converter)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New Errors.NotFoundException("Veicolo non trovato")
                End If
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _ServObj
        End Function
        Public Overrides Function GetObject(ByVal _IDUtente As Integer, ByVal _IDServObj As Integer) As Entity.Base.EntityBase
            Dim _Veicolo As New Veicolo
            If Me.DM IsNot Nothing Then
                Dim _StrSql As New StringBuilder
                _StrSql.Append("Select * from CROSS_VEICOLI where IDVeicolo=" & _IDServObj)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim _DR As DataRow = DT.Rows(0)
                    Dim _converter As New VeicoloConverter
                    _Veicolo = FromDataRowToObject(_DR, New Veicolo, _converter)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New Errors.NotFoundException("Veicolo non trovato")
                End If
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Veicolo
        End Function
        Public Function GetObjectByTarga(ByVal _IDUtente As Integer, ByVal _Targa As String, ByVal _Protocollo As String) As Entity.Base.EntityBase
            Dim _Veicolo As New Veicolo
            If Me.DM IsNot Nothing Then
                Dim _StrSql As New StringBuilder
                _StrSql.Append("Select * from CROSS_VEICOLI where Targa='" & _Targa & "' AND Protocollo='" & _Protocollo & "'")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim _DR As DataRow = DT.Rows(0)
                    Dim _converter As New VeicoloConverter
                    _Veicolo = FromDataRowToObject(_DR, New Veicolo, _converter)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New Errors.NotFoundException("Veicolo non trovato")
                End If
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Veicolo
        End Function
    End Class
End Namespace
