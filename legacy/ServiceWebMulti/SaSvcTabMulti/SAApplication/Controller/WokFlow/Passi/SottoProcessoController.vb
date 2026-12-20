Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Utility
Imports System.Text
Imports System.Reflection
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.EntitaWorkFlow
Namespace Controller.EntitaWorkFlow.Passi
    Public Class SottoProcessoController
#Region "Costruttori"
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDPasso As Integer?) As SottoProcesso
            Dim _SottoProcesso As New SottoProcesso
            _SottoProcesso.ID = IDPasso
            Return PassoController.GetOggetto(DM, _SottoProcesso)
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDPasso As Integer?) As SottoProcesso
            Dim _SottoProcesso As New SottoProcesso
            _SottoProcesso.ID = IDPasso
            _SottoProcesso.IDUtente = IDUtente
            Return PassoController.GetOggetto(DM, _SottoProcesso)
        End Function
#End Region

    End Class
End Namespace
