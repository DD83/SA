Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti
Imports SAApplication

Public Class GestionePraticaCLO
    Inherits PaginaBase

#Region "Generic"

    'Private Function GetUserFolderName(ByVal useSessionID As Boolean) As String

    '    Dim sessionPath As String

    '    If useSessionID Then
    '        Dim ss As HttpSessionState = HttpContext.Current.Session
    '        sessionPath = ss.SessionID
    '    Else
    '        sessionPath = DateAndTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyy_MM_dd-H_mm")
    '    End If

    '    Return sessionPath & "_" & System.Guid.NewGuid.ToString()

    'End Function

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        DirectCast(Me.Master, SAWeb.MasterPage).MostraPannelloDiSinistra = False
        If Not IsPostBack Then
            Dim DM As New DataManager
            Try
                Dim _Pratica As SAApplication.Oggetti.Documenti.Pratica = PraticaController.GetOggetto(DM, Me.IdentitaCorrente.ID, CInt(Me.Page.Request("ID")))
                
                lbl_comune.ValoreDB = _Pratica.Zona.Comune
                lbl_DataSinistro.ValoreDB = _Pratica.DataDocumento
                lbl_Indirizzo.ValoreDB = _Pratica.IndirizzoIncidente
                lbl_NumeroPratica.ValoreDB = _Pratica.Numero
                Dim listaForn As List(Of Fornitore) = FornitoreController.GetFornitoriIntervenuti(_Pratica.ID)
                Dim _Fornitore As Fornitore = listaForn.Find(Function(F) F.TipoIntervento = "Verbale Integrale")
                If _Fornitore IsNot Nothing AndAlso _Fornitore.Persona IsNot Nothing Then
                    lbl_Corpo.ValoreDB = _Fornitore.Persona.Denominazione
                    hm_contatti.DynamicContextKey = _Fornitore.ID.ToString
                    img_contatti.Visible = True
                End If

                Dim listaVeicolo As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(DM, _Pratica.ID)
                rp_Veicoli.DataSource = listaVeicolo
                rp_Veicoli.DataBind()
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
           
        End If
    End Sub

End Class