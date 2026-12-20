Imports System.Drawing
Imports System.Web.UI.WebControls
Imports System.Web.UI
Namespace Utility
    Public Class DisegnoControlli
        Public Shared Function getRenderControl(ByVal _Control As Control) As String

            Dim sb As New System.Text.StringBuilder
            Dim sw As New System.IO.StringWriter(sb)
            Dim tw As New HtmlTextWriter(sw)
            _Control.RenderControl(tw)
            Return sb.ToString

        End Function
    End Class

    Public Class Stringhe
        Public Shared Function GetLarghezzaInPixel(ByVal txt As Controlli.GeTextBox) As Unit

            Return GetLarghezzaInPixel(txt.Text, txt.Font, txt.LarghezzaMinima)
        End Function
        Public Shared Function GetLarghezzaInPixel(ByVal text As String, ByVal fontInf As FontInfo) As Unit
            Return GetLarghezzaInPixel(text, fontInf, 0)
        End Function
        Public Shared Function GetLarghezzaInPixel(ByVal text As String, ByVal fontInf As FontInfo, ByVal defaultWidth As Integer) As Unit

            Dim retSize As Unit = Unit.Pixel(defaultWidth)
            Dim format As StringFormat = Nothing
            Dim rect As System.Drawing.RectangleF
            Dim ranges(0) As CharacterRange
            Dim regions(1) As Region
            Dim bmp As Bitmap = Nothing
            Dim graphics As Graphics = Nothing
            Dim mySize As FontUnit
            Dim myHeight As Single = 8
            Dim myFontStyle As FontStyle
            Dim myFont As Font = Nothing

            If Not text Is Nothing Then
                If Not text.Length = 0 Then
                    format = New StringFormat()
                    rect = New RectangleF(0, 0, 1000, 1000)
                    ranges(0) = New CharacterRange(0, text.Length)
                    bmp = New Bitmap(1, 1)
                    graphics = Drawing.Graphics.FromImage(bmp)
                    mySize = fontInf.Size

                    If fontInf.Bold Then
                        myFontStyle = FontStyle.Bold
                    Else
                        myFontStyle = FontStyle.Regular
                    End If

                    myFont = New Font(fontInf.Name, myHeight, myFontStyle)
                    format.SetMeasurableCharacterRanges(ranges)

                    regions = graphics.MeasureCharacterRanges(text, myFont, rect, format)
                    rect = regions(0).GetBounds(graphics)

                    retSize = Unit.Pixel(rect.Right + 1.0F)
                End If
            End If


            If Not graphics Is Nothing Then
                graphics.Dispose()
                format.Dispose()
                rect = Nothing
                ranges = Nothing
                regions = Nothing
                bmp.Dispose()
                mySize = Nothing
                myFontStyle = Nothing
                myFont.Dispose()
            End If

            Dim Risultato As Unit = retSize

            If defaultWidth <> 0 AndAlso retSize.Value < defaultWidth Then
                Risultato = Unit.Pixel(defaultWidth)
            End If


            Return Risultato
        End Function
    End Class
End Namespace