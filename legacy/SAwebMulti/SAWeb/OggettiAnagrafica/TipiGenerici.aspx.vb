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
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Eccezioni

Partial Public Class TipiGenerici
    Inherits PaginaBase


    Public Property TipoGenerico() As TipoGenerico
        Get
            Return ViewState("TipoGenerico")
        End Get
        Set(ByVal Value As TipoGenerico)
            ViewState("TipoGenerico") = Value
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim CodTipo As TipoGenerico.TipiGenerici = Nothing
            Select Case Request.Params("CodFun").ToLower
                Case "ModModeVe".ToLower
                    TR_Codice.Visible = False
                    CodTipo = TipoGenerico.TipiGenerici.ModelloVeicolo
                    lbl_Descrizione.Text = Resources.Common.ltl_ModelloVeicolo
                    lbl_Padre.Text = Resources.Common.ltl_MarcaVeicolo
                    StrumentiControllo.RiempiListe(ddl_Padre.Items, TipoGenericoController.GetMarcheVeicoli().ToArray, "ID", "DescrizioneTipo", True, True)
                Case "ModMarchVe".ToLower
                    TR_Codice.Visible = False
                    TR_Padre.Visible = False
                    lbl_Descrizione.Text = Resources.Common.ltl_MarcaVeicolo
                    CodTipo = TipoGenerico.TipiGenerici.MarcaVeicolo

                Case "ModMat".ToLower
                    TR_Padre.Visible = False
                    lbl_Codice.Text = Resources.Common.ltl_CodiceMateriale
                    lbl_Descrizione.Text = Resources.Common.ltl_TipoMateriale
                    CodTipo = TipoGenerico.TipiGenerici.Materiale
            End Select
            GePannello1.Titolo = lbl_Descrizione.Text

            If Request.Params("ID") IsNot Nothing AndAlso IsNumeric(Request.Params("ID")) Then
                TipoGenerico = TipoGenericoController.GetOggetto(CInt(Request.Params("ID")), CodTipo)
                If Not String.IsNullOrEmpty(TipoGenerico.DescrizioneTipo) Then txt_Descrizione.Text = TipoGenerico.DescrizioneTipo
                If Not String.IsNullOrEmpty(TipoGenerico.Codice) Then txt_Codice.Text = TipoGenerico.Codice
                If TipoGenerico.IDPadre Then ddl_Padre.SelectedValue = TipoGenerico.IDPadre
            Else


                TipoGenerico = New TipoGenerico(CodTipo)
            End If
            If Me.Sicurezza.Modifica Then BTN_Salva.Visible = True
        End If
    End Sub

    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _TipoGenerico As TipoGenerico = TipoGenerico
        GestioneOgetti.ScriviProprieta(_TipoGenerico, _control.CampoDB, _control.ValoreDB)
        TipoGenerico = _TipoGenerico
    End Sub

    Protected Sub SalvaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Salva(False)
    End Sub
    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            TipoGenerico.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            TipoGenerico.IDUtente = Me.IdentitaCorrente.ID
            TipoGenerico = TipoGenericoController.Aggiorna(DM, TipoGenerico)
            DM.CommitTrans()

            Select Case Request.Params("CodFun").ToLower
                Case "ModModeVe".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=ModelliVe"
                Case "ModMarchVe".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=MarcheVe"
                Case "ModMat".ToLower : Me.PopUp.Redirect = "~/Ricerche/ListeDinamiche.aspx?CodFun=Materiale"
            End Select

            Me.PopUp.Messaggio = Resources.Common.ltl_TipoMateriale & " " & lbl_Descrizione.Text & "&nbsp;<b>" + TipoGenerico.DescrizioneTipo + "</b> " & Resources.Common.ltl_CorrettamenteEffettuato
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", TipoGenerico.ID, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try



    End Sub


  
End Class