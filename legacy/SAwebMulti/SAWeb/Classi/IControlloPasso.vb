Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti
Imports SAApplication
Public Interface IControlloPasso
    Sub Salva(ByVal Dm As DataManager)
    Property Passo() As Passo
    Property IdentitaCorrente() As Utente
End Interface
