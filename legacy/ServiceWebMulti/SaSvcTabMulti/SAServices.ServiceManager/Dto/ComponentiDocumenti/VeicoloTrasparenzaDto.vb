Imports System.Text
Imports SAServices.ServiceManager.Converter
Imports SAServices.Entity.Model.ComponentiDocumenti
Imports SAServices.ServiceManager.Errors

Namespace Dto.ComponentiDocumenti
    Public Class VeicoloTrasparenzaDto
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
                Dim _VeicoloTr As VeicoloTrasparenza = DirectCast(_ServObj, VeicoloTrasparenza)
                _VeicoloTr.Veicolo.DataInserimento = _VeicoloTr.DataInserimento
                _VeicoloTr.Veicolo.IDDatiDocumento = _VeicoloTr.IDDatiDocumento
                _VeicoloTr.Veicolo.Protocollo = _VeicoloTr.Protocollo
                _VeicoloTr.Veicolo = (New Anagrafica.VeicoloDto(DM)).Insert(_VeicoloTr.Veicolo)
                Dim _StrSql As New StringBuilder
                _StrSql.Append("Select * from CROSS_VEICOLITRASPARENZA where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim _DR As DataRow = DT.NewRow
                Dim _converter As New VeicoloTrasparenzaConverter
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

                Dim _VeicoloTr As VeicoloTrasparenza = DirectCast(_ServObj, VeicoloTrasparenza)

                Try
                    Dim _veicoloMod As Entity.Model.Anagrafica.Veicolo = (New Anagrafica.VeicoloDto(DM)).GetObjectByTarga(Nothing, _VeicoloTr.Veicolo.Targa, _VeicoloTr.Protocollo)
                    _VeicoloTr.Veicolo.ID = _veicoloMod.ID
                Dim _StrSql As New StringBuilder
                    _StrSql.Append("Select * from CROSS_VEICOLITRASPARENZA where IDVeicolo=" & _VeicoloTr.Veicolo.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _VeicoloTr.Veicolo.DataInserimento = _VeicoloTr.DataInserimento
                    _VeicoloTr.Veicolo.IDDatiDocumento = _VeicoloTr.IDDatiDocumento
                    _VeicoloTr.Veicolo.Protocollo = _VeicoloTr.Protocollo

                    _VeicoloTr.Veicolo = (New Anagrafica.VeicoloDto(DM)).Update(_VeicoloTr.Veicolo)
                    Dim _DR As DataRow = DT.Rows(0)
                    Dim _converter As New VeicoloTrasparenzaConverter
                    _DR = FromObjectToDataRow(_DR, _ServObj, _converter)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New Errors.SQLException("Veicolo non trovato")
                End If
             Catch ex As NotFoundException
                Insert(_ServObj)
            End Try
                Else
            Throw New Errors.SQLException("DataManager non inizializzato")
                End If
            Return _ServObj
        End Function
        Public Overrides Function GetObject(ByVal _IDUtente As Integer, ByVal _IDServObj As Integer) As Entity.Base.EntityBase
            Dim _Veicolo As New VeicoloTrasparenza
            If Me.DM IsNot Nothing Then

            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Veicolo
        End Function
    End Class
End Namespace
