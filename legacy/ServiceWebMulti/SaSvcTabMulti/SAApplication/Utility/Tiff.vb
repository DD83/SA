Imports Microsoft.VisualBasic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Collections.Generic
Imports System.IO

Namespace Utility

    Public Class Tiff

        Private Shared tifImageCodecInfo As System.Drawing.Imaging.ImageCodecInfo

        Private Shared tifEncoderParameterMultiFrame As EncoderParameter
        Private Shared tifEncoderParameterFrameDimensionPage As EncoderParameter
        Private Shared tifEncoderParameterFlush As EncoderParameter
        Private Shared tifEncoderParameterCompression As EncoderParameter
        Private Shared tifEncoderParameterLastFrame As EncoderParameter
        Private Shared tifEncoderParameter24BPP As EncoderParameter
        Private Shared tifEncoderParameter1BPP As EncoderParameter

        Private Shared tifEncoderParametersPage1 As EncoderParameters
        Private Shared tifEncoderParametersPageX As EncoderParameters
        Private Shared tifEncoderParametersPageLast As EncoderParameters

        Private Shared tifEncoderSaveFlag As System.Drawing.Imaging.Encoder
        Private Shared tifEncoderCompression As System.Drawing.Imaging.Encoder
        Private Shared tifEncoderColorDepth As System.Drawing.Imaging.Encoder

        Private Shared EncoderAssegnato As Boolean


        Public Sub New()
            AssegnaEncoder()
        End Sub

        Public Function RiSalva(ByVal img As Image) As MemoryStream

            Dim PagineTiffOriginali As List(Of Image) = getPagineTiff(img)
            Dim PagineTiffMod As New List(Of Image)

            For Each pagina As Image In PagineTiffOriginali
                Dim bitmapRgb As Bitmap = ConverteInRGB(pagina)
                'bitmapRgb.Save("c:\temp\Re\" & reader("IdRisorsaImmagine") & "_bitmapRgb.tiff")
                Dim bitmapMono As Bitmap = ConvertToBitonal(bitmapRgb)
                'bitmapMono.Save("c:\temp\Re\" & reader("IdRisorsaImmagine") & "_bitmapMono.tiff")
                PagineTiffMod.Add(bitmapMono)
            Next

            Return UnisciPagine(PagineTiffMod)

        End Function

        Public Function getPagineTiff(ByVal Sorgente As Image, ByVal NumeriDiPagina As Integer) As List(Of Image)
            Dim ListaNumeriDiPagina As New List(Of Integer)
            For i As Integer = 0 To NumeriDiPagina - 1
                ListaNumeriDiPagina.Add(i)
            Next

            Return getPagineTiff(Sorgente, ListaNumeriDiPagina)
        End Function
        Public Function getPagineTiff(ByVal Sorgente As Image, ByVal NumeriDiPagina As List(Of Integer)) As List(Of Image)
            Dim ms As MemoryStream = Nothing
            Dim Risultato As New List(Of Image)

            Try
                Dim objGuid As Guid = Sorgente.FrameDimensionsList(0)
                Dim objDimension As New FrameDimension(objGuid)
                For Each pagina As Integer In NumeriDiPagina
                    ms = New MemoryStream()
                    Sorgente.SelectActiveFrame(objDimension, pagina)
                    'For debug********************************************
                    'Sorgente.Save("C:\temp\1.tiff", ImageFormat.Tiff)
                    '*****************************************************
                    Sorgente.Save(ms, ImageFormat.Tiff)
                    Risultato.Add(Image.FromStream(ms))
                Next

            Catch ex As Exception
                Throw ex
            Finally
                ms.Close()
            End Try

            Return Risultato
        End Function
        Public Function getPagineTiff(ByVal Sorgente As Image) As List(Of Image)
            Dim ms As MemoryStream = Nothing
            Dim NumeroPagine As Integer = Immagini.NumeroFrame(Sorgente)

            Dim NumeriDipagina As New List(Of Integer)
            For i As Integer = 0 To NumeroPagine - 1
                NumeriDipagina.Add(i)
            Next

            Dim Risultato As List(Of Image) = Nothing
            Try
                Risultato = getPagineTiff(Sorgente, NumeriDipagina)
            Catch ex As Exception
                Throw ex
            End Try

            Return Risultato
        End Function

        Public Function getPaginaTiff(ByVal NomeFile As String, ByVal NumeroDiPagina As Integer) As Image
            Dim Risultato As Image = Nothing

            Try
                Dim Sorgente As Image = Bitmap.FromFile(NomeFile)
                Risultato = getPaginaTiff(Sorgente, NumeroDiPagina)
                Sorgente.Dispose()
            Catch ex As Exception
                Throw ex
            End Try

            Return Risultato
        End Function
        Public Function getPaginaTiff(ByVal Sorgente As Image, ByVal NumeroDiPagina As Integer) As Image
            Dim ms As MemoryStream = Nothing
            Dim Risultato As Image = Nothing

            Try
                ms = New MemoryStream()
                Dim objGuid As Guid = Sorgente.FrameDimensionsList(0)
                Dim objDimension As New FrameDimension(objGuid)
                Sorgente.SelectActiveFrame(objDimension, NumeroDiPagina)
                Sorgente.Save(ms, ImageFormat.Tiff)
                Risultato = Image.FromStream(ms)
            Catch ex As Exception
                Throw ex
            Finally
                ms.Close()
            End Try

            Return Risultato
        End Function
        Public Function getPaginaTiff(ByVal NomeFileOrigine As String, ByVal NomeFileDestinazione As String, ByVal NumeroDiPagina As Integer) As Boolean
            Dim Risultato As Boolean = False

            Try
                Dim img As Image = getPaginaTiff(NomeFileOrigine, NumeroDiPagina)
                img.Save(NomeFileDestinazione)
                img.Dispose()
                Risultato = True
            Catch ex As Exception
                Console.WriteLine(ex.Message)
            End Try

            Return Risultato
        End Function

        Public Function DividiPagine(ByVal NomeFile As String, ByVal CartellaDestinazione As String) As List(Of String)
            Dim Risultato As New List(Of String)
            Dim i As Integer = 1

            Try
                Dim fi As New FileInfo(NomeFile)
                Dim Sorgente As Image = Bitmap.FromFile(NomeFile)
                Dim SingolePagine As List(Of Image) = DividiPagine(Sorgente)

                For Each pagina As Image In SingolePagine
                    Dim sImg As String = CartellaDestinazione + "\" + fi.Name.Substring(0, (fi.Name.Length - fi.Extension.Length)) + "_PAGE" + i.ToString().PadLeft(3, "0"c) + fi.Extension
                    i += 1
                    pagina.Save(sImg)
                    Risultato.Add(sImg)
                Next

            Catch ex As Exception
                Throw ex
            End Try

            Return Risultato
        End Function
        Public Function DividiPagine(ByVal Sorgente As Image) As List(Of Image)
            Dim Risultato As New List(Of Image)

            Try
                Dim NumeroPagine As Integer = Immagini.NumeroFrame(Sorgente)

                For i As Integer = 0 To NumeroPagine - 1

                    Dim img As Image = getPaginaTiff(Sorgente, i)
                    Risultato.Add(DirectCast(img.Clone(), Image))
                    img.Dispose()

                Next
            Catch ex As Exception
                Throw ex
            End Try

            Return Risultato
        End Function

        Public Function UnisciPagine(ByVal Sorgenti As List(Of String), ByVal NomeFileDestinazione As String) As Boolean
            Dim Risultato As Boolean = False

            Dim StreamDiPagine As New List(Of System.IO.MemoryStream)

            Try
                For Each Sorgente As String In Sorgenti
                    Dim AppoPic As Image = Image.FromFile(Sorgente)
                    Dim AppoMs As New MemoryStream
                    AppoPic.Save(AppoMs, AppoPic.RawFormat)
                    StreamDiPagine.Add(AppoMs)
                Next

                Dim StreamSingolo As MemoryStream = UnisciStreamDiPagine(StreamDiPagine)

                StreamSingolo.Seek(0, SeekOrigin.Begin)
                Dim fs As FileStream = File.OpenWrite(NomeFileDestinazione)
                StreamSingolo.WriteTo(fs)
                fs.Close()
                Risultato = True
            Catch ex As Exception
                Risultato = False
                Throw ex
            End Try

            Return Risultato

        End Function
        Public Function UnisciPagine(ByVal NomeFileSorgente As String, ByVal NomeFileDestinazione As String, ByVal NumeriDiPagina As List(Of Integer)) As Boolean
            Dim Risultato As Boolean = False

            Try
                AssegnaEncoder()

                'metodo 1 **************************************
                ' Raccoglie le singole pagine dall'originale
                'Dim Sorgente As Image = Bitmap.FromFile(NomeFileSorgente)
                'Dim ms As New MemoryStream()
                'Dim Sorgenti As List(Of Image) = Nothing
                'Dim guid As Guid = Sorgente.FrameDimensionsList(0)
                'Dim objDimension As New FrameDimension(guid)

                'For Each i As Integer In NumeriDiPagina
                '    Sorgente.SelectActiveFrame(objDimension, i)
                '    Sorgente.Save(ms, ImageFormat.Tiff)
                '    Sorgenti.Add(Image.FromStream(ms))
                'Next

                '' unisce le singole immagini in una sola
                '' Prima pagina
                'Dim imgRisultato As Image = Sorgenti(0)
                'imgRisultato.Save(NomeFileDestinazione, tifImageCodecInfo, tifEncoderParametersPage1)

                'For i As Integer = 1 To Sorgenti.Count
                '    ' Altre pagine 
                '    imgRisultato.SaveAdd(Sorgenti(i), tifEncoderParametersPageX)
                'Next
                '' Ultima Pagina
                'imgRisultato.SaveAdd(tifEncoderParametersPageLast)
                'imgRisultato.Dispose()
                '***********************************************

                'metodo 2 **************************************
                ' Raccoglie le singole pagine dall'originale
                Dim Sorgente As Image = Bitmap.FromFile(NomeFileSorgente)
                Dim mss As List(Of MemoryStream) = Nothing

                Dim guid As Guid = Sorgente.FrameDimensionsList(0)
                Dim objDimension As New FrameDimension(guid)
                Dim ms As MemoryStream

                For Each i As Integer In NumeriDiPagina
                    ms = New MemoryStream
                    Sorgente.SelectActiveFrame(objDimension, i)
                    Sorgente.Save(ms, ImageFormat.Tiff)
                    mss.Add(ms)
                Next

                ' unisce i singoli stream in uno solo
                ms = New MemoryStream
                ms = UnisciStreamDiPagine(mss)
                Dim img As Image = Bitmap.FromStream(ms)
                img.Save(NomeFileDestinazione)

                Risultato = True
            Catch ex As Exception
                Throw ex
            End Try

            Return Risultato
        End Function
        Public Function UnisciPagine(ByVal Pagine As List(Of Drawing.Image)) As MemoryStream
            Dim StreamDiPagine As New List(Of MemoryStream)
            Dim AppoMs As MemoryStream

            For Each Pagina As Drawing.Image In Pagine
                AppoMs = New MemoryStream
                'Pagina.Save(AppoMs, Pagina.RawFormat)
                'Solo per debug*********************************************
                'Pagina.Save("c:\temp\pagina.tiff", Imaging.ImageFormat.Tiff)
                '***********************
                Pagina.Save(AppoMs, Imaging.ImageFormat.Tiff)
                StreamDiPagine.Add(AppoMs)
            Next

            Return UnisciStreamDiPagine(StreamDiPagine)
        End Function
        Public Function UnisciStreamDiPagine(ByVal StreamDiPagine As List(Of MemoryStream)) As MemoryStream

            Dim StreamSingolo As New MemoryStream

            If StreamDiPagine.Count = 0 Then Return StreamSingolo

            Try
                AssegnaEncoder()

                ' Prima Pagina
                Dim imgRisultato As Image = Image.FromStream(StreamDiPagine(0))
                'Solo per debug*********************************************
                'imgRisultato.Save("c:\temp\imgRisultato1.tiff", Imaging.ImageFormat.Tiff)
                '***********************
                'Questa richiama ancora se stessa!!!!!!
                'Sulla mia macchina non serve.
                If Not Bitonale(imgRisultato) Then imgRisultato = Image.FromStream(RiSalva(imgRisultato))
                '****************************************************************************************
                imgRisultato.Save(StreamSingolo, tifImageCodecInfo, tifEncoderParametersPage1)

                'Le altre pagine
                For i As Integer = 1 To StreamDiPagine.Count - 1
                    Dim img As Image = Image.FromStream(StreamDiPagine(i))
                    If Not Bitonale(img) Then img = Bitmap.FromStream(RiSalva(img))
                    imgRisultato.SaveAdd(img, tifEncoderParametersPageX)
                    img.Dispose()
                Next

                ' Ultima pagina
                imgRisultato.SaveAdd(tifEncoderParametersPageLast)
                imgRisultato.Dispose()

                'Solo per debug*********************************************
                'StreamSingolo.Seek(0, SeekOrigin.Begin)
                'Dim fs1 As FileStream = File.OpenWrite("c:\temp\pippo.tiff")
                'StreamSingolo.WriteTo(fs1)
                'fs1.Close()
                '***********************************************************

            Catch ex As Exception
                Throw ex
            End Try


            Return StreamSingolo
        End Function

        Public Function Ruota(ByVal Sorgente As Drawing.Image, ByVal Tipo As RotateFlipType) As MemoryStream

            AssegnaEncoder()

            Dim Pagine As List(Of Image) = getPagineTiff(Sorgente)
            Dim mss As New List(Of MemoryStream)

            Dim ms As MemoryStream

            For i As Integer = 0 To Pagine.Count - 1
                ms = New MemoryStream
                Dim Immagine As System.Drawing.Image = Pagine(i)
                Immagine.RotateFlip(Tipo)
                Immagine.Save(ms, ImageFormat.Tiff)
                mss.Add(ms)
            Next

            Return UnisciStreamDiPagine(mss)
        End Function


        Public Shared Function GetCompressione(ByVal i As Image) As Compressione
            Dim IndiceCompressione As Integer = Array.IndexOf(i.PropertyIdList, &H103)
            Dim TagCompressione As PropertyItem = i.PropertyItems(IndiceCompressione)
            Dim c As Compressione = BitConverter.ToInt16(TagCompressione.Value, 0)
            Return c
        End Function
        Public Shared Function Bitonale(ByVal i As Image) As Boolean
            Return (i.PixelFormat = PixelFormat.Format1bppIndexed)
        End Function


#Region "Privati"
        Private Sub AssegnaEncoder()
            Try
                If EncoderAssegnato Then Return

                For Each ici As ImageCodecInfo In ImageCodecInfo.GetImageEncoders()
                    If ici.MimeType = "image/tiff" Then
                        tifImageCodecInfo = ici
                    End If
                Next

                tifEncoderSaveFlag = Encoder.SaveFlag
                tifEncoderCompression = Encoder.Compression
                tifEncoderColorDepth = Encoder.ColorDepth

                tifEncoderParameterMultiFrame = New EncoderParameter(tifEncoderSaveFlag, CLng(EncoderValue.MultiFrame))
                tifEncoderParameterFrameDimensionPage = New EncoderParameter(tifEncoderSaveFlag, CLng(EncoderValue.FrameDimensionPage))
                tifEncoderParameterFlush = New EncoderParameter(tifEncoderSaveFlag, CLng(EncoderValue.Flush))
                tifEncoderParameterCompression = New EncoderParameter(tifEncoderCompression, CLng(EncoderValue.CompressionCCITT4))
                tifEncoderParameterLastFrame = New EncoderParameter(tifEncoderSaveFlag, CLng(EncoderValue.LastFrame))
                tifEncoderParameter24BPP = New EncoderParameter(tifEncoderColorDepth, CLng(24))
                tifEncoderParameter1BPP = New EncoderParameter(tifEncoderColorDepth, CLng(8))


                ' ******************************************************************* // 
                ' *** Selezionare uno solo dei seguenti                           *** // 
                ' ******************************************************************* // 

                ' Regular 
                'tifEncoderParametersPage1 = New EncoderParameters(1)
                'tifEncoderParametersPage1.Param(0) = tifEncoderParameterMultiFrame
                'tifEncoderParametersPageX = New EncoderParameters(1)
                'tifEncoderParametersPageX.Param(0) = tifEncoderParameterFrameDimensionPage
                'tifEncoderParametersPageLast = New EncoderParameters(1)
                'tifEncoderParametersPageLast.Param(0) = tifEncoderParameterFlush

                ' Regular compresso
                tifEncoderParametersPage1 = New EncoderParameters(2)
                tifEncoderParametersPage1.Param(0) = tifEncoderParameterMultiFrame
                tifEncoderParametersPage1.Param(1) = tifEncoderParameterCompression
                tifEncoderParametersPageX = New EncoderParameters(2)
                tifEncoderParametersPageX.Param(0) = tifEncoderParameterFrameDimensionPage
                tifEncoderParametersPageX.Param(1) = tifEncoderParameterCompression
                tifEncoderParametersPageLast = New EncoderParameters(2)
                tifEncoderParametersPageLast.Param(0) = tifEncoderParameterFlush
                tifEncoderParametersPageLast.Param(1) = tifEncoderParameterLastFrame

                '' 24 BPP Color
                'tifEncoderParametersPage1 = New EncoderParameters(2)
                'tifEncoderParametersPage1.Param(0) = tifEncoderParameterMultiFrame
                'tifEncoderParametersPage1.Param(1) = tifEncoderParameter24BPP
                'tifEncoderParametersPageX = New EncoderParameters(2)
                'tifEncoderParametersPageX.Param(0) = tifEncoderParameterFrameDimensionPage
                'tifEncoderParametersPageX.Param(1) = tifEncoderParameter24BPP
                'tifEncoderParametersPageLast = New EncoderParameters(2)
                'tifEncoderParametersPageLast.Param(0) = tifEncoderParameterFlush
                'tifEncoderParametersPageLast.Param(1) = tifEncoderParameterLastFrame

                '' 1 BPP BW 
                'tifEncoderParametersPage1 = New EncoderParameters(3)
                'tifEncoderParametersPage1.Param(0) = tifEncoderParameterMultiFrame
                'tifEncoderParametersPage1.Param(1) = tifEncoderParameterCompression
                'tifEncoderParametersPage1.Param(2) = tifEncoderParameter1BPP
                'tifEncoderParametersPageX = New EncoderParameters(3)
                'tifEncoderParametersPageX.Param(0) = tifEncoderParameterFrameDimensionPage
                'tifEncoderParametersPageX.Param(1) = tifEncoderParameterCompression
                'tifEncoderParametersPageX.Param(2) = tifEncoderParameter1BPP
                'tifEncoderParametersPageLast = New EncoderParameters(3)
                'tifEncoderParametersPageLast.Param(0) = tifEncoderParameterFlush
                'tifEncoderParametersPageLast.Param(1) = tifEncoderParameterLastFrame
                'tifEncoderParametersPageLast.Param(2) = tifEncoderParameter1BPP


                EncoderAssegnato = True
            Catch ex As Exception
                Throw New Exception("errore durante l'assegnazione dell'encoder")
            End Try
        End Sub
        Private Function ConverteInRGB(ByVal original As Bitmap) As Bitmap
            Dim newImage As Bitmap = New Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb)
            newImage.SetResolution(original.HorizontalResolution, original.VerticalResolution)
            Using g As Graphics = Graphics.FromImage(newImage)
                g.DrawImageUnscaled(original, 0, 0)
            End Using
            Return newImage
        End Function
        Private Function ConvertToBitonal(ByVal original As Bitmap) As Bitmap
            Dim source As Bitmap = Nothing

            ' If original bitmap is not already in 32 BPP, ARGB format, then convert
            If original.PixelFormat <> PixelFormat.Format32bppArgb Then
                source = New Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb)
                source.SetResolution(original.HorizontalResolution, original.VerticalResolution)
                Using g As Graphics = Graphics.FromImage(source)
                    g.DrawImageUnscaled(original, 0, 0)
                End Using
            Else
                source = original
            End If

            ' Lock source bitmap in memory
            Dim sourceData As BitmapData = source.LockBits(New Rectangle(0, 0, source.Width, source.Height), ImageLockMode.[ReadOnly], PixelFormat.Format32bppArgb)

            ' Copy image data to binary array
            Dim imageSize As Integer = sourceData.Stride * sourceData.Height
            Dim sourceBuffer As Byte() = New Byte(imageSize) {}
            System.Runtime.InteropServices.Marshal.Copy(sourceData.Scan0, sourceBuffer, 0, imageSize)

            ' Unlock source bitmap
            source.UnlockBits(sourceData)

            ' Create destination bitmap
            Dim destination As New Bitmap(source.Width, source.Height, PixelFormat.Format1bppIndexed)
            destination.SetResolution(original.HorizontalResolution, original.VerticalResolution)

            ' Lock destination bitmap in memory
            Dim destinationData As BitmapData = destination.LockBits(New Rectangle(0, 0, destination.Width, destination.Height), ImageLockMode.[WriteOnly], PixelFormat.Format1bppIndexed)

            ' Create destination buffer
            imageSize = destinationData.Stride * destinationData.Height
            Dim destinationBuffer As Byte() = New Byte(imageSize) {}

            Dim sourceIndex As Integer = 0
            Dim destinationIndex As Integer = 0
            Dim pixelTotal As Integer = 0
            Dim destinationValue As Byte = 0
            Dim pixelValue As Integer = 128
            Dim height As Integer = source.Height
            Dim width As Integer = source.Width
            Dim threshold As Integer = 500

            ' Iterate lines
            For y As Integer = 0 To height - 1
                sourceIndex = y * sourceData.Stride
                destinationIndex = y * destinationData.Stride
                destinationValue = 0
                pixelValue = 128

                ' Iterate pixels
                For x As Integer = 0 To width - 1
                    ' Compute pixel brightness (i.e. total of Red, Green, and Blue values) - Thanks murx
                    '                           B                             G                              R
                    pixelTotal = CInt(sourceBuffer(sourceIndex)) + CInt(sourceBuffer(sourceIndex + 1)) + CInt(sourceBuffer(sourceIndex + 2))
                    If pixelTotal > threshold Then
                        destinationValue += CByte(pixelValue)
                    End If
                    If pixelValue = 1 Then
                        destinationBuffer(destinationIndex) = destinationValue
                        destinationIndex += 1
                        destinationValue = 0
                        pixelValue = 128
                    Else
                        pixelValue >>= 1
                    End If
                    sourceIndex += 4
                Next
                If pixelValue <> 128 Then
                    destinationBuffer(destinationIndex) = destinationValue
                End If
            Next

            ' Copy binary image data to destination bitmap
            System.Runtime.InteropServices.Marshal.Copy(destinationBuffer, 0, destinationData.Scan0, imageSize)

            ' Unlock destination bitmap
            destination.UnlockBits(destinationData)

            ' Dispose of source if not originally supplied bitmap
            If source IsNot original Then
                source.Dispose()
            End If

            ' Return
            Return destination
        End Function
#End Region


        Enum Compressione
            None = 1        'no compression
            RLE = 2         'CCITT Group 3
            PackBits = 3    'Facsimile-compatible CCITT Group 3 
            CCITT4 = 4      'CCITT Group 4 (T.6)
            LZW = 5         'LZW
        End Enum
    End Class

End Namespace