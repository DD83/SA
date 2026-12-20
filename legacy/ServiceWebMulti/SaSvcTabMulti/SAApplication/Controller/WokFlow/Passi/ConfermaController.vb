Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Utility
Imports System.Text
Imports System.Reflection
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.EntitaWorkFlow
Namespace Controller.EntitaWorkFlow.Passi
    Public Class ConfermaController
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDPasso As Integer?) As Conferma
            Dim _Conferma As New Conferma
            _Conferma.ID = IDPasso
            _Conferma.Stampe = StampaController.GetStampePasso(IDPasso, DM)
            Return PassoController.GetOggetto(DM, _Conferma)
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDPasso As Integer?) As Conferma
            Dim _Conferma As New Conferma
            _Conferma.ID = IDPasso
            _Conferma.IDUtente = IDUtente
            _Conferma.Stampe = StampaController.GetStampePasso(IDPasso, DM)
            Return PassoController.GetOggetto(DM, _Conferma)
        End Function
    End Class
End Namespace
