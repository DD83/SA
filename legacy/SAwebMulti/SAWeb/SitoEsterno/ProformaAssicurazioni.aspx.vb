Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto
Imports System.Web
Imports SAControl.Componenti
Imports SAControl.Controlli
Imports SAApplication.Eccezioni
Imports SAWeb.Componenti

Partial Public Class ProformaAssicurazioni
    Inherits PaginaBase
    Const AltezzaCarattere As Integer = 14

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try

                If Not Request("IdDatiDoc") Is Nothing Then
                    Dim idDatiDocProforma As Integer? = CInt(Request("IdDatiDoc"))
                    Dim idUtenteRoot As Integer = Dm.ExScalarSql("select idutente from logins where userid='Root'")

                    Dim p As SAApplication.Oggetti.Documenti.Proforma = ProFormaController.GetOggetto(Dm, idUtenteRoot, idDatiDocProforma)

                    lbl_DataSinistro.Text = p.Pratica.DataCreazione
                    lbl_NumeroProforma.Text = p.Numero
                    lbl_DataProforma.Text = p.DataDocumento
                    lbl_TotaleSinistro.Text = p.ImportoTotale
                    '            lbl_NumeroSinistro.Text = p.Pratica.Veicoli(0).NumeroSinistro
                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, p.Pratica.ID)
                    rp_Veicoli.DataSource = Veicoli
                    rp_Veicoli.DataBind()



                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, idDatiDocProforma)

                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, p.Pratica.ID)
                    Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
                    If p.Pratica.NascondiModuloAllaCompagnia.HasValue AndAlso p.Pratica.NascondiModuloAllaCompagnia Then
                        _Elementi2.RemoveAll(Function(f) f.Chiave = "VerbaleIntegrale")
                    End If
                    _Elementi.AddRange(_Elementi2)


                    gv_ListaAllegati.DataSource = _Elementi
                    gv_ListaAllegati.DataBind()


                    Try
                        Dm.BeginTrans()
                        Dim _Logger As New Logger
                        _Logger.IDUtente = Me.IdentitaCorrente.ID
                        _Logger.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Logger.IDOggetto = idDatiDocProforma
                        _Logger.Oggetto = "Proforma"
                        'Proxy
                        '_Logger.IndirizzoIP = HttpContext.Current.Request.UserHostAddress
                        If String.IsNullOrEmpty(Request.ServerVariables("HTTP_X_FORWARDED_FOR")) Then
                            _Logger.IndirizzoIP = Request.ServerVariables("REMOTE_ADDR")
                        Else
                            _Logger.IndirizzoIP = Request.ServerVariables("HTTP_X_FORWARDED_FOR")
                        End If
                        _Logger = LoggerController.Aggiorna(Dm, _Logger)
                        Dm.CommitTrans()
                    Catch ex As Exception
                        Dm.RollbackTrans()
                    End Try

                End If
            Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try
        End If

    End Sub
    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)

                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    Risorsa_Allegata.ValoreDB = el.Risorsa
                End If

        End Select
    End Sub

End Class