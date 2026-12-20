Imports System
Imports System.Xml
Imports System.Net
Imports System.IO
Imports System.Text
Imports System.Type

Imports System.Web.Services.Protocols

Namespace Utility
    Public Class Soap
        Implements IDisposable

        Private HTTPReq As HttpWebRequest
        Private HTTPRes As HttpWebResponse
        Private _SoapBody As String
        Private _Credenziali As NetworkCredential

        Public Sub New(ByVal Url As String)
            HTTPReq = CType(WebRequest.CreateDefault(New System.Uri(Url)), HttpWebRequest)
            HTTPReq.ContentType = "text/xml; charset=""utf-8"""
            HTTPReq.Method = "POST"
        End Sub

        Public Property SoapBody() As String
            Get
                Return _SoapBody
            End Get
            Set(ByVal value As String)
                _SoapBody = value
            End Set
        End Property
        Public Property SoapHeader() As String
            Get
                Return _SoapBody
            End Get
            Set(ByVal value As String)
                _SoapBody = value
            End Set
        End Property
        Public Property Credenziali() As NetworkCredential
            Get
                Return _Credenziali
            End Get
            Set(ByVal value As NetworkCredential)
                _Credenziali = value
            End Set
        End Property


        Public Sub Invia()
            If String.IsNullOrEmpty(Me.SoapBody) Then Throw New Exception("Richiesta vuota")

            If Me.Credenziali IsNot Nothing Then HTTPReq.Credentials = Me.Credenziali

            Dim StreamInvio As StreamWriter = Nothing
            Dim Messaggio As New StringBuilder

            Messaggio.AppendLine("<soapenv:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:urn=""urn:targhecheck"">")
            Messaggio.AppendLine("<soapenv:Header>")
            Messaggio.AppendLine(Me.SoapHeader)
            Messaggio.AppendLine("</soapenv:Header>")
            Messaggio.AppendLine("<soapenv:Body>")
            Messaggio.AppendLine(Me.SoapBody)
            Messaggio.AppendLine("</soapenv:Body>")
            Messaggio.AppendLine("</soapenv:Envelope>")

            Try
                StreamInvio = New StreamWriter(HTTPReq.GetRequestStream(), Encoding.UTF8)
                StreamInvio.Write(Messaggio.ToString)
            Catch ex As Exception
            Finally
                StreamInvio.Close()
                StreamInvio = Nothing
            End Try

        End Sub


        Public Sub Dispose() Implements System.IDisposable.Dispose

            HTTPReq = Nothing
            HTTPRes = Nothing
        End Sub


        Public Function GetResponseXML() As XmlDocument

            Dim RispostaXML As New XmlDocument()

            Try
                HTTPRes = HTTPReq.GetResponse()
                RispostaXML.Load(HTTPRes.GetResponseStream())
                'GetResponse = objXML.DocumentElement.FirstChild.InnerXml.ToString
            Catch e As WebException
                'HTTPRes = e.Response
                'objXML.Load(HTTPRes.GetResponseStream())
                'GetResponse = objXML.OuterXml.ToString
            End Try

            Return RispostaXML

        End Function
        Public Function GetResponseString() As String
            Return GetResponseXML().DocumentElement.FirstChild.InnerXml.ToString
        End Function
    End Class
End Namespace