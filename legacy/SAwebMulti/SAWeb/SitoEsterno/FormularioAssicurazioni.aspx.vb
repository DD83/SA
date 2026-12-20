Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto

Public Class FormularioAssicurazioni
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Dm As New SAApplication.DataManager()
        If Not IsPostBack Then
            Dim IDDatidocFormulario As Integer
            Try
                IDDatidocFormulario = Request("Id")
                Dim f As Formulario = FormularioController.GetOggetto(Dm, Nothing, IDDatidocFormulario)
                f.Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, IDDatidocFormulario)
                If f.DataSvuotamento.HasValue Then lbl_DataSvuotamento.Text = f.DataSvuotamento
                If f.CLO IsNot Nothing Then lbl_CLO.Text = f.CLO.Persona.Denominazione
                If f.Risorsa.ID.HasValue Then Ris_Doc.ValoreDB = f.Risorsa

                Try
                    Dm.BeginTrans()
                    Dim _Logger As New Logger
                    _Logger.IDUtente = Me.IdentitaCorrente.ID
                    _Logger.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Logger.IDOggetto = IDDatidocFormulario
                    _Logger.Oggetto = "Formulario"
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
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If

        
    End Sub

End Class