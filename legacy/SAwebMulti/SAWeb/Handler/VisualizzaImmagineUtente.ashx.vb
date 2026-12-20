Imports System.Web
Imports System.Web.Services
Imports SAApplication.Oggetti.Supporto


Public Class VisualizzaImmagineUtente
    Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        'Dim a As Byte() = SicurezzaUtente.IdentitaCorrente.Persona.ByteFoto
        'context.Response.ContentType = "image/jpeg"
        'If a IsNot Nothing Then
        '    Try
        '        context.Response.OutputStream.Write(a, 0, a.Length)
        '    Catch
        '    End Try
        'Else
        '    a = System.IO.File.ReadAllBytes(HttpContext.Current.Server.MapPath(HttpContext.Current.Request.ApplicationPath & "/images/master/User/User.png"))
        'End If
    End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class