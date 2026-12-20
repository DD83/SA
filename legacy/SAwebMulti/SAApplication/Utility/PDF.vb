Imports SubSystems.HP
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Collections.Specialized
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Configuration

Namespace Utility

    Public Class PDF
        Const Key As String = "***RIMOSSO***"

        Public Shared Function HtmlToPdf(ByVal Corpo As String) As Byte()
            Return HtmlToPdf(Nothing, Corpo)
        End Function
        Public Shared Function HtmlToPdf(ByVal Intestazione As String, ByVal Corpo As String) As Byte()
            Return HtmlToPdf(Intestazione, Corpo, Nothing)
        End Function

        Public Shared Function HtmlToPdf(ByVal Intestazione As String, ByVal Corpo As String, ByVal PièDiPagina As String) As Byte()

            Dim hpn As Hpn = New Hpn
            Hpn.HpsSetLicenseKey(Key)
            hpn.InWebServer = True
            hpn.Title = ""
            hpn.Author = "Greta"
            hpn.CreDate = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            hpn.HpsSetPageMargin2(760, 760, 760, 760, 360, 360)

            If Not String.IsNullOrEmpty(Intestazione) Then hpn.HpsSetHdrFtrText(Hpn.HF_HDR, Hpn.HFTYPE_HTML, Intestazione)
            If Not String.IsNullOrEmpty(PièDiPagina) Then hpn.HpsSetHdrFtrText(Hpn.HF_FTR, Hpn.HFTYPE_HTML, PièDiPagina)

            Dim PdfString As String = hpn.HpsConvertBuffer(Corpo)
            PdfString = PdfString.Replace("/Creator(Sub Systems, Inc.)", "/Creator(Greta)")

            Dim b() As Byte = Nothing

            Try
                b = hpn.HpsStrToBytes(PdfString)
            Catch
            End Try


            Return b

        End Function

    End Class

    Public Class Pdf2ImageConverter


        ' Fields
        Private argPtrsHandle As GCHandle
        Private argStrHandles As GCHandle()
        Private gsInstancePtr As IntPtr
        Private inputPath As String
        Private pages As OrderedDictionary
        Private pdfText As String


        ' Methods
        Public Sub New(ByVal inputPath As String)
            Me.inputPath = ""
            Me.pdfText = ""
            Me.inputPath = inputPath
            Me.pages = New OrderedDictionary
            Dim num As Integer = ((DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).Year * &H3E8) + DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).DayOfYear)

        End Sub
        Private Function CallAPI(ByVal args As String()) As Integer
            Dim num As Integer
            Me.argStrHandles = New GCHandle(args.Length - 1) {}
            Dim ptrArray As IntPtr() = New IntPtr(args.Length - 1) {}
            Dim i As Integer
            For i = 0 To args.Length - 1
                Me.argStrHandles(i) = GCHandle.Alloc(Pdf2ImageConverter.StringToAnsi(args(i)), GCHandleType.Pinned)
                ptrArray(i) = Me.argStrHandles(i).AddrOfPinnedObject
            Next i
            Me.argPtrsHandle = GCHandle.Alloc(ptrArray, GCHandleType.Pinned)
            Try
                Pdf2ImageConverter.CreateAPIInstance(Me.gsInstancePtr, IntPtr.Zero)
                num = Pdf2ImageConverter.InitAPI(Me.gsInstancePtr, args.Length, Me.argPtrsHandle.AddrOfPinnedObject)
            Catch exception As Exception
                Throw New Exception("Failed to load/run Ghostscript - make sure it's installed and gsdll32.dll is copied in windows/system32 folder.", exception.InnerException)
            Finally
                Me.Cleanup(Me.argStrHandles, Me.argPtrsHandle, Me.gsInstancePtr)
            End Try
            Return num

        End Function
        Private Sub Cleanup(ByVal argStrHandles As GCHandle(), ByVal argPtrsHandle As GCHandle, ByVal gsInstancePtr As IntPtr)
            Try
                Dim i As Integer
                For i = 0 To argStrHandles.Length - 1
                    argStrHandles(i).Free()
                Next i
                argPtrsHandle.Free()
                Pdf2ImageConverter.ExitAPI(gsInstancePtr)
                Pdf2ImageConverter.DeleteAPIInstance(gsInstancePtr)
            Catch
            End Try

        End Sub
        <DllImport("gsdll32.dll", EntryPoint:="gsapi_new_instance")>
        Private Shared Function CreateAPIInstance(<Out()> ByRef pinstance As IntPtr, ByVal caller_handle As IntPtr) As Integer
        End Function
        <DllImport("gsdll32.dll", EntryPoint:="gsapi_delete_instance")>
        Private Shared Sub DeleteAPIInstance(ByVal instance As IntPtr)
        End Sub
        <DllImport("gsdll32.dll", EntryPoint:="gsapi_exit")>
        Private Shared Function ExitAPI(ByVal instance As IntPtr) As Integer
        End Function
        Private Function GetArgs(ByVal inputPath As String, ByVal outputPath As String, ByVal firstPage As Integer, ByVal lastPage As Integer, ByVal xRes As Integer, ByVal yRes As Integer, ByVal format As String, ByVal sl As SafeLevel) As String()
            Select Case sl
                Case SafeLevel.COMPLETE_FEATURES
                    Return New String() {"-q", "-dQUIET", "-dPARANOIDSAFER", "-dBATCH", "-dNOPAUSE", "-dNOPROMPT", "-dMaxBitmap=500000000", String.Format("-dFirstPage={0}", firstPage), String.Format("-dLastPage={0}", lastPage), "-dAlignToPixels=0", "-dGridFitTT=0", ("-sDEVICE=" & format), "-dUseCIEColor", "-dUseCropBox", "-dTextAlphaBits=4", "-dGraphicsAlphaBits=4", String.Format("-r{0}x{1}", xRes, yRes), String.Format("-sOutputFile={0}", outputPath), inputPath}
                Case SafeLevel.IGNORE_CIE
                    Return New String() {"-q", "-dQUIET", "-dPARANOIDSAFER", "-dBATCH", "-dNOPAUSE", "-dNOPROMPT", "-dMaxBitmap=500000000", String.Format("-dFirstPage={0}", firstPage), String.Format("-dLastPage={0}", lastPage), "-dAlignToPixels=0", "-dGridFitTT=0", ("-sDEVICE=" & format), "-dUseCropBox", "-dTextAlphaBits=4", "-dGraphicsAlphaBits=4", String.Format("-r{0}x{1}", xRes, yRes), String.Format("-sOutputFile={0}", outputPath), inputPath}
                Case SafeLevel.IGNORE_CIE_AND_CROPBOX
                    Return New String() {"-q", "-dQUIET", "-dPARANOIDSAFER", "-dBATCH", "-dNOPAUSE", "-dNOPROMPT", "-dMaxBitmap=500000000", String.Format("-dFirstPage={0}", firstPage), String.Format("-dLastPage={0}", lastPage), "-dAlignToPixels=0", "-dGridFitTT=0", ("-sDEVICE=" & format), "-dTextAlphaBits=4", "-dGraphicsAlphaBits=4", String.Format("-r{0}x{1}", xRes, yRes), String.Format("-sOutputFile={0}", outputPath), inputPath}
            End Select
            Return Nothing

        End Function
        Public Function GetImage(ByVal page As Integer, ByVal resolution As Integer, ByVal format As Pdf2ImageFormat) As Bitmap
            Dim bitmap2 As Bitmap
            Dim outputPath As String = ""
            Try
                outputPath = Path.GetTempFileName
                Me.GetImage(outputPath, page, page, resolution, format)
                Dim stream As New FileStream(outputPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Dim bitmap As New Bitmap(stream)
                stream.Close()
                bitmap2 = bitmap
            Catch exception As Exception
                Throw New Exception(String.Concat(New String() {"GetImage problem (input file=", Me.inputPath, ", temp file=", outputPath, "): ", exception.ToString}), exception.InnerException)
            Finally
                File.Delete(outputPath)
            End Try
            Return bitmap2


        End Function
        Public Function GetImage(ByVal page As Integer, ByVal resolution As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Pdf2ImageFormat) As Bitmap
            Dim bitmap3 As Bitmap
            Dim outputPath As String = ""
            Try
                outputPath = Path.GetTempFileName
                Me.GetImage(outputPath, page, page, resolution, format)
                Dim stream As New FileStream(outputPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Dim image As New Bitmap(stream)
                stream.Close()

                Dim bitmap2 As New Bitmap(width, height)
                Dim graphics As Graphics = Graphics.FromImage(bitmap2)
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
                graphics.SmoothingMode = SmoothingMode.AntiAlias
                graphics.DrawImage(image, 0, 0, width, height)
                image.Dispose()
                graphics.Dispose()
                bitmap3 = bitmap2
            Catch exception As Exception
                Throw New Exception(String.Concat(New String() {"GetImage problem (input file=", Me.inputPath, ", temp file=", outputPath, "): ", exception.ToString}), exception.InnerException)
            Finally
                File.Delete(outputPath)
            End Try
            Return bitmap3

        End Function
        Public Sub GetImage(ByVal outputPath As String, ByVal firstPage As Integer, ByVal lastPage As Integer, ByVal resolution As Integer, ByVal format As Pdf2ImageFormat)
            Dim num2 As Integer
            Dim str As String = "jpeg"
            Select Case format
                Case Pdf2ImageFormat.PNG
                    str = "png16m"
                Case Pdf2ImageFormat.PNG_GRAYSCALE
                    str = "pnggray"
                Case Pdf2ImageFormat.JPG
                    str = "jpeg"
                Case Pdf2ImageFormat.TIFF_GRAYSCALE
                    str = "tiffgray"
                Case Pdf2ImageFormat.TIFF_12BIT_COLOR
                    str = "tiff12nc"
                Case Pdf2ImageFormat.TIFF_24BIT_COLOR
                    str = "tiff24nc"
                Case Pdf2ImageFormat.TIFF_G3_FAX_WOUT_EOLS
                    str = "tiffcrle"
                Case Pdf2ImageFormat.BMP_8BIT_COLOR
                    str = "bmp256"
                Case Pdf2ImageFormat.BMP_24BITCOLOR
                    str = "bmp16m"
                Case Pdf2ImageFormat.TIFF_G3_FAX_WITH_EOLS
                    str = "tiffg3"
                Case Pdf2ImageFormat.TIFF_G3_2D
                    str = "tiffg32d"
                Case Pdf2ImageFormat.TIFF_G4
                    str = "tiffg4"
                Case Pdf2ImageFormat.TIFF_LZW
                    str = "tifflzw"
                Case Pdf2ImageFormat.TIFF_PACKBITS
                    str = "tiffpack"
                Case Else
                    Throw New Exception("GetImage problem: image format argument not recognized or supported.")
            End Select
            Dim num As Integer = &H3E8
            Try
                num2 = Me.CallAPI(Me.GetArgs(Me.inputPath, outputPath, firstPage, lastPage, resolution, resolution, str, SafeLevel.COMPLETE_FEATURES))
                If (num2 <= -100) Then
                    num2 = Me.CallAPI(Me.GetArgs(Me.inputPath, outputPath, firstPage, lastPage, resolution, resolution, str, SafeLevel.IGNORE_CIE))
                    If (num2 <= -100) Then
                        num2 = Me.CallAPI(Me.GetArgs(Me.inputPath, outputPath, firstPage, lastPage, resolution, resolution, str, SafeLevel.IGNORE_CIE_AND_CROPBOX))
                    End If
                End If
            Catch exception As Exception
                Throw New Exception(("GetImage problem (STAGE=" & num.ToString & "): " & exception.ToString), exception.InnerException)
            End Try
            If (num2 <= -100) Then
                Throw New Exception(String.Concat(New String() {"Ghostscript fatal error processing file """, Me.inputPath, """: code=", num2.ToString, ", output file=""", outputPath, """"}))
            End If

        End Sub
        Public Function GetPageCount() As Integer
            Me.readPdfContent()
            Return Me.pages.Count
        End Function
        Public Sub GetPageSize(ByVal page As Integer, <Out()> ByRef width As Integer, <Out()> ByRef height As Integer)
            width = height = 0
            Me.readPdfContent()
            If ((Me.pages.Count >= page) AndAlso (page > 0)) Then
                Dim numArray As Integer() = DirectCast(Me.pages.Item((page - 1)), Integer())
                Dim startIndex As Integer = numArray(0)
                Dim index As Integer = numArray(1)
                Dim num3 As Integer = index
                index = Me.pdfText.IndexOf("/CropBox", startIndex)
                If (index < 0) Then
                    index = Me.pdfText.IndexOf("/MediaBox", startIndex)
                    If (index > 0) Then
                        index = (index + 9)
                    End If
                Else
                    index = (index + 8)
                End If
                If (index < 0) Then
                    index = Me.pdfText.IndexOf("/Width ", startIndex)
                    If (index > 0) Then
                        width = Me.readNextNumberFromString(Me.pdfText, (index + 6))
                    End If
                    index = Me.pdfText.IndexOf("/Height ", startIndex)
                    If (index > 0) Then
                        height = Me.readNextNumberFromString(Me.pdfText, (index + 7))
                        Return
                    End If
                End If
                If (index > 0) Then
                    Dim num4 As Integer
                    If Not Me.pdfText.Substring(index, 10).TrimStart(New Char(0 - 1) {}).StartsWith("[") Then
                        num4 = Me.pdfText.IndexOf(" R", index)
                        If (num4 > index) Then
                            index = Me.pdfText.IndexOf((Me.pdfText.Substring(index, (num4 - index)).Trim & " obj"))
                        End If
                    End If
                    index = Me.pdfText.IndexOf("[", index)
                    num4 = Me.pdfText.IndexOf("]", index)
                    If (num4 > index) Then
                        Dim strArray As String() = Me.pdfText.Substring((index + 1), ((num4 - index) - 1)).Trim.Replace(ChrW(13), "").Replace(ChrW(10), "").Split(New Char() {" "c})
                        width = (Me.toInt(strArray(2)) - Me.toInt(strArray(0)))
                        height = (Me.toInt(strArray(3)) - Me.toInt(strArray(1)))
                        Dim str3 As String = Me.pdfText.Substring(startIndex, (num3 - startIndex))
                        index = str3.IndexOf("Rotate")
                        If (index >= 0) Then
                            Dim length As Integer = 10
                            If (((index + 7) + length) > str3.Length) Then
                                length = ((str3.Length - index) - 7)
                            End If
                            If (str3.Substring((index + 7), length).TrimStart(New Char(0 - 1) {}).Chars(0) <> "0"c) Then
                                Dim num6 As Integer = height
                                height = width
                                width = num6
                            End If
                        End If
                    End If
                Else
                    Me.GetPageSize((page - 1), width, height)
                End If
            End If

        End Sub
        <DllImport("gsdll32.dll", EntryPoint:="gsapi_init_with_args")> _
        Private Shared Function InitAPI(ByVal instance As IntPtr, ByVal argc As Integer, ByVal argv As IntPtr) As Integer
        End Function
        Private Function readNextNumberFromString(ByVal s As String, ByVal pos As Integer) As Integer
            Dim num2 As Integer
            Dim builder As New StringBuilder
            Dim str As String = s.Substring(pos, 20).Trim
            Dim i As Integer
            For i = 0 To str.Length - 1
                If ((str.Chars(i) < "0"c) OrElse (str.Chars(i) > "9"c)) Then
                    Exit For
                End If
                builder.Append(str.Chars(i))
            Next i
            If Integer.TryParse(builder.ToString, num2) Then
                Return num2
            End If
            Return 0

        End Function
        Private Sub readPdfContent()
            If (Me.pdfText = "") Then
                Dim stream As New FileStream(Me.inputPath, FileMode.Open, FileAccess.Read)
                Dim reader As New StreamReader(stream)
                Me.pdfText = reader.ReadToEnd
                reader.Close()
                stream.Close()
                Dim regex As New Regex("/Type\s*/Page[^s]")
                Dim matchs As MatchCollection = regex.Matches(Me.pdfText)
                If (matchs.Count = 0) Then
                    matchs = New Regex("/Image").Matches(Me.pdfText)
                End If
                Dim i As Integer
                For i = 0 To matchs.Count - 1
                    Dim index As Integer = matchs.Item(i).Index
                    Dim startIndex As Integer = Me.pdfText.LastIndexOf(" obj", index)
                    If (startIndex >= 0) Then
                        startIndex = Me.pdfText.LastIndexOfAny(New Char() {ChrW(13), ChrW(10)}, startIndex)
                        Dim num4 As Integer = Me.pdfText.IndexOf(" "c, (startIndex + 1))
                        If (num4 >= 0) Then
                            Dim key As Integer = Integer.Parse(Me.pdfText.Substring((startIndex + 1), ((num4 - startIndex) - 1)).Trim)
                            If Not Me.pages.Contains(key) Then
                                Me.pages.Add(key, New Integer() {startIndex, index})
                            End If
                        End If
                    End If
                Next i
            End If

        End Sub
        Private Shared Function StringToAnsi(ByVal original As String) As Byte()
            'Dim buffer As Byte() = New Byte((original.Length + 1) - 1) {}
            'Dim i As Integer

            'For i = 0 To original.Length - 1
            '    buffer(i) = CByte(original.Chars(i))
            'Next i
            'buffer(original.Length) = 0
            'Return buffer
            Return System.Text.ASCIIEncoding.ASCII.GetBytes(original)

            'Dim strBytes = New Byte(original.Length) {}
            'For i As Integer = 0 To original.Length - 1
            '    strBytes(i) = CByte(original(i))
            'Next
            'strBytes(original.Length) = 0
            'Return strBytes

        End Function
        Private Function toInt(ByVal s As String) As Integer
            Dim length As Integer = s.LastIndexOf(".")
            If (length >= 0) Then
                Return Convert.ToInt32(s.Substring(0, length))
            End If
            Return Convert.ToInt32(s)

        End Function



    End Class

    Public Enum Pdf2ImageFormat
        BMP_24BITCOLOR = &H29
        BMP_8BIT_COLOR = 40
        JPG = 10
        PNG = 20
        PNG_GRAYSCALE = &H15
        TIFF_12BIT_COLOR = &H1F
        TIFF_24BIT_COLOR = &H20
        TIFF_G3_2D = &H37
        TIFF_G3_FAX_WITH_EOLS = &H36
        TIFF_G3_FAX_WOUT_EOLS = &H21
        TIFF_G4 = &H38
        TIFF_GRAYSCALE = 30
        TIFF_LZW = &H39
        TIFF_PACKBITS = &H3A
    End Enum

    Friend Enum SafeLevel
        COMPLETE_FEATURES = 0
        IGNORE_CIE = 1
        IGNORE_CIE_AND_CROPBOX = 2
    End Enum


End Namespace
