Imports SAControl
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow
Imports ObjP = SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti
Imports SAApplication.Utility
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication
Imports System.Reflection
Namespace Componenti
    Partial Public Class SottoProcesso
        Inherits System.Web.UI.UserControl
        Implements IControlloPasso, IGeControllo
        Private _IdentitaCorrente As Utente
        Private _Passo As Passo
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not IsPostBack Then
                txt_Descrizione.Text = Me.Passo.Descrizione
                StrumentiControllo.RiempiListe(ddl_WorkFlow.Items, TipoWorkFlowController.GetLista(Me.IdentitaCorrente.IdCommittente).ToArray, "ID", "Nome", True)
                Dim _Sotto As ObjP.SottoProcesso = DirectCast(Me.Passo, ObjP.SottoProcesso)
                If _Sotto.StepNecessario.HasValue Then _
                        chk_Necessario.Checked = _Sotto.StepNecessario
                txt_Giorni.ValoreDB = _Sotto.TempoMassimo
                txt_MetodoProcedura.ValoreDB = _Sotto.MetodoProcedura
                If _Sotto.IDWorkFlowDestinazione.HasValue Then
                    ddl_WorkFlow.SelectedValue = _Sotto.IDWorkFlowDestinazione
                    ddl_WorkFlow_SelectedIndexChanged(ddl_Passi, Nothing)
                    If _Sotto.IDStepDestinazione.HasValue Then _
                    ddl_Passi.SelectedValue = _Sotto.IDStepDestinazione
                End If
            End If
        End Sub
#Region "Interfaccia"
        Private _CampoDB As String

        Private _SolaLettura As Boolean = False
        Public Property CampoDB() As String Implements SAControl.IGeControllo.CampoDB
            Get
                Return _CampoDB
            End Get
            Set(ByVal value As String)
                _CampoDB = value
            End Set
        End Property
        Public Property Obbligatorio() As Boolean Implements SAControl.IGeControllo.Obbligatorio
            Get
                Return Nothing
            End Get
            Set(ByVal value As Boolean)

            End Set
        End Property

        Public Property SolaLettura() As Boolean Implements SAControl.IGeControllo.SolaLettura
            Get
                Return _SolaLettura
            End Get
            Set(ByVal value As Boolean)
                _SolaLettura = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements SAControl.IGeControllo.ValoreDB
            Get

                Return Nothing
            End Get
            Set(ByVal value As Object)

            End Set
        End Property


#End Region


        Public Property Passo() As SAApplication.Oggetti.EntitaWorkFlow.Passo Implements IControlloPasso.Passo
            Get
                Return _Passo
            End Get
            Set(ByVal value As SAApplication.Oggetti.EntitaWorkFlow.Passo)

                _Passo = value
            End Set
        End Property

        Public Sub Salva(ByVal Dm As DataManager) Implements IControlloPasso.Salva
            Dim _Passo As ObjP.SottoProcesso = Me.Passo
            _Passo.SalvataggioTotale = True
            GestioneOgetti.ScriviProprieta(_Passo, "Descrizione", txt_Descrizione.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "StepNecessario", chk_Necessario.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "TempoMassimo", txt_Giorni.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "MetodoProcedura", txt_MetodoProcedura.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "IDWorkFlowDestinazione", ddl_WorkFlow.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "IDStepDestinazione", ddl_Passi.ValoreDB)
            _Passo = PassoController.Aggiorna(Dm, _Passo)
        End Sub

        Public Property IdentitaCorrente() As SAApplication.Oggetti.Utente Implements IControlloPasso.IdentitaCorrente
            Get
                Return (Me._IdentitaCorrente)
            End Get
            Set(ByVal Value As Utente)
                Me._IdentitaCorrente = Value
            End Set
        End Property

        Private Sub ddl_WorkFlow_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_WorkFlow.SelectedIndexChanged

            ddl_Passi.Items.Clear()

            If ddl_WorkFlow.SelectedIndex > -1 And Not String.IsNullOrEmpty(ddl_WorkFlow.SelectedValue) Then
                StrumentiControllo.RiempiListe(ddl_Passi.Items, PassoController.CaricaPassi(Integer.Parse(ddl_WorkFlow.SelectedValue)).toList.ToArray, "ID", "Nome", True)
            End If
        End Sub
    End Class
End Namespace