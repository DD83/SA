Imports System.Web.UI
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller
Imports SAWeb.Componenti
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports SAWeb
Imports System.Globalization
Imports System.Threading

Public Class PaginaBase
    Inherits System.Web.UI.Page

    Private _Sicurezza As Sicurezza
    Private _PopUp As GePopUp
    Private _ManagerErrori As New ManagerErrori
    Private _MostraAzioniDisponibili As Boolean = True
    Private _Stampe As List(Of Stampa)

    Public Sub New()

    End Sub
    Protected Overrides Sub InitializeCulture()
        MyBase.InitializeCulture()

        Dim c As CultureInfo = CultureInfo.CreateSpecificCulture(System.Configuration.ConfigurationManager.AppSettings("defaultLang"))
        Thread.CurrentThread.CurrentCulture = c
        Thread.CurrentThread.CurrentUICulture = c
    End Sub

    Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)

        If Not IsPostBack Then
            Dim Redirect As String = "FunzioneNonAutorizzata.html"
            Dim CodiceFunzione As String = Request.QueryString("CodFun")
            'Response.Write("CodiceFunzione:" & CodiceFunzione & "<br>")
            Dim Query As String = String.Empty
            Dim ApplicationPath As String = Request.ApplicationPath
            If Not ApplicationPath.EndsWith("/") Then ApplicationPath += "/"
            'Response.Write("ApplicationPath:" & ApplicationPath & "<br>")
            Dim NomePagina As String = Request.Path
            'Response.Write("NomePagina:" & NomePagina & "<br>")

            If Not String.IsNullOrEmpty(CodiceFunzione) Then
                Dim DM As New SAApplication.DataManager
                Try
                    Me.Funzione = FunzioneController.getOggetto(DM, CodiceFunzione, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                    Me.Sicurezza = Me.Funzione.Sicurezza
                    Me.Title = "SA &#169; - " & Funzione.Descrizione

                    If Me.Funzione.Sicurezza.Visualizza Then
                        Redirect = Me.Funzione.LinkUrl.TrimStart("/")
                        If Redirect.LastIndexOf("?") <> -1 Then _
                            Redirect = Redirect.Substring(0, Redirect.LastIndexOf("?"))
                        Query = Request.Url.Query
                    Else
                        Redirect = "Login.aspx"
                    End If
                Catch ex As Exception
                Finally
                    DM.Dispose()
                End Try
                'Response.Write("Redirect:" & Redirect & "<br>")
                'Response.End()

                If NomePagina <> ApplicationPath & Redirect Then Response.Redirect("~/" & Redirect & Query, True)

            Else
                If Not PaginaLibera(NomePagina) Then
                    Response.Redirect("~/" & Redirect & Query, True)
                End If
            End If
        End If

        If Me.Funzione IsNot Nothing Then
            Me.Sicurezza = Me.Funzione.Sicurezza
        End If

        If Me.Master IsNot Nothing Then
            _PopUp = Me.Master.FindControl("GePopUp1")
            AddHandler _PopUp.Ok_Click, New EventHandler(AddressOf On_OkClick)
            AddHandler _PopUp.Si_Click, New EventHandler(AddressOf On_SiClick)
            AddHandler _PopUp.No_Click, New EventHandler(AddressOf On_NoClick)
        End If

        MyBase.OnLoad(e)
    End Sub

    Public Property Stampe() As List(Of Stampa)
        Get
            Return _Stampe
        End Get
        Set(ByVal Value As List(Of Stampa))
            _Stampe = Value
            If Me.Master IsNot Nothing Then
                'DirectCast(Me.Master, SAWeb.MasterPage).CaricaStampe()
            End If
        End Set
    End Property

    Public Property MostraAzioniDisponibili() As Boolean
        Get
            Return _MostraAzioniDisponibili
        End Get
        Set(ByVal Value As Boolean)
            _MostraAzioniDisponibili = Value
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

    Protected Friend Property Funzione() As Funzione
        Get
            Return ViewState("Funzione")
        End Get
        Set(ByVal Value As Funzione)
            ViewState("Funzione") = Value
        End Set
    End Property

    Public ReadOnly Property IdentitaCorrente() As Utente
        Get
            Return SicurezzaUtente.IdentitaCorrente
        End Get
    End Property

    Public Property Sicurezza() As Sicurezza
        Get
            If Me._Sicurezza Is Nothing Then Return New Sicurezza()
            Return Me._Sicurezza
        End Get
        Set(ByVal value As Sicurezza)
            Me._Sicurezza = value
        End Set
    End Property

    Public ReadOnly Property PopUp() As GePopUp
        Get
            Return _PopUp
        End Get
    End Property


    Public Overridable Sub Inserisci()
    End Sub
    Public Overridable Sub Salva(ByVal _SalvaInBozza As Boolean)
    End Sub
    Public Overridable Sub Elimina()
    End Sub
    Public Overridable Function Stampa() As List(Of Stampa)
        Return Nothing
    End Function

    Public Overridable Sub InviaInVisione()

    End Sub
    Public Overridable Sub Inoltra()

    End Sub
    Public Overridable Sub Indietro()

    End Sub

    Public Overridable Sub Annulla()

    End Sub


    Protected Overridable Sub On_OkClick(ByVal sender As Object, ByVal e As EventArgs)

    End Sub
    Protected Overridable Sub On_SiClick(ByVal sender As Object, ByVal e As EventArgs)

    End Sub
    Protected Overridable Sub On_NoClick(ByVal sender As Object, ByVal e As EventArgs)

    End Sub


    Public ReadOnly Property GetPostBackControl() As Control
        Get
            Dim control As Control = Nothing
            Dim ctrlname As String = Me.Request.Params.Get("__EVENTTARGET")
            If Not String.IsNullOrEmpty(ctrlname) Then
                control = Me.FindControl(ctrlname)
            Else
                For Each ctl As String In Me.Request.Form
                    Dim c As Control = Me.FindControl(ctl)
                    If c IsNot Nothing AndAlso GetType(IButtonControl).IsAssignableFrom(c.GetType) Then
                        control = c
                        Exit For
                    End If
                Next

            End If
            Return control
        End Get

    End Property


    Private Function PaginaLibera(ByVal Pagina As String) As Boolean
        Dim risultato As Boolean = False
        'Dim PagineLibere As New List(Of String)
        'PagineLibere.Add("ProveInMaster.aspx")

        'If PagineLibere.Contains(Pagina.ToLower) Then
        'risultato = True
        'End If
        If Pagina.EndsWith("ProveInMaster.aspx", StringComparison.InvariantCultureIgnoreCase) Then risultato = True
        If Pagina.EndsWith("default.aspx", StringComparison.InvariantCultureIgnoreCase) Then risultato = True
        If Pagina.EndsWith("welcome.aspx", StringComparison.InvariantCultureIgnoreCase) Then risultato = True
        If Pagina.EndsWith("supporto.aspx", StringComparison.InvariantCultureIgnoreCase) Then risultato = True
        If Pagina.EndsWith("blank.aspx", StringComparison.InvariantCultureIgnoreCase) Then risultato = True

        Return risultato

    End Function


End Class
