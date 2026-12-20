Imports System.IO
Imports System.Drawing
Namespace Utility
    Public Class Immagini

        Public Shared Function RidimensionaImmagine(ByVal ImmagineOriginale As Image, ByVal DimensioniMassime As Size) As Bitmap
            Return RidimensionaImmagine(ImmagineOriginale, DimensioniMassime, True)
        End Function
        Public Shared Function RidimensionaImmagine(ByVal ImmagineOriginale As Image, ByVal DimensioniMassime As Size, ByVal ConservaScala As Boolean) As Bitmap
            Return RidimensionaImmagine(ImmagineOriginale, DimensioniMassime, ConservaScala, Nothing)
        End Function
        Public Shared Function RidimensionaImmagine(ByVal ImmagineOriginale As Image, ByVal DimensioniMassime As Size, ByVal ConservaScala As Boolean, ByVal dpi As Integer) As Bitmap
            Return RidimensionaImmagine(ImmagineOriginale, DimensioniMassime.Width, DimensioniMassime.Height, ConservaScala, dpi)
        End Function

        Public Shared Function RidimensionaImmagine(ByVal ImmagineOriginale As Image, ByVal MassimaX As Integer, ByVal MassimaY As Integer) As Bitmap
            Return RidimensionaImmagine(ImmagineOriginale, MassimaX, MassimaY, Nothing)
        End Function
        Public Shared Function RidimensionaImmagine(ByVal ImmagineOriginale As Image, ByVal MassimaX As Integer, ByVal MassimaY As Integer, ByVal DPI As Integer?) As Bitmap
            Return RidimensionaImmagine(ImmagineOriginale, MassimaX, MassimaY, True, DPI)
        End Function


        ''' <summary>
        ''' Ridimensiona un immagine alla misure indicate, ed eventualmente conserva la scala
        ''' </summary>
        ''' <param name="ImmagineOriginale"></param>
        ''' <param name="MassimaX"></param>
        ''' <param name="MassimaY"></param>
        ''' <param name="ConservaScala"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        ''' 
        Public Shared Function RidimensionaImmagine(ByVal ImmagineOriginale As Image, ByVal MassimaX As Integer, ByVal MassimaY As Integer, ByVal ConservaScala As Boolean, ByVal dpi As Integer?) As Bitmap
            If ImmagineOriginale Is Nothing Then Return ImmagineOriginale

            Dim NuovaX, NuovaY As Integer
            Dim Bitmap As Bitmap
            Dim g As Graphics
            Dim NuovaDimensione As Size

            If MassimaX = 0 And MassimaY = 0 Then Return ImmagineOriginale

            If MassimaX = 0 Then
                MassimaX = Int16.MaxValue
                ConservaScala = True
            End If

            If MassimaY = 0 Then
                MassimaY = Int16.MaxValue
                ConservaScala = True
            End If

            If ImmagineOriginale.Height <= MassimaY AndAlso ImmagineOriginale.Width <= MassimaX Then Return ImmagineOriginale

            NuovaY = CInt((ImmagineOriginale.Height * MassimaX) / ImmagineOriginale.Width)
            NuovaX = CInt((ImmagineOriginale.Width * MassimaY) / ImmagineOriginale.Height)

            If ConservaScala Then
                If NuovaY >= MassimaY Then
                    NuovaDimensione = New Size(NuovaX, MassimaY)
                Else
                    NuovaDimensione = New Size(MassimaX, NuovaY)
                End If
            Else
                NuovaDimensione = New Size(MassimaX, MassimaY)
            End If

            'Bitmap = New Bitmap(ImmagineOriginale, NuovaDimensione)
            Bitmap = New Bitmap(NuovaDimensione.Width, NuovaDimensione.Height, Imaging.PixelFormat.Format24bppRgb)

            If dpi.HasValue AndAlso (ImmagineOriginale.HorizontalResolution > dpi.Value OrElse ImmagineOriginale.VerticalResolution > dpi.Value) Then
                Bitmap.SetResolution(dpi.Value, dpi.Value)
            Else
                Bitmap.SetResolution(ImmagineOriginale.HorizontalResolution, ImmagineOriginale.VerticalResolution)
            End If


            Try
                g = Graphics.FromImage(Bitmap)
            Catch ex As Exception
                Throw ex
                Return Bitmap
            End Try

            g.TextRenderingHint = Text.TextRenderingHint.AntiAlias
            g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality

            'g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            g.DrawImage(ImmagineOriginale, 0, 0, NuovaDimensione.Width, NuovaDimensione.Height)

            g.Dispose()

            ImmagineOriginale.Dispose()

            Return Bitmap


        End Function
        ''' <summary>
        ''' Converte una Immagine (in array byte) nel formato specificato
        ''' </summary>
        ''' <param name="b"></param>
        ''' <param name="formato"></param>
        ''' <returns></returns>
        ''' <remarks>Il formato predefinito è jpg</remarks>
        Public Shared Function ConverteImmagine(ByVal b() As Byte, ByVal formato As Imaging.ImageFormat) As Byte()
            Dim i As Image = ConverteArrayDiByteInImmagine(b)
            Return ConverteImmagine(i, formato)
        End Function
        Public Shared Function ConverteImmagine(ByVal b() As Byte) As Byte()
            Return ConverteImmagine(b, Imaging.ImageFormat.Jpeg)
        End Function

        ''' <summary>
        ''' Converte una Immagine con un formato
        ''' </summary>
        ''' <param name="i"></param>
        ''' <param name="formato"></param>
        ''' <returns></returns>
        ''' <remarks>Il formato predefinito è jpg</remarks>
        Public Shared Function ConverteImmagine(ByVal i As Image, ByVal formato As Imaging.ImageFormat) As Byte()
            Dim risultato As Byte() = Nothing
            Try
                Dim ms As New MemoryStream
                i.Save(ms, formato)
                risultato = ms.ToArray
                ms.Close()
            Catch ex As Exception
            End Try

            Return risultato
        End Function
        Public Shared Function ConverteImmagine(ByVal i As Image) As Byte()
            Return ConverteImmagine(i, Imaging.ImageFormat.Jpeg)
        End Function

        ''' <summary>
        ''' Converte una Immagine (Image) in un vettore di Byte
        ''' E' possibile indicare il formato di codifica
        ''' </summary>
        ''' <param name="i"></param>
        ''' <param name="formato"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function ConverteImmagineInArrayDiByte(ByVal i As Image, ByVal formato As Imaging.ImageFormat) As Byte()

            Dim risultato As Byte() = Nothing
            Try
                Dim ms As New MemoryStream
                i.Save(ms, formato)
                ms.Close()
                risultato = ms.ToArray
            Catch ex As Exception
                Throw ex
            End Try

            Return risultato
        End Function
        Public Shared Function ConverteImmagineInArrayDiByte(ByVal i As Image) As Byte()
            Return ConverteImmagineInArrayDiByte(i, Imaging.ImageFormat.Jpeg)
        End Function

        ''' <summary>
        ''' Converte un vettore di Byte in un oggetto immagine (Image)
        ''' </summary>
        ''' <param name="b"></param>
        ''' <returns>Immagine</returns>
        ''' <remarks></remarks>
        Public Shared Function ConverteArrayDiByteInImmagine(ByVal b As Byte()) As Image
            Dim i As Image = Nothing
            If b IsNot Nothing Then
                Dim ic As New ImageConverter
                Try
                    i = DirectCast(ic.ConvertFrom(b), Image)
                Catch ex As Exception
                    Throw ex
                End Try
            End If
            Return i



            'Dim ms As New System.IO.MemoryStream(byteArrayIn)
            'Dim i2 As Drawing.Image = Drawing.Image.FromStream(ms)
            'Return i2

            'If b Is Nothing Then Return Nothing
            'Dim i As Image = Nothing

            'Try

            '    Dim ms As New MemoryStream(b, 0, b.Length)
            '    ms.Write(b, 0, b.Length)
            '    i = Image.FromStream(ms, True)

            'Catch ex As Exception
            '    Throw ex
            'End Try

            'Return i
        End Function

        Public Shared Function ImageToBase64(ByVal img As Image) As String
            Dim base64String As String = ""

            If Not IsNothing(img) Then
                Dim ms As New System.IO.MemoryStream
                img.Save(ms, Imaging.ImageFormat.Jpeg)
                Dim imageBytes() As Byte = ms.ToArray()
                base64String = Convert.ToBase64String(imageBytes)
            End If

            Return base64String

        End Function

        Public Shared Function Base64ToImage(ByVal base64String As String) As Image
            Dim imageBytes() As Byte = Convert.FromBase64String(base64String)
            Dim ms As System.IO.MemoryStream = New System.IO.MemoryStream(imageBytes, 0, imageBytes.Length)

            ms.Write(imageBytes, 0, imageBytes.Length)
            Dim image As Image = image.FromStream(ms, True)
            Return image

        End Function


        Public Shared Function getMimeType(ByVal i As Image) As String
            Dim MimeType As String = ""
            For Each codec As Imaging.ImageCodecInfo In Imaging.ImageCodecInfo.GetImageDecoders
                If codec.FormatID = i.RawFormat.Guid Then
                    MimeType = codec.MimeType
                    Exit For
                End If
            Next
            Return MimeType
        End Function
        Public Shared Function ConverteStreamInImmagine(ByVal s As Stream) As Image
            Return Image.FromStream(s, True)
        End Function
        Public Shared Function GetImmagineDaTesto(ByVal Testo As String, ByVal font As Drawing.Font, ByVal brush As Drawing.Brush) As Bitmap
            Dim b As Bitmap = New Bitmap(1, 1)

            Dim g As Graphics = Graphics.FromImage(b)

            Dim Dimensioni As Size = g.MeasureString(Testo, font).ToSize
            Dim b1 As Bitmap = New Bitmap(Dimensioni.Height, Dimensioni.Width)

            g = Graphics.FromImage(b1)
            g.Clear(Drawing.Color.White)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
            g.TranslateTransform(0, Dimensioni.Width)
            g.RotateTransform(-90.0F)
            g.DrawString(Testo, font, brush, 0, 0)
            g.DrawImage(b1, 0, Dimensioni.Width)
            g.Dispose()

            'for debug
            'b1.Save("c:\temp\1.jpg", Imaging.ImageFormat.Jpeg)
            '**********

            Return b1

        End Function



        Public Shared Function RuotaImmagine(ByVal i As Image, ByVal Rft As RotateFlipType) As Image
            i.RotateFlip(Rft)
            Return i

        End Function

        Public Shared Function NumeroFrame(ByVal NomeFile As String) As Integer
            Return NumeroFrame(Bitmap.FromFile(NomeFile))
        End Function
        Public Shared Function NumeroFrame(ByVal Immagine As System.Drawing.Image) As Integer
            'frameCount è in Base 1
            'mentre i frames sono accessibili in base 0
            Dim nFrame As Integer = -1
            If Immagine IsNot Nothing Then
                nFrame = Immagine.GetFrameCount(System.Drawing.Imaging.FrameDimension.Page)
            End If
            Return nFrame
        End Function

    End Class
End Namespace