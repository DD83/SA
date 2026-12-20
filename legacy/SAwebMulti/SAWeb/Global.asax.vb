Imports SAApplication.Oggetti.Supporto
Imports System.Web.Security
Imports System.Security.Principal
Imports SAApplication
Imports SAApplication.Oggetti
Imports System.Web.DynamicData
Imports System.Web.Routing
Imports System.Collections.Generic
Imports SAControl.DynamicData

Public Class Global_asax
    Inherits System.Web.HttpApplication

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Generato quando l'applicazione viene avviata
        RegisterRoutes(RouteTable.Routes)
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", New ScriptResourceDefinition With {
                                                          .Path = "~/js/jquery-1.9.1.min.js",
                                                          .DebugPath = "~/js/jquery-1.9.1.min.js",
                                                          .CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.9.1.min.js",
                                                          .CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.9.1.min.js"
                                                      })
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Generato quando la sessione viene avviata
    End Sub

    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Generato all'inizio di ogni richiesta
    End Sub

    Sub Application_AuthenticateRequest(ByVal sender As Object, ByVal e As EventArgs)

        ' Estrazione del cookie di autenticazione tramite form
        Dim cookieName As String = FormsAuthentication.FormsCookieName
        Dim authCookie As HttpCookie = Context.Request.Cookies(cookieName)

        If authCookie Is Nothing Then
            ' Non esiste il cookie. 
            Return
        End If

        Dim authTicket As FormsAuthenticationTicket = Nothing
        Try
            authTicket = FormsAuthentication.Decrypt(authCookie.Value)
        Catch ex As Exception
            ' Loggare l'accesso!!!!
            Return
        End Try
        If authTicket Is Nothing Then
            ' Fallita la decrittazione del cookie. 
            Return
        End If
        Dim DatiUtente() As String = authTicket.UserData.Split("|"c)

        '' Creazione dell'oggetti Identity
        Dim id As New FormsIdentity(authTicket)
        '' Questa principal attraverserà le request. 
        'Dim principal As New GenericPrincipal(id, roles)
        '' Attacco la nuova principal al HttpContext corrente
        'Context.User = principal

        Dim GretaIdentity As Utente = New Utente(id, 0, 0, "")

        GretaIdentity.UserName = DatiUtente(0)
        GretaIdentity.ID = CInt(DatiUtente(1))
        GretaIdentity.Persona.ID = CInt(DatiUtente(1))
        GretaIdentity.UserRole = CInt(DatiUtente(2))
        GretaIdentity.Persona.Cognome = DatiUtente(3)
        GretaIdentity.Persona.Nome = DatiUtente(4)
        GretaIdentity.IdCommittente = CInt(DatiUtente(5))
        GretaIdentity.CodCommittente = DatiUtente(6)
        GretaIdentity.IDUtenteCommittente = CInt(DatiUtente(7))
        GretaIdentity.Interno = Boolean.Parse(DatiUtente(8))
        GretaIdentity.IDDominio = CInt(DatiUtente(9))
        GretaIdentity.CodRuolo = DatiUtente(10)
        GretaIdentity.Ruolo = DatiUtente(11)

        Context.User = GretaIdentity

    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Generato quando si verifica un errore
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Generato al termine della sessione
    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Generato al termine dell'applicazione
    End Sub
    Public Shared Sub RegisterRoutes(ByVal routes As RouteCollection)
        Dim model As New MetaModel()

        ' use the AdvancedFieldTemplateFactory to get automatic support for extra field templates such as 'Enumeration'
        model.FieldTemplateFactory = New AdvancedFieldTemplateFactory()
        ' model.RegisterContext(GetType(SAApplication.Controller.Supporto.Anagrafica.AssicurazioneController), New ContextConfiguration())


    End Sub

End Class