Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti

Namespace Converter
    Public Class ElementoDanneggiatoConverter
        Inherits EntityBase
        Implements IConverter




        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity
            Dim _ElementoDanneggiato As GApp.Documenti.Componenti.ElementoDanneggiato = DirectCast(_Gobj, GApp.Documenti.Componenti.ElementoDanneggiato)
            Dim _ServElementoDanneggiato As ServMod.ComponentiDocumenti.ElementoDanneggiato
            If _Aobj Is Nothing Then
                _ServElementoDanneggiato = New ServMod.ComponentiDocumenti.ElementoDanneggiato
            Else
                _ServElementoDanneggiato = DirectCast(_Aobj, ServMod.ComponentiDocumenti.ElementoDanneggiato)
            End If
            _ServElementoDanneggiato.ID = _ElementoDanneggiato.ID
            _ServElementoDanneggiato.IDVeicoloTrasparenza = _ElementoDanneggiato.IDVeicoloTrasparenza
            _ServElementoDanneggiato.CodiceElemento = _ElementoDanneggiato.CodiceElemento
            _ServElementoDanneggiato.GradoDanno = _ElementoDanneggiato.GradoDanno.DescrizioneTipo
            _ServElementoDanneggiato.IDUtenteOperatore = _ElementoDanneggiato.IdUtente
            _ServElementoDanneggiato.IDUtenteCancellazione = _ElementoDanneggiato.IdUtenteCancellazione
            _ServElementoDanneggiato.DataCancellazione = _ElementoDanneggiato.DataCancellazione

            Return _ServElementoDanneggiato
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Return ExportEntity(_Gobj, _Aobj)
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _ElementoDanneggiato As GApp.Documenti.Componenti.ElementoDanneggiato = DirectCast(_Gobj, GApp.Documenti.Componenti.ElementoDanneggiato)
            If _Aobj IsNot Nothing Then
                Dim _ServElementoDanneggiato As ServMod.ComponentiDocumenti.ElementoDanneggiato = DirectCast(_Aobj, ServMod.ComponentiDocumenti.ElementoDanneggiato)
                _ElementoDanneggiato.ID = _ServElementoDanneggiato.ID
                _ElementoDanneggiato.IDVeicoloTrasparenza = _ServElementoDanneggiato.IDVeicoloTrasparenza
                _ElementoDanneggiato.CodiceElemento = _ServElementoDanneggiato.CodiceElemento
                _ElementoDanneggiato.GradoDanno = SAApplication.Controller.Supporto.Anagrafica.TipoGenericoController.GetGradoDanno(_ServElementoDanneggiato.GradoDanno)
                _ElementoDanneggiato.IdUtente = _ServElementoDanneggiato.IDUtenteOperatore
                _ElementoDanneggiato.IdUtenteCancellazione = _ServElementoDanneggiato.IDUtenteCancellazione
                _ElementoDanneggiato.DataCancellazione = _ServElementoDanneggiato.DataCancellazione
            End If
            Return (_ElementoDanneggiato)
        End Function


        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Dim _Fields As New Dictionary(Of String, String)
            _Fields.Add("ID", "IDElementoDanneggiato")
            _Fields.Add("CodiceElemento", "CodiceElemento")
            _Fields.Add("GradoDanno", "GradoDanno")
            _Fields.Add("IDVeicoloTrasparenza", "IDVeicoloTrasparenza")
            _Fields.Add("DataInserimento", "DataInserimento")
            Return _Fields
        End Function
    End Class
End Namespace
