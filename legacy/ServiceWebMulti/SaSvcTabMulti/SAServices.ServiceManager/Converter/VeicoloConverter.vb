Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti

Namespace Converter
    Public Class VeicoloConverter
        Inherits EntityBase
        Implements IConverter




        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity
            Dim _Veicolo As GApp.Documenti.Componenti.Veicolo = DirectCast(_Gobj, GApp.Documenti.Componenti.Veicolo)
            Dim _ServVeicolo As ServMod.Anagrafica.Veicolo
            If _Aobj Is Nothing Then
                _ServVeicolo = New ServMod.Anagrafica.Veicolo
            Else
                _ServVeicolo = DirectCast(_Aobj, ServMod.Anagrafica.Veicolo)
            End If
            _ServVeicolo.IdModello = _Veicolo.Modello.ID
            _ServVeicolo.Targa = _Veicolo.Targa
            _ServVeicolo.IdAssicurazione = _Veicolo.Assicurazione.ID
            _ServVeicolo.IDUtenteOperatore = _Veicolo.IdUtente
            _ServVeicolo.DataOperazione = _Veicolo.DataOperazione
            _ServVeicolo.IDUtenteCancellazione = _Veicolo.IdUtenteCancellazione
            _ServVeicolo.DataCancellazione = _Veicolo.DataCancellazione

            Return _ServVeicolo
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _Veicolo As GApp.Documenti.Componenti.Veicolo = DirectCast(_Gobj, GApp.Documenti.Componenti.Veicolo)
            If _Aobj IsNot Nothing Then
                Dim _ServVeicolo As ServMod.Anagrafica.Veicolo = DirectCast(_Aobj, ServMod.Anagrafica.Veicolo)
                If _ServVeicolo.IdModello Then _Veicolo.Modello.ID = _ServVeicolo.IdModello
                _Veicolo.Targa = _ServVeicolo.Targa
                If _ServVeicolo.IdAssicurazione Then _Veicolo.Assicurazione.ID = _ServVeicolo.IdAssicurazione
                If _ServVeicolo.IDUtenteOperatore Then _Veicolo.IdUtente = _ServVeicolo.IDUtenteOperatore
                _Veicolo.DataOperazione = _ServVeicolo.DataOperazione
                If _ServVeicolo.IDUtenteCancellazione Then _Veicolo.IdUtenteCancellazione = _ServVeicolo.IDUtenteCancellazione
                _Veicolo.DataCancellazione = _ServVeicolo.DataCancellazione

            End If
            Return (_Veicolo)
        End Function


        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Dim _Fields As New Dictionary(Of String, String)
            _Fields.Add("ID", "IDVeicolo")
            _Fields.Add("IDVeicoloSA", "IDVeicoloSA")
            _Fields.Add("IdModello", "IdModello")
            _Fields.Add("Targa", "Targa")
            _Fields.Add("IdAssicurazione", "IdAssicurazione")
            _Fields.Add("Assicurazione", "Assicurazione")
            _Fields.Add("Modello", "Modello")
            _Fields.Add("Marca", "Marca")
            _Fields.Add("IDDatiDocumento", "IDDatiDocumento")
            _Fields.Add("Protocollo", "Protocollo")
            _Fields.Add("DataInserimento", "DataInserimento")
            Return _Fields
        End Function
    End Class
End Namespace
