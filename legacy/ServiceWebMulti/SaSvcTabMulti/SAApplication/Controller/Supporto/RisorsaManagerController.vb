Imports System.Text
Imports GretaEasyApplication.Oggetti
Imports GretaEasyApplication.Oggetti.Supporto
Imports GretaEasyApplication.Oggetti.Supporto.Anagrafica
Imports GretaEasyApplication.Eccezioni
Imports GretaEasyApplication.Utility
Imports GretaEasyApplication.Utility.Risorse
Namespace Controller.Supporto
    Public Class RisorsaManagerController


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RisorsaManager As RisorsaManager, ByVal K1 As String, ByVal K2 As String, ByVal K3 As String, ByVal K4 As String) As RisorsaManager
            Dim _StrSql As StringBuilder

            If _RisorsaManager.ID.HasValue Then
                If _RisorsaManager.Chiave1 & _RisorsaManager.Chiave2 & _RisorsaManager.Chiave3 & _RisorsaManager.Chiave4 <> "" Then Risorse.DeleteRisorsa(_RisorsaManager.Chiave1, _RisorsaManager.Chiave2, _RisorsaManager.Chiave3, _RisorsaManager.Chiave4)

                Dim r As Risorsa = GetRisorsa(_RisorsaManager.ID)
                Risorse.AggiornaRisorsa(r, K1, K2, K3, K4, 0)

                _RisorsaManager.ID = Nothing
            End If

            If _RisorsaManager.CancellaRisorsa Then Risorse.DeleteRisorse(K1, K2, K3, K4)

            Return _RisorsaManager
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Contatto As Contatto) As Boolean

        End Function

    End Class
End Namespace

