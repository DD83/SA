Imports SAApplication.Collezioni
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow.Passi
Imports SAApplication.Utility
Partial Public Class GestioneWorkFlow
    Inherits PaginaBase
    Protected Property TypeWorkFlow() As TipoWorkFlow
        Get
            If ViewState("TipoWorkFlow") Is Nothing Then ViewState("TipoWorkFlow") = New TipoWorkFlow

            Return ViewState("TipoWorkFlow")
        End Get
        Set(ByVal Value As TipoWorkFlow)
            ViewState("TipoWorkFlow") = Value
        End Set
    End Property
    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Me.Page.Request.Item("id") IsNot Nothing AndAlso IsNumeric(Me.Page.Request.Item("id")) Then
                TypeWorkFlow = TipoWorkFlowController.GetOggetto(Integer.Parse(Me.Page.Request.Item("id")), False)
            End If
            StrumentiControllo.RiempiListe(DDL_Tipologia.Items, TipoGenericoController.GetCategorieWorkFlow(Me.IdentitaCorrente.IdCommittente).ToArray, "ID", "DescrizioneTipo", True)
            StrumentiControllo.RiempiListe(DDl_Organigramma.Items, OrganigrammaController.ListeOrganigrammi(Me.IdentitaCorrente.IdCommittente).ToArray, "ID", "Nome", True)
            If Me.TypeWorkFlow.Codice IsNot Nothing Then TXT_Codice.Text = Me.TypeWorkFlow.Codice
            If Me.TypeWorkFlow.Nome IsNot Nothing Then TXT_Nome.Text = Me.TypeWorkFlow.Nome
            If Me.TypeWorkFlow.Descrizione IsNot Nothing Then TXT_Descrizione.Text = Me.TypeWorkFlow.Descrizione
            If Me.TypeWorkFlow.TempoMassimo IsNot Nothing Then TXT_TempoMax.Text = Me.TypeWorkFlow.TempoMassimo
            If Me.TypeWorkFlow.Organigramma IsNot Nothing AndAlso Not GestioneOgetti.NothingOrMinValue(Me.TypeWorkFlow.Organigramma.ID) Then DDl_Organigramma.SelectedValue = Me.TypeWorkFlow.Organigramma.ID
            If Me.TypeWorkFlow.Categoria.ID IsNot Nothing Then DDL_Tipologia.SelectedValue = Me.TypeWorkFlow.Categoria.ID
            If Me.TypeWorkFlow.Visibile IsNot Nothing Then CHK_Invisibile.Checked = Me.TypeWorkFlow.Visibile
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

        If Me.TypeWorkFlow.ID.HasValue Then
           
            HDStepWorkflow.ValoreDB = ""
            HDCollegamentiStep.ValoreDB = ""
            For Each _Passo As Passo In Me.TypeWorkFlow.Passi
                HDStepWorkflow.ValoreDB += _Passo.ID & "ç" & _Passo.Nome & "ç" & _Passo.IdTipoStep & "ç" & _Passo.CoordinataX.ToString.Replace(",", ".") & "ç" & _Passo.CoordinataY.ToString.Replace(",", ".") & ","
                For Each IDPassoFiglio As Integer In _Passo.PassiFigli.Keys
                    Dim _PassoFiglio As Passo = Me.TypeWorkFlow.Passi.GetItem(IDPassoFiglio)
                    HDCollegamentiStep.ValoreDB += _Passo.Nome & "ç" & _PassoFiglio.Nome & "ç" & _Passo.PassiFigli(IDPassoFiglio) & "ç" & _PassoFiglio.PassiPadri(_Passo.ID) & ","
                Next
            Next
            If Trim(HDStepWorkflow.ValoreDB) <> "" Then
                HDStepWorkflow.ValoreDB = HDStepWorkflow.ValoreDB.TrimEnd(","c)
            End If


            
            If Trim(HDCollegamentiStep.ValoreDB) <> "" Then
                HDCollegamentiStep.ValoreDB = HDCollegamentiStep.ValoreDB.TrimEnd(","c)
            End If
            'If Not Me.Page.Request.Params("zoomSize") Is Nothing Then
            '    zoomSize = Me.Page.Request.Params("zoomSize").ToString
            'Else
            HDzoomSize.ValoreDB = "1"
            'End If



        End If


    End Sub
    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim DM As New SAApplication.DataManager
        Try
            DM.BeginTrans()
            Dim _TipoW As TipoWorkFlow = Me.TypeWorkFlow
            GestioneOgetti.ScriviProprieta(_TipoW, "Codice", TXT_Codice.ValoreDB)
            GestioneOgetti.ScriviProprieta(_TipoW, "Nome", TXT_Nome.ValoreDB)
            GestioneOgetti.ScriviProprieta(_TipoW, "Descrizione", TXT_Descrizione.ValoreDB)
            GestioneOgetti.ScriviProprieta(_TipoW, "TempoMassimo", TXT_TempoMax.ValoreDB)
            GestioneOgetti.ScriviProprieta(_TipoW, "Organigramma.ID", DDl_Organigramma.ValoreDB)
            GestioneOgetti.ScriviProprieta(_TipoW, "Categoria.ID", DDL_Tipologia.ValoreDB)
            GestioneOgetti.ScriviProprieta(_TipoW, "Visibile", CHK_Invisibile.ValoreDB)
            _TipoW.IDUtente = Me.IdentitaCorrente.ID
            If CHK_AssegnatoACommittente.Checked Then
                _TipoW.IDCommittente = Me.IdentitaCorrente.IdCommittente
            Else
                'Da fare ciclando x tutte le committenti

                _TipoW.IDCommittente = Me.IdentitaCorrente.IdCommittente
            End If
            _TipoW = TipoWorkFlowController.Aggiorna(DM, _TipoW)
            Me.TypeWorkFlow = _TipoW
            SalvaStep(DM)
            Me.TypeWorkFlow = TipoWorkFlowController.GetOggetto(DM, _TipoW.ID, False)
            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
        Finally
            DM.Dispose()
        End Try
    End Sub
    Public Sub SalvaStep(ByVal DM As SAApplication.DataManager)
        Dim _TipoWorkFlow As TipoWorkFlow = Me.TypeWorkFlow

        Dim NewSteps As String = ""
     
        Dim ListaPassi As New List(Of Passo)
        Dim _StepsArray() As String = HDStepWorkflow.ValoreDB.Split(",")
        For Each StepStr As String In _StepsArray
            Dim CampiStep() As String = StepStr.Split("ç")
            Dim index As Integer = If(CampiStep.Length = 5, 1, 0)
            Dim _Passo As Passo = PassoController.InstancePasso(CInt(CampiStep(index + 1)))
            If CampiStep.Length = 5 AndAlso Not String.IsNullOrEmpty(CampiStep(0)) Then _Passo.ID = CInt(CampiStep(0))
            _Passo.Nome = CampiStep(index)
            _Passo.CoordinataX = CDec(CampiStep(index + 2).Replace(".", ","))
            _Passo.CoordinataY = CDec(CampiStep(index + 3).Replace(".", ","))
            _Passo.IDWorkflow = Me.TypeWorkFlow.ID
            _Passo = PassoController.Aggiorna(DM, _Passo)
            NewSteps += _Passo.ID & "ç" & CampiStep(index) & "ç" & CampiStep(index + 1) & "ç" & CampiStep(index + 2) & "ç" & CampiStep(index + 3) & ","

            ListaPassi.Add(_Passo)
        Next
        NewSteps = NewSteps.TrimEnd(","c)
        Dim _ColsArray() As String = HDCollegamentiStep.ValoreDB.Split(",")
        For Each ColStr As String In _ColsArray
            Dim CampiCol() As String = ColStr.Split("ç")
            Dim _PassoIndex As Integer = ListaPassi.FindIndex(Function(P) P.Nome = CampiCol(0))
            Dim _PassoFiglioIndex As Integer = ListaPassi.FindIndex(Function(P) P.Nome = CampiCol(1))
            ListaPassi(_PassoIndex).PassiFigli.Add(ListaPassi(_PassoFiglioIndex).ID, CampiCol(2))
            ListaPassi(_PassoFiglioIndex).PassiPadri.Add(ListaPassi(_PassoIndex).ID, CampiCol(3))
        Next
        PassoController.AggiornaCollegamenti(DM, Me.TypeWorkFlow.ID, ListaPassi)
        If Me.TypeWorkFlow.Passi IsNot Nothing Then
            Dim ListaPassiDaeleminare As IEnumerable(Of Passo) = Me.TypeWorkFlow.Passi.Except(ListaPassi, New PassiComparer())
            For Each _Passo As Passo In ListaPassiDaeleminare
                _Passo.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _Passo.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
                _Passo = PassoController.Aggiorna(DM, _Passo)
            Next
        End If
    End Sub
    Public Class PassiComparer
        Implements IEqualityComparer(Of Passo)

        Public Function Equals1(ByVal x As Passo, ByVal y As Passo) As Boolean _
            Implements IEqualityComparer(Of Passo).Equals

            ' Check whether the compared objects reference the same data.
            If x Is y Then Return True

            ' Check whether any of the compared objects is null.
            If x Is Nothing OrElse y Is Nothing Then Return False

            ' Check whether the products' properties are equal.
            Return (x.ID = y.ID)
        End Function

        Public Function GetHashCode1(ByVal product As Passo) As Integer _
            Implements IEqualityComparer(Of Passo).GetHashCode


            Return False
        End Function
    End Class

    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Salva(False)
    End Sub
End Class