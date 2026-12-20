Imports SAServices.Entity.Base
Imports ServMod = SAServices.Entity.Model
Imports GApp = SAApplication.Oggetti

Namespace Converter
    Public Class UtenteConverter
        Inherits EntityBase
        Implements IConverter




        Public Function ExportEntity(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntity
            Dim _Utente As GApp.Utente = DirectCast(_Gobj, GApp.Utente)
            Dim _CDGUtente As ServMod.Utente
            If _Aobj Is Nothing Then
                _CDGUtente = New ServMod.Utente
            Else
                _CDGUtente = DirectCast(_Aobj, ServMod.Utente)
            End If

            _CDGUtente.IdUtente = _Utente.ID
            _CDGUtente.CredenzialiAccesso = New ServMod.CredenzialiAccesso
            _CDGUtente.CredenzialiAccesso.Username = _Utente.UserName
            _CDGUtente.CredenzialiAccesso.Password = _Utente.Password
            _CDGUtente.CredenzialiAccesso.ConfermaPassword = _Utente.Password
            _CDGUtente.CredenzialiAccesso.DataInizioAttivita = _Utente.DataCreazione
            _CDGUtente.CredenzialiAccesso.DataFineAttivita = _Utente.DataCancellazione

            Return _CDGUtente
        End Function

        Public Function ImportEntity(ByVal _Aobj As Entity.Base.EntityBase, ByVal _Gobj As SAApplication.Oggetti.IOggetto) As SAApplication.Oggetti.IOggetto Implements IConverter.ImportEntity
            Dim _Utente As GApp.Utente = DirectCast(_Gobj, GApp.Utente)
            If _Aobj IsNot Nothing Then
                Dim _CDGUtente As ServMod.Utente = DirectCast(_Aobj, ServMod.Utente)

                _Utente.ID = _CDGUtente.IdUtente
                _Utente.UserName = _CDGUtente.CredenzialiAccesso.Username
                _Utente.Password = _CDGUtente.CredenzialiAccesso.Password
                _Utente.DataCreazione = _CDGUtente.CredenzialiAccesso.DataInizioAttivita
                _Utente.DataCancellazione = _CDGUtente.CredenzialiAccesso.DataFineAttivita

            End If
            Return (_Utente)
        End Function

        Public Function ExportEntityLite(ByVal _Gobj As SAApplication.Oggetti.IOggetto, ByVal _Aobj As Entity.Base.EntityBase) As Entity.Base.EntityBase Implements IConverter.ExportEntityLite
            Dim _Utente As GApp.Utente = DirectCast(_Gobj, GApp.Utente)
            Dim _CDGUtente As ServMod.Utente
            If _Aobj Is Nothing Then
                _CDGUtente = New ServMod.Utente
            Else
                _CDGUtente = DirectCast(_Aobj, ServMod.Utente)
            End If
            Return _CDGUtente
        End Function

       

        Public Function MapField() As System.Collections.Generic.Dictionary(Of String, String) Implements IConverter.MapField
            Return Nothing
        End Function
    End Class
End Namespace