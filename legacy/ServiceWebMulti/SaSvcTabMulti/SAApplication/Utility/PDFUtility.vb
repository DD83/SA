Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports System.IO
Imports System.Collections.Specialized
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto

Namespace Utility



    Public Class PdfUtility

        Sub New(ByVal idCommittente As Integer)
            Dim _Committente As New Oggetti.Committente
            _Committente.ID = idCommittente
            Controller.CommittenteController.SetChiavi(_Committente)

            Dim rCartaIntestata As Risorsa = RisorsaController.GetOggetto(_Committente.ID, _
                                                                         _Committente.LogoCartaIntestata.Chiave2, _
                                                                         _Committente.LogoCartaIntestata.Chiave3, _
                                                                         _Committente.LogoCartaIntestata.Chiave4)

            Dim rLogoCertificazione As Risorsa = RisorsaController.GetOggetto(_Committente.ID, _
                                                                         _Committente.LogoCertificazione.Chiave2, _
                                                                         _Committente.LogoCertificazione.Chiave3, _
                                                                         _Committente.LogoCertificazione.Chiave4)

            Dim rFirma As Risorsa = RisorsaController.GetOggetto(_Committente.ID, _
                                                                 _Committente.LogoFirma.Chiave2, _
                                                                 _Committente.LogoFirma.Chiave3, _
                                                                 _Committente.LogoFirma.Chiave4)

            If rCartaIntestata IsNot Nothing Then Me._LogoCartaIntestata = rCartaIntestata.ByteData
            If rFirma IsNot Nothing Then Me._LogoFirma = rFirma.ByteData
            If rLogoCertificazione IsNot Nothing Then Me._LogoCertificazione = rLogoCertificazione.ByteData

        End Sub

        Private _LogoCartaIntestata As Byte()
        Private _LogoCertificazione As Byte()
        Private _LogoFirma As Byte()
        Public ReadOnly Property LogoCartaIntestata() As Byte()
            Get
                Return _LogoCartaIntestata
            End Get
        End Property
        Public ReadOnly Property LogoCertificazione() As Byte()
            Get
                Return _LogoCertificazione
            End Get
        End Property
        Public ReadOnly Property LogoFirma() As Byte()
            Get
                Return _LogoFirma
            End Get
        End Property

        Public Shared Sub MergePdf(ByVal PathSorgenti As List(Of Byte()), ByVal PathDestinazione As String)

            Try
                Dim f As Integer = 0
                ' we create a reader for a certain document
                Dim reader As PdfReader = New PdfReader(PathSorgenti.Item(f))
                ' we retrieve the total number of pages
                Dim n As Integer = reader.NumberOfPages
                ' step 1: creation of a document-object
                Dim document As Document = New Document(reader.GetPageSizeWithRotation(1))
                'step 2: we create a writer that listens to the document
                Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(PathDestinazione, FileMode.Create))
                ' step 3: we open the document
                document.Open()
                Dim cb As PdfContentByte = writer.DirectContent
                Dim page As PdfImportedPage
                Dim rotation As Integer
                ' step 4: we add content
                While f < PathSorgenti.Count
                    Dim i As Integer = 0
                    While i < n
                        i = i + 1
                        document.SetPageSize(reader.GetPageSizeWithRotation(i))
                        document.NewPage()
                        page = writer.GetImportedPage(reader, i)
                        rotation = reader.GetPageRotation(i)
                        If rotation = 90 Or rotation = 270 Then
                            cb.AddTemplate(page, 0, -1.0F, 1.0F, 0, 0, reader.GetPageSizeWithRotation(i).Height)
                        Else
                            cb.AddTemplate(page, 1.0F, 0, 0, 1.0F, 0, 0)
                        End If
                    End While
                    f = f + 1
                    If f < PathSorgenti.Count Then
                        reader = New PdfReader(PathSorgenti(f))
                        ' we retrieve the total number of pages
                        n = reader.NumberOfPages
                    End If
                End While
                ' step 5: we close the document
                document.Close()
            Catch e As Exception
                Throw New Exception(e.Message)
            End Try


        End Sub
        Public Shared Function MergePdf(ByVal PathSorgenti As List(Of Byte())) As Byte()

            Dim MemStream As New MemoryStream
            Dim doc As New iTextSharp.text.Document
            Dim reader As iTextSharp.text.pdf.PdfReader
            Dim numberOfPages As Integer
            Dim currentPageNumber As Integer
            Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, MemStream)

            reader = New iTextSharp.text.pdf.PdfReader(PathSorgenti(0))
            Dim r As Rectangle = reader.GetPageSizeWithRotation(1)
            If r.Height > r.Width Then
                doc.SetPageSize(iTextSharp.text.PageSize.A4)
            Else
                doc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate)
            End If
            doc.Open()

            Dim cb As iTextSharp.text.pdf.PdfContentByte = writer.DirectContent
            Dim page As iTextSharp.text.pdf.PdfImportedPage = Nothing
            Dim rotation As Integer
            Dim Risultato As Byte() = Nothing

            Try
                For Each b() As Byte In PathSorgenti
                    b = FixPDFMergeErrorOFReportViewer2010(b)
                    reader = New iTextSharp.text.pdf.PdfReader(b)
                    numberOfPages = reader.NumberOfPages
                    currentPageNumber = 0

                    Do While (currentPageNumber < numberOfPages)
                        currentPageNumber += 1
                        r = reader.GetPageSizeWithRotation(currentPageNumber)
                        If r.Height > r.Width Then
                            doc.SetPageSize(iTextSharp.text.PageSize.A4)
                        Else
                            doc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate)
                        End If

                        doc.SetMargins(0, 0, 0, 0)
                        doc.NewPage()
                        page = writer.GetImportedPage(reader, currentPageNumber)
                        rotation = reader.GetPageRotation(currentPageNumber)
                        If (rotation = 90) Or (rotation = 270) Then
                            cb.AddTemplate(page, 0, -1.0F, 1.0F, 0, 0, reader.GetPageSizeWithRotation(currentPageNumber).Height)
                        Else
                            cb.AddTemplate(page, 1.0F, 0, 0, 1.0F, 0, 0)
                        End If


                    Loop
                Next
                doc.Close()


            Catch ex As Exception
                Throw ex
            Finally
                MemStream.Close()
            End Try

            Risultato = MemStream.ToArray

            Return Risultato

        End Function
        Public Shared Sub MergePdf(ByVal PathSorgenti As StringCollection, ByVal PathDestinazione As String)

            Try
                Dim f As Integer = 0
                ' we create a reader for a certain document
                Dim reader As PdfReader = New PdfReader(PathSorgenti.Item(f))
                ' we retrieve the total number of pages
                Dim n As Integer = reader.NumberOfPages
                ' step 1: creation of a document-object
                Dim document As Document = New Document(reader.GetPageSizeWithRotation(1))
                ' step 2: we create a writer that listens to the document
                Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(PathDestinazione, FileMode.Create))
                ' step 3: we open the document

                document.Open()
                Dim cb As PdfContentByte = writer.DirectContent
                Dim page As PdfImportedPage
                Dim rotation As Integer
                ' step 4: we add content
                While f < PathSorgenti.Count
                    Dim i As Integer = 0
                    While i < n
                        i = i + 1
                        document.SetPageSize(reader.GetPageSizeWithRotation(i))
                        document.NewPage()
                        page = writer.GetImportedPage(reader, i)
                        rotation = reader.GetPageRotation(i)
                        If rotation = 90 Or rotation = 270 Then
                            cb.AddTemplate(page, 0, -1.0F, 1.0F, 0, 0, reader.GetPageSizeWithRotation(i).Height)
                        Else
                            cb.AddTemplate(page, 1.0F, 0, 0, 1.0F, 0, 0)
                        End If
                    End While
                    f = f + 1
                    If f < PathSorgenti.Count Then
                        reader = New PdfReader(PathSorgenti(f))
                        ' we retrieve the total number of pages
                        n = reader.NumberOfPages
                    End If
                End While
                ' step 5: we close the document
                document.Close()
            Catch e As Exception
                Throw New Exception(e.Message)
            End Try


        End Sub
    


        Public Shared Function GetCaratterePdf(ByVal Tipo As TipoCaratterePdf) As iTextSharp.text.Font
            Return GetCaratterePdf(Tipo, 10, StileCaratterePdf.Normale, Drawing.Color.Black)
        End Function
        Public Shared Function GetCaratterePdf(ByVal Tipo As TipoCaratterePdf, ByVal Grandezza As Integer) As iTextSharp.text.Font
            Return GetCaratterePdf(Tipo, Grandezza, StileCaratterePdf.Normale, Drawing.Color.Black)
        End Function
        Public Shared Function GetCaratterePdf(ByVal Tipo As TipoCaratterePdf, ByVal Stile As StileCaratterePdf) As iTextSharp.text.Font
            Return GetCaratterePdf(Tipo, 10, Stile, Drawing.Color.Black)
        End Function
        Public Shared Function GetCaratterePdf(ByVal Tipo As TipoCaratterePdf, ByVal Stile As StileCaratterePdf, ByVal Colore As Drawing.Color) As iTextSharp.text.Font
            Return GetCaratterePdf(Tipo, 10, Stile, Colore)
        End Function
        Public Shared Function GetCaratterePdf(ByVal Tipo As TipoCaratterePdf, ByVal Grandezza As Integer, ByVal Stile As StileCaratterePdf) As iTextSharp.text.Font
            Return GetCaratterePdf(Tipo, Grandezza, Stile, Drawing.Color.Black)
        End Function
        Public Shared Function GetCaratterePdf(ByVal Tipo As TipoCaratterePdf, ByVal Grandezza As Integer, ByVal Stile As StileCaratterePdf, ByVal Colore As Drawing.Color) As iTextSharp.text.Font

            Dim f As iTextSharp.text.Font = Nothing
            Dim c As New iTextSharp.text.BaseColor(Colore.ToArgb)
            Dim CarattereBase As BaseFont

            Select Case Tipo
                Case TipoCaratterePdf.Elvetica
                    f = FontFactory.GetFont(FontFactory.HELVETICA, Grandezza, Stile, c)
                Case PdfUtility.TipoCaratterePdf.Courier
                    f = FontFactory.GetFont(FontFactory.COURIER, Grandezza, Stile, c)
                Case TipoCaratterePdf.Times
                    f = FontFactory.GetFont(FontFactory.TIMES, Grandezza, Stile, c)
                Case TipoCaratterePdf.VerdanaWindows
                    CarattereBase = BaseFont.CreateFont(Environment.GetEnvironmentVariable("windir") & "\\fonts\\verdana.ttf", BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)
                    f = New iTextSharp.text.Font(CarattereBase, Grandezza, Stile, c)
                Case TipoCaratterePdf.CourierWindows
                    CarattereBase = BaseFont.CreateFont(Environment.GetEnvironmentVariable("windir") & "\\fonts\\cour.ttf", BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)
                    f = New iTextSharp.text.Font(CarattereBase, Grandezza, Stile, c)
                Case Else

            End Select

            Return f
        End Function


        Public Shared Function GetIndirizzoCityPost(ByVal Titolo As String, _
                                                ByVal Nominativo As String, _
                                                ByVal IndirizzoRecapito As String, _
                                                ByVal CapRecapito As String, _
                                                ByVal ComuneRecapito As String, _
                                                ByVal ProvinciaRecapito As String) As Paragraph

            Dim CarattereNormale As iTextSharp.text.Font = GetCaratterePdf(TipoCaratterePdf.Courier)
            Dim CarattereGrassetto As iTextSharp.text.Font = GetCaratterePdf(TipoCaratterePdf.Courier, StileCaratterePdf.Grassetto)
            Dim p As iTextSharp.text.Paragraph
            Dim Spaziatura As String = Space(45)
            p = New Paragraph(12, "", CarattereNormale)
            'Destinatario
            p.SpacingBefore = 130
            p.Add(Spaziatura & Titolo & Environment.NewLine)
            p.Add(Spaziatura & Nominativo & Environment.NewLine)
            p.Add(Spaziatura & IndirizzoRecapito & Environment.NewLine)
            p.Add(Spaziatura & CapRecapito & " " & ComuneRecapito.ToUpper & " (" & ProvinciaRecapito.ToUpper & ")" & Environment.NewLine)
            p.SpacingAfter = 70

            Return p
        End Function

        Public Shared Function GetDatiProtocollazioneCityPost(ByVal DataDocumento As DateTime, _
                                                  ByVal Protocollo As String, _
                                                  ByVal Committente As String, _
                                                  ByVal LocalitàCommittente As String) As Paragraph

            Dim Carattere8 As Font = GetCaratterePdf(TipoCaratterePdf.Courier, 8)
            Dim p As iTextSharp.text.Paragraph

            ''Protocollo
            p = New Paragraph(8, "", Carattere8)
            p.Add(LocalitàCommittente & ", " & FormatDateTime(DataDocumento, DateFormat.ShortDate) & Environment.NewLine)
            p.Add("Prot. " & Protocollo & Environment.NewLine)
            p.Add("Committente: " & Committente)
            p.SpacingAfter = 20


            Return p
        End Function

        Public Function GetTestataCityPost() As Paragraph

            Dim CarattereNormale As Font = GetCaratterePdf(TipoCaratterePdf.Courier)
            Dim p As iTextSharp.text.Paragraph
            p = New Paragraph(12, "", CarattereNormale)
            'p.Alignment = Element.ALIGN_CENTER
            p.Add(Environment.NewLine)
            p.Add(Environment.NewLine)

            If LogoCartaIntestata IsNot Nothing Then
                Dim c As Chunk
                Dim logo As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(LogoCartaIntestata)
                logo.ScalePercent(27)
                c = New Chunk(logo, 0, -60)
                p.Add(c)
            End If

            Return p
        End Function
        Public Function GetFirmaCityPost() As Paragraph
            Dim CarattereNormale As iTextSharp.text.Font = GetCaratterePdf(TipoCaratterePdf.Courier)
            Dim p As New Paragraph(12, "", CarattereNormale)

            If LogoFirma IsNot Nothing Then
                Dim c As Chunk
                Dim firma As iTextSharp.text.Image = Image.GetInstance(LogoFirma)
                firma.ScalePercent(50)
                c = New Chunk(firma, 250, -20)
                'p.Add(Space(40))
                p.Add(c)
            End If

            Return p
        End Function
        Public Function GetCertificatoISOCityPost() As Image
            Dim img As Image = Nothing
            If LogoCertificazione IsNot Nothing Then
                img = Image.GetInstance(LogoCertificazione)
                img.ScalePercent(60)
                img.SetAbsolutePosition(50, 30)
            End If

            Return img
        End Function

        Public Shared Function ContaPaginePdf(ByVal b As Byte()) As Integer
            Try
                Dim reader As PdfReader = New PdfReader(b)
                Return reader.NumberOfPages
            Catch ex As Exception
                Return -1
            End Try
        End Function
        Public Shared Function ContaPaginePdf(ByVal sPathFile As String) As Integer
            Try
                Dim reader As PdfReader = New PdfReader(sPathFile)
                Return reader.NumberOfPages
            Catch ex As Exception
                Return -1
            End Try
        End Function


        Public Enum TipoCaratterePdf
            Courier = 1
            Times = 2
            VerdanaWindows = 3
            Elvetica = 4
            CourierWindows = 5
        End Enum

        Public Enum StileCaratterePdf
            Normale = 0
            Grassetto = 1
            Italico = 2
            GrassettoItalico = 3
        End Enum

        
        Public Shared Function GetAnteprima(ByVal ByteOriginali As Byte(), ByVal Formato As Pdf2ImageFormat, ByVal Dimensioni As Drawing.Size?, ByVal Frame As Integer?) As Byte()
            Dim NomePdfTemp As String = Path.GetTempFileName()
            Dim immagine As Drawing.Bitmap = Nothing
            Dim p2i As Utility.Pdf2ImageConverter
            Dim ByteRisultato As Byte() = Nothing
            Dim FrameDaMostrare As Integer = 1
            If Frame.HasValue Then FrameDaMostrare = Frame.Value
            Try
                File.WriteAllBytes(NomePdfTemp, ByteOriginali)
                p2i = New Utility.Pdf2ImageConverter(NomePdfTemp)
                immagine = p2i.GetImage(FrameDaMostrare, 150, Formato)

                Dim FormatoUscita As Drawing.Imaging.ImageFormat
                Using ms As New MemoryStream
                    Select Case Formato
                        Case Pdf2ImageFormat.BMP_24BITCOLOR, Pdf2ImageFormat.BMP_8BIT_COLOR
                            FormatoUscita = Drawing.Imaging.ImageFormat.Bmp
                        Case Pdf2ImageFormat.JPG, Pdf2ImageFormat.PNG, Pdf2ImageFormat.PNG_GRAYSCALE
                            FormatoUscita = Drawing.Imaging.ImageFormat.Png
                        Case Else
                            FormatoUscita = Drawing.Imaging.ImageFormat.Tiff
                    End Select

                    If Dimensioni.HasValue Then immagine = Immagini.RidimensionaImmagine(immagine, Dimensioni, True)

                    immagine.Save(ms, FormatoUscita)
                    ByteRisultato = ms.ToArray
                End Using
            Catch ex As Exception
                Throw ex
            Finally
                p2i = Nothing
                File.Delete(NomePdfTemp)
                immagine.Dispose()
            End Try

            Return ByteRisultato

        End Function



        Public Shared Function FixPDFMergeErrorOFReportViewer2010(ByVal bytPDF As Byte()) As Byte()
            If bytPDF IsNot Nothing Then
                For i As Long = 0 To bytPDF.Length - 1
                    If bytPDF(i) = Convert.ToByte("s"c) AndAlso _
                        bytPDF(i + 1) = Convert.ToByte("t"c) AndAlso _
                        bytPDF(i + 2) = Convert.ToByte("r"c) AndAlso _
                        bytPDF(i + 3) = Convert.ToByte("e"c) AndAlso _
                        bytPDF(i + 4) = Convert.ToByte("a"c) AndAlso _
                        bytPDF(i + 5) = Convert.ToByte("m"c) Then

                        If bytPDF(i + 6) = 32 Then
                            For j As Long = i + 6 To i + 1 Step -1
                                bytPDF(j) = bytPDF(j - 1)
                            Next
                            bytPDF(i) = 32

                        End If
                    End If
                Next
            End If
            Return bytPDF
        End Function


    End Class

End Namespace
