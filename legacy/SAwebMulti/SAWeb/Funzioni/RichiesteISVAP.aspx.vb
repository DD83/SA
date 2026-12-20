Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Pratiche.RichiestaISVAP
Imports SAWeb.Componenti
Imports Microsoft.Reporting.WinForms
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni


Partial Public Class RichiesteISVAP
    Inherits PaginaBase

    Public Property RichiesteISVAP() As List(Of RichiestaISVAP)
        Get
            Dim _RichiesteISVAP As List(Of RichiestaISVAP) = LeggiDatiTemporanei(ViewState("RichiesteISVAP"))
            If _RichiesteISVAP Is Nothing Then _RichiesteISVAP = New List(Of RichiestaISVAP)
            Return _RichiesteISVAP

        End Get
        Set(ByVal Value As List(Of RichiestaISVAP))
            ViewState("RichiesteISVAP") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try

                Me.RichiesteISVAP = RichiestaISVAPController.GetRichiesteISVAP(IdentitaCorrente.ID)


                If Me.RichiesteISVAP.Count = 0 Then
                    ltr_messaggio.Text = "Non ci sono richieste da inviare."
                Else
                    ltr_messaggio.Text = "Sono state trovate  " & Me.RichiesteISVAP.Count & " pratiche."
                End If

                dg_Pratiche.DataSource = Me.RichiesteISVAP
                dg_Pratiche.DataBind()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub


    Private Sub cmd_Genera_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Genera.Click

        Dim _RichiesteISVAP As List(Of RichiestaISVAP) = Me.RichiesteISVAP

        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Dim b As New List(Of Byte())



            For Each _RichiestaISVAP As RichiestaISVAP In _RichiesteISVAP
                If Not _RichiestaISVAP.DataRichiesta.HasValue Then
                    If Not _RichiestaISVAP.Esclusa Then
                        _RichiestaISVAP.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _RichiestaISVAP.IdUtenteCancellazione = IdentitaCorrente.ID
                    End If
                Else
                    Dim r As Risorsa = RichiestaISVAPController.CreaESpedisciRichiestaIsvap(DM, _RichiestaISVAP)
                    b.Add(r.ByteData)

                End If
                _RichiestaISVAP = RichiestaISVAPController.Aggiorna(DM, _RichiestaISVAP)
            Next


            If b.Count > 0 Then
                Dim _r As New Risorsa
                _r.NomeFile = "RichiesteISVAP.pdf"
                _r.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _r.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _r.Chiave3 = "RichiesteISVAP"
                _r.Chiave4 = "pdf"
                _r.Versione = 999

                _r.ByteData = Utility.PdfUtility.MergePdf(b)
                _r = RisorsaController.Aggiorna(_r, False)
                grm_file.ValoreDB = _r


                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Le richieste sono state correttamente elaborate e accodate al FAX server per l'invio automatico."
                Me.PopUp.Mostra()
                cmd_Genera.Visible = False

            Else


                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Attenzione, nessuna delle pratiche proposte è stata selezionata per la stampa. Le eventuali richieste escluse non saranno più richieste."
                Me.PopUp.Mostra()

            End If

            DM.CommitTrans()
            Me.RichiesteISVAP = _RichiesteISVAP

        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub

    Protected Sub AggiornaDataVerifica(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)
        Dim _DgItemIndex As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
        Dim _RichiesteISVAP As List(Of RichiestaISVAP) = Me.RichiesteISVAP
        _RichiesteISVAP(_DgItemIndex) = GestioneOgetti.ScriviProprieta(_RichiesteISVAP(_DgItemIndex), "DataRichiesta", Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))))
        Me.RichiesteISVAP = _RichiesteISVAP
    End Sub

    Protected Sub AggiornaDatiVerifica(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)
        Dim _DgItemIndex As Integer = CType(CType(sender, Control).Parent.Parent, GridViewRow).RowIndex
        Dim _RichiesteISVAP As List(Of RichiestaISVAP) = Me.RichiesteISVAP
        _RichiesteISVAP(_DgItemIndex) = GestioneOgetti.ScriviProprieta(_RichiesteISVAP(_DgItemIndex), _control.CampoDB, _control.ValoreDB)
        Me.RichiesteISVAP = _RichiesteISVAP
    End Sub

End Class