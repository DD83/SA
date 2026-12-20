Imports System.Web
Imports System.Web.Services

Imports System
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports System.IO
Imports SAApplication

Public Class PreviewCartaIntestata
    Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        Dim IdCommittente As Integer
        If Not IsNothing(context.Request("Id")) Then IdCommittente = CInt(context.Request("Id"))
        If IdCommittente = -1 Then Exit Sub
        Dim pdfu As New Utility.PdfUtility(context.Request("Id"))
        Dim DocumentoTotalePDF As Document = New Document(PageSize.A4, 45, 55, 10, 50)
        Dim ms As New MemoryStream
        PdfWriter.GetInstance(DocumentoTotalePDF, ms)
        DocumentoTotalePDF.Open()
        Dim p As Paragraph
        'Testata
        DocumentoTotalePDF.Add(pdfu.GetTestataCityPost)
        'Titolo
        p = New Paragraph(12, "", Utility.PdfUtility.GetCaratterePdf(Utility.PdfUtility.TipoCaratterePdf.Courier, 10))
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add("Oggetto di prova" & vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        'Testo
        p.Alignment = Element.ALIGN_JUSTIFIED
        p.Add("Lorem ipsum dolor sit amet, consectetur adipisicing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        p.Add("Lorem ipsum dolor sit amet, consectetur adipisicing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.")
        p.Add(vbCrLf & " ")
        p.Add(vbCrLf & " ")
        DocumentoTotalePDF.Add(p)
        'Firma
        DocumentoTotalePDF.Add(pdfu.GetFirmaCityPost)
        'Certificato
        Dim img As Image = pdfu.GetCertificatoISOCityPost
        If Not IsNothing(img) Then
            DocumentoTotalePDF.Add(img)
        End If
        DocumentoTotalePDF.Close()

        ms.Close()
        context.Response.ClearContent()
        context.Response.ClearHeaders()
        context.Response.ContentType = "application/pdf"
        context.Response.BinaryWrite(ms.ToArray)
        context.Response.Flush()

        'File.Delete(NomeFile)

    End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class