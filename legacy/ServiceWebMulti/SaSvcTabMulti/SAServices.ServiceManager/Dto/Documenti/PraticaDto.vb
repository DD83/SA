Imports SAApplication
Imports System.Text
Imports SAServices.ServiceManager.Converter
Imports SAServices.Entity.Model.Documenti
Imports SAServices.Entity.Model.Anagrafica
Imports SAServices.ServiceManager.Dto.Anagrafica

Namespace Dto.Documenti
    Public Class PraticaDto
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
                _StrSql.Append("Select * from CROSS_PRATICHE where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim _DR As DataRow = DT.NewRow
                Dim _converter As New PraticaConverter
                _DR = FromObjectToDataRow(_DR, _ServObj, _converter)
                DT.Rows.Add(_DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _ServObj.ID = CInt(DM.ExScalarSql("select @@identity"))
                Dim _Pratica As Pratica = DirectCast(_ServObj, Pratica)
                Dim _CloDto As New CloDto(DM)
                'For Each _CLO As CentroLogisticoOperativo In _Pratica.ListaCLO
                '    _CLO.IDDatiDocumento = _Pratica.ID
                '    _CLO.Protocollo = _Pratica.Protocollo
                '    _CLO.IDUtenteInserimento = _Pratica.IDUtenteInserimento
                '    _CLO.DataInserimento = _Pratica.DataInserimento
                '    _CLO.IDUtenteOperatore = _Pratica.IDUtenteOperatore
                '    _CLO.DataOperazione = _Pratica.DataOperazione
                '    _CloDto.Insert(_CLO)
                'Next
                Dim _VeicoloDto As New VeicoloDto(DM)
                For Each _Veicolo As Veicolo In _Pratica.ListaVeicoli
                    _Veicolo.IDDatiDocumento = _Pratica.ID
                    _Veicolo.Protocollo = _Pratica.Protocollo
                    _Veicolo.IDUtenteInserimento = _Pratica.IDUtenteInserimento
                    _Veicolo.DataInserimento = _Pratica.DataInserimento
                    _Veicolo.IDUtenteOperatore = _Pratica.IDUtenteOperatore
                    _Veicolo.DataOperazione = _Pratica.DataOperazione
                    _VeicoloDto.Insert(_Veicolo)
                Next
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
            Dim _Pratica As New Pratica
            If Me.DM IsNot Nothing Then
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select *")
                _StrSql.Append(" from ")
                _StrSql.Append(" CROSS_PRATICHE CP")
                _StrSql.Append(" LEFT OUTER JOIN CROSS_CLOPRATICHE CCP ON CP.IDPratica=CCP.IDPratica")
                _StrSql.Append(" LEFT OUTER JOIN CROSS_VEICOLI CV ON CP.IDPratica=CV.IDPratica")
                _StrSql.Append(" where")
                _StrSql.Append(" CP.IDPratica=" & _IDServObj)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count = 0 Then
                    Throw New Errors.NotFoundException("Pratica non trovata per l'ID richiesto")
                Else
                    _Pratica = Me.FromDataRowToObject(DT.Rows(0), _Pratica, New PraticaConverter)
                    'If _Pratica.ListaCLO Is Nothing Then _Pratica.ListaCLO = New List(Of CentroLogisticoOperativo)
                    'If _Pratica.ListaVeicoli Is Nothing Then _Pratica.ListaVeicoli = New List(Of Veicolo)
                    'For Each DR As DataRow In DT.Rows
                    '    If DR("IDClo") IsNot DBNull.Value Then
                    '        Dim _IDApp As Integer = DR("IDCLOPratica")
                    '        If _Pratica.ListaCLO.FindIndex(Function(_CLO1) _CLO1.ID = _IDApp) = -1 Then
                    '            Dim _CLO As New CentroLogisticoOperativo
                    '            _CLO = Me.FromDataRowToObject(DR, _CLO, New CLOConverter)
                    '            _Pratica.ListaCLO.Add(_CLO)
                    '        End If

                    '    End If
                    'Next
                    For Each DR As DataRow In DT.Rows
                        If DR("IDVeicolo") IsNot DBNull.Value Then
                            Dim _IDApp As Integer = DR("IDVeicolo")
                            If _Pratica.ListaVeicoli.FindIndex(Function(_Ve) _Ve.ID = _IDApp) = -1 Then
                                Dim _Veicolo As New Veicolo
                                _Veicolo = Me.FromDataRowToObject(DR, _Veicolo, New VeicoloConverter)
                                _Pratica.ListaVeicoli.Add(_Veicolo)
                            End If
                        End If
                    Next
                End If
            Else
                Throw New Errors.SQLException("DataManager non inizializzato")
            End If
            Return _Pratica
        End Function
    End Class
End Namespace
