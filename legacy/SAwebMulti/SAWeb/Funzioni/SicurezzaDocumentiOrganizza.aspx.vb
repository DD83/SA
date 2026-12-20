Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto
Imports SAApplication
Partial Public Class SicurezzaDocumentiOrganizza
    Inherits PaginaBase
    Public Property ModDocumento() As SAApplication.Oggetti.Supporto.ModelloDocumento
        Get
            Return LeggiDatiTemporanei(ViewState("ModDocumento"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.Supporto.ModelloDocumento)
            ViewState("ModDocumento") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Property Organigramma() As SAApplication.Oggetti.Organigramma
        Get
            Return LeggiDatiTemporanei(ViewState("Organigramma"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.Organigramma)
            ViewState("Organigramma") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim DM As New SAApplication.DataManager
            Try
                Dim _IDModDocumento As Integer = Integer.Parse(Request.Params("ID"))
                HDIDWorkFlow.ValoreDB = _IDModDocumento
                Me.ModDocumento = ModelloDocumentoController.getOggetto(DM, _IDModDocumento)
                Txt_Codice.ValoreDB = Me.ModDocumento.Codice
                Txt_Descrizione.ValoreDB = Me.ModDocumento.Descrizione
                Txt_Nome.ValoreDB = Me.ModDocumento.Nome
                StrumentiControllo.RiempiListe(ddl_organiz.Items, OrganigrammaController.ListeOrganigrammi(Me.IdentitaCorrente.IdCommittente).ToArray, "ID", "Nome", True)
                ddl_organiz.SelectedValue = Me.ModDocumento.Organigramma.ID
                Me.Organigramma = OrganigrammaController.getOggetto(Me.IdentitaCorrente.IdCommittente, Me.ModDocumento.Organigramma.ID)
                LetturaDati()
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

        End If
    End Sub

    Private Sub LetturaDati()
        HDAutorizza.ValoreDB = "F"
        If Me.Organigramma.ID.HasValue Then
            HDStepWorkflow.ValoreDB = ""
            HDCollegamentiStep.ValoreDB = ""
            For Each _RuoloOrg As RuoloOrganizzativo In Me.Organigramma.RuoliOrganizzativi
                HDStepWorkflow.ValoreDB += _RuoloOrg.ID & "ç" & _RuoloOrg.Nome & "ç" & _RuoloOrg.IDTipo & "ç" & _RuoloOrg.CoordinataX.ToString.Replace(",", ".") & "ç" & _RuoloOrg.CoordinataY.ToString.Replace(",", ".") & ","
                For Each IDRuoloFiglio As Integer In _RuoloOrg.RuoliOrganizzativiFigli
                    Dim IDRuoloFiglioLambda As Integer = IDRuoloFiglio
                    Dim _RuoloFiglio As RuoloOrganizzativo = Me.Organigramma.RuoliOrganizzativi.Find(Function(_Ruo) _Ruo.ID = IDRuoloFiglioLambda)
                    HDCollegamentiStep.ValoreDB += _RuoloOrg.Nome & "ç" & _RuoloFiglio.Nome & "ç ,"
                Next
            Next
            If Trim(HDStepWorkflow.ValoreDB) <> "" Then
                HDStepWorkflow.ValoreDB = HDStepWorkflow.ValoreDB.TrimEnd(","c)
            End If



            If Trim(HDCollegamentiStep.ValoreDB) <> "" Then
                HDCollegamentiStep.ValoreDB = HDCollegamentiStep.ValoreDB.TrimEnd(","c)
            End If
            HDzoomSize.ValoreDB = "1"
        End If
    End Sub

    Private Sub ddl_organiz_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_organiz.SelectedIndexChanged
        If ddl_organiz.SelectedIndex > -1 Then
            Me.Organigramma = OrganigrammaController.getOggetto(Me.IdentitaCorrente.IdCommittente, Integer.Parse(ddl_organiz.SelectedValue))
            Dim _ModeDoc As ModelloDocumento = Me.ModDocumento
            _ModeDoc.Organigramma.ID = Me.Organigramma.ID
            Me.ModDocumento = _ModeDoc
            LetturaDati()
            Dim DM As New DataManager
            Try
                DM.BeginTrans()
                ModelloDocumentoController.AggiornaSicurezza(DM, Me.ModDocumento)
                DM.CommitTrans()
            Catch ex As Exception
                DM.RollbackTrans()
                Throw ex
            Finally
                DM.Dispose()
            End Try

        End If
    End Sub

End Class