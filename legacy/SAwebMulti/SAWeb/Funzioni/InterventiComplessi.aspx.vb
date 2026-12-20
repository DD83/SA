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
Imports SAApplication.Oggetti.Supporto.Pratiche.VerificaVerbale
Imports SAWeb.Componenti
Imports DocGreta = SAApplication.Oggetti.Documenti


Partial Public Class InterventiComplessi
    Inherits PaginaBase
    Public Property Lista As List(Of DocGreta.Pratica)
        Get
            Dim _Lista As List(Of DocGreta.Pratica) = LeggiDatiTemporanei(ViewState("Pratiche"))
            If _Lista Is Nothing Then _Lista = New List(Of DocGreta.Pratica)
            Return _Lista

        End Get
        Set(ByVal Value As List(Of DocGreta.Pratica))
            ViewState("Pratiche") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                Dim ht As New Hashtable
                ht.Add("InterventiComplessiAperti", 1)
                Dim _arr As Array = PraticaController.RicercaPratiche(Dm, Me.IdentitaCorrente.IdCommittente, Me.IdentitaCorrente.ID, ht, 10000000, "DataRichiestaAttestazioneServizio")
                Lista = _arr(0)
                Dim ConteggioPratiche As Integer = _arr(2)
                'Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_arr(1))

                If ConteggioPratiche = 1 Then
                    ltr_messaggio.Text = "Trovata 1 pratica"
                Else
                    ltr_messaggio.Text = "Trovate <b>" & ConteggioPratiche & "</b> pratiche"
                    If ConteggioPratiche > Lista.Count Then
                        ltr_messaggio.Text += "<br />Mostrate <b>" & Lista.Count & "</b>"
                    End If
                End If

                ' link_export.NavigateUrl = "~/Handler/EsportaExcel.ashx?Id=" & IdViewState

                binda()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub

    Private Sub dg_Pratiche_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dg_Pratiche.PageIndexChanging
        dg_Pratiche.PageIndex = e.NewPageIndex
        binda()
    End Sub

    Private Sub binda()
        dg_Pratiche.DataSource = Me.Lista
        dg_Pratiche.DataBind()
    End Sub
End Class