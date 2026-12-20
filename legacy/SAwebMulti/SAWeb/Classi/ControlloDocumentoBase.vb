Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller
Imports SAApplication.Oggetti
Imports SAApplication.Eccezioni
Imports SAApplication
Imports System.Reflection
<Serializable()> _
Public MustInherit Class ControlloDocumentoBase
    Inherits System.Web.UI.UserControl
    Private _IdentitaCorrente As Utente
    Private _IDDatiDocumento As Integer?
    Private _Sicurezza As Sicurezza
    Private _Testata As IntestazioneDocumento
    Private _ManagerErrori As ManagerErrori
    Private _IDTraccia As Integer?
    Private _IDPasso As Integer?

    Protected Friend Sub MostraErrore()
        DirectCast(Me.Page, PaginaBase).PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
        DirectCast(Me.Page, PaginaBase).PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
        DirectCast(Me.Page, PaginaBase).PopUp.Mostra()
    End Sub
    Public Property IDPasso() As Integer?
        Get
            Return _IDPasso
        End Get
        Set(ByVal Value As Integer?)
            _IDPasso = Value
        End Set
    End Property


    Public Property IDTraccia() As Integer?
        Get
            Return _IDTraccia
        End Get
        Set(ByVal Value As Integer?)
            _IDTraccia = Value
        End Set
    End Property
    Public Property TestoConfermaSuProsegui() As String
        Get
            Return ViewState("TestoConfermaSuProsegui")
        End Get
        Set(ByVal value As String)
            ViewState("TestoConfermaSuProsegui") = value
        End Set
    End Property


    Private _Documento As Documento
    Public Property Documento() As Documento
        Get
            Return _Documento

        End Get
        Set(ByVal Value As Documento)
            _Documento = Value
        End Set
    End Property

    Public Property ManagerErrori() As ManagerErrori
        Get
            Return _ManagerErrori
        End Get
        Set(ByVal Value As ManagerErrori)
            _ManagerErrori = Value
        End Set
    End Property

    Protected Friend MustOverride ReadOnly Property Controller() As String
    Public Property Testata() As IntestazioneDocumento
        Get
            Return _Testata
        End Get
        Set(ByVal Value As IntestazioneDocumento)
            _Testata = Value
        End Set
    End Property

    Public Sub LeggiSicurezza(ByVal _Control As Control)
        If TryCast(_Control, SAControl.Componenti.GeSezione) IsNot Nothing Then
            Dim Modifica As Boolean = Me.Sicurezza.Modifica
            Dim Visibile As Boolean = True 'Me.Sicurezza.Visualizza
            Try
                If Not String.IsNullOrEmpty(DirectCast(_Control, SAControl.Componenti.GeSezione).CodiceSezione) Then
                    Dim _Sezione As Sezione = Me.Documento.ModelloDocumento.Sezioni.Single(Function(Sez) Sez.Codice = TryCast(_Control, SAControl.Componenti.GeSezione).CodiceSezione)
                    Modifica = Modifica And _Sezione.Sicurezza.Modifica
                    Visibile = Visibile And _Sezione.Sicurezza.Visualizza
                End If
                DirectCast(_Control, SAControl.Componenti.GeSezione).Visible = Visibile
                DirectCast(_Control, SAControl.Componenti.GeSezione).SolaLettura = Not Modifica
            Catch ex As Exception
                TryCast(_Control, SAControl.Componenti.GeSezione).Visible = False
            End Try

        Else
            For Each _ControlSon In _Control.Controls
                LeggiSicurezza(_ControlSon)
            Next
        End If



    End Sub

    Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        Me.ManagerErrori = DirectCast(Me.Page, PaginaBase).ManagerErrori


        If Me.Documento IsNot Nothing And Not IsPostBack Then
            _Testata.Documento = Me.Documento
            _Testata.Carica()
        End If
        MyBase.OnLoad(e)

    End Sub
    Public Function SettaIDDatiDocumento(ByVal _IDDatiDocumento As Integer?, ByVal CodiceDocumento As String) As Documento
        Dim ControllerType As Type = Type.GetType(Me.Controller)
        If _IDDatiDocumento Is Nothing OrElse _IDDatiDocumento < 1 Then
            'Dim mi As MethodInfo = ControllerType.GetMethod("GetOggetto", New Type() {GetType(Integer?), GetType(Integer?)})
            'Me.Documento = DirectCast(mi.Invoke(Nothing, New Object() {Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente}), SAApplication.Oggetti.Documento)
            Dim mi As MethodInfo = ControllerType.GetMethod("GetOggetto", New Type() {GetType(Integer?), GetType(Integer?), GetType(String)})
            Me.Documento = DirectCast(mi.Invoke(Nothing, New Object() {Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, CodiceDocumento}), SAApplication.Oggetti.Documento)
            Me.Documento.ID = _IDDatiDocumento
        Else
            Dim mi As MethodInfo = ControllerType.GetMethod("GetOggetto", New Type() {GetType(SAApplication.DataManager), GetType(Integer?), GetType(Integer?)})
            Me.Documento = DirectCast(mi.Invoke(Nothing, New Object() {New SAApplication.DataManager, Me.IdentitaCorrente.ID, _IDDatiDocumento}), Documento)
        End If
        Return Me.Documento
    End Function
    Protected Friend ReadOnly Property IDDatiDocumento() As Integer?
        Get
            Return Me.Documento.ID
        End Get

    End Property
    Public Property IdentitaCorrente() As Utente
        Get
            Return (Me._IdentitaCorrente)
        End Get
        Set(ByVal Value As Utente)
            Me._IdentitaCorrente = Value
        End Set
    End Property

    Public Property Sicurezza() As Sicurezza
        Get
            If Me._Sicurezza Is Nothing Then Me._Sicurezza = Me.Documento.ModelloDocumento.Sicurezza
            Return Me._Sicurezza
        End Get
        Set(ByVal value As Sicurezza)
            Me._Sicurezza = value
        End Set
    End Property

    Public Overridable Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        _Testata.Documento = Me.Documento

        Try
            _Testata.Salva()
            Me.Documento = _Testata.Documento
        Catch ex As Exception
            Me.ManagerErrori.Errori.Push(New Errore("Testata", ex.Message, Errore.Severity.Info))
        End Try

    End Sub

    Public Overridable Sub Elimina(ByVal DM As SAApplication.DataManager)
        Try
            Me.Documento.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Me.Documento.IDUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID

        Catch ex As Exception
            Me.ManagerErrori.Errori.Push(New Errore("Testata", ex.Message, Errore.Severity.Info))
        End Try


    End Sub
    Public Overridable Function Stampa(ByVal DM As SAApplication.DataManager, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa)
        ' Salva(DM, True)
        Return Nothing
    End Function

    Public Overridable Sub PostCommit(ByVal DM As DataManager)

    End Sub
    Public Overridable Sub ModificaFascicolo(ByVal sender As Object, ByVal Command As String, ByVal _ElementoFascicolo As ElementoFascicolo)

    End Sub

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

    End Sub
End Class
