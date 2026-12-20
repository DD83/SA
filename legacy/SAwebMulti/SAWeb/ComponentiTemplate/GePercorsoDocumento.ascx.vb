Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Collezioni
Imports SAApplication.Utility
Partial Public Class GePercorsoDocumento
    Inherits System.Web.UI.UserControl


    Private _Tracce As PilaTracce(Of Traccia)

    Public Property Tracce() As PilaTracce(Of Traccia)
        Get
            Return _Tracce
        End Get
        Set(ByVal Value As PilaTracce(Of Traccia))
            _Tracce = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack AndAlso Me.Visible Then

            Dim _ListaTracce As List(Of Traccia) = _Tracce.ToList.FindAll(Function(_Tra) _Tra.Passo.Nome <> "Fine" AndAlso _Tra.Passo.Nome <> "Inizio")
            Dim _Compa As New GenericComparer(Of Traccia)("ID", GenericComparer(Of Global.SAApplication.Oggetti.EntitaWorkFlow.Traccia).TipiComparazioni.ComparazioneNumeri)
            _ListaTracce.Sort(_Compa)
            GV_Tracce.DataSource = _ListaTracce
            GV_Tracce.DataBind()
            'Dim t As Traccia
            't.WorkFlow.Descrizione
        End If
    End Sub

    Public ReadOnly Property Stato(ByVal IDStato As Integer) As String
        Get
            Dim StatoTraccia As Traccia.StatiTraccia = IDStato
            Return StatoTraccia.ToString
        End Get
    End Property

   
End Class