Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti
Imports SAServices.Entity.Model.Anagrafica
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Converter
    Public Class TrasparenzaConverter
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
            _ServTrasparenza.ID = _Trasparenza.ID
            _ServTrasparenza.Protocollo = _Trasparenza.Numero
            _ServTrasparenza.Stato = _Trasparenza.Stato
            _ServTrasparenza.CodiceStato = _Trasparenza.CodiceStatoDocumento
            _ServTrasparenza.DataInserimento = _Trasparenza.DataCreazione
            _ServTrasparenza.DataIncidente = _Trasparenza.DataIncidente
            _ServTrasparenza.Latitudine = _Trasparenza.Tratta.Latitudine
            _ServTrasparenza.Longitudine = _Trasparenza.Tratta.Longitudine
            _ServTrasparenza.DenominazioneChiamante = _Trasparenza.Chiamante.Persona.Cognome
            _ServTrasparenza.IndirizzoIncidente = _Trasparenza.Tratta.Indirizzo
            _ServTrasparenza.ComuneIncidente = _Trasparenza.Tratta.Comune
            _ServTrasparenza.ProvinciaIncidente = _Trasparenza.Tratta.Provincia
            _ServTrasparenza.IDUtenteChiamante = _Trasparenza.Chiamante.Persona.ID
            _ServTrasparenza.TipoStrada = _Trasparenza.Tratta.TipoStrada
            _ServTrasparenza.IDUtenteOperatore = _Trasparenza.IDUtente
            _ServTrasparenza.DataOperazione = _Trasparenza.DataOperazione
            _ServTrasparenza.IDUtenteCancellazione = _Trasparenza.IDUtenteCancellazione
            _ServTrasparenza.DataCancellazione = _Trasparenza.DataCancellazione
            _ServTrasparenza.PertinenzeDanneggiate = _Trasparenza.PertinenzeDanneggiate
            _ServTrasparenza.Note = _Trasparenza.Descrizione
            _ServTrasparenza.PresenzaFeriti = _Trasparenza.PresenzaFeriti
            _ServTrasparenza.NumeroFeriti = _Trasparenza.NumeroFeriti
            _ServTrasparenza.PresenzaTestimoni = _Trasparenza.PresenzaTestimoni
            _ServTrasparenza.NumeroTestimoni = _Trasparenza.NumeroTestimoni
            _ServTrasparenza.PresenzaTestimoniRiferita = _Trasparenza.NumeroTestimoniRiferiti
            _ServTrasparenza.PresenzaTestimoniVerificata = _Trasparenza.NumeroTestimoniVerificato
            _ServTrasparenza.PresenzaPedoni = _Trasparenza.PresenzaPedoni
            _ServTrasparenza.NumeroPedoni = _Trasparenza.NumeroPedoni
            _ServTrasparenza.PertinenzeDanneggiate = _Trasparenza.PertinenzeDanneggiate
            _ServTrasparenza.CAI = _Trasparenza.CAI
            _ServTrasparenza.NumeroMorti = _Trasparenza.NumeroMorti
            _ServTrasparenza.Morti = _Trasparenza.Morti
            If _Trasparenza.Veicoli IsNot Nothing Then
                _ServTrasparenza.ListaVeicoliTrasparenza = New List(Of SAServices.Entity.Model.ComponentiDocumenti.VeicoloTrasparenza)
                For Each _Veicolo As SAApplication.Oggetti.Documenti.Componenti.VeicoloTrasparenza In _Trasparenza.Veicoli
                    Dim _ConverterVeicolo As New VeicoloTrasparenzaConverter
                    Dim _ServVeicolo As New SAServices.Entity.Model.ComponentiDocumenti.VeicoloTrasparenza
                    _ServVeicolo = _ConverterVeicolo.ExportEntity(_Veicolo, _ServVeicolo)
                    _ServTrasparenza.ListaVeicoliTrasparenza.Add(_ServVeicolo)
                Next
            End If
            Return _ServTrasparenza
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _Trasparenza As GApp.Documenti.Trasparenza = DirectCast(_Gobj, GApp.Documenti.Trasparenza)
            If _Aobj IsNot Nothing Then
                Dim _ServTrasparenza As ServMod.Documenti.ModuloTrasparenza = DirectCast(_Aobj, ServMod.Documenti.ModuloTrasparenza)
                _Trasparenza.ID = _ServTrasparenza.ID
                _Trasparenza.Numero = _ServTrasparenza.Protocollo
                _Trasparenza.Stato = _ServTrasparenza.Stato
                _Trasparenza.CodiceStatoDocumento = _ServTrasparenza.CodiceStato
                _Trasparenza.DataCreazione = _ServTrasparenza.DataInserimento
                _Trasparenza.DataIncidente = _ServTrasparenza.DataIncidente
                If _Trasparenza.Tratta Is Nothing Then _Trasparenza.Tratta = New Zona()
                _Trasparenza.Tratta.Latitudine = _ServTrasparenza.Latitudine
                _Trasparenza.Tratta.Longitudine = _ServTrasparenza.Longitudine
                If _Trasparenza.Chiamante Is Nothing Then _Trasparenza.Chiamante = New Chiamante
                _Trasparenza.Chiamante.Persona.Cognome = _ServTrasparenza.DenominazioneChiamante
                _Trasparenza.Tratta.Indirizzo = _ServTrasparenza.IndirizzoIncidente
                _Trasparenza.Tratta.Comune = _ServTrasparenza.ComuneIncidente
                _Trasparenza.Tratta.Provincia = _ServTrasparenza.ProvinciaIncidente
                _Trasparenza.Chiamante.Persona.ID = _ServTrasparenza.IDUtenteChiamante
                _Trasparenza.Tratta.TipoStrada = _ServTrasparenza.TipoStrada
                _Trasparenza.IDUtente = _ServTrasparenza.IDUtenteOperatore
                _Trasparenza.DataOperazione = _ServTrasparenza.DataOperazione
                _Trasparenza.IDUtenteCancellazione = _ServTrasparenza.IDUtenteCancellazione
                _Trasparenza.DataCancellazione = _ServTrasparenza.DataCancellazione
                _Trasparenza.PertinenzeDanneggiate = _ServTrasparenza.PertinenzeDanneggiate
                _Trasparenza.Descrizione = _ServTrasparenza.Note
                _Trasparenza.PresenzaFeriti = _ServTrasparenza.PresenzaFeriti
                _Trasparenza.NumeroFeriti = _ServTrasparenza.NumeroFeriti
                _Trasparenza.PresenzaTestimoni = _ServTrasparenza.PresenzaTestimoni
                _Trasparenza.NumeroTestimoni = _ServTrasparenza.NumeroTestimoni
                _Trasparenza.NumeroTestimoniRiferiti = _ServTrasparenza.PresenzaTestimoniRiferita
                _Trasparenza.NumeroTestimoniVerificato = _ServTrasparenza.PresenzaTestimoniVerificata
                _Trasparenza.PresenzaPedoni = _ServTrasparenza.PresenzaPedoni
                _Trasparenza.NumeroPedoni = _ServTrasparenza.NumeroPedoni
                _Trasparenza.PertinenzeDanneggiate = _ServTrasparenza.PertinenzeDanneggiate
                _Trasparenza.CAI = _ServTrasparenza.CAI
                _Trasparenza.NumeroMorti = _ServTrasparenza.NumeroMorti
                _Trasparenza.Morti = _ServTrasparenza.Morti

                If _ServTrasparenza.ListaVeicoliTrasparenza IsNot Nothing Then
                    _Trasparenza.Veicoli = New List(Of GApp.Documenti.Componenti.VeicoloTrasparenza)
                    For Each _ServVeicolo As SAServices.Entity.Model.ComponentiDocumenti.VeicoloTrasparenza In _ServTrasparenza.ListaVeicoliTrasparenza
                        Dim _ConverterVeicolo As New VeicoloTrasparenzaConverter
                        Dim _Veicolo As New GApp.Documenti.Componenti.VeicoloTrasparenza
                        _Veicolo = _ConverterVeicolo.ImportEntity(_ServVeicolo, _Veicolo)
                        _Trasparenza.Veicoli.Add(_Veicolo)
                    Next
                End If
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
