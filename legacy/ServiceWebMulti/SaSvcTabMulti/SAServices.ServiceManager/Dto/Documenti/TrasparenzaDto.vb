Imports SAApplication
Imports System.Text
Imports SAServices.ServiceManager.Converter
Imports SAServices.Entity.Model.Documenti
Imports SAServices.Entity.Model.Anagrafica
Imports SAServices.ServiceManager.Dto.ComponentiDocumenti
Imports SAServices.Entity.Model.ComponentiDocumenti

Namespace Dto.Documenti
    Public Class TrasparenzaDto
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
                _StrSql.Append("Select * from CROSS_TRASPARENZA where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim _DR As DataRow = DT.NewRow
                Dim _converter As New TrasparenzaConverter
                _DR = FromObjectToDataRow(_DR, _ServObj, _converter)
                DT.Rows.Add(_DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ServObj.ID = CInt(DM.ExScalarSql("select @@identity"))
                Dim _Trasparenza As ModuloTrasparenza = DirectCast(_ServObj, ModuloTrasparenza)

                Dim _VeicoloDto As New VeicoloTrasparenzaDto(DM)
                For Each _Veicolo As VeicoloTrasparenza In _Trasparenza.ListaVeicoliTrasparenza
                    _Veicolo.IDDatiDocumento = _Trasparenza.IDDatiDocumento
                    _Veicolo.Protocollo = _Trasparenza.Protocollo
                    _Veicolo.IDUtenteInserimento = _Trasparenza.IDUtenteInserimento
                    _Veicolo.DataInserimento = _Trasparenza.DataInserimento
                    _Veicolo.IDUtenteOperatore = _Trasparenza.IDUtenteOperatore
                    _Veicolo.DataOperazione = _Trasparenza.DataOperazione
                    _VeicoloDto.Insert(_Veicolo)
                Next
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _ServObj
        End Function

        Public Overrides Function Update(ByVal _ServObj As Entity.Base.EntityBase) As Entity.Base.EntityBase
            '    If Me.DM IsNot Nothing Then
            '        Dim _StrSql As New StringBuilder
            '        Dim ServTrasp As ModuloTrasparenza = DirectCast(_ServObj, ModuloTrasparenza)
            '        _StrSql.Append("Select * from CROSS_TRASPARENZA where IDDatiDocumento=" & ServTrasp.IDDatiDocumento.ToString)
            '        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            '        If DT.Rows.Count > 0 Then
            '            Dim _DR As DataRow = DT.Rows(0)
            '            Dim _converter As New TrasparenzaConverter
            '            _DR = FromObjectToDataRow(_DR, _ServObj, _converter)
            '            DM.UpdateDataTable(DT, _StrSql.ToString)
            '            Dim _VeicoloDto As New VeicoloTrasparenzaDto(DM)
            '            For Each _Veicolo As VeicoloTrasparenza In ServTrasp.ListaVeicoliTrasparenza
            '                _Veicolo.IDDatiDocumento = ServTrasp.IDDatiDocumento
            '                _Veicolo.Protocollo = ServTrasp.Protocollo
            '                _Veicolo.IDUtenteInserimento = ServTrasp.IDUtenteInserimento
            '                _Veicolo.DataInserimento = ServTrasp.DataInserimento
            '                _Veicolo.IDUtenteOperatore = ServTrasp.IDUtenteOperatore
            '                _Veicolo.DataOperazione = ServTrasp.DataOperazione
            '                _VeicoloDto.Update(_Veicolo)
            '            Next
            '        Else
            '            Insert(_ServObj)
            '        End If

            '    Else
            '        Throw New Errors.SQLException("DataManager non inizializzato")
            '    End If
            '    Return _ServObj
        End Function
        Public Function GetObjectFromNumber(ByVal _IDUtente As Integer, ByVal _ProtocolloServObj As String) As Entity.Base.EntityBase
            Dim _Trasparenza As New Trasparenza
            If Me.DM IsNot Nothing Then
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select *")
                _StrSql.Append(" from ")
                _StrSql.Append(" CROSS_TRASPARENZA CT")
                _StrSql.Append(" LEFT OUTER JOIN CROSS_VEICOLITRASPARENZA CVT ON CT.IDDatiDocumento=CVT.IDDatiDocumento")
                _StrSql.Append(" LEFT OUTER JOIN CROSS_VEICOLI CV ON CVT.IDDatiDocumento=CV.IDDatiDocumento")
                _StrSql.Append(" where")
                _StrSql.Append(" CT.Protocollo=" & _ProtocolloServObj)
                _Trasparenza = FillObject(_StrSql.ToString)
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Trasparenza
        End Function
        Public Overrides Function GetObject(ByVal _IDUtente As Integer, ByVal _IDServObj As Integer) As Entity.Base.EntityBase
            Dim _Trasparenza As New Trasparenza
            If Me.DM IsNot Nothing Then
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select *")
                _StrSql.Append(" from ")
                _StrSql.Append(" CROSS_TRASPARENZA CT")
                _StrSql.Append(" LEFT OUTER JOIN CROSS_VEICOLITRASPARENZA CVT ON CT.IDDatiDocumento=CVT.IDDatiDocumento")
                _StrSql.Append(" LEFT OUTER JOIN CROSS_VEICOLI CV ON CVT.IDDatiDocumento=CV.IDDatiDocumento")
                _StrSql.Append(" where")
                _StrSql.Append(" CT.IDDatiDocumento=" & _IDServObj)
                _Trasparenza = FillObject(_StrSql.ToString)
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Trasparenza
        End Function
        Private Function FillObject(ByVal _StrSql As String) As Trasparenza
            Dim _Trasparenza As New Trasparenza
            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            If DT.Rows.Count = 0 Then
                Throw New Errors.NotFoundException("Pratica non trovata per l'ID richiesto")
            Else
                _Trasparenza = Me.FromDataRowToObject(DT.Rows(0), _Trasparenza, New TrasparenzaConverter)
                If _Trasparenza.ListaVeicoliTrasparenza Is Nothing Then _Trasparenza.ListaVeicoliTrasparenza = New List(Of VeicoloTrasparenza)

                For Each DR As DataRow In DT.Rows
                    If DR("IDVeicoloTrasparenza") IsNot DBNull.Value Then
                        Dim _IDApp As Integer = DR("IDVeicoloTrasparenza")
                        If _Trasparenza.ListaVeicoliTrasparenza.FindIndex(Function(_Ve) _Ve.ID = _IDApp) = -1 Then
                            Dim _Veicolo As New VeicoloTrasparenza
                            _Veicolo = Me.FromDataRowToObject(DR, _Veicolo, New VeicoloTrasparenzaConverter)
                            _Veicolo.Veicolo = New Veicolo
                            _Veicolo.Veicolo = Me.FromDataRowToObject(DR, _Veicolo.Veicolo, New VeicoloConverter)
                            _Trasparenza.ListaVeicoliTrasparenza.Add(_Veicolo)
                        End If
                    End If
                Next
            End If
            Return _Trasparenza
        End Function
    End Class
End Namespace
