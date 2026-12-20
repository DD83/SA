Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti
Imports SAServices.Entity.Model.Anagrafica
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Converter
    Public Class PraticaConverter
        Inherits EntityBase
        Implements IConverter




        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity
            Dim _Pratica As GApp.Documenti.Pratica = DirectCast(_Gobj, GApp.Documenti.Pratica)
            Dim _ServPratica As ServMod.Documenti.Pratica
            If _Aobj Is Nothing Then
                _ServPratica = New ServMod.Documenti.Pratica
            Else
                _ServPratica = DirectCast(_Aobj, ServMod.Documenti.Pratica)
            End If
            _ServPratica.ID = _Pratica.ID
            _ServPratica.Protocollo = _Pratica.Numero
            _ServPratica.DataIncidente = _Pratica.DataDocumento
            Dim _Tariffario As Tariffario = _Pratica.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "C")
            If _Tariffario IsNot Nothing Then _
            _ServPratica.Chiazza = _Tariffario.Valore
            _Tariffario = _Pratica.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "S")
            If _Tariffario IsNot Nothing Then _
            _ServPratica.Striscia = _Tariffario.Valore
            _Tariffario = _Pratica.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "D")
            If _Tariffario IsNot Nothing Then _
            _ServPratica.Detriti = _Tariffario.Valore
            _ServPratica.TipoChiamante = _Pratica.Chiamante.TipoChiamante.DescrizioneTipo
            _ServPratica.DenominazioneChiamante = _Pratica.Chiamante.Persona.Denominazione
            _ServPratica.ComuneIncidente = _Pratica.Zona.Comune
            _ServPratica.ProvinciaIncidente = _Pratica.Zona.Provincia
            _ServPratica.IndirizzoIncidente = If(String.IsNullOrEmpty(_Pratica.Zona.Circoscrizione), "", _Pratica.Zona.Circoscrizione & " - ") & _Pratica.Zona.Indirizzo
            _ServPratica.IDUtenteOperatore = _Pratica.IDUtente
            _ServPratica.DataOperazione = _Pratica.DataOperazione
            _ServPratica.IDUtenteCancellazione = _Pratica.IDUtenteCancellazione
            _ServPratica.DataCancellazione = _Pratica.DataCancellazione
           
            Return _ServPratica
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _Pratica As GApp.Documenti.Pratica = DirectCast(_Gobj, GApp.Documenti.Pratica)
            If _Aobj IsNot Nothing Then
                Dim _ServPratica As ServMod.Documenti.Pratica = DirectCast(_Aobj, ServMod.Documenti.Pratica)
                _Pratica.Note = _ServPratica.Note
                '_Pratica.Tariffari = TariffarioController.GetTariffari(Tariffario.Tipologie.Pratica)
                'Dim _Tariffario As Tariffario = _Pratica.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "C")
                'If _Tariffario IsNot Nothing Then _
                '    _Tariffario.Valore = _ServPratica.Chiazza
                '_Tariffario = _Pratica.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "S")
                'If _Tariffario IsNot Nothing Then _
                '    _Tariffario.Valore = _ServPratica.Striscia
                '_Tariffario = _Pratica.Tariffari.Find(Function(_Tar) _Tar.TipoTariffario.Codice = "D")
                'If _Tariffario IsNot Nothing Then _
                '_Tariffario.Valore = _ServPratica.Detriti

                'If _ServPratica.ListaVeicoli IsNot Nothing Then
                '    _Pratica.Veicoli = New List(Of GApp.Documenti.Componenti.Veicolo)
                '    For Each _ServVeicolo As SAServices.Entity.Model.Anagrafica.Veicolo In _ServPratica.ListaVeicoli
                '        Dim _ConverterVeicolo As New VeicoloConverter
                '        Dim _Veicolo As New GApp.Documenti.Componenti.Veicolo
                '        _Veicolo = _ConverterVeicolo.ImportEntity(_ServVeicolo, _Veicolo)
                '        _Pratica.Veicoli.Add(_Veicolo)
                '    Next
                'End If
            End If
            Return (_Pratica)
        End Function

      

        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Dim _Fields As New Dictionary(Of String, String)

            _Fields.Add("ID", "IDDatiDocumento")
            _Fields.Add("NumeroPraticaACI", "NumeroPraticaACI")
            _Fields.Add("IdCorpoChiamante", "IdCorpoChiamante")
            _Fields.Add("IdTipoChiamante", "IdTipoChiamante")
            _Fields.Add("NotaChiamante", "NotaChiamante")
            _Fields.Add("DenominazioneChiamante", "DenominazioneChiamante")
            _Fields.Add("TelefonoChiamante", "TelefonoChiamante")
            _Fields.Add("TesseraACIChiamante", "TesseraACIChiamante")
            _Fields.Add("IdComune", "IdComune")
            _Fields.Add("IdCircoscrizione", "IdCircoscrizione")
            _Fields.Add("IdTipoStrada", "IdTipoStrada")
            _Fields.Add("Indirizzo", "Indirizzo")
            _Fields.Add("IDAutostrada", "IDAutostrada")
            _Fields.Add("KmAutostrada", "KmAutostrada")
            _Fields.Add("DirezioneAutostrada", "DirezioneAutostrada")
            _Fields.Add("DescrizioneIncidente", "DescrizioneIncidente")
            _Fields.Add("MqChiazza", "MqChiazza")
            _Fields.Add("MlStriscia", "MlStriscia")
            _Fields.Add("MqDetriti", "MqDetriti")
            _Fields.Add("Dm460", "Dm460")
            _Fields.Add("IncidenteMortale", "IncidenteMortale")
            _Fields.Add("IncidenteConFeriti", "IncidenteConFeriti")
            _Fields.Add("DataInserimento", "DataInserimento")
            _Fields.Add("Protocollo", "Protocollo")
            _Fields.Add("AccelerazioneMassima", "AccelerazioneMassima")
            _Fields.Add("Latitudine", "Latitudine")
            _Fields.Add("Longitudine", "Longitudine")
            _Fields.Add("CodicePostale", "CodicePostale")
            _Fields.Add("Comune", "Comune")
            _Fields.Add("TipoStrada", "TipoStrada")
            Return _Fields
        End Function
    End Class
End Namespace
