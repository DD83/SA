Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports Config = System.Configuration.ConfigurationManager
Imports SAWeb.Componenti
Imports SAApplication.DataUtility.Serializzazione

Public Class MascheraSinistroEnte
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                Dim IDDatiDocumento As Integer? = If(Request.Params("IdDatiDoc") Is Nothing, Nothing, Integer.Parse(Request.Params("IdDatiDoc")))
                Dim _Pratica As SAApplication.Oggetti.Documenti.Pratica
                If IDDatiDocumento AndAlso IDDatiDocumento > 0 Then
                    _Pratica = PraticaController.GetOggetto(Dm, Me.IdentitaCorrente.ID, IDDatiDocumento)
                    With _Pratica.Zona
                        If .IdRegione.HasValue Then
                            AUT_Regione.Text = .Regione
                            AUT_Regione.ValoreDB = .IdRegione
                            AUT_Provincia.ContextKey = .IdRegione
                        End If

                        If .IdProvincia.HasValue Then
                            AUT_Provincia.ValoreDB = .IdProvincia
                            AUT_Provincia.Text = .Provincia
                            AUT_Comune.ContextKey = .IdProvincia
                        End If
                        If .IdComune.HasValue Then
                            AUT_Comune.ValoreDB = .IdComune
                            AUT_Comune.Text = .Comune
                            StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, ZonaController.GetCircoscizioni(.IdComune).ToArray, "IdCircoscrizione", "Circoscrizione", True, True)
                            DDL_Circoscrizione.SolaLettura = (DDL_Circoscrizione.Items.Count > 1)
                            StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(.IdRegione, .IdProvincia, .IdComune, .IdCircoscrizione, False).ToArray, "IDTipoStrada", "TipoStrada", True, True)
                            If .IDTipoStrada.HasValue Then
                                If Not String.IsNullOrEmpty(.CodiceTipoStrada) AndAlso .CodiceTipoStrada = "A" Then
                                    chk_Autostrada.Checked = True
                                    'Autostrade(Autostrada, Nothing)
                                Else
                                    DDL_TipoStrada.SelectedValue = .IDTipoStrada
                                End If
                            End If
                        End If
                        If .IdCircoscrizione.HasValue Then DDL_Circoscrizione.SelectedValue = .IdCircoscrizione
                        If .IDStrada.HasValue Then
                            AUT_NumeroStrada.ValoreDB = .IDStrada
                            If Not String.IsNullOrEmpty(.NumeroStrada) Then AUT_NumeroStrada.Text = .NumeroStrada
                            StrumentiControllo.RiempiListe(DDL_Direzione.Items, ZonaController.GetDirezioni(.IDStrada).ToArray, "Direzione", "Direzione", True, True)
                        End If
                        If .KM.HasValue Then txt_Chilometro.Text = .KM.ToString
                        If Not String.IsNullOrEmpty(.Direzione) Then DDL_Direzione.SelectedValue = .Direzione
                        If .IdTratta.HasValue Then HD_IDTratta.Value = .IdTratta

                        VisualizzaZona(chk_Autostrada.Checked)
                    End With
                    If Not String.IsNullOrEmpty(_Pratica.IndirizzoIncidente) Then txt_Indirizzo.Text = _Pratica.IndirizzoIncidente

                    'ae:23/05/2013
                    txt_NoteGestore.SolaLettura = True
                    If Not String.IsNullOrEmpty(_Pratica.NoteGestore) Then txt_NoteGestore.Text = _Pratica.NoteGestore
                    '---------------------------

                    If Not GestioneOgetti.NothingOrMinValue(_Pratica.Latitudine) AndAlso Not GestioneOgetti.NothingOrMinValue(_Pratica.Longitudine) Then
                        HL_apriMappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", _Pratica.Latitudine.ToString, _Pratica.Longitudine.ToString)
                        HL_apriMappa.Visible = True
                        HD_Latitudine.ValoreDB = _Pratica.Latitudine
                        HD_Longitudine.ValoreDB = _Pratica.Longitudine
                    End If
                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, IDDatiDocumento)
                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(el) el.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato AndAlso Not String.IsNullOrEmpty(el.Risorsa.NomeFile) AndAlso _
                                                                         (el.Risorsa.NomeFile.ToLower.Contains(".pdf".ToLower) Or el.Risorsa.RisorsaGrafica))

                    gv_Allegati.DataSource = _Elementi
                    gv_Allegati.DataBind()

                    Try
                        Dm.BeginTrans()
                        Dim _Logger As New Logger
                        _Logger.IDUtente = Me.IdentitaCorrente.ID
                        _Logger.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Logger.IDOggetto = IDDatiDocumento
                        _Logger.Oggetto = "Pratica"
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
                Throw ex
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub
    Private Sub VisualizzaZona(ByVal _AutoStrada As Boolean)
        Autostradale.Visible = _AutoStrada
        'lbl_Tratta.Visible = Autostradale.Visible
        NoAutostradale.Visible = Not Autostradale.Visible

    End Sub
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)

    End Sub
    Private Sub gv_Allegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_Allegati.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ris As GeRisorsaManager = e.Row.FindControl("Ris_Allegato")
            ris.ValoreDB = DirectCast(e.Row.DataItem, ElementoFascicolo).Risorsa


            ' AddHandler ris.RisorsaCaricata, New GeRisorsaManager.RisorsaCaricataHandler(AddressOf UpdateRisorsa)
        End If
    End Sub
End Class