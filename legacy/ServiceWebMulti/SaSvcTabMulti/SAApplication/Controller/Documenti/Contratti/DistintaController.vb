Imports GretaEasyApplication.Eccezioni
Imports GretaEasyApplication.Oggetti.Supporto.Anagrafica
Imports GretaEasyApplication.Oggetti.Supporto
Imports GretaEasyApplication.Controller.Supporto
Imports GretaEasyApplication.Controller.Supporto.Anagrafica
Imports GretaEasyApplication.Oggetti.Documenti
Imports GretaEasyApplication.Oggetti
Imports GretaEasyApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports GretaEasyApplication.Utility
Namespace Controller.Documenti

    Public Class DistintaController
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Distinta
            Dim _Distinta As New Distinta
            _Distinta.ModelloDocumento.Codice = "Distinta"
            _Distinta = DocumentoController.getOggetto(IDUtente, IDCommittente, _Distinta)
            Return _Distinta
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Distinta
            Dim _Distinta As New Distinta
            _Distinta.ID = IDDatiDocumento
            _Distinta = DocumentoController.getOggetto(DM, _Distinta, IDUtente)
            Return _Distinta
        End Function


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Distinta As Distinta) As Distinta
            Try
                _Distinta = DocumentoController.Inserisci(DM, _Distinta)

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _Distinta
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Distinta As Distinta) As Distinta
            If _Distinta.ID > 0 Then
                _Distinta = DocumentoController.Aggiorna(DM, _Distinta)

            Else
                _Distinta = Inserisci(DM, _Distinta)
            End If

            Return _Distinta
        End Function


    End Class

End Namespace
