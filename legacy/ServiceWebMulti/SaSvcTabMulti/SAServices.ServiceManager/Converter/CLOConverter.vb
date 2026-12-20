Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti

Namespace Converter
    Public Class CLOConverter
        Inherits EntityBase
        Implements IConverter


        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity

            Dim _ServCentroLogisticoOperativo As ServMod.Anagrafica.CentroLogisticoOperativo
            If _Aobj Is Nothing Then
                _ServCentroLogisticoOperativo = New ServMod.Anagrafica.CentroLogisticoOperativo
            Else
                _ServCentroLogisticoOperativo = DirectCast(_Aobj, ServMod.Anagrafica.CentroLogisticoOperativo)
            End If
            Select Case True
                Case _Aobj.GetType Is GetType(GApp.Supporto.Anagrafica.Fornitore)
                Case Else
                    Dim _Intervento As GApp.Documenti.Componenti.InterventoPratica = DirectCast(_Gobj, GApp.Documenti.Componenti.InterventoPratica)
                    _ServCentroLogisticoOperativo.ID = _Intervento.ID
                    _ServCentroLogisticoOperativo.IdClo = _Intervento.Fornitore.ID
                    _ServCentroLogisticoOperativo.DataChiamata = _Intervento.DataChiamata
                    _ServCentroLogisticoOperativo.Principale = _Intervento.Principale
                    _ServCentroLogisticoOperativo.IDUtenteOperatore = _Intervento.IdUtente
                    _ServCentroLogisticoOperativo.DataOperazione = _Intervento.DataOperazione
                    _ServCentroLogisticoOperativo.IDUtenteCancellazione = _Intervento.IdUtenteCancellazione
                    _ServCentroLogisticoOperativo.DataCancellazione = _Intervento.DataCancellazione
            End Select


            Return _ServCentroLogisticoOperativo
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            If _Aobj IsNot Nothing Then
                Dim _ServCentroLogisticoOperativo As ServMod.Anagrafica.CentroLogisticoOperativo = DirectCast(_Aobj, ServMod.Anagrafica.CentroLogisticoOperativo)
                Select Case True
                    Case _Aobj.GetType Is GetType(GApp.Supporto.Anagrafica.Fornitore)
                    Case Else
                        Dim _Intervento As GApp.Documenti.Componenti.InterventoPratica = DirectCast(_Gobj, GApp.Documenti.Componenti.InterventoPratica)
                        _Intervento.ID = _ServCentroLogisticoOperativo.ID
                        _Intervento.Dotazione = Nothing
                        _Intervento.Materiali = Nothing
                        _Intervento.Fornitore.ID = _ServCentroLogisticoOperativo.IDCLOSA
                        _Intervento.DataChiamata = _ServCentroLogisticoOperativo.DataChiamata
                        _Intervento.Principale = _ServCentroLogisticoOperativo.Principale
                        _Intervento.IdUtente = _ServCentroLogisticoOperativo.IDUtenteOperatore
                        _Intervento.DataOperazione = _ServCentroLogisticoOperativo.DataOperazione
                        _Intervento.IdUtenteCancellazione = _ServCentroLogisticoOperativo.IDUtenteCancellazione
                        _Intervento.DataCancellazione = _ServCentroLogisticoOperativo.DataCancellazione

                        _Gobj = _Intervento
                End Select
            End If
            Return (_Gobj)
        End Function



        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Dim _Fields As New Dictionary(Of String, String)
            _Fields.Add("ID", "IDCloPratica")
            _Fields.Add("IDClo", "IDClo")
            _Fields.Add("IDDatiDocumento", "IDDatiDocumento")
            _Fields.Add("Protocollo", "Protocollo")
            _Fields.Add("DataInserimento", "DataInserimento")
            _Fields.Add("DataChiamata", "DataChiamata")
            _Fields.Add("Principale", "Principale")
            Return _Fields
        End Function
    End Class
End Namespace
