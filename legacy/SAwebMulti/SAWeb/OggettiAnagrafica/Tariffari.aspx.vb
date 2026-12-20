Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication
Imports SAApplication.Eccezioni
Partial Public Class Tariffari
    Inherits PaginaBase
    Dim IDDettaglioTariffario As Integer
    Dim t As Tariffario


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        IDDettaglioTariffario = Request("ID")
        If IDDettaglioTariffario = 0 Then
            t = New Tariffario
        Else
            t = TariffarioController.GetTariffari(IDDettaglioTariffario, Tariffario.Tipologie.DettaglioTariffario)(0)
        End If

        If Not IsPostBack Then
            If t.ID.HasValue Then
                sz_generale.Descrizione = t.TipoTariffario.Nome

                If t.ConFornitoreEsterno.HasValue Then chk_ConFornitoriEsterni.Checked = t.ConFornitoreEsterno
                If t.SenzaVeicoli.HasValue Then chk_SenzaVeicoli.Checked = t.SenzaVeicoli
                If t.Principale.HasValue Then chk_Principale.Checked = t.Principale
                If t.DataInizio.HasValue Then txt_DataInizio.Text = t.DataInizio
                If t.DataFine.HasValue Then txt_DataFine.Text = t.DataFine
                If t.Valore.HasValue Then txt_valore.Text = t.Valore
                txt_GiorniPagamento.Text = t.GiorniPagamento
            End If
            If Me.Sicurezza.Modifica Then cmd_Salva.Visible = True
        End If

    End Sub

    Private Sub cmd_Salva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Salva.Click

        t.ConFornitoreEsterno = chk_ConFornitoriEsterni.Checked
        t.SenzaVeicoli = chk_SenzaVeicoli.Checked
        t.Principale = chk_Principale.Checked
        If IsDate(txt_DataInizio.Text) Then t.DataInizio = CDate(txt_DataInizio.Text)
        If IsDate(txt_DataFine.Text) Then
            t.DataFine = CDate(txt_DataFine.Text)
        Else
            t.DataFine = Date.MinValue
        End If

        If IsNumeric(txt_valore.Text) Then
            t.Valore = CDec(txt_valore.Text)
        Else
            t.Valore = 0
        End If

        If IsNumeric(txt_GiorniPagamento.Text) Then
            t.GiorniPagamento = CInt(txt_GiorniPagamento.Text)
        Else
            t.GiorniPagamento = 0
        End If

        Dim dm As New DataManager
        Try

            TariffarioController.Aggiorna(dm, t)
            Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Tariffario"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "Il tariffario <b>" + t.TipoTariffario.Nome + "</b><br /> è stato salvato correttamente."
            Me.PopUp.Mostra()
        Catch ex As Exception
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", t.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            dm.Dispose()
        End Try
    End Sub
    'Protected Overrides Sub On_OkClick(ByVal sender As Object, ByVal e As System.EventArgs)
    '    MyBase.On_OkClick(sender, e)

    'End Sub
End Class