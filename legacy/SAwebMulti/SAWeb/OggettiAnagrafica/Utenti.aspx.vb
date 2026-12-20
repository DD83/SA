Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto 'ae

Partial Public Class Utenti
    Inherits PaginaBase

    Public Property Utente() As Utente
    	Get
            Return ViewState("Utente")
    	End Get
    	Set(ByVal Value As Utente)
            ViewState("Utente") = Value
    	End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Request.Params("ID") IsNot Nothing AndAlso IsNumeric(Request.Params("ID")) Then
                Utente = UtenteController.getOggetto(CInt(Request.Params("ID")), IdentitaCorrente.IdCommittente)
                If Utente.Persona.IDRappresentanteLegale.HasValue Then Utente.Persona.RappresentanteLegale = PersonaController.getOggetto(Utente.Persona.IDRappresentanteLegale)
            Else
                Utente = New Utente
                Utente.Persona = New Persona
            End If

            With Utente
                txt_username.Text = .UserName
                txt_pswd.Attributes("value") = .Password
                txt_pswd2.Attributes("value") = .Password
                lbPwdInChiaro.Text = .Password
                If .DataCreazione.HasValue Then txt_DataInizio.Text = .DataCreazione
                If .DataCancellazione.HasValue Then txt_DataFine.Text = .DataCancellazione
            End With

            'ae-----------------------------------------
            Dim fun As New Funzione
            Try
                fun = FunzioneController.GetOggetto("VediPwd", DirectCast(Me.Page, PaginaBase).IdentitaCorrente.ID, DirectCast(Me.Page, PaginaBase).IdentitaCorrente.IdCommittente)
            Catch ex As Exception
            End Try
            lbPwdInChiaro.Visible = txt_username.Text <> "root" And Not (fun.Sicurezza Is Nothing OrElse Not fun.Sicurezza.Visualizza)
            '----------------------------------------

            Dim listaruoli As List(Of Ruolo) = RuoloController.ListaRuoli(Me.IdentitaCorrente.IdCommittente)

            Dim _ListaRuoliUtente As List(Of Ruolo) = RuoloController.ListaRuoli(Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
            Dim _Bool As Boolean = False
            For Each _RuoloUtente As Ruolo In _ListaRuoliUtente
                If _RuoloUtente.Codice = "Root" Then _Bool = True
            Next
            Dim NotIn() As String = {"Root", "Amm", "Con", "Leg", "AnnSve", "AnnTra", "DelPro", "BlokCom", "HideVerb", "VediPwd"}
            If _Bool = False Then listaruoli.RemoveAll(Function(_Ruolo) NotIn.Contains(_Ruolo.Codice))
            StrumentiControllo.RiempiListe(list_Ruoli.Items, listaruoli.ToArray, "ID", "Nome", False, True)
            list_Ruoli.Rows = listaruoli.Count
            If Utente.Ruoli IsNot Nothing Then
                For Each _Item As ListItem In list_Ruoli.Items
                    Dim valore As Integer = If(IsNumeric(_Item.Value), CInt(_Item.Value), -1)

                    Dim index As Integer = Utente.Ruoli.FindIndex(Function(R) R.ID = valore)
                    If index > -1 Then _Item.Selected = True
                Next

            End If
            GePersona1.ValoreDB = Utente.Persona
        End If
        If Me.Sicurezza.Modifica Then BTN_Salva.Visible = True
    End Sub
    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Utente As Utente = Utente
        If TypeOf _control Is GeListBox Then
            Dim lista As GeListBox = DirectCast(_control, GeListBox)
            For Each li As ListItem In lista.Items
                Dim r As Ruolo = RuoloController.getOggetto(li.Value)

                Dim indice As Integer = -1
                If _Utente.Ruoli IsNot Nothing Then indice = _Utente.Ruoli.FindIndex(Function(ru) ru.ID = r.ID)

                If li.Selected Then
                    If indice < 0 Then _Utente.Ruoli.Add(r)
                Else
                    If indice > -1 Then _Utente.Ruoli.RemoveAt(indice)
                End If
            Next

        Else
            GestioneOgetti.ScriviProprieta(_Utente, _control.CampoDB, _control.ValoreDB)
        End If

        Utente = _Utente
    End Sub
    Protected Sub SalvaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Salva(False)
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Utente.Persona = GePersona1.ValoreDB
            Utente.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Utente.ID = Utente.Persona.ID
            Utente = UtenteController.Aggiorna(DM, Utente)

            DM.CommitTrans()

            Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Utenti"
            Me.PopUp.Messaggio = "L'utente <b>" + Utente.Persona.Denominazione + "</b>" & _
                                " <br /> è stata salvato correttamente."
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()

        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Utente.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub

    Protected Sub GeneraPassword(ByVal sender As Object, ByVal e As EventArgs)
        Dim _Utente As Utente = Utente
        Dim PwdGenerata As String = GetNewPassword()
        txt_pwdGenerata.Visible = True
        txt_pwdGenerata.Text = PwdGenerata
        txt_pswd.Text = PwdGenerata
        txt_pswd2.Text = PwdGenerata
        txt_pswd.Attributes("value") = PwdGenerata
        txt_pswd2.Attributes("value") = PwdGenerata
        lbPwdInChiaro.Text = PwdGenerata  'ae
        GestioneOgetti.ScriviProprieta(_Utente, "Password", PwdGenerata)
        Utente = _Utente
    End Sub

    Private Function GetNewPassword() As String

        Dim CaratteriValidi As String = ""
        CaratteriValidi = "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,"
        'CaratteriValidi += "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,"
        CaratteriValidi += "1,2,3,4,5,6,7,8,9,0,!,@,#,$,%,&,?"
        Dim arr() As String = CaratteriValidi.Split(","c)

        Dim NuovaPwd As String = ""
        Dim rand As Random = New Random
        Dim LunghPwd As Integer = rand.Next(5, 8)

        For i As Integer = 0 To LunghPwd
            NuovaPwd += arr(rand.Next(0, arr.Length))
        Next

        Return NuovaPwd
    End Function
End Class