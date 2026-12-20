Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti
Imports SAServices.Entity.Model.Anagrafica
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Converter
    Public Class ModuloTrasparenzaConverter
        Inherits EntityBase
        Implements IConverter




        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity
            Dim _Trasparenza As GApp.Documenti.Trasparenza = DirectCast(_Gobj, GApp.Documenti.Trasparenza)
            Dim _ServTrasparenza As ServMod.Documenti.ModuloTrasparenza
            If _Aobj Is Nothing Then
                _ServTrasparenza = New ServMod.Documenti.ModuloTrasparenza
            Else
                _ServTrasparenza = DirectCast(_Aobj, ServMod.Documenti.ModuloTrasparenza)
            End If
            Dim tc As New TrasparenzaConverter()
            _ServTrasparenza = tc.ExportEntity(_Gobj, _ServTrasparenza)


            _ServTrasparenza.Pedoni = _Trasparenza.PresenzaPedoni
            _ServTrasparenza.Feriti = _Trasparenza.PresenzaFeriti

            _ServTrasparenza.DenominazioneOperatore = _Trasparenza.Operatore.Fornitore.Persona.Denominazione
            _ServTrasparenza.CompilatoreModulo = _Trasparenza.CompilatoreModulo
            _ServTrasparenza.CorpoInLoco = _Trasparenza.CorpoInLoco
            _ServTrasparenza.LatRilevamento = _Trasparenza.LatitudineArrivoOperatore
            _ServTrasparenza.LngRilevamento = _Trasparenza.LongitudineArrivoOperatore
            _ServTrasparenza.DataArrivo = _Trasparenza.Operatore.DataArrivo
            _ServTrasparenza.IDFondoStradale = _Trasparenza.FondoStradale.ID
            _ServTrasparenza.IDMeteo = _Trasparenza.Meteo.ID
            _ServTrasparenza.IDGravitaIncidente = _Trasparenza.GravitaIncidente.ID
            _ServTrasparenza.NoFotoCorpo = _Trasparenza.NoFotoCorpo
            _ServTrasparenza.NoFotoCittadino = _Trasparenza.NoFotoCittadino




            Return _ServTrasparenza
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _Trasparenza As GApp.Documenti.Trasparenza = DirectCast(_Gobj, GApp.Documenti.Trasparenza)
            If _Aobj IsNot Nothing Then
                Dim _ServTrasparenza As ServMod.Documenti.ModuloTrasparenza = DirectCast(_Aobj, ServMod.Documenti.ModuloTrasparenza)
                Dim tc As New TrasparenzaConverter()
                _Trasparenza = tc.ImportEntity(_Gobj, _ServTrasparenza)
                _Trasparenza.PresenzaPedoni = _ServTrasparenza.Pedoni
                _Trasparenza.PresenzaFeriti = _ServTrasparenza.Feriti
                _Trasparenza.Operatore.Fornitore.Persona.Cognome = _ServTrasparenza.DenominazioneOperatore
                _Trasparenza.CompilatoreModulo = _ServTrasparenza.CompilatoreModulo
                _Trasparenza.CorpoInLoco = _ServTrasparenza.CorpoInLoco
                _Trasparenza.LatitudineArrivoOperatore = _ServTrasparenza.LatRilevamento
                _Trasparenza.LongitudineArrivoOperatore = _ServTrasparenza.LngRilevamento
                _Trasparenza.Operatore.DataArrivo = _ServTrasparenza.DataArrivo
                _Trasparenza.FondoStradale.ID = _ServTrasparenza.IDFondoStradale
                _Trasparenza.Meteo.ID = _ServTrasparenza.IDMeteo
                _Trasparenza.GravitaIncidente.ID = _ServTrasparenza.IDGravitaIncidente
                _Trasparenza.NoFotoCorpo = _ServTrasparenza.NoFotoCorpo
                _Trasparenza.NoFotoCittadino = _ServTrasparenza.NoFotoCittadino
            End If
            Return (_Trasparenza)
        End Function



        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Dim _Fields As New Dictionary(Of String, String)
            _Fields.Add("ID", "IDTrasparenza")
            _Fields.Add("IDDatiDocumento", "IDDatiDocumento")
            _Fields.Add("IDUtenteChiamante", "IDUtenteChiamante")
            _Fields.Add("DenominazioneChiamante", "DenominazioneChiamante")
            _Fields.Add("IdComune", "IdComune")
            _Fields.Add("IdCircoscrizione", "IdCircoscrizione")
            _Fields.Add("IdTipoStrada", "IdTipoStrada")
            _Fields.Add("Indirizzo", "Indirizzo")
            _Fields.Add("NomeAutostrada", "NomeAutostrada")
            _Fields.Add("KmAutostrada", "KmAutostrada")
            _Fields.Add("DataInserimento", "DataInserimento")
            _Fields.Add("DataIncidente", "DataIncidente")
            _Fields.Add("Protocollo", "Protocollo")
            _Fields.Add("AccelerazioneMassima", "AccelerazioneMassima")
            _Fields.Add("Latitudine", "Latitudine")
            _Fields.Add("Longitudine", "Longitudine")
            _Fields.Add("CodicePostale", "CodicePostale")
            _Fields.Add("Comune", "Comune")
            _Fields.Add("TipoStrada", "TipoStrada")
            _Fields.Add("Provincia", "Provincia")
            _Fields.Add("PertinenzeDanneggiate", "PertinenzeDanneggiate")
            _Fields.Add("PresenzaTestimoni", "PresenzaTestimoni")
            _Fields.Add("PresenzaTestimoniRiferita", "NumeroTestimoniRiferito")
            _Fields.Add("PresenzaTestimoniVerificata", "NumeroTestimoniVerificato")
            _Fields.Add("NumeroTestimoni", "NumeroTestimoni")
            _Fields.Add("PresenzaFeriti", "PresenzaFeriti")
            _Fields.Add("NumeroFeriti", "NumeroFeriti")
            _Fields.Add("NumeroPedoni", "NumeroPedoni")
            _Fields.Add("PresenzaPedoni", "PresenzaPedoni")
            _Fields.Add("Note", "Note")
            _Fields.Add("CAI", "CAI")
            _Fields.Add("Meteo", "Meteo")
            _Fields.Add("FondoStradale", "FondoStradale")
            _Fields.Add("NumeroMorti", "NumeroMorti")
            _Fields.Add("Morti", "Morti")
            _Fields.Add("GravitaIncidente", "GravitaIncidente")
            Return _Fields
        End Function
    End Class
End Namespace
