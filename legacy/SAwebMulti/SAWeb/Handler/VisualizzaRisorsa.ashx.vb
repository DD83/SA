Imports System.Web
Imports System.Web.Services
Imports SAApplication
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports System.Drawing
Imports System.IO

Public Class VisualizzaRisorsa
    Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        Dim VisualizzaCome As Risorsa.Visualizzazione = Risorsa.Visualizzazione.Originale
        Dim IdRisorsaImmagine As Integer? = Nothing
        'Dim Versione As Integer = 0
        Dim MaxLarghezza As Integer? = Nothing
        Dim MaxAltezza As Integer? = Nothing
        Dim Frame As Integer = 0
        'Dim AnteprimaDisponibile As Boolean = False
        Dim r As Risorsa = Nothing

        If Not String.IsNullOrEmpty(context.Request("L")) Then MaxLarghezza = Int32.Parse(context.Request("L"))
        If Not String.IsNullOrEmpty(context.Request("A")) Then MaxAltezza = Int32.Parse(context.Request("A"))
        If Not String.IsNullOrEmpty(context.Request("IdRisorsa")) Then IdRisorsaImmagine = CInt(Crypt.DecryptQueryString(context.Request("IdRisorsa")))
        If Not String.IsNullOrEmpty(context.Request("Frame")) Then Frame = Integer.Parse(context.Request("Frame"))
        If Not String.IsNullOrEmpty(context.Request("Vis")) Then VisualizzaCome = CType(Int32.Parse(context.Request("Vis")), Risorsa.Visualizzazione)

        If IdRisorsaImmagine.HasValue Then r = RisorsaController.GetOggetto(IdRisorsaImmagine)

        If r Is Nothing Then
            'Throw New Exception("Errore")
            Exit Sub
        End If



        Select Case VisualizzaCome
            Case Risorsa.Visualizzazione.Originale
                context.Response.ContentType = r.ContentType

                If r.RisorsaGrafica Then

                    'Nel caso di risorsa grafica, la renderizzo così come'è a video
                    'Ci pensa l'explorer a ridimensionare...
                    If MaxAltezza.HasValue AndAlso MaxLarghezza.HasValue Then
                        Dim ImmagineDaMostrare As Drawing.Image = Immagini.RidimensionaImmagine(r.Immagine, MaxLarghezza, MaxAltezza)
                        r.ByteData = Immagini.ConverteImmagineInArrayDiByte(ImmagineDaMostrare)
                    End If

                    'context.Response.AddHeader("Content-disposition", "inline; filename=" & r.NomeFile)
                    'context.Response.OutputStream.Write(r.ByteData, 0, r.ByteData.Length)
                    context.Response.BinaryWrite(r.ByteData)
                Else
                    'Se non è un file grafico.
                    'Il default è la renderizzazione binaria con dowload
                    'Nel caso di PDF (ed eventuale altro da scrivere) 
                    'lo renderizzo senza download, ma ci deve essere un ocx lato explorer
                    context.Response.AddHeader("Content-Length", r.ByteData.Length.ToString)
                    Select Case r.Estensione
                        Case "pdf"
                            context.Response.Charset = System.Text.UTF8Encoding.UTF8.WebName
                            context.Response.ContentEncoding = System.Text.UTF8Encoding.UTF8
                            'context.Response.AddHeader("Content-Disposition", "attachment; filename=" & r.NomeFile)
                            'context.Response.AddHeader("Content-Disposition", "attachment; filename=" & r.NomeFile & ";")
                            context.Response.AddHeader("Content-Disposition", "inline; filename=" & r.NomeFile)
                            'context.Response.AddHeader("Content-Disposition", "inline; filename=" & r.NomeFile & ";")
                            'context.Response.AddHeader("Content-Disposition", "filename=" & r.NomeFile)
                            'context.Response.AddHeader("Content-Disposition", "filename=" & r.NomeFile & ";")

                            context.Response.ContentType = "application/pdf; name=" & r.NomeFile
                        Case Else
                            context.Response.AddHeader("Content-disposition", "attachment; filename=" & r.NomeFile)
                    End Select
                    context.Response.BinaryWrite(r.ByteData)
                    context.Response.Flush()

                    'My.Computer.FileSystem.WriteAllBytes("c:\temp\test.pdf", r.ByteData, False)    ''DEBUG
                End If

            Case Risorsa.Visualizzazione.Miniatura
                context.Response.ContentType = "image/JPEG"
                'Dim ByteDaMostrare() As Byte = r.ByteDataAnteprima
                If r.ByteDataAnteprima IsNot Nothing Then
                    context.Response.BinaryWrite(r.ByteDataAnteprima)
                    'context.Response.OutputStream.Write(ByteDaMostrare, 0, ByteDaMostrare.Length)
                End If

            Case Risorsa.Visualizzazione.Protocollo

                Select Case r.Estensione.ToLower

                    Case "tiff", "tif"
                        Dim Immagine As System.Drawing.Image = r.Immagine
                        Immagine.SelectActiveFrame(Imaging.FrameDimension.Page, Frame)
                        r.ByteData = Immagini.ConverteImmagineInArrayDiByte(Immagine, Imaging.ImageFormat.Tiff)
                        Dim ImmagineDaMostrare As Drawing.Image = Immagini.RidimensionaImmagine(r.Immagine, MaxLarghezza, MaxAltezza)
                        Dim ByteDaMostrare As Byte() = Immagini.ConverteImmagineInArrayDiByte(ImmagineDaMostrare)
                        context.Response.ContentType = r.ContentType
                        context.Response.OutputStream.Write(ByteDaMostrare, 0, ByteDaMostrare.Length)

                    Case "pdf"
                        'Dim p2i As Utility.Pdf2ImageConverter
                        'Dim NomeTemp As String = Path.GetTempFileName()
                        'Dim b As Bitmap
                        Dim s As New Size(MaxLarghezza, MaxAltezza)
                        Try
                            Dim ByteDaMostrare As Byte() = PdfUtility.GetAnteprima(r.ByteData, Pdf2ImageFormat.PNG, s, Frame + 1)
                            '    File.WriteAllBytes(NomeTemp, r.ByteData)
                            '    p2i = New Utility.Pdf2ImageConverter(NomeTemp)
                            '    b = p2i.GetImage(Frame + 1, 150, Pdf2ImageFormat.PNG)
                            '    b = Immagini.RidimensionaImmagine(b, MaxLarghezza, MaxAltezza)
                            '    Using ms As New MemoryStream
                            '        b.Save(ms, Imaging.ImageFormat.Png)
                            '        ByteDaMostrare = ms.ToArray
                            '    End Using

                            context.Response.ContentType = "image/png"
                            context.Response.OutputStream.Write(ByteDaMostrare, 0, ByteDaMostrare.Length)
                        Catch ex As Exception
                            'ByteDaMostrare = GetByteIcona(r.LinkIcona)
                        Finally
                            'p2i = Nothing
                            'File.Delete(NomeTemp)
                        End Try


                End Select

        End Select

        context.Response.End()

    End Sub
    'Private Function GetByteIcona(ByVal LinkIcona As String) As Byte()
    '    Dim ByteDaMostrare As Byte()
    '    LinkIcona = LinkIcona.TrimStart("~"c)
    '    LinkIcona = LinkIcona.TrimStart("/"c)
    '    Dim sPath As String = Path.Combine(Utility.Varie.GetPathFisicoApplicazione, LinkIcona)
    '    Dim i As Image = Image.FromFile(sPath)
    '    ByteDaMostrare = Immagini.ConverteImmagineInArrayDiByte(i)
    '    Return ByteDaMostrare
    'End Function
    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property
  
    

End Class

