Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto
Imports SAWeb.Componenti

Public Class MascheraSinistroFAI
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                If Not Request("IdDatiDoc") Is Nothing Then
                    Dim idDatiDocProforma As Integer? = CInt(Request("IdDatiDoc"))
                    Dim idUtenteRoot As Integer = Dm.ExScalarSql("select idutente from logins where userid='Root'")
                    Dim p As SAApplication.Oggetti.Documenti.Proforma = ProFormaController.GetOggetto(Dm, idUtenteRoot, idDatiDocProforma)

                    txt_DataSinistro.Text = p.Pratica.DataCreazione
                    txt_comune.Text = p.Pratica.Zona.Comune
                    txt_Indirizzo.Text = p.Pratica.Zona.Indirizzo

                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, idUtenteRoot, idDatiDocProforma)

                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, idUtenteRoot, p.Pratica.ID)
                    Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
                    _Elementi.AddRange(_Elementi2)


                    gv_Allegati.DataSource = _Elementi
                    gv_Allegati.DataBind()

                    Try
                        Dm.BeginTrans()
                        Dim _Logger As New Logger
                        _Logger.IDUtente = Me.IdentitaCorrente.ID
                        _Logger.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Logger.IDOggetto = idDatiDocProforma
                        _Logger.Oggetto = "MascheraSinistroFAI"
                        'Proxy
                        '_Logger.IndirizzoIP = HttpContext.Current.Request.UserHostAddress
                        If String.IsNullOrEmpty(Request.ServerVariables("HTTP_X_FORWARDED_FOR")) Then
                            _Logger.IndirizzoIP = Request.ServerVariables("REMOTE_ADDR")
                        Else
                            _Logger.IndirizzoIP = Request.ServerVariables("HTTP_X_FORWARDED_FOR")
                        End If
                        _Logger = LoggerController.Aggiorna(Dm, _Logger)
                        'Dm.CommitTrans()
                    Catch ex As Exception
                        Dm.RollbackTrans()
                    End Try
                End If
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub


    Private Sub gv_Allegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Allegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Ris_Allegato"), GeRisorsaManager)

                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    Risorsa_Allegata.ValoreDB = el.Risorsa
                End If

        End Select
    End Sub
End Class