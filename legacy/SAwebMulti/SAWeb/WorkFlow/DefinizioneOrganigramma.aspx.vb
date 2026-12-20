Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Utility


Partial Public Class DefinizioneOrganigramma
    Inherits PaginaBase
    Protected Property _Organigramma() As Organigramma
        Get
            If ViewState("Organigramma") Is Nothing Then ViewState("Organigramma") = New Organigramma

            Return ViewState("Organigramma")
        End Get
        Set(ByVal Value As Organigramma)
            ViewState("Organigramma") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Me.Page.Request.Item("id") IsNot Nothing AndAlso IsNumeric(Me.Page.Request.Item("id")) Then
                _Organigramma = OrganigrammaController.getOggetto(Me.IdentitaCorrente.IdCommittente, Integer.Parse(Me.Page.Request.Item("id")))
            End If
            If Me._Organigramma.Codice IsNot Nothing Then TXT_Codice.Text = Me._Organigramma.Codice
            If Me._Organigramma.Nome IsNot Nothing Then TXT_Nome.Text = Me._Organigramma.Nome
            If Me._Organigramma.Descrizione IsNot Nothing Then TXT_Descrizione.Text = Me._Organigramma.Descrizione
        Else
            Dim eventArg As String = Request("__EVENTARGUMENT")
            If eventArg = "Save" Then
                Salva(False)
            End If
        End If
        LetturaDati()
    End Sub
    
    Private Sub LetturaDati()
        'If Not AutoRizzaZioni.Modifica Then
        HDAutorizza.ValoreDB = "F"
        'End If

        If Me._Organigramma.ID.HasValue Then

            HDStepWorkflow.ValoreDB = ""
            HDCollegamentiStep.ValoreDB = ""
            For Each _RuoloOrg As RuoloOrganizzativo In Me._Organigramma.RuoliOrganizzativi
                HDStepWorkflow.ValoreDB += _RuoloOrg.ID & "ç" & _RuoloOrg.Nome & "ç" & _RuoloOrg.IDTipo & "ç" & _RuoloOrg.CoordinataX.ToString.Replace(",", ".") & "ç" & _RuoloOrg.CoordinataY.ToString.Replace(",", ".") & ","
                For Each IDRuoloFiglio As Integer In _RuoloOrg.RuoliOrganizzativiFigli
                    Dim IDRuoloFiglioLambda As Integer = IDRuoloFiglio
                    Dim _RuoloFiglio As RuoloOrganizzativo = Me._Organigramma.RuoliOrganizzativi.Find(Function(_Ruo) _Ruo.ID = IDRuoloFiglioLambda)
                    HDCollegamentiStep.ValoreDB += _RuoloOrg.Nome & "ç" & _RuoloFiglio.Nome & "ç ,"
                Next
            Next
            If Trim(HDStepWorkflow.ValoreDB) <> "" Then
                HDStepWorkflow.ValoreDB = HDStepWorkflow.ValoreDB.TrimEnd(","c)
            End If



            If Trim(HDCollegamentiStep.ValoreDB) <> "" Then
                HDCollegamentiStep.ValoreDB = HDCollegamentiStep.ValoreDB.TrimEnd(","c)
            End If
            ' HDStepWorkflow.ValoreDB = "115çAspiranti Conduttoriç0ç-150ç25,116çBuilding Managerç0ç-175ç-50,117çCommittenzaç0ç-100ç-225,118çDirezioneç1ç-150ç-450,119çSezione Contrattiç0ç-275ç-375,120çSegreteriaç0ç-275ç0,121çUfficio Contabilitaç0ç250ç-300,131çGromaSistemaç0ç-150ç-375,170çTecniciç0ç125ç-300,184çAiuto Sez. Contrattiç0ç-200ç-125,185çGretaç0ç-150ç-325,207çFornitoriç0ç0ç-375,283çCDAç0ç25ç-450,404çAiuto Sez. segreteriaç0ç-250ç75,414çResponsabile Tecnicoç0ç125ç-375,415çResponsabile Contabilitàç0ç250ç-375,817çVisoreç0ç75ç25,818çVisore Propertyç0ç75ç-75,819çVisore Facilityç0ç75ç-25,820çRevisore CLç0ç125ç-225,821çUff. Legale Committenteç0ç125ç-150,839çUff. Tecnico©Committenteç0ç0ç-150,840çCommissione Tecnicaç0ç175ç-450"
            'HDCollegamentiStep.ValoreDB = "DirezioneçSezione Contrattiç ,Sezione ContrattiçBuilding Managerç ,Building ManagerçAspiranti Conduttoriç ,Sezione ContrattiçSegreteriaç ,DirezioneçGromaSistemaç ,Sezione ContrattiçAiuto Sez. Contrattiç ,GromaSistemaçGretaç ,Sezione ContrattiçCommittenzaç ,DirezioneçCDAç ,SegreteriaçAiuto Sez. segreteriaç ,DirezioneçResponsabile Tecnicoç ,Responsabile TecnicoçTecniciç ,DirezioneçFornitoriç ,DirezioneçResponsabile Contabilitàç ,Responsabile ContabilitàçUfficio Contabilitaç ,CommittenzaçVisoreç ,CommittenzaçVisore Propertyç ,CommittenzaçVisore Facilityç ,TecniciçRevisore CLç ,CommittenzaçUff. Legale Committenteç ,CommittenzaçUff. Tecnico©Committenteç ,CDAçCommissione Tecnicaç ".TrimEnd(","c)

            'If Not Me.Page.Request.Params("zoomSize") Is Nothing Then
            '    zoomSize = Me.Page.Request.Params("zoomSize").ToString
            'Else
            HDzoomSize.ValoreDB = "1"
            'End If



        End If


    End Sub

    Public Sub SalvaStep(ByVal DM As SAApplication.DataManager)
        Dim _Org As Organigramma = Me._Organigramma
        Dim NewSteps As String = ""

        Dim ListaRO As New List(Of RuoloOrganizzativo)
        Dim _RuoliArray() As String = HDStepWorkflow.ValoreDB.Split(",")
        For Each RuoStr As String In _RuoliArray
            Dim CampiStep() As String = RuoStr.Split("ç")
            Dim index As Integer = If(CampiStep.Length = 5, 1, 0)
            Dim _RuoloOrgani As New RuoloOrganizzativo
            If CampiStep.Length = 5 AndAlso Not String.IsNullOrEmpty(CampiStep(0)) Then _RuoloOrgani.ID = CInt(CampiStep(0))
            _RuoloOrgani.Nome = CampiStep(index)
            _RuoloOrgani.CoordinataX = CDec(CampiStep(index + 2).Replace(".", ","))
            _RuoloOrgani.CoordinataY = CDec(CampiStep(index + 3).Replace(".", ","))
            _RuoloOrgani.IDOrganigramma = Me._Organigramma.ID
            _RuoloOrgani.IDTipo = 0
            _RuoloOrgani.SalvataggioCompleto = False
            _RuoloOrgani = RuoloOrganizzativoController.Aggiorna(DM, _RuoloOrgani)
            NewSteps += _RuoloOrgani.ID & "ç" & CampiStep(index) & "ç" & CampiStep(index + 1) & "ç" & CampiStep(index + 2) & "ç" & CampiStep(index + 3) & ","

            ListaRO.Add(_RuoloOrgani)
        Next
        NewSteps = NewSteps.TrimEnd(","c)
        Dim _ColsArray() As String = HDCollegamentiStep.ValoreDB.Split(",")
        For Each ColStr As String In _ColsArray
            Dim CampiCol() As String = ColStr.Split("ç")
            Dim _PassoIndex As Integer = ListaRO.FindIndex(Function(P) P.Nome = CampiCol(0))
            Dim _PassoFiglioIndex As Integer = ListaRO.FindIndex(Function(P) P.Nome = CampiCol(1))
            ListaRO(_PassoIndex).RuoliOrganizzativiFigli.Add(ListaRO(_PassoFiglioIndex).ID)
        Next
        RuoloOrganizzativoController.AggiornaCollegamenti(DM, Me._Organigramma.ID, ListaRO)
        Dim EquComparer As New GenericEqualityComparer(Of RuoloOrganizzativo)("ID")
        Dim GericCom As New GenericComparer(Of RuoloOrganizzativo)("ID", GenericComparer(Of Global.SAApplication.Oggetti.Supporto.RuoloOrganizzativo).TipiComparazioni.ComparazioneNumeri)

        Dim ListaRuoliDaeleminare As New List(Of RuoloOrganizzativo)
        If Me._Organigramma.RuoliOrganizzativi IsNot Nothing Then
            ListaRuoliDaeleminare.AddRange(Me._Organigramma.RuoliOrganizzativi.Except(ListaRO, EquComparer))
       
        End If


        For Each _RuoloDel As RuoloOrganizzativo In ListaRuoliDaeleminare
            _RuoloDel.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _RuoloDel.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
            _RuoloDel = RuoloOrganizzativoController.Aggiorna(DM, _RuoloDel)
        Next

    End Sub
    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim DM As New SAApplication.DataManager
        Try
            DM.BeginTrans()
            Dim _Org As Organigramma = Me._Organigramma
            GestioneOgetti.ScriviProprieta(_Org, "Codice", TXT_Codice.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Org, "Nome", TXT_Nome.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Org, "Descrizione", TXT_Descrizione.ValoreDB)
            _Org.IDUtente = Me.IdentitaCorrente.ID
            _Org.IDCommittente = Me.IdentitaCorrente.IdCommittente
            Me._Organigramma = OrganigrammaController.Aggiorna(DM, _Org)
            SalvaStep(DM)
            DM.CommitTrans()
            Me._Organigramma = OrganigrammaController.getOggetto(DM, Me.IdentitaCorrente.IdCommittente, Me._Organigramma.ID)
        Catch ex As Exception
            DM.RollbackTrans()
        Finally
            DM.Dispose()
        End Try
    End Sub
    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Salva(False)
    End Sub
End Class


