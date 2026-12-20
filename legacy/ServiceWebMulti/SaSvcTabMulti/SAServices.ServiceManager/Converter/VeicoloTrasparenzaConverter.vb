Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti

Namespace Converter
    Public Class VeicoloTrasparenzaConverter
        Inherits EntityBase
        Implements IConverter




        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity
            Dim _VeicoloTr As GApp.Documenti.Componenti.VeicoloTrasparenza = DirectCast(_Gobj, GApp.Documenti.Componenti.VeicoloTrasparenza)
            Dim _ServVeicoloTr As ServMod.ComponentiDocumenti.VeicoloTrasparenza
            If _Aobj Is Nothing Then
                _ServVeicoloTr = New ServMod.ComponentiDocumenti.VeicoloTrasparenza
            Else
                _ServVeicoloTr = DirectCast(_Aobj, ServMod.ComponentiDocumenti.VeicoloTrasparenza)
            End If
            If _VeicoloTr.Veicolo IsNot Nothing Then
                Dim _ConverterVeicolo As New VeicoloConverter
                _ServVeicoloTr.Veicolo = _ConverterVeicolo.ExportEntity(_VeicoloTr.Veicolo, If(_ServVeicoloTr.Veicolo Is Nothing, New ServMod.Anagrafica.Veicolo _
                                                                                               , _ServVeicoloTr.Veicolo))
            End If
            _ServVeicoloTr.AirBagEsplosi = _VeicoloTr.AirBagEsplosi
            _ServVeicoloTr.NumeroOccupanti = _VeicoloTr.NumeroOccupanti
            _ServVeicoloTr.NumeroOccupantiRiferito = _VeicoloTr.NumeroOccupantiRiferiti
            _ServVeicoloTr.NumeroOccupantiVerificato = _VeicoloTr.NumeroOccupantiVerificati
            _ServVeicoloTr.Veicolo.TipoMezzo.Descrizione = _VeicoloTr.Veicolo.TipoVeicolo.DescrizioneTipo
            _ServVeicoloTr.Veicolo.TipoMezzo.ID = _VeicoloTr.Veicolo.TipoVeicolo.ID
            _ServVeicoloTr.TrasportoCarroattrezzi = _VeicoloTr.TrasportoCarroAttrezzi
            _ServVeicoloTr.IDUtenteOperatore = _VeicoloTr.IdUtente
            _ServVeicoloTr.DataOperazione = _VeicoloTr.DataOperazione
            _ServVeicoloTr.IDUtenteCancellazione = _VeicoloTr.IdUtenteCancellazione
            _ServVeicoloTr.DataCancellazione = _VeicoloTr.DataCancellazione
            _ServVeicoloTr.Veicolo.VeicoloInSosta = _VeicoloTr.Veicolo.InParcheggio
            If _VeicoloTr.ElementiDanneggiati IsNot Nothing Then
                _ServVeicoloTr.ListaElementiDanneggiati = New List(Of ServMod.ComponentiDocumenti.ElementoDanneggiato)
                For Each _ElemDann As SAApplication.Oggetti.Documenti.Componenti.ElementoDanneggiato In _VeicoloTr.ElementiDanneggiati
                    Dim _ConverterEle As New ElementoDanneggiatoConverter
                    Dim _servEle As New ServMod.ComponentiDocumenti.ElementoDanneggiato
                    _servEle = _ConverterEle.ExportEntity(_ElemDann, _servEle)
                    _ServVeicoloTr.ListaElementiDanneggiati.Add(_servEle)
                Next
            End If
            Return _ServVeicoloTr
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _VeicoloTr As GApp.Documenti.Componenti.VeicoloTrasparenza = DirectCast(_Gobj, GApp.Documenti.Componenti.VeicoloTrasparenza)
            If _Aobj IsNot Nothing Then
                Dim _ServVeicoloTr As ServMod.ComponentiDocumenti.VeicoloTrasparenza = DirectCast(_Aobj, ServMod.ComponentiDocumenti.VeicoloTrasparenza)
                If _ServVeicoloTr.Veicolo IsNot Nothing Then
                    Dim _ConverterVeicolo As New VeicoloConverter
                    _VeicoloTr.Veicolo = _ConverterVeicolo.ImportEntity(_ServVeicoloTr.Veicolo, If(_VeicoloTr.Veicolo Is Nothing, New GApp.Documenti.Componenti.VeicoloTrasparenza, _VeicoloTr.Veicolo))
                End If
                _VeicoloTr.AirBagEsplosi = _ServVeicoloTr.AirBagEsplosi
                _VeicoloTr.NumeroOccupanti = _ServVeicoloTr.NumeroOccupanti
                _VeicoloTr.NumeroOccupantiRiferiti = _ServVeicoloTr.NumeroOccupantiRiferito
                _VeicoloTr.NumeroOccupantiVerificati = _ServVeicoloTr.NumeroOccupantiVerificato
                _VeicoloTr.TrasportoCarroAttrezzi = _ServVeicoloTr.TrasportoCarroattrezzi
                _VeicoloTr.IdUtente = _ServVeicoloTr.IDUtenteOperatore
                _VeicoloTr.DataOperazione = _ServVeicoloTr.DataOperazione
                _VeicoloTr.IdUtenteCancellazione = _ServVeicoloTr.IDUtenteCancellazione
                _VeicoloTr.DataCancellazione = _ServVeicoloTr.DataCancellazione
                _VeicoloTr.Veicolo.TipoVeicolo.DescrizioneTipo = _ServVeicoloTr.Veicolo.TipoMezzo.Descrizione
                _VeicoloTr.Veicolo.TipoVeicolo.ID = _ServVeicoloTr.Veicolo.TipoMezzo.ID
                _VeicoloTr.Veicolo.InParcheggio = _ServVeicoloTr.Veicolo.VeicoloInSosta
                If _ServVeicoloTr.ListaElementiDanneggiati IsNot Nothing Then
                    If _VeicoloTr.ElementiDanneggiati Is Nothing Then _VeicoloTr.ElementiDanneggiati = New List(Of GApp.Documenti.Componenti.ElementoDanneggiato)
                    For Each _ServEle As ServMod.ComponentiDocumenti.ElementoDanneggiato In _ServVeicoloTr.ListaElementiDanneggiati
                        Dim Codice As String = _ServEle.CodiceElemento
                        Dim index As Integer = _VeicoloTr.ElementiDanneggiati.FindIndex(Function(Ele) Ele.CodiceElemento = Codice)
                        Dim _Elemento As GApp.Documenti.Componenti.ElementoDanneggiato = Nothing
                        If index = -1 Then
                            _Elemento = New GApp.Documenti.Componenti.ElementoDanneggiato
                        Else
                            _Elemento = _VeicoloTr.ElementiDanneggiati(index)
                        End If
                        Dim _EleConverter As New ElementoDanneggiatoConverter
                        _Elemento = _EleConverter.ImportEntity(_ServEle, _Elemento)
                        If index = -1 Then _VeicoloTr.ElementiDanneggiati.Add(_Elemento)
                    Next
                End If
            End If
            Return (_VeicoloTr)
        End Function


        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Dim _Fields As New Dictionary(Of String, String)
            _Fields.Add("ID", "IDVeicoloTrasparenza")
            _Fields.Add("IDDatiDocumento", "IDDatiDocumento")
            _Fields.Add("Protocollo", "Protocollo")
            _Fields.Add("Veicolo.ID", "IDVeicolo")
            _Fields.Add("AirBagEsplosi", "AirBagEsplosi")
            _Fields.Add("NumeroOccupanti", "NumeroOccupanti")
            _Fields.Add("NumeroOccupantiRichiesto", "NumeroOccupantiRichiesto")
            _Fields.Add("NumeroOccupantiVerificato", "NumeroOccupantiVerificato")
            _Fields.Add("TrasportoCarroAttrezzi", "TrasportoCarroAttrezzi")
            _Fields.Add("DataInserimento", "DataInserimento")
            _Fields.Add("TipoMezzo", "TipoMezzo")
            _Fields.Add("VeicoloInSosta", "VeicoloInSosta")
            Return _Fields
        End Function
    End Class
End Namespace
